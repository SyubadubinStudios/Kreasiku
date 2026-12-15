using System.Numerics;
using System.Text.Json;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;
using Kreasiku.Engine.Canvas;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Salon Boneka: Inclusive Nusantara Doll Fashion Studio + Cross-Game Fabric Bridge + Live Fashion Show Runway!
/// </summary>
public sealed class DollFashionScene : IKreasikuScene
{
    public StudioKind Kind => StudioKind.SalonBoneka;
    public int SelectedSubOption { get; private set; }

    private static readonly Color[] SkinTones =
    [
        Color.FromHex("#F5D3B3"),
        Color.FromHex("#E4B48C"),
        Color.FromHex("#C68E63"),
        Color.FromHex("#9D6A46"),
        Color.FromHex("#734930")
    ];

    private static readonly Color[] HairColors =
    [
        Color.FromHex("#2B1F1A"),
        Color.FromHex("#5C3A21"),
        Color.FromHex("#9A5B25"),
        Color.FromHex("#E85583"),
        Color.FromHex("#2A82D9")
    ];

    private int _skinIdx = 1;
    private int _hairStyle;
    private int _hairColorIdx;
    private bool _useCustomFabric;
    private Texture2D? _customFabric;
    private bool _fashionShow;
    private float _showTime;
    private float _musicStepTimer;
    private int _musicStep;
    private MusicSequenceData? _soundtrack;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        RefreshCrossGameAssets(ctx);
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Kebaya Nusantara", "Nusantara Kebaya", "#E85583"),
        new(1, "Busana Bali", "Balinese Attire", "#F4A226"),
        new(2, "Songket Melayu", "Royal Songket", "#1D9A72"),
        new(3, "Tenun Dayak", "Dayak Woven", "#E55A43"),
        new(4, "Kain Karyaku!", "My Painted Cloth!", "#2A82D9")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 4);
        _useCustomFabric = SelectedSubOption == 4;
        if (_useCustomFabric) RefreshCrossGameAssets(ctx);
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.65f);
        ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f), ctx.SelectedColor, 16);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        _fashionShow = !_fashionShow;
        _showTime = 0f;
        if (_fashionShow)
        {
            RefreshCrossGameAssets(ctx);
            ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.8f);
            ctx.Repository.AwardCreativeStars(5, "desainer");
            ctx.Vfx.SpawnConfetti(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.28f), 48);
        }
    }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            // Interactive left-side customization buttons directly on studio mirror!
            if (new Rect(70, 175, 190, 56).Contains(m)) { _skinIdx = (_skinIdx + 1) % SkinTones.Length; ctx.Audio.PlaySfx(UiSfxKind.ButtonPop); }
            else if (new Rect(70, 248, 190, 56).Contains(m)) { _hairStyle = (_hairStyle + 1) % 4; ctx.Audio.PlaySfx(UiSfxKind.ButtonPop); }
            else if (new Rect(70, 321, 190, 56).Contains(m)) { _hairColorIdx = (_hairColorIdx + 1) % HairColors.Length; ctx.Audio.PlaySfx(UiSfxKind.ButtonPop); }
            else if (new Rect(70, 394, 190, 56).Contains(m)) { SelectSubOption(ctx, 4); }
        }

        if (_fashionShow)
        {
            _showTime += dt;
            if ((int)(_showTime * 6) % 5 == 0 && _showTime % 0.8f < dt)
                ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f + MathF.Sin(_showTime * 3f) * 140f, ctx.Height * 0.3f), Color.FromHex("#F7D154"), 5);

            // Play saved Rumah Musik soundtrack live during Fashion Show!
            if (_soundtrack is not null)
            {
                float stepDur = 60f / Math.Max(60, _soundtrack.Bpm) * 0.5f;
                _musicStepTimer += dt;
                if (_musicStepTimer >= stepDur)
                {
                    _musicStepTimer -= stepDur;
                    for (int row = 0; row < _soundtrack.Rows; row++)
                    {
                        if (_soundtrack.Grid[row * _soundtrack.Steps + _musicStep])
                            ctx.Audio.PlayNote(_soundtrack.Instrument, _soundtrack.Rows - 1 - row, 0.45f);
                    }
                    _musicStep = (_musicStep + 1) % _soundtrack.Steps;
                }
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Boutique studio or glamorous Fashion Show runway backdrop
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height),
            _fashionShow ? Color.FromHex("#241B2F") : Color.FromHex("#FDF6EE"), 0f);

        if (_fashionShow)
        {
            // Animated runway spotlights!
            float sweep = MathF.Sin((float)totalTime * 2.2f) * 120f;
            batch.FillTriangle(new Vector2(ctx.Width * 0.25f, 0), new Vector2(ctx.Width * 0.5f + sweep - 120, ctx.Height), new Vector2(ctx.Width * 0.5f + sweep + 60, ctx.Height), Color.FromHex("#FDE68A").WithAlpha(0.16f), 0.04f);
            batch.FillTriangle(new Vector2(ctx.Width * 0.75f, 0), new Vector2(ctx.Width * 0.5f - sweep - 60, ctx.Height), new Vector2(ctx.Width * 0.5f - sweep + 120, ctx.Height), Color.FromHex("#F9A8D4").WithAlpha(0.16f), 0.04f);
            // Runway floor
            batch.FillQuad(new Vector2(ctx.Width * 0.30f, ctx.Height * 0.70f), new Vector2(ctx.Width * 0.70f, ctx.Height * 0.70f),
                new Vector2(ctx.Width * 0.85f, ctx.Height), new Vector2(ctx.Width * 0.15f, ctx.Height), Color.FromHex("#F5E9D6"), 0.06f);
        }
        else
        {
            // Warm vanity mirror backdrop behind doll
            batch.FillCircle(new Vector2(ctx.Width * 0.54f, ctx.Height * 0.48f), 245f, Color.FromHex("#F7E5D0"), 0.04f);
            batch.FillCircle(new Vector2(ctx.Width * 0.54f, ctx.Height * 0.48f), 228f, Color.FromHex("#FFFDF8"), 0.05f);
            DrawStyleButton(batch, new Rect(70, 175, 190, 56), ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Warna Kulit" : "Skin Tone", SkinTones[_skinIdx]);
            DrawStyleButton(batch, new Rect(70, 248, 190, 56), ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Gaya Rambut" : "Hair Style", Color.FromHex("#E85583"));
            DrawStyleButton(batch, new Rect(70, 321, 190, 56), ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Warna Rambut" : "Hair Color", HairColors[_hairColorIdx]);
            DrawStyleButton(batch, new Rect(70, 394, 190, 56), ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Kain Karyaku" : "My Fabric", Color.FromHex("#2A82D9"));
        }

        // Draw Charming Customizable Nusantara Doll
        float bob = _fashionShow ? MathF.Abs(MathF.Sin((float)totalTime * 5.2f)) * -12f : MathF.Sin((float)totalTime * 2.2f) * 3f;
        float sway = _fashionShow ? MathF.Sin((float)totalTime * 2.6f) * 28f : 0f;
        var c = new Vector2((_fashionShow ? ctx.Width * 0.50f : ctx.Width * 0.54f) + sway, ctx.Height * 0.46f + bob);
        var skin = SkinTones[_skinIdx];
        var hair = HairColors[_hairColorIdx];
        var dressCol = ctx.SelectedColor;

        // Back hair
        if (_hairStyle == 0) batch.FillCircle(c + new Vector2(0, -108), 66f, hair, 0.14f);
        else if (_hairStyle == 1)
        {
            batch.FillCircle(c + new Vector2(-58, -90), 34f, hair, 0.14f);
            batch.FillCircle(c + new Vector2(58, -90), 34f, hair, 0.14f);
        }
        else if (_hairStyle == 2) batch.FillRect(new Rect(c.X - 60, c.Y - 135, 120, 130), hair, 0.14f);
        else batch.FillCircle(c + new Vector2(0, -162), 34f, hair, 0.14f);

        // Legs & arms
        batch.FillRect(new Rect(c.X - 28, c.Y + 128, 22, 82), skin, 0.16f);
        batch.FillRect(new Rect(c.X + 6, c.Y + 128, 22, 82), skin, 0.16f);
        batch.FillCircle(c + new Vector2(-17, 212), 14f, dressCol, 0.17f);
        batch.FillCircle(c + new Vector2(17, 212), 14f, dressCol, 0.17f);
        batch.DrawLine(c + new Vector2(-42, -24), c + new Vector2(-94, 34 + bob * 0.5f), skin, 16f, 0.16f);
        batch.DrawLine(c + new Vector2(42, -24), c + new Vector2(94, 34 - bob * 0.5f), skin, 16f, 0.16f);

        // Dress / Kebaya / Songket silhouette
        var skirtRect = new Rect(c.X - 78, c.Y + 18, 156, 126);
        batch.FillTriangle(c + new Vector2(0, -45), c + new Vector2(-88, 145), c + new Vector2(88, 145), dressCol, 0.18f);
        batch.FillRect(new Rect(c.X - 44, c.Y - 46, 88, 72), Color.Lerp(dressCol, Color.White, 0.2f), 0.19f);

        // Cross-Game Fabric Overlay! Drapes the child's actual Batik or Painting onto the doll's Nusantara cloth!
        if (_useCustomFabric && _customFabric is not null)
        {
            batch.Draw(new TextureRegion(_customFabric), new Rect(c.X - 62, c.Y + 26, 124, 114), Color.White, 0.21f);
            batch.DrawRect(new Rect(c.X - 62, c.Y + 26, 124, 114), Color.FromHex("#F7D154"), 3f, 0.22f);
        }
        else
        {
            // Authentic Nusantara decorative sash / gold songket hem
            batch.FillRect(new Rect(c.X - 72, c.Y + 120, 144, 14), Color.FromHex("#F7D154"), 0.21f);
            batch.DrawLine(c + new Vector2(-40, -40), c + new Vector2(48, 84), Color.FromHex("#F7D154"), 10f, 0.22f);
        }

        // Head & Joyful Face
        batch.FillCircle(c + new Vector2(0, -108), 54f, skin, 0.24f);
        batch.FillCircle(c + new Vector2(-20, -110), 6.5f, Color.FromHex("#231B15"), 0.26f);
        batch.FillCircle(c + new Vector2(20, -110), 6.5f, Color.FromHex("#231B15"), 0.26f);
        batch.FillCircle(c + new Vector2(-22, -112), 2.2f, Color.White, 0.27f);
        batch.FillCircle(c + new Vector2(18, -112), 2.2f, Color.White, 0.27f);
        // Rosy blush & warm smile
        batch.FillCircle(c + new Vector2(-32, -96), 8f, Color.FromHex("#F472B6").WithAlpha(0.45f), 0.25f);
        batch.FillCircle(c + new Vector2(32, -96), 8f, Color.FromHex("#F472B6").WithAlpha(0.45f), 0.25f);
        batch.DrawLine(c + new Vector2(-12, -88), c + new Vector2(12, -88), Color.FromHex("#B45309"), 3.5f, 0.26f);
        // Front bangs + Nusantara hibiscus / Bali crown
        batch.FillCircle(c + new Vector2(-24, -148), 26f, hair, 0.25f);
        batch.FillCircle(c + new Vector2(24, -148), 26f, hair, 0.25f);
        batch.FillCircle(c + new Vector2(36, -150), 13f, Color.FromHex("#E85583"), 0.28f);
        batch.FillCircle(c + new Vector2(36, -150), 5f, Color.FromHex("#F7D154"), 0.29f);
    }

    private void RefreshCrossGameAssets(SceneRuntimeContext ctx)
    {
        _customFabric = ctx.Repository.LoadCreationTexture(ctx.Repository.Profile.ActiveFabricCreationId);
        if (_customFabric is null)
        {
            var anyArt = ctx.Repository.Creations.FirstOrDefault(c => c.ReusableAs.Contains("doll_fabric"));
            if (anyArt is not null) _customFabric = ctx.Repository.LoadCreationTexture(anyArt.Id);
        }

        _soundtrack = null;
        var songRec = ctx.Repository.GetById(ctx.Repository.Profile.ActiveSoundtrackCreationId)
                      ?? ctx.Repository.Creations.FirstOrDefault(c => c.ReusableAs.Contains("soundtrack"));
        if (songRec?.CustomDataJson is not null)
        {
            try { _soundtrack = JsonSerializer.Deserialize<MusicSequenceData>(songRec.CustomDataJson); } catch { }
        }
    }

    private static void DrawStyleButton(SpriteBatch batch, Rect rect, string label, Color swatch)
    {
        batch.FillRect(new Rect(rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6), Color.FromHex("#E8DBC9"), 0.10f);
        batch.FillRect(rect, Color.FromHex("#FFFDF8"), 0.12f);
        batch.FillCircle(new Vector2(rect.X + 26, rect.Center.Y), 14f, swatch, 0.14f);
        batch.DrawString(BitmapFont.Default, label, new Vector2(rect.X + 50, rect.Center.Y - 6), Color.FromHex("#231B15"), 1.35f, 0.15f);
    }
}

/// <summary>
/// Sanggar Budaya: Interactive Batik Canting (saves directly as reusable Nusantara cloth!),
/// Wayang Bayangan articulated shadow theater, and Topeng Nusantara painting.
/// </summary>
public sealed class CulturalCraftsScene : IKreasikuScene
{
    public StudioKind Kind => StudioKind.SanggarBudaya;
    public int SelectedSubOption { get; private set; } // 0=Batik Parang, 1=Batik Kawung, 2=Mega Mendung, 3=Wayang Theater, 4=Topeng

    private readonly PooledRasterCanvas _clothCanvas = new(820, 560, Color.FromHex("#FBF3E4"));
    private Rect _clothRect;
    private Vector2? _lastLocal;
    private bool _drawing;
    private Vector2 _wayangPos = new(600, 390);
    private float _wayangArmAngle;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _clothRect = new Rect((ctx.Width - _clothCanvas.Width) * 0.5f, (ctx.Height - _clothCanvas.Height) * 0.5f + 10f, _clothCanvas.Width, _clothCanvas.Height);
        PrepareClothBase(SelectedSubOption);
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Batik Parang", "Parang Batik", "#9A5B25"),
        new(1, "Batik Kawung", "Kawung Batik", "#B45309"),
        new(2, "Mega Mendung", "Mega Mendung", "#2A82D9"),
        new(3, "Wayang Bayangan", "Wayang Shadow", "#D97706"),
        new(4, "Topeng Nusantara", "Nusantara Mask", "#E55A43")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 4);
        PrepareClothBase(SelectedSubOption);
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.65f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        if (SelectedSubOption <= 2)
        {
            // Dip batik cloth in vibrant indigo/sogan dye & auto-stamp Kawung accents!
            for (int x = 90; x < _clothCanvas.Width - 60; x += 130)
                for (int y = 90; y < _clothCanvas.Height - 60; y += 130)
                    _clothCanvas.DrawStamp(x, y, StampKind.KawungBatik, Color.FromHex("#F4A226"), 16);
            ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.75f);
            ctx.Vfx.SpawnSparkles(_clothRect.Center, Color.FromHex("#F4A226"), 24);
            ctx.Repository.AwardCreativeStars(4, "budaya");
        }
        else if (SelectedSubOption == 3)
        {
            // Play dramatic gamelan accent & move Wayang!
            ctx.Audio.PlayNote(InstrumentKind.Gamelan, 0, 0.8f);
            ctx.Audio.PlayNote(InstrumentKind.Gamelan, 3, 0.7f);
            ctx.Vfx.SpawnSparkles(_wayangPos, Color.FromHex("#FDE68A"), 20);
        }
        else
        {
            _clothCanvas.DrawStamp(_clothCanvas.Width * 0.5f, _clothCanvas.Height * 0.35f, StampKind.Flower, ctx.SelectedColor, 22);
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.7f);
        }
    }

    public void Undo(SceneRuntimeContext ctx) => _clothCanvas.Undo();
    public void Clear(SceneRuntimeContext ctx) => PrepareClothBase(SelectedSubOption);

    public Texture2D CaptureArtworkTexture(Texture2D fallbackFramebuffer) => _clothCanvas.Texture.Clone();
    public string[] GetReusableTags() => ["doll_fabric", "kite_sail", "wall_decoration", "gallery_art", "playground_prop"];

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        var m = input.MousePosition;
        if (SelectedSubOption == 3)
        {
            // Drag Wayang shadow puppet behind glowing kelir screen!
            if (input.IsDown(MouseButton.Left))
            {
                _wayangPos = Vector2.Lerp(_wayangPos, m, MathF.Min(1f, dt * 10f));
                _wayangArmAngle = MathF.Sin((float)totalTime * 8f) * 0.55f;
            }
            else
            {
                _wayangArmAngle = MathF.Sin((float)totalTime * 2.2f) * 0.22f;
            }
            return;
        }

        bool inside = _clothRect.Contains(m);
        var local = new Vector2(m.X - _clothRect.X, m.Y - _clothRect.Y);
        if (inside && input.IsPressed(MouseButton.Left))
        {
            _clothCanvas.BeginStrokeSnapshot();
            _drawing = true;
            _lastLocal = local;
            var cantingColor = SelectedSubOption <= 2 ? Color.FromHex("#F5C451") : ctx.SelectedColor;
            _clothCanvas.DrawStrokeSegment(local.X, local.Y, local.X, local.Y, BrushKind.Glitter, cantingColor, Math.Max(6, ctx.BrushSize));
            ctx.Audio.PlaySfx(UiSfxKind.PaintDab, 0.35f);
        }
        else if (_drawing && input.IsDown(MouseButton.Left) && inside)
        {
            var prev = _lastLocal ?? local;
            var cantingColor = SelectedSubOption <= 2 ? Color.FromHex("#F5C451") : ctx.SelectedColor;
            _clothCanvas.DrawStrokeSegment(prev.X, prev.Y, local.X, local.Y, BrushKind.Marker, cantingColor, Math.Max(6, ctx.BrushSize), mirrorSymmetry: SelectedSubOption == 4);
            _lastLocal = local;
        }
        else
        {
            _drawing = false;
            _lastLocal = null;
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        if (SelectedSubOption == 3)
        {
            // Warm glowing Kelir Wayang Shadow Screen!
            batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#2A1D15"), 0f);
            var kelir = new Rect(110, 56, ctx.Width - 220, ctx.Height - 112);
            batch.FillRect(kelir, Color.FromHex("#FDECC8"), 0.04f);
            // Blencong oil-lamp radial glow
            batch.Draw(new TextureRegion(ctx.Assets.SoftCircleTexture), kelir.Center - new Vector2(0, 40),
                Color.FromHex("#F59E0B").WithAlpha(0.32f), 0f, new Vector2(16, 16), new Vector2(18f, 14f), SpriteEffects.None, 0.06f);
            // Puppet silhouette + bamboo rods (cempurit)
            var p = _wayangPos;
            var sil = Color.FromHex("#2C1C12");
            var gold = Color.FromHex("#D97706");
            batch.FillTriangle(p + new Vector2(0, -145), p + new Vector2(-55, -20), p + new Vector2(55, -20), sil, 0.12f);
            batch.FillTriangle(p + new Vector2(-42, -20), p + new Vector2(42, -20), p + new Vector2(0, 125), sil, 0.12f);
            batch.FillCircle(p + new Vector2(0, -96), 28f, sil, 0.13f);
            batch.FillCircle(p + new Vector2(0, -135), 14f, gold, 0.14f);
            // Articulated arms + control sticks
            var handL = p + new Vector2(-95, -15 + MathF.Sin(_wayangArmAngle) * 55f);
            var handR = p + new Vector2(95, -15 - MathF.Sin(_wayangArmAngle) * 55f);
            batch.DrawLine(p + new Vector2(-36, -32), handL, sil, 10f, 0.13f);
            batch.DrawLine(p + new Vector2(36, -32), handR, sil, 10f, 0.13f);
            batch.DrawLine(handL, handL + new Vector2(-12, 220), Color.FromHex("#785233"), 4f, 0.11f);
            batch.DrawLine(handR, handR + new Vector2(12, 220), Color.FromHex("#785233"), 4f, 0.11f);
            batch.DrawLine(p + new Vector2(0, 110), p + new Vector2(0, 260), Color.FromHex("#785233"), 5f, 0.11f);
            return;
        }

        // Traditional wooden batik frame (Gawangan)
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#EFE6D8"), 0f);
        batch.FillRect(new Rect(_clothRect.X - 18, _clothRect.Y - 18, _clothRect.Width + 36, _clothRect.Height + 36), Color.FromHex("#8C5E3C"), 0.06f);
        batch.Draw(new TextureRegion(_clothCanvas.Texture), _clothRect, Color.White, 0.12f);
    }

    private void PrepareClothBase(int mode)
    {
        if (mode == 2) _clothCanvas.Clear(Color.FromHex("#1D4E89"), recordUndo: false);
        else if (mode == 0) _clothCanvas.Clear(Color.FromHex("#5C3A21"), recordUndo: false);
        else if (mode == 1) _clothCanvas.Clear(Color.FromHex("#3B281E"), recordUndo: false);
        else _clothCanvas.Clear(Color.FromHex("#FFF7EC"), recordUndo: false);

        if (mode <= 2)
        {
            var guide = Color.FromHex("#E6C27A").WithAlpha(0.55f);
            for (int x = 70; x < _clothCanvas.Width - 50; x += 110)
            {
                for (int y = 70; y < _clothCanvas.Height - 50; y += 110)
                {
                    if (mode == 0) // Parang diagonal wave
                        _clothCanvas.DrawStrokeSegment(x - 36, y + 28, x + 36, y - 28, BrushKind.Marker, guide, 6);
                    else if (mode == 1) // Kawung four-petal motif
                        _clothCanvas.DrawStamp(x, y, StampKind.KawungBatik, guide, 18);
                    else // Mega Mendung cloud swirls
                        _clothCanvas.DrawStrokeSegment(x - 42, y, x + 42, y, BrushKind.Watercolor, Color.FromHex("#93C5FD"), 18);
                }
            }
        }
        else if (mode == 4)
        {
            // Symmetric Topeng mask outline ready for mirrored painting!
            _clothCanvas.LoadColoringTemplate(ColoringTemplateKind.WayangGunungan);
        }
    }
}
