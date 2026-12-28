// Draws what you built for the town, the old notes, and the phone screens for goals and notes.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static partial class ProjectArt
    {
        static int C(int rgb) { return Pix.C(rgb); }
        static readonly int Line = Art.Line;

        public static void Mast(Pix p, int x, int y, float clock)
        {
            p.OvalA(x + 1, y, 6, 2, Line, 0.3f); p.Rect(x - 2, y - 44, 5, 44, Line); p.Rect(x - 1, y - 43, 3, 42, C(0xD8D5E4)); p.Rect(x - 1, y - 43, 1, 42, C(0xFFFFFF)); p.Soft(x - 5, y - 50, 11, 8, C(0x242B55), Line); p.Rect(x - 3, y - 47, 7, 2, (int)(clock * 2) % 2 == 0 ? C(0x5CE1E6) : C(0x9D7BFF));
            for (int k = 0; k < 3; k++) { float u = (clock * 0.7f + k / 3f) % 1; int r = 5 + (int)(u * 16); for (int i = -8; i <= 8; i++) { double a = -Math.PI / 2 + i * 0.09; p.DotA(x + (int)(Math.Cos(a) * r), y - 50 + (int)(Math.Sin(a) * r), C(0x5CE1E6), 1 - u); } }
        }
        public static void Hammock(Pix p, int x, int y, int c)
        {
            p.RectA(x - 18, y, 38, 2, Line, 0.25f); foreach (int d in new[] { -19, 18 }) { p.Rect(x + d - 1, y - 18, 3, 19, Line); p.Rect(x + d, y - 17, 1, 17, C(0xE8E6F2)); }
            for (int i = -17; i <= 17; i++) { int s = (int)(7 * (1 - i * i / 289f)); p.Rect(x + i, y - 16 + s, 1, 6, Line); p.Rect(x + i, y - 15 + s, 1, 4, (i + 20) / 4 % 2 == 0 ? c : C(0xFFFFFF)); }
        }
        public static void Stop(Pix p, int x, int y, bool night)
        {
            x += 14; p.OvalA(x, y, 6, 2, Line, 0.3f); p.Rect(x - 1, y - 34, 3, 34, Line); p.Rect(x, y - 33, 1, 32, C(0xD8D5E4)); p.Soft(x - 9, y - 46, 19, 14, C(0x2FA35C), Line); p.Text("BUS", x - 7, y - 43, C(0xFFFFFF)); if (night) p.RectA(x - 11, y - 48, 23, 18, C(0x7CF0A0), 0.2f);
            p.Rect(x - 7, y - 26, 15, 9, Line); p.Rect(x - 6, y - 25, 13, 7, C(0x171B38)); p.Rect(x - 5, y - 23, 8, 1, C(0xFFD27A)); p.Rect(x - 5, y - 21, 5, 1, C(0xFFD27A));
        }
        public static void Stalls(Pix p, int x, int y, bool open, float clock)
        {
            int[] a = { 0xE4574F, 0x8A62D8, 0x2FA79C }; for (int i = 0; i < 3; i++)
            {
                int sx = x - 72 + i * 50, c = C(a[i]); p.RectA(sx - 1, y - 1, 46, 4, Line, 0.28f); p.Rect(sx + 1, y - 34, 2, 34, Line); p.Rect(sx + 41, y - 34, 2, 34, Line); p.Rect(sx, y - 14, 44, 14, Line); p.Rect(sx + 1, y - 13, 42, 12, C(0x2A3160)); p.Rect(sx + 1, y - 13, 42, 2, C(0x5A66B0)); p.Rect(sx + 3, y - 32, 38, 18, C(open ? 0x5A3A34 : 0x1E2348));
                for (int k = 0; k < 44; k += 6) { int q = k / 6 % 2 == 0 ? c : C(0xFFFFFF); p.Rect(sx - 1 + k, y - 42, Math.Min(6, 46 - k), 10, Line); p.Rect(sx + k, y - 41, Math.Min(5, 44 - k), 8, q); }
                if (!open) { p.Rect(sx + 4, y - 31, 36, 16, C(0x39427A)); for (int k = 0; k < 16; k += 3) p.Rect(sx + 4, y - 31 + k, 36, 1, C(0x2A3160)); continue; }
                for (int k = 0; k < 3; k++) { p.Oval(sx + 10 + k * 12, y - 15, 4, 2, Line); p.Oval(sx + 10 + k * 12, y - 16, 3, 1, C(new[] { 0xFFD27A, 0xF2BE8A, 0xBFE36B }[(i + k) % 3])); float u = (clock * 0.5f + k * 0.3f + i * 0.2f) % 1; p.RectA(sx + 9 + k * 12 + (int)(2 * Math.Sin(u * 9)), y - 20 - (int)(u * 14), 2, 2, C(0xFFFFFF), 0.5f * (1 - u)); }
            }
        }
        public static void Lanterns(Pix p, int x, int y, float clock) // after dark, over the light
        {
            for (int i = 0; i < 13; i++) { int lx = x - 78 + i * 13, ly = y - 56 + (int)(5 * Math.Sin(i * 1.05)) + (int)(1.2 * Math.Sin(clock * 2 + i)), c = C(new[] { 0xFF9F45, 0xFF7AB8, 0x5CE1E6, 0xFFD24A }[i % 4]); p.OvalA(lx, ly, 8, 8, c, 0.18f); p.Rect(lx - 1, ly - 4, 3, 1, Line); p.Oval(lx, ly, 3, 3, c); p.Dot(lx - 1, ly - 1, C(0xFFFFFF)); }
        }
        public static void School(Pix p, int x, int y) // painted into the ground picture; x: left, y: bottom
        {
            p.RectA(x - 3, y - 1, 118, 6, Line, 0.28f); p.Rect(x, y - 78, 108, 78, Line); p.Rect(x + 1, y - 77, 106, 76, C(0xF1F2FF)); p.RectA(x + 92, y - 77, 15, 76, Line, 0.08f); p.Rect(x, y - 84, 108, 8, Line); p.Rect(x + 1, y - 83, 106, 6, C(0x3F6FE0)); for (int i = 0; i < 106; i++) p.Dot(x + 1 + i, y - 78, Pix.Mix(C(0x5CE1E6), C(0xFF7AB8), i / 106f));
            for (int j = 0; j < 2; j++) for (int i = 0; i < 4; i++) { if (j == 1 && (i == 1 || i == 2)) continue; var g = new Rectangle(x + 8 + i * 25, y - 66 + j * 34, 17, 20); TownArt.Glow.Add(g); p.Rect(g.X - 1, g.Y - 1, 19, 22, Line); for (int k = 0; k < 20; k++) p.Rect(g.X, g.Y + k, 17, 1, Pix.Mix(C(0x6FB3DC), C(0xBFE6F2), k / 20f)); p.Rect(g.X + 8, g.Y, 1, 20, C(0xF1F2FF)); }
            p.Soft(x + 30, y - 43, 49, 13, C(0x171B38), Line); p.Text("{ school }", x + 34, y - 40, C(0x5CE1E6)); p.Rect(x + 41, y - 27, 27, 27, Line); p.Rect(x + 42, y - 26, 12, 26, C(0x9ED4EA)); p.Rect(x + 55, y - 26, 12, 26, C(0x9ED4EA));
        }

        // Forty drones that turn into one picture after another
        static readonly string[][] Shapes = {
            new[] { "..XX...XX..", ".X..X.X..X.", "X....X....X", "X.........X", ".X.......X.", "..X.....X..", "...X...X...", "....X.X....", ".....X....." }, // heart
            new[] { ".....X.....", "....X.X....", "...X...X...", "...X.X.X...", "...X...X...", "..XX...XX..", ".X.X...X.X.", ".X..XXX..X.", "....X.X....", ".....X....." }, // rocket
            new[] { "...XXX.....", "..X...X....", "..X.X..XX..", "..X...XX...", "...X..X...X", "..X....XXXX", ".X........X", ".X.......X.", "..XXXXXXX.." }, // duck
            new[] { "...XXXXX...", "...X...X...", "...X...X...", "...X...X...", "...X...X...", "...X...X...", "...XXXXX...", "...X.X.X...", "...XXXXX..." } }; // phone
        static List<PointF> Dots(int shape) { var l = new List<PointF>(); var s = Shapes[shape]; for (int j = 0; j < s.Length; j++) for (int i = 0; i < s[j].Length; i++) if (s[j][i] == 'X') l.Add(new PointF((i - 5) * 11, (j - 4.5f) * 11)); return l; }
        public static void Drones(Pix p, int x, int y, float clock)
        {
            float t = clock / 5; int n = (int)t % Shapes.Length; float k = Math.Min(1, (t % 1) * 3); k = k * k * (3 - 2 * k); var a = Dots(n); var b = Dots((n + Shapes.Length - 1) % Shapes.Length);
            for (int i = 0; i < 40; i++) { var q = a[i % a.Count]; var o = b[i % b.Count]; int dx = x + (int)(o.X + (q.X - o.X) * k + 1.5 * Math.Sin(clock * 2 + i)), dy = y + (int)(o.Y + (q.Y - o.Y) * k + 1.5 * Math.Cos(clock * 1.7 + i)), c = Pix.Mix(C(0x5CE1E6), C(0xFF7AB8), (float)(0.5 + 0.5 * Math.Sin(i * 0.3 + clock))); p.OvalA(dx, dy, 4, 4, c, 0.28f); p.Rect(dx - 1, dy - 1, 2, 2, C(0xFFFFFF));  }
        }
        public static void Note(Pix p, int x, int y, float clock)
        {
            int b = (int)(2 * Math.Sin(clock * 2.5)); float g = 0.14f + 0.08f * (float)Math.Sin(clock * 4); p.OvalA(x, y - 9 + b, 12, 12, C(0x5CE1E6), g); p.OvalA(x + 1, y, 5, 2, Line, 0.3f); p.Rect(x - 5, y - 15 + b, 11, 13, Line); p.Rect(x - 4, y - 14 + b, 9, 11, C(0xFFE98A)); for (int i = 0; i < 3; i++) p.Rect(x - 2, y - 12 + b + i * 3, i == 2 ? 3 : 5, 1, C(0xB08A3A));
        }
    }

    public partial class Game
    {
        public int PhoneNote, PhoneTask; public bool PhonePerks;

        // Things that stand in the town; sorted with the trees and people
        void AddProjects(Action<float, Action> add, Pix p, Func<float, float, float, bool> seen)
        {
            if (Built(Growth.Wifi)) { if (seen(586, 446, 60)) add(446, () => ProjectArt.Mast(p, 586, 446, Clock)); if (seen(400, 580, 60)) add(580, () => ProjectArt.Hammock(p, 400, 580, Pix.C(0xFF7AB8))); if (seen(560, 610, 60)) add(610, () => ProjectArt.Hammock(p, 560, 610, Pix.C(0x5CE1E6))); }
            if (Built(Growth.Buses)) foreach (var s in Growth.Stops) { var q = s; if (seen(q.X, q.Y, 60)) add(q.Y - 2, () => ProjectArt.Stop(p, (int)q.X, (int)q.Y - 2, Night > 0.4f)); }
            if (Built(Growth.Market) && seen(Growth.MarketAt.X, Growth.MarketAt.Y, 120)) add(Growth.MarketAt.Y - 8, () => ProjectArt.Stalls(p, (int)Growth.MarketAt.X, (int)Growth.MarketAt.Y - 8, Hour >= 18, Clock));
        }
        void DrawAfterDark(Pix p, Func<float, float, float, bool> seen)
        {
            if (Built(Growth.Market) && Hour >= 18 && seen(Growth.MarketAt.X, Growth.MarketAt.Y - 40, 130)) ProjectArt.Lanterns(p, (int)Growth.MarketAt.X, (int)Growth.MarketAt.Y - 8, Clock);
            if (Built(Growth.Lights) && Hour >= 20 && seen(240, 470, 130)) ProjectArt.Drones(p, 240, 512, Clock);
            if (NoteHere && seen(Growth.Notes[Page].X, Growth.Notes[Page].Y, 30)) ProjectArt.Note(p, Growth.Notes[Page].X, Growth.Notes[Page].Y, Clock);
        }

        void PhoneGoals(Pix p)
        {
            for (int i = 0; i < 10; i++)
            {
                int y = PhY + 43 + i * 16; var g = Growth.Goals[i]; bool ok = Marked(i); int n = Math.Min(g.Need, GoalCount(i)); p.Text(g.Text, PhX + 24, y, ok ? Mint : TextLight); p.Soft(PhX + 12, y - 1, 9, 9, ok ? Mint : Glass, ok ? Mint : Faded); if (!ok) { p.TextR(n + "/" + g.Need, PhX + PhW - 12, y, Faded); Bar(p, PhX + 168, y + 2, 40, 5, n / (float)g.Need, NeonAt(i / 10f)); } else p.TextR("Done", PhX + PhW - 12, y, Mint);
            }
            p.TextC(Picks > 0 ? "Space: choose a new ability!" : "Each goal gives an ability. Down: see yours", PhX + PhW / 2, PhY + 207, Picks > 0 ? Gold : Faded);
        }

        void PhonePerkList(Pix p)
        {
            int n = 0; for (int i = 0; i < 10; i++) if (Has(i)) { int y = PhY + 43 + n % 6 * 27; if (n / 6 == Math.Min(perkPage, (CountBits(Perks) - 1) / 6)) { p.Text(Growth.Perks[i].Name, PhX + 12, y, Gold); p.Text(Growth.Perks[i].Info, PhX + 12, y + 12, TextLight); } n++; }
            if (n == 0) p.TextC("No abilities yet. Reach a goal to choose one.", PhX + PhW / 2, PhY + 110, Faded); p.TextC("Up: back to your goals", PhX + PhW / 2, PhY + 210, Faded);
        }
        int perkPage;

        void PhoneNotes(Pix p)
        {
            int shown = Math.Min(Page, Growth.Notes.Length); if (shown == 0) { p.TextC("Who had your garage before you?", PhX + PhW / 2, PhY + 96, TextLight); p.TextC(Growth.FirstClue, PhX + PhW / 2, PhY + 116, Cyan); return; }
            int at = Math.Max(0, Math.Min(PhoneNote, shown - 1)); var n = Growth.Notes[at]; int x = PhX + 18, y = PhY + 48, w = PhW - 36; p.RectA(x + 3, y + 4, w, 96, Pix.C(0x05060F), 0.5f); p.Rect(x, y, w, 96, Pix.C(0xFFE98A)); p.Rect(x, y, w, 3, Pix.C(0xE8C65A)); for (int i = 0; i < 6; i++) p.Rect(x + 8, y + 24 + i * 12, w - 16, 1, Pix.C(0xF2D66E));
            var l = Pix.Wrap(n.Text, w - 22); for (int i = 0; i < l.Count; i++) p.Text(l[i], x + 11, y + 16 + i * 12, Pix.C(0x4A3A20)); p.TextR(at + 1 + " of " + Growth.Notes.Length, x + w - 8, y + 83, Pix.C(0xA88430));
            string clue = Page > Growth.Notes.Length ? Growth.HugoLater : n.Clue; p.Text(Page > Growth.Notes.Length ? "Hugo:" : at == shown - 1 ? "The next clue:" : "The clue was:", PhX + 18, PhY + 154, Faded); l = Pix.Wrap(clue, w); for (int i = 0; i < l.Count; i++) p.Text(l[i], PhX + 18, PhY + 167 + i * 11, Cyan);
            if (shown > 1) p.TextC("Up and Down: read the other notes", PhX + PhW / 2, PhY + 210, Faded);
        }
    }
}
