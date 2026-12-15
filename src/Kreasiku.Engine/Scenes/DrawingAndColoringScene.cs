using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;
using Kreasiku.Engine.Canvas;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Powers both Rumah Lukis (Little Artist + Magic Living Canvas) and Studio Warna (Nusantara Coloring Wonderland).
/// </summary>
public sealed class DrawingAndColoringScene : IKreasikuScene
{
    private struct LivingCreature
    {
        public int Kind; // 0=Fish, 1=Butterfly, 2=Rocket, 3=BloomingFlower
        public Vector2 Pos;
        public Vector2 Vel;
        public Color Tint;
        public float Phase;
        public float Scale;
    }

    private readonly bool _isColoringMode;
    private readonly PooledRasterCanvas _canvas;
    private readonly List<LivingCreature> _livingObjects = new();
    private Rect _paperRect;
    private Vector2? _lastLocalPos;
    private bool _drawing;
    private int _drawGuideMode; // 0=Free, 1=Follow Lines, 2=Complete Picture, 3=Magic Canvas
    private ColoringTemplateKind _coloringTemplate = ColoringTemplateKind.PerahuPinisi;
    private uint _rng = 7731u;

    public StudioKind Kind => _isColoringMode ? StudioKind.StudioWarna : StudioKind.RumahLukis;
    public int SelectedSubOption => _isColoringMode ? (int)_coloringTemplate : _drawGuideMode;

    public DrawingAndColoringScene(bool isColoringMode)
    {
        _isColoringMode = isColoringMode;
        _canvas = new PooledRasterCanvas(920, 610, Color.FromHex("#FFFDF8"));
        if (_isColoringMode)
            _canvas.LoadColoringTemplate(_coloringTemplate);
    }

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _paperRect = new Rect((ctx.Width - _canvas.Width) * 0.5f, (ctx.Height - _canvas.Height) * 0.5f + 10f, _canvas.Width, _canvas.Height);
        if (_isColoringMode)
            ctx.ActiveBrush = BrushKind.MagicFill;
        else if (ctx.ActiveBrush == BrushKind.MagicFill)
            ctx.ActiveBrush = BrushKind.Marker;
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() => _isColoringMode
        ? [
            new(0, "Perahu Pinisi", "Pinisi Ship", "#2A82D9"),
            new(1, "Candi Borobudur", "Borobudur", "#D97706"),
            new(2, "Komodo", "Komodo Dragon", "#1D9A72"),
            new(3, "Wayang Gunungan", "Wayang Tree", "#9A5B25"),
            new(4, "Rumah Pelangi", "Rainbow House", "#E55A43")
        ]
        : [
            new(0, "Bebas", "Free Draw", "#E55A43"),
            new(1, "Ikuti Garis", "Follow Lines", "#2A82D9"),
            new(2, "Lengkapi Gambar", "Complete Art", "#1D9A72"),
            new(3, "Kanvas Ajaib", "Magic Canvas", "#E85583")
        ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        if (_isColoringMode)
        {
            _coloringTemplate = (ColoringTemplateKind)Math.Clamp(index, 0, 4);
            _canvas.LoadColoringTemplate(_coloringTemplate);
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.55f);
        }
        else
        {
            _drawGuideMode = Math.Clamp(index, 0, 3);
            ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.6f);
            if (_drawGuideMode == 3 && _livingObjects.Count == 0)
                SpawnMagicCreature(ctx, new Vector2(_paperRect.Center.X, _paperRect.Center.Y));
        }
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        if (_isColoringMode)
        {
            // Rainbow Magic Surprise Fill at center
            _canvas.FloodFill(_canvas.Width / 2, _canvas.Height / 2, ctx.SelectedColor, rainbow: true);
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.8f);
            ctx.Vfx.SpawnSparkles(_paperRect.Center, ctx.SelectedColor, 22);
        }
        else
        {
            // Magic Living Canvas: spawn joyful living creatures drawn in the child's chosen color!
            for (int i = 0; i < 2; i++)
            {
                var pos = new Vector2(
                    _paperRect.X + 120f + NextFloat() * (_paperRect.Width - 240f),
                    _paperRect.Y + 120f + NextFloat() * (_paperRect.Height - 240f));
                SpawnMagicCreature(ctx, pos);
            }
            ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.65f);
            ctx.RequestCompanionSpeech(ctx.Localization.CurrentLanguage == AppLanguage.Indonesian
                ? "Kiki: Wah, gambarnya hidup dan mulai bergerak bebas di kanvas ajaib!"
                : "Kiki: Wow, your drawings came alive and started dancing across the magic canvas!");
        }
    }

    public void Undo(SceneRuntimeContext ctx)
    {
        if (_canvas.Undo()) ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.5f, 0.9f);
    }

    public void Redo(SceneRuntimeContext ctx)
    {
        if (_canvas.Redo()) ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.5f, 1.15f);
    }

    public void Clear(SceneRuntimeContext ctx)
    {
        _livingObjects.Clear();
        if (_isColoringMode) _canvas.LoadColoringTemplate(_coloringTemplate);
        else _canvas.Clear(Color.FromHex("#FFFDF8"));
        ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.55f);
    }

    public Texture2D CaptureArtworkTexture(Texture2D fallbackFramebuffer) => _canvas.Texture.Clone();

    public void PaintDemoShowcase(SceneRuntimeContext ctx)
    {
        if (_isColoringMode) return;
        // Paint a cheerful Nusantara rainbow arc, green hills, golden sun & flowers!
        Color[] rainbow =
        [
            Color.FromHex("#E55A43"), Color.FromHex("#F4A226"), Color.FromHex("#F7D154"),
            Color.FromHex("#1D9A72"), Color.FromHex("#2A82D9"), Color.FromHex("#E85583")
        ];
        float cx = _canvas.Width * 0.5f;
        float cy = _canvas.Height * 0.72f;
        for (int b = 0; b < rainbow.Length; b++)
        {
            float rad = 260f - b * 22f;
            float prevX = cx - rad, prevY = cy;
            for (int i = 1; i <= 36; i++)
            {
                float a = MathF.PI + i * (MathF.PI / 36f);
                float nx = cx + MathF.Cos(a) * rad;
                float ny = cy + MathF.Sin(a) * rad;
                _canvas.DrawStrokeSegment(prevX, prevY, nx, ny, BrushKind.Marker, rainbow[b], 11);
                prevX = nx; prevY = ny;
            }
        }
        // Smiling sun & flowers
        _canvas.DrawStamp(135, 110, StampKind.Star, Color.FromHex("#F4A226"), 26);
        _canvas.DrawStamp(760, 120, StampKind.Butterfly, Color.FromHex("#E85583"), 22);
        _canvas.DrawStamp(210, 480, StampKind.Flower, Color.FromHex("#E55A43"), 22);
        _canvas.DrawStamp(710, 485, StampKind.Flower, Color.FromHex("#2A82D9"), 22);
        _canvas.DrawStamp(460, 495, StampKind.KawungBatik, Color.FromHex("#1D9A72"), 24);
    }

    public string[] GetReusableTags() => _isColoringMode
        ? ["gallery_art", "wall_decoration", "kite_sail", "playground_prop"]
        : ["gallery_art", "wall_decoration", "doll_fabric", "kite_sail", "playground_prop"];

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        var mouse = input.MousePosition;
        bool inside = _paperRect.Contains(mouse);
        var local = new Vector2(mouse.X - _paperRect.X, mouse.Y - _paperRect.Y);

        if (inside && input.IsPressed(MouseButton.Left))
        {
            if (ctx.ActiveBrush == BrushKind.MagicFill)
            {
                bool ok = _canvas.FloodFill((int)local.X, (int)local.Y, ctx.SelectedColor,
                    rainbow: false, glitter: false);
                if (ok)
                {
                    ctx.Audio.PlaySfx(UiSfxKind.WaterSplash, 0.65f);
                    ctx.Vfx.SpawnSparkles(mouse, ctx.SelectedColor, 14);
                }
            }
            else if (ctx.ActiveBrush == BrushKind.Stamp)
            {
                _canvas.BeginStrokeSnapshot();
                _canvas.DrawStamp(local.X, local.Y, ctx.ActiveStamp, ctx.SelectedColor, ctx.BrushSize + 8);
                ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.65f);
                ctx.Vfx.SpawnSparkles(mouse, ctx.SelectedColor, 12);
            }
            else
            {
                _canvas.BeginStrokeSnapshot();
                _drawing = true;
                _lastLocalPos = local;
                _canvas.DrawStrokeSegment(local.X, local.Y, local.X, local.Y, ctx.ActiveBrush, ctx.SelectedColor, ctx.BrushSize);
                ctx.Audio.PlaySfx(UiSfxKind.PaintDab, 0.35f, 0.9f + NextFloat() * 0.25f);
            }
        }
        else if (_drawing && input.IsDown(MouseButton.Left) && inside)
        {
            var prev = _lastLocalPos ?? local;
            _canvas.DrawStrokeSegment(prev.X, prev.Y, local.X, local.Y, ctx.ActiveBrush, ctx.SelectedColor, ctx.BrushSize);
            if (ctx.ActiveBrush is BrushKind.Glitter or BrushKind.Rainbow && Vector2.Distance(prev, local) > 10f)
                ctx.Vfx.SpawnSparkles(mouse, ctx.SelectedColor, 2);
            _lastLocalPos = local;
        }
        else if (input.IsReleased(MouseButton.Left) || !input.IsDown(MouseButton.Left))
        {
            if (_drawing && !_isColoringMode && _drawGuideMode == 3 && _lastLocalPos is { } lp)
            {
                SpawnMagicCreature(ctx, new Vector2(_paperRect.X + lp.X, _paperRect.Y + lp.Y));
            }
            _drawing = false;
            _lastLocalPos = null;
        }

        // Update Magic Living Canvas creatures
        for (int i = 0; i < _livingObjects.Count; i++)
        {
            var c = _livingObjects[i];
            c.Phase += dt * 4.5f;
            if (c.Kind != 3)
            {
                c.Pos += c.Vel * dt;
                c.Pos.Y += MathF.Sin(c.Phase) * 18f * dt;
                if (c.Pos.X < _paperRect.Left + 44f || c.Pos.X > _paperRect.Right - 44f) c.Vel.X = -c.Vel.X;
                if (c.Pos.Y < _paperRect.Top + 44f || c.Pos.Y > _paperRect.Bottom - 44f) c.Vel.Y = -c.Vel.Y;
            }
            else
            {
                c.Scale = MathF.Min(1.25f, c.Scale + dt * 0.65f);
            }
            _livingObjects[i] = c;
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Warm sunlit wooden art desk background
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#F4ECE0"), 0f);
        // Subtle tabletop wood bands
        for (int y = 0; y < ctx.Height; y += 64)
            batch.FillRect(new Rect(0, y, ctx.Width, 2), Color.FromHex("#E6D7C2").WithAlpha(0.55f), 0.02f);

        // Double-Bezel art board tray shadow + outer wooden bezel
        var tray = new Rect(_paperRect.X - 14, _paperRect.Y - 14, _paperRect.Width + 28, _paperRect.Height + 28);
        batch.FillRect(new Rect(tray.X + 4, tray.Y + 8, tray.Width, tray.Height), Color.FromHex("#3A2414").WithAlpha(0.12f), 0.05f);
        batch.FillRect(tray, Color.FromHex("#E8D9C3"), 0.08f);
        batch.DrawRect(tray, Color.FromHex("#CBB597"), 2f, 0.09f);

        // Raster Paper Canvas
        batch.Draw(new TextureRegion(_canvas.Texture), _paperRect, Color.White, 0.12f);

        // Optional guides for Follow-the-Lines & Complete-the-Picture in Rumah Lukis
        if (!_isColoringMode && _drawGuideMode == 1)
            DrawFollowTheLinesGuide(batch);
        else if (!_isColoringMode && _drawGuideMode == 2)
            DrawCompletePictureGuide(batch);

        // Symmetry guide line
        if (ctx.ActiveBrush == BrushKind.Symmetry)
        {
            float midX = _paperRect.Center.X;
            for (float y = _paperRect.Top + 16; y < _paperRect.Bottom - 16; y += 20)
                batch.FillRect(new Rect(midX - 1, y, 2, 10), Color.FromHex("#E85583").WithAlpha(0.45f), 0.25f);
        }

        // Magic Living Creatures swimming / flying on top of the canvas!
        foreach (var c in _livingObjects)
            DrawLivingCreature(batch, c);
    }

    private void SpawnMagicCreature(SceneRuntimeContext ctx, Vector2 worldPos)
    {
        if (_livingObjects.Count >= 18) _livingObjects.RemoveAt(0);
        int kind = (int)(NextUInt() % 4);
        _livingObjects.Add(new LivingCreature
        {
            Kind = kind,
            Pos = worldPos,
            Vel = new Vector2((NextFloat() > 0.5f ? 1f : -1f) * (50f + NextFloat() * 65f), (NextFloat() - 0.5f) * 40f),
            Tint = ctx.SelectedColor,
            Phase = NextFloat() * MathF.Tau,
            Scale = kind == 3 ? 0.35f : 1f
        });
        ctx.Vfx.SpawnSparkles(worldPos, ctx.SelectedColor, 14);
    }

    private void DrawFollowTheLinesGuide(SpriteBatch batch)
    {
        var dotCol = Color.FromHex("#2A82D9").WithAlpha(0.42f);
        var c = _paperRect.Center;
        // Dotted friendly butterfly & house trace guide
        for (int i = 0; i < 36; i++)
        {
            float a = i * MathF.Tau / 36f;
            float rx = 140f + 50f * MathF.Cos(a * 2f);
            float ry = 110f + 35f * MathF.Sin(a * 3f);
            batch.FillCircle(new Vector2(c.X + MathF.Cos(a) * rx, c.Y + MathF.Sin(a) * ry), 4f, dotCol, 0.22f);
        }
    }

    private void DrawCompletePictureGuide(SpriteBatch batch)
    {
        var ink = Color.FromHex("#64564A").WithAlpha(0.55f);
        var c = _paperRect.Center;
        // Half house waiting for roof, sun, and garden!
        batch.DrawRect(new Rect(c.X - 130, c.Y + 10, 260, 150), ink, 4f, 0.22f);
        batch.DrawRect(new Rect(c.X - 35, c.Y + 75, 70, 85), ink, 3f, 0.22f);
        // Dashed roof hint
        for (int i = 0; i <= 12; i++)
        {
            float t = i / 12f;
            batch.FillCircle(Vector2.Lerp(new Vector2(c.X - 155, c.Y + 10), new Vector2(c.X, c.Y - 125), t), 4f, Color.FromHex("#E55A43").WithAlpha(0.45f), 0.22f);
            batch.FillCircle(Vector2.Lerp(new Vector2(c.X + 155, c.Y + 10), new Vector2(c.X, c.Y - 125), t), 4f, Color.FromHex("#E55A43").WithAlpha(0.45f), 0.22f);
        }
    }

    private static void DrawLivingCreature(SpriteBatch batch, in LivingCreature c)
    {
        float dir = c.Vel.X >= 0 ? 1f : -1f;
        switch (c.Kind)
        {
            case 0: // Swimming Fish
                batch.FillCircle(c.Pos, 18f, c.Tint, 0.40f);
                batch.FillTriangle(
                    c.Pos + new Vector2(-14f * dir, 0),
                    c.Pos + new Vector2(-32f * dir, -14f + MathF.Sin(c.Phase * 2f) * 4f),
                    c.Pos + new Vector2(-32f * dir, 14f + MathF.Sin(c.Phase * 2f) * 4f),
                    Color.Lerp(c.Tint, Color.FromHex("#F7D154"), 0.35f), 0.39f);
                batch.FillCircle(c.Pos + new Vector2(7f * dir, -4f), 4f, Color.White, 0.42f);
                batch.FillCircle(c.Pos + new Vector2(8f * dir, -4f), 2f, Color.FromHex("#231B15"), 0.43f);
                break;

            case 1: // Fluttering Butterfly
                float flap = 10f + 9f * MathF.Abs(MathF.Sin(c.Phase * 2.5f));
                batch.FillCircle(c.Pos + new Vector2(-flap, -6f), 13f, c.Tint, 0.40f);
                batch.FillCircle(c.Pos + new Vector2(flap, -6f), 13f, c.Tint, 0.40f);
                batch.FillCircle(c.Pos + new Vector2(-flap * 0.7f, 8f), 9f, Color.FromHex("#F7D154"), 0.39f);
                batch.FillCircle(c.Pos + new Vector2(flap * 0.7f, 8f), 9f, Color.FromHex("#F7D154"), 0.39f);
                batch.FillRect(new Rect(c.Pos.X - 2.5f, c.Pos.Y - 12f, 5f, 24f), Color.FromHex("#231B15"), 0.42f);
                break;

            case 2: // Soaring Paper Rocket
                batch.FillTriangle(c.Pos + new Vector2(24f * dir, 0), c.Pos + new Vector2(-16f * dir, -14f), c.Pos + new Vector2(-16f * dir, 14f), c.Tint, 0.40f);
                batch.FillCircle(c.Pos + new Vector2(-20f * dir, 0), 6f + 3f * MathF.Sin(c.Phase * 4f), Color.FromHex("#F4A226"), 0.38f);
                break;

            default: // Blooming Flower
                float r = 18f * c.Scale;
                for (int i = 0; i < 6; i++)
                {
                    float a = i * MathF.Tau / 6f + MathF.Sin(c.Phase * 0.4f) * 0.12f;
                    batch.FillCircle(c.Pos + new Vector2(MathF.Cos(a) * r, MathF.Sin(a) * r), r * 0.6f, c.Tint, 0.39f);
                }
                batch.FillCircle(c.Pos, r * 0.5f, Color.FromHex("#F7D154"), 0.41f);
                break;
        }
    }

    private uint NextUInt() { _rng = _rng * 1664525u + 1013904223u; return _rng; }
    private float NextFloat() => (NextUInt() >> 8) / 16777216f;
}
