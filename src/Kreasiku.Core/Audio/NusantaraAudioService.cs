using Blitz.Net.Audio;
using Kreasiku.Core.Models;

namespace Kreasiku.Core.Audio;

/// <summary>
/// Allocation-conscious Nusantara procedural audio & SFX engine powered by Blitz.Net.Audio + OpenAL fallback.
/// Synthesizes Angklung, Gamelan, Kendang, Kolintang, Suling, Rebana, Piano, Xylophone, and playful UI SFX.
/// </summary>
public sealed class NusantaraAudioService : IDisposable
{
    private const int SampleRate = 44100;
    private readonly AudioMixer _mixer;
    private readonly IAudioOutput _output;
    private readonly SpectrumAnalyzer _analyzer;
    private readonly Dictionary<(InstrumentKind, int), AudioClip> _noteCache = new();
    private readonly Dictionary<UiSfxKind, AudioClip> _sfxCache = new();
    private readonly float[] _spectrumBands = new float[16];
    private bool _soundEnabled = true;
    private bool _disposed;

    // Pentatonic Nusantara / Pelog-friendly cheerful C-major-pentatonic + upper C scale (Hz)
    public static readonly float[] NoteFrequencies =
    [
        261.63f, // C4 (Do)
        293.66f, // D4 (Re)
        329.63f, // E4 (Mi)
        392.00f, // G4 (Sol)
        440.00f, // A4 (La)
        523.25f, // C5 (Do')
        587.33f, // D5 (Re')
        659.25f  // E5 (Mi')
    ];

    public static readonly string[] NoteNames = ["Do", "Re", "Mi", "Sol", "La", "Do'", "Re'", "Mi'"];

    public NusantaraAudioService(Func<AudioMixer, IAudioOutput>? outputFactory = null)
    {
        _mixer = new AudioMixer(SampleRate, maxVoices: 32, masterLimiter: true);
        _analyzer = new SpectrumAnalyzer(512);
        _mixer.Sfx.Volume = 0.85f;
        _mixer.Music.Volume = 0.70f;
        _mixer.Ui.Volume = 0.75f;

        PrewarmSfx();

        _output = outputFactory is not null
            ? outputFactory(_mixer)
            : new NullAudioOutput();
    }

    public bool SoundEnabled
    {
        get => _soundEnabled;
        set
        {
            _soundEnabled = value;
            _mixer.Master.Volume = value ? 1.0f : 0.0f;
        }
    }

    public float SfxVolume
    {
        get => _mixer.Sfx.Volume;
        set
        {
            var v = Math.Clamp(value, 0f, 1f);
            _mixer.Sfx.Volume = v;
            _mixer.Ui.Volume = v * 0.9f;
        }
    }

    public float MusicVolume
    {
        get => _mixer.Music.Volume;
        set => _mixer.Music.Volume = Math.Clamp(value, 0f, 1f);
    }

    public AudioMixer Mixer => _mixer;

    public void PlaySfx(UiSfxKind kind, float volume = 0.7f, float pitch = 1.0f)
    {
        if (!_soundEnabled || _disposed) return;
        if (_sfxCache.TryGetValue(kind, out var clip))
        {
            _mixer.Play(clip, Math.Clamp(volume, 0f, 1f), 0f, pitch, false, _mixer.Ui);
        }
    }

    public void PlayNote(InstrumentKind instrument, int noteIndex, float volume = 0.78f, float pan = 0f)
    {
        if (!_soundEnabled || _disposed) return;
        noteIndex = Math.Clamp(noteIndex, 0, NoteFrequencies.Length - 1);
        var clip = GetOrSynthesizeNote(instrument, noteIndex);
        _mixer.Play(clip, Math.Clamp(volume, 0f, 1f), Math.Clamp(pan, -0.8f, 0.8f), 1.0f, false, _mixer.Music);
    }

    public ReadOnlySpan<float> SampleSpectrumBands()
    {
        _analyzer.Analyze(_mixer.Scope);
        _analyzer.GetBands(_spectrumBands, SampleRate, 110f, 4800f);
        return _spectrumBands;
    }

    public AudioClip GetOrSynthesizeNote(InstrumentKind instrument, int noteIndex)
    {
        noteIndex = Math.Clamp(noteIndex, 0, NoteFrequencies.Length - 1);
        var key = (instrument, noteIndex);
        if (_noteCache.TryGetValue(key, out var cached)) return cached;

        float freq = NoteFrequencies[noteIndex];
        AudioClip clip = instrument switch
        {
            InstrumentKind.Angklung => SynthesizeAngklung(freq),
            InstrumentKind.Gamelan => SynthesizeGamelan(freq),
            InstrumentKind.Kendang => SynthesizeKendang(freq * 0.42f),
            InstrumentKind.Kolintang => SynthesizeKolintang(freq),
            InstrumentKind.Suling => SynthesizeSuling(freq * 1.5f),
            InstrumentKind.Rebana => SynthesizeRebana(freq * 0.6f),
            InstrumentKind.Xylophone => SynthesizeKolintang(freq * 1.25f),
            _ => SynthesizePiano(freq)
        };

        clip = _mixer.Prepare(clip);
        _noteCache[key] = clip;
        return clip;
    }

    private void PrewarmSfx()
    {
        _sfxCache[UiSfxKind.ButtonPop] = _mixer.Prepare(ToneGenerator.Generate(Waveform.Sine, 580f, 0.065f, 0.45f, SampleRate, 0.004f, 0.055f, 0.5f));
        _sfxCache[UiSfxKind.Sparkle] = _mixer.Prepare(SynthesizeSparkleChime());
        _sfxCache[UiSfxKind.PaintDab] = _mixer.Prepare(ToneGenerator.Generate(Waveform.Triangle, 340f, 0.045f, 0.30f, SampleRate, 0.003f, 0.038f, 0.5f));
        _sfxCache[UiSfxKind.WaterSplash] = _mixer.Prepare(SynthesizeWaterDrop());
        _sfxCache[UiSfxKind.OrigamiFold] = _mixer.Prepare(ToneGenerator.Generate(Waveform.Triangle, 460f, 0.07f, 0.32f, SampleRate, 0.004f, 0.06f, 0.5f));
        _sfxCache[UiSfxKind.SeedDrop] = _mixer.Prepare(SynthesizeKolintang(620f, 0.12f));
        _sfxCache[UiSfxKind.Fanfare] = _mixer.Prepare(SynthesizeFanfare());
        _sfxCache[UiSfxKind.CameraClick] = _mixer.Prepare(SfxSynth.Generate(SfxPreset.Blip, 42UL, SampleRate));
    }

    private static AudioClip SynthesizeAngklung(float freq)
    {
        // Bamboo dual-octave harmonic + gentle 18 Hz wooden shake tremolo
        const float dur = 0.55f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Min(1f, t / 0.015f) * MathF.Exp(-t * 4.5f);
            float trem = 0.65f + 0.35f * MathF.Sin(2f * MathF.PI * 19f * t);
            float tone = 0.65f * MathF.Sin(2f * MathF.PI * freq * t)
                       + 0.25f * MathF.Sin(2f * MathF.PI * freq * 2.0f * t)
                       + 0.10f * MathF.Sin(2f * MathF.PI * freq * 3.01f * t);
            buf[i] = tone * env * trem * 0.72f;
        }
        return new AudioClip(buf, 1, SampleRate, $"angklung_{freq:F0}");
    }

    private static AudioClip SynthesizeGamelan(float freq)
    {
        // Metallic bronze saron shimmer (ombak slight detuned pair + 2.76x bell partial)
        const float dur = 0.90f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Min(1f, t / 0.005f) * MathF.Exp(-t * 3.2f);
            float ombak = 0.5f * MathF.Sin(2f * MathF.PI * freq * t)
                        + 0.45f * MathF.Sin(2f * MathF.PI * (freq + 3.8f) * t);
            float shimmer = 0.22f * MathF.Sin(2f * MathF.PI * freq * 2.76f * t) * MathF.Exp(-t * 7.5f);
            buf[i] = (ombak + shimmer) * env * 0.68f;
        }
        return new AudioClip(buf, 1, SampleRate, $"gamelan_{freq:F0}");
    }

    private static AudioClip SynthesizeKendang(float baseFreq)
    {
        // Warm Indonesian hand drum pitch bend + skin slap transient
        const float dur = 0.26f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float f = baseFreq * (1f + 1.15f * MathF.Exp(-t * 28f));
            phase += 2f * MathF.PI * f / SampleRate;
            float env = MathF.Exp(-t * 14f);
            float slap = (i < 400 ? MathF.Sin(i * 0.9f) * (1f - i / 400f) * 0.3f : 0f);
            buf[i] = (MathF.Sin(phase) * env + slap) * 0.8f;
        }
        return new AudioClip(buf, 1, SampleRate, $"kendang_{baseFreq:F0}");
    }

    private static AudioClip SynthesizeKolintang(float freq, float dur = 0.42f)
    {
        // Minahasa resonant wood bar mallet strike
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Min(1f, t / 0.003f) * MathF.Exp(-t * 8.5f);
            float wood = 0.75f * MathF.Sin(2f * MathF.PI * freq * t)
                       + 0.25f * MathF.Sin(2f * MathF.PI * freq * 3.92f * t) * MathF.Exp(-t * 24f);
            buf[i] = wood * env * 0.78f;
        }
        return new AudioClip(buf, 1, SampleRate, $"kolintang_{freq:F0}");
    }

    private static AudioClip SynthesizeSuling(float freq)
    {
        // Soft Sundanese/Balinese bamboo flute with gentle vibrato
        const float dur = 0.65f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Min(1f, t / 0.06f) * (t > dur - 0.14f ? MathF.Max(0f, (dur - t) / 0.14f) : 1f);
            float vib = 1f + 0.012f * MathF.Sin(2f * MathF.PI * 5.4f * t);
            phase += 2f * MathF.PI * freq * vib / SampleRate;
            float tone = 0.82f * MathF.Sin(phase) + 0.18f * MathF.Sin(phase * 2f);
            buf[i] = tone * env * 0.58f;
        }
        return new AudioClip(buf, 1, SampleRate, $"suling_{freq:F0}");
    }

    private static AudioClip SynthesizeRebana(float freq)
    {
        const float dur = 0.22f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        uint rng = 1337u;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            rng = rng * 1664525u + 1013904223u;
            float noise = ((rng >> 16) / 32768f - 1f);
            float body = MathF.Sin(2f * MathF.PI * freq * (1f + 0.4f * MathF.Exp(-t * 20f)) * t) * MathF.Exp(-t * 16f);
            float jingle = noise * MathF.Exp(-t * 22f) * 0.35f;
            buf[i] = (body * 0.65f + jingle) * 0.72f;
        }
        return new AudioClip(buf, 1, SampleRate, $"rebana_{freq:F0}");
    }

    private static AudioClip SynthesizePiano(float freq)
    {
        const float dur = 0.62f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Min(1f, t / 0.004f) * MathF.Exp(-t * 5.2f);
            float tone = 0.65f * MathF.Sin(2f * MathF.PI * freq * t)
                       + 0.22f * MathF.Sin(2f * MathF.PI * freq * 2f * t)
                       + 0.10f * MathF.Sin(2f * MathF.PI * freq * 3f * t);
            buf[i] = tone * env * 0.72f;
        }
        return new AudioClip(buf, 1, SampleRate, $"piano_{freq:F0}");
    }

    private static AudioClip SynthesizeSparkleChime()
    {
        const float dur = 0.36f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        float[] notes = [523.25f, 659.25f, 783.99f, 1046.5f];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float s = 0f;
            for (int k = 0; k < notes.Length; k++)
            {
                float dt = t - k * 0.055f;
                if (dt > 0f) s += MathF.Sin(2f * MathF.PI * notes[k] * dt) * MathF.Exp(-dt * 14f) * 0.32f;
            }
            buf[i] = s;
        }
        return new AudioClip(buf, 1, SampleRate, "sfx_sparkle");
    }

    private static AudioClip SynthesizeWaterDrop()
    {
        const float dur = 0.15f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float f = 320f + t * 2400f;
            phase += 2f * MathF.PI * f / SampleRate;
            buf[i] = MathF.Sin(phase) * MathF.Exp(-t * 24f) * 0.55f;
        }
        return new AudioClip(buf, 1, SampleRate, "sfx_water");
    }

    private static AudioClip SynthesizeFanfare()
    {
        const float dur = 0.72f;
        int n = (int)(SampleRate * dur);
        var buf = new float[n];
        float[] chord = [523.25f, 659.25f, 783.99f, 1046.5f];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float s = 0f;
            for (int k = 0; k < chord.Length; k++)
            {
                float dt = t - k * 0.08f;
                if (dt > 0f)
                {
                    s += (0.7f * MathF.Sin(2f * MathF.PI * chord[k] * dt) + 0.3f * MathF.Sin(4f * MathF.PI * chord[k] * dt))
                         * MathF.Exp(-dt * 5.5f) * 0.26f;
                }
            }
            buf[i] = s;
        }
        return new AudioClip(buf, 1, SampleRate, "sfx_fanfare");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _output.Stop();
        _output.Dispose();
    }
}
