using System.Numerics;
using Blitz.Net;
using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Audio;
using Kreasiku.Core.Catalog;
using Kreasiku.Core.Localization;
using Kreasiku.Core.Models;
using Kreasiku.Core.Persistence;
using Kreasiku.Engine.Assets;
using Kreasiku.Engine.Canvas;
using Kreasiku.Engine.Scenes;
using Kreasiku.Engine.Vfx;

namespace Kreasiku.Engine;

/// <summary>
/// Main Blitz.Net 2D Game host powering Kampung Pelangi, all 15 creative studios,
/// Creative Playground, VFX particles, sprite-gen animations, and Side-Scrolling Credits.
/// </summary>
public sealed class KreasikuBlitzGame : Game
{
    public const int LogicalWidth = 1280;
    public const int LogicalHeight = 720;

    private readonly Dictionary<StudioKind, IKreasikuScene> _scenes = new();
    private readonly SceneRuntimeContext _ctx;
    private IKreasikuScene _activeScene;

    public KreasikuAssetCache AssetCache { get; }
    public KreasikuVfxManager Vfx { get; }
    public NusantaraAudioService Audio { get; }
    public CreationRepository Repository { get; }
    public LocalizationService Localization { get; }

    public StudioKind ActiveStudio => _activeScene.Kind;
    public SceneRuntimeContext Context => _ctx;

    public event EventHandler<StudioKind>? StudioChanged;
    public event EventHandler<string>? ToastRequested;
    public event EventHandler<string>? CompanionSpeechRequested;
    public event EventHandler<CreationRecord>? CreationSaved;

    public KreasikuBlitzGame(
        NusantaraAudioService audio,
        CreationRepository repository,
        LocalizationService localization,
        string? spritesDir = null,
        Func<string, Stream?>? spriteStreamProvider = null)
        : base(new GameSettings
        {
            Title = "Kreasiku: Dunia Imajinasi Anak Nusantara",
            Width = LogicalWidth,
            Height = LogicalHeight,
            ClearColor = Color.FromHex("#FDFBF5")
        })
    {
        Audio = audio;
        Repository = repository;
        Localization = localization;

        AssetCache = new KreasikuAssetCache(spritesDir, spriteStreamProvider);
        Vfx = new KreasikuVfxManager(AssetCache, capacity: 512);

        _ctx = new SceneRuntimeContext
        {
            Width = LogicalWidth,
            Height = LogicalHeight,
            Assets = AssetCache,
            Vfx = Vfx,
            Audio = Audio,
            Repository = Repository,
            Localization = Localization,
            RequestNavigate = NavigateTo,
            RequestToast = msg => ToastRequested?.Invoke(this, msg),
            RequestCompanionSpeech = msg => CompanionSpeechRequested?.Invoke(this, msg)
        };

        RegisterAllScenes();
        _activeScene = _scenes[StudioKind.KampungPelangi];
        _activeScene.OnEnter(_ctx);
    }

    private void RegisterAllScenes()
    {
        IKreasikuScene[] all =
        [
            new KampungPelangiScene(),
            new DrawingAndColoringScene(isColoringMode: false),
            new DrawingAndColoringScene(isColoringMode: true),
            new OrigamiScene(),
            new CraftWorkshopScene(isToyFactory: false),
            new DollFashionScene(),
            new SandCastleScene(),
            new ClayStudioScene(),
            new CraftWorkshopScene(isToyFactory: true),
            new DreamHouseScene(),
            new RainbowGardenScene(),
            new TraditionalGamesScene(),
            new CulturalCraftsScene(),
            new MusicStudioScene(),
            new CreativeKitchenScene(),
            new CreativePlaygroundScene(),
            new CreditsParadeScene()
        ];

        foreach (var s in all) _scenes[s.Kind] = s;
    }

    public void NavigateTo(StudioKind kind)
    {
        if (kind == StudioKind.GaleriKarya)
        {
            StudioChanged?.Invoke(this, StudioKind.GaleriKarya);
            return;
        }
        if (!_scenes.TryGetValue(kind, out var next))
            next = _scenes[StudioKind.KampungPelangi];

        _activeScene = next;
        Vfx.Clear();
        _activeScene.OnEnter(_ctx);
        Repository.RecordStudioVisit(kind);
        StudioChanged?.Invoke(this, kind);
    }

    public IReadOnlyList<SceneOptionDescriptor> GetCurrentSubOptions() => _activeScene.GetSubOptions();
    public int SelectedSubOption => _activeScene.SelectedSubOption;

    public void SelectSubOption(int index) => _activeScene.SelectSubOption(_ctx, index);
    public void TriggerPrimaryAction() => _activeScene.TriggerPrimaryAction(_ctx);
    public void Undo() => _activeScene.Undo(_ctx);
    public void Redo() => _activeScene.Redo(_ctx);
    public void Clear() => _activeScene.Clear(_ctx);

    public void SetSelectedHexColor(string hex)
    {
        _ctx.SelectedColor = Color.FromHex(hex);
        Audio.PlaySfx(UiSfxKind.ButtonPop, 0.45f, 1.08f);
    }

    public void SetBrush(BrushKind brush)
    {
        _ctx.ActiveBrush = brush;
        Audio.PlaySfx(UiSfxKind.ButtonPop, 0.45f);
    }

    public void SetStamp(StampKind stamp)
    {
        _ctx.ActiveStamp = stamp;
        _ctx.ActiveBrush = BrushKind.Stamp;
        Audio.PlaySfx(UiSfxKind.ButtonPop, 0.45f);
    }

    public void SetBrushSize(int size) => _ctx.BrushSize = Math.Clamp(size, 4, 34);

    public CreationRecord SaveCurrentCreation(string? customName = null)
    {
        var meta = KampungCatalog.GetStudio(_activeScene.Kind);
        string title = string.IsNullOrWhiteSpace(customName)
            ? $"{Localization.T(meta.TitleKey)} #{Repository.Creations.Count + 1}"
            : customName.Trim();

        // Ensure framebuffer is up to date if capturing directly from viewport
        var tex = _activeScene.CaptureArtworkTexture(Framebuffer) ?? Framebuffer.Clone();
        var rec = Repository.SaveTextureCreation(
            title,
            _activeScene.Kind,
            _activeScene.Kind.ToString().ToLowerInvariant(),
            tex,
            _activeScene.GetReusableTags(),
            storyNote: Localization.T(meta.SubtitleKey),
            customDataJson: _activeScene.GetCustomCreationJson());

        Audio.PlaySfx(UiSfxKind.Fanfare, 0.8f);
        Vfx.SpawnConfetti(new Vector2(LogicalWidth * 0.5f, LogicalHeight * 0.36f), 48);
        ToastRequested?.Invoke(this, $"{Localization.T("action.saved")} ({title})");
        CreationSaved?.Invoke(this, rec);
        return rec;
    }

    public void PaintDemoArtwork()
    {
        if (_activeScene is DrawingAndColoringScene dc)
            dc.PaintDemoShowcase(_ctx);
    }

    protected override void Update(in GameTime time)
    {
        base.Update(in time);
        float dt = MathF.Min(0.05f, time.Delta);
        _activeScene.Update(_ctx, Input, dt, time.Total);
        Vfx.Update(dt);
    }

    protected override void Draw(in GameTime time)
    {
        base.Draw(in time);
        Batch.Begin(Framebuffer);
        _activeScene.Draw(_ctx, Batch, time.Total);
        Vfx.Draw(Batch);
        Batch.End();
    }
}
