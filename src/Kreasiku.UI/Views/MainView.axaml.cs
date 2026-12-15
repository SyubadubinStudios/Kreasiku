using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Blitz.Net.Audio;
using Kreasiku.Core.Audio;
using Kreasiku.Core.Catalog;
using Kreasiku.Core.Localization;
using Kreasiku.Core.Models;
using Kreasiku.Core.Persistence;
using Kreasiku.Core.Services;
using Kreasiku.Engine;
using Kreasiku.Engine.Canvas;

namespace Kreasiku.UI.Views;

public sealed partial class MainView : UserControl
{
    private readonly LocalizationService _loc = new();
    private readonly CreationRepository _repo;
    private readonly NusantaraAudioService _audio;
    private readonly ParentGateService _parentGate = new();
    private readonly KreasikuBlitzGame _game;

    private readonly Dictionary<StudioKind, Button> _studioButtons = new();
    private readonly Dictionary<string, Button> _swatchButtons = new();
    private readonly Dictionary<CompanionId, Bitmap> _mascotAvatars = new();

    private ParentGateChallenge? _activeChallenge;
    private DispatcherTimer? _toastTimer;
    private string _selectedColorHex = "#E55A43";
    private bool _shutdown;
    private bool _compactPhoneMode;
    private bool _userToggledDrawer;

    public MainView() : this(null, null) { }

    public MainView(Func<AudioMixer, IAudioOutput>? audioOutputFactory, string? customStorageRoot)
    {
        InitializeComponent();

        _repo = new CreationRepository(customStorageRoot);
        _loc.CurrentLanguage = _repo.Profile.Settings.Language;
        _audio = new NusantaraAudioService(audioOutputFactory)
        {
            SoundEnabled = _repo.Profile.Settings.SoundEnabled,
            SfxVolume = _repo.Profile.Settings.SfxVolume,
            MusicVolume = _repo.Profile.Settings.MusicVolume
        };

        // Load sprite-gen idle sheets & Rodin backdrops directly from Avalonia embedded resources
        // so Windows single-file, Linux, macOS, and Android APK work identically with zero missing files!
        _game = new KreasikuBlitzGame(_audio, _repo, _loc, spriteStreamProvider: OpenSpriteResource);
        GameViewport.Game = _game;

        _game.StudioChanged += (_, kind) => Dispatcher.UIThread.Post(() => OnStudioChanged(kind));
        _game.ToastRequested += (_, msg) => Dispatcher.UIThread.Post(() => ShowToast(msg));
        _game.CompanionSpeechRequested += (_, msg) => Dispatcher.UIThread.Post(() => TxtCompanionTip.Text = msg);
        _repo.Changed += (_, _) => Dispatcher.UIThread.Post(RefreshStarsAndProfile);
        _loc.LanguageChanged += (_, _) => Dispatcher.UIThread.Post(ApplyLocalization);

        LoadArtBitmaps();
        BuildStudioDrawer();
        BuildColorSwatches();
        BuildBrushToolbar();
        ApplyLocalization();
        OnStudioChanged(StudioKind.KampungPelangi);
        RefreshStarsAndProfile();
        SetSplashVisible(true);

        SizeChanged += (_, e) => ApplyResponsiveLayout(e.NewSize);
        AttachedToVisualTree += (_, _) =>
        {
            ApplyResponsiveLayout(Bounds.Size);
            Dispatcher.UIThread.Post(() => BtnSplashEnter.Focus());
        };
    }

    private void SetSplashVisible(bool visible)
    {
        SplashOverlay.IsVisible = visible;
        MainWorkspaceGrid.IsEnabled = !visible;
        if (visible) Dispatcher.UIThread.Post(() => BtnSplashEnter.Focus());
    }

    private void ApplyResponsiveLayout(Size size)
    {
        if (size.Width <= 0 || size.Height <= 0) return;
        bool compact = size.Height < 560 || size.Width < 960;
        _compactPhoneMode = compact;

        MainWorkspaceGrid.Margin = compact ? new Thickness(6, 4, 6, 5) : new Thickness(12, 8, 12, 10);
        FluidIslandNav.Margin = compact ? new Thickness(0, 0, 0, 5) : new Thickness(0, 0, 0, 8);
        BottomToolDock.Margin = compact ? new Thickness(0, 5, 0, 0) : new Thickness(0, 8, 0, 0);
        LblDrawerToggle.IsVisible = compact;
        CompanionBubble.MaxWidth = compact ? 310 : 420;
        CompanionBubble.IsVisible = !compact;
        TxtBrandSub.IsVisible = !compact;
        TxtActiveStudioSub.IsVisible = !compact;
        StudioHeaderBanner.Padding = compact ? new Thickness(10, 5) : new Thickness(12, 8);
        StudioHeaderBanner.Margin = compact ? new Thickness(8, 6) : new Thickness(14, 12);
        ApplyNavLabels();

        if (!_userToggledDrawer)
            StudioDrawerContainer.IsVisible = !compact;
    }

    private void ApplyNavLabels()
    {
        bool isId = _loc.CurrentLanguage == AppLanguage.Indonesian;
        if (_compactPhoneMode)
        {
            LblNavWorld.Text = isId ? "Peta" : "Map";
            LblNavPlayground.Text = isId ? "Main" : "Play";
            LblNavGallery.Text = isId ? "Galeri" : "Gallery";
            LblNavCredits.Text = isId ? "Kredit" : "Credits";
            LblNavParent.IsVisible = false;
        }
        else
        {
            LblNavWorld.Text = _loc.T("nav.world");
            LblNavPlayground.Text = _loc.T("nav.playground");
            LblNavGallery.Text = _loc.T("nav.gallery");
            LblNavCredits.Text = _loc.T("nav.credits");
            LblNavParent.IsVisible = true;
            LblNavParent.Text = _loc.T("nav.parent");
        }
    }

    public void Shutdown()
    {
        if (_shutdown) return;
        _shutdown = true;
        _toastTimer?.Stop();
        _game.Dispose();
        _audio.Dispose();
    }

    private static Stream? OpenSpriteResource(string fileName)
    {
        var uri = new Uri($"avares://Kreasiku.UI/Assets/Sprites/{fileName}");
        return AssetLoader.Exists(uri) ? AssetLoader.Open(uri) : null;
    }

    private void LoadArtBitmaps()
    {
        ImgHeroSplash.Source = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/hero_splash.png");
        _mascotAvatars[CompanionId.Kiki] = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/mascot_kiki.png");
        _mascotAvatars[CompanionId.Bimo] = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/mascot_bimo.png");
        _mascotAvatars[CompanionId.Naya] = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/mascot_naya.png");
        _mascotAvatars[CompanionId.Lala] = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/mascot_lala.png");
        _mascotAvatars[CompanionId.Jaka] = LoadAvaloniaBitmap("avares://Kreasiku.UI/Assets/Art/mascot_jaka.png");

        ImgHeroKiki.Source = _mascotAvatars[CompanionId.Kiki];
        ImgHeroBimo.Source = _mascotAvatars[CompanionId.Bimo];
        ImgHeroNaya.Source = _mascotAvatars[CompanionId.Naya];
        ImgHeroLala.Source = _mascotAvatars[CompanionId.Lala];
        ImgHeroJaka.Source = _mascotAvatars[CompanionId.Jaka];
    }

    private static Bitmap LoadAvaloniaBitmap(string uri)
    {
        using var stream = AssetLoader.Open(new Uri(uri));
        return new Bitmap(stream);
    }

    private void BuildStudioDrawer()
    {
        StudioDrawerList.Children.Clear();
        _studioButtons.Clear();

        AddStudioDrawerItem(KampungCatalog.HubWorld, 0);
        foreach (var (s, idx) in KampungCatalog.Studios.Select((s, i) => (s, i + 1)))
            AddStudioDrawerItem(s, idx);
    }

    private void AddStudioDrawerItem(StudioMetadata meta, int number)
    {
        var accentBrush = SolidColorBrush.Parse(meta.AccentHex);
        var softBrush = SolidColorBrush.Parse(meta.SoftBgHex);

        var dot = new Border
        {
            Width = 26,
            Height = 26,
            CornerRadius = new CornerRadius(9),
            Background = softBrush,
            BorderBrush = accentBrush,
            BorderThickness = new Thickness(1.2),
            Child = new TextBlock
            {
                Text = number == 0 ? "KP" : number.ToString(),
                FontSize = 10.5,
                FontWeight = FontWeight.Bold,
                Foreground = accentBrush,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        var titleBlock = new TextBlock
        {
            Text = _loc.T(meta.TitleKey),
            FontSize = 12,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Tag = meta.TitleKey
        };

        var stack = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 9,
            VerticalAlignment = VerticalAlignment.Center
        };
        stack.Children.Add(dot);
        stack.Children.Add(titleBlock);

        var btn = new Button { Content = stack, Tag = meta.Kind };
        btn.Classes.Add("studio-tile");
        btn.Click += (_, _) =>
        {
            _audio.PlaySfx(UiSfxKind.ButtonPop, 0.65f);
            SetSplashVisible(false);
            if (_compactPhoneMode) StudioDrawerContainer.IsVisible = false;
            if (meta.Kind == StudioKind.GaleriKarya)
                OpenGalleryOverlay();
            else
            {
                GalleryOverlay.IsVisible = false;
                _game.NavigateTo(meta.Kind);
            }
        };

        _studioButtons[meta.Kind] = btn;
        StudioDrawerList.Children.Add(btn);
    }

    private void BuildColorSwatches()
    {
        ColorSwatchBar.Children.Clear();
        _swatchButtons.Clear();

        foreach (var hex in KampungCatalog.NusantaraPalette)
        {
            var btn = new Button
            {
                Background = SolidColorBrush.Parse(hex),
                Tag = hex
            };
            btn.Classes.Add("swatch-btn");
            if (hex == _selectedColorHex) btn.Classes.Add("selected");
            btn.Click += (_, _) => SelectSwatch(hex);
            _swatchButtons[hex] = btn;
            ColorSwatchBar.Children.Add(btn);
        }
    }

    private void SelectSwatch(string hex)
    {
        _selectedColorHex = hex;
        foreach (var kv in _swatchButtons)
            kv.Value.Classes.Set("selected", kv.Key == hex);
        _game.SetSelectedHexColor(hex);
    }

    private void BuildBrushToolbar()
    {
        BrushToolBar.Children.Clear();
        (BrushKind Kind, string Key)[] brushes =
        [
            (BrushKind.Pencil, "tool.pencil"),
            (BrushKind.Crayon, "tool.crayon"),
            (BrushKind.Marker, "tool.marker"),
            (BrushKind.Watercolor, "tool.watercolor"),
            (BrushKind.Rainbow, "tool.rainbow"),
            (BrushKind.Glitter, "tool.glitter"),
            (BrushKind.Symmetry, "tool.symmetry"),
            (BrushKind.MagicFill, "tool.fill"),
            (BrushKind.Stamp, "tool.stamp"),
            (BrushKind.Eraser, "tool.eraser")
        ];

        foreach (var (kind, key) in brushes)
        {
            var btn = new Button
            {
                Content = _loc.T(key),
                Tag = kind,
                Padding = new Thickness(10, 5),
                FontSize = 11
            };
            btn.Classes.Add(_game.Context.ActiveBrush == kind ? "pill-active" : "pill-soft");
            btn.Click += (_, _) =>
            {
                _game.SetBrush(kind);
                RefreshBrushSelection();
            };
            BrushToolBar.Children.Add(btn);
        }
    }

    private void RefreshBrushSelection()
    {
        foreach (var child in BrushToolBar.Children.OfType<Button>())
        {
            bool active = child.Tag is BrushKind k && k == _game.Context.ActiveBrush;
            child.Classes.Set("pill-active", active);
            child.Classes.Set("pill-soft", !active);
        }
    }

    private void RebuildSubOptionsBar()
    {
        SubOptionBar.Children.Clear();
        var options = _game.GetCurrentSubOptions();
        int selected = _game.SelectedSubOption;
        bool isId = _loc.CurrentLanguage == AppLanguage.Indonesian;

        foreach (var opt in options)
        {
            var btn = new Button
            {
                Content = isId ? opt.LabelId : opt.LabelEn,
                Tag = opt.Index
            };
            btn.Classes.Add(opt.Index == selected ? "pill-active" : "pill-soft");
            btn.Click += (_, _) =>
            {
                _game.SelectSubOption(opt.Index);
                RebuildSubOptionsBar();
            };
            SubOptionBar.Children.Add(btn);
        }
    }

    private void OnStudioChanged(StudioKind kind)
    {
        if (kind == StudioKind.GaleriKarya)
        {
            OpenGalleryOverlay();
            return;
        }

        GalleryOverlay.IsVisible = false;
        var meta = KampungCatalog.GetStudio(kind);
        var comp = KampungCatalog.GetCompanion(meta.Companion);

        TxtActiveStudioTitle.Text = _loc.T(meta.TitleKey);
        TxtActiveStudioSub.Text = _loc.T(meta.SubtitleKey);
        StudioAccentDot.Background = SolidColorBrush.Parse(meta.AccentHex);

        TxtCompanionName.Text = comp.Name;
        TxtCompanionName.Foreground = SolidColorBrush.Parse(comp.AccentHex);
        TxtCompanionRole.Text = _loc.T(comp.RoleKey);
        TxtCompanionTip.Text = _loc.T(meta.TipKey);
        if (_mascotAvatars.TryGetValue(comp.Id, out var avatar))
            ImgCompanionAvatar.Source = avatar;

        foreach (var kv in _studioButtons)
            kv.Value.Classes.Set("selected", kv.Key == kind);

        UpdateTopNavPills(kind);
        RebuildSubOptionsBar();
        RefreshBrushSelection();

        bool isRasterBrushStudio = kind is StudioKind.RumahLukis or StudioKind.StudioWarna or StudioKind.SanggarBudaya;
        bool isColorStudio = kind is not (StudioKind.KampungPelangi or StudioKind.CreditsParade or StudioKind.RumahMusik);
        PaletteAndBrushRow.IsVisible = isColorStudio;
        BrushToolBar.IsVisible = isRasterBrushStudio;
        BrushSizePanel.IsVisible = isRasterBrushStudio || kind == StudioKind.StudioClay;
        BtnUndo.IsVisible = kind is StudioKind.RumahLukis or StudioKind.StudioWarna or StudioKind.SanggarBudaya or StudioKind.PantaiImajinasi or StudioKind.StudioClay or StudioKind.RumahImpian or StudioKind.DapurKreatif;
        BtnClear.IsVisible = kind is not (StudioKind.KampungPelangi or StudioKind.CreditsParade or StudioKind.CreativePlayground);
        BtnSaveCreation.IsVisible = kind is not (StudioKind.KampungPelangi or StudioKind.CreditsParade);

        LblPrimaryAction.Text = kind switch
        {
            StudioKind.KampungPelangi => _loc.T("nav.time"),
            StudioKind.RumahLukis => _loc.T("action.magic"),
            StudioKind.StudioWarna => _loc.T("tool.rainbow"),
            StudioKind.RumahOrigami => _loc.T("action.nextstep"),
            StudioKind.BengkelKreatif or StudioKind.PabrikMainan => _loc.T("action.launch"),
            StudioKind.SalonBoneka => _loc.T("action.fashionshow"),
            StudioKind.TamanPelangi => _loc.T("action.water"),
            StudioKind.RumahMusik => _loc.T("action.play"),
            StudioKind.CreditsParade => _loc.CurrentLanguage == AppLanguage.Indonesian ? "Kembang Api!" : "Fireworks!",
            _ => _loc.T("action.play")
        };
    }

    private void UpdateTopNavPills(StudioKind active)
    {
        SetNavState(BtnNavWorld, active == StudioKind.KampungPelangi && !GalleryOverlay.IsVisible);
        SetNavState(BtnNavPlayground, active == StudioKind.CreativePlayground && !GalleryOverlay.IsVisible);
        SetNavState(BtnNavGallery, GalleryOverlay.IsVisible);
        SetNavState(BtnNavCredits, active == StudioKind.CreditsParade && !GalleryOverlay.IsVisible);
    }

    private static void SetNavState(Button btn, bool active)
    {
        btn.Classes.Set("pill-active", active);
        btn.Classes.Set("pill-soft", !active);
    }

    private void ApplyLocalization()
    {
        ApplyNavLabels();
        TxtLangBadge.Text = _loc.CurrentLanguage == AppLanguage.Indonesian ? "ID" : "EN";

        TxtSplashEyebrow.Text = _loc.T("splash.eyebrow");
        TxtSplashTagline.Text = _loc.T("app.tagline");
        TxtSplashDesc.Text = _loc.T("splash.subtitle");
        LblSplashEnter.Text = _loc.T("splash.enter");
        LblSplashQuickDraw.Text = _loc.T("splash.quickdraw");
        TxtSplashCredit.Text = _loc.T("app.credit.line");
        LblSplashCredits.Text = _loc.T("nav.credits");
        TxtSplashLang.Text = _loc.CurrentLanguage == AppLanguage.Indonesian ? "Bahasa: Indonesia (Ubah ke EN)" : "Language: English (Switch to ID)";
        TxtBadge15.Text = _loc.CurrentLanguage == AppLanguage.Indonesian ? "15 Studio Terbuka Bebas" : "15 Open Creative Studios";
        TxtBadgeSafe.Text = _loc.CurrentLanguage == AppLanguage.Indonesian ? "100% Offline & Aman Anak" : "100% Offline & Kid-Safe";

        LblDrawerTitle.Text = _loc.CurrentLanguage == AppLanguage.Indonesian ? "15 Studio Kreatif" : "15 Creative Studios";
        LblUndo.Text = _loc.T("action.undo");
        LblClear.Text = _loc.T("action.clear");
        LblSaveCreation.Text = _loc.T("action.save");
        LblBrushSize.Text = _loc.T("tool.size");

        foreach (var btn in _studioButtons.Values)
        {
            if (btn.Content is StackPanel sp && sp.Children.Count >= 2 && sp.Children[1] is TextBlock tb && tb.Tag is string key)
                tb.Text = _loc.T(key);
        }

        TxtGalleryTitle.Text = _loc.T("studio.galeri.title");
        LblGalleryClose.Text = _loc.T("action.close");
        TxtAchievementsHeader.Text = _loc.T("gallery.achievements");
        TxtEmptyTitle.Text = _loc.T("gallery.empty.title");
        TxtEmptyDesc.Text = _loc.T("gallery.empty.desc");
        LblEmptyCta.Text = _loc.T("gallery.empty.cta");

        TxtGateTitle.Text = _loc.T("parent.gate.title");
        TxtGateDesc.Text = _loc.T("parent.gate.desc");
        LblGateCancel.Text = _loc.T("action.close");
        LblGateUnlock.Text = _loc.T("parent.gate.unlock");
        TxtDashTitle.Text = _loc.T("parent.dash.title");
        LblDashClose.Text = _loc.T("action.close");
        TxtDashSafe.Text = _loc.T("parent.dash.safe");
        LblDashAge.Text = _loc.T("parent.dash.age");
        LblDashSfx.Text = _loc.T("parent.dash.sfx");
        LblDashMusic.Text = _loc.T("parent.dash.music");
        ChkAllowExport.Content = _loc.T("parent.dash.export");
        TxtDashCredit.Text = _loc.T("app.credit.line");
        TxtDashStorage.Text = $"Local Data: {_repo.RootDirectory}";

        BuildBrushToolbar();
        OnStudioChanged(_game.ActiveStudio);
        if (GalleryOverlay.IsVisible) PopulateGalleryContent();
    }

    private void RefreshStarsAndProfile()
    {
        TxtStarsCount.Text = _repo.Profile.CreativeStars.ToString();
        TxtGalleryStars.Text = $"{_repo.Profile.CreativeStars} {_loc.T("gallery.stars")}";
        if (GalleryOverlay.IsVisible) PopulateGalleryContent();
    }

    private void ShowToast(string message)
    {
        TxtToastMessage.Text = message;
        ToastBanner.IsVisible = true;
        _toastTimer?.Stop();
        _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.2) };
        _toastTimer.Tick += (_, _) =>
        {
            ToastBanner.IsVisible = false;
            _toastTimer.Stop();
        };
        _toastTimer.Start();
    }

    private void OpenGalleryOverlay()
    {
        SetSplashVisible(false);
        ParentOverlay.IsVisible = false;
        GalleryOverlay.IsVisible = true;
        UpdateTopNavPills(StudioKind.GaleriKarya);
        PopulateGalleryContent();
    }

    private void PopulateGalleryContent()
    {
        TxtGalleryStars.Text = $"{_repo.Profile.CreativeStars} {_loc.T("gallery.stars")}";

        AchievementBadgePanel.Children.Clear();
        foreach (var ach in KampungCatalog.Achievements)
        {
            bool unlocked = _repo.Profile.UnlockedAchievements.Contains(ach.Id);
            var pill = new Border
            {
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(11, 5),
                Margin = new Thickness(0, 0, 6, 6),
                Background = unlocked ? SolidColorBrush.Parse(ach.AccentHex) : SolidColorBrush.Parse("#EDE4D6"),
                Child = new TextBlock
                {
                    Text = _loc.T(ach.TitleKey),
                    FontSize = 11,
                    FontWeight = FontWeight.SemiBold,
                    Foreground = unlocked ? SolidColorBrush.Parse("#FFFDF8") : SolidColorBrush.Parse("#948477")
                }
            };
            ToolTip.SetTip(pill, _loc.T(ach.DescKey));
            AchievementBadgePanel.Children.Add(pill);
        }

        CreationCardsPanel.Children.Clear();
        bool empty = _repo.Creations.Count == 0;
        GalleryEmptyState.IsVisible = empty;
        GalleryScroll.IsVisible = !empty;

        foreach (var rec in _repo.Creations)
            CreationCardsPanel.Children.Add(BuildCreationCard(rec));
    }

    private Control BuildCreationCard(CreationRecord rec)
    {
        var thumbPath = _repo.GetThumbnailFullPath(rec);
        Control preview = File.Exists(thumbPath)
            ? new Image { Source = new Bitmap(thumbPath), Height = 128, Stretch = Stretch.UniformToFill }
            : new Border { Height = 128, Background = SolidColorBrush.Parse("#F4ECE0") };

        var actions = new WrapPanel { Orientation = Orientation.Horizontal };
        if (rec.ReusableAs.Contains("doll_fabric"))
            actions.Children.Add(MakeBridgeButton(_loc.T("action.use_fabric"), () => { _repo.SetCrossGameSlot("doll_fabric", rec.Id); ShowToast(_loc.T("action.use_fabric")); }));
        if (rec.ReusableAs.Contains("wall_decoration"))
            actions.Children.Add(MakeBridgeButton(_loc.T("action.use_wall"), () => { _repo.SetCrossGameSlot("wall_decoration", rec.Id); ShowToast(_loc.T("action.use_wall")); }));
        if (rec.ReusableAs.Contains("kite_sail"))
            actions.Children.Add(MakeBridgeButton(_loc.T("action.use_kite"), () => { _repo.SetCrossGameSlot("kite_sail", rec.Id); ShowToast(_loc.T("action.use_kite")); }));
        if (rec.ReusableAs.Contains("soundtrack"))
            actions.Children.Add(MakeBridgeButton(_loc.T("action.use_music"), () => { _repo.SetCrossGameSlot("soundtrack", rec.Id); ShowToast(_loc.T("action.use_music")); }));

        if (_repo.Profile.Settings.AllowExport)
        {
            actions.Children.Add(MakeBridgeButton(_loc.T("action.export"), () =>
            {
                var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Kreasiku");
                var exported = _repo.ExportCreationPng(rec.Id, outDir);
                if (exported is not null) ShowToast($"PNG: {Path.GetFileName(exported)}");
            }));
        }

        var cardBody = new StackPanel { Spacing = 7 };
        cardBody.Children.Add(new Border
        {
            CornerRadius = new CornerRadius(13),
            ClipToBounds = true,
            BorderBrush = SolidColorBrush.Parse("#E6D9C5"),
            BorderThickness = new Thickness(1),
            Child = preview
        });
        cardBody.Children.Add(new TextBlock { Text = rec.Name, FontWeight = FontWeight.Bold, FontSize = 13.5, TextTrimming = TextTrimming.CharacterEllipsis });
        cardBody.Children.Add(new TextBlock { Text = rec.CreatedAt.ToLocalTime().ToString("dd MMM yyyy · HH:mm"), FontSize = 10.5, Foreground = SolidColorBrush.Parse("#948477") });
        cardBody.Children.Add(actions);

        var core = new Border { Padding = new Thickness(11), Child = cardBody };
        core.Classes.Add("bezel-core");

        var outer = new Border { Width = 250, Margin = new Thickness(0, 0, 12, 12), Child = core };
        outer.Classes.Add("bezel-outer");
        return outer;
    }

    private Button MakeBridgeButton(string text, Action onClick)
    {
        var b = new Button
        {
            Content = text,
            FontSize = 10,
            Padding = new Thickness(8, 4),
            Margin = new Thickness(0, 0, 5, 5)
        };
        b.Classes.Add("pill-soft");
        b.Click += (_, _) => { _audio.PlaySfx(UiSfxKind.Sparkle, 0.6f); onClick(); };
        return b;
    }

    private void OnToggleDrawerClick(object? s, RoutedEventArgs e)
    {
        _audio.PlaySfx(UiSfxKind.ButtonPop, 0.55f);
        _userToggledDrawer = true;
        StudioDrawerContainer.IsVisible = !StudioDrawerContainer.IsVisible;
    }

    private void OnBrandHomeClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.ButtonPop); SetSplashVisible(true); }
    private void OnSplashEnterClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.Fanfare, 0.65f); SetSplashVisible(false); _game.NavigateTo(StudioKind.KampungPelangi); }
    private void OnSplashQuickDrawClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.Sparkle, 0.7f); SetSplashVisible(false); _game.NavigateTo(StudioKind.RumahLukis); }
    private void OnSplashCreditsClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.Fanfare, 0.7f); SetSplashVisible(false); _game.NavigateTo(StudioKind.CreditsParade); }

    private void OnNavWorldClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.ButtonPop); SetSplashVisible(false); GalleryOverlay.IsVisible = false; _game.NavigateTo(StudioKind.KampungPelangi); }
    private void OnNavPlaygroundClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.ButtonPop); SetSplashVisible(false); GalleryOverlay.IsVisible = false; _game.NavigateTo(StudioKind.CreativePlayground); }
    private void OnNavGalleryClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.ButtonPop); OpenGalleryOverlay(); }
    private void OnNavCreditsClick(object? s, RoutedEventArgs e) { _audio.PlaySfx(UiSfxKind.Sparkle); SetSplashVisible(false); GalleryOverlay.IsVisible = false; _game.NavigateTo(StudioKind.CreditsParade); }

    private void OnToggleLanguageClick(object? s, RoutedEventArgs e)
    {
        _audio.PlaySfx(UiSfxKind.ButtonPop);
        _loc.ToggleLanguage();
        _repo.Profile.Settings.Language = _loc.CurrentLanguage;
        _repo.SaveSettings();
    }

    private void OnToggleAudioClick(object? s, RoutedEventArgs e)
    {
        _audio.SoundEnabled = !_audio.SoundEnabled;
        _repo.Profile.Settings.SoundEnabled = _audio.SoundEnabled;
        _repo.SaveSettings();
        BtnAudioToggle.Opacity = _audio.SoundEnabled ? 1.0 : 0.45;
    }

    private void OnUndoClick(object? s, RoutedEventArgs e) => _game.Undo();
    private void OnClearClick(object? s, RoutedEventArgs e) => _game.Clear();
    private void OnPrimaryActionClick(object? s, RoutedEventArgs e) => _game.TriggerPrimaryAction();
    private void OnSaveCreationClick(object? s, RoutedEventArgs e) => _game.SaveCurrentCreation();
    private void OnBrushSizeChanged(object? s, RangeBaseValueChangedEventArgs e) => _game?.SetBrushSize((int)e.NewValue);
    private void OnCloseGalleryClick(object? s, RoutedEventArgs e) { GalleryOverlay.IsVisible = false; UpdateTopNavPills(_game.ActiveStudio); }
    private void OnEmptyOpenDrawingClick(object? s, RoutedEventArgs e) { GalleryOverlay.IsVisible = false; _game.NavigateTo(StudioKind.RumahLukis); }

    private void OnOpenParentGateClick(object? s, RoutedEventArgs e)
    {
        _audio.PlaySfx(UiSfxKind.ButtonPop);
        _activeChallenge = _parentGate.CreateChallenge();
        TxtGateQuestion.Text = _activeChallenge.Question;
        InputGateAnswer.Text = "";
        TxtGateError.IsVisible = false;
        ParentGatePanel.IsVisible = true;
        ParentDashPanel.IsVisible = false;
        ParentOverlay.IsVisible = true;
    }

    private void OnVerifyParentGateClick(object? s, RoutedEventArgs e)
    {
        if (_activeChallenge is not null && ParentGateService.Verify(_activeChallenge, InputGateAnswer.Text))
        {
            _audio.PlaySfx(UiSfxKind.Sparkle, 0.7f);
            ParentGatePanel.IsVisible = false;
            ParentDashPanel.IsVisible = true;
            SliderSfxVol.Value = _repo.Profile.Settings.SfxVolume * 100;
            SliderMusicVol.Value = _repo.Profile.Settings.MusicVolume * 100;
            ChkAllowExport.IsChecked = _repo.Profile.Settings.AllowExport;
            RefreshAgeButtons();
        }
        else
        {
            TxtGateError.Text = _loc.T("parent.gate.wrong");
            TxtGateError.IsVisible = true;
        }
    }

    private void OnCloseParentOverlayClick(object? s, RoutedEventArgs e) => ParentOverlay.IsVisible = false;
    private void OnSelectAge46Click(object? s, RoutedEventArgs e) { _repo.Profile.Settings.AgeTier = AgeTier.Ages4To6; _repo.SaveSettings(); RefreshAgeButtons(); }
    private void OnSelectAge79Click(object? s, RoutedEventArgs e) { _repo.Profile.Settings.AgeTier = AgeTier.Ages7To9; _repo.SaveSettings(); RefreshAgeButtons(); }
    private void OnSelectAge1012Click(object? s, RoutedEventArgs e) { _repo.Profile.Settings.AgeTier = AgeTier.Ages10To12; _repo.SaveSettings(); RefreshAgeButtons(); }

    private void RefreshAgeButtons()
    {
        var tier = _repo.Profile.Settings.AgeTier;
        SetNavState(BtnAge46, tier == AgeTier.Ages4To6);
        SetNavState(BtnAge79, tier == AgeTier.Ages7To9);
        SetNavState(BtnAge1012, tier == AgeTier.Ages10To12);
    }

    private void OnVolumeChanged(object? s, RangeBaseValueChangedEventArgs e)
    {
        if (_audio is null || _repo is null) return;
        _audio.SfxVolume = (float)(SliderSfxVol.Value / 100.0);
        _audio.MusicVolume = (float)(SliderMusicVol.Value / 100.0);
        _repo.Profile.Settings.SfxVolume = _audio.SfxVolume;
        _repo.Profile.Settings.MusicVolume = _audio.MusicVolume;
        _repo.SaveSettings();
    }

    private void OnAllowExportChanged(object? s, RoutedEventArgs e)
    {
        _repo.Profile.Settings.AllowExport = ChkAllowExport.IsChecked ?? true;
        _repo.SaveSettings();
    }

    public async Task RunAutomatedScreenshotCaptureAsync(Control rootVisual, string outDir)
    {
        Directory.CreateDirectory(outDir);
        await Task.Delay(450);

        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "01-hero-splash.png"));

        SplashOverlay.IsVisible = false;
        _game.NavigateTo(StudioKind.KampungPelangi);
        await TickAndWaitAsync(24);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "02-kampung-pelangi.png"));

        _game.NavigateTo(StudioKind.RumahLukis);
        _game.SelectSubOption(3);
        _game.PaintDemoArtwork();
        _game.SetSelectedHexColor("#E55A43");
        _game.TriggerPrimaryAction();
        _game.SetSelectedHexColor("#2A82D9");
        _game.TriggerPrimaryAction();
        await TickAndWaitAsync(20);
        _game.SaveCurrentCreation("Lukisan Ajaib Pelangi");
        ToastBanner.IsVisible = false;
        await TickAndWaitAsync(8);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "03-rumah-lukis.png"));

        _game.NavigateTo(StudioKind.StudioWarna);
        _game.SelectSubOption(0);
        _game.SetSelectedHexColor("#F4A226");
        _game.TriggerPrimaryAction();
        await TickAndWaitAsync(16);
        _game.SaveCurrentCreation("Perahu Pinisi Pelangi");
        ToastBanner.IsVisible = false;
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "04-studio-warna.png"));

        _game.NavigateTo(StudioKind.LapanganNusantara);
        _game.SelectSubOption(0);
        ToastBanner.IsVisible = false;
        await TickAndWaitAsync(16);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "05-lapangan-congklak.png"));

        _game.NavigateTo(StudioKind.RumahMusik);
        _game.TriggerPrimaryAction();
        await TickAndWaitAsync(22);
        _game.SaveCurrentCreation("Melodi Angklung Ceria");
        ToastBanner.IsVisible = false;
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "06-rumah-musik.png"));

        _game.NavigateTo(StudioKind.SanggarBudaya);
        _game.SelectSubOption(2);
        _game.TriggerPrimaryAction();
        await TickAndWaitAsync(14);
        var batikRec = _game.SaveCurrentCreation("Batik Mega Mendung");
        _repo.SetCrossGameSlot("doll_fabric", batikRec.Id);
        ToastBanner.IsVisible = false;
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "07-sanggar-budaya.png"));

        _game.NavigateTo(StudioKind.SalonBoneka);
        _game.SelectSubOption(4);
        _game.TriggerPrimaryAction();
        ToastBanner.IsVisible = false;
        await TickAndWaitAsync(20);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "08-salon-boneka.png"));

        OpenGalleryOverlay();
        await Task.Delay(250);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "09-galeri-karya.png"));

        GalleryOverlay.IsVisible = false;
        ToastBanner.IsVisible = false;
        _game.NavigateTo(StudioKind.CreditsParade);
        await TickAndWaitAsync(510);
        _game.TriggerPrimaryAction();
        await TickAndWaitAsync(14);
        SaveVisualSnapshot(rootVisual, Path.Combine(outDir, "10-credits-parade.png"));
    }

    private async Task TickAndWaitAsync(int frames)
    {
        for (int i = 0; i < frames; i++)
            _game.Tick(1.0 / 60.0);
        GameViewport.InvalidateVisual();
        await Task.Delay(160);
    }

    private static void SaveVisualSnapshot(Control visual, string filePath)
    {
        var pixelSize = new PixelSize((int)Math.Max(1, visual.Bounds.Width), (int)Math.Max(1, visual.Bounds.Height));
        using var rtb = new RenderTargetBitmap(pixelSize, new Vector(96, 96));
        rtb.Render(visual);
        rtb.Save(filePath);
    }
}
