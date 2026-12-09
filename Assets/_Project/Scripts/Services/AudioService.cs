using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    public enum Sfx
    {
        LetterPick,
        LetterSnap,
        Wrong,
        WordComplete,
        LevelComplete,
        Star,
        Coin,
        Button,
        Pop,
        Whoosh,
        Hint,
        Shuffle,
        Confetti,
        Pause,
        Resume,
        Treasure
    }

    /// <summary>
    /// All audio is synthesized at runtime, so the build ships with zero audio megabytes.
    /// GDD audio manifest is respected in spirit: same cue list, same tonal intent.
    /// </summary>
    public class AudioService
    {
        public static AudioService Instance { get; private set; }

        const int Rate = 22050;
        readonly Dictionary<Sfx, AudioClip> _sfx = new Dictionary<Sfx, AudioClip>();
        readonly Dictionary<string, AudioClip> _music = new Dictionary<string, AudioClip>();

        AudioSource _musicSource;
        AudioSource[] _sfxSources;
        int _sfxCursor;
        string _currentMusicId;

        public static AudioService Create(Transform parent)
        {
            var service = new AudioService();
            var go = new GameObject("Audio");
            go.transform.SetParent(parent, false);

            service._musicSource = go.AddComponent<AudioSource>();
            service._musicSource.loop = true;
            service._musicSource.playOnAwake = false;
            service._musicSource.spatialBlend = 0f;

            service._sfxSources = new AudioSource[5];
            for (int i = 0; i < service._sfxSources.Length; i++)
            {
                var src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                service._sfxSources[i] = src;
            }

            Instance = service;
            return service;
        }

        public void ApplyVolumes()
        {
            if (_musicSource != null)
                _musicSource.volume = Settings.IsSilent ? 0f : Settings.MusicVolume * 0.42f;
            for (int i = 0; i < _sfxSources.Length; i++)
                _sfxSources[i].volume = Settings.IsSilent ? 0f : Settings.SfxVolume;
        }

        public void PlaySfx(Sfx id)
        {
            if (Settings.IsSilent) return;
            var clip = GetClip(id);
            if (clip == null || _sfxSources == null) return;
            var src = _sfxSources[_sfxCursor];
            _sfxCursor = (_sfxCursor + 1) % _sfxSources.Length;
            src.volume = Settings.SfxVolume;
            src.PlayOneShot(clip, Settings.SfxVolume);
        }

        AudioClip GetClip(Sfx id)
        {
            if (_sfx.TryGetValue(id, out var existing) && existing != null) return existing;
            var clip = Synth.BuildSfx(id, Rate);
            _sfx[id] = clip;
            return clip;
        }

        public void PlayMusic(IslandTheme theme)
        {
            if (theme == null) return;
            if (_currentMusicId == theme.Id && _musicSource.isPlaying) return;

            if (!_music.TryGetValue(theme.Id, out var clip) || clip == null)
            {
                clip = Synth.BuildMusic(theme, Rate);
                _music[theme.Id] = clip;
            }

            _currentMusicId = theme.Id;
            _musicSource.clip = clip;
            _musicSource.volume = Settings.IsSilent ? 0f : Settings.MusicVolume * 0.42f;
            _musicSource.Play();
        }

        public void Duck(float amount, float seconds)
        {
            if (_musicSource == null) return;
            float baseVolume = Settings.IsSilent ? 0f : Settings.MusicVolume * 0.42f;
            _musicSource.volume = baseVolume * (1f - Mathf.Clamp01(amount));
            Tw.Delay(seconds, () => { if (_musicSource != null) _musicSource.volume = baseVolume; });
        }
    }

    /// <summary>Tiny wavetable synth: plucks, clicks, chimes and a cozy generative loop.</summary>
    public static class Synth
    {
        public static AudioClip BuildSfx(Sfx id, int rate)
        {
            float[] buf;
            switch (id)
            {
                case Sfx.LetterPick:
                    buf = Buffer(0.09f, rate);
                    AddNoise(buf, 0f, 0.05f, 0.32f, 0.35f, rate);
                    AddTone(buf, 0f, 0.07f, 900f, 700f, 0.18f, Wave.Pluck, rate);
                    break;
                case Sfx.LetterSnap:
                    buf = Buffer(0.13f, rate);
                    AddNoise(buf, 0f, 0.04f, 0.4f, 0.5f, rate);
                    AddTone(buf, 0.01f, 0.11f, 620f, 520f, 0.22f, Wave.Pluck, rate);
                    AddTone(buf, 0.02f, 0.08f, 1240f, 1100f, 0.08f, Wave.Sine, rate);
                    break;
                case Sfx.Wrong:
                    buf = Buffer(0.28f, rate);
                    AddTone(buf, 0f, 0.26f, 158f, 146f, 0.22f, Wave.SoftSquare, rate);
                    AddTone(buf, 0f, 0.26f, 79f, 74f, 0.12f, Wave.Sine, rate);
                    break;
                case Sfx.WordComplete:
                    buf = Buffer(0.6f, rate);
                    AddTone(buf, 0.00f, 0.35f, 523.25f, 523.25f, 0.22f, Wave.Pluck, rate);
                    AddTone(buf, 0.09f, 0.35f, 659.25f, 659.25f, 0.2f, Wave.Pluck, rate);
                    AddTone(buf, 0.18f, 0.40f, 783.99f, 783.99f, 0.2f, Wave.Pluck, rate);
                    AddNoise(buf, 0.18f, 0.3f, 0.06f, 0.7f, rate);
                    break;
                case Sfx.LevelComplete:
                    buf = Buffer(1.4f, rate);
                    AddTone(buf, 0.00f, 0.30f, 523.25f, 523.25f, 0.2f, Wave.Pluck, rate);
                    AddTone(buf, 0.12f, 0.30f, 659.25f, 659.25f, 0.2f, Wave.Pluck, rate);
                    AddTone(buf, 0.24f, 0.30f, 783.99f, 783.99f, 0.2f, Wave.Pluck, rate);
                    AddTone(buf, 0.36f, 0.90f, 1046.5f, 1046.5f, 0.22f, Wave.Pluck, rate);
                    AddTone(buf, 0.36f, 0.90f, 523.25f, 523.25f, 0.12f, Wave.Sine, rate);
                    AddTone(buf, 0.36f, 0.90f, 783.99f, 783.99f, 0.12f, Wave.Sine, rate);
                    break;
                case Sfx.Star:
                    buf = Buffer(0.22f, rate);
                    AddTone(buf, 0f, 0.2f, 1320f, 1760f, 0.2f, Wave.Sine, rate);
                    break;
                case Sfx.Coin:
                    buf = Buffer(0.18f, rate);
                    AddTone(buf, 0f, 0.1f, 1568f, 2093f, 0.16f, Wave.Sine, rate);
                    AddTone(buf, 0.05f, 0.12f, 2093f, 2093f, 0.1f, Wave.Sine, rate);
                    break;
                case Sfx.Button:
                    buf = Buffer(0.06f, rate);
                    AddNoise(buf, 0f, 0.03f, 0.16f, 0.6f, rate);
                    AddTone(buf, 0f, 0.05f, 1400f, 1200f, 0.1f, Wave.Sine, rate);
                    break;
                case Sfx.Pop:
                    buf = Buffer(0.2f, rate);
                    AddTone(buf, 0f, 0.18f, 700f, 240f, 0.26f, Wave.Sine, rate);
                    break;
                case Sfx.Whoosh:
                    buf = Buffer(0.3f, rate);
                    AddNoise(buf, 0f, 0.28f, 0.22f, 0.12f, rate);
                    break;
                case Sfx.Hint:
                    buf = Buffer(0.4f, rate);
                    AddTone(buf, 0.00f, 0.3f, 1046.5f, 1046.5f, 0.14f, Wave.Sine, rate);
                    AddTone(buf, 0.04f, 0.3f, 1568f, 1568f, 0.1f, Wave.Sine, rate);
                    AddTone(buf, 0.08f, 0.3f, 2093f, 2093f, 0.06f, Wave.Sine, rate);
                    break;
                case Sfx.Shuffle:
                    buf = Buffer(0.4f, rate);
                    for (int i = 0; i < 6; i++)
                        AddNoise(buf, i * 0.055f, 0.05f, 0.16f, 0.5f, rate);
                    break;
                case Sfx.Confetti:
                    buf = Buffer(0.6f, rate);
                    AddNoise(buf, 0f, 0.1f, 0.3f, 0.6f, rate);
                    AddNoise(buf, 0.12f, 0.35f, 0.16f, 0.8f, rate);
                    break;
                case Sfx.Pause:
                    buf = Buffer(0.12f, rate);
                    AddTone(buf, 0f, 0.1f, 520f, 400f, 0.14f, Wave.Sine, rate);
                    break;
                case Sfx.Resume:
                    buf = Buffer(0.12f, rate);
                    AddTone(buf, 0f, 0.1f, 400f, 560f, 0.14f, Wave.Sine, rate);
                    break;
                case Sfx.Treasure:
                    buf = Buffer(0.7f, rate);
                    AddTone(buf, 0f, 0.3f, 1046f, 1046f, 0.16f, Wave.Pluck, rate);
                    AddTone(buf, 0.08f, 0.4f, 1318f, 1318f, 0.14f, Wave.Pluck, rate);
                    AddNoise(buf, 0.12f, 0.4f, 0.1f, 0.75f, rate);
                    break;
                default:
                    buf = Buffer(0.1f, rate);
                    AddTone(buf, 0f, 0.08f, 660f, 660f, 0.2f, Wave.Sine, rate);
                    break;
            }
            return ToClip("SFX_" + id, buf, rate, 1);
        }

        public static AudioClip BuildMusic(IslandTheme theme, int rate)
        {
            const float length = 28.8f;
            var buf = Buffer(length, rate);

            // I - V - vi - IV in a warm major key, transposed per island.
            int[] roots = { 0, 7, 9, 5 };
            float rootMidi = 60f;
            switch (theme.Id)
            {
                case "dino": rootMidi = 57f; break;
                case "space": rootMidi = 62f; break;
                case "candy": rootMidi = 65f; break;
                case "pirate": rootMidi = 55f; break;
            }

            const float bar = 3.6f;
            int bars = Mathf.FloorToInt(length / bar);

            for (int b = 0; b < bars; b++)
            {
                int chordRoot = roots[b % roots.Length];
                float beat = bar / 4f;

                // Bass
                AddTone(buf, b * bar, bar * 0.95f, Midi(rootMidi - 12 + chordRoot), Midi(rootMidi - 12 + chordRoot),
                    0.075f, Wave.Sine, rate, 0.02f, 1.6f);

                // Slow pad
                AddTone(buf, b * bar, bar * 0.98f, Midi(rootMidi + chordRoot), Midi(rootMidi + chordRoot),
                    0.035f, Wave.Triangle, rate, 0.35f, 1.1f);
                AddTone(buf, b * bar, bar * 0.98f, Midi(rootMidi + chordRoot + 7), Midi(rootMidi + chordRoot + 7),
                    0.025f, Wave.Triangle, rate, 0.4f, 1.1f);

                // Plucked arpeggio
                for (int beatIndex = 0; beatIndex < 8; beatIndex++)
                {
                    int noteIndex = (beatIndex * 3 + b) % 3;
                    int interval = noteIndex == 0 ? 0 : noteIndex == 1 ? 7 : 12;
                    float t = b * bar + beatIndex * (beat / 2f);
                    AddTone(buf, t, beat * 0.7f, Midi(rootMidi + 12 + chordRoot + interval),
                        Midi(rootMidi + 12 + chordRoot + interval), 0.045f, Wave.Pluck, rate, 0.005f, 3.5f);
                }

                // Soft percussion on two and four
                AddNoise(buf, b * bar + beat, 0.09f, 0.022f, 0.09f, rate);
                AddNoise(buf, b * bar + beat * 3f, 0.09f, 0.018f, 0.09f, rate);
            }

            Soften(buf);
            return ToClip("MUS_" + theme.Id, buf, rate, 1);
        }

        static float Midi(float midi) => 440f * Mathf.Pow(2f, (midi - 69f) / 12f);

        enum Wave { Sine, Triangle, Pluck, SoftSquare }

        static float[] Buffer(float seconds, int rate) => new float[Mathf.Max(1, Mathf.RoundToInt(seconds * rate))];

        static void AddTone(float[] buf, float start, float duration, float f0, float f1, float amp, Wave wave,
            int rate, float attack = 0.004f, float decay = 2.4f)
        {
            int i0 = Mathf.RoundToInt(start * rate);
            int count = Mathf.RoundToInt(duration * rate);
            if (i0 >= buf.Length) return;
            count = Mathf.Min(count, buf.Length - i0);
            if (count <= 0) return;

            float phase = 0f;
            int attackSamples = Mathf.Max(1, Mathf.RoundToInt(attack * rate));

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float freq = Mathf.Lerp(f0, f1, t);
                phase += freq / rate;
                if (phase > 1f) phase -= 1f;

                float s;
                switch (wave)
                {
                    case Wave.Sine: s = Mathf.Sin(phase * Mathf.PI * 2f); break;
                    case Wave.Triangle: s = 4f * Mathf.Abs(phase - 0.5f) - 1f; break;
                    case Wave.SoftSquare: s = (float)System.Math.Tanh(Mathf.Sin(phase * Mathf.PI * 2f) * 2.2f) * 0.7f; break;
                    default:
                        // Pluck: sine plus two harmonics with fast decay.
                        float sine = Mathf.Sin(phase * Mathf.PI * 2f);
                        float h2 = Mathf.Sin(phase * Mathf.PI * 4f) * 0.4f;
                        float h3 = Mathf.Sin(phase * Mathf.PI * 6f) * 0.18f;
                        s = (sine + h2 + h3) * 0.62f;
                        break;
                }

                float env = Mathf.Pow(1f - t, decay);
                if (i < attackSamples) env *= i / (float)attackSamples;
                buf[i0 + i] += s * env * amp;
            }
        }

        static void AddNoise(float[] buf, float start, float duration, float amp, float lowpass, int rate)
        {
            int i0 = Mathf.RoundToInt(start * rate);
            int count = Mathf.RoundToInt(duration * rate);
            if (i0 >= buf.Length) return;
            count = Mathf.Min(count, buf.Length - i0);
            if (count <= 0) return;

            var rnd = new System.Random(i0 + 12345);
            float prev = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float white = (float)(rnd.NextDouble() * 2.0 - 1.0);
                prev = Mathf.Lerp(prev, white, Mathf.Clamp01(1f - lowpass));
                float env = Mathf.Pow(1f - t, 2.2f);
                buf[i0 + i] += prev * env * amp;
            }
        }

        static void Soften(float[] buf)
        {
            // One-pole low pass to take the edge off the synth.
            float prev = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                prev = Mathf.Lerp(prev, buf[i], 0.55f);
                buf[i] = prev * 0.9f;
            }
        }

        static AudioClip ToClip(string name, float[] samples, int rate, int channels)
        {
            var clip = AudioClip.Create(name, samples.Length / channels, channels, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
