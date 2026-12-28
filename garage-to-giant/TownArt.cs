// Draws the town. The ground and buildings are painted once; trees, people, cars and light are added each frame.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static class TownArt
    {
        static int C(int rgb) { return Pix.C(rgb); }
        static readonly int Line = Art.Line;
        public static readonly List<Rectangle> Glow = new List<Rectangle>(); // windows that light up at night
        static Random r;

        static void Win(Pix p, int x, int y, int w, int h)
        {
            Glow.Add(new Rectangle(x, y, w, h)); p.Rect(x - 2, y - 2, w + 4, h + 4, Line); p.Rect(x - 1, y - 1, w + 2, h + 2, C(0xFFF3DC)); for (int j = 0; j < h; j++) p.Rect(x, y + j, w, 1, Pix.Mix(C(0x6FB3DC), C(0xBFE6F2), j / (float)h));
            for (int i = 0; i < Math.Min(w, h) / 2; i++) p.Dot(x + 2 + i, y + h / 2 - i, C(0xEAF8FC)); if (w > 9) p.Rect(x + w / 2, y, 1, h, C(0xFFF3DC)); if (h > 12) p.Rect(x, y + h / 2, w, 1, C(0xFFF3DC)); p.Rect(x - 2, y + h + 2, w + 4, 1, Line); p.Rect(x - 2, y + h + 1, w + 4, 1, C(0xE0CBA6));
        }
        static void Door(Pix p, int x, int y, int w, int h, int c) // x: middle, y: bottom
        {
            p.Rect(x - w / 2 - 2, y - h - 2, w + 4, h + 2, Line); p.Rect(x - w / 2 - 1, y - h - 1, w + 2, h + 1, C(0xFFF3DC)); p.Rect(x - w / 2, y - h, w, h, c); p.Rect(x - w / 2, y - h, 2, h, Pix.Light(c, 0.3f)); p.Rect(x - w / 2 + 3, y - h + 3, w - 6, h / 2 - 3, C(0x8CC8E4)); p.Rect(x - w / 2 + 3, y - h + 3, w - 6, 2, C(0xD8F1F8)); p.Rect(x + w / 2 - 4, y - h / 2 + 2, 2, 3, C(0xFFCB47)); p.Rect(x - w / 2 - 4, y - 2, w + 8, 3, C(0xB9AEB8)); p.Rect(x - w / 2 - 4, y - 2, w + 8, 1, C(0xE4DCE2));
        }
        static void Awning(Pix p, int x, int y, int w, int a, int b)
        {
            p.Rect(x - 1, y - 1, w + 2, 13, Line); for (int i = 0; i < w; i += 8) { int c = i / 8 % 2 == 0 ? a : b, ww = Math.Min(8, w - i); p.Rect(x + i, y, ww, 9, c); p.Rect(x + i, y, ww, 2, Pix.Light(c, 0.4f)); p.Rect(x + i + 1, y + 9, Math.Max(1, ww - 2), 2, c); } p.RectA(x, y + 12, w, 5, Line, 0.25f);
        }
        static void Sign(Pix p, string s, int cx, int y, int back, int ink) { int w = Pix.Width(s) * 2 + 18; p.Soft(cx - w / 2, y, w, 22, back, Line); p.Frame(cx - w / 2 + 2, y + 2, w - 4, 18, Pix.Light(back, 0.35f)); p.Text(s, cx - w / 2 + 9, y + 5, ink, 2); }
        static void Shadow(Pix p, Rectangle b) { p.RectA(b.X - 3, b.Bottom - 1, b.Width + 9, 6, Line, 0.28f); p.RectA(b.Right, b.Bottom - 40, 7, 40, Line, 0.18f); }
        static void Boards(Pix p, int x, int y, int w, int h, int c) { p.Rect(x, y, w, h, Line); p.Rect(x + 1, y, w - 2, h - 1, c); for (int j = 5; j < h; j += 6) p.Rect(x + 1, y + j, w - 2, 1, Pix.Dark(c, 0.16f)); p.RectA(x + w - 9, y, 8, h - 1, Line, 0.1f); p.Rect(x + 1, y + h - 9, w - 2, 8, C(0xA79CA8)); p.Rect(x + 1, y + h - 9, w - 2, 1, C(0xD0C6CE)); for (int i = 6; i < w - 4; i += 12) p.Rect(x + i, y + h - 8, 1, 7, C(0x8A7F8E)); }
        static void Roof(Pix p, int x, int y, int w, int h, int c, int slope) // a tiled roof seen from the front
        {
            for (int j = -1; j <= h; j++) { int e = slope * (h - Math.Max(0, Math.Min(h - 1, j))) / h; p.Rect(x + e - 1, y + j, w - e * 2 + 2, 1, Line); }
            for (int j = 0; j < h; j++) { int e = slope * (h - j) / h, k = j % 7; p.Rect(x + e, y + j, w - e * 2, 1, k == 6 ? Pix.Dark(c, 0.35f) : k == 0 ? Pix.Light(c, 0.3f) : Pix.Mix(Pix.Light(c, 0.1f), Pix.Dark(c, 0.12f), j / (float)h)); if (k < 6) for (int i = j / 7 % 2 * 6; i < w; i += 12) if (i > e && i < w - e) p.Dot(x + i, y + j, Pix.Dark(c, 0.35f)); }
            p.Rect(x + slope, y, w - slope * 2, 2, Pix.Light(c, 0.5f)); p.Rect(x - 1, y + h, w + 2, 3, Line); p.Rect(x, y + h, w, 2, C(0xFFF3DC)); p.RectA(x + 2, y + h + 3, w - 4, 4, Line, 0.22f);
        }
        static void Pot(Pix p, int x, int y) { p.OvalA(x + 1, y, 8, 2, Line, 0.3f); p.Oval(x, y - 14, 8, 7, Line); p.Oval(x, y - 14, 7, 6, C(0x2A8276)); p.Oval(x - 2, y - 16, 4, 3, C(0x6CCB9A)); p.Rect(x + 2, y - 16, 2, 2, C(0xF79AC0)); p.Rect(x - 4, y - 12, 2, 2, C(0xFFFBEA)); p.Soft(x - 5, y - 9, 11, 10, C(0xD97B4A), Line); }

        public static Pix Ground(int place, string company, bool school)
        {
            int W = Game.TownW, H = Game.TownH; var p = new Pix(W, H); r = new Random(11); Glow.Clear();
            Art.GrassField(p, 0, 0, W, 760, 21);
            Hills(p); Street(p, 290); Street(p, 650); CrossStreet(p); Park(p); Beach(p);
            // Gardens behind the houses
            for (int i = 0; i < 4; i++) { int x = 820 + i * 150; for (int k = 0; k < 5; k++) { p.Rect(x + 10 + k * 18, 458, 12, 9, C(0x8A5A3C)); for (int j = 0; j < 5; j++) p.Rect(x + 11 + k * 18 + j * 2, 455 + j % 2 * 3, 2, 4, j % 2 == 0 ? C(0x4DB58F) : C(0xE98B55)); } }
            for (int x = 800; x < 1420; x += 12) { p.Rect(x, 402, 7, 15, Line); p.Rect(x + 1, 403, 5, 13, C(0xF2E3C4)); p.Rect(x + 4, 403, 2, 13, C(0xD9C49E)); p.Rect(x + 6, 407, 6, 2, C(0xD9C49E)); }
            Garage(p, Game.Buildings[0]); Volt(p, Game.Buildings[1]); Cafe(p, Game.Buildings[2]); Tower(p, Game.Buildings[3], place, company); Bank(p, Game.Buildings[4]); Hall(p, Game.Buildings[5]);
            int[] walls = { 0xF6D9A8, 0xBFD9D2, 0xF1C6BE, 0xD9CBEA }, roofs = { 0xCB5650, 0x3F6F8F, 0x8A5A8F, 0xD98A4A }; for (int i = 0; i < 4; i++) House(p, Game.Buildings[6 + i], C(walls[i]), C(roofs[i]), i);
            Truck(p, Game.Truck); if (school) ProjectArt.School(p, 656, 250); return p;
        }

        static void Hills(Pix p)
        {
            for (int l = 0; l < 3; l++) for (int x = 0; x < Game.TownW; x++) { int y = (int)(26 + l * 26 - 13 * Math.Sin(x * 0.009 + l * 2) - 6 * Math.Sin(x * 0.027 + l)); int c = C(new[] { 0x9CCBC0, 0x82C4A4, 0x68B58C }[l]); if (l == 0) p.Rect(x, 0, 1, y, C(0xA9DDEB)); if (l < 2) p.Rect(x, y, 1, 130 - y, c); else for (int q = y; q < 130; q++) p.Dot(x, q, ((x + q * 2) / 36 & 1) == 0 ? C(0x68B58C) : C(0x5CA882)); p.Rect(x, y, 1, 2, Pix.Light(c, 0.3f)); if (l == 2 && x % 9 == 0) for (int t = 0; t < 14; t++) p.Rect(x - t / 3, y - 12 + t, t / 3 * 2 + 1, 1, C(0x4F9355)); }
            for (int i = 0; i < 9; i++) { int x = 40 + i * 160; for (int a = -16; a <= 16; a++) { int h = 5 - Math.Abs(a) / 4; p.RectA(x + a, 10 + i % 3 * 5 - h, 1, h + 2, C(0xFFFFFF), 0.8f); } }
            for (int x = 0; x < Game.TownW; x += 15) { int y = 226 + x * 7 % 5; p.Oval(x, y, 11, 10, Line); p.Oval(x, y, 10, 9, C(0x2A8276)); p.Oval(x - 2, y - 3, 7, 5, C(0x4DB58F)); for (int i = 0; i < 6; i++) p.Dot(x - 7 + r.Next(14), y - 7 + r.Next(9), C(0xA6D66A)); }
        }

        static void Pavement(Pix p, int x, int y, int w, int h)
        {
            int c = C(0xD5CAC6); p.Rect(x, y, w, h, c); for (int j = 0; j < h; j += 13) p.Rect(x, y + j, w, 1, Pix.Dark(c, 0.12f)); for (int i = 0; i < w; i += 22) for (int j = 0; j < h; j += 13) p.Rect(x + i + j / 13 % 2 * 11, y + j, 1, Math.Min(13, h - j), Pix.Dark(c, 0.12f)); for (int i = 0; i < w * h / 60; i++) p.Dot(x + r.Next(w), y + r.Next(h), r.Next(2) == 0 ? Pix.Dark(c, 0.1f) : Pix.Light(c, 0.35f));
        }
        static void Asphalt(Pix p, int x, int y, int w, int h) { int c = C(0x655E76); p.Rect(x, y, w, h, c); for (int i = 0; i < w * h / 14; i++) p.Dot(x + r.Next(w), y + r.Next(h), r.Next(2) == 0 ? C(0x5A536B) : C(0x736C84)); }

        static void Street(Pix p, int y)
        {
            int W = Game.TownW; Pavement(p, 0, y - 40, W, 40); Pavement(p, 0, y + 64, W, 36); Asphalt(p, 0, y, W, 60);
            p.Rect(0, y - 3, W, 1, C(0xF1E8E4)); p.Rect(0, y - 2, W, 3, C(0x9A8E98)); p.Rect(0, y + 60, W, 1, C(0x4A4458)); p.Rect(0, y + 61, W, 3, C(0xF1E8E4)); for (int x = 6; x < W; x += 44) p.Rect(x, y + 29, 24, 2, C(0xF4DFA0)); p.Rect(0, y + 100 - 1, W, 2, Pix.Dark(C(0x68B58C), 0.25f));
            foreach (int x in new[] { 300, 900, 1230 }) for (int j = 0; j < 7; j++) p.Rect(x, y + 3 + j * 8, 34, 5, C(0xEFE8EE));
            for (int i = 0; i < 6; i++) { int x = 90 + i * 240; p.Oval(x, y + 14 + i % 2 * 30, 5, 3, C(0x4A4458)); p.Oval(x, y + 14 + i % 2 * 30, 4, 2, C(0x7E768E)); }
        }
        static void CrossStreet(Pix p)
        {
            Pavement(p, 676, 350, 24, 262); Pavement(p, 760, 350, 24, 262); Asphalt(p, 700, 350, 60, 302); p.Rect(698, 354, 2, 256, C(0xF1E8E4)); p.Rect(760, 354, 2, 256, C(0xF1E8E4)); for (int y = 362; y < 640; y += 40) p.Rect(729, y, 2, 22, C(0xF4DFA0)); foreach (int y in new[] { 354, 632 }) for (int i = 0; i < 6; i++) p.Rect(704 + i * 9, y, 6, 14, C(0xEFE8EE));
        }

        static void Path(Pix p, float x0, float y0, float x1, float y1)
        {
            float d = Game.Dist(x0, y0, x1, y1); for (float t = 0; t <= 1; t += 3 / d) { float x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t; p.Oval((int)x, (int)y, 11 + r.Next(2), 8, C(0xC9A877)); } for (float t = 0; t <= 1; t += 3 / d) { float x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t; p.Oval((int)x, (int)y - 1, 9, 6, C(0xE6CC9C)); } for (int i = 0; i < d; i++) { float t = (float)r.NextDouble(); p.Rect((int)(x0 + (x1 - x0) * t) + r.Next(-8, 9), (int)(y0 + (y1 - y0) * t) + r.Next(-5, 5), 2, 1, r.Next(2) == 0 ? C(0xD3B583) : C(0xF4E0B8)); }
        }

        static void Park(Pix p)
        {
            Path(p, 392, 392, 392, 500); Path(p, 392, 500, 550, 520); Path(p, 550, 520, 660, 410); Path(p, 392, 500, 400, 608); Path(p, 550, 520, 600, 608); Path(p, 392, 420, 230, 410); Path(p, 230, 410, 70, 480); Path(p, 70, 480, 80, 580); Path(p, 80, 580, 240, 612); Path(p, 240, 612, 400, 560);
            for (int k = 0; k < 4; k++) p.Oval(240, 530, 134 - k * 3, 61 - k * 3, new[] { C(0x4F8F48), C(0xD9BE88), C(0x3C86B8), C(0x58A9D6) }[k]); p.Oval(232, 522, 96, 36, C(0x6CBCE2)); for (int i = 0; i < 60; i++) { double a = r.NextDouble() * 6.28, d = Math.Sqrt(r.NextDouble()); p.Rect(240 + (int)(Math.Cos(a) * d * 108), 530 + (int)(Math.Sin(a) * d * 44), 4 + r.Next(6), 1, C(0x9ADCF2)); }
            for (int i = 0; i < 9; i++) { int x = 150 + i * 53 % 190, y = 500 + i * 31 % 60; p.Oval(x, y, 6, 3, C(0x2A8276)); p.Oval(x, y, 5, 2, C(0x62B560)); p.Dot(x + 3, y - 1, C(0x58A9D6)); if (i % 3 == 0) { p.Rect(x - 1, y - 3, 3, 3, C(0xF79AC0)); p.Dot(x, y - 2, C(0xFFF0A8)); } }
            for (int i = 0; i < 26; i++) { double a = i * 0.8; int x = 240 + (int)(Math.Cos(a) * 130), y = 530 + (int)(Math.Sin(a) * 57); for (int k = 0; k < 3; k++) p.Rect(x + k * 2, y - 7 - k % 2 * 3, 1, 8 + k % 2 * 3, C(0x2A8276)); if (i % 2 == 0) p.Rect(x + 2, y - 12, 2, 4, C(0x8F5A36)); }
            for (int i = 0; i < 14; i++) { int x = 440 + i * 14, y = 398 + i % 2 * 3; p.Rect(x, y, 2, 5, C(0x2A8276)); int c = new[] { C(0xF0605A), C(0xFFCB47), C(0xF79AC0), C(0xA682F0) }[i % 4]; p.Rect(x - 1, y - 3, 4, 4, c); p.Dot(x, y - 2, C(0xFFFBEA)); }
            // Fountain
            p.OvalA(552, 500, 38, 10, Line, 0.3f); p.Oval(550, 492, 33, 13, Line); p.Oval(550, 490, 32, 12, C(0xCFC6D6)); p.Oval(550, 489, 27, 9, C(0x3C86B8)); p.Oval(550, 489, 25, 7, C(0x6CBCE2)); p.Rect(546, 466, 9, 22, Line); p.Rect(547, 467, 7, 20, C(0xCFC6D6)); p.Oval(550, 466, 13, 5, Line); p.Oval(550, 465, 12, 4, C(0xCFC6D6)); p.Oval(550, 464, 9, 2, C(0x8CD2EE));
            for (int y = 404; y < 600; y += 16) { p.Rect(8, y, 5, 13, Line); p.Rect(9, y + 1, 3, 11, C(0xA5713F)); }
        }

        static void Beach(Pix p)
        {
            int W = Game.TownW; for (int x = 0; x < W; x += 10) { p.Rect(x, 750, 10, 34, x / 10 % 2 == 0 ? C(0xC79A66) : C(0xBC8E5B)); p.Rect(x, 750, 1, 34, C(0x8F6840)); p.Dot(x + 4, 754, C(0x8F6840)); p.Dot(x + 4, 779, C(0x8F6840)); } p.Rect(0, 750, W, 1, Line); p.Rect(0, 784, W, 2, C(0x8F6840)); p.RectA(0, 786, W, 4, Line, 0.25f);
            for (int y = 786; y < 1000; y++) for (int x = 0; x < W; x++) { double e = 888 + 5 * Math.Sin(x * 0.02) + 3 * Math.Sin(x * 0.053); double d = y - e; int c = d < -14 ? C(0xF4DDA4) : d < 0 ? C(0xDDBE84) : d < 18 ? C(0x86D6DC) : d < 44 ? C(0x55B8D2) : C(0x3A94BE); p.P[y * W + x] = (y >= 790 || p.P[y * W + x] == 0) ? c : p.P[y * W + x]; }
            for (int i = 0; i < 2600; i++) { int x = r.Next(W), y = 790 + r.Next(84); p.Rect(x, y, 1 + r.Next(2), 1, r.Next(2) == 0 ? C(0xE4C88C) : C(0xFFF0C6)); }
            for (int i = 0; i < 26; i++) { int x = 30 + r.Next(W - 60), y = 800 + r.Next(80), k = i % 3; if (k == 0) { p.Oval(x, y, 3, 2, C(0xFFE0D0)); p.Dot(x, y - 1, C(0xE98B8B)); } else if (k == 1) { p.Rect(x - 2, y, 5, 1, C(0xF0805A)); p.Rect(x, y - 2, 1, 5, C(0xF0805A)); } else p.Oval(x, y, 4, 2, C(0xB9AEB8)); }
            int[] cs = { 0xF0605A, 0x3F82D6, 0xFFCB47, 0x5FA05C }; for (int i = 0; i < 6; i++) // umbrellas and towels
            {
                int x = 130 + i * 190, y = 846 + i * 17 % 20; int c = C(cs[i % 4]); p.Rect(x + 14, y + 2, 14, 24, Line); p.Rect(x + 15, y + 3, 12, 22, C(0xFFFBEA)); for (int j = 0; j < 22; j += 6) p.Rect(x + 15, y + 3 + j, 12, 3, c); p.OvalA(x + 3, y + 6, 16, 6, Line, 0.25f); p.Rect(x, y - 16, 2, 22, Line); p.Oval(x, y - 16, 17, 10, Line); for (int a = -16; a <= 16; a++) for (int b = -9; b <= 9; b++) if (a * a / 256f + b * b / 81f <= 1) p.Dot(x + a, y - 16 + b, ((int)((Math.Atan2(b, a) + 3.15) / 0.785) & 1) == 0 ? c : C(0xFFFBEA)); p.Rect(x - 1, y - 27, 3, 2, Line);
            }
            var q = Game.Pier; p.RectA(q.X + 6, q.Y + 10, q.Width, q.Height, C(0x1F4A70), 0.35f); for (int y = q.Y; y < q.Bottom; y += 7) { p.Rect(q.X, y, q.Width, 7, Line); p.Rect(q.X + 1, y, q.Width - 2, 6, y / 7 % 2 == 0 ? C(0xC79A66) : C(0xB98A56)); } foreach (int x in new[] { q.X - 2, q.Right - 3 }) for (int y = q.Y + 34; y < q.Bottom; y += 28) { p.Rect(x, y - 8, 5, 14, Line); p.Rect(x + 1, y - 7, 3, 12, C(0x8F5A36)); }
            // Lighthouse
            var l = Game.Lighthouse; int lx = l.X + 22, ly = l.Bottom; p.OvalA(lx + 3, ly, 30, 9, Line, 0.3f); p.Oval(lx, ly - 5, 28, 10, C(0x9A8E98)); p.Oval(lx, ly - 7, 26, 8, C(0xB9AEB8)); for (int j = 0; j < 90; j++) { int w = 11 + j / 10; p.Rect(lx - w - 1, ly - 98 + j, w * 2 + 2, 1, Line); p.Rect(lx - w, ly - 98 + j, w * 2, 1, j / 18 % 2 == 0 ? C(0xE4574F) : C(0xFFFBEA)); p.RectA(lx + w / 2, ly - 98 + j, w / 2, 1, Line, 0.15f); } p.Soft(lx - 13, ly - 104, 27, 7, C(0x5D5468), Line); p.Rect(lx - 8, ly - 118, 17, 14, Line); p.Rect(lx - 7, ly - 117, 15, 13, C(0xFFE8A8)); Glow.Add(new Rectangle(lx - 7, ly - 117, 15, 13)); for (int j = 0; j < 9; j++) p.Rect(lx - 2 - j, ly - 127 + j, 5 + j * 2, 1, C(0xC9524E)); Door(p, lx, ly - 8, 12, 17, C(0x3F6F8F));
        }

        static void Garage(Pix p, Rectangle b)
        {
            Shadow(p, b); Boards(p, b.X, b.Y + 62, b.Width, 88, C(0x7C86BC)); Roof(p, b.X - 8, b.Y, b.Width + 16, 62, C(0x4A5286), 26); for (int i = 0; i < 2; i++) { int sx = b.X + 100, sy = b.Y + 10 + i * 24; p.Rect(sx, sy, 46, 19, Line); for (int j = 0; j < 17; j++) p.Rect(sx + 1, sy + 1 + j, 44, 1, Pix.Mix(C(0x3C6FD0), C(0x1F3A86), j / 17f)); for (int k = 1; k < 4; k++) p.Rect(sx + k * 11, sy + 1, 1, 17, C(0x9DB9F0)); p.Rect(sx + 1, sy + 9, 44, 1, C(0x9DB9F0)); }
            int x = b.X + 26, y = b.Bottom - 56; p.Rect(x - 3, y - 3, 90, 59, Line); p.Rect(x - 2, y - 2, 88, 58, C(0xFFF3DC)); p.Rect(x, y, 84, 56, C(0x4A3448)); p.Rect(x, y, 84, 10, C(0xE8E2EA)); for (int i = 0; i < 3; i++) p.Rect(x, y + 3 + i * 3, 84, 1, C(0xB9AEB8)); // the open door
            p.Rect(x, y + 42, 84, 14, C(0x9A8A92)); p.Rect(x + 6, y + 20, 30, 3, C(0x8F5A36)); p.Rect(x + 8, y + 14, 6, 6, C(0xDB554F)); p.Rect(x + 18, y + 13, 5, 7, C(0x3F82D6)); p.Rect(x + 50, y + 28, 28, 4, C(0xC98B4E)); p.Rect(x + 52, y + 32, 3, 12, C(0x8F5A36)); p.Rect(x + 73, y + 32, 3, 12, C(0x8F5A36)); p.Rect(x + 57, y + 17, 15, 10, Line); p.Rect(x + 58, y + 18, 13, 8, C(0x7BE08A)); Glow.Add(new Rectangle(x + 58, y + 18, 13, 8));
            Win(p, b.X + 132, b.Bottom - 52, 24, 20); Pot(p, b.X + 144, b.Bottom + 4); p.Rect(b.X + 26, b.Bottom - 1, 84, 5, C(0xC9BDB2)); Win(p, b.X + 72, b.Y + 26, 18, 16);
        }

        static void Volt(Pix p, Rectangle b)
        {
            Shadow(p, b); int c = C(0x3E4F8F); p.Rect(b.X, b.Y, b.Width, b.Height, Line); p.Rect(b.X + 1, b.Y + 1, b.Width - 2, b.Height - 2, c); for (int y = b.Y + 8; y < b.Bottom - 4; y += 10) p.Rect(b.X + 1, y, b.Width - 2, 1, Pix.Dark(c, 0.2f)); p.Rect(b.X - 3, b.Y - 4, b.Width + 6, 8, Line); p.Rect(b.X - 2, b.Y - 3, b.Width + 4, 6, C(0x6C82C8));
            Sign(p, "VOLT", b.X + 60, b.Y + 12, C(0x1F2A5A), C(0xFFE05A)); foreach (int x in new[] { b.X + 11, b.X + 80 }) { Win(p, x, b.Bottom - 48, 28, 26); p.Rect(x + 5, b.Bottom - 38, 18, 11, Line); p.Rect(x + 6, b.Bottom - 37, 16, 8, x == b.X + 11 ? C(0x7BE08A) : C(0xF79AC0)); p.Rect(x + 11, b.Bottom - 27, 6, 3, Line); }
            for (int i = 0; i < 4; i++) Win(p, b.X + 12 + i * 27, b.Y + 46, 14, 14); Door(p, b.X + 60, b.Bottom, 20, 34, C(0xF4B53C)); Pot(p, b.X - 4, b.Bottom + 5);
        }

        static void Cafe(Pix p, Rectangle b)
        {
            Shadow(p, b); p.Rect(b.X, b.Y + 20, b.Width, b.Height - 20, Line); Art.BrickWall(p, b.X + 1, b.Y + 21, b.Width - 2, b.Height - 22, C(0xC07A5C)); Roof(p, b.X - 5, b.Y, b.Width + 10, 26, C(0x4F8F7A), 8); Win(p, b.X + 12, b.Bottom - 46, 32, 25); Win(p, b.X + 86, b.Bottom - 46, 32, 25); Awning(p, b.X + 6, b.Bottom - 62, 118, C(0xE4574F), C(0xFFFBEA)); Door(p, b.X + 65, b.Bottom, 20, 34, C(0x4F8F7A));
            p.Oval(b.X + 65, b.Y + 42, 13, 12, Line); p.Oval(b.X + 65, b.Y + 42, 12, 11, C(0xFFF3DC)); p.Soft(b.X + 58, b.Y + 39, 12, 9, C(0xB0683C), Line); p.Rect(b.X + 70, b.Y + 41, 3, 4, Line); p.Rect(b.X + 61, b.Y + 34, 1, 3, C(0xB9AEB8)); p.Rect(b.X + 65, b.Y + 33, 1, 4, C(0xB9AEB8));
            foreach (int x in new[] { b.X + 16, b.X + 108 }) { p.OvalA(x + 1, b.Bottom + 13, 13, 4, Line, 0.25f); p.Rect(x, b.Bottom + 2, 2, 11, Line); p.Oval(x, b.Bottom + 1, 10, 4, Line); p.Oval(x, b.Bottom, 9, 3, C(0xFFF3DC)); p.Rect(x - 2, b.Bottom - 3, 4, 3, C(0xDB554F)); }
        }

        static void Tower(Pix p, Rectangle b, int place, string company)
        {
            Shadow(p, b); int c = C(0x4A6E94); p.Rect(b.X, b.Y, b.Width, b.Height, Line); for (int x = 1; x < b.Width - 1; x++) p.Rect(b.X + x, b.Y, 1, b.Height - 1, Pix.Mix(Pix.Light(c, 0.2f), Pix.Dark(c, 0.3f), x / (float)b.Width));
            for (int f = 0; f < 8; f++) { int y = b.Y + 34 + f * 20; p.Rect(b.X + 1, y + 15, b.Width - 2, 3, C(0xD5DCE8)); p.Rect(b.X + 1, y + 17, b.Width - 2, 1, C(0x8A94AC)); for (int i = 0; i < 8; i++) { int x = b.X + 7 + i * 19; p.Rect(x, y, 14, 14, C(0x2C4668)); for (int j = 0; j < 12; j++) p.Rect(x + 1, y + 1 + j, 12, 1, Pix.Mix(C(0x9AD4EE), C(0x5B93BE), j / 12f)); p.Line(x + 3, y + 9, x + 9, y + 3, C(0xD6F0FA)); Glow.Add(new Rectangle(x + 1, y + 1, 12, 12)); } }
            string s = place == 1 ? company : "FREE FLOOR"; Sign(p, s.Length > 11 ? s.Substring(0, 11) : s, b.X + 80, b.Y + 6, place == 1 ? C(0x3B3560) : C(0xC9524E), C(0xFFE08A));
            p.Rect(b.X + 1, b.Bottom - 52, b.Width - 2, 51, C(0xC9BECC)); p.Rect(b.X + 1, b.Bottom - 52, b.Width - 2, 2, C(0xF1E8E4)); foreach (int x in new[] { b.X + 10, b.X + 108 }) { p.Rect(x, b.Bottom - 42, 42, 40, Line); p.Rect(x + 1, b.Bottom - 41, 40, 38, C(0x8CC8E4)); for (int i = 0; i < 26; i++) p.Dot(x + 6 + i, b.Bottom - 12 - i, C(0xE4F5FA)); p.Rect(x + 20, b.Bottom - 41, 2, 38, Line); }
            Door(p, b.X + 80, b.Bottom, 30, 38, C(0x3B3560)); p.Rect(b.X + 80, b.Bottom - 38, 1, 38, C(0xFFF3DC)); Pot(p, b.X + 57, b.Bottom + 5); Pot(p, b.X + 103, b.Bottom + 5);
        }

        static void Bank(Pix p, Rectangle b)
        {
            Shadow(p, b); int c = C(0xE9E0D2); p.Rect(b.X, b.Y + 30, b.Width, b.Height - 30, Line); p.Rect(b.X + 1, b.Y + 31, b.Width - 2, b.Height - 32, Pix.Dark(c, 0.12f)); for (int j = 0; j < 30; j++) { int w = 6 + j * 2 + j / 6; p.Rect(b.X + 65 - w - 1, b.Y + j, w * 2 + 2, 1, Line); p.Rect(b.X + 65 - w, b.Y + j, w * 2, 1, j > 24 ? C(0xFFFBEA) : c); }
            p.Oval(b.X + 65, b.Y + 18, 9, 8, Line); p.Oval(b.X + 65, b.Y + 18, 8, 7, C(0xFFCB47)); p.TextC("$", b.X + 66, b.Y + 15, C(0x8F5A20)); p.Rect(b.X - 3, b.Y + 30, b.Width + 6, 18, Line); p.Rect(b.X - 2, b.Y + 31, b.Width + 4, 16, c); p.Text("BANK", b.X + 65 - Pix.Width("BANK"), b.Y + 32, C(0x7A5A3A), 2);
            Win(p, b.X + 25, b.Bottom - 66, 14, 34); Win(p, b.X + 91, b.Bottom - 66, 14, 34); foreach (int x in new[] { 5, 44, 76, 115 }) { p.Rect(b.X + x, b.Y + 48, 10, b.Height - 50, Line); p.Rect(b.X + x + 1, b.Y + 48, 8, b.Height - 51, C(0xFFFBEA)); p.Rect(b.X + x + 6, b.Y + 48, 3, b.Height - 51, C(0xD6CBBB)); p.Rect(b.X + x - 1, b.Y + 48, 12, 4, C(0xFFFBEA)); p.Rect(b.X + x - 1, b.Bottom - 7, 12, 5, C(0xFFFBEA)); }
            Door(p, b.X + 65, b.Bottom, 20, 36, C(0x5E7F5A));
        }

        static void Hall(Pix p, Rectangle b)
        {
            Shadow(p, b); p.Rect(b.X, b.Y + 50, b.Width, b.Height - 50, Line); Art.BrickWall(p, b.X + 1, b.Y + 51, b.Width - 2, b.Height - 52, C(0xA9604F)); Roof(p, b.X - 6, b.Y + 22, b.Width + 12, 34, C(0x54708F), 16); int m = b.X + 90; p.Rect(m - 19, b.Y - 28, 38, 82, Line); Art.BrickWall(p, m - 18, b.Y - 27, 36, 80, C(0xB86C58)); for (int j = 0; j < 22; j++) p.Rect(m - j, b.Y - 50 + j, j * 2 + 1, 1, j == 21 ? Line : C(0x54708F)); p.Oval(m, b.Y - 8, 12, 12, Line); p.Oval(m, b.Y - 8, 11, 11, C(0xFFFBEA)); p.Rect(m, b.Y - 15, 1, 8, Line); p.Rect(m, b.Y - 8, 6, 1, Line);
            for (int i = 0; i < 5; i++) if (i != 2) { Win(p, b.X + 16 + i * 34, b.Y + 74, 12, 22); Win(p, b.X + 16 + i * 34, b.Bottom - 46, 12, 24); } Sign(p, "TOWN HALL", m, b.Y + 64, C(0xF1E8D8), C(0x5A3A3A)); Door(p, m, b.Bottom, 28, 40, C(0x7A4530)); p.Rect(m, b.Bottom - 40, 1, 40, Line);
            int fx = b.Right - 6; p.Rect(fx, b.Y - 6, 2, 40, Line); for (int i = 0; i < 22; i++) p.Rect(fx + 2 + i, b.Y - 5 + (int)(2 * Math.Sin(i * 0.5)), 1, 12, i / 5 % 2 == 0 ? C(0xF4B53C) : C(0x3F82D6));
        }

        static void House(Pix p, Rectangle b, int wall, int roof, int k)
        {
            Shadow(p, b); Boards(p, b.X, b.Y + 54, b.Width, b.Height - 54, wall); Roof(p, b.X - 6, b.Y, b.Width + 12, 56, roof, 20); p.Rect(b.X + 14 + k % 2 * 66, b.Y - 10, 12, 28, Line); Art.BrickWall(p, b.X + 15 + k % 2 * 66, b.Y - 9, 10, 26, C(0xB8604E)); Win(p, b.X + 12, b.Bottom - 54, 20, 18); Win(p, b.X + 78, b.Bottom - 54, 20, 18); Door(p, b.X + 55, b.Bottom, 18, 32, roof);
            if (k % 2 == 0) { p.Rect(b.X + 64, b.Y + 16, 34, 18, Line); for (int i = 0; i < 4; i++) p.Rect(b.X + 65 + i * 8, b.Y + 17, 7, 16, C(0x2F4A7F)); p.Rect(b.X + 65, b.Y + 24, 31, 1, C(0x8CB4E0)); } else Win(p, b.X + 48, b.Y + 22, 14, 14); // solar panels
            Pot(p, b.X + 34, b.Bottom + 4); Pot(p, b.X + 78, b.Bottom + 4);
        }

        static void Truck(Pix p, Rectangle b)
        {
            p.OvalA(b.X + 42, b.Bottom, 46, 6, Line, 0.3f); p.Soft(b.X, b.Y - 18, 62, 48, C(0xFFCB47), Line); p.Soft(b.X + 58, b.Y - 4, 24, 34, C(0xF0805A), Line); p.Rect(b.X + 66, b.Y, 13, 12, Line); p.Rect(b.X + 67, b.Y + 1, 12, 10, C(0xBFE3EE)); p.Rect(b.X + 8, b.Y - 6, 44, 18, Line); p.Rect(b.X + 9, b.Y - 5, 42, 16, C(0x5A3A48)); p.Rect(b.X + 16, b.Y + 1, 10, 10, C(0xEFBB8C)); p.Rect(b.X + 15, b.Y - 2, 12, 4, C(0xFFFFFF)); p.Dot(b.X + 18, b.Y + 5, Line); p.Dot(b.X + 23, b.Y + 5, Line); for (int i = 0; i < 3; i++) { p.Oval(b.X + 34 + i * 6, b.Y + 9, 3, 3, C(0xF4DDA4)); p.Rect(b.X + 32 + i * 6, b.Y + 6, 4, 2, C(0x5FA05C)); } Awning(p, b.X + 6, b.Y - 14, 48, C(0x4FA85A), C(0xFFFBEA)); p.Text("TACOS", b.X + 12, b.Y + 17, C(0xB03A3A));
            foreach (int x in new[] { 14, 68 }) { p.Oval(b.X + x, b.Bottom - 3, 7, 7, Line); p.Oval(b.X + x, b.Bottom - 3, 3, 3, C(0xB9B2C8)); } Glow.Add(new Rectangle(b.X + 9, b.Y - 1, 42, 11));
        }

        // ---------------------------------------------------- things that sort

        static readonly Dictionary<int, Pix> made = new Dictionary<int, Pix>();
        static Pix Once(int key, int w, int h, Action<Pix> draw) { Pix p; if (!made.TryGetValue(key, out p)) { p = new Pix(w, h); draw(p); made[key] = p; } return p; }

        public static void Tree(Pix p, Point t, int i) { int k = i % 5; p.OvalA(t.X + 3, t.Y, 16, 5, Line, 0.28f); p.Blit(Once(k, 64, 80, q => Art.Tree(q, 32, 74, 40 + k * 7, 0.95f + k * 0.06f)), t.X - 32, t.Y - 74); }
        public static void Palm(Pix p, Point t, float clock)
        {
            p.OvalA(t.X + 4, t.Y, 14, 4, Line, 0.25f); int sway = (int)Math.Round(Math.Sin(clock * 0.9 + t.X) * 1.4); for (int j = 0; j < 42; j++) { int x = t.X + (int)(5 * Math.Sin(j * 0.045)) + (j > 24 ? sway : 0); p.Rect(x - 3, t.Y - j, 7, 1, Line); p.Rect(x - 2, t.Y - j, 5, 1, j % 5 == 0 ? C(0x8F5A36) : C(0xC48B52)); } int hx = t.X + 5 + sway, hy = t.Y - 43;
            for (int k = 0; k < 7; k++) { double a = -0.35 + k * 0.62; for (int s = 0; s < 24; s++) { double u = s / 24.0; int x = hx + (int)(Math.Cos(a) * s * 1.05), y = hy - (int)(Math.Sin(a) * s * 0.7) + (int)(u * u * 13); int h = 2 + (int)(4 * Math.Sin(u * 3)); p.Rect(x, y - 1, 2, h + 2, Line); } for (int s = 0; s < 23; s++) { double u = s / 24.0; int x = hx + (int)(Math.Cos(a) * s * 1.05), y = hy - (int)(Math.Sin(a) * s * 0.7) + (int)(u * u * 13); int h = 2 + (int)(4 * Math.Sin(u * 3)); p.Rect(x, y, 1, h, s % 3 == 0 ? C(0x2A8276) : C(0x5FB358)); p.Dot(x, y, C(0xA6D66A)); } } p.Oval(hx - 3, hy + 4, 3, 3, C(0x7A4A2B)); p.Oval(hx + 4, hy + 5, 3, 3, C(0x8F5A36));
        }
        public static void Lamp(Pix p, int x, int y, bool on) { p.OvalA(x + 1, y, 6, 2, Line, 0.3f); p.Rect(x - 2, y - 44, 4, 44, Line); p.Rect(x - 1, y - 44, 2, 43, C(0x5D5468)); p.Rect(x - 3, y - 4, 6, 4, Line); p.Soft(x - 6, y - 56, 12, 13, on ? C(0xFFF0B0) : C(0xE6E1EC), Line); p.Rect(x - 7, y - 57, 14, 3, Line); }
        public static void Bench(Pix p, int x, int y) { p.RectA(x - 17, y - 2, 36, 4, Line, 0.25f); p.Rect(x - 17, y - 19, 34, 9, Line); p.Rect(x - 16, y - 18, 32, 3, C(0xC98B4E)); p.Rect(x - 16, y - 14, 32, 3, C(0xB87A42)); p.Rect(x - 18, y - 9, 36, 6, Line); p.Rect(x - 17, y - 8, 34, 4, C(0xD9A062)); foreach (int k in new[] { -14, 11 }) p.Rect(x + k, y - 4, 3, 5, Line); }

        public static void Car(Pix p, Car a)
        {
            int x = (int)a.X, y = a.Y, d = a.Speed > 0 ? 1 : -1, c = C(new[] { 0xE4574F, 0xF4F0F6, 0x3F82D6, 0x5EB3B0, 0xF4B53C, 0x4E4A64 }[a.Color]); int half = a.Kind == 1 ? 40 : 24, top = a.Kind == 1 ? 32 : a.Kind == 2 ? 28 : 22;
            p.RectA(x - half - 1, y - 2, half * 2 + 3, 5, Line, 0.35f);
            if (a.Kind == 1) { p.Soft(x - 40, y - 32, 80, 30, C(0x4FA85A), Line); p.Rect(x - 38, y - 12, 76, 3, C(0xFFFBEA)); for (int i = 0; i < 6; i++) { p.Rect(x - 36 + i * 12, y - 28, 10, 11, Line); p.Rect(x - 35 + i * 12, y - 27, 8, 9, C(0xBFE3EE)); } p.Text("ELECTRIC", x - 21, y - 9, C(0xFFFBEA)); }
            else if (a.Kind == 2) { p.Soft(x - (d > 0 ? 24 : 6), y - 28, 30, 26, C(0xF4F0F6), Line); p.Soft(x + (d > 0 ? 4 : -24), y - 19, 20, 17, c, Line); p.Rect(x + (d > 0 ? 13 : -21), y - 17, 8, 7, C(0xBFE3EE)); p.Soft(x - (d > 0 ? 17 : -4), y - 21, 13, 10, C(0xD3A067), Line); p.Rect(x - (d > 0 ? 12 : -9), y - 20, 3, 8, C(0xF1DDB0)); }
            else { p.Soft(x - 15 - d * 2, y - 22, 28, 13, c, Line); p.Rect(x - 13 - d * 2, y - 20, 11, 7, C(0xBFE3EE)); p.Rect(x - d * 2, y - 20, 11, 7, C(0xBFE3EE)); p.Dot(x - 11, y - 18, C(0xFFFFFF)); p.Soft(x - 24, y - 13, 48, 12, c, Line); p.Rect(x - 22, y - 6, 44, 1, Pix.Dark(c, 0.3f)); }
            foreach (int w in new[] { -half + 10, half - 10 }) { p.Oval(x + w, y - 2, 5, 5, Line); p.Oval(x + w, y - 2, 2, 2, C(0xB9B2C8)); } p.Rect(x + d * (half - 2) - (d > 0 ? 1 : 0), y - 10, 2, 4, C(0xFFF6B0)); p.Rect(x - d * (half - 2) - (d > 0 ? 0 : 1), y - 10, 2, 4, C(0xF0605A));
        }

        public static void Scooter(Pix p, int x, int y, int face) { int d = face == 2 ? -1 : 1; if (face < 2) { p.Rect(x - 1, y - 3, 3, 6, Line); p.Rect(x - 6, y - 17, 13, 2, Line); p.Rect(x, y - 16, 1, 14, C(0x5EB3B0)); return; } p.Rect(x - 10, y - 1, 21, 3, Line); p.Rect(x - 9, y - 1, 19, 1, C(0x5EB3B0)); p.Line(x + d * 9, y, x + d * 7, y - 17, Line); p.Line(x + d * 10, y, x + d * 8, y - 17, C(0x5EB3B0)); p.Rect(x + d * 7 - 3, y - 18, 6, 2, Line); p.Oval(x - 9, y + 2, 2, 2, Line); p.Oval(x + 9, y + 2, 2, 2, Line); }
        public static void Bird(Pix p, Bird b, float clock)
        {
            int x = (int)b.X, y = (int)(b.Y - b.Up), c = b.Gull ? C(0xFFFFFF) : C(0x9C97B4), d = b.VX < 0 ? -1 : 1; if (b.Up > 0) { p.OvalA(x, (int)b.Y, 3, 1, Line, 0.25f); int w = (int)(clock * 16) % 2 == 0 ? -3 : 2; p.Rect(x - 2, y - 2, 5, 3, c); p.Line(x - 2, y - 1, x - 6, y - 1 + w, c); p.Line(x + 2, y - 1, x + 6, y - 1 + w, c); p.Dot(x + d * 3, y - 2, C(0xF4B53C)); return; }
            p.RectA(x - 3, y, 7, 1, Line, 0.3f); p.Rect(x - 3, y - 4, 6, 3, c); p.Rect(x + d * 2 - 1, y - 6, 3, 3, b.Gull ? c : C(0x6C8F9C)); p.Dot(x + d * 4, y - 5, C(0xF4B53C)); p.Dot(x + d * 2, y - 6, Line); p.Dot(x - 1, y - 1, C(0xE98B55)); p.Dot(x + 1, y - 1, C(0xE98B55)); if (b.Gull) p.Rect(x - d * 3, y - 4, 2, 1, C(0x8E8AA6));
        }
    }

    public partial class Game
    {
        Pix town; string townKey = "";

        Pix DrawTown(Pix p)
        {
            if (InShop) { DrawInside(p); return DrawTownTop(p); }
            MakeTown();
            int cx = (int)Math.Round(CamX), cy = (int)Math.Round(CamY); p.OX = -cx; p.OY = -cy; p.Blit(town, 0, 0);
            Func<float, float, float, bool> seen = (x, y, m) => x > cx - m && x < cx + ViewW + m && y > cy - 10 && y < cy + ViewH + m;
            // Water that moves
            if (cy + ViewH > 880) for (int i = 0; i < 70; i++) { int x = cx + (i * 71 + (int)(Clock * (4 + i % 3))) % ViewW, y = 900 + i * 37 % 96; p.RectA(x, y, 6 + i % 7, 1, White, 0.35f + 0.25f * (float)Math.Sin(Clock * 2 + i)); }
            if (cy + ViewH > 880) for (int x = cx; x < cx + ViewW; x++) { int y = (int)(888 + 5 * Math.Sin(x * 0.02) + 3 * Math.Sin(x * 0.053) + 4 * Math.Sin(Clock * 0.9)); if (x > Pier.Left && x < Pier.Right) continue; p.RectA(x, y, 1, 3, White, 0.8f); p.RectA(x, y + 9, 1, 1, White, 0.45f); }
            if (seen(240, 560, 150)) for (int i = 0; i < 14; i++) p.RectA(150 + i * 47 % 170, 500 + i * 23 % 58, 8, 1, White, 0.3f + 0.3f * (float)Math.Sin(Clock * 1.6 + i * 2));
            if (seen(550, 500, 60)) for (int i = 0; i < 26; i++) { float u = (Clock * 1.3f + i / 26f) % 1; int d = i % 2 == 0 ? 1 : -1; p.Rect(550 + (int)(d * u * (8 + i % 5 * 3)), 462 - (int)(18 * Math.Sin(u * 2.6)) + (int)(u * u * 26), 1, 2, i % 3 == 0 ? White : Pix.C(0xA9E2F6)); }

            var list = new List<KeyValuePair<float, Action>>(); Action<float, Action> add = (y, a) => list.Add(new KeyValuePair<float, Action>(y, a));
            for (int i = 0; i < Trees.Length; i++) { int k = i; if (seen(Trees[i].X, Trees[i].Y, 90)) add(Trees[i].Y, () => TownArt.Tree(p, Trees[k], k)); }
            foreach (var t in Palms) { var q = t; if (seen(t.X, t.Y, 70)) add(t.Y, () => TownArt.Palm(p, q, Clock)); }
            foreach (int x in LampX) foreach (int y in new[] { 284, 386, 644, 746 }) { int a = x, b = y; if (seen(x, y, 60)) add(y, () => TownArt.Lamp(p, a, b, Night > 0.3f)); }
            foreach (var q in Places) { var b = q; if (q.Id == "bench" && seen(q.X, q.Y, 40)) add(q.Y - 6, () => TownArt.Bench(p, b.X, b.Y - 6)); }
            AddProjects(add, p, seen);
            foreach (var c in Cars) { var q = c; if (seen(c.X, c.Y, 90)) add(c.Y, () => TownArt.Car(p, q)); }
            foreach (var b in Birds) { var q = b; if (seen(b.X, b.Y, 50)) add(b.Up > 0 ? 9999 : b.Y, () => TownArt.Bird(p, q, Clock)); }
            foreach (var w in Walkers) { var q = w; if (seen(w.X, w.Y, 40)) add(w.Y, () => { if (q.Scooter) TownArt.Scooter(p, (int)q.X, (int)q.Y, q.Face); DrawPerson(p, q.Id, q.Look, q.X, q.Y - (q.Scooter ? 2 : 0), q.Face, q.Scooter ? 0 : q.Walk, false); }); }
            add(PY, () => { bool ride = Scooter && Walk > 0; if (ride) TownArt.Scooter(p, (int)PX, (int)PY, Face); DrawPerson(p, 0, Faces.Player, PX, PY - (ride ? 2 : 0), Face, ride ? 0 : Walk, false); });
            list.Sort((a, b) => a.Key.CompareTo(b.Key)); foreach (var i in list) i.Value();
            foreach (var s in Sparks) if (!s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color);
            DrawTownLight(p);

            DrawAfterDark(p, seen);
            // Ideas glow, day and night
            var spots = IdeaSpots(); for (int i = 0; i < spots.Count; i++) if (!Found.Contains(i) && seen(spots[i].X, spots[i].Y, 30)) { int x = (int)spots[i].X, y = (int)spots[i].Y - 14 + (int)(3 * Math.Sin(Clock * 3 + i)); p.OvalA(x, y, 13, 13, Gold, 0.16f); p.OvalA(x, y, 9, 9, Gold, 0.22f); p.Oval(x, y - 1, 5, 5, Ink); p.Rect(x - 2, y + 3, 5, 5, Ink); p.Oval(x, y - 1, 4, 4, Pix.C(0xFFE05A)); p.Rect(x - 2, y - 3, 2, 2, White); p.Rect(x - 1, y + 4, 3, 1, Pix.C(0xB9B2C8)); p.Rect(x - 1, y + 6, 3, 1, Pix.C(0xB9B2C8)); p.OvalA(x, (int)spots[i].Y, 4, 1.5f, Ink, 0.3f); }
            DrawTownPointer(p); DrawPops(p); if (TalkTime > 0 && talkWalker != null) DrawTalkCard(p, talkWalker.Look, talkWalker.Name, Town.People[Walkers.IndexOf(talkWalker)].Job, talkText, talkNote, Friends[Walkers.IndexOf(talkWalker)], talkWalker.X, talkWalker.Y);
            return DrawTownTop(p);
        }

        // What goes over the town and the shop alike
        Pix DrawTownTop(Pix p)
        {
            p.OX = p.OY = 0; DrawHud(p);
            if (Fade > 0) p.RectA(0, 0, ViewW, ViewH, Pix.C(0x1B1430), Math.Min(1, Fade)); if (BannerTime > 0 && Menu == null && Screen == Screen.Play) DrawBanner(p); DrawOverlays(p); if (Menu != null) DrawMenu(p);
            foreach (var s in Sparks) if (s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color);
            return p;
        }

        void DrawTownLight(Pix p)
        {
            float n = Night, s = Sunset; if (n <= 0 && s <= 0) return;
            Array.Clear(light, 0, light.Length);
            if (n > 0.05f)
            {
                foreach (int x in LampX) foreach (int y in new[] { 284, 386, 644, 746 }) if (x > CamX - 80 && x < CamX + ViewW + 80 && y > CamY - 70 && y < CamY + ViewH + 80) Lamp(x, y - 22, 74, 0.85f);
                foreach (var q in Places) if (q.Id != "bench" && q.X > CamX - 60 && q.X < CamX + ViewW + 60) Lamp(q.X, q.Y - 8, 52, 0.6f);
                foreach (var c in Cars) if (c.X > CamX - 110 && c.X < CamX + ViewW + 110) Lamp(c.X + Math.Sign(c.Speed) * 48, c.Y - 5, 40, 0.8f);
                float beam = Clock * 0.8f; Lamp(1362 + (float)Math.Cos(beam) * 60, 775, 80, 0.6f); Lamp(550, 480, 50, 0.4f); if (Built(Growth.Market)) for (int i = -1; i < 2; i++) Lamp(Growth.MarketAt.X + i * 50, Growth.MarketAt.Y - 24, 66, 0.8f); if (Built(Growth.Buses)) foreach (var q in Growth.Stops) Lamp(q.X + 14, q.Y - 30, 40, 0.5f); if (Built(Growth.Lights) && Hour >= 20) Lamp(240, 500, 120, 0.35f);
            }
            for (int i = 0; i < p.P.Length; i++)
            {
                int c = p.P[i]; float l = Math.Min(1, light[i]), r = 1 - 0.66f * n + 0.06f * s, g = 1 - 0.6f * n - 0.13f * s, b = 1 - 0.34f * n - 0.24f * s; r += (1.08f - r) * l; g += (1 - g) * l; b += (0.84f - b) * l;
                p.P[i] = Pix.C(Math.Min(255, (int)(((c >> 16) & 255) * r)) << 16 | Math.Min(255, (int)(((c >> 8) & 255) * g)) << 8 | Math.Min(255, (int)((c & 255) * b)));
            }
            // Windows light up one after another
            if (n > 0.3f) for (int i = 0; i < TownArt.Glow.Count; i++) { var w = TownArt.Glow[i]; if (w.Right < CamX || w.X > CamX + ViewW || w.Bottom < CamY || w.Y > CamY + ViewH || (i * 7919 >> 3) % 10 > n * 8) continue; p.RectA(w.X, w.Y, w.Width, w.Height, Pix.C(i % 4 == 0 ? 0xFFE9A8 : 0xFFD27A), 0.78f); }
        }

        void DrawTownPointer(Pix p)
        {
            if (Menu != null || Hour < 20) return; var d = Array.Find(Places, q => q.Id == HomeDoor); int x = d.X, y = d.Y - 62 + (int)(Math.Sin(Clock * 5) * 2.5);
            for (int i = 0; i < 7; i++) p.Rect(x - 7 + i, y + i, 15 - i * 2, 1, Art.Line); for (int i = 0; i < 5; i++) p.Rect(x - 5 + i, y + 1 + i, 11 - i * 2, 1, Gold);
        }
    }
}
