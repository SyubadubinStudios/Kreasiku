using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using Kreasiku.Engine.Assets;

namespace Kreasiku.Engine.Vfx;

/// <summary>
/// Allocation-free fixed-pool VFX engine for sparkles, paint pops, celebration confetti,
/// floating petals, water droplets, and Nusantara lantern fireflies.
/// </summary>
public sealed class KreasikuVfxManager
{
    private struct Particle
    {
        public bool Active;
        public Vector2 Pos;
        public Vector2 Vel;
        public float Age;
        public float Life;
        public float Size;
        public float Rotation;
        public float Spin;
        public Color Color;
        public byte Shape; // 0=soft glow, 1=sparkle, 2=confetti rect, 3=ring/droplet
        public float Gravity;
    }

    private readonly Particle[] _pool;
    private readonly KreasikuAssetCache _assets;
    private int _cursor;
    private uint _rng = 0x9E3779B9u;

    private static readonly Color[] CelebrationColors =
    [
        Color.FromHex("#E55A43"),
        Color.FromHex("#F4A226"),
        Color.FromHex("#1D9A72"),
        Color.FromHex("#2A82D9"),
        Color.FromHex("#E85583"),
        Color.FromHex("#F7D154")
    ];

    public KreasikuVfxManager(KreasikuAssetCache assets, int capacity = 512)
    {
        _assets = assets;
        _pool = new Particle[capacity];
    }

    public int ActiveCount { get; private set; }

    public void SpawnSparkles(Vector2 pos, Color tint, int count = 12)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = NextFloat() * MathF.Tau;
            float spd = 30f + NextFloat() * 110f;
            Emit(new Particle
            {
                Active = true,
                Pos = pos + new Vector2((NextFloat() - 0.5f) * 14f, (NextFloat() - 0.5f) * 14f),
                Vel = new Vector2(MathF.Cos(ang) * spd, MathF.Sin(ang) * spd - 25f),
                Life = 0.45f + NextFloat() * 0.45f,
                Size = 10f + NextFloat() * 14f,
                Spin = (NextFloat() - 0.5f) * 5f,
                Color = i % 3 == 0 ? Color.FromHex("#FFF7DC") : tint,
                Shape = 1,
                Gravity = 40f
            });
        }
    }

    public void SpawnConfetti(Vector2 pos, int count = 42)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = -MathF.PI * 0.5f + (NextFloat() - 0.5f) * 1.9f;
            float spd = 110f + NextFloat() * 240f;
            Emit(new Particle
            {
                Active = true,
                Pos = pos,
                Vel = new Vector2(MathF.Cos(ang) * spd, MathF.Sin(ang) * spd),
                Life = 1.1f + NextFloat() * 0.9f,
                Size = 7f + NextFloat() * 7f,
                Rotation = NextFloat() * MathF.Tau,
                Spin = (NextFloat() - 0.5f) * 10f,
                Color = CelebrationColors[i % CelebrationColors.Length],
                Shape = 2,
                Gravity = 260f
            });
        }
    }

    public void SpawnFirework(Vector2 pos, int count = 36)
    {
        var baseColor = CelebrationColors[(int)(NextFloat() * CelebrationColors.Length) % CelebrationColors.Length];
        for (int i = 0; i < count; i++)
        {
            float ang = (i / (float)count) * MathF.Tau + (NextFloat() - 0.5f) * 0.14f;
            float spd = 70f + NextFloat() * 160f;
            Emit(new Particle
            {
                Active = true,
                Pos = pos,
                Vel = new Vector2(MathF.Cos(ang) * spd, MathF.Sin(ang) * spd),
                Life = 0.75f + NextFloat() * 0.55f,
                Size = 11f + NextFloat() * 10f,
                Color = i % 2 == 0 ? baseColor : Color.FromHex("#FFE89E"),
                Shape = 1,
                Gravity = 115f
            });
        }
    }

    public void SpawnWaterDroplets(Vector2 pos, int count = 14)
    {
        var waterColor = Color.FromHex("#3BB5E5");
        for (int i = 0; i < count; i++)
        {
            Emit(new Particle
            {
                Active = true,
                Pos = pos + new Vector2((NextFloat() - 0.5f) * 32f, -10f + NextFloat() * 10f),
                Vel = new Vector2((NextFloat() - 0.5f) * 45f, 40f + NextFloat() * 90f),
                Life = 0.45f + NextFloat() * 0.35f,
                Size = 5f + NextFloat() * 5f,
                Color = i % 2 == 0 ? waterColor : Color.FromHex("#B4ECFF"),
                Shape = 3,
                Gravity = 240f
            });
        }
    }

    public void SpawnAmbientMote(float width, float height, bool lanternNight)
    {
        Emit(new Particle
        {
            Active = true,
            Pos = new Vector2(NextFloat() * width, lanternNight ? height * (0.25f + NextFloat() * 0.65f) : -12f),
            Vel = lanternNight
                ? new Vector2((NextFloat() - 0.5f) * 24f, -10f - NextFloat() * 16f)
                : new Vector2(18f + NextFloat() * 24f, 16f + NextFloat() * 20f),
            Life = 3.2f + NextFloat() * 2.5f,
            Size = lanternNight ? 10f + NextFloat() * 12f : 8f + NextFloat() * 7f,
            Spin = (NextFloat() - 0.5f) * 2f,
            Color = lanternNight ? Color.FromHex("#FFE382") : Color.FromHex("#FBCFE8"),
            Shape = lanternNight ? (byte)0 : (byte)2,
            Gravity = 0f
        });
    }

    public void Update(float dt)
    {
        int active = 0;
        for (int i = 0; i < _pool.Length; i++)
        {
            ref var p = ref _pool[i];
            if (!p.Active) continue;

            p.Age += dt;
            if (p.Age >= p.Life)
            {
                p.Active = false;
                continue;
            }

            p.Vel.Y += p.Gravity * dt;
            p.Vel *= MathF.Pow(0.96f, dt * 60f);
            p.Pos += p.Vel * dt;
            p.Rotation += p.Spin * dt;
            active++;
        }
        ActiveCount = active;
    }

    public void Draw(SpriteBatch batch)
    {
        var softRegion = new TextureRegion(_assets.SoftCircleTexture);
        var sparkRegion = new TextureRegion(_assets.SparkleTexture);

        for (int i = 0; i < _pool.Length; i++)
        {
            ref readonly var p = ref _pool[i];
            if (!p.Active) continue;

            float t = p.Age / p.Life;
            float alpha = t < 0.15f ? t / 0.15f : 1f - ((t - 0.15f) / 0.85f);
            alpha = Math.Clamp(alpha, 0f, 1f);
            var col = p.Color.WithAlpha(alpha);

            switch (p.Shape)
            {
                case 0:
                {
                    float s = p.Size * (0.7f + 0.35f * MathF.Sin(t * MathF.PI)) / 32f;
                    batch.Draw(softRegion, p.Pos, col, 0f, new Vector2(16, 16), new Vector2(s, s), SpriteEffects.None, 0.9f);
                    break;
                }
                case 1:
                {
                    float s = p.Size * (1f - 0.3f * t) / 32f;
                    batch.Draw(sparkRegion, p.Pos, col, p.Rotation, new Vector2(16, 16), new Vector2(s, s), SpriteEffects.None, 0.92f);
                    break;
                }
                case 2:
                {
                    float w = p.Size;
                    float h = p.Size * (0.5f + 0.45f * MathF.Abs(MathF.Cos(p.Rotation)));
                    batch.FillRect(new Rect(p.Pos.X - w * 0.5f, p.Pos.Y - h * 0.5f, w, h), col, 0.93f);
                    break;
                }
                default:
                    batch.FillCircle(p.Pos, p.Size * 0.5f, col, 0.91f);
                    break;
            }
        }
    }

    public void Clear()
    {
        Array.Clear(_pool);
        ActiveCount = 0;
    }

    private void Emit(in Particle p)
    {
        _pool[_cursor] = p;
        _cursor = (_cursor + 1) % _pool.Length;
    }

    private float NextFloat()
    {
        _rng = _rng * 1664525u + 1013904223u;
        return (_rng >> 8) / 16777216f;
    }
}
