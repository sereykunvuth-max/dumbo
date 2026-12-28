// Sound effects, made from simple waves so there are no sound files.
using System;
using System.Collections.Generic;
using System.IO;
using System.Media;

namespace FishingVillage
{
    public class Sounds
    {
        const int Rate = 22050;
        readonly Dictionary<string, SoundPlayer> players = new Dictionary<string, SoundPlayer>();
        readonly Dictionary<string, double> lengths = new Dictionary<string, double>();
        readonly Random rng = new Random(1);
        DateTime busyUntil = DateTime.MinValue;

        public Sounds()
        {
            Make("move", 0.04, t => Tone(520, t) * 0.25);
            Make("reel", 0.035, t => Noise() * 0.16 + Tone(1500, t) * 0.08);
            Make("cast", 0.28, t => Noise() * 0.28 * Math.Sin(Math.PI * t / 0.28));
            Make("plop", 0.16, t => Math.Sin(2 * Math.PI * (520 * t - 1100 * t * t)) * 0.5);
            Make("splash", 0.35, t => Noise() * 0.38);
            Make("bite", 0.24, t => Tone(t < 0.1 ? 880 : 1175, t) * 0.55);
            Make("no", 0.2, t => Tone(t < 0.09 ? 220 : 165, t) * 0.45);
            Make("snap", 0.25, t => (t < 0.03 ? Noise() * 0.9 : Tone(300 - 700 * t, t) * 0.5));
            Make("catch", 0.5, t => Tone(Step(t, 0.09, 523, 659, 784, 1047), t) * 0.45);
            Make("big", 1.1, t => Tone(Step(t, 0.12, 392, 523, 659, 784, 1047, 1319), t) * 0.5);
            Make("coin", 0.34, t => Tone(t < 0.07 ? 988 : 1319, t) * 0.42);
            Make("buy", 0.4, t => Tone(Step(t, 0.08, 659, 784, 988), t) * 0.42);
            Make("build", 1.2, t => t % 0.2 < 0.03 && t < 0.6 ? Noise() * 0.7 : t < 0.6 ? 0 : Tone(Step(t - 0.6, 0.12, 523, 659, 784, 1047), t) * 0.5);
        }

        static double Tone(double f, double t) { double a = 2 * Math.PI * f * t; return Math.Sin(a) + 0.25 * Math.Sin(2 * a); }
        double Noise() { return rng.NextDouble() * 2 - 1; }
        static double Step(double t, double each, params double[] notes) { return notes[Math.Min(notes.Length - 1, (int)(t / each))]; }

        void Make(string name, double seconds, Func<double, double> wave)
        {
            int n = (int)(Rate * seconds);
            var stream = new MemoryStream();
            var w = new BinaryWriter(stream);
            w.Write("RIFF".ToCharArray()); w.Write(36 + n * 2); w.Write("WAVEfmt ".ToCharArray()); w.Write(16);
            w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(Rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write("data".ToCharArray()); w.Write(n * 2);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)Rate, fade = Math.Min(1, i / 60.0) * Math.Pow(1 - i / (double)n, 0.8);
                w.Write((short)(Math.Max(-1, Math.Min(1, wave(t) * fade * 0.6)) * 32000));
            }
            w.Flush(); stream.Position = 0;
            var p = new SoundPlayer(stream); p.Load();
            players[name] = p; lengths[name] = seconds;
        }

        // Windows plays one of these at a time, so quiet clicks never cut off a louder sound.
        public void Play(string name)
        {
            var now = DateTime.UtcNow;
            bool quiet = name == "reel" || name == "move";
            if (quiet && now < busyUntil) return;
            try { players[name].Play(); } catch (InvalidOperationException) { return; }
            busyUntil = now.AddSeconds(lengths[name]);
        }
    }
}
