using System.Numerics;
using System.Text.Json;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using Kreasiku.Core.Audio;
using Kreasiku.Core.Models;

namespace Kreasiku.Engine.Scenes;

/// <summary>
/// Rumah Musik: Interactive Nusantara Music Composer (Angklung, Gamelan, Kendang, Kolintang, Suling, Rebana, Piano, Xylophone)
/// with 8-step loop sequencer, live Blitz.Net.Audio FFT Spectrum Visualizer, and Cross-Game Soundtrack export!
/// </summary>
public sealed class MusicStudioScene : IKreasikuScene
{
    private const int Steps = 8;
    private const int Rows = 6;

    public StudioKind Kind => StudioKind.RumahMusik;
    public int SelectedSubOption { get; private set; }

    private InstrumentKind _instrument = InstrumentKind.Angklung;
    private readonly bool[] _grid = new bool[Steps * Rows];
    private readonly float[] _barFlash = new float[8];
    private bool _playingLoop;
    private int _currentStep;
    private float _stepTimer;
    private int _bpm = 112;

    private static readonly Color[] NoteColors =
    [
        Color.FromHex("#E55A43"),
        Color.FromHex("#F4A226"),
        Color.FromHex("#F7D154"),
        Color.FromHex("#1D9A72"),
        Color.FromHex("#2A82D9"),
        Color.FromHex("#6875D9"),
        Color.FromHex("#E85583"),
        Color.FromHex("#0D9488")
    ];

    public MusicStudioScene()
    {
        // Cheerful starter Nusantara Angklung melody so kids hear joy on first Play!
        _grid[5 * Steps + 0] = true; // Do
        _grid[4 * Steps + 1] = true; // Re
        _grid[3 * Steps + 2] = true; // Mi
        _grid[2 * Steps + 3] = true; // Sol
        _grid[1 * Steps + 4] = true; // La
        _grid[2 * Steps + 5] = true; // Sol
        _grid[3 * Steps + 6] = true; // Mi
        _grid[0 * Steps + 7] = true; // Do'
    }

    public void OnEnter(SceneRuntimeContext ctx) { }

    public IReadOnlyList<SceneOptionDescriptor> GetSubOptions() =>
    [
        new(0, "Angklung", "Angklung", "#D97706"),
        new(1, "Gamelan", "Gamelan", "#B45309"),
        new(2, "Kolintang", "Kolintang", "#9A5B25"),
        new(3, "Suling", "Bamboo Flute", "#1D9A72"),
        new(4, "Kendang", "Kendang Drum", "#E55A43"),
        new(5, "Piano", "Piano", "#2A82D9")
    ];

    public void SelectSubOption(SceneRuntimeContext ctx, int index)
    {
        SelectedSubOption = Math.Clamp(index, 0, 5);
        _instrument = SelectedSubOption switch
        {
            0 => InstrumentKind.Angklung,
            1 => InstrumentKind.Gamelan,
            2 => InstrumentKind.Kolintang,
            3 => InstrumentKind.Suling,
            4 => InstrumentKind.Kendang,
            _ => InstrumentKind.Piano
        };
        ctx.Audio.PlayNote(_instrument, 2, 0.75f);
    }

    public void TriggerPrimaryAction(SceneRuntimeContext ctx)
    {
        _playingLoop = !_playingLoop;
        _stepTimer = 0f;
        if (_playingLoop)
        {
            ctx.Repository.AwardCreativeStars(3, "budaya");
            TriggerStep(ctx, _currentStep);
        }
    }

    public void Clear(SceneRuntimeContext ctx)
    {
        Array.Clear(_grid);
        _playingLoop = false;
    }

    public string[] GetReusableTags() => ["soundtrack", "gallery_art"];

    public string GetCustomCreationJson() => JsonSerializer.Serialize(new MusicSequenceData
    {
        Instrument = _instrument,
        Bpm = _bpm,
        Steps = Steps,
        Rows = Rows,
        Grid = (bool[])_grid.Clone()
    });

    public void Update(SceneRuntimeContext ctx, InputState input, float dt, double totalTime)
    {
        for (int i = 0; i < _barFlash.Length; i++)
            _barFlash[i] = MathF.Max(0f, _barFlash[i] - dt * 3.8f);

        if (_playingLoop)
        {
            float stepDur = 60f / _bpm * 0.5f;
            _stepTimer += dt;
            if (_stepTimer >= stepDur)
            {
                _stepTimer -= stepDur;
                _currentStep = (_currentStep + 1) % Steps;
                TriggerStep(ctx, _currentStep);
            }
        }

        if (input.IsPressed(MouseButton.Left))
        {
            var m = input.MousePosition;
            // Check 8 playable Nusantara instrument bars at bottom
            for (int n = 0; n < 8; n++)
            {
                var r = GetBarRect(ctx, n);
                if (r.Contains(m))
                {
                    ctx.Audio.PlayNote(_instrument, n, 0.85f, (n - 3.5f) * 0.18f);
                    _barFlash[n] = 1f;
                    ctx.Vfx.SpawnSparkles(r.Center, NoteColors[n], 12);
                    return;
                }
            }

            // Check 8x6 loop sequencer cells
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Steps; col++)
                {
                    var cell = GetCellRect(ctx, row, col);
                    if (cell.Contains(m))
                    {
                        int idx = row * Steps + col;
                        _grid[idx] = !_grid[idx];
                        if (_grid[idx])
                        {
                            int noteIdx = Rows - 1 - row;
                            ctx.Audio.PlayNote(_instrument, noteIdx, 0.72f);
                            _barFlash[noteIdx] = 0.85f;
                            ctx.Vfx.SpawnSparkles(cell.Center, NoteColors[noteIdx], 8);
                        }
                        return;
                    }
                }
            }
        }
    }

    public void Draw(SceneRuntimeContext ctx, SpriteBatch batch, double totalTime)
    {
        batch.FillRect(new Rect(0, 0, ctx.Width, ctx.Height), Color.FromHex("#FAF5EB"), 0f);

        // Live FFT Audio Spectrum Visualizer Header!
        var bands = ctx.Audio.SampleSpectrumBands();
        float vizStartX = 110f;
        float vizW = (ctx.Width - 220f) / bands.Length;
        for (int i = 0; i < bands.Length; i++)
        {
            float level = Math.Clamp(bands[i] * 5.5f, 0.08f, 1f);
            float h = level * 68f;
            var r = new Rect(vizStartX + i * vizW + 4, 102f - h, vizW - 8, h);
            batch.FillRect(r, NoteColors[i % NoteColors.Length].WithAlpha(0.75f), 0.08f);
        }

        // Loop Composer Grid (6 notes x 8 steps)
        for (int row = 0; row < Rows; row++)
        {
            int noteIdx = Rows - 1 - row;
            batch.DrawString(BitmapFont.Default, NusantaraAudioService.NoteNames[noteIdx],
                new Vector2(62f, GetCellRect(ctx, row, 0).Center.Y - 7f), Color.FromHex("#64564A"), 1.35f, 0.14f);

            for (int col = 0; col < Steps; col++)
            {
                var cell = GetCellRect(ctx, row, col);
                bool active = _grid[row * Steps + col];
                bool isPlayhead = _playingLoop && col == _currentStep;

                batch.FillRect(new Rect(cell.X - 2, cell.Y - 2, cell.Width + 4, cell.Height + 4),
                    isPlayhead ? Color.FromHex("#F4A226").WithAlpha(0.65f) : Color.FromHex("#E6D8C5"), 0.09f);
                batch.FillRect(cell, active ? NoteColors[noteIdx] : Color.FromHex("#FFFDF8"), 0.11f);
                if (active)
                    batch.FillCircle(cell.Center, 7f, Color.White.WithAlpha(0.55f), 0.13f);
            }
        }

        // 8 Interactive Nusantara Instrument Keys (Angklung tubes / Gamelan bars)
        for (int n = 0; n < 8; n++)
        {
            var r = GetBarRect(ctx, n);
            float lift = _barFlash[n] * 10f;
            var drawRect = new Rect(r.X, r.Y - lift, r.Width, r.Height);
            batch.FillRect(new Rect(drawRect.X + 4, drawRect.Y + 6, drawRect.Width, drawRect.Height), Color.FromHex("#3A2414").WithAlpha(0.14f), 0.14f);
            batch.FillRect(drawRect, Color.Lerp(NoteColors[n], Color.White, _barFlash[n] * 0.35f), 0.16f);
            batch.FillCircle(new Vector2(drawRect.Center.X, drawRect.Top + 18), 6f, Color.FromHex("#FFFDF8").WithAlpha(0.7f), 0.18f);
            string lbl = NusantaraAudioService.NoteNames[n];
            var sz = BitmapFont.Default.MeasureString(lbl, 1.55f);
            batch.DrawString(BitmapFont.Default, lbl, new Vector2(drawRect.Center.X - sz.X * 0.5f, drawRect.Bottom - 30f), Color.White, 1.55f, 0.19f);
        }
    }

    private void TriggerStep(SceneRuntimeContext ctx, int step)
    {
        for (int row = 0; row < Rows; row++)
        {
            if (_grid[row * Steps + step])
            {
                int noteIdx = Rows - 1 - row;
                ctx.Audio.PlayNote(_instrument, noteIdx, 0.72f, (step - 3.5f) * 0.15f);
                _barFlash[noteIdx] = 1f;
                ctx.Vfx.SpawnSparkles(GetCellRect(ctx, row, step).Center, NoteColors[noteIdx], 6);
            }
        }
    }

    private static Rect GetCellRect(SceneRuntimeContext ctx, int row, int col)
    {
        float startX = 118f;
        float startY = 114f;
        float cellW = (ctx.Width - 210f) / Steps;
        float cellH = 48f;
        return new Rect(startX + col * cellW + 5, startY + row * cellH + 4, cellW - 10, cellH - 8);
    }

    private static Rect GetBarRect(SceneRuntimeContext ctx, int noteIndex)
    {
        float startX = 110f;
        float w = (ctx.Width - 220f) / 8f;
        float barH = 180f - noteIndex * 9f;
        float y = ctx.Height - barH - 96f;
        return new Rect(startX + noteIndex * w + 6, y, w - 12, barH);
    }
}
