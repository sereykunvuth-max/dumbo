// Inside the town hall: the model of the town, a poster for every project, the stage for tech night, and Marguerite at the counter. Rooms.cs does the rest.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static class Hall
    {
        public static readonly Rectangle Floor = new Rectangle(24, 106, 432, 128), Counter = new Rectangle(36, 130, 104, 22);
        public const int Projects = 5, PosterX = 317, PosterStep = 28;

        public static readonly Display[] Displays = {
            new Display { Id = "model", X = 240, Y = 196, W = 130, H = 30 }, new Display { Id = "stage", X = 224, Y = 130, W = 108, H = 20 }, new Display { Id = "table", X = 390, Y = 196, W = 70, H = 16 }, new Display { Id = "bench", X = 78, Y = 212, W = 66, H = 12 },
            new Display { Id = "plan0", X = PosterX, Y = 108, W = 26 }, new Display { Id = "plan1", X = PosterX + PosterStep, Y = 108, W = 26 }, new Display { Id = "plan2", X = PosterX + PosterStep * 2, Y = 108, W = 26 }, new Display { Id = "plan3", X = PosterX + PosterStep * 3, Y = 108, W = 26 }, new Display { Id = "plan4", X = PosterX + PosterStep * 4, Y = 108, W = 26 } };
        public static int PlanOf(Display d) { return d.Id.StartsWith("plan") ? d.Id[4] - '0' : -1; }

        public static readonly Look Marguerite = new Look { Skin = 0xFBDDC2, Hair = 0xE9E4F2, Do = Do.Bob, Shirt = 0xC9524E, Pants = 0x2F3F73, Wide = 14, Tall = 14.5f, Jaw = 2.6f, Taper = 0.08f, Iris = 0x4F8FD0, EyeTall = 3.5f, Brow = 1.4f, BrowLift = 1, OneBrow = 2, Nose = 4, Mouth = 2, Lips = 0xB02A48, Glasses = 1, Wrinkles = true, Studs = true, Back = 0x54708F };
        public static readonly string[] Lines = {
            "Take a number. You're number one. You're also the only one. Still, take a number.",
            "I have stamped forty thousand forms. I've read two. One was very good.",
            "Don't touch the little tower on the model. The glue has been drying since spring.",
            "We had a vote on the new coffee machine. It's in its third round.",
            "The mayor is in a meeting. The mayor has been in that meeting since March.",
            "Yes, there's a form for that. No, it isn't this one. It never is.",
            "Tech night is lovely. Young people, big ideas, and nobody asks about parking.",
            "I put a tiny you on the model once. Someone moved it into the lake. I'm investigating." };
        public static readonly string[] Flyers = { "\"Lost: one duck. Answers to Gerald.\"", "\"Choir seeks tenor. Or anyone.\"", "\"Bench moved again. No comment.\"", "\"Knitting club: now with Wi-Fi.\"" };

        // Where people stand on tech night, and on other days: x, y, which way they look
        public static readonly int[] Crowd = { 176, 156, 0, 216, 156, 0, 256, 156, 0, 296, 156, 0, 342, 180, 3, 436, 176, 2, 392, 217, 0 };
        public static readonly int[] Visitors = { 150, 188, 3, 336, 152, 0, 424, 152, 0, 392, 217, 0 };
    }

    public static class HallArt
    {
        static int C(int rgb) { return Pix.C(rgb); }
        static readonly int[] Accents = { 0x7BE08A, 0x5CE1E6, 0xFF9A5C, 0xFFCB47, 0xC58BFF };

        public static Pix Room()
        {
            var p = new Pix(480, 270); var r = new Random(4); var f = Hall.Floor; int line = Art.Line;
            p.Clear(C(0x1F2440)); for (int y = 6; y < 40; y += 9) p.Rect(0, y, 480, 1, C(0x292F52));
            p.Rect(f.Left - 6, 36, f.Width + 12, 204, line);

            // Brick above, slate panels below, and white columns
            Art.BrickWall(p, f.Left, 40, f.Width, 54, C(0xA9604F)); p.Rect(f.Left, 40, f.Width, 3, C(0x34496A)); RoomArt.Led(p, f.Left, 43, f.Width);
            p.Rect(f.Left, 90, f.Width, 16, C(0x3F5674)); p.Rect(f.Left, 90, f.Width, 2, C(0xF1E8D8)); for (int x = f.Left + 3; x < f.Right; x += 18) p.Frame(x, 95, 15, 9, C(0x54708F)); p.Rect(f.Left, 105, f.Width, 1, line);
            foreach (int x in new[] { 24, 147, 290, 446 }) Column(p, x);
            p.Soft(302, 48, 142, 42, C(0x232B50), line); p.Frame(304, 50, 138, 38, C(0x46618C)); // the glass wall behind the posters

            // Pale stone floor with a slate border and the town colours leading in
            for (int y = f.Top, k = 0; y < f.Bottom; y += 16, k++) for (int x = f.Left; x < f.Right; x += 24)
                {
                    int c = (k + (x - f.Left) / 24) % 2 == 0 ? C(0xDCD6DA) : C(0xCBC7D4), h = Math.Min(16, f.Bottom - y); if (r.Next(4) == 0) c = Pix.Light(c, 0.2f);
                    p.Rect(x, y, 24, h, c); p.Rect(x, y, 24, 1, Pix.Light(c, 0.3f)); p.Rect(x + 23, y, 1, h, C(0xB1ACBF)); if (h == 16) p.Rect(x, y + 15, 24, 1, C(0xB1ACBF)); if (r.Next(3) == 0) p.Line(x + 4 + r.Next(8), y + 4, x + 12 + r.Next(6), y + 4 + r.Next(7), Pix.Dark(c, 0.1f));
                }
            p.RectA(f.Left, f.Top, f.Width, 5, line, 0.28f); p.RectA(f.Left, f.Top, 4, f.Height, line, 0.16f);
            RoomArt.Mat(p, 160, 160, 160, 44, C(0x35496E)); RoomArt.Mat(p, 344, 182, 92, 24, C(0x7A3F4A));
            p.Soft(210, 205, 60, 16, C(0x35496E), line); p.Frame(212, 207, 56, 12, C(0xF1E8D8)); p.TextC("TOWN HALL", 240, 209, C(0xFFE9C2));
            RoomArt.FrontWall(p, 240, C(0x6F8DB0), C(0x7E4438), C(0x65342C), C(0xF1E8D8));
            return p;
        }

        static void Column(Pix p, int x)
        {
            p.Rect(x, 47, 10, 59, Art.Line); p.Rect(x + 1, 47, 8, 58, C(0xF1E8D8)); p.Rect(x + 1, 47, 2, 58, C(0xFFFBEA)); p.Rect(x + 4, 53, 1, 46, C(0xCFC3BC)); p.Rect(x + 7, 47, 2, 58, C(0xB9ACB0));
            foreach (int y in new[] { 47, 100 }) { p.Rect(x - 2, y, 14, 6, Art.Line); p.Rect(x - 1, y + 1, 12, 4, C(0xFFFBEA)); p.Rect(x - 1, y + 4, 12, 1, C(0xB9ACB0)); }
        }

        // The town's own crest: a light bulb rising over two waves
        public static void Crest(Pix p, int cx, int y)
        {
            for (int j = 0; j < 27; j++) { int w = j < 14 ? 11 : 11 - (j - 14) * (j - 14) / 15; p.Rect(cx - w - 1, y + j, w * 2 + 3, 1, Art.Line); if (j > 0 && j < 26) p.Rect(cx - w, y + j, w * 2 + 1, 1, j < 14 ? C(0x2E4E8F) : C(0x2A9FA8)); }
            p.Rect(cx - 11, y + 1, 23, 1, C(0xFFCB47)); p.Oval(cx, y + 7, 4, 4, C(0xFFE05A)); p.Dot(cx - 1, y + 5, C(0xFFFFFF)); p.Rect(cx - 1, y + 11, 3, 2, C(0xF1E8D8));
            for (int i = -8; i <= 8; i++) { p.Dot(cx + i, y + 16 + (int)Math.Round(Math.Sin(i * 0.9)), C(0xFFFFFF)); if (Math.Abs(i) < 6) p.Dot(cx + i, y + 20 + (int)Math.Round(Math.Sin(i * 0.9 + 1)), C(0xBDF2F0)); }
        }

        static void Window(Pix p, int x, int w, float night, float sunset) // tall, with a round top
        {
            int top = Pix.Mix(Pix.Mix(C(0x6FC3F0), C(0x8A5FB0), sunset), C(0x1B2150), night), low = Pix.Mix(Pix.Mix(C(0xC8EEF8), C(0xFFAE6B), sunset), C(0x3C4A86), night);
            for (int j = -2; j < 39; j++) { int cut = j < 0 ? 5 - j : j < 5 ? 5 - j : 0; if (cut > w / 2) continue; p.Rect(x - 2 + cut, 50 + j, w + 4 - cut * 2, 1, j < 0 ? Art.Line : C(0xF1E8D8)); if (j >= 1 && j < 37) p.Rect(x + cut, 50 + j, w - cut * 2, 1, Pix.Mix(top, low, j / 37f)); p.Dot(x - 3 + cut, 50 + j, Art.Line); p.Dot(x + w + 2 - cut, 50 + j, Art.Line); }
            p.Rect(x + w / 2, 51, 1, 37, C(0xF1E8D8)); p.Rect(x, 66, w, 1, C(0xF1E8D8)); p.Rect(x - 4, 88, w + 8, 3, Art.Line); p.Rect(x - 3, 88, w + 6, 2, C(0xFFFBEA));
            if (night > 0.5f) for (int k = 0; k < 4; k++) p.Dot(x + 2 + k * 13 % (w - 4), 55 + k * 7, C(0xFFFBEA)); else p.Line(x + 3, 80, x + 9, 74, C(0xFFFFFF));
        }

        public static void Wall(Pix p, float clock, float night, float sunset, bool tech, string company)
        {
            Window(p, 44, 20, night, sunset); Window(p, 116, 20, night, sunset); Crest(p, 90, 52); Window(p, 166, 22, night, sunset); Window(p, 260, 22, night, sunset);
            if (!tech)
            {
                // The flag of the town, hanging between the windows
                p.Rect(203, 49, 42, 3, Art.Line); p.Rect(204, 50, 40, 1, C(0xFFCB47)); int sway = (int)Math.Round(Math.Sin(clock * 0.8));
                for (int j = 0; j < 38; j++) { int a = 206 + (j > 20 ? sway : 0); p.Rect(a, 52 + j, 36, 1, Art.Line); if (j < 37) { p.Rect(a + 1, 52 + j, 11, 1, C(0x2E4E8F)); p.Rect(a + 12, 52 + j, 12, 1, C(0xF1E8D8)); p.Rect(a + 24, 52 + j, 11, 1, C(0x2A9FA8)); } }
                p.Oval(224, 69, 7, 7, C(0xFFCB47)); p.Oval(224, 68, 3, 3, C(0xFFFBEA)); p.Rect(223, 71, 3, 3, C(0xFFFBEA)); return;
            }
            // The big screen comes down over the windows
            p.RectA(158, 44, 132, 52, C(0x9D7BFF), 0.25f); p.Rect(161, 45, 126, 48, Art.Line); p.Rect(163, 47, 122, 44, C(0x141833)); p.Frame(163, 47, 122, 44, Pix.Mix(C(0x5CE1E6), C(0xFF7AB8), (float)(0.5 + 0.5 * Math.Sin(clock * 2))));
            p.Text("TECH NIGHT", 224 - Pix.Width("TECH NIGHT"), 52, C(0x9FF3F5), 2); string by = company.Length > 14 ? company.Substring(0, 14) : company; p.TextC((int)(clock / 3) % 2 == 0 ? "Free pizza!" : "Hello, " + by + "!", 224, 71, C(0xFFCB47));
            for (int i = 0; i < 22; i++) { int h = 1 + (int)(5 * Math.Abs(Math.Sin(clock * 3 + i * 0.8))); p.Rect(170 + i * 5, 88 - h, 3, h, Pix.Mix(C(0x5CE1E6), C(0xFF7AB8), i / 22f)); }
        }

        public static void Counter(Pix p, float clock)
        {
            var b = Hall.Counter; int x = b.X, y = b.Y - 4; p.RectA(x + 1, b.Bottom - 1, b.Width + 2, 5, Art.Line, 0.28f);
            p.Soft(x, y, b.Width, b.Height + 4, C(0x54708F), Art.Line); p.Rect(x + 1, y + 1, b.Width - 2, 9, C(0xF1E8D8)); p.Rect(x + 1, y + 1, b.Width - 2, 1, C(0xFFFFFF)); p.Rect(x + 1, y + 9, b.Width - 2, 1, C(0xB9ACB0));
            for (int i = 1; i < b.Width - 1; i++) p.Dot(x + i, y + 11, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 + 0.5 * Math.Sin(i * 0.07 - clock * 1.6)))); for (int i = 0; i < 6; i++) p.Frame(x + 5 + i * 16, y + 14, 13, 9, C(0x3F5674));
            for (int i = 0; i < 6; i++) p.Rect(x + 8 + i % 2, y + 4 - i * 2, 15, 2, i % 2 == 0 ? C(0xFFFFFF) : C(0xCFC9DC)); p.Rect(x + 8, y + 6, 16, 1, Art.Line); // a tall pile of forms
            p.Rect(x + 32, y + 4, 9, 3, C(0x231F3F)); p.Rect(x + 34, y - 1, 5, 4, C(0xC9524E)); p.Rect(x + 35, y - 3, 3, 2, C(0x8F3330)); // the stamp
            p.Soft(x + 78, y - 5, 20, 11, C(0x232B50), Art.Line); p.TextC("001", x + 88, y - 3, C(0xF0605A)); // now serving
        }

        // ------------------------------------------------------- the projects

        // A little picture of each, in its own colour once it is there. 21 x 16
        static void Icon(Pix p, int x, int y, int k, bool lit, float clock)
        {
            Func<int, int> c = rgb => lit ? C(rgb) : Pix.Mix(C(rgb), C(0x3A4570), 0.72f);
            if (k == 0) { p.Rect(x + 1, y + 6, 2, 9, c(0xA96B45)); p.Rect(x + 18, y + 6, 2, 9, c(0xA96B45)); for (int i = 0; i < 15; i++) p.Rect(x + 3 + i, y + 8 + (int)(4 * Math.Sin(i * 0.21)), 1, 2, c(i / 3 % 2 == 0 ? 0xF0605A : 0xFFFBEA)); for (int a = 0; a < 3; a++) if (!lit || (int)(clock * 3) % 4 >= a) { p.Rect(x + 10 - a * 2, y + 4 - a * 2, 1 + a * 4, 1, c(0x5CE1E6)); } }
            if (k == 1) { p.Soft(x, y + 3, 21, 11, c(0x4FBF7A), Art.Line); for (int i = 0; i < 4; i++) p.Rect(x + 2 + i * 4, y + 5, 3, 4, c(0xD6F2FC)); p.Rect(x + 18, y + 9, 2, 2, c(0xFFF0B0)); p.Oval(x + 5, y + 13, 2, 2, Art.Line); p.Oval(x + 15, y + 13, 2, 2, Art.Line); p.Dot(x + 5, y + 13, c(0xF1F2FF)); p.Dot(x + 15, y + 13, c(0xF1F2FF)); }
            if (k == 2) { for (int i = 0; i < 21; i++) p.Dot(x + i, y + 1 + (int)(2 * Math.Sin(i * 0.3)), c(0xB9B2C8)); for (int i = 0; i < 3; i++) { p.Oval(x + 3 + i * 7, y + 5, 2, 2, c(i == 1 ? 0xFFCB47 : 0xFF6F61)); } for (int i = 0; i < 5; i++) p.Rect(x + 1 + i * 4, y + 9, 4, 3, c(i % 2 == 0 ? 0xF0605A : 0xFFFBEA)); p.Rect(x + 2, y + 12, 17, 4, c(0xA96B45)); }
            if (k == 3) { for (int j = 0; j < 5; j++) p.Rect(x + 10 - j * 2, y + 1 + j, 1 + j * 4, 1, c(0xF0605A)); p.Rect(x + 1, y + 6, 19, 10, c(0xF6D06A)); foreach (int i in new[] { 3, 14 }) p.Rect(x + i, y + 8, 4, 4, c(0x6CC7F2)); p.Rect(x + 9, y + 10, 3, 6, c(0x7A4530)); p.Dot(x + 10, y + 4, c(0xFFFFFF)); }
            if (k == 4) { int[] hx = { 10, 6, 14, 3, 17, 4, 16, 7, 13, 10 }, hy = { 5, 2, 2, 5, 5, 9, 9, 12, 12, 15 }; for (int i = 0; i < 10; i++) p.Rect(x + hx[i], y + hy[i] - (lit ? (int)(clock * 2 + i) % 2 : 0), 2, 2, c(new[] { 0xFF7AB8, 0x5CE1E6, 0xFFCB47 }[i % 3])); }
        }

        public static void Poster(Pix p, int cx, int k, float part, bool built, bool near, float clock)
        {
            int x = cx - 13, y = 52, a = C(Accents[k]); p.Soft(x, y, 27, 34, built ? C(0x2C3A72) : C(0x1C2244), near ? C(0x5CE1E6) : built ? a : Art.Line); Icon(p, x + 3, y + 4, k, built, clock);
            p.Rect(x + 3, y + 25, 21, 5, Art.Line); p.Rect(x + 4, y + 26, 19, 3, C(0x39427A)); p.Rect(x + 4, y + 26, (int)(19 * Math.Min(1, part)), 3, built ? C(0x7BE08A) : C(0xFFCB47));
            if (built) { p.Oval(x + 23, y + 2, 5, 5, Art.Line); p.Oval(x + 23, y + 2, 4, 4, C(0x7BE08A)); p.Line(x + 21, y + 2, x + 22, y + 4, Art.Line); p.Line(x + 22, y + 4, x + 25, y, Art.Line); }
        }

        // ------------------------------------------------- the model of the town

        static void Tiny(Pix p, int x, int y, int w, int h, int wall, int roof) { p.Rect(x - 1, y - h - 1, w + 2, h + 2, Art.Line); p.Rect(x, y - h, w, h, C(wall)); p.Rect(x, y - h, w, 2, C(roof)); for (int j = y - h + 3; j < y - 1; j += 3) for (int i = x + 1; i < x + w - 1; i += 2) p.Dot(i, j, C(0xFFF0B0)); }
        static void Tree(Pix p, int x, int y) { p.Dot(x, y, C(0x7A4530)); p.Oval(x, y - 2, 1, 1, C(0x2A8276)); p.Dot(x, y - 3, C(0x6CCB9A)); }

        // part: how much of each project is paid, 1 when it stands there. Building sites grow bit by bit.
        public static void Model(Pix p, float[] part, float clock)
        {
            const int x = 176, y = 161; p.RectA(x + 1, 195, 131, 5, Art.Line, 0.28f); foreach (int leg in new[] { x + 4, x + 118 }) { p.Rect(leg, 188, 7, 10, Art.Line); p.Rect(leg + 1, 188, 5, 9, C(0xF1E8D8)); }
            p.Soft(x - 1, y - 1, 130, 34, C(0xF1E8D8), Art.Line); p.Rect(x, y + 28, 128, 3, C(0x54708F)); for (int i = 0; i < 128; i++) p.Dot(x + i, y + 30, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), i / 128f));
            p.Rect(x + 1, y + 1, 126, 20, C(0x6DB089)); p.Rect(x + 1, y + 21, 126, 2, C(0xF3DDA8)); p.Rect(x + 1, y + 23, 126, 4, C(0x4FB3DC)); for (int i = 0; i < 9; i++) p.Rect(x + 3 + (i * 14 + (int)(clock * 2)) % 121, y + 24 + i % 2 * 2, 4, 1, C(0xC8EEF8));
            p.Rect(x + 1, y + 6, 126, 3, C(0x655E76)); for (int i = 0; i < 16; i++) p.Rect(x + 3 + i * 8, y + 7, 3, 1, C(0xF4D77A)); p.Rect(x + 62, y + 9, 3, 12, C(0x655E76)); p.Oval(x + 26, y + 15, 12, 3, C(0x2F7FA8)); p.Oval(x + 26, y + 15, 11, 2, C(0x6CC7F2));
            // What was always there
            Tiny(p, x + 5, y + 5, 10, 7, 0x8A93D0, 0x565E8E); Tiny(p, x + 21, y + 5, 9, 9, 0x3E4F8F, 0xFFCB47); Tiny(p, x + 36, y + 5, 10, 7, 0xC07A5C, 0x4F8F7A); Tiny(p, x + 70, y + 5, 11, 19, 0x4A6E94, 0xA9CFE2); Tiny(p, x + 90, y + 5, 11, 8, 0xE9E0D2, 0xFFFBEA); Tiny(p, x + 107, y + 5, 14, 9, 0xA9604F, 0x54708F); p.Rect(x + 113, y - 10, 3, 6, C(0xB86C58)); p.Rect(x + 113, y - 11, 3, 1, C(0x54708F));
            for (int i = 0; i < 4; i++) Tiny(p, x + 74 + i * 13, y + 18, 8, 6, 0xF1D9B8, new[] { 0xDB554F, 0x3F82D6, 0x5FA05C, 0x9A6CDA }[i]); foreach (int t in new[] { 5, 10, 45, 52, 57 }) Tree(p, x + t, y + 19 - t % 3 * 3); p.Rect(x + 118, y + 17, 3, 7, C(0xFFFBEA)); p.Rect(x + 118, y + 19, 3, 2, C(0xF0605A));

            Site(p, x + 41, y + 14, part[0]); Site(p, x + 63, y + 12, part[1]); Site(p, x + 32, y + 23, part[2]); Site(p, x + 56, y + 5, part[3]); Site(p, x + 24, y + 15, part[4]);
            if (part[0] >= 1) { p.Rect(x + 37, y + 11, 1, 5, C(0x7A4530)); p.Rect(x + 45, y + 11, 1, 5, C(0x7A4530)); p.Rect(x + 38, y + 13, 2, 1, C(0xF0605A)); p.Rect(x + 40, y + 14, 3, 1, C(0xFFFBEA)); p.Rect(x + 43, y + 13, 2, 1, C(0xF0605A)); int a = (int)(clock * 3) % 4; for (int i = 0; i < a; i++) p.Rect(x + 41 - i, y + 11 - i * 2, 1 + i * 2, 1, C(0xFFFFFF)); }
            if (part[1] >= 1) { foreach (int s in new[] { 17, 50, 86, 104 }) { p.Rect(x + s, y + 9, 1, 3, Art.Line); p.Rect(x + s - 1, y + 9, 3, 2, C(0x7BE08A)); } int b = (int)(clock * 9) % 240; bool back = b > 119; if (back) b = 239 - b; p.Rect(x + 1 + b % 118, y + 4, 9, 5, Art.Line); p.Rect(x + 2 + b % 118, y + 5, 7, 3, C(0x4FBF7A)); p.Rect(x + 3 + b % 118, y + 5, 5, 1, C(0xD6F2FC)); }
            if (part[2] >= 1) for (int i = 0; i < 3; i++) { int s = x + 22 + i * 8; p.Rect(s, y + 18, 7, 5, Art.Line); p.Rect(s + 1, y + 18, 5, 2, C(new[] { 0xF0605A, 0xFFCB47, 0xF79AC0 }[i])); p.Rect(s + 1, y + 20, 5, 2, C(0xA96B45)); p.Dot(s + 3, y + 16, (int)(clock * 2 + i) % 3 == 0 ? C(0xFFFFFF) : C(0xFFCB47)); }
            if (part[3] >= 1) { Tiny(p, x + 50, y + 5, 13, 8, 0xF6D06A, 0xF0605A); p.Rect(x + 56, y - 8, 1, 5, Art.Line); p.Rect(x + 57, y - 8, 3, 2, C(0x5CE1E6)); }
            if (part[4] >= 1) for (int i = 0; i < 9; i++) { double t = i * Math.PI * 2 / 9 + clock * 0.7; p.Rect(x + 26 + (int)(9 * Math.Cos(t)), y + 5 + (int)(3 * Math.Sin(t)) - 7, 2, 2, C(new[] { 0xFF7AB8, 0x5CE1E6, 0xFFCB47 }[i % 3])); }
            // A glass cover with a bright edge
            p.RectA(x, y, 128, 1, C(0xFFFFFF), 0.7f); p.RectA(x, y, 1, 28, C(0xFFFFFF), 0.5f); for (int i = 0; i < 10; i++) p.DotA(x + 116 + i / 2, y + 26 - i, C(0xFFFFFF), 0.5f);
        }

        static void Site(Pix p, int x, int y, float part) // nothing yet: a small flag. Half paid: scaffolding as tall as the money
        {
            if (part >= 1) return; if (part <= 0) { p.Rect(x, y - 6, 1, 6, Art.Line); p.Rect(x + 1, y - 6, 4, 3, C(0xFFFBEA)); return; }
            int h = 2 + (int)(8 * part); p.Rect(x - 4, y - h - 1, 10, h + 2, Art.Line); for (int j = 0; j < h; j++) p.Rect(x - 3, y - h + j, 8, 1, j % 3 == 0 ? C(0xFFCB47) : C(0x8A6A4A)); foreach (int a in new[] { -3, 1, 4 }) p.Rect(x + a, y - h, 1, h, C(0xFFCB47));
        }

        // -------------------------------------------------------- furniture

        public static void Stage(Pix p, float clock, bool tech, bool near)
        {
            const int x = 170, y = 110; p.RectA(x + 1, 129, 110, 5, Art.Line, 0.28f); p.Soft(x, y, 108, 21, C(0x3F5674), Art.Line); p.Rect(x + 1, y + 1, 106, 12, tech ? C(0x6B5A9E) : C(0x8FA3BD)); for (int i = 13; i < 106; i += 13) p.Rect(x + i, y + 1, 1, 12, tech ? C(0x584A88) : C(0x7A90AE));
            for (int i = 1; i < 107; i++) p.Dot(x + i, y + 14, near ? C(0xFFFFFF) : Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 + 0.5 * Math.Sin(i * 0.07 - clock * (tech ? 5 : 1.2)))));
            int l = x + 78; p.Rect(l + 2, y - 8, 14, 16, Art.Line); p.Rect(l + 3, y - 7, 12, 14, C(0xF1E8D8)); p.Rect(l, y - 11, 18, 4, Art.Line); p.Rect(l + 1, y - 10, 16, 2, C(0xFFFBEA)); p.Oval(l + 9, y - 1, 3, 3, C(0x2E4E8F)); p.Dot(l + 9, y - 1, C(0xFFCB47)); p.Line(l + 9, y - 11, l + 12, y - 16, Art.Line); p.Rect(l + 11, y - 18, 3, 3, Art.Line);
            if (!tech) return;
            foreach (int s in new[] { x + 4, x + 64 }) { p.Soft(s, y - 11, 12, 18, C(0x232B50), Art.Line); p.Oval(s + 6, y - 6, 2, 2, C(0x8E8AA6)); int r = 3 + (int)(clock * 6) % 2; p.Oval(s + 6, y + 1, r, r, C(0x8E8AA6)); p.Dot(s + 6, y + 1, Art.Line); }
            for (int j = 46; j < 62; j++) { int w = 5 + j / 3; p.RectA(202 - w + j / 4, 48 + j, w * 2, 1, C(0xFFF0B0), 0.10f); } p.OvalA(218, y + 7, 22, 5, C(0xFFF0B0), 0.35f); // spotlight
        }

        public static void SideTable(Pix p, int cx, int y, bool tech, float clock)
        {
            int x = cx - 35; p.RectA(x + 2, y - 2, 70, 4, Art.Line, 0.28f); foreach (int a in new[] { x + 4, x + 62 }) { p.Rect(a, y - 10, 4, 11, Art.Line); p.Rect(a + 1, y - 10, 2, 10, C(0x8FA3BD)); }
            p.Soft(x, y - 20, 70, 15, C(0xF1E8D8), Art.Line); p.Rect(x + 1, y - 9, 68, 3, C(0x54708F));
            if (!tech) { for (int i = 0; i < 4; i++) { int a = x + 5 + i * 10; p.Rect(a, y - 19, 8, 8, C(new[] { 0xF79AC0, 0x5CE1E6, 0xFFCB47, 0x7BE08A }[i])); p.Rect(a + 1, y - 17, 6, 1, Art.Line); p.Rect(a + 1, y - 15, 4, 1, Art.Line); } p.Soft(x + 50, y - 28, 9, 14, C(0x8FD6F2), Art.Line); p.Rect(x + 52, y - 26, 2, 9, C(0xD6F2FC)); p.Rect(x + 61, y - 17, 4, 4, C(0xD6F2FC)); return; }
            foreach (int a in new[] { x + 3, x + 24 }) { p.Rect(a, y - 20, 19, 12, Art.Line); p.Rect(a + 1, y - 19, 17, 10, C(0xD8B48A)); p.Oval(a + 9, y - 14, 7, 4, C(0xE79A2E)); p.Oval(a + 9, y - 14, 6, 3, C(0xFFD86A)); for (int i = 0; i < 4; i++) p.Dot(a + 5 + i * 3, y - 15 + i % 2 * 2, C(0xD9423C)); } p.Line(x + 33, y - 14, x + 38, y - 11, C(0xD8B48A)); // one slice is gone
            for (int i = 0; i < 9; i++) { int a = x + 47 + i % 3 * 7, b = y - 19 + i / 3 * 4; p.Rect(a, b, 5, 3, C(new[] { 0xFF7AB8, 0x5CE1E6, 0xFFCB47, 0x7BE08A }[i % 4])); p.Dot(a + 1, b, C(0xFFFFFF)); } // stickers
            for (int i = 0; i < 3; i++) { float t = (clock * 0.5f + i / 3f) % 1; p.DotA(x + 14 + i * 9, y - 21 - (int)(t * 9), C(0xFFFFFF), 0.7f * (1 - t)); }
        }

        public static void Bench(Pix p, int cx, int y)
        {
            int x = cx - 33; p.RectA(x + 1, y - 2, 68, 4, Art.Line, 0.28f); p.Soft(x, y - 22, 66, 11, C(0x54708F), Art.Line); for (int i = 1; i < 4; i++) p.Rect(x + i * 16, y - 20, 1, 8, C(0x3F5674)); p.Soft(x - 1, y - 12, 68, 7, C(0xC9524E), Art.Line); foreach (int a in new[] { x + 4, x + 58 }) { p.Rect(a, y - 6, 4, 7, Art.Line); p.Rect(a + 1, y - 6, 2, 6, C(0xF1E8D8)); }
            p.Rect(x + 40, y - 13, 13, 5, C(0xFFFBEA)); p.Rect(x + 41, y - 12, 5, 1, C(0x565D8C)); p.Rect(x + 41, y - 10, 9, 1, C(0xB9B2C8)); // yesterday's paper
        }
    }

    public partial class Game
    {
        bool TechNight { get { return Weekday == 3 && Hour >= 17; } }

        Room HallRoom()
        {
            return new Room {
                Id = "hall", Floor = Hall.Floor, Counter = Hall.Counter, Displays = Hall.Displays, Keeper = "Marguerite", Job = "Town clerk", Hello = "Number one, please!", About = "Marguerite has worked here longer than the carpet.", Lines = Hall.Lines, Look = Hall.Marguerite, Person = 42, Menus = new[] { "hall", "fund" },
                Paint = HallArt.Room, Behind = p => HallArt.Wall(p, Clock, Night, Sunset, TechNight, Company), DrawCounter = p => HallArt.Counter(p, Clock), DrawDisplay = DrawHallThing, Prompt = HallPrompt, Use = UseHallThing, Guests = HallGuests };
        }

        // Tech night fills the room. Any other time there are one or two people, and not always the same ones.
        void HallGuests(List<Walker> list)
        {
            KeeperX = Hall.Counter.X + Hall.Counter.Width / 2; // this counter is not opposite the door
            var r = new Random(Day * 31 + (int)Hour / 4); var who = new List<int>(); for (int i = 0; i < Town.People.Length; i++) who.Insert(r.Next(who.Count + 1), i);
            var at = TechNight ? Hall.Crowd : Hall.Visitors; int spots = at.Length / 3, n = TechNight ? spots : 1 + r.Next(2), first = TechNight ? 0 : r.Next(spots);
            for (int i = 0; i < n; i++) { int k = (first + i) % spots * 3; list.Add(Guest(who[i], at[k], at[k + 1], at[k + 2], false)); }
        }

        string HallPrompt(Display d)
        {
            int k = Hall.PlanOf(d); if (k >= 0) { var t = Growth.Projects[k]; return Built(k) ? t.Name + ": built!" : "E: " + t.Name + ", " + (Fund[k] > 0 ? Fund[k] * 100L / t.Cost + "% paid" : Money(t.Cost)); }
            switch (d.Id)
            {
                case "model": return "E: plans for the town";
                case "stage": return !TechNight ? "" : HallDay == Day ? "What a show! Again next Thursday" : "E: show your apps on stage";
                case "table": return TechNight ? "E: take a slice" : "E: read the flyers";
            }
            return "";
        }

        void UseHallThing(Display d)
        {
            int k = Hall.PlanOf(d); if (k >= 0 && Built(k) || d.Id == "stage" && HallDay == Day) { Sound("no"); return; }
            if (d.Id == "table") { Sound("select"); SayMe(TechNight ? "Mmm. Free pizza." : Hall.Flyers[(Day + keeperLine++) % Hall.Flyers.Length]); return; }
            Sound("select"); Store = true; if (k >= 0) { fundAt = k; Open("fund"); return; }
            Open("hall"); if (d.Id == "model" && TechNight) Menu.Selected = 1; // the first one is the show
        }

        void DrawHallThing(Pix p, Display d, bool near)
        {
            int k = Hall.PlanOf(d); if (k >= 0) { HallArt.Poster(p, d.X, k, Fund[k] / (float)Growth.Projects[k].Cost, Built(k), near, Clock); return; }
            switch (d.Id)
            {
                case "model": var part = new float[Hall.Projects]; for (int i = 0; i < part.Length; i++) part[i] = Built(i) ? 1 : Math.Min(0.99f, Fund[i] / (float)Growth.Projects[i].Cost); HallArt.Model(p, part, Clock); break;
                case "stage": HallArt.Stage(p, Clock, TechNight, near); break;
                case "table": HallArt.SideTable(p, d.X, d.Y, TechNight, Clock); break;
                case "bench": HallArt.Bench(p, d.X, d.Y); break;
            }
        }
    }
}
