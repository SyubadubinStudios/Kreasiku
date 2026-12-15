using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Rumah Origami: Step-by-step interactive paper folding (Plane, Boat, Crane, Frog, Butterfly, Star)
/// with playable physics test mode!
/// </summary>
public sealed class OrigamiScene : IKreasikuScene
{
    public StudioKind Kind => StudioKind.RumahOrigami;
    public int SelectedSubOption { get; private set; }

    private int _foldStep;
    private const int MaxSteps = 4;
    private float _foldAnim;
    private bool _playing;
    private Vector2 _toyPos;
    private Vector2 _toyVel;
    private float _playTime;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _toyPos = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f);
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Pesawat", "Paper Plane", "#2A82D9"),
        new(1, "Perahu", "Paper Boat", "#0D9488"),
        new(2, "Burung", "Paper Crane", "#E85583"),
        new(3, "Katak", "Hopping Frog", "#1D9A72"),
        new(4, "Bintang", "Origami Star", "#F4A226")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 4);
        _foldStep = 0;
        _foldAnim = 0f;
        _playing = false;
        _toyPos = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f);
        ctx.Audio.PlaySfx(UiSfxKind.OrigamiFold, 0.7f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        if (_foldStep < MaxSteps)
        {
            _foldStep++;
            _foldAnim = 0f;
            ctx.Audio.PlaySfx(UiSfxKind.OrigamiFold, 0.8f, 0.9f + _foldStep * 0.1f);
            ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.5f), ctx.SelectedColor, 18);
            if (_foldStep == MaxSteps)
            {
                ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.7f);
                ctx.Repository.AwardCreativeStars(4, "origami");
                ctx.Vfx.SpawnConfetti(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.46f), 36);
            }
        }
        else
        {
            _playing = !_playing;
            _playTime = 0f;
            _toyPos = new Vector2(ctx.Width * 0.25f, ctx.Height * 0.56f);
            _toyVel = new Vector2(210f, -95f);
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.75f);
        }
    }

    public void Clear(SceneRuntimeContext ctx) => SelectSubOption(ctx, SelectedSubOption);

    public string[] GetReusableTags() => ["gallery_art", "playground_prop"];

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        _foldAnim = MathF.Min(1f, _foldAnim + dt * 3.8f);

        if (input.IsPressed(MouseButton.Left))
        {
            var center = new Vector2(ctx.Width * 0.5f, ctx.Height * 0.52f);
            if (Vector2.Distance(input.MousePosition, center) < 200f)
                TriggerPrimaryAction(ctx);
        }

        if (_playing)
        {
            _playTime += dt;
            if (SelectedSubOption == 0) // Plane glides in graceful arcs
            {
                _toyPos.X = (ctx.Width * 0.12f) + ((_playTime * 220f) % (ctx.Width * 0.78f));
                _toyPos.Y = ctx.Height * 0.44f + MathF.Sin(_playTime * 3.5f) * 68f;
            }
            else if (SelectedSubOption == 1) // Boat sails on gentle waves
            {
                _toyPos.X = (ctx.Width * 0.15f) + ((_playTime * 130f) % (ctx.Width * 0.70f));
                _toyPos.Y = ctx.Height * 0.62f + MathF.Sin(_playTime * 5f) * 14f;
            }
            else if (SelectedSubOption == 3) // Frog hops!
            {
                _toyPos.X = (ctx.Width * 0.18f) + ((_playTime * 165f) % (ctx.Width * 0.66f));
                _toyPos.Y = ctx.Height * 0.64f - MathF.Abs(MathF.Sin(_playTime * 4.5f)) * 120f;
            }
            else // Bird / Star dances across sky
            {
                _toyPos.X = ctx.Width * 0.5f + MathF.Cos(_playTime * 2.1f) * 240f;
                _toyPos.Y = ctx.Height * 0.48f + MathF.Sin(_playTime * 3.2f) * 90f;
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Soft sunlit origami craft mat
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#F5F0E6"), 0f);
        // Subtle craft grid
        for (int x = 40; x < ctx.Width; x += 48)
            batch.FillRect(new Rect(x, 0, 1, ctx.Height), Color.FromHex("#D6CBB8").WithAlpha(0.35f), 0.02f);
        for (int y = 40; y < ctx.Height; y += 48)
            batch.FillRect(new Rect(0, y, ctx.Width, 1), Color.FromHex("#D6CBB8").WithAlpha(0.35f), 0.02f);

        if (_playing && SelectedSubOption == 1)
        {
            // Animated water stream for paper boat!
            batch.FillRect(new Rect(0, ctx.Height * 0.62f, ctx.Width, ctx.Height * 0.38f), Color.FromHex("#7DD3FC").WithAlpha(0.55f), 0.06f);
        }

        var c = _playing ? _toyPos : new Vector2(ctx.Width * 0.5f, ctx.Height * 0.50f);
        var main = ctx.SelectedColor;
        var shade = Color.Lerp(main, Color.FromHex("#2B211A"), 0.22f);
        var light = Color.Lerp(main, Color.White, 0.32f);
        float s = _playing ? 0.68f : 1.0f + (1f - _foldAnim) * 0.06f;

        if (_foldStep == 0)
        {
            // Flat square origami paper with diagonal crease hint
            var r = new Rect(c.X - 150, c.Y - 150, 300, 300);
            batch.FillRect(new Rect(r.X + 8, r.Y + 10, r.Width, r.Height), Color.FromHex("#3A2414").WithAlpha(0.12f), 0.1f);
            batch.FillRect(r, main, 0.12f);
            batch.DrawLine(new Vector2(r.Left, r.Top), new Vector2(r.Right, r.Bottom), Color.White.WithAlpha(0.75f), 3f, 0.14f);
        }
        else if (_foldStep == 1)
        {
            // First triangular fold
            batch.FillTriangle(c + new Vector2(0, -155), c + new Vector2(-160, 130), c + new Vector2(160, 130), main, 0.12f);
            batch.FillTriangle(c + new Vector2(0, -155), c + new Vector2(0, 130), c + new Vector2(160, 130), shade, 0.13f);
            batch.DrawLine(c + new Vector2(0, -155), c + new Vector2(0, 130), Color.White.WithAlpha(0.7f), 2.5f, 0.14f);
        }
        else if (_foldStep == 2)
        {
            // Diamond folded base
            batch.FillTriangle(c + new Vector2(0, -165), c + new Vector2(-135, 10), c + new Vector2(0, 165), main, 0.12f);
            batch.FillTriangle(c + new Vector2(0, -165), c + new Vector2(135, 10), c + new Vector2(0, 165), light, 0.13f);
            batch.FillTriangle(c + new Vector2(0, 10), c + new Vector2(-135, 10), c + new Vector2(0, 165), shade, 0.14f);
        }
        else if (_foldStep == 3)
        {
            // Wing/hull shaping fold
            batch.FillTriangle(c + new Vector2(0, -150), c + new Vector2(-175, 45), c + new Vector2(175, 45), main, 0.12f);
            batch.FillTriangle(c + new Vector2(-90, 45), c + new Vector2(90, 45), c + new Vector2(0, 145), shade, 0.13f);
            batch.FillTriangle(c + new Vector2(0, -150), c + new Vector2(0, 45), c + new Vector2(175, 45), light, 0.14f);
        }
        else
        {
            // Completed interactive Origami model!
            DrawCompletedModel(batch, SelectedSubOption, c, s, main, light, shade, (float)totalTime);
        }

        // Fold Progress Dots along bottom
        for (int i = 0; i <= MaxSteps; i++)
        {
            var dotPos = new Vector2(ctx.Width * 0.5f - 88 + i * 44, ctx.Height - 54f);
            batch.FillCircle(dotPos, i <= _foldStep ? 11f : 8f,
                i <= _foldStep ? Color.FromHex("#1D9A72") : Color.FromHex("#D6CBB8"), 0.30f);
        }

        string status = _foldStep < MaxSteps
            ? (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? $"Lipatan {_foldStep}/{MaxSteps} — Klik kertas atau tombol untuk melipat!" : $"Fold {_foldStep}/{MaxSteps} — Click paper or action button to fold!")
            : (_playing
                ? (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Asyik! Origamimu sedang bermain!" : "Awesome! Your origami is in action!")
                : (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Selesai! Klik 'Mainkan!' untuk menguji origamimu!" : "Complete! Click 'Play!' to test your origami!"));
        var sz = BitmapFont.Default.MeasureString(status, 1.5f);
        batch.DrawString(BitmapFont.Default, status, new Vector2((ctx.Width - sz.X) * 0.5f, 34f), Color.FromHex("#231B15"), 1.5f, 0.32f);
    }

    private static void DrawCompletedModel(SpriteBatch batch, int model, Vector2 c, float s, Color main, Color light, Color shade, float t)
    {
        switch (model)
        {
            case 0: // Paper Plane
                batch.FillTriangle(c + new Vector2(160 * s, 0), c + new Vector2(-130 * s, -90 * s), c + new Vector2(-70 * s, 10 * s), light, 0.2f);
                batch.FillTriangle(c + new Vector2(160 * s, 0), c + new Vector2(-70 * s, 10 * s), c + new Vector2(-110 * s, 85 * s), main, 0.21f);
                batch.FillTriangle(c + new Vector2(160 * s, 0), c + new Vector2(-70 * s, 10 * s), c + new Vector2(-30 * s, 32 * s), shade, 0.22f);
                break;
            case 1: // Paper Boat
                batch.FillTriangle(c + new Vector2(0, -125 * s), c + new Vector2(-95 * s, 18 * s), c + new Vector2(95 * s, 18 * s), light, 0.2f);
                batch.FillQuad(c + new Vector2(-165 * s, 15 * s), c + new Vector2(165 * s, 15 * s), c + new Vector2(110 * s, 95 * s), c + new Vector2(-110 * s, 95 * s), main, 0.22f);
                batch.FillTriangle(c + new Vector2(0, -125 * s), c + new Vector2(0, 18 * s), c + new Vector2(95 * s, 18 * s), shade, 0.21f);
                break;
            case 2: // Origami Crane
                float flap = MathF.Sin(t * 7f) * 28f * s;
                batch.FillTriangle(c + new Vector2(-10 * s, 0), c + new Vector2(-155 * s, -95 * s + flap), c + new Vector2(45 * s, -20 * s), light, 0.2f);
                batch.FillTriangle(c + new Vector2(10 * s, 0), c + new Vector2(155 * s, -85 * s - flap), c + new Vector2(-35 * s, 35 * s), main, 0.21f);
                batch.FillTriangle(c + new Vector2(-35 * s, 35 * s), c + new Vector2(60 * s, 45 * s), c + new Vector2(130 * s, -35 * s), shade, 0.22f);
                break;
            case 3: // Hopping Frog
                batch.FillTriangle(c + new Vector2(0, -110 * s), c + new Vector2(-110 * s, 40 * s), c + new Vector2(110 * s, 40 * s), main, 0.2f);
                batch.FillTriangle(c + new Vector2(-110 * s, 40 * s), c + new Vector2(-150 * s, 95 * s), c + new Vector2(-40 * s, 70 * s), shade, 0.21f);
                batch.FillTriangle(c + new Vector2(110 * s, 40 * s), c + new Vector2(150 * s, 95 * s), c + new Vector2(40 * s, 70 * s), shade, 0.21f);
                batch.FillCircle(c + new Vector2(-36 * s, -32 * s), 14 * s, Color.White, 0.23f);
                batch.FillCircle(c + new Vector2(36 * s, -32 * s), 14 * s, Color.White, 0.23f);
                batch.FillCircle(c + new Vector2(-36 * s, -32 * s), 6 * s, Color.FromHex("#231B15"), 0.24f);
                batch.FillCircle(c + new Vector2(36 * s, -32 * s), 6 * s, Color.FromHex("#231B15"), 0.24f);
                break;
            default: // Origami Star
                for (int i = 0; i < 6; i++)
                {
                    float a = i * MathF.Tau / 6f + t * 0.4f;
                    var tip = c + new Vector2(MathF.Cos(a) * 145 * s, MathF.Sin(a) * 145 * s);
                    var l = c + new Vector2(MathF.Cos(a - 0.5f) * 55 * s, MathF.Sin(a - 0.5f) * 55 * s);
                    var r = c + new Vector2(MathF.Cos(a + 0.5f) * 55 * s, MathF.Sin(a + 0.5f) * 55 * s);
                    batch.FillTriangle(c, tip, l, main, 0.2f);
                    batch.FillTriangle(c, tip, r, i % 2 == 0 ? light : shade, 0.21f);
                }
                break;
        }
    }
}

/// <summary>
/// Powers both Bengkel Kreatif (Recycle Craft Workshop) and Pabrik Mainan (Modular Toy Factory).
/// Kids snap together eco-materials or modular toy parts, color them, and test-launch them live!
/// </summary>
public sealed class CraftWorkshopScene : IKreasikuScene
{
    private readonly bool _isToyFactory;
    public StudioKind Kind => _isToyFactory ? StudioKind.PabrikMainan : StudioKind.BengkelKreatif;
    public int SelectedSubOption { get; private set; }

    private int _assembledParts = 1;
    private bool _testing;
    private float _testProgress;
    private Color _bodyColor = Color.FromHex("#2A82D9");
    private Color _accentColor = Color.FromHex("#F4A226");

    public CraftWorkshopScene(bool isToyFactory) => _isToyFactory = isToyFactory;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        _bodyColor = ctx.SelectedColor;
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() => _isToyFactory
        ? [
            new(0, "Robot Nusantara", "Nusantara Robot", "#2563EB"),
            new(1, "Mobil Pelangi", "Rainbow Car", "#E55A43"),
            new(2, "Pesawat Kincir", "Propeller Plane", "#1D9A72"),
            new(3, "Kapal Mainan", "Toy Ship", "#0D9488")
        ]
        : [
            new(0, "Roket Botol", "Bottle Rocket", "#E55A43"),
            new(1, "Robot Kotak Susu", "Milkbox Robot", "#1D9A72"),
            new(2, "Mobil Tutup Botol", "Cap Mini Car", "#F4A226"),
            new(3, "Rumah Kardus", "Cardboard House", "#9A5B25")
        ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 3);
        _assembledParts = 1;
        _testing = false;
        _testProgress = 0f;
        ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.65f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        if (_assembledParts < 4)
        {
            _assembledParts++;
            _accentColor = ctx.SelectedColor;
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.7f);
            ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.5f), _accentColor, 20);
        }
        else
        {
            _testing = !_testing;
            _testProgress = 0f;
            ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.75f);
            ctx.Repository.AwardCreativeStars(4, _isToyFactory ? "dekorator" : "daur");
            ctx.Vfx.SpawnConfetti(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.45f), 32);
        }
    }

    public void Clear(SceneRuntimeContext ctx)
    {
        _assembledParts = 1;
        _testing = false;
        _testProgress = 0f;
    }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            // Clicking workbench adds parts or repaints
            if (m.Y > 110 && m.Y < ctx.Height - 90)
            {
                _bodyColor = ctx.SelectedColor;
                if (_assembledParts < 4)
                    TriggerPrimaryAction(ctx);
                else
                {
                    ctx.Audio.PlaySfx(UiSfxKind.PaintDab, 0.6f);
                    ctx.Vfx.SpawnSparkles(m, _bodyColor, 10);
                }
            }
        }

        if (_testing)
        {
            _testProgress += dt;
            if ((int)(_testProgress * 15) % 2 == 0)
            {
                var exhaustPos = SelectedSubOption == 0 && !_isToyFactory
                    ? new Vector2(ctx.Width * 0.5f, ctx.Height * 0.68f - (_testProgress * 180f % 420f) + 60f)
                    : new Vector2((ctx.Width * 0.15f + (_testProgress * 220f % (ctx.Width * 0.72f))) - 70f, ctx.Height * 0.60f);
                ctx.Vfx.SpawnSparkles(exhaustPos, Color.FromHex("#F4A226"), 2);
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Warm workshop backdrop
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), _isToyFactory ? Color.FromHex("#EEF5FB") : Color.FromHex("#F5EFE6"), 0f);
        // Wooden craft bench
        batch.FillRect(new Rect(0, ctx.Height * 0.72f, ctx.Width, ctx.Height * 0.28f), Color.FromHex("#D6B68F"), 0.04f);
        batch.FillRect(new Rect(0, ctx.Height * 0.72f, ctx.Width, 8f), Color.FromHex("#B58E63"), 0.05f);

        float cx = ctx.Width * 0.5f;
        float cy = ctx.Height * 0.52f;
        if (_testing)
        {
            if (!_isToyFactory && SelectedSubOption == 0)
                cy = ctx.Height * 0.66f - (_testProgress * 180f % 420f);
            else
                cx = ctx.Width * 0.16f + (_testProgress * 210f % (ctx.Width * 0.70f));
        }

        var c = new Vector2(cx, cy);
        var main = _bodyColor;
        var accent = _accentColor;
        var cardboard = Color.FromHex("#C89B6E");

        // Render assembled craft based on blueprint & stage (1..4)
        if (!_isToyFactory && SelectedSubOption == 0) // Bottle Rocket
        {
            batch.FillRect(new Rect(c.X - 44, c.Y - 75, 88, 165), main, 0.15f);
            if (_assembledParts >= 2)
                batch.FillTriangle(c + new Vector2(0, -145), c + new Vector2(-46, -75), c + new Vector2(46, -75), accent, 0.16f);
            if (_assembledParts >= 3)
            {
                batch.FillTriangle(c + new Vector2(-44, 30), c + new Vector2(-96, 105), c + new Vector2(-44, 90), accent, 0.16f);
                batch.FillTriangle(c + new Vector2(44, 30), c + new Vector2(96, 105), c + new Vector2(44, 90), accent, 0.16f);
            }
            if (_assembledParts >= 4)
            {
                batch.FillCircle(c + new Vector2(0, -20), 26f, Color.FromHex("#E0F2FE"), 0.18f);
                batch.DrawCircle(c + new Vector2(0, -20), 26f, Color.FromHex("#231B15"), 4f, 0.19f);
            }
        }
        else if (SelectedSubOption == 1 && !_isToyFactory || (_isToyFactory && SelectedSubOption == 0)) // Robot
        {
            batch.FillRect(new Rect(c.X - 66, c.Y - 45, 132, 135), main, 0.15f);
            if (_assembledParts >= 2)
            {
                batch.FillRect(new Rect(c.X - 50, c.Y - 128, 100, 76), Color.Lerp(main, Color.White, 0.18f), 0.16f);
                batch.FillCircle(c + new Vector2(-22, -92), 11f, Color.FromHex("#F7D154"), 0.18f);
                batch.FillCircle(c + new Vector2(22, -92), 11f, Color.FromHex("#F7D154"), 0.18f);
            }
            if (_assembledParts >= 3)
            {
                float wave = _testing ? MathF.Sin((float)totalTime * 10f) * 18f : 0f;
                batch.FillRect(new Rect(c.X - 102, c.Y - 30 + wave, 32, 82), accent, 0.16f);
                batch.FillRect(new Rect(c.X + 70, c.Y - 30 - wave, 32, 82), accent, 0.16f);
                batch.FillRect(new Rect(c.X - 42, c.Y + 90, 30, 56), cardboard, 0.15f);
                batch.FillRect(new Rect(c.X + 12, c.Y + 90, 30, 56), cardboard, 0.15f);
            }
            if (_assembledParts >= 4)
            {
                batch.DrawLine(c + new Vector2(0, -128), c + new Vector2(0, -162), Color.FromHex("#231B15"), 4f, 0.17f);
                batch.FillCircle(c + new Vector2(0, -168), 11f, Color.FromHex("#E55A43"), 0.18f);
            }
        }
        else if (SelectedSubOption == 2 && !_isToyFactory || (_isToyFactory && SelectedSubOption == 1)) // Mini Car
        {
            batch.FillRect(new Rect(c.X - 115, c.Y - 10, 230, 72), main, 0.15f);
            if (_assembledParts >= 2)
                batch.FillRect(new Rect(c.X - 65, c.Y - 68, 130, 62), Color.Lerp(main, Color.White, 0.25f), 0.16f);
            if (_assembledParts >= 3)
            {
                batch.FillCircle(c + new Vector2(-68, 62), 34f, Color.FromHex("#231B15"), 0.18f);
                batch.FillCircle(c + new Vector2(68, 62), 34f, Color.FromHex("#231B15"), 0.18f);
                batch.FillCircle(c + new Vector2(-68, 62), 16f, accent, 0.19f);
                batch.FillCircle(c + new Vector2(68, 62), 16f, accent, 0.19f);
            }
            if (_assembledParts >= 4)
                batch.FillCircle(c + new Vector2(105, 16), 13f, Color.FromHex("#F7D154"), 0.19f);
        }
        else // Cardboard House / Toy Ship / Plane
        {
            batch.FillRect(new Rect(c.X - 115, c.Y - 25, 230, 125), cardboard, 0.15f);
            if (_assembledParts >= 2)
                batch.FillTriangle(c + new Vector2(-140, -25), c + new Vector2(0, -135), c + new Vector2(140, -25), main, 0.16f);
            if (_assembledParts >= 3)
            {
                batch.FillRect(new Rect(c.X - 28, c.Y + 32, 56, 68), accent, 0.17f);
                batch.FillRect(new Rect(c.X - 92, c.Y + 8, 46, 46), Color.FromHex("#E0F2FE"), 0.17f);
                batch.FillRect(new Rect(c.X + 46, c.Y + 8, 46, 46), Color.FromHex("#E0F2FE"), 0.17f);
            }
            if (_assembledParts >= 4)
                batch.FillCircle(c + new Vector2(0, -78), 18f, Color.FromHex("#F7D154"), 0.18f);
        }

        // Assembly progress badges
        string prompt = _assembledParts < 4
            ? (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? $"Komponen {_assembledParts}/4 terpasang — Klik mainan untuk merakit!" : $"Part {_assembledParts}/4 assembled — Click to snap the next part!")
            : (ctx.Localization.CurrentLanguage == AppLanguage.Indonesian ? "Mainan siap! Klik 'Luncurkan / Uji!' untuk mencoba di arena!" : "Ready! Click 'Launch / Test!' to test it live!");
        var sz = BitmapFont.Default.MeasureString(prompt, 1.5f);
        batch.DrawString(BitmapFont.Default, prompt, new Vector2((ctx.Width - sz.X) * 0.5f, 34f), Color.FromHex("#231B15"), 1.5f, 0.30f);
    }
}
