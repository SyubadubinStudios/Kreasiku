using System.Numerics;
using System.Text.Json;
using Blitz.Net.Animation;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Catalog;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Taman Main Bebas (Creative Playground): Combines the child's saved paintings, batik banners,
/// animated sprite-gen mascots, bouncy toys, and custom Nusantara soundtrack in one living world!
/// </summary>
public sealed class CreativePlaygroundScene : IKreasikuScene
{
    private sealed class PlacedProp
    {
        public string Label = "";
        public Texture2D? Texture;
        public Vector2 Pos;
        public float Phase;
        public Color FrameColor;
    }

    public StudioKind Kind => StudioKind.CreativePlayground;
    public int SelectedSubOption { get; private set; }

    private readonly List<PlacedProp> _props = new();
    private readonly Dictionary<CompanionId, SpriteAnimator> _mascots = new();
    private int _dragIdx = -1;
    private bool _musicPlaying;
    private MusicSequenceData? _soundtrack;
    private float _stepTimer;
    private int _step;

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (_mascots.Count == 0)
        {
            foreach (var c in KampungCatalog.Companions)
                _mascots[c.Id] = ctx.Assets.CreateMascotAnimator(c.Id);
        }

        _props.Clear();
        int count = 0;
        foreach (var rec in ctx.Repository.Creations.Take(6))
        {
            var tex = ctx.Repository.LoadCreationTexture(rec.Id);
            if (tex is null) continue;
            _props.Add(new PlacedProp
            {
                Label = rec.Name,
                Texture = tex,
                Pos = new Vector2(210 + (count % 3) * 360, 220 + (count / 3) * 210),
                Phase = count * 0.9f,
                FrameColor = Color.FromHex(KampungCatalog.NusantaraPalette[count % KampungCatalog.NusantaraPalette.Length])
            });
            count++;
        }

        _soundtrack = null;
        var song = ctx.Repository.GetById(ctx.Repository.Profile.ActiveSoundtrackCreationId)
                   ?? ctx.Repository.Creations.FirstOrDefault(c => c.ReusableAs.Contains("soundtrack"));
        if (song?.CustomDataJson is not null)
        {
            try { _soundtrack = JsonSerializer.Deserialize<MusicSequenceData>(song.CustomDataJson); } catch { }
        }
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Pesta Pagi", "Morning Party", "#F4A226"),
        new(1, "Festival Senja", "Sunset Festival", "#E55A43"),
        new(2, "Malam Lentera", "Lantern Gala", "#2A82D9")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 2);
        ctx.TimeOfDay = (TimeOfDayMode)SelectedSubOption;
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.7f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        _musicPlaying = !_musicPlaying;
        ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.75f);
        ctx.Vfx.SpawnConfetti(new Vector2(ctx.Width * 0.5f, ctx.Height * 0.35f), 46);
    }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        foreach (var a in _mascots.Values) a.Update(dt);

        var m = input.MousePosition;
        if (input.IsPressed(MouseButton.Left))
        {
            _dragIdx = -1;
            for (int i = _props.Count - 1; i >= 0; i--)
            {
                if (Vector2.Distance(m, _props[i].Pos) < 95f)
                {
                    _dragIdx = i;
                    ctx.Audio.PlaySfx(UiSfxKind.ButtonPop, 0.6f);
                    break;
                }
            }
            if (_dragIdx < 0)
            {
                ctx.Vfx.SpawnSparkles(m, ctx.SelectedColor, 14);
                ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.5f);
            }
        }
        else if (_dragIdx >= 0 && input.IsDown(MouseButton.Left))
        {
            _props[_dragIdx].Pos = Vector2.Lerp(_props[_dragIdx].Pos, m, MathF.Min(1f, dt * 15f));
        }
        else if (input.IsReleased(MouseButton.Left))
        {
            _dragIdx = -1;
        }

        if (_musicPlaying && _soundtrack is not null)
        {
            float dur = 60f / Math.Max(60, _soundtrack.Bpm) * 0.5f;
            _stepTimer += dt;
            if (_stepTimer >= dur)
            {
                _stepTimer -= dur;
                for (int r = 0; r < _soundtrack.Rows; r++)
                    if (_soundtrack.Grid[r * _soundtrack.Steps + _step])
                        ctx.Audio.PlayNote(_soundtrack.Instrument, _soundtrack.Rows - 1 - r, 0.45f);
                _step = (_step + 1) % _soundtrack.Steps;
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        if (ctx.Assets.HeroBackdrop is { } hero)
        {
            var tint = SelectedSubOption == 2 ? Color.FromHex("#5C6F9C") : SelectedSubOption == 1 ? Color.FromHex("#FFD4A8") : Color.White;
            batch.Draw(new TextureRegion(hero), new Rect(0, 0, ctx.Width, ctx.Height), tint, 0f);
        }
        else
        {
            batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#CBEAF7"), 0f);
        }

        // All 5 animated sprite-gen mascots celebrating along the foreground!
        int idx = 0;
        foreach (var (id, anim) in _mascots)
        {
            float x = 155f + idx * 222f;
            float y = ctx.Height - 105f + MathF.Sin((float)totalTime * 3.4f + idx) * 8f;
            if (anim.Current is not null)
            {
                var f = anim.CurrentFrame;
                batch.Draw(f, new Vector2(x, y), Color.White, 0f,
                    new Vector2(f.Width * 0.5f, f.Height * 0.72f), new Vector2(0.58f, 0.58f), SpriteEffects.None, 0.25f);
            }
            idx++;
        }

        // Draggable child creations floating like festive gallery booths!
        foreach (var p in _props)
        {
            if (p.Texture is null) continue;
            float bob = MathF.Sin((float)totalTime * 2.2f + p.Phase) * 5f;
            var r = new Rect(p.Pos.X - 96, p.Pos.Y - 68 + bob, 192, 136);
            batch.FillRect(new Rect(r.X - 8, r.Y - 8, r.Width + 16, r.Height + 28), Color.FromHex("#FFFDF8"), 0.16f);
            batch.DrawRect(new Rect(r.X - 8, r.Y - 8, r.Width + 16, r.Height + 28), p.FrameColor, 4f, 0.17f);
            batch.Draw(new TextureRegion(p.Texture), r, Color.White, 0.18f);
            batch.DrawString(BitmapFont.Default, p.Label, new Vector2(r.X + 4, r.Bottom + 5), Color.FromHex("#231B15"), 1.15f, 0.19f);
        }

        if (_props.Count == 0)
        {
            string hint = ctx.Localization.CurrentLanguage == AppLanguage.Indonesian
                ? "Simpan karya dari studio mana saja, lalu mereka akan tampil hidup di Taman Main ini!"
                : "Save creations from any studio to see them come alive together in this Playground!";
            var sz = BitmapFont.Default.MeasureString(hint, 1.5f);
            batch.FillRect(new Rect((ctx.Width - sz.X) * 0.5f - 20, 44, sz.X + 40, 44), Color.FromHex("#FFFDF8").WithAlpha(0.92f), 0.30f);
            batch.DrawString(BitmapFont.Default, hint, new Vector2((ctx.Width - sz.X) * 0.5f, 58), Color.FromHex("#231B15"), 1.5f, 0.32f);
        }
    }
}

/// <summary>
/// Interactive Side-Scrolling Credits Parade ("Pawai Kredit Kampung Pelangi")
/// proudly honoring Ariana Mischa Fadhila dari Syubadubin Studios!
/// </summary>
public sealed class CreditsParadeScene : IKreasikuScene
{
    private readonly record struct CreditFloat(string Eyebrow, string TitleId, string TitleEn, string SubId, string SubEn, Color Accent, CompanionId Mascot);

    public StudioKind Kind => StudioKind.CreditsParade;
    public int SelectedSubOption { get; private set; }

    private readonly Dictionary<CompanionId, SpriteAnimator> _mascots = new();
    private float _scrollX;
    private float _speed = 115f;
    private float _fireworkTimer;

    private static readonly CreditFloat[] ParadeFloats =
    [
        new("CREATOR & LEAD VISIONARY",
            "Dibuat oleh Ariana Mischa Fadhila",
            "Created by Ariana Mischa Fadhila",
            "dari Syubadubin Studios - Karya Penuh Cinta & Imajinasi",
            "from Syubadubin Studios - Crafted with Love & Imagination",
            Color.FromHex("#E55A43"), CompanionId.Kiki),

        new("WORLD & ART DIRECTION",
            "Kampung Pelangi - Dunia Imajinasi Anak Nusantara",
            "Kampung Pelangi - Indonesian Kids Imagination World",
            "15 Studio Kreatif | Lintas-Kreasi | Ramah Keluarga",
            "15 Creative Studios | Cross-Game Creation | Family Safe",
            Color.FromHex("#F4A226"), CompanionId.Naya),

        new("ENGINE & AUDIO ARCHITECTURE",
            ".NET 10 + Avalonia UI + Blitz.Net 2D Engine",
            ".NET 10 + Avalonia UI + Blitz.Net 2D Engine",
            "Sintesis Angklung, Gamelan, Kendang, Kolintang & Suling",
            "Live Angklung, Gamelan, Kendang, Kolintang & Suling Synth",
            Color.FromHex("#1D9A72"), CompanionId.Jaka),

        new("2D ART & SPRITE PIPELINE",
            "Ilustrasi Storybook Rodin MCP + Animasi sprite-gen",
            "Rodin MCP Storybook Art + sprite-gen Animations",
            "5 Sahabat Pendamping: Kiki, Bimo, Naya, Lala & Jaka",
            "5 Companion Mascots: Kiki, Bimo, Naya, Lala & Jaka",
            Color.FromHex("#2A82D9"), CompanionId.Bimo),

        new("TERIMA KASIH | THANK YOU",
            "Imajinasi Tanpa Batas, Kreasi Penuh Warna!",
            "Limitless Imagination, Colorful Creations!",
            "Syubadubin Studios | 2026 | Klik langit untuk kembang api!",
            "Syubadubin Studios | 2026 | Click the sky for fireworks!",
            Color.FromHex("#E85583"), CompanionId.Lala)
    ];

    public void OnEnter(SceneRuntimeContext ctx)
    {
        if (_mascots.Count == 0)
        {
            foreach (var c in KampungCatalog.Companions)
                _mascots[c.Id] = ctx.Assets.CreateMascotAnimator(c.Id);
        }
        _scrollX = ctx.Width + 80f;
        ctx.Audio.PlaySfx(UiSfxKind.Fanfare, 0.7f);
    }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Santai", "Relaxed", "#1D9A72"),
        new(1, "Ceria", "Festive", "#F4A226"),
        new(2, "Jeda", "Pause", "#E55A43")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 2);
        _speed = SelectedSubOption switch { 0 => 85f, 1 => 155f, _ => 0f };
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        // Launch festive fireworks!
        ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.8f);
        ctx.Vfx.SpawnFirework(new Vector2(ctx.Width * 0.30f, ctx.Height * 0.24f), 34);
        ctx.Vfx.SpawnFirework(new Vector2(ctx.Width * 0.70f, ctx.Height * 0.22f), 34);
    }

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        foreach (var a in _mascots.Values) a.Update(dt);

        _scrollX -= _speed * dt;
        float totalParadeWidth = ParadeFloats.Length * 720f + ctx.Width + 240f;
        if (_scrollX < -ParadeFloats.Length * 720f)
            _scrollX = ctx.Width + 120f;

        _fireworkTimer += dt;
        if (_fireworkTimer >= 2.3f)
        {
            _fireworkTimer = 0f;
            float fx = 180f + ((float)(totalTime * 193) % (ctx.Width - 360f));
            ctx.Vfx.SpawnFirework(new Vector2(fx, 130f + ((float)(totalTime * 47) % 120f)), 24);
        }

        if (input.IsPressed(MouseButton.Left))
        {
            ctx.Audio.PlaySfx(UiSfxKind.Sparkle, 0.75f);
            ctx.Vfx.SpawnFirework(input.MousePosition, 38);
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        // Golden Sunset Kampung Pelangi Parade Backdrop
        if (ctx.Assets.KampungBackdrop is { } bg)
            batch.Draw(new TextureRegion(bg), new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#FFD6AE"), 0f);
        else
            batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#FCE7C8"), 0f);

        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#2E1D3B").WithAlpha(0.32f), 0.03f);

        // Festive Nusantara Pennant Bunting across top
        Color[] flags = [Color.FromHex("#E55A43"), Color.FromHex("#F4A226"), Color.FromHex("#1D9A72"), Color.FromHex("#2A82D9"), Color.FromHex("#E85583")];
        for (int i = 0; i < 24; i++)
        {
            float fx = i * 54f;
            float sway = MathF.Sin((float)totalTime * 3f + i * 0.5f) * 4f;
            batch.FillTriangle(new Vector2(fx, 0), new Vector2(fx + 48, 0), new Vector2(fx + 24 + sway, 46), flags[i % flags.Length], 0.08f);
        }

        // Permanent pride ribbon neatly positioned below top-left studio pill
        string topCredit = ctx.Localization.T("app.credit.line");
        var topSz = BitmapFont.Default.MeasureString(topCredit, 1.75f);
        var topPill = new Rect((ctx.Width - topSz.X) * 0.5f - 28, 102, topSz.X + 56, 46);
        batch.FillRect(new Rect(topPill.X - 4, topPill.Y - 4, topPill.Width + 8, topPill.Height + 8), Color.FromHex("#F4A226").WithAlpha(0.75f), 0.12f);
        batch.FillRect(topPill, Color.FromHex("#FFFDF8"), 0.14f);
        batch.DrawString(BitmapFont.Default, topCredit, new Vector2(topPill.X + 28, topPill.Y + 14), Color.FromHex("#231B15"), 1.8f, 0.16f);

        // Parade Ground Road
        batch.FillRect(new Rect(0, ctx.Height - 135f, ctx.Width, 135f), Color.FromHex("#D6B185").WithAlpha(0.90f), 0.10f);

        // Side-Scrolling Credit Banner Floats carried by Sprite-Gen Animated Mascots!
        bool isId = ctx.Localization.CurrentLanguage == AppLanguage.Indonesian;
        for (int i = 0; i < ParadeFloats.Length; i++)
        {
            var fl = ParadeFloats[i];
            float x = _scrollX + i * 720f;
            if (x > ctx.Width + 320 || x < -680) continue;

            float marchBob = MathF.Abs(MathF.Sin((float)totalTime * 5.2f + i * 1.4f)) * -12f;
            float cardY = ctx.Height * 0.34f + MathF.Sin((float)totalTime * 2.2f + i) * 6f;

            // Double-Bezel Side-Scrolling Float Card
            var card = new Rect(x, cardY, 560, 178);
            batch.FillRect(new Rect(card.X + 6, card.Y + 10, card.Width, card.Height), Color.FromHex("#231B15").WithAlpha(0.24f), 0.18f);
            batch.FillRect(new Rect(card.X - 6, card.Y - 6, card.Width + 12, card.Height + 12), fl.Accent, 0.19f);
            batch.FillRect(card, Color.FromHex("#FFFDF8"), 0.21f);
            batch.FillRect(new Rect(card.X, card.Y, card.Width, 10), fl.Accent, 0.22f);

            batch.DrawString(BitmapFont.Default, fl.Eyebrow, new Vector2(card.X + 28, card.Y + 28), fl.Accent, 1.3f, 0.24f);
            batch.DrawString(BitmapFont.Default, isId ? fl.TitleId : fl.TitleEn, new Vector2(card.X + 28, card.Y + 64), Color.FromHex("#231B15"), 1.85f, 0.24f);
            batch.DrawString(BitmapFont.Default, isId ? fl.SubId : fl.SubEn, new Vector2(card.X + 28, card.Y + 114), Color.FromHex("#64564A"), 1.32f, 0.24f);

            // Animated Mascot marching proudly right beside their float!
            if (_mascots.TryGetValue(fl.Mascot, out var anim) && anim.Current is not null)
            {
                var frame = anim.CurrentFrame;
                var mPos = new Vector2(x + 92f, ctx.Height - 96f + marchBob);
                batch.Draw(frame, mPos, Color.White, 0f,
                    new Vector2(frame.Width * 0.5f, frame.Height * 0.72f), new Vector2(0.72f, 0.72f), SpriteEffects.None, 0.28f);
            }
        }
    }
}
