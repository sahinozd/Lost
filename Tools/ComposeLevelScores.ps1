$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.IO;

public static class LostLevelScores
{
    const int Rate = 22050;
    sealed class Theme
    {
        public string Name;
        public int Tempo, Beats, Bars, Key, Voice;
        public int[] Scale, Roots, Melody;
        public double Step;
        public Theme(string name, int tempo, int beats, int bars, int key, int voice,
            int[] scale, int[] roots, int[] melody, double step)
        {
            Name = name; Tempo = tempo; Beats = beats; Bars = bars; Key = key; Voice = voice;
            Scale = scale; Roots = roots; Melody = melody; Step = step;
        }
    }

    static int Pitch(Theme theme, int degree)
    {
        return theme.Key + theme.Scale[degree % 7] + degree / 7 * 12;
    }

    static void Note(float[][] mix, double start, double duration, int midi, double gain, int voice, double pan)
    {
        int length = mix[0].Length;
        int count = (int)(duration * Rate), offset = (int)Math.Round(start * Rate);
        double frequency = 440 * Math.Pow(2, (midi - 69) / 12.0);
        double left = Math.Sqrt((1 - pan) / 2), right = Math.Sqrt((1 + pan) / 2);
        uint noise = (uint)(midi * 7919 + offset + 1);
        double filtered = 0;
        for (int i = 0; i < count; i++)
        {
            double t = (double)i / Rate, phase = t * frequency * Math.PI * 2;
            double release = Math.Min(1, (duration - t) / .12), attack = Math.Min(1, t / .015);
            noise = noise * 1664525u + 1013904223u;
            filtered = filtered * .88 + ((double)noise / uint.MaxValue * 2 - 1) * .12;
            double signal;
            switch (voice)
            {
                case 0: // Glass bells.
                    signal = Math.Sin(phase) * Math.Exp(-t * 2.4) +
                        .24 * Math.Sin(phase * 2.756) * Math.Exp(-t * 5) +
                        .09 * Math.Sin(phase * 5.404) * Math.Exp(-t * 9);
                    break;
                case 1: // Sustained, gently detuned strings.
                    signal = (Math.Sin(phase) + .28 * Math.Sin(phase * 1.002) +
                        .2 * Math.Sin(phase * 2) + .08 * Math.Sin(phase * 3)) * Math.Min(1, t / .4);
                    break;
                case 2: // Pizzicato cello / harp.
                    signal = (Math.Sin(phase) + .35 * Math.Sin(phase * 2) + .16 * Math.Sin(phase * 3)) * Math.Exp(-t * 4);
                    break;
                case 3: // Staccato bowed strings.
                    signal = (Math.Sin(phase) + .3 * Math.Sin(phase * 2) + .14 * Math.Sin(phase * 3)) *
                        Math.Exp(-t * 6) * (.8 + .2 * Math.Sin(t * 61));
                    break;
                case 4: // Breath flute, with a delayed vibrato.
                    double vibrato = Math.Sin(t * 32) * .025 * Math.Min(1, t / .3);
                    signal = (Math.Sin(phase + vibrato) + .09 * Math.Sin(phase * 2) + filtered * .12) *
                        Math.Min(1, t / .08) * (.92 + .08 * Math.Sin(t * 5));
                    break;
                case 5: // Rounded wooden marimba.
                    signal = Math.Sin(phase) * Math.Exp(-t * 6) +
                        .38 * Math.Sin(phase * 4) * Math.Exp(-t * 16);
                    break;
                case 6: // Small pipe organ.
                    signal = (Math.Sin(phase) + .4 * Math.Sin(phase * 2) + .16 * Math.Sin(phase * 4)) *
                        Math.Min(1, t / .12);
                    break;
                case 7: // Muted frame drum.
                    signal = Math.Sin(phase * Math.Exp(-t * 2)) * Math.Exp(-t * 14) +
                        filtered * .4 * Math.Exp(-t * 35);
                    break;
                case 8: // Dry clock / shaker.
                    signal = (filtered + .13 * Math.Sin(phase * 7)) * Math.Exp(-t * 55);
                    break;
                case 9: // Soft choir-like vowel partials.
                    signal = (Math.Sin(phase) + .22 * Math.Sin(phase * 3) + .17 * Math.Sin(phase * 5) +
                        .06 * Math.Sin(phase * 8)) * Math.Min(1, t / .32);
                    break;
                case 11: // Bowed low strings with slow vibrato and breath.
                    double bow = .13 * Math.Sin(t * 4.7) * Math.Min(1, t / .7);
                    signal = (Math.Sin(phase + bow) + .38 * Math.Sin(phase * .997 + bow) +
                        .12 * Math.Sin(phase * 3) + filtered * .06) * Math.Min(1, t / .8);
                    break;
                case 12: // Distant, drifting vowel, without sampled voices.
                    signal = (Math.Sin(phase + .18 * Math.Sin(t * 3.1)) +
                        .2 * Math.Sin(phase * 3.003) + .08 * Math.Sin(phase * 7)) *
                        Math.Min(1, t / 1.2) * (.7 + .3 * Math.Sin(t * .6));
                    break;
                case 13: // Unsettled glass harmonic.
                    signal = (Math.Sin(phase * .996 + .12 * Math.Sin(t * 4)) +
                        .18 * Math.Sin(phase * 2.013)) * Math.Exp(-t * .5) * Math.Min(1, t / .2);
                    break;
                default: // Low, woody clarinet.
                    signal = (Math.Sin(phase) + .25 * Math.Sin(phase * 3) +
                        .11 * Math.Sin(phase * 5)) * Math.Min(1, t / .055);
                    break;
            }
            double sample = signal * gain * attack * release;
            int index = (offset + i) % length;
            mix[0][index] += (float)(sample * left);
            mix[1][index] += (float)(sample * right);
        }
    }

    static void Write(string path, float[][] mix, double peak, double targetRms)
    {
        int length = mix[0].Length;
        var left = (float[])mix[0].Clone();
        var right = (float[])mix[1].Clone();
        int[] delays = { (int)(Rate * .191), (int)(Rate * .359), (int)(Rate * .557) };
        for (int i = 0; i < length; i++)
            for (int d = 0; d < delays.Length; d++)
            {
                int source = (i - delays[d] + length) % length;
                mix[0][i] += right[source] * (.16f / (d + 1));
                mix[1][i] += left[source] * (.16f / (d + 1));
            }
        double maximum = 0, energy = 0;
        foreach (var channel in mix)
            foreach (var sample in channel)
            {
                maximum = Math.Max(maximum, Math.Abs(sample));
                energy += sample * sample;
            }
        double rms = Math.Sqrt(energy / (length * 2));
        if (maximum == 0) throw new InvalidOperationException("Empty score: " + path);
        double gain = Math.Min(peak / maximum, targetRms / rms);
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            int bytes = length * 4;
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + bytes);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16); writer.Write((short)1); writer.Write((short)2);
            writer.Write(Rate); writer.Write(Rate * 4);
            writer.Write((short)4); writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(bytes);
            for (int i = 0; i < length; i++)
            {
                double edge = Math.Min(1, Math.Min(i, length - 1 - i) / (Rate * .004));
                for (int c = 0; c < 2; c++)
                    writer.Write((short)Math.Round(mix[c][i] * gain * edge * 32767));
            }
        }
        Console.WriteLine("{0}: {1:F2}s stereo; peak {2:F3}, RMS {3:F3}", Path.GetFileName(path),
            (double)length / Rate, maximum * gain, rms * gain);
    }

    static void RenderTheme(string directory, Theme theme, int style)
    {
        double beat = 60.0 / theme.Tempo;
        int length = (int)Math.Round(theme.Bars * theme.Beats * beat * Rate);
        float[][] score = { new float[length], new float[length] };
        float[][] danger = { new float[length], new float[length] };
        for (int bar = 0; bar < theme.Bars; bar++)
        {
            int section = bar / 8;
            int root = theme.Roots[(bar + (section % 2 == 1 ? 2 : 0)) % theme.Roots.Length];
            double start = bar * theme.Beats * beat;
            double dynamics = section % 4 == 2 ? .28 : section % 2 == 0 ? .72 : .95;
            int bass = Pitch(theme, root) - 12;
            Note(score, start, 1.7 * beat, bass, .13 * dynamics, 2, -.15);
            for (int pulse = 0; pulse < theme.Beats; pulse++)
            {
                double at = start + pulse * beat;
                Note(score, at, .24, pulse % 2 == 0 ? 43 : 48,
                    (pulse == 0 ? .14 : .075) * dynamics, 7, pulse % 2 == 0 ? -.18 : .18);
                Note(score, at + beat / 2, .12, 78, .025 * dynamics, 8, .4);
            }
            for (int c = 0; c < 3; c++)
                Note(score, start + (style == 3 ? (c + 1) * beat / 2 : 0),
                    (theme.Beats + .3) * beat, Pitch(theme, root + c * 2),
                    (style == 4 ? .045 : .025) * dynamics, style == 4 ? 6 : 11, (c - 1) * .6);

            if (bar % 4 == 0)
            {
                Note(score, start, theme.Beats * beat * 4.2, bass - 12,
                    .032 * dynamics, 11, -.35);
                Note(score, start + beat, theme.Beats * beat * 3.1, Pitch(theme, root + 4),
                    .018 * dynamics, 12, .45);
            }
            if (bar % 8 == 6)
            {
                Note(score, start + beat * 1.3, beat * 3.5, Pitch(theme, root + 7) + 1,
                    .016 * dynamics, 13, style % 2 == 0 ? -.7 : .7);
            }

            for (int step = 0; step < theme.Beats * 2; step++)
            {
                double at = start + step * beat / 2;
                int arpDegree = root + new[] {0, 4, 2, 6, 4, 2, 0, 2, 4, 6}[step % 10];
                if (style == 0 || style == 1 || style == 6 || style == 8)
                {
                    if (!(section == 2 && step % 2 == 1))
                        Note(score, at, (style == 6 ? 2.5 : 1.2) * beat, Pitch(theme, arpDegree) + 12,
                            .032 * dynamics, style == 1 ? 5 : 2, step % 2 == 0 ? -.65 : .65);
                }
                if (style == 2)
                    Note(score, at, .1, 84 + step % 2 * 7, .045 * dynamics, 8, step % 2 == 0 ? -.5 : .5);
                if (style == 3 && step % 2 == 0 && step > 0)
                    Note(score, at, .7 * beat, Pitch(theme, root + 2 + step % 3), .07 * dynamics, 2, .4);
                if (style == 5 || style == 7)
                {
                    Note(score, at, .65 * beat, Pitch(theme, root + (step % 3 == 0 ? 4 : 0)), .065 * dynamics, 3,
                        step % 2 == 0 ? -.45 : .45);
                    Note(score, at, .16, 48, (step % 4 == 0 ? .16 : .04) * dynamics,
                        step % 2 == 0 ? 7 : 8, -.2);
                }
                // Every danger stem follows its own score's harmony, tempo and exact loop length.
                Note(danger, at, .42 * beat, Pitch(theme, root + step % 2 * 4),
                    step % 2 == 0 ? .13 : .075, style == 1 || style == 6 ? 5 : 3,
                    step % 2 == 0 ? -.4 : .4);
                if (step % 4 == 0)
                {
                    Note(danger, at, .28, 43, .22, 7, .05);
                    Note(danger, at, beat * .8, bass - 12, .09, 11, -.2);
                }
                if (step % 4 == 2)
                    Note(danger, at, .15, 55, .11, 7, .25);
            }
            if (bar % 4 == 3)
                Note(danger, start + beat * (theme.Beats - .5), beat,
                    Pitch(theme, root + 7) + 1, .055, 13, .55);

            int steps = (int)(theme.Beats / theme.Step);
            for (int s = 0; s < steps; s++)
            {
                if (bar < 2 || bar % 8 == 7 || (section % 4 == 2 && s % 2 == 1)) continue;
                int degree = theme.Melody[(bar * steps + s) % theme.Melody.Length];
                if (degree < 0) continue;
                if (section % 2 == 1) degree = 12 - degree;
                int note = Pitch(theme, degree + root % 3) + (style == 7 ? 0 : 12);
                double duration = theme.Step * beat * (style == 4 ? 1.7 : theme.Voice == 0 ? 2.3 : .9);
                Note(score, start + s * theme.Step * beat, duration, note, .07 * dynamics,
                    style == 8 && section % 2 == 1 ? 0 : theme.Voice, .12);
                if (style == 8 && section >= 3 && s % 2 == 0)
                    Note(score, start + s * theme.Step * beat, duration, note - 12, .035, 9, -.45);
            }
        }
        Write(Path.Combine(directory, theme.Name + ".wav"), score, .62, .11);
        Write(Path.Combine(directory, theme.Name + "Danger.wav"), danger, .40, .085);
    }

    public static void Render(string directory)
    {
        int[] minor = {0, 2, 3, 5, 7, 8, 11}, dorian = {0, 2, 3, 5, 7, 9, 10},
            natural = {0, 2, 3, 5, 7, 8, 10};
        var themes = new[] {
            new Theme("WhisperingWoods", 96, 3, 32, 50, 4, dorian,
                new[] {0, 3, 5, 4, 0, 2, 3, 4}, new[] {7, -1, 9, 8, 7, 4, 5, -1, 7, 9, 8, 5}, 1),
            new Theme("MoonlitRuins", 108, 4, 32, 48, 5, natural,
                new[] {0, 5, 2, 6, 3, 0, 4, 4}, new[] {0, 4, 7, -1, 6, 4, 2, -1, 3, 5, 7, 9, 7, 5, 4, -1}, .5),
            new Theme("ClockworkCrypt", 112, 3, 48, 54, 0, minor,
                new[] {0, 4, 0, 5, 3, 1, 4, 4}, new[] {7, 6, 7, -1, 9, 7, 4, -1, 6, 7, 9, 8, 7, -1, 4, 6, 7, -1}, .5),
            new Theme("LanternWaltz", 102, 3, 40, 57, 2, natural,
                new[] {0, 2, 5, 1, 3, 6, 4, 0}, new[] {4, 7, 9, 8, 7, 5, 3, 5, 8, 7, 4, -1}, 1),
            new Theme("HollowChapel", 80, 4, 24, 46, 9, dorian,
                new[] {0, 0, 3, 5, 1, 3, 4, 0}, new[] {7, 5, 4, -1, 3, 4, 6, 7, 9, 7, 6, 4}, 2),
            new Theme("SpectralChase", 124, 4, 40, 52, 3, minor,
                new[] {0, 1, 4, 0, 5, 3, 1, 4}, new[] {0, 2, 4, 7, 6, 4, 3, -1, 2, 4, 6, 9, 7, 6, 4, 2}, .5),
            new Theme("FrozenEchoes", 86, 5, 20, 59, 0, natural,
                new[] {0, 3, 6, 2, 5, 0, 4, 3}, new[] {9, -1, 7, 4, -1, 6, 8, -1, 5, 3, 4, -1, 7, 9, 7}, 1),
            new Theme("WitchingRitual", 108, 4, 36, 49, 10, minor,
                new[] {0, 1, 0, 4, 5, 1, 3, 4}, new[] {0, -1, 3, 4, 6, 4, 3, -1, 1, 3, 5, 6, 8, -1, 6, 4}, .5),
            new Theme("HomewardShadows", 100, 3, 48, 55, 4, dorian,
                new[] {0, 5, 3, 6, 2, 3, 4, 0}, new[] {4, 7, 9, 11, 9, 7, 8, 5, 7, 9, 7, 4, 3, 5, 8, 7, 6, -1}, .5)
        };
        for (int i = 0; i < themes.Length; i++)
            RenderTheme(directory, themes[i], i);
    }
}
'@
[LostLevelScores]::Render((Join-Path $PSScriptRoot '..\Content\Assets\Music'))
