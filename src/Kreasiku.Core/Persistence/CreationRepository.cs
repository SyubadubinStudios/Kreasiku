using System.Text.Json;
using Blitz.Net.Graphics;
using Kreasiku.Core.Models;

namespace Kreasiku.Core.Persistence;

/// <summary>
/// Offline-first local creation & profile store with lossless PNG layer persistence and Cross-Game Creation hooks.
/// </summary>
public sealed class CreationRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _rootDir;
    private readonly string _creationsDir;
    private readonly string _profilePath;
    private readonly string _indexPath;

    private readonly List<CreationRecord> _creations = new();

    public UserProfileState Profile { get; private set; } = new();
    public IReadOnlyList<CreationRecord> Creations => _creations;
    public string RootDirectory => _rootDir;

    public event EventHandler? Changed;

    public CreationRepository(string? customRoot = null)
    {
        _rootDir = customRoot ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SyubadubinStudios", "Kreasiku");
        _creationsDir = Path.Combine(_rootDir, "creations");
        _profilePath = Path.Combine(_rootDir, "profile.json");
        _indexPath = Path.Combine(_rootDir, "creations.json");

        Directory.CreateDirectory(_rootDir);
        Directory.CreateDirectory(_creationsDir);
        Load();
    }

    public void Load()
    {
        if (File.Exists(_profilePath))
        {
            try
            {
                var loaded = JsonSerializer.Deserialize<UserProfileState>(File.ReadAllText(_profilePath), JsonOptions);
                if (loaded is not null) Profile = loaded;
            }
            catch { /* keep clean defaults */ }
        }

        var today = DateTime.Now.ToString("yyyy-MM-dd");
        if (!string.Equals(Profile.LastPlayDate, today, StringComparison.Ordinal))
        {
            Profile.LastPlayDate = today;
            Profile.TotalPlayMinutesToday = 0;
        }

        _creations.Clear();
        if (File.Exists(_indexPath))
        {
            try
            {
                var list = JsonSerializer.Deserialize<List<CreationRecord>>(File.ReadAllText(_indexPath), JsonOptions);
                if (list is not null) _creations.AddRange(list);
            }
            catch { /* start fresh */ }
        }
    }

    public CreationRecord SaveTextureCreation(
        string name,
        StudioKind studio,
        string type,
        Texture2D texture,
        IEnumerable<string> reusableAs,
        string? storyNote = null,
        string? customDataJson = null)
    {
        var id = $"kreasiku-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";
        var assetRel = $"{id}.png";
        var thumbRel = $"{id}_thumb.png";
        var assetPath = Path.Combine(_creationsDir, assetRel);
        var thumbPath = Path.Combine(_creationsDir, thumbRel);

        texture.SavePng(assetPath);
        var thumb = CreateDownscaledThumbnail(texture, 200, 140);
        thumb.SavePng(thumbPath);

        var record = new CreationRecord
        {
            Id = id,
            Name = name,
            Type = type,
            Studio = studio,
            CreatedAt = DateTime.UtcNow,
            Width = texture.Width,
            Height = texture.Height,
            AssetFile = assetRel,
            ThumbnailFile = thumbRel,
            StoryNote = storyNote ?? string.Empty,
            ReusableAs = reusableAs.ToList(),
            CustomDataJson = customDataJson,
            Tags = [type, studio.ToString().ToLowerInvariant()]
        };

        _creations.Insert(0, record);
        AwardCreativeStars(5, MapAchievementForStudio(studio));

        // Automatically bridge first artwork so kids immediately experience Cross-Game Creation!
        if (record.ReusableAs.Contains("doll_fabric") && string.IsNullOrEmpty(Profile.ActiveFabricCreationId))
            Profile.ActiveFabricCreationId = record.Id;
        if (record.ReusableAs.Contains("wall_decoration") && string.IsNullOrEmpty(Profile.ActiveWallArtCreationId))
            Profile.ActiveWallArtCreationId = record.Id;
        if (record.ReusableAs.Contains("kite_sail") && string.IsNullOrEmpty(Profile.ActiveKiteArtCreationId))
            Profile.ActiveKiteArtCreationId = record.Id;
        if (record.ReusableAs.Contains("soundtrack"))
            Profile.ActiveSoundtrackCreationId = record.Id;

        PersistAll();
        return record;
    }

    public string GetAssetFullPath(CreationRecord record) => Path.Combine(_creationsDir, record.AssetFile);
    public string GetThumbnailFullPath(CreationRecord record) => Path.Combine(_creationsDir, record.ThumbnailFile);

    public Texture2D? LoadCreationTexture(string? creationId)
    {
        if (string.IsNullOrWhiteSpace(creationId)) return null;
        var rec = _creations.FirstOrDefault(c => c.Id == creationId);
        if (rec is null) return null;
        var path = GetAssetFullPath(rec);
        return File.Exists(path) ? Texture2D.LoadPng(path) : null;
    }

    public CreationRecord? GetById(string? creationId) =>
        string.IsNullOrWhiteSpace(creationId) ? null : _creations.FirstOrDefault(c => c.Id == creationId);

    public void SetCrossGameSlot(string slot, string creationId)
    {
        switch (slot)
        {
            case "doll_fabric": Profile.ActiveFabricCreationId = creationId; break;
            case "wall_decoration": Profile.ActiveWallArtCreationId = creationId; break;
            case "kite_sail": Profile.ActiveKiteArtCreationId = creationId; break;
            case "soundtrack": Profile.ActiveSoundtrackCreationId = creationId; break;
        }
        AwardCreativeStars(3);
        PersistAll();
    }

    public void RecordStudioVisit(StudioKind studio)
    {
        if (studio == StudioKind.KampungPelangi) return;
        if (Profile.VisitedStudios.Add(studio))
        {
            Profile.CreativeStars += 2;
            PersistAll();
        }
    }

    public void AwardCreativeStars(int stars, string? achievementId = null)
    {
        Profile.CreativeStars += Math.Max(0, stars);
        if (!string.IsNullOrWhiteSpace(achievementId))
            Profile.UnlockedAchievements.Add(achievementId);
        PersistAll();
    }

    public void SaveSettings() => PersistAll();

    public string? ExportCreationPng(string creationId, string exportDirectory)
    {
        if (!Profile.Settings.AllowExport) return null;
        var rec = GetById(creationId);
        if (rec is null) return null;
        var src = GetAssetFullPath(rec);
        if (!File.Exists(src)) return null;
        Directory.CreateDirectory(exportDirectory);
        var safeName = string.Concat(rec.Name.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_'));
        var dest = Path.Combine(exportDirectory, $"{safeName}_{rec.Id[^6..]}.png");
        File.Copy(src, dest, overwrite: true);
        return dest;
    }

    public void DeleteCreation(string creationId)
    {
        var rec = GetById(creationId);
        if (rec is null) return;
        _creations.Remove(rec);
        TryDelete(GetAssetFullPath(rec));
        TryDelete(GetThumbnailFullPath(rec));
        if (Profile.ActiveFabricCreationId == creationId) Profile.ActiveFabricCreationId = null;
        if (Profile.ActiveWallArtCreationId == creationId) Profile.ActiveWallArtCreationId = null;
        if (Profile.ActiveKiteArtCreationId == creationId) Profile.ActiveKiteArtCreationId = null;
        if (Profile.ActiveSoundtrackCreationId == creationId) Profile.ActiveSoundtrackCreationId = null;
        PersistAll();
    }

    public static Texture2D CreateDownscaledThumbnail(Texture2D source, int targetW, int targetH)
    {
        var dst = new Texture2D(targetW, targetH);
        for (int y = 0; y < targetH; y++)
        {
            int sy = Math.Clamp((int)((y + 0.5f) * source.Height / targetH), 0, source.Height - 1);
            var srcRow = source.GetRow(sy);
            var dstRow = dst.GetRow(y);
            for (int x = 0; x < targetW; x++)
            {
                int sx = Math.Clamp((int)((x + 0.5f) * source.Width / targetW), 0, source.Width - 1);
                dstRow[x] = srcRow[sx];
            }
        }
        dst.MarkDirty();
        return dst;
    }

    private static string? MapAchievementForStudio(StudioKind studio) => studio switch
    {
        StudioKind.RumahLukis => "pelukis",
        StudioKind.StudioWarna => "warna",
        StudioKind.RumahOrigami => "origami",
        StudioKind.BengkelKreatif => "daur",
        StudioKind.SalonBoneka => "desainer",
        StudioKind.PantaiImajinasi => "pasir",
        StudioKind.StudioClay => "clay",
        StudioKind.LapanganNusantara => "nusantara",
        StudioKind.SanggarBudaya => "budaya",
        StudioKind.RumahImpian or StudioKind.TamanPelangi or StudioKind.DapurKreatif => "dekorator",
        _ => null
    };

    private void PersistAll()
    {
        File.WriteAllText(_profilePath, JsonSerializer.Serialize(Profile, JsonOptions));
        File.WriteAllText(_indexPath, JsonSerializer.Serialize(_creations, JsonOptions));
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
