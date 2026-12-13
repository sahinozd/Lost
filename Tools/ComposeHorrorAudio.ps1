param([switch]$ValidateOnly)
$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Text;

public static class LostHorrorAudio
{
    const int Rate = 22050;

    static double Tone(double t, double frequency)
    {
        return Math.Sin(t * frequency * Math.PI * 2);
    }

    static double Pulse(double t, double at, double frequency)
    {
        double age = t - at;
        return age < 0 || age > .22 ? 0 :
            Tone(age, frequency) * Math.Sin(Math.Min(1, age / .018) * Math.PI / 2) * Math.Exp(-age * 23);
    }

    static void Write(string directory, string name, double duration, int voice, bool loop)
    {
        int count = (int)(duration * Rate);
        var samples = new double[count];
        uint seed = (uint)(voice * 7919 + 127);
        double breath = 0, peak = 0, energy = 0;
        for (int i = 0; i < count; i++)
        {
            double t = (double)i / Rate;
            seed = seed * 1664525u + 1013904223u;
            breath = breath * .94 + ((double)seed / uint.MaxValue * 2 - 1) * .06;
            double signal;
            if (voice == 0)
            {
                signal = breath * (1 + .6 * Tone(t, 3)) +
                    .15 * Tone(t, 188 + 10 * Tone(t, .7)) + .06 * Tone(t, 377);
            }
            else if (voice == 1)
            {
                signal = .38 * Tone(t, 72 - t * 9) + .17 * Tone(t, 145 - t * 12) +
                    breath * .65 + .06 * Tone(t, 420);
                signal *= .65 + .35 * Tone(t, 6);
            }
            else if (voice == 2)
            {
                signal = breath * Math.Pow(Math.Max(0, Tone(t, 12)), 2) +
                    .16 * Tone(t, 970 - t * 120) * Math.Pow(Math.Max(0, Tone(t, 7)), 4);
            }
            else if (voice == 3)
            {
                signal = .24 * Tone(t, 227 + 8 * Tone(t, .6)) +
                    .15 * Tone(t, 231 - t * 6) + breath * .55 +
                    .06 * Tone(t, 683 + 16 * Tone(t, 2));
            }
            else if (voice == 4)
            {
                signal = Pulse(t, .12, 54) + Pulse(t, .34, 66) * .65 +
                    Pulse(t, 1.12, 54) + Pulse(t, 1.34, 66) * .65;
            }
            else if (voice == 5)
            {
                signal = .3 * Tone(t, 55) + .13 * Tone(t, 55.25) +
                    .055 * Tone(t, 165.5) * (.5 + .5 * Tone(t, .125)) +
                    breath * .13 * Math.Pow(Math.Max(0, Tone(t, .0625)), 2);
            }
            else
            {
                signal = .3 * Tone(t, 104 + t * 28) + .19 * Tone(t, 208 + t * 39) +
                    .14 * Tone(t, 311) + breath * .22;
                signal *= Math.Exp(-t * 1.7);
            }
            double edge = Math.Min(1, Math.Min(t, duration - t - 1.0 / Rate) / (loop ? .06 : .12));
            samples[i] = signal * Math.Max(0, edge);
            peak = Math.Max(peak, Math.Abs(samples[i]));
            energy += samples[i] * samples[i];
        }
        if (peak == 0) throw new InvalidOperationException("Silent horror sound: " + name);
        double rms = Math.Sqrt(energy / count);
        double gain = Math.Min(.72 / peak, (voice == 5 ? .13 : .16) / rms);
        using (var writer = new BinaryWriter(File.Create(Path.Combine(directory, name + ".wav"))))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
            writer.Write((short)1); writer.Write((short)1); writer.Write(Rate); writer.Write(Rate * 2);
            writer.Write((short)2); writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
            foreach (double sample in samples)
                writer.Write((short)Math.Round(sample * gain * 32767));
        }
        Console.WriteLine("{0}: {1:F2}s, peak {2:F3}, RMS {3:F3}", name, duration, peak * gain, rms * gain);
    }

    static void Check(string path, double secondsPerBar, long expectedFrames)
    {
        using (var reader = new BinaryReader(File.OpenRead(path)))
        {
            reader.BaseStream.Position = 20;
            if (reader.ReadInt16() != 1) throw new InvalidOperationException("Not PCM: " + path);
            int channels = reader.ReadInt16(), rate = reader.ReadInt32();
            if (channels != (expectedFrames > 0 ? 2 : 1))
                throw new InvalidOperationException("Wrong channel count: " + path);
            reader.BaseStream.Position = 34;
            if (rate != Rate || reader.ReadInt16() != 16)
                throw new InvalidOperationException("Wrong sample format: " + path);
            reader.BaseStream.Position = 40;
            int bytes = reader.ReadInt32(), samples = bytes / 2;
            long frames = samples / channels;
            if (expectedFrames > 0 && frames != expectedFrames)
                throw new InvalidOperationException("Unsynchronized stem: " + path);
            double peak = 0, energy = 0, quiet = 0, loud = 0;
            int quietCount = 0, loudCount = 0;
            double perBar = secondsPerBar * Rate * channels;
            for (int i = 0; i < samples; i++)
            {
                double sample = reader.ReadInt16() / 32768.0;
                peak = Math.Max(peak, Math.Abs(sample));
                energy += sample * sample;
                if ((i < channels || i >= samples - channels) && sample != 0)
                    throw new InvalidOperationException("Non-zero loop endpoint: " + path);
                if (secondsPerBar > 0 && i >= perBar * 16 && i < perBar * 24)
                {
                    quiet += sample * sample; quietCount++;
                }
                if (secondsPerBar > 0 && i >= perBar * 8 && i < perBar * 16)
                {
                    loud += sample * sample; loudCount++;
                }
            }
            double rms = Math.Sqrt(energy / samples);
            if (peak > .80 || rms < .01 || rms > .25)
                throw new InvalidOperationException("Clipped, silent or excessive audio: " + path);
            if (quietCount > 0 && Math.Sqrt(quiet / quietCount) >= Math.Sqrt(loud / loudCount) * .75)
                throw new InvalidOperationException("Insufficient musical dynamics: " + path);
            Console.WriteLine("{0}: {1:F2}s, peak {2:F3}, RMS {3:F3}, zero endpoints", Path.GetFileName(path),
                (double)frames / Rate, peak, rms);
        }
    }

    public static void Validate(string assetRoot)
    {
        string[] names = { "WhisperingWoods", "MoonlitRuins", "ClockworkCrypt", "LanternWaltz",
            "HollowChapel", "SpectralChase", "FrozenEchoes", "WitchingRitual", "HomewardShadows" };
        int[] tempos = { 96, 108, 112, 102, 80, 124, 86, 108, 100 },
            beats = { 3, 4, 3, 3, 4, 4, 5, 4, 3 }, bars = { 32, 32, 48, 40, 24, 40, 20, 36, 48 };
        for (int i = 0; i < names.Length; i++)
        {
            double perBar = 60.0 / tempos[i] * beats[i];
            long frames = (long)Math.Round(perBar * bars[i] * Rate);
            Check(Path.Combine(assetRoot, "Music", names[i] + ".wav"), perBar, frames);
            Check(Path.Combine(assetRoot, "Music", names[i] + "Danger.wav"), 0, frames);
        }
        foreach (string name in new[] { "ghost-whisper", "zombie-growl", "bat-skitter", "wraith-whisper",
            "heartbeat", "haunted-room", "relic-awakening" })
            Check(Path.Combine(assetRoot, "SoundEffects", name + ".wav"), 0, 0);
        Console.WriteLine("PASS: 25 original assets, matched stem lengths, measurable quiet sections, no clipping or silence.");
    }

    public static void Render(string directory)
    {
        Write(directory, "ghost-whisper", 1.8, 0, false);
        Write(directory, "zombie-growl", 1.3, 1, false);
        Write(directory, "bat-skitter", .9, 2, false);
        Write(directory, "wraith-whisper", 1.9, 3, false);
        Write(directory, "heartbeat", 2, 4, true);
        Write(directory, "haunted-room", 16, 5, true);
        Write(directory, "relic-awakening", 1.6, 6, false);
    }
}
'@
if ($ValidateOnly) {
    [LostHorrorAudio]::Validate((Join-Path $PSScriptRoot '..\Content\Assets'))
} else {
    [LostHorrorAudio]::Render((Join-Path $PSScriptRoot '..\Content\Assets\SoundEffects'))
}
