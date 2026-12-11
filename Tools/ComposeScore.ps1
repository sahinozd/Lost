$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.IO;

public static class LostScore
{
    const int Rate = 22050;
    const double Beat = 60.0 / 84;
    static int Length = (int)Math.Round(32 * 3 * Beat * Rate);
    static double Frequency(int midi) { return 440 * Math.Pow(2, (midi - 69) / 12.0); }

    // Circular mixing preserves reverb tails and sustained notes across the loop boundary.
    static void Note(float[][] mix, double start, double duration, int midi, double gain, int voice, double pan)
    {
        double frequency = Frequency(midi);
        int count = (int)(duration * Rate);
        int offset = (int)Math.Round(start * Rate);
        double left = Math.Sqrt((1 - pan) / 2), right = Math.Sqrt((1 + pan) / 2);
        for (int i = 0; i < count; i++)
        {
            double t = (double)i / Rate, phase = t * frequency * Math.PI * 2;
            double release = Math.Min(1, (duration - t) / .16);
            double signal;
            if (voice == 0) // Felt celesta: inharmonic bell partials, soft transient.
                signal = (Math.Sin(phase) * Math.Exp(-t * 2.8) +
                    .32 * Math.Sin(phase * 2.756) * Math.Exp(-t * 6) +
                    .12 * Math.Sin(phase * 5.404) * Math.Exp(-t * 11)) * Math.Min(1, t / .008);
            else if (voice == 1) // Bowed ensemble with slow attack and independent beating.
                signal = (Math.Sin(phase) + .32 * Math.Sin(phase * 1.003) +
                    .23 * Math.Sin(phase * 2) + .09 * Math.Sin(phase * 3)) *
                    Math.Min(1, t / .38) * (.9 + .1 * Math.Sin(t * 4.7));
            else if (voice == 2) // Plucked cello.
                signal = (Math.Sin(phase) + .3 * Math.Sin(phase * 2) +
                    .12 * Math.Sin(phase * 3)) * Math.Exp(-t * 4) * Math.Min(1, t / .012);
            else // Short tremolo strings for the danger stem.
                signal = (Math.Sin(phase) + .24 * Math.Sin(phase * 2)) *
                    Math.Exp(-t * 7) * Math.Min(1, t / .025) * (.75 + .25 * Math.Sin(t * 65));
            double sample = signal * gain * release;
            int index = (offset + i) % Length;
            mix[0][index] += (float)(sample * left);
            mix[1][index] += (float)(sample * right);
        }
    }

    static void Reverb(float[][] mix)
    {
        var dryLeft = (float[])mix[0].Clone();
        var dryRight = (float[])mix[1].Clone();
        int[] delays = { (int)(Rate * .173), (int)(Rate * .317), (int)(Rate * .491) };
        for (int i = 0; i < Length; i++)
            for (int d = 0; d < delays.Length; d++)
            {
                int source = (i - delays[d] + Length) % Length;
                double gain = .17 / (d + 1);
                mix[0][i] += (float)(dryRight[source] * gain);
                mix[1][i] += (float)(dryLeft[source] * gain);
            }
    }

    static void Write(string path, float[][] mix, double peak)
    {
        Reverb(mix);
        double maximum = 0, sum = 0;
        foreach (var channel in mix)
            foreach (float sample in channel)
            {
                maximum = Math.Max(maximum, Math.Abs(sample));
                sum += sample * sample;
            }
        double gain = peak / maximum;
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            int bytes = Length * 4;
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + bytes);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16); writer.Write((short)1); writer.Write((short)2);
            writer.Write(Rate); writer.Write(Rate * 4);
            writer.Write((short)4); writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(bytes);
            for (int i = 0; i < Length; i++)
            {
                double edge = Math.Min(1, Math.Min(i, Length - 1 - i) / (Rate * .004));
                for (int c = 0; c < 2; c++)
                    writer.Write((short)Math.Round(mix[c][i] * gain * edge * 32767));
            }
        }
        Console.WriteLine("{0}: {1:F2}s stereo; peak {2:F2}, RMS {3:F3}", Path.GetFileName(path),
            (double)Length / Rate, peak, Math.Sqrt(sum / (Length * 2)) * gain);
    }

    public static void Render(string directory)
    {
        float[][] score = { new float[Length], new float[Length] };
        float[][] danger = { new float[Length], new float[Length] };
        int[][] chords = {
            new[] {50, 57, 62, 65}, new[] {46, 53, 58, 62},
            new[] {43, 50, 58, 62}, new[] {45, 52, 61, 64},
            new[] {53, 60, 65, 69}, new[] {48, 55, 60, 64},
            new[] {51, 58, 63, 67}, new[] {45, 52, 61, 67}
        };
        int[][] melody = {
            new[] {74, -1, 77, 76, 74, 69}, new[] {70, -1, 74, 77, 74, 70},
            new[] {67, 70, 74, -1, 72, 70}, new[] {73, -1, 76, 79, 76, 73},
            new[] {77, -1, 81, 79, 77, 76}, new[] {76, 72, 79, -1, 76, 72},
            new[] {75, -1, 79, 82, 79, 75}, new[] {76, 73, 69, -1, 73, 76}
        };
        for (int bar = 0; bar < 32; bar++)
        {
            int section = bar / 8, phrase = bar % 8;
            int chordIndex = section == 2 ? new[] {4, 5, 6, 3, 1, 2, 3, 7}[phrase]
                : new[] {0, 1, 2, 3, 0, 1, 2, 7}[phrase];
            var chord = chords[chordIndex];
            double start = bar * 3 * Beat;
            for (int c = 1; c < 4; c++)
                Note(score, start, 3.4 * Beat, chord[c], .045, 1, (c - 2) * .55);
            Note(score, start, 1.8 * Beat, chord[0] - 12, .17, 2, -.12);
            Note(score, start + 2 * Beat, .9 * Beat, chord[0], .08, 2, .15);
            for (int eighth = 0; eighth < 6; eighth++)
            {
                int arp = chord[1 + new[] {0, 1, 2, 1, 2, 1}[eighth]] + 12;
                Note(score, start + eighth * Beat / 2, 1.2 * Beat, arp, .047, 2, eighth % 2 == 0 ? -.5 : .5);
                if (!(section == 0 && phrase < 2))
                {
                    int note = melody[section == 2 ? chordIndex : phrase][eighth];
                    if (note >= 0)
                        Note(score, start + eighth * Beat / 2, 1.7 * Beat, note,
                            section == 3 ? .14 : .115, 0, .22);
                }
                Note(danger, start + eighth * Beat / 2, .45 * Beat, chord[eighth % 2 + 1],
                    eighth % 2 == 0 ? .14 : .09, 3, eighth % 2 == 0 ? -.35 : .35);
            }
            if (section == 1 || section == 3)
                Note(score, start + Beat, 1.8 * Beat, chord[2] + 12, .034, 0, -.55);
            Note(danger, start, .8 * Beat, chord[0] - 12, .22, 2, 0);
            Note(danger, start + .4 * Beat, .5 * Beat, chord[0] - 12, .12, 2, 0);
        }
        Write(Path.Combine(directory, "LostSpookyScore.wav"), score, .70);
        Write(Path.Combine(directory, "GhostPursuit.wav"), danger, .48);
    }
}
'@
[LostScore]::Render((Join-Path $PSScriptRoot '..\Content\Assets\Music'))
& (Join-Path $PSScriptRoot 'ComposeLevelScores.ps1')
