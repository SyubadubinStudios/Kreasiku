using System.Numerics;
using Blitz.Net.Animation;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Catalog;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Living interactive Kampung Pelangi panoramic world map with Rodin 2D art,
/// sprite-gen animated mascots, time-of-day atmosphere, drifting clouds, butterflies, and 15 studio landmarks.
/// </summary>
public sealed class KampungPelangiScene : IKreasikuScene
{
    public StudioKind Kind => StudioKind.KampungPelangi;
    public int SelectedSubOption { get; private set; }

    private readonly Dictionary<CompanionId, SpriteAnimator> _mascots = new();
    private readonly float[] _hoverSpring = new float[15];
    private int _hoveredIndex = -1;
    private float _ambientTimer;
    private bool _initialized;

    private static readonly (CompanionId Id, float X, float Y, float Scale)[] VillageMascots =
    [
        (CompanionId.Kiki, 0.21f, 0.78f, 0.48f),
        (CompanionId.Bimo, 0.36f, 0.36f, 0.40f),
        (CompanionId.Naya, 0.47f, 0.65f, 0.45f),
        (CompanionId.Lala, 0.85f, 0.67f, 0.44f),
        (CompanionId.Jaka, 0.65f, 0.52f, 0.43f)
    ];

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (!_initialized)
        {
            foreach (var (id, _, _, _) in VillageMascots)
                _mascots[id] = ctx.Assets.CreateMascotAnimator(id);
            _initialized = true;
        }
        SelectedSubOption = (int)ctx.TimeOfDay;
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Pagi Cerah", "Sunny Morning", "#F4A226"),
        new(1, "Senja Emas", "Golden Sunset", "#E55A43"),
        new(2, "Lentera Malam", "Lantern Night", "#2A82D9")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 2);
        ctx.TimeOfDay = (TimeOfDayMode)SelectedSubOption;
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.55f);
        ctx.Vfx.SpawnSparkles(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.24f), Color.FromHex("#FFE28A"), 18);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Cycle time of day joyfully
        SelectSubOption(ctx, (SelectedSubOption + 1) % 3);
    }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        foreach (var anim in _mascots.Values)
            anim.Update(dt);

        _ambientTimer += dt;
        if (_ambientTimer >= (ctx.TimeOfDay == TimeOfDayMode.MalamLentera ? 0.16f : 0.42f))
        {
            _ambientTimer = 0f;
            ctx.Vfx.SpawnAmbientMote(ctx.Width, ctx.Height, ctx.TimeOfDay == TimeOfDayMode.MalamLentera);
        }

        var mouse = input.MousePosition;
        _hoveredIndex = -1;

        var studios = KampungCatalog.Studios;
        for (int i = 0; i < studios.Count; i++)
        {
            var s = studios[i];
            var pos = new Vector2(s.MapX * ctx.Width, s.MapY * ctx.Height);
            float dist = Vector2.Distance(mouse, pos);
            bool hit = dist <= 34f;
            if (hit) _hoveredIndex = i;

            float target = hit ? 1f : 0f;
            _hoverSpring[i] += (target - _hoverSpring[i]) * MathF.Min(1f, dt * 12f);

            if (hit && input.IsPressed(MouseButton.Left))
            {
                ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.8f);
                ctx.Vfx.SpawnSparkles(pos, Color.FromHex(s.AccentHex), 16);
                ctx.RequestNavigate(s.Kind);
                return;
            }
        }

        // Clicking on any mascot makes them greet with a sparkle!
        if (input.IsPressed(MouseButton.Left) && _hoveredIndex < 0)
        {
            foreach (var (id, mx, my, _) in VillageMascots)
            {
                var mp = new Vector2(mx * ctx.Width, my * ctx.Height);
                if (Vector2.Distance(mouse, mp) <= 52f)
                {
                    var comp = KampungCatalog.GetCompanion(id);
                    ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.7f);
                    ctx.Vfx.SpawnSparkles(mp - new Vector2(0, 24), Color.FromHex(comp.AccentHex), 18);
                    ctx.RequestCompanionSpeech($"{comp.Name}: {ctx.Localization.T(comp.GreetingKey)}");
                    return;
                }
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        var fullRect = new Rect(0, 0, ctx.Width, ctx.Height);

        // 1. Panoramic Rodin 2D Kampung Pelangi Backdrop
        if (ctx.Assets.KampungBackdrop is { } bg)
        {
            var tint = ctx.TimeOfDay switch
            {
                TimeOfDayMode.SoreSenja => Color.FromHex("#FFD4A8"),
                TimeOfDayMode.MalamLentera => Color.FromHex("#5C6F9C"),
                _ => Color.White
            };
            batch.Draw(new TextureRegion(bg), fullRect, tint, 0f);
        }
        else
        {
            batch.FillRect(fullRect, Color.FromHex("#CBEAF7"), 0f);
        }

        // 2. Time-of-Day Atmospheric Wash & Drifting Paper Clouds
        if (ctx.TimeOfDay == TimeOfDayMode.SoreSenja)
            batch.FillRect(fullRect, Color.FromHex("#F59E0B").WithAlpha(0.14f), 0.05f);
        else if (ctx.TimeOfDay == TimeOfDayMode.MalamLentera)
            batch.FillRect(fullRect, Color.FromHex("#1A2342").WithAlpha(0.38f), 0.05f);

        DrawDriftingClouds(batch, ctx.Width, totalTime, ctx.TimeOfDay);
        DrawOceanSparkles(batch, ctx.Width, ctx.Height, totalTime);
        DrawButterflies(batch, ctx.Width, ctx.Height, totalTime);

        // 3. Animated Sprite-Gen Mascots standing in Kampung Pelangi
        for (int m = 0; m < VillageMascots.Length; m++)
        {
            var (id, mx, my, scale) = VillageMascots[m];
            var pos = new Vector2(mx * ctx.Width, my * ctx.Height);
            float bob = MathF.Sin((float)totalTime * 2.4f + m * 1.3f) * 3.5f;

            if (ctx.Assets.GetMascotShadow(id) is { } sh)
            {
                batch.Draw(new TextureRegion(sh),
                    new Vector2(pos.X, pos.Y + 42f * scale),
                    Color.White.WithAlpha(0.65f), 0f,
                    new Vector2(sh.Width * 0.5f, sh.Height * 0.5f),
                    new Vector2(scale * 0.85f, scale * 0.85f), SpriteEffects.None, 0.22f);
            }

            if (_mascots.TryGetValue(id, out var anim) && anim.Current is not null)
            {
                var frame = anim.CurrentFrame;
                batch.Draw(frame,
                    new Vector2(pos.X, pos.Y + bob),
                    Color.White, 0f,
                    new Vector2(frame.Width * 0.5f, frame.Height * 0.72f),
                    new Vector2(scale, scale), SpriteEffects.None, 0.26f);
            }
        }

        // 4. Interactive Double-Bezel Landmark Pins for all 15 Kampung Pelangi Studios
        var studios = KampungCatalog.Studios;
        for (int i = 0; i < studios.Count; i++)
        {
            var s = studios[i];
            float hover = _hoverSpring[i];
            float pulse = MathF.Sin((float)totalTime * 3.1f + i * 0.6f);
            var pos = new Vector2(s.MapX * ctx.Width, s.MapY * ctx.Height + pulse * 2.2f - hover * 5f);
            var accent = Color.FromHex(s.AccentHex);

            // Soft lantern halo in night mode or on hover
            float haloRadius = 24f + hover * 12f + (ctx.TimeOfDay == TimeOfDayMode.MalamLentera ? 8f : 0f);
            batch.Draw(new TextureRegion(ctx.Assets.SoftCircleTexture), pos,
                accent.WithAlpha(0.28f + hover * 0.28f), 0f, new Vector2(16, 16),
                new Vector2(haloRadius / 14f, haloRadius / 14f), SpriteEffects.None, 0.40f);

            // Outer Double-Bezel Tray (warm cream rim)
            float outerR = 17f + hover * 3.5f;
            batch.FillCircle(pos + new Vector2(0, 3f), outerR, Color.FromHex("#3A2414").WithAlpha(0.22f), 0.42f);
            batch.FillCircle(pos, outerR, Color.FromHex("#FDFBF5"), 0.44f);

            // Inner Color Core
            batch.FillCircle(pos, outerR - 3.5f, accent, 0.46f);
            // Tiny top specular highlight
            batch.FillCircle(pos + new Vector2(-3f, -4f), 3.2f, Color.White.WithAlpha(0.45f), 0.48f);

            // Compact number/index glyph inside pin
            string numText = (i + 1).ToString();
            var numSize = BitmapFont.Default.MeasureString(numText, 1.35f);
            batch.DrawString(BitmapFont.Default, numText, pos - numSize * 0.5f + new Vector2(0.5f, 1f), Color.FromHex("#FFFDF8"), 1.35f, 0.50f);

            // Floating studio label pill (always crisp for hovered or subtle for all)
            string label = ctx.Localization.T(s.TitleKey);
            float labelScale = hover > 0.1f ? 1.45f : 1.15f;
            var textSize = BitmapFont.Default.MeasureString(label, labelScale);
            float pillW = textSize.X + 18f;
            float pillH = textSize.Y + 10f;
            var pillRect = new Rect(
                Math.Clamp(pos.X - pillW * 0.5f, 12f, ctx.Width - pillW - 12f),
                pos.Y + outerR + 4f,
                pillW, pillH);

            float pillAlpha = 0.84f + hover * 0.16f;
            batch.FillRect(new Rect(pillRect.X - 2, pillRect.Y - 2, pillRect.Width + 4, pillRect.Height + 4),
                accent.WithAlpha(0.28f + hover * 0.42f), 0.52f);
            batch.FillRect(pillRect, Color.FromHex("#FFFDF8").WithAlpha(pillAlpha), 0.54f);
            batch.DrawString(BitmapFont.Default, label,
                new Vector2(pillRect.X + 9f, pillRect.Y + 5f),
                Color.FromHex("#231B15"), labelScale, 0.56f);
        }
    }

    private static void DrawDriftingClouds(SpriteBatch batch, int w, double totalTime, TimeOfDayMode tod)
    {
        var cloudCol = tod switch
        {
            TimeOfDayMode.SoreSenja => Color.FromHex("#FFE1C6").WithAlpha(0.62f),
            TimeOfDayMode.MalamLentera => Color.FromHex("#9FB4DF").WithAlpha(0.22f),
            _ => Color.FromHex("#FFFDF8").WithAlpha(0.58f)
        };
        for (int i = 0; i < 4; i++)
        {
            float speed = 9f + i * 3.5f;
            float cx = (float)((totalTime * speed + i * 330) % (w + 220)) - 110f;
            float cy = 54f + (i % 3) * 34f;
            batch.FillCircle(new Vector2(cx - 28, cy + 8), 22, cloudCol, 0.08f);
            batch.FillCircle(new Vector2(cx, cy), 30, cloudCol, 0.08f);
            batch.FillCircle(new Vector2(cx + 30, cy + 8), 22, cloudCol, 0.08f);
        }
    }

    private static void DrawOceanSparkles(SpriteBatch batch, int w, int h, double totalTime)
    {
        for (int i = 0; i < 9; i++)
        {
            float sx = w * (0.76f + (i % 3) * 0.075f) + MathF.Sin((float)totalTime * 1.4f + i) * 10f;
            float sy = h * (0.43f + (i / 3) * 0.07f);
            float a = 0.25f + 0.35f * MathF.Abs(MathF.Sin((float)totalTime * 2.6f + i * 0.9f));
            batch.FillRect(new Rect(sx, sy, 14f, 3f), Color.White.WithAlpha(a), 0.12f);
        }
    }

    private static void DrawButterflies(SpriteBatch batch, int w, int h, double totalTime)
    {
        Color[] wings = [Color.FromHex("#F4A226"), Color.FromHex("#E85583"), Color.FromHex("#3BB5A1")];
        for (int i = 0; i < 3; i++)
        {
            float bx = w * (0.28f + i * 0.22f) + MathF.Sin((float)totalTime * (0.7f + i * 0.2f) + i * 2f) * 68f;
            float by = h * (0.38f + (i % 2) * 0.22f) + MathF.Cos((float)totalTime * 1.4f + i) * 28f;
            float flap = 4f + 5f * MathF.Abs(MathF.Sin((float)totalTime * 11f + i));
            batch.FillCircle(new Vector2(bx - flap * 0.6f, by), flap * 0.65f, wings[i].WithAlpha(0.88f), 0.35f);
            batch.FillCircle(new Vector2(bx + flap * 0.6f, by), flap * 0.65f, wings[i].WithAlpha(0.88f), 0.35f);
        }
    }
}
