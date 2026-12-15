namespace Kreasiku.Core.Models;

public enum AppLanguage
{
    Indonesian,
    English
}

public enum AgeTier
{
    Ages4To6,
    Ages7To9,
    Ages10To12
}

public enum PlayMode
{
    FreePlay,
    GuidedPlay,
    CreativeChallenge,
    StoryAdventure,
    ParentChild
}

public enum TimeOfDayMode
{
    PagiCerah,
    SoreSenja,
    MalamLentera
}

public enum CompanionId
{
    Kiki,
    Bimo,
    Naya,
    Lala,
    Jaka
}

public enum StudioKind
{
    KampungPelangi,
    RumahLukis,
    StudioWarna,
    RumahOrigami,
    BengkelKreatif,
    SalonBoneka,
    PantaiImajinasi,
    StudioClay,
    PabrikMainan,
    RumahImpian,
    TamanPelangi,
    LapanganNusantara,
    SanggarBudaya,
    RumahMusik,
    DapurKreatif,
    GaleriKarya,
    CreativePlayground,
    CreditsParade
}

public enum InstrumentKind
{
    Angklung,
    Gamelan,
    Kendang,
    Kolintang,
    Suling,
    Rebana,
    Piano,
    Xylophone
}

public enum UiSfxKind
{
    ButtonPop,
    Sparkle,
    PaintDab,
    WaterSplash,
    OrigamiFold,
    SeedDrop,
    Fanfare,
    CameraClick
}

public sealed record StudioMetadata(
    StudioKind Kind,
    string Id,
    string TitleKey,
    string SubtitleKey,
    string TipKey,
    string ChallengeKey,
    CompanionId Companion,
    string AccentHex,
    string SoftBgHex,
    float MapX,
    float MapY,
    string CategoryKey,
    string IconKey);

public sealed record CompanionProfile(
    CompanionId Id,
    string Name,
    string SpriteKey,
    string AccentHex,
    string RoleKey,
    string GreetingKey,
    string[] FunFactKeys);

public sealed class CreationRecord
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "drawing";
    public StudioKind Studio { get; set; } = StudioKind.RumahLukis;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Width { get; set; } = 800;
    public int Height { get; set; } = 560;
    public string AssetFile { get; set; } = string.Empty;
    public string ThumbnailFile { get; set; } = string.Empty;
    public string StoryNote { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public List<string> ReusableAs { get; set; } = new();
    public string? CustomDataJson { get; set; }
}

public sealed record AchievementDefinition(
    string Id,
    string TitleKey,
    string DescKey,
    string AccentHex,
    StudioKind RelatedStudio);

public sealed class UserProfileState
{
    public int CreativeStars { get; set; }
    public HashSet<string> UnlockedAchievements { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<StudioKind> VisitedStudios { get; set; } = new();
    public string? ActiveFabricCreationId { get; set; }
    public string? ActiveWallArtCreationId { get; set; }
    public string? ActiveKiteArtCreationId { get; set; }
    public string? ActiveSoundtrackCreationId { get; set; }
    public ParentSettings Settings { get; set; } = new();
    public int TotalPlayMinutesToday { get; set; }
    public string LastPlayDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
}

public sealed class ParentSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.Indonesian;
    public AgeTier AgeTier { get; set; } = AgeTier.Ages7To9;
    public PlayMode PlayMode { get; set; } = PlayMode.FreePlay;
    public int DailyLimitMinutes { get; set; } = 45;
    public bool AllowExport { get; set; } = true;
    public bool SoundEnabled { get; set; } = true;
    public float SfxVolume { get; set; } = 0.85f;
    public float MusicVolume { get; set; } = 0.70f;
}

public sealed class MusicSequenceData
{
    public InstrumentKind Instrument { get; set; } = InstrumentKind.Angklung;
    public int Bpm { get; set; } = 108;
    public int Steps { get; set; } = 8;
    public int Rows { get; set; } = 6;
    public bool[] Grid { get; set; } = new bool[48];
}
