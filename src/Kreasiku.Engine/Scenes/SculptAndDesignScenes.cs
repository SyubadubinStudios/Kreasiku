using System.Numerics;
using Blitz.Net.Animation;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Pantai Imajinasi: Interactive Sand Castle Paradise with Dry, Wet, and glowing Magic Sand,
/// architectural castle/candi blocks, shells, starfish, and flags on a tropical Nusantara shore.
/// </summary>
public sealed class SandCastleScene : IKreasikuScene
{
    private readonly record struct SandPiece(int Kind, Vector2 Pos, Color Color, float Scale);
    public StudioKind Kind => StudioKind.PantaiImajinasi;
    public int SelectedSubOption { get; private set; } // 0=Tower, 1=Candi Gate, 2=Flag, 3=Shell/Starfish, 4=Magic Glow Sand

    private readonly List<SandPiece> _pieces = new();

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (_pieces.Count == 0)
        {
            // Seed an inviting starter castle base so kids immediately see depth & can build higher!
            float cx = ctx.Width * 0.5f;
            float ground = ctx.Height * 0.68f;
            _pieces.Add(new(0, new(cx - 120, ground), Color.FromHex("#E6C38E"), 1.0f));
            _pieces.Add(new(1, new(cx, ground + 10), Color.FromHex("#DDB274"), 1.15f));
            _pieces.Add(new(0, new(cx + 120, ground), Color.FromHex("#E6C38E"), 1.0f));
            _pieces.Add(new(2, new(cx, ground - 118), Color.FromHex("#E55A43"), 1.0f));
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Menara Pasir", "Sand Tower", "#D4A373"),
        new(1, "Gerbang Candi", "Candi Arch", "#C28E56"),
        new(2, "Bendera Warna", "Color Flag", "#E55A43"),
        new(3, "Kerang & Bintang", "Shell & Starfish", "#E85583"),
        new(4, "Pasir Ajaib!", "Magic Glow Sand", "#3BB5A1")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 4);
        ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.6f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Magical sand sprinkle burst & award Sand Architect badge!
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.8f);
        ctx.Repository.AwardCreativeStars(4, "pasir");
        ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.55f), Color.FromHex("#F7D154"), 26);
    }

    public void Undo(SceneRuntimeContext ctx) { if (_pieces.Count > 0) _pieces.RemoveAt(_pieces.Count - 1); }
    public void Clear(SceneRuntimeContext ctx) { _pieces.Clear(); ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.65f); }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            if (m.Y > ctx.Height * 0.30f && m.Y < ctx.Height - 40f)
            {
                var col = SelectedSubOption == 4 ? ctx.SelectedColor
                    : SelectedSubOption <= 1 ? Color.FromHex("#E2BC84")
                    : ctx.SelectedColor;
                _pieces.Add(new SandPiece(SelectedSubOption, m, col, 0.95f + (_pieces.Count % 3) * 0.08f));
                ctx.Audio.PlaySfx(SelectedSubOption == 4 ? UiSfxKind.Sparkle : UiSfxKind.PaintDab, 0.65f);
                ctx.Vfx.SpawnSparkles(m, col, 10);
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Tropical Nusantara Sky -> Turquoise Ocean -> Golden Sandy Shore
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height * 0.36f), Color.FromHex("#9ED8F6"), 0f);
        batch.FillCircle(new Vector2(ctx.Width - 135, 86), 48f, Color.FromHex("#FDE68A"), 0.02f);
        batch.FillRect(new Rect(0, ctx.Height * 0.36f, ctx.Width, ctx.Height * 0.18f), Color.FromHex("#2AA8B8"), 0.03f);

        // Lapping Animated Foam Waves
        float waveY = ctx.Height * 0.52f + MathF.Sin((float)totalTime * 2.1f) * 7f;
        batch.FillRect(new Rect(0, waveY, ctx.Width, 14f), Color.White.WithAlpha(0.65f), 0.05f);
        batch.FillRect(new Rect(0, ctx.Height * 0.52f, ctx.Width, ctx.Height * 0.48f), Color.FromHex("#F4DCAC"), 0.04f);

        // Render every placed sand block / decoration
        foreach (var p in _pieces)
        {
            float s = p.Scale;
            var shade = Color.Lerp(p.Color, Color.FromHex("#7A532E"), 0.25f);
            switch (p.Kind)
            {
                case 0: // Sand Tower with battlements
                    batch.FillRect(new Rect(p.Pos.X - 42 * s, p.Pos.Y - 96 * s, 84 * s, 108 * s), p.Color, 0.14f);
                    batch.FillRect(new Rect(p.Pos.X - 48 * s, p.Pos.Y - 114 * s, 26 * s, 22 * s), p.Color, 0.15f);
                    batch.FillRect(new Rect(p.Pos.X - 13 * s, p.Pos.Y - 114 * s, 26 * s, 22 * s), p.Color, 0.15f);
                    batch.FillRect(new Rect(p.Pos.X + 22 * s, p.Pos.Y - 114 * s, 26 * s, 22 * s), p.Color, 0.15f);
                    batch.FillRect(new Rect(p.Pos.X - 14 * s, p.Pos.Y - 46 * s, 28 * s, 44 * s), shade, 0.16f);
                    break;
                case 1: // Nusantara Candi Stepped Arch
                    batch.FillRect(new Rect(p.Pos.X - 78 * s, p.Pos.Y - 62 * s, 156 * s, 72 * s), p.Color, 0.13f);
                    batch.FillRect(new Rect(p.Pos.X - 54 * s, p.Pos.Y - 102 * s, 108 * s, 44 * s), Color.Lerp(p.Color, Color.White, 0.08f), 0.14f);
                    batch.FillRect(new Rect(p.Pos.X - 24 * s, p.Pos.Y - 44 * s, 48 * s, 54 * s), shade, 0.15f);
                    break;
                case 2: // Fluttering Beach Flag
                    batch.DrawLine(p.Pos, p.Pos + new Vector2(0, -68 * s), Color.FromHex("#785233"), 4f, 0.22f);
                    float flutter = MathF.Sin((float)totalTime * 6f + p.Pos.X) * 5f;
                    batch.FillTriangle(p.Pos + new Vector2(0, -68 * s), p.Pos + new Vector2(46 * s, -54 * s + flutter), p.Pos + new Vector2(0, -38 * s), p.Color, 0.23f);
                    break;
                case 3: // Seashell / Starfish
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * MathF.Tau / 5f - MathF.PI * 0.5f;
                        batch.DrawLine(p.Pos, p.Pos + new Vector2(MathF.Cos(a) * 18 * s, MathF.Sin(a) * 18 * s), p.Color, 6f, 0.20f);
                    }
                    batch.FillCircle(p.Pos, 8 * s, Color.FromHex("#FFF7DC"), 0.21f);
                    break;
                default: // Glowing Magic Sand Dome!
                    float glow = 1f + 0.08f * MathF.Sin((float)totalTime * 4f + p.Pos.X);
                    batch.Draw(new TextureRegion(ctx.Assets.SoftCircleTexture), p.Pos - new Vector2(0, 26),
                        p.Color.WithAlpha(0.42f), 0f, new Vector2(16, 16), new Vector2(3.8f * glow, 3.8f * glow), SpriteEffects.None, 0.16f);
                    batch.FillCircle(p.Pos - new Vector2(0, 22), 38 * s, p.Color, 0.18f);
                    batch.FillCircle(p.Pos - new Vector2(-10, 34), 10 * s, Color.White.WithAlpha(0.45f), 0.19f);
                    break;
            }
        }
    }
}

/// <summary>
/// Studio Clay: Soft squishy layered clay creator supporting Regular, Glitter, Glow, and Magic clay!
/// </summary>
public sealed class ClayStudioScene : IKreasikuScene
{
    private struct ClayBlob
    {
        public Vector2 Pos;
        public float Radius;
        public Color Color;
        public int TextureMode; // 0=regular, 1=glitter, 2=glow, 3=eyes/prop
        public float WobblePhase;
    }

    public StudioKind Kind => StudioKind.StudioClay;
    public int SelectedSubOption { get; private set; }

    private readonly List<ClayBlob> _blobs = new();
    private int _dragIndex = -1;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (_blobs.Count == 0)
        {
            var c = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.54f);
            _blobs.Add(new ClayBlob { Pos = c, Radius = 72, Color = Color.FromHex("#1D9A72"), TextureMode = 0, WobblePhase = 0f });
            _blobs.Add(new ClayBlob { Pos = c + new Vector2(0, -76), Radius = 48, Color = Color.FromHex("#1D9A72"), TextureMode = 0, WobblePhase = 1f });
            _blobs.Add(new ClayBlob { Pos = c + new Vector2(-18, -84), Radius = 12, Color = Color.White, TextureMode = 3, WobblePhase = 0f });
            _blobs.Add(new ClayBlob { Pos = c + new Vector2(18, -84), Radius = 12, Color = Color.White, TextureMode = 3, WobblePhase = 0f });
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Clay Lembut", "Soft Clay", "#D97706"),
        new(1, "Clay Glitter", "Glitter Clay", "#E85583"),
        new(2, "Clay Bercahaya", "Glow Clay", "#3BB5A1"),
        new(3, "Mata Lucu", "Googly Eyes", "#231B15")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 3);
        ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.6f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Animate squishy bounce on all clay blobs!
        for (int i = 0; i < _blobs.Count; i++)
        {
            var b = _blobs[i];
            b.WobblePhase = 3.2f;
            _blobs[i] = b;
        }
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.75f);
        ctx.Repository.AwardCreativeStars(4, "clay");
        ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.5f), ctx.SelectedColor, 20);
    }

    public void Undo(SceneRuntimeContext ctx) { if (_blobs.Count > 0) _blobs.RemoveAt(_blobs.Count - 1); }
    public void Clear(SceneRuntimeContext ctx) => _blobs.Clear();

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        var m = input.MousePosition;
        if (input.IsPressed(MouseButton.Left))
        {
            _dragIndex = -1;
            for (int i = _blobs.Count - 1; i >= 0; i--)
            {
                if (Vector2.Distance(m, _blobs[i].Pos) <= _blobs[i].Radius * 0.8f)
                {
                    _dragIndex = i;
                    break;
                }
            }
            if (_dragIndex < 0 && m.Y > 90 && m.Y < ctx.Height - 50)
            {
                _blobs.Add(new ClayBlob
                {
                    Pos = m,
                    Radius = SelectedSubOption == 3 ? 13f : Math.Clamp(ctx.BrushSize * 2.8f, 24f, 64f),
                    Color = SelectedSubOption == 3 ? Color.White : ctx.SelectedColor,
                    TextureMode = SelectedSubOption,
                    WobblePhase = 2.4f
                });
                ctx.Audio.PlaySfx(UiSfxKind.PaintDab, 0.65f, 0.85f);
                ctx.Vfx.SpawnSparkles(m, ctx.SelectedColor, 8);
            }
        }
        else if (_dragIndex >= 0 && input.IsDown(MouseButton.Left))
        {
            var b = _blobs[_dragIndex];
            b.Pos = Vector2.Lerp(b.Pos, m, MathF.Min(1f, dt * 16f));
            b.WobblePhase = 1.6f;
            _blobs[_dragIndex] = b;
        }
        else if (input.IsReleased(MouseButton.Left))
        {
            _dragIndex = -1;
        }

        for (int i = 0; i < _blobs.Count; i++)
        {
            var b = _blobs[i];
            if (b.WobblePhase > 0f) b.WobblePhase = MathF.Max(0f, b.WobblePhase - dt * 2.8f);
            _blobs[i] = b;
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#F9F2E8"), 0f);
        // Sculpting turntable pedestal
        var ped = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.72f);
        batch.FillCircle(ped, 210f, Color.FromHex("#E6D5BE"), 0.04f);
        batch.FillCircle(ped, 192f, Color.FromHex("#FFFDF8"), 0.05f);

        for (int i = 0; i < _blobs.Count; i++)
        {
            var b = _blobs[i];
            float squash = 1f + MathF.Sin((float)totalTime * 12f + i) * 0.07f * b.WobblePhase;
            float r = b.Radius * squash;

            if (b.TextureMode == 2)
                batch.Draw(new TextureRegion(ctx.Assets.SoftCircleTexture), b.Pos, b.Color.WithAlpha(0.45f), 0f, new Vector2(16, 16), new Vector2(r / 11f, r / 11f), SpriteEffects.None, 0.11f);

            batch.FillCircle(b.Pos + new Vector2(4, 6), r, Color.FromHex("#3A2414").WithAlpha(0.14f), 0.12f);
            batch.FillCircle(b.Pos, r, b.Color, 0.14f + i * 0.002f);
            // Sculpted specular dome sheen
            batch.FillCircle(b.Pos + new Vector2(-r * 0.30f, -r * 0.32f), r * 0.28f, Color.White.WithAlpha(0.35f), 0.15f + i * 0.002f);

            if (b.TextureMode == 1) // Glitter specks
            {
                batch.FillCircle(b.Pos + new Vector2(r * 0.25f, -r * 0.1f), 3.5f, Color.FromHex("#FFF7DC"), 0.16f + i * 0.002f);
                batch.FillCircle(b.Pos + new Vector2(-r * 0.1f, r * 0.3f), 3.5f, Color.FromHex("#FDE047"), 0.16f + i * 0.002f);
            }
            else if (b.TextureMode == 3) // Cute pupil inside googly eye
            {
                batch.FillCircle(b.Pos + new Vector2(2f, 1f), r * 0.45f, Color.FromHex("#231B15"), 0.16f + i * 0.002f);
                batch.FillCircle(b.Pos + new Vector2(0f, -1f), r * 0.18f, Color.White, 0.17f + i * 0.002f);
            }
        }
    }
}

/// <summary>
/// Rumah Impian: Dream House interior designer that automatically frames & displays
/// the child's saved painting on the living room wall!
/// </summary>
public sealed class DreamHouseScene : IKreasikuScene
{
    private readonly record struct FurnitureItem(int Kind, Vector2 Pos, Color Tint);
    public StudioKind Kind => StudioKind.RumahImpian;
    public int SelectedSubOption { get; private set; } // 0=Sofa, 1=Lamp, 2=Plant, 3=Bookshelf, 4=Rug

    private readonly List<FurnitureItem> _items = new();
    private Texture2D? _wallArt;
    private SpriteAnimator? _mascot;
    private Color _wallColor = Color.FromHex("#FBF3E4");

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _mascot ??= ctx.Assets.CreateMascotAnimator(CompanionId.Naya);
        _wallArt = ctx.Repository.LoadCreationTexture(ctx.Repository.Profile.ActiveWallArtCreationId);
        if (_wallArt is null)
        {
            var any = ctx.Repository.Creations.FirstOrDefault(c => c.ReusableAs.Contains("wall_decoration"));
            if (any is not null) _wallArt = ctx.Repository.LoadCreationTexture(any.Id);
        }
        if (_items.Count == 0)
        {
            _items.Add(new(4, new(ctx.Width * 0.5f, ctx.Height * 0.80f), Color.FromHex("#E85583")));
            _items.Add(new(0, new(ctx.Width * 0.46f, ctx.Height * 0.64f), Color.FromHex("#1D9A72")));
            _items.Add(new(2, new(ctx.Width * 0.22f, ctx.Height * 0.65f), Color.FromHex("#16A34A")));
            _items.Add(new(1, new(ctx.Width * 0.72f, ctx.Height * 0.62f), Color.FromHex("#F4A226")));
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Sofa Hangat", "Cozy Sofa", "#1D9A72"),
        new(1, "Lampu Lentera", "Lantern Lamp", "#F4A226"),
        new(2, "Tanaman Pot", "Potted Plant", "#16A34A"),
        new(3, "Rak Buku", "Bookshelf", "#9A5B25"),
        new(4, "Karpet Batik", "Batik Rug", "#E85583")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index) { SelectedSubOption = Math.Clamp(index, 0, 4); ctx.Audio.PlaySfx(UiSfxKind.ButtonPop); }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        _wallColor = Color.Lerp(ctx.SelectedColor, Color.FromHex("#FFFDF8"), 0.78f);
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.75f);
        ctx.Repository.AwardCreativeStars(4, "dekorator");
        ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.35f), ctx.SelectedColor, 20);
    }

    public void Undo(SceneRuntimeContext ctx) { if (_items.Count > 0) _items.RemoveAt(_items.Count - 1); }
    public void Clear(SceneRuntimeContext ctx) => _items.Clear();

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        _mascot?.Update(dt);
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            if (m.Y > ctx.Height * 0.46f && m.Y < ctx.Height - 36f)
            {
                _items.Add(new FurnitureItem(SelectedSubOption, m, ctx.SelectedColor));
                ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.7f);
                ctx.Vfx.SpawnSparkles(m, ctx.SelectedColor, 10);
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Room Wall + Warm Teak Wood Floor
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height * 0.62f), _wallColor, 0f);
        batch.FillRect(new Rect(0, ctx.Height * 0.62f, ctx.Width, ctx.Height * 0.38f), Color.FromHex("#D6B185"), 0.02f);
        batch.FillRect(new Rect(0, ctx.Height * 0.62f, ctx.Width, 10f), Color.FromHex("#B58E63"), 0.03f);

        // Sunny Indonesian Window overlooking sky & clouds
        var win = new Rect(110, 95, 220, 190);
        batch.FillRect(new Rect(win.X - 10, win.Y - 10, win.Width + 20, win.Height + 20), Color.FromHex("#8C5E3C"), 0.04f);
        batch.FillRect(win, Color.FromHex("#A5DCF7"), 0.05f);
        batch.FillCircle(new Vector2(win.X + 165, win.Y + 55), 26f, Color.FromHex("#FDE68A"), 0.06f);
        batch.DrawLine(new Vector2(win.Center.X, win.Top), new Vector2(win.Center.X, win.Bottom), Color.FromHex("#8C5E3C"), 6f, 0.07f);
        batch.DrawLine(new Vector2(win.Left, win.Center.Y), new Vector2(win.Right, win.Center.Y), Color.FromHex("#8C5E3C"), 6f, 0.07f);

        // Framed Cross-Game Painting on the Wall!
        var frame = new Rect(ctx.Width * 0.45f, 88, 280, 196);
        batch.FillRect(new Rect(frame.X - 14, frame.Y - 14, frame.Width + 28, frame.Height + 28), Color.FromHex("#C58B3B"), 0.05f);
        batch.FillRect(frame, Color.FromHex("#FFFDF8"), 0.06f);
        if (_wallArt is not null)
        {
            batch.Draw(new TextureRegion(_wallArt), frame, Color.White, 0.08f);
        }
        else
        {
            // Default cheerful rainbow mountain art until child saves a painting
            batch.FillTriangle(new Vector2(frame.X + 20, frame.Bottom - 16), new Vector2(frame.X + 110, frame.Y + 55), new Vector2(frame.X + 210, frame.Bottom - 16), Color.FromHex("#1D9A72"), 0.07f);
            batch.FillCircle(new Vector2(frame.Right - 55, frame.Y + 52), 24f, Color.FromHex("#F4A226"), 0.07f);
        }

        // Companion Naya visiting the room!
        if (_mascot is not null && _mascot.Current is not null)
        {
            var f = _mascot.CurrentFrame;
            batch.Draw(f, new Vector2(ctx.Width - 150, ctx.Height * 0.68f), Color.White, 0f,
                new Vector2(f.Width * 0.5f, f.Height * 0.72f), new Vector2(0.75f, 0.75f), SpriteEffects.None, 0.14f);
        }

        foreach (var item in _items)
        {
            switch (item.Kind)
            {
                case 0: // Cozy Sofa
                    batch.FillRect(new Rect(item.Pos.X - 96, item.Pos.Y - 46, 192, 62), Color.Lerp(item.Tint, Color.Black, 0.15f), 0.15f);
                    batch.FillRect(new Rect(item.Pos.X - 110, item.Pos.Y - 10, 220, 48), item.Tint, 0.16f);
                    batch.FillCircle(item.Pos + new Vector2(-46, -12), 18f, Color.FromHex("#F7D154"), 0.17f);
                    batch.FillCircle(item.Pos + new Vector2(46, -12), 18f, Color.FromHex("#FDFBF5"), 0.17f);
                    break;
                case 1: // Warm Lantern Lamp
                    batch.DrawLine(item.Pos + new Vector2(0, 38), item.Pos + new Vector2(0, -72), Color.FromHex("#785233"), 6f, 0.15f);
                    batch.Draw(new TextureRegion(ctx.Assets.SoftCircleTexture), item.Pos + new Vector2(0, -82),
                        Color.FromHex("#FDE68A").WithAlpha(0.45f), 0f, new Vector2(16, 16), new Vector2(4.2f, 4.2f), SpriteEffects.None, 0.14f);
                    batch.FillTriangle(item.Pos + new Vector2(0, -108), item.Pos + new Vector2(-34, -64), item.Pos + new Vector2(34, -64), item.Tint, 0.16f);
                    break;
                case 2: // Potted Tropical Plant
                    batch.FillRect(new Rect(item.Pos.X - 24, item.Pos.Y - 8, 48, 42), Color.FromHex("#C26D4A"), 0.15f);
                    batch.FillCircle(item.Pos + new Vector2(0, -32), 28f, item.Tint, 0.16f);
                    batch.FillCircle(item.Pos + new Vector2(-20, -22), 20f, Color.Lerp(item.Tint, Color.White, 0.15f), 0.16f);
                    batch.FillCircle(item.Pos + new Vector2(20, -22), 20f, Color.Lerp(item.Tint, Color.White, 0.15f), 0.16f);
                    break;
                case 3: // Bookshelf
                    batch.FillRect(new Rect(item.Pos.X - 54, item.Pos.Y - 85, 108, 125), Color.FromHex("#8C5E3C"), 0.15f);
                    batch.FillRect(new Rect(item.Pos.X - 44, item.Pos.Y - 68, 22, 34), Color.FromHex("#E55A43"), 0.16f);
                    batch.FillRect(new Rect(item.Pos.X - 18, item.Pos.Y - 68, 22, 34), Color.FromHex("#2A82D9"), 0.16f);
                    batch.FillRect(new Rect(item.Pos.X + 8, item.Pos.Y - 68, 22, 34), Color.FromHex("#F4A226"), 0.16f);
                    break;
                default: // Woven Rug
                    batch.FillRect(new Rect(item.Pos.X - 165, item.Pos.Y - 26, 330, 56), item.Tint.WithAlpha(0.85f), 0.08f);
                    batch.DrawRect(new Rect(item.Pos.X - 152, item.Pos.Y - 16, 304, 36), Color.FromHex("#F7D154"), 3f, 0.09f);
                    break;
            }
        }
    }
}

/// <summary>
/// Taman Pelangi: Plant Melati, Anggrek, Matahari, Kamboja & Mango Trees, water to bloom & summon butterflies!
/// </summary>
public sealed class RainbowGardenScene : IKreasikuScene
{
    private struct Plant
    {
        public int Kind; // 0=Melati, 1=Anggrek, 2=Matahari, 3=Kamboja, 4=Pohon Mangga
        public Vector2 Pos;
        public float Growth; // 0.2 .. 1.0
        public Color PetalColor;
    }

    public StudioKind Kind => StudioKind.TamanPelangi;
    public int SelectedSubOption { get; private set; }
    private readonly List<Plant> _plants = new();

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (_plants.Count == 0)
        {
            _plants.Add(new Plant { Kind = 2, Pos = new(ctx.Width * 0.28f, ctx.Height * 0.72f), Growth = 1.0f, PetalColor = Color.FromHex("#F4A226") });
            _plants.Add(new Plant { Kind = 0, Pos = new(ctx.Width * 0.48f, ctx.Height * 0.76f), Growth = 0.85f, PetalColor = Color.FromHex("#FFFDF8") });
            _plants.Add(new Plant { Kind = 1, Pos = new(ctx.Width * 0.68f, ctx.Height * 0.73f), Growth = 0.9f, PetalColor = Color.FromHex("#E85583") });
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Melati Putih", "White Melati", "#FDFBF5"),
        new(1, "Anggrek Bulan", "Moon Orchid", "#E85583"),
        new(2, "Bunga Matahari", "Sunflower", "#F4A226"),
        new(3, "Kamboja Bali", "Bali Frangipani", "#F7D154"),
        new(4, "Pohon Mangga", "Mango Tree", "#16A34A")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index) { SelectedSubOption = Math.Clamp(index, 0, 4); ctx.Audio.PlaySfx(UiSfxKind.ButtonPop); }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Water all plants so they bloom tall!
        for (int i = 0; i < _plants.Count; i++)
        {
            var p = _plants[i];
            p.Growth = MathF.Min(1.25f, p.Growth + 0.35f);
            _plants[i] = p;
            ctx.Vfx.SpawnWaterDroplets(p.Pos - new Vector2(0, 75), 8);
        }
        ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.8f);
        ctx.Repository.AwardCreativeStars(4, "dekorator");
    }

    public void Clear(SceneRuntimeContext ctx) => _plants.Clear();

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            if (m.Y > ctx.Height * 0.50f && m.Y < ctx.Height - 30f)
            {
                Color petal = SelectedSubOption switch
                {
                    0 => Color.FromHex("#FFFDF8"),
                    1 => Color.FromHex("#E85583"),
                    2 => Color.FromHex("#F4A226"),
                    3 => Color.FromHex("#FDE047"),
                    _ => Color.FromHex("#16A34A")
                };
                _plants.Add(new Plant { Kind = SelectedSubOption, Pos = m, Growth = 0.45f, PetalColor = petal });
                ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.65f);
                ctx.Vfx.SpawnWaterDroplets(m - new Vector2(0, 40), 10);
            }
        }
        for (int i = 0; i < _plants.Count; i++)
        {
            var p = _plants[i];
            p.Growth = MathF.Min(1.05f, p.Growth + dt * 0.14f);
            _plants[i] = p;
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height * 0.54f), Color.FromHex("#B5E4FA"), 0f);
        batch.FillCircle(new Vector2(150, 96), 46f, Color.FromHex("#FDE68A"), 0.02f);
        batch.FillRect(new Rect(0, ctx.Height * 0.52f, ctx.Width, ctx.Height * 0.48f), Color.FromHex("#7CC976"), 0.03f);
        batch.FillRect(new Rect(0, ctx.Height * 0.68f, ctx.Width, ctx.Height * 0.32f), Color.FromHex("#67B362"), 0.04f);

        // Wooden garden fence
        for (int x = 32; x < ctx.Width; x += 68)
            batch.FillRect(new Rect(x, ctx.Height * 0.44f, 18, 72), Color.FromHex("#FFFDF8"), 0.04f);
        batch.FillRect(new Rect(0, ctx.Height * 0.47f, ctx.Width, 10), Color.FromHex("#F5EFE6"), 0.05f);

        for (int i = 0; i < _plants.Count; i++)
        {
            var p = _plants[i];
            float sway = MathF.Sin((float)totalTime * 2.2f + i * 1.1f) * 8f * p.Growth;
            if (p.Kind == 4) // Lush Mango Tree!
            {
                float h = 155f * p.Growth;
                batch.FillRect(new Rect(p.Pos.X - 14, p.Pos.Y - h, 28, h), Color.FromHex("#8C5E3C"), 0.12f);
                var crown = p.Pos + new Vector2(sway, -h);
                batch.FillCircle(crown, 68f * p.Growth, Color.FromHex("#1D9A72"), 0.14f);
                batch.FillCircle(crown + new Vector2(-42, 14), 48f * p.Growth, Color.FromHex("#16A34A"), 0.14f);
                batch.FillCircle(crown + new Vector2(42, 14), 48f * p.Growth, Color.FromHex("#16A34A"), 0.14f);
                // Hanging golden mangoes
                batch.FillCircle(crown + new Vector2(-24, 24), 11f * p.Growth, Color.FromHex("#F4A226"), 0.16f);
                batch.FillCircle(crown + new Vector2(26, 18), 11f * p.Growth, Color.FromHex("#F4A226"), 0.16f);
            }
            else
            {
                float stemH = 95f * p.Growth;
                var head = p.Pos + new Vector2(sway, -stemH);
                batch.DrawLine(p.Pos, head, Color.FromHex("#15803D"), 6f, 0.12f);
                float pr = 22f * p.Growth;
                for (int k = 0; k < 6; k++)
                {
                    float a = k * MathF.Tau / 6f;
                    batch.FillCircle(head + new Vector2(MathF.Cos(a) * pr, MathF.Sin(a) * pr), pr * 0.62f, p.PetalColor, 0.15f);
                }
                batch.FillCircle(head, pr * 0.55f, Color.FromHex("#F7D154"), 0.16f);
            }
        }

        // Visiting butterflies proportional to blooming flowers!
        int bCount = Math.Min(6, Math.Max(2, _plants.Count));
        for (int i = 0; i < bCount; i++)
        {
            float bx = ctx.Width * (0.18f + i * 0.14f) + MathF.Sin((float)totalTime * 1.3f + i * 2f) * 58f;
            float by = ctx.Height * 0.36f + MathF.Cos((float)totalTime * 2.1f + i) * 38f;
            float flap = 7f + 6f * MathF.Abs(MathF.Sin((float)totalTime * 12f + i));
            var c = i % 2 == 0 ? Color.FromHex("#E85583") : Color.FromHex("#F4A226");
            batch.FillCircle(new Vector2(bx - flap * 0.7f, by), 9f, c, 0.25f);
            batch.FillCircle(new Vector2(bx + flap * 0.7f, by), 9f, c, 0.25f);
        }
    }
}

/// <summary>
/// Dapur Kreatif: Decorate classic Indonesian treats (Tumpeng Mini, Klepon, Martabak, Cupcake, Donut).
/// </summary>
public sealed class CreativeKitchenScene : IKreasikuScene
{
    private readonly record struct Topping(Vector2 Pos, Color Color, int Style);
    public StudioKind Kind => StudioKind.DapurKreatif;
    public int SelectedSubOption { get; private set; } // 0=Tumpeng Mini, 1=Klepon, 2=Cupcake, 3=Donat Pelangi, 4=Martabak Manis

    private readonly List<Topping> _toppings = new();

    public void OnEnter(SceneRuntimeContext ctx) { }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Tumpeng Mini", "Mini Tumpeng", "#F4A226"),
        new(1, "Klepon Pandan", "Pandan Klepon", "#1D9A72"),
        new(2, "Cupcake Pastel", "Pastel Cupcake", "#E85583"),
        new(3, "Donat Pelangi", "Rainbow Donut", "#EA580C"),
        new(4, "Martabak Manis", "Sweet Martabak", "#9A5B25")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 4);
        _toppings.Clear();
        ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.65f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Sprinkle festive toppings around the center dish!
        var c = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.50f);
        for (int i = 0; i < 10; i++)
        {
            float a = i * MathF.Tau / 10f;
            _toppings.Add(new Topping(c + new Vector2(MathF.Cos(a) * 68f, MathF.Sin(a) * 42f), ctx.SelectedColor, i % 3));
        }
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.8f);
        ctx.Repository.AwardCreativeStars(4, "dekorator");
        ctx.Vfx.SpawnConfetti(c, 30);
    }

    public void Undo(SceneRuntimeContext ctx) { if (_toppings.Count > 0) _toppings.RemoveAt(_toppings.Count - 1); }
    public void Clear(SceneRuntimeContext ctx) => _toppings.Clear();

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            if (Vector2.Distance(m, new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f)) < 220f)
            {
                _toppings.Add(new Topping(m, ctx.SelectedColor, _toppings.Count % 3));
                ctx.Audio.PlaySfx(UiSfxKind.PaintDab, 0.6f, 1.1f);
                ctx.Vfx.SpawnSparkles(m, ctx.SelectedColor, 8);
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#FFF7EE"), 0f);
        var c = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.54f);
        // Woven bamboo Tampah / Ceramic serving plate
        batch.FillCircle(c + new Vector2(0, 12), 215f, Color.FromHex("#3A2414").WithAlpha(0.10f), 0.04f);
        batch.FillCircle(c, 210f, SelectedSubOption <= 1 ? Color.FromHex("#C89B6E") : Color.FromHex("#FFFDF8"), 0.06f);
        batch.FillCircle(c, 186f, SelectedSubOption <= 1 ? Color.FromHex("#1D9A72") : Color.FromHex("#F5ECE0"), 0.07f);

        switch (SelectedSubOption)
        {
            case 0: // Tumpeng Mini (Golden Nasi Kuning Cone + Lauk)
                batch.FillTriangle(c + new Vector2(0, -145), c + new Vector2(-115, 78), c + new Vector2(115, 78), Color.FromHex("#F4B626"), 0.12f);
                batch.FillCircle(c + new Vector2(-95, 82), 26f, Color.FromHex("#E55A43"), 0.13f);
                batch.FillCircle(c + new Vector2(95, 82), 26f, Color.FromHex("#16A34A"), 0.13f);
                batch.FillCircle(c + new Vector2(0, 102), 26f, Color.FromHex("#FFFDF8"), 0.13f);
                break;
            case 1: // Klepon Pandan balls with coconut flakes
                Vector2[] kPos = [new(-64, 24), new(64, 24), new(0, -48), new(-42, -32), new(42, -32), new(0, 48)];
                foreach (var kp in kPos)
                {
                    batch.FillCircle(c + kp, 38f, Color.FromHex("#1D9A72"), 0.12f);
                    batch.FillCircle(c + kp + new Vector2(-10, -10), 8f, Color.FromHex("#FFFDF8").WithAlpha(0.75f), 0.13f);
                }
                break;
            case 2: // Pastel Cupcake
                batch.FillQuad(c + new Vector2(-78, 12), c + new Vector2(78, 12), c + new Vector2(56, 118), c + new Vector2(-56, 118), Color.FromHex("#E85583"), 0.12f);
                batch.FillCircle(c + new Vector2(0, -18), 78f, Color.FromHex("#FBCFE8"), 0.13f);
                batch.FillCircle(c + new Vector2(0, -68), 46f, Color.FromHex("#FDE68A"), 0.14f);
                batch.FillCircle(c + new Vector2(0, -112), 18f, Color.FromHex("#E55A43"), 0.15f);
                break;
            case 3: // Rainbow Donut
                batch.FillCircle(c, 132f, Color.FromHex("#D99B58"), 0.12f);
                batch.FillCircle(c, 118f, Color.FromHex("#F472B6"), 0.13f);
                batch.FillCircle(c, 46f, Color.FromHex("#F5ECE0"), 0.14f);
                break;
            default: // Martabak Manis (Half-moon folded delight)
                batch.FillCircle(c, 145f, Color.FromHex("#9A5B25"), 0.12f);
                batch.FillCircle(c, 132f, Color.FromHex("#F4C44E"), 0.13f);
                batch.DrawLine(c + new Vector2(-132, 0), c + new Vector2(132, 0), Color.FromHex("#78350F"), 4f, 0.14f);
                batch.DrawLine(c + new Vector2(0, -132), c + new Vector2(0, 132), Color.FromHex("#78350F"), 4f, 0.14f);
                break;
        }

        foreach (var t in _toppings)
        {
            if (t.Style == 0) batch.FillCircle(t.Pos, 11f, t.Color, 0.20f);
            else if (t.Style == 1) batch.FillRect(new Rect(t.Pos.X - 10, t.Pos.Y - 4, 20, 8), t.Color, 0.20f);
            else batch.FillCircle(t.Pos, 7f, Color.FromHex("#FFF7DC"), 0.21f);
        }
    }
}
