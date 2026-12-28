// Sound effects and music, made from simple waves so there are no sound files.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace GarageToGiant
{
    public class Sounds : IDisposable
    {
        public const int Rate = 22050;
        const int BlockSize = 512, Blocks = 4;     // small blocks, so a hit is heard right away

        class Voice { public float[] Data; public int At; }
        readonly Dictionary<string, float[]> effects = new Dictionary<string, float[]>();
        readonly List<Voice> voices = new List<Voice>();
        readonly Random rng = new Random(1);
        volatile float[] song;
        volatile bool stop;
        int songAt; float songVolume;
        Thread thread;
        public volatile bool MusicOn;
        public volatile int Played;                // blocks sent to the speakers so far

        // speakers: false makes the sounds but plays nothing (used by the tests).
        public Sounds(bool speakers)
        {
            Make("move", 0.04, 0.3, t => Square(620, t));
            Make("select", 0.09, 0.32, t => Square(t < 0.03 ? 620 : 930, t));
            Make("talk", 0.22, 0.32, t => t % 0.055 < 0.04 ? Square(Step(t, 0.055, 420, 520, 380, 480), t) : 0);
            Make("coin", 0.3, 0.3, t => Square(t < 0.06 ? 988 : 1319, t));
            Make("buy", 0.42, 0.36, t => Square(Step(t, 0.08, 659, 784, 1175), t));
            Make("paid", 0.6, 0.36, t => Square(Step(t, 0.09, 523, 659, 784, 659, 1047), t));
            Make("no", 0.22, 0.4, t => Square(t < 0.1 ? 208 : 156, t));
            Make("miss", 0.2, 0.42, t => Square(190 - 420 * t, t) * 0.8 + Noise() * 0.25);
            Make("bug", 0.16, 0.26, t => Square(300 + 160 * Math.Sin(t * 190), t));
            Make("squash", 0.13, 0.5, t => Noise() * 0.5 + Math.Sin(2 * Math.PI * (420 * t - 1200 * t * t)) * 0.8);
            Make("zap", 0.2, 0.34, t => Square(1500 - 5200 * t, t) * 0.6 + Noise() * 0.5);
            Make("drink", 0.42, 0.45, t => t % 0.14 < 0.09 ? Math.Sin(2 * Math.PI * (300 + 900 * (t % 0.14)) * (t % 0.14)) : 0);
            Make("done", 0.55, 0.38, t => Square(Step(t, 0.08, 523, 659, 784, 1047), t));
            Make("launch", 0.95, 0.4, t => Noise() * 0.45 * Math.Min(1, t * 3) + Square(110 + 520 * t * t, t) * 0.35);
            Make("big", 1.3, 0.42, t => Square(Step(t, 0.11, 392, 523, 659, 784, 659, 784, 1047, 1319), t));
            // Every good hit in a row climbs one note of a scale that always sounds nice.
            double[] scale = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24, 26, 28 };
            for (int i = 0; i < scale.Length; i++) { double f = 392 * Math.Pow(2, scale[i] / 12); Make("hit" + i, 0.13, 0.34, t => Triangle(f, t) * 0.8 + Square(f * 2, t) * 0.18); }
            double[] stars = { 523, 659, 784, 1047, 1319 };
            for (int i = 0; i < 5; i++) { double f = stars[i]; Make("star" + i, 0.32, 0.42, t => Triangle(f, t) + Square(f * 1.5, t) * 0.2); }

            if (!speakers) { song = MakeSong(); return; }
            thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
            thread.Start();
        }

        public bool Has(string name) { return effects.ContainsKey(name); }
        public IEnumerable<string> Names { get { return effects.Keys; } }
        public float[] Wave(string name) { return name == "song" ? song : effects[name]; }

        static double Square(double f, double t) { return Triangle(f, t) > 0.15 ? 0.7 : -0.5; }
        static double Triangle(double f, double t) { double p = f * t % 1; return p < 0 ? 0 : p < 0.5 ? 4 * p - 1 : 3 - 4 * p; }
        double Noise() { return rng.NextDouble() * 2 - 1; }
        static double Step(double t, double each, params double[] notes) { return notes[Math.Min(notes.Length - 1, (int)(t / each))]; }

        void Make(string name, double seconds, double volume, Func<double, double> wave)
        {
            var d = new float[(int)(Rate * seconds)]; double smooth = 0;
            for (int i = 0; i < d.Length; i++)
            {
                double fade = Math.Min(1, i / 40.0) * Math.Pow(1 - i / (double)d.Length, 0.9);
                smooth += (wave(i / (double)Rate) - smooth) * 0.55;        // takes the harsh edge off
                d[i] = (float)(smooth * fade * volume);
            }
            effects[name] = d;
        }

        public void Play(string name)
        {
            float[] d;
            if (thread == null || !effects.TryGetValue(name, out d)) return;
            lock (voices) { if (voices.Count > 10) voices.RemoveAt(0); voices.Add(new Voice { Data = d }); }
        }

        // ---------------------------------------------------------------- music

        // One bar on each line: the chord, then eight half-beats. "-" holds the note, "." is silence.
        static readonly string[] Song = {
            "C  e5 - g5 - a5 - g5 -",   "Am e5 - - d5 c5 - - .",    "F  a4 - c5 - d5 - c5 -",   "G  d5 - - - . . b4 d5",
            "C  e5 - g5 - a5 - c6 -",   "Am b5 - a5 - e5 - - .",    "F  a5 - g5 - e5 - d5 -",   "C  c5 - - - - - . .",
            "F  a4 - c5 a4 c5 - e5 -",  "C  g5 - - e5 - - . .",     "Dm f5 - e5 - d5 - a4 -",   "G  b4 - - - d5 - . .",
            "F  a4 - c5 a4 c5 - e5 -",  "Em g5 - b5 - g5 - e5 -",   "Dm d5 - f5 - a5 - f5 -",   "G  g5 - - - . . . .",
            "C  . . e5 g5 . . a5 g5",   "Am . . e5 a5 . . g5 e5",   "F  . . c5 f5 . . e5 c5",   "G  . . b4 d5 - - . .",
            "C  . . e5 g5 . . c6 b5",   "Em . . g5 b5 . . a5 g5",   "F  a5 - g5 - f5 - e5 -",   "G  d5 - - - - - . .",
            "Am c5 - e5 - a5 - e5 -",   "Em b4 - e5 - g5 - e5 -",   "F  a4 - c5 - f5 - c5 -",   "C  g4 - c5 - e5 - . .",
            "Dm f5 - - e5 d5 - - .",    "G  g5 - - f5 d5 - b4 -",   "C  c5 - e5 - g5 - e5 -",   "G  d5 - - - . . . ."
        };

        static double Pitch(string note)
        {
            int[] at = { 9, 11, 0, 2, 4, 5, 7 }; // a b c d e f g
            return 440 * Math.Pow(2, (at[note[0] - 'a'] + 12 * (note[1] - '4') - 9) / 12.0);
        }

        static float[] MakeSong()
        {
            const double beat = 60 / 88.0; int half = (int)(Rate * beat / 2);
            var d = new float[Song.Length * 8 * half]; var rng = new Random(5);
            Action<double, double, double, double, int> note = (at, f, seconds, volume, kind) =>
            {
                int start = (int)(at * half), n = (int)(seconds * Rate);
                for (int i = 0; i < n; i++)
                {
                    double t = i / (double)Rate, env = Math.Min(1, i / 90.0) * Math.Exp(-t * (kind == 0 ? 2.6 : kind == 1 ? 3.4 : 1.6)) * Math.Min(1, (n - i) / 300.0);
                    double w = kind == 0 ? Triangle(f, t) * 0.75 + Math.Sin(2 * Math.PI * f * 2 * t) * 0.2 : kind == 1 ? Math.Sin(2 * Math.PI * f * t) + 0.3 * Math.Sin(6 * Math.PI * f * t) * Math.Exp(-t * 8) : Triangle(f, t);
                    d[(start + i) % d.Length] += (float)(w * env * volume);   // the end rings on into the beginning
                }
            };
            for (int bar = 0; bar < Song.Length; bar++)
            {
                var s = Song[bar].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); int b = bar * 8;
                string[] chord = s[0] == "C" ? new[] { "c3", "g3", "c4", "e4" } : s[0] == "Am" ? new[] { "a2", "e3", "a3", "c4" } : s[0] == "F" ? new[] { "f2", "c3", "a3", "c4" }
                    : s[0] == "G" ? new[] { "g2", "d3", "b3", "d4" } : s[0] == "Em" ? new[] { "e2", "b2", "g3", "b3" } : new[] { "d3", "a3", "d4", "f4" };
                note(b, Pitch(chord[0]), beat * 1.9, 0.2, 2); note(b + 4, Pitch(chord[1]), beat * 1.6, 0.13, 2);
                int[] pick = { 2, 3, 1, 3, 2, 3, 1, 2 };
                for (int i = 1; i < 8; i++) note(b + i, Pitch(chord[pick[i]]), beat * 1.2, 0.055, 1);
                for (int i = 0; i < 8; i++)
                {
                    if (s[i + 1] == "-" || s[i + 1] == ".") continue;
                    int len = 1; while (i + len < 8 && s[i + len + 1] == "-") len++;
                    note(b + i, Pitch(s[i + 1]), beat / 2 * len + 0.15, 0.15, 0);
                }
                for (int i = 2; i < 8; i += 4) { int at = (b + i) * half; for (int k = 0; k < 700; k++) d[at + k] += (float)((rng.NextDouble() * 2 - 1) * 0.022 * Math.Exp(-k / 130.0)); }
            }
            return d;
        }

        // Fills one block with everything that's playing.
        public void Mix(short[] block)
        {
            var s = song;
            lock (voices)
                for (int i = 0; i < block.Length; i++)
                {
                    float v = 0;
                    songVolume += ((MusicOn ? 0.55f : 0) - songVolume) * 0.0004f;
                    if (s != null && songVolume > 0.001f) { v += s[songAt] * songVolume; songAt = (songAt + 1) % s.Length; }
                    for (int k = voices.Count - 1; k >= 0; k--) { var o = voices[k]; v += o.Data[o.At++]; if (o.At >= o.Data.Length) voices.RemoveAt(k); }
                    block[i] = (short)(Math.Max(-1, Math.Min(1, v * 0.7f)) * 32000);
                }
        }

        // ------------------------------------------------------------- speakers

        [StructLayout(LayoutKind.Sequential)] struct Format { public short Tag, Channels; public int Rate, Bytes; public short Align, Bits, Extra; }
        [StructLayout(LayoutKind.Sequential)] struct Header { public IntPtr Data; public int Length, Recorded; public IntPtr User; public int Flags, Loops; public IntPtr Next, Reserved; }
        [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr device, int id, ref Format format, IntPtr callback, IntPtr instance, int flags);
        [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr device, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr device, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr device, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr device);
        [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr device);

        void Run()
        {
            IntPtr device; var f = new Format { Tag = 1, Channels = 1, Rate = Rate, Bytes = Rate * 2, Align = 2, Bits = 16 };
            if (waveOutOpen(out device, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0) return; // no speakers: the game just stays quiet
            new Thread(() => song = MakeSong()) { IsBackground = true }.Start();
            int size = Marshal.SizeOf(typeof(Header)), flagsAt = (int)Marshal.OffsetOf(typeof(Header), "Flags");
            var headers = new IntPtr[Blocks]; var data = new IntPtr[Blocks]; var block = new short[BlockSize]; bool failed = false;
            for (int i = 0; i < Blocks; i++)
            {
                data[i] = Marshal.AllocHGlobal(BlockSize * 2); headers[i] = Marshal.AllocHGlobal(size);
                Marshal.StructureToPtr(new Header { Data = data[i], Length = BlockSize * 2 }, headers[i], false);
                waveOutPrepareHeader(device, headers[i], size);
                Marshal.WriteInt32(headers[i], flagsAt, Marshal.ReadInt32(headers[i], flagsAt) | 1); // 1: ready to fill
            }
            while (!stop && !failed)
            {
                for (int i = 0; i < Blocks; i++)
                {
                    int flags = Marshal.ReadInt32(headers[i], flagsAt);
                    if ((flags & 1) == 0) continue;
                    Mix(block); Marshal.Copy(block, 0, data[i], BlockSize);
                    Marshal.WriteInt32(headers[i], flagsAt, flags & ~1);
                    if (waveOutWrite(device, headers[i], size) != 0) { failed = true; break; } // headphones pulled out, for example
                    Played++;
                }
                Thread.Sleep(4);
            }
            waveOutReset(device);
            for (int i = 0; i < Blocks; i++) { waveOutUnprepareHeader(device, headers[i], size); Marshal.FreeHGlobal(headers[i]); Marshal.FreeHGlobal(data[i]); }
            waveOutClose(device);
        }

        public void Dispose() { stop = true; if (thread != null) thread.Join(500); }
    }
}
