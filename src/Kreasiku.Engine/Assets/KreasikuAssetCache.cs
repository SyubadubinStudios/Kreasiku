using Blitz.Net.Animation;
using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Assets;

/// <summary>
/// Centralized, leak-free asset cache for Rodin 2D art, sprite-gen idle animations,
/// projected shadows, and procedural soft particle textures.
/// </summary>
public sealed class KreasikuAssetCache
{
    public Texture2D? KampungBackdrop { get; private set; }
    public Texture2D? HeroBackdrop { get; private set; }
    public Texture2D SoftCircleTexture { get; }
    public Texture2D SparkleTexture { get; }

    private readonly Dictionary<CompanionId, SpriteAnimation> _mascotIdleAnims = new();
    private readonly Dictionary<CompanionId, Texture2D> _mascotShadows = new();
    private readonly Dictionary<CompanionId, Texture2D> _mascotSheets = new();
    private readonly string _spritesDir;
    private readonly Func<string, Stream?>? _streamProvider;

    public KreasikuAssetCache(string? spritesDir = null, Func<string, Stream?>? streamProvider = null)
    {
        _spritesDir = spritesDir ?? ResolveSpritesDirectory();
        _streamProvider = streamProvider;
        SoftCircleTexture = CreateRadialSoftTexture(32, star: false);
        SparkleTexture = CreateRadialSoftTexture(32, star: true);
        LoadDiskAssets();
    }

    public SpriteAnimator CreateMascotAnimator(CompanionId id)
    {
        var animator = new SpriteAnimator();
        if (_mascotIdleAnims.TryGetValue(id, out var anim))
        {
            animator.Add(anim);
            animator.Play("idle", restart: true);
        }
        return animator;
    }

    public Texture2D? GetMascotShadow(CompanionId id) =>
        _mascotShadows.TryGetValue(id, out var s) ? s : null;

    public TextureRegion? GetMascotStaticFrame(CompanionId id)
    {
        if (_mascotIdleAnims.TryGetValue(id, out var anim) && anim.Frames.Length > 0)
            return anim.Frames[0];
        return null;
    }

    private Texture2D? TryLoadPng(string fileName)
    {
        if (_streamProvider is not null)
        {
            using var stream = _streamProvider(fileName);
            if (stream is not null) return Texture2D.LoadPng(stream);
        }

        if (Directory.Exists(_spritesDir))
        {
            var path = Path.Combine(_spritesDir, fileName);
            if (File.Exists(path)) return Texture2D.LoadPng(path);
        }
        return null;
    }

    private void LoadDiskAssets()
    {
        KampungBackdrop = TryLoadPng("kampung_pelangi_game.png");
        HeroBackdrop = TryLoadPng("hero_splash_game.png");

        (CompanionId Id, string Key)[] mascots =
        [
            (CompanionId.Kiki, "kiki"),
            (CompanionId.Bimo, "bimo"),
            (CompanionId.Naya, "naya"),
            (CompanionId.Lala, "lala"),
            (CompanionId.Jaka, "jaka")
        ];

        foreach (var (id, key) in mascots)
        {
            var tex = TryLoadPng($"mascot_{key}_idle_sheet.png");
            if (tex is not null)
            {
                _mascotSheets[id] = tex;
                int frameHeight = tex.Height;
                int frameCount = Math.Max(1, tex.Width / Math.Max(1, frameHeight));
                int frameWidth = tex.Width / frameCount;
                var frames = new TextureRegion[frameCount];
                for (int i = 0; i < frameCount; i++)
                {
                    frames[i] = new TextureRegion(tex, new RectI(i * frameWidth, 0, frameWidth, frameHeight));
                }
                _mascotIdleAnims[id] = new SpriteAnimation("idle", frames, fps: 7.5f, LoopMode.Loop);
            }

            var shadowTex = TryLoadPng($"mascot_{key}_shadow.png");
            if (shadowTex is not null)
            {
                _mascotShadows[id] = shadowTex;
            }
        }
    }

    private static string ResolveSpritesDirectory()
    {
        var baseDir = AppContext.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(baseDir, "Assets", "Sprites"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "Kreasiku.App", "Assets", "Sprites"),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Sprites")
        ];
        foreach (var c in candidates)
        {
            if (Directory.Exists(c)) return c;
        }
        return candidates[0];
    }

    private static Texture2D CreateRadialSoftTexture(int size, bool star)
    {
        var tex = new Texture2D(size, size);
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = MathF.Sqrt(dx * dx + dy * dy);
                float alpha;
                if (!star)
                {
                    alpha = Math.Clamp(1f - dist, 0f, 1f);
                    alpha *= alpha;
                }
                else
                {
                    float ax = MathF.Abs(dx);
                    float ay = MathF.Abs(dy);
                    float cross = MathF.Max(0f, 1f - MathF.Min(ax * 4.5f + ay * 0.9f, ay * 4.5f + ax * 0.9f));
                    float core = MathF.Max(0f, 1f - dist * 1.4f);
                    alpha = Math.Clamp(MathF.Max(cross, core * core), 0f, 1f);
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.MarkDirty();
        return tex;
    }
}
