// Inside the Bean There cafe: the room, the window seat, who is having coffee, and Basil behind the counter. Rooms.cs does the rest.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static class Cafe
    {
        public static readonly Rectangle Floor = new Rectangle(24, 106, 432, 128), Counter = new Rectangle(172, 130, 136, 22);
        public static readonly Point[] Tables = { new Point(84, 200), new Point(152, 208), new Point(328, 208), new Point(396, 200) }; // middle, bottom

        public static readonly Look Basil = new Look { Skin = 0xD79B6A, Hair = 0x5A2E22, Do = Do.Bun, Shirt = 0x4F8F7A, Pants = 0x453E63, Wide = 12, Tall = 16, Jaw = 2.6f, Taper = 0.2f, Iris = 0x7A5A28, EyeTall = 3.5f, Sleepy = true, Brow = 2.2f, BrowLift = 1, Nose = 4, Mouth = 1, Beard = Beard.Goatee, Hoops = true, Back = 0xB06A4A };
        public static readonly string[] Lines = {
            "I don't make coffee. I introduce water to beans. What happens next is between them.",
            "Decaf? We don't use that word in here. The machine can hear you.",
            "I've been awake since four. Four what? I stopped asking.",
            "Every cup gets a name. Not your name. The cup's name. That one is Linda.",
            "The lunch is a sandwich. I could call it a concept, but then it costs more.",
            "People write whole apps at that window. One of them paid for a second coffee. A legend.",
            "I drew a swan in the foam today. They said, nice duck. I'm fine. It's fine.",
            "The wifi password is written on the ceiling. It's good for your neck." };
        public static readonly string[] Notices = {
            "LOST: one left glove. FOUND: one right glove. Please talk to each other.",
            "Band looking for a drummer. Also a guitarist. Also a singer.",
            "Yoga for programmers. Bring a mat and your excuses.",
            "For sale: standing desk. Reason: I sat down.",
            "Chess club, table two. We are one player short of two players.",
            "Whoever keeps watering the plastic plant: thank you. It's thriving." };
    }

    public static class CafeArt
    {
        static int C(int rgb) { return Pix.C(rgb); }

        public static Pix Room()
        {
            var p = new Pix(480, 270); var r = new Random(4); var f = Cafe.Floor; int line = Art.Line;
            p.Clear(C(0x2A2033)); for (int y = 6; y < 40; y += 9) p.Rect(0, y, 480, 1, C(0x35283F));
            // Brick wall, a strip of light, and green panels below
            p.Rect(f.Left - 6, 36, f.Width + 12, 204, line); Art.BrickWall(p, f.Left, 40, f.Width, 54, C(0xB5705A)); p.Rect(f.Left, 40, f.Width, 3, C(0x35283F)); RoomArt.Led(p, f.Left, 43, f.Width);
            p.Rect(f.Left, 91, f.Width, 1, line); p.Rect(f.Left, 92, f.Width, 2, C(0x8FCDB2)); p.Rect(f.Left, 94, f.Width, 11, C(0x3F7867)); for (int x = f.Left; x < f.Right; x += 8) p.Rect(x, 95, 1, 10, C(0x2F5F54)); p.Rect(f.Left, 105, f.Width, 1, line);
            // Warm floor tiles
            for (int y = f.Top, k = 0; y < f.Bottom; y += 8, k++) for (int x = f.Left - k % 2 * 14; x < f.Right; x += 28)
                {
                    int a = Math.Max(f.Left, x), b = Math.Min(f.Right, x + 28); if (b <= a) continue; int c = new[] { C(0xE6D3C3), C(0xDECAB9), C(0xEBDACB) }[r.Next(3)];
                    p.Rect(a, y, b - a, 8, c); p.Rect(a, y, b - a, 1, Pix.Light(c, 0.35f)); p.Rect(a, y + 7, b - a, 1, C(0xC5AC9E)); p.Rect(b - 1, y, 1, 8, C(0xC5AC9E));
                }
            p.RectA(f.Left, f.Top, f.Width, 5, line, 0.28f); p.RectA(f.Left, f.Top, 4, f.Height, line, 0.16f);
            RoomArt.Mat(p, 50, 172, 134, 44, C(0x34665A)); RoomArt.Mat(p, 296, 172, 134, 44, C(0x34665A));
            // Menu board
            p.Soft(186, 50, 108, 37, C(0x262338), line); p.TextC("BEAN THERE", 240, 54, C(0xFFE05A)); p.Rect(196, 64, 88, 1, C(0x5A5478)); p.Text("Coffee", 196, 67, C(0xF1F2FF)); p.TextR("$5", 284, 67, C(0x8FE8C8)); p.Text("Lunch", 196, 77, C(0xF1F2FF)); p.TextR("$14", 284, 77, C(0x8FE8C8));
            // Shelf with cups and bags of beans
            foreach (int y in new[] { 63, 80 }) { for (int i = 0; i < 5; i++) { int x = 100 + i * 12; if ((i + y) % 3 == 0) { p.Rect(x, y - 11, 9, 11, line); p.Rect(x + 1, y - 10, 7, 10, C(0x7A4A38)); p.Rect(x + 2, y - 7, 5, 4, C(0xFFE8BE)); } else { int c = new[] { C(0xF1F2FF), C(0x8FCDB2), C(0xF0705A) }[i % 3]; p.Rect(x, y - 6, 8, 6, line); p.Rect(x + 1, y - 5, 5, 5, c); p.Dot(x + 8, y - 4, line); } } p.Rect(97, y, 64, 4, line); p.Rect(98, y, 62, 2, C(0xF1F2FF)); }
            Notes(p, 38, 53);
            RoomArt.FrontWall(p, 240, C(0x8FCDB2), C(0x3F7867), C(0x2F5F54), C(0xE4574F));
            p.Soft(215, 202, 50, 17, C(0x34665A), line); p.Frame(217, 204, 46, 13, C(0xFFE8BE)); p.TextC("HELLO", 240, 207, C(0xFFF3DC));
            return p;
        }

        static void Notes(Pix p, int x, int y) // the notice board
        {
            p.Soft(x, y, 46, 33, C(0x4A5080), Art.Line); int[] cs = { C(0xFFF3DC), C(0xF79AC0), C(0x8FE8C8), C(0xFFE05A), C(0x9FE3F5), C(0xFFF3DC) };
            for (int i = 0; i < 6; i++) { int a = x + 4 + i % 3 * 13, b = y + 4 + i / 3 * 13 + i % 2; p.Rect(a, b, 11, 11, cs[i]); p.Rect(a + 2, b + 4, 7, 1, C(0x6E6480)); p.Rect(a + 2, b + 6, 5, 1, C(0x6E6480)); p.Rect(a + 5, b, 2, 2, C(0xF0605A)); }
        }

        public static void Window(Pix p, float night, float sunset, float clock) // over the window seat
        {
            int x = 366, y = 51, w = 80, h = 34, top = Pix.Mix(Pix.Mix(C(0x6FC3F0), C(0x8A5FB0), sunset), C(0x1B2150), night), low = Pix.Mix(Pix.Mix(C(0xC8EEF8), C(0xFFAE6B), sunset), C(0x3C4A86), night);
            p.Rect(x - 3, y - 3, w + 6, h + 6, Art.Line); p.Rect(x - 2, y - 2, w + 4, h + 4, C(0xF1F2FF)); for (int j = 0; j < h; j++) p.Rect(x, y + j, w, 1, Pix.Mix(top, low, j / 4 * 4 / (float)h));
            for (int i = 0; i < 8; i++) { int hh = 8 + i * 37 % 15, c = Pix.Mix(C(0x6F98C0), C(0x2A3164), Math.Max(night, sunset * 0.4f)); p.Rect(x + i * 10, y + h - hh, 10, hh, i % 2 == 0 ? c : Pix.Dark(c, 0.15f)); for (int k = 0; k < 6; k++) if ((i * 5 + k * 3) % 4 != 0 && 3 + k / 2 * 4 < hh) p.Rect(x + i * 10 + 2 + k % 2 * 4, y + h - hh + 3 + k / 2 * 4, 2, 2, night > 0.3f ? C(0xFFD97A) : C(0xA9CDE4)); }
            if (night < 0.5f) { int cx = (int)(clock * 2) % (w + 24) - 12; for (int a = -8; a <= 8; a++) if (cx + a >= 0 && cx + a < w) p.Rect(x + cx + a, y + (Math.Abs(a) < 4 ? 4 : 6), 1, Math.Abs(a) < 4 ? 5 : 3, Pix.Mix(low, C(0xFFFFFF), 0.7f)); }
            p.Rect(x + 26, y, 2, h, C(0xF1F2FF)); p.Rect(x + 53, y, 2, h, C(0xF1F2FF));
        }

        public static void Lamp(Pix p, int x, float night)
        {
            float a = 0.10f + 0.10f * night; p.OvalA(x, 62, 17, 12, C(0xFFD27A), a); p.OvalA(x, 62, 11, 8, C(0xFFD27A), a);
            p.Rect(x, 40, 1, 12, Art.Line); p.Rect(x - 3, 51, 7, 3, Art.Line); p.Rect(x - 6, 54, 13, 5, Art.Line); p.Rect(x - 2, 52, 5, 2, C(0x4F8F7A)); p.Rect(x - 5, 54, 11, 4, C(0x4F8F7A)); p.Rect(x - 4, 54, 3, 3, C(0x8FCDB2)); p.Rect(x - 3, 59, 7, 2, C(0xFFF0B0));
        }

        public static void Counter(Pix p, float clock)
        {
            var b = Cafe.Counter; int x = b.X, y = b.Y - 4, line = Art.Line; p.RectA(x + 1, b.Bottom - 1, b.Width + 2, 5, line, 0.28f);
            p.Soft(x, y, b.Width, b.Height + 4, C(0x34665A), line); p.Rect(x + 1, y + 1, b.Width - 2, 9, C(0xFFFBF2)); p.Rect(x + 1, y + 9, b.Width - 2, 1, C(0xCDBFB8)); for (int i = 6; i < b.Width - 2; i += 6) p.Rect(x + i, y + 14, 1, 10, C(0x28524A));
            for (int i = 1; i < b.Width - 1; i++) p.Dot(x + i, y + 11, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 + 0.5 * Math.Sin(i * 0.06 - clock * 1.6))));
            // Espresso machine
            int m = x + 103, n = y - 19; p.Soft(m, n, 31, 25, C(0xD9524E), line); p.Rect(m + 2, n + 2, 27, 5, C(0xF1F2FF)); for (int i = 0; i < 4; i++) p.Rect(m + 4 + i * 6, n + 3, 3, 3, i == (int)(clock * 1.5f) % 4 ? C(0x7BE08A) : C(0x8E8AA6));
            p.Rect(m + 3, n + 10, 25, 11, C(0x42293A)); foreach (int a in new[] { 7, 19 }) { p.Rect(m + a, n + 9, 6, 3, C(0xB9B2C8)); p.Rect(m + a + 2, n + 12, 1, 4, C(0x9A5A38)); p.Rect(m + a, n + 16, 6, 5, C(0xFFFBF2)); } p.Rect(m + 2, n + 21, 27, 2, C(0xB9B2C8));
            foreach (int a in new[] { 5, 13, 21 }) { p.Rect(m + a, n - 4, 6, 5, line); p.Rect(m + a + 1, n - 3, 4, 4, C(0xF1F2FF)); } // cups keeping warm
            for (int i = 0; i < 7; i++) { float t = (clock * 0.45f + i / 7f) % 1; int s = t < 0.5f ? 2 : 3; p.RectA(m + 9 + i % 2 * 11 + (int)(Math.Sin(clock * 2 + i * 2) * 3), n - 5 - (int)(t * 20), s, s, C(0xFFFFFF), 0.6f * (1 - t)); }
            // Tips, and a cup to go
            p.Rect(x + 7, y - 6, 9, 11, line); p.Rect(x + 8, y - 5, 7, 9, C(0xBFE3EE)); p.Rect(x + 8, y, 7, 4, C(0xFFCB47)); p.Rect(x + 9, y - 4, 1, 6, C(0xFFFFFF)); p.Rect(x + 20, y - 2, 6, 7, line); p.Rect(x + 21, y - 1, 4, 5, C(0xFFFBF2)); p.Rect(x + 21, y + 1, 4, 2, C(0x4F8F7A));
        }

        public static void Pastries(Pix p, int x, int y) // glass case. x: middle, y: bottom
        {
            p.RectA(x - 26, y - 1, 55, 4, Art.Line, 0.28f); p.Soft(x - 27, y - 33, 54, 34, C(0xF1F2FF), Art.Line); p.Rect(x - 24, y - 30, 48, 20, C(0x4A3448)); p.Rect(x - 24, y - 20, 48, 1, C(0xD9EEF5)); p.Rect(x - 24, y - 30, 48, 1, C(0xFFE8A8)); p.Rect(x - 26, y - 8, 52, 7, C(0x4F8F7A));
            for (int i = 0; i < 5; i++)
            {
                int a = x - 22 + i * 9; p.Oval(a + 3, y - 24, 3, 2, C(i % 2 == 0 ? 0xE0A04A : 0xD9843A)); p.Dot(a + 2, y - 25, C(0xFFD890)); p.Dot(a + 4, y - 24, C(0xA85C28)); // croissants
                int c = C(new[] { 0xF79AC0, 0x7A4A38, 0xFFCB47, 0x8FE8C8, 0xF79AC0 }[i]); p.Rect(a, y - 16, 7, 5, C(0xE8B878)); p.Rect(a, y - 17, 7, 3, c); p.Dot(a + 3, y - 18, C(0xF0605A)); // cakes
            }
            for (int i = 0; i < 10; i++) { p.DotA(x + 6 + i, y - 12 - i, C(0xFFFFFF), 0.5f); p.DotA(x + 7 + i, y - 12 - i, C(0xFFFFFF), 0.5f); }
        }

        public static void WindowSeat(Pix p, int x, int y)
        {
            p.RectA(x - 31, y - 1, 66, 4, Art.Line, 0.28f); p.Soft(x - 32, y - 14, 64, 15, C(0xF1F2FF), Art.Line); p.Rect(x - 30, y - 5, 60, 4, C(0xB4B9D8)); p.Soft(x - 32, y - 19, 64, 10, C(0x4F8F7A), Art.Line); p.Rect(x, y - 18, 1, 8, C(0x34665A));
            p.Soft(x - 28, y - 27, 13, 12, C(0xFFB938), Art.Line); p.Soft(x + 16, y - 27, 13, 12, C(0xF0705A), Art.Line);
        }

        // The front goes down to the floor, so whoever sits behind it needs no legs.
        public static void Table(Pix p, int x, int y, int i, bool busy, float clock)
        {
            p.OvalA(x + 1, y, 20, 4, Art.Line, 0.28f); p.Soft(x - 13, y - 14, 26, 15, C(0xD8D9EA), Art.Line); p.Rect(x - 11, y - 12, 3, 11, C(0xF1F2FF)); p.Rect(x + 8, y - 12, 3, 11, C(0xB4B9D8));
            p.Soft(x - 20, y - 21, 40, 10, C(0xFFFFFF), Art.Line); p.Rect(x - 18, y - 13, 36, 1, C(0xB4B9D8));
            if (!busy) { p.Rect(x - 3, y - 23, 6, 6, Art.Line); p.Rect(x - 2, y - 22, 4, 4, C(0x4F8F7A)); p.Rect(x - 1, y - 27, 1, 5, C(0x3F7867)); p.Rect(x - 3, y - 29, 3, 3, C(0xF79AC0)); p.Rect(x + 1, y - 27, 3, 3, C(0xFFCB47)); return; } // a little flower
            p.Rect(x + 10, y - 21, 7, 6, Art.Line); p.Rect(x + 11, y - 20, 5, 4, C(0xF0705A)); p.Rect(x + 11, y - 20, 5, 1, C(0x5A3426)); for (int k = 0; k < 3; k++) { float t = (clock * 0.5f + k / 3f) % 1; p.DotA(x + 13 + (int)(Math.Sin(clock * 3 + k) * 2), y - 22 - (int)(t * 9), C(0xFFFFFF), 0.8f * (1 - t)); }
            if (i % 2 == 0) { p.Rect(x - 9, y - 22, 16, 7, Art.Line); p.Rect(x - 8, y - 21, 14, 5, C(0x8E8AA6)); p.Rect(x - 2, y - 19, 2, 2, C(0x5CE1E6)); } // laptop from behind
            else { p.Oval(x - 6, y - 17, 7, 2, C(0xD8D9EA)); p.Rect(x - 10, y - 20, 8, 3, C(0xE0A04A)); p.Rect(x - 10, y - 20, 8, 1, C(0xFFD890)); }
        }
    }

    public partial class Game
    {
        Room CafeRoom()
        {
            var things = new List<Display> { new Display { Id = "pastry", X = 126, Y = 128, W = 54, H = 14 }, new Display { Id = "notices", X = 61, Y = 108, W = 46, H = 0 }, new Display { Id = "window", X = 406, Y = 130, W = 64, H = 16 }, new Display { Id = "plant", X = 340, Y = 124, W = 16, H = 10 } };
            for (int i = 0; i < Cafe.Tables.Length; i++) things.Add(new Display { Id = "table" + i, X = Cafe.Tables[i].X, Y = Cafe.Tables[i].Y, W = 40, H = 14 });
            return new Room {
                Id = "cafe", Floor = Cafe.Floor, Counter = Cafe.Counter, Displays = things.ToArray(), Keeper = "Basil", Job = "Barista", Hello = "Bean there yet?", About = "Basil has been awake for a very long time.", Lines = Cafe.Lines, Look = Cafe.Basil, Person = 41, Menus = new[] { "cafe" },
                Paint = CafeArt.Room, Behind = p => { CafeArt.Window(p, Night, Sunset, Clock); foreach (int x in new[] { 91, 172, 308, 349 }) CafeArt.Lamp(p, x, Night); },
                CounterPrompt = () => "E: order from Basil", DrawCounter = p => CafeArt.Counter(p, Clock), DrawDisplay = DrawCafeThing, Prompt = CafePrompt, Use = UseCafe, Guests = CafeGuests };
        }

        string CafePrompt(Display d)
        {
            switch (d.Id)
            {
                case "pastry": return "E: look at lunch";
                case "notices": return "E: read the notice board";
                case "window": return Hour <= 20 ? "E: sit by the window for an hour" : "Too late to sit down, they close at nine";
            }
            return "";
        }

        void UseCafe(Display d)
        {
            switch (d.Id)
            {
                case "pastry": Sound("select"); Store = true; Open("cafe"); Menu.Selected = 1; break;
                case "notices": Sound("select"); ShowBanner("Notice board", Cafe.Notices[Day % Cafe.Notices.Length]); break;
                case "window": // the same as a bench in town
                    if (Hour > 20) { Sound("no"); break; }
                    PassTime(1, false); Hour += 1; PayHour(); AddFocus(14); Face = 1; Sound("done"); SayMe("Ahh. +14 focus"); break;
            }
        }

        // Different people every hour, more of them in the morning and at lunch
        void CafeGuests(List<Walker> list)
        {
            var r = new Random(Day * 24 + (int)Hour + 3); int n = (Hour < 10 || Hour >= 12 && Hour < 14 ? 3 : 1) + r.Next(2);
            var who = new List<int>(); while (who.Count < n) { int k = r.Next(10); if (!who.Contains(k)) who.Add(k); }
            var seats = new List<int> { 0, 1, 2, 3 };
            for (int i = 0; i < n; i++) { if (i == 3) { list.Add(Guest(who[i], 338, 158, 2, false)); break; } int s = seats[r.Next(seats.Count)]; seats.Remove(s); list.Add(Guest(who[i], Cafe.Tables[s].X, Cafe.Tables[s].Y - 12, 1, false)); }
        }

        void DrawCafeThing(Pix p, Display d, bool near)
        {
            switch (d.Id)
            {
                case "pastry": CafeArt.Pastries(p, d.X, d.Y); break;
                case "notices": if (near) p.Frame(36, 51, 50, 37, Cyan); break;
                case "window": CafeArt.WindowSeat(p, d.X, d.Y); break;
                case "plant": Art.Plant(p, d.X, d.Y); break;
                default: CafeArt.Table(p, d.X, d.Y, d.Id[5] - '0', Guests.Exists(g => Math.Abs(g.X - d.X) < 2), Clock); break;
            }
        }
    }
}
