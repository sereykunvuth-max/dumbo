// Inside Volt, the computer shop: the room, what is on display, and Dot behind the counter. Rooms.cs does the rest.
using System;
using System.Drawing;

namespace GarageToGiant
{
    public static class Volt
    {
        public const int W = 480, H = 270, DoorX = 240;
        public static readonly Rectangle Floor = new Rectangle(24, 106, 432, 128), Counter = new Rectangle(188, 130, 104, 22);

        // One for everything on the shop list, and the scooter
        public static readonly Display[] Displays = {
            new Display { Id = "server", X = 50, Y = 126, W = 22, H = 12 }, new Display { Id = "coffee", X = 98, Y = 126, W = 24, H = 14 }, new Display { Id = "plant", X = 146, Y = 126, W = 16, H = 10 },
            new Display { Id = "board", X = 346, Y = 108, W = 58, H = 0 }, new Display { Id = "zapper", X = 420, Y = 126, W = 14, H = 10 },
            new Display { Id = "computer", X = 78, Y = 198, W = 50, H = 24 }, new Display { Id = "desk", X = 158, Y = 198, W = 50, H = 24 }, new Display { Id = "chair", X = 324, Y = 196, W = 24, H = 12 }, new Display { Id = "scooter", X = 402, Y = 196, W = 34, H = 12 } };

        public static readonly Look Dot = new Look { Skin = 0xA96B45, Hair = 0xFFE05A, Do = Do.Undercut, Shirt = 0x5CE1E6, Pants = 0x2F3F73, Wide = 13, Tall = 15, Jaw = 2.2f, Taper = 0.15f, Iris = 0x3FA36B, EyeTall = 4.5f, Brow = 2, BrowLift = 1, OneBrow = 2, Nose = 2, Mouth = 2, Glasses = 1, Ring = true, Studs = true, Back = 0x3E4F8F };
        public static readonly string[] Lines = {
            "Welcome to Volt! Touch everything. That's what the wipes are for.",
            "I name every computer before it leaves. Yours will be Kevin. No, you can't change it.",
            "People ask if I sell happiness. I sell chairs. After a long day it's the same thing.",
            "The zapper is for bugs only. I had to put up a sign. Then a second sign.",
            "Buy a server and it hums to you at night. I find that lovely. My neighbours don't.",
            "Finn bought a scooter here and was back in four minutes. It wasn't broken. Finn was just proud.",
            "The online shop has no smell. This place smells of new cables. That's why it's 10% off.",
            "My first computer took a whole minute to think. We had such good talks, that minute and I." };
    }

    public static class VoltArt
    {
        static int C(int rgb) { return Pix.C(rgb); }

        public static Pix Room()
        {
            var p = new Pix(Volt.W, Volt.H); var r = new Random(11); var f = Volt.Floor; int line = Art.Line;
            p.Clear(C(0x1B1E3C)); for (int y = 6; y < 40; y += 9) p.Rect(0, y, Volt.W, 1, C(0x232849)); // the dark ceiling

            // Back wall: navy panels, a yellow stripe and a strip of light
            p.Rect(f.Left - 6, 36, f.Width + 12, 204, line);
            for (int y = 40; y < f.Top; y++) p.Rect(f.Left, y, f.Width, 1, Pix.Mix(C(0x4B5CA6), C(0x33407C), (y - 40) / 62f));
            for (int x = f.Left + 47; x < f.Right; x += 48) { p.Rect(x, 44, 1, 50, C(0x2A3468)); p.Rect(x + 1, 44, 1, 50, C(0x5C6EBA)); }
            p.Rect(f.Left, 40, f.Width, 3, C(0x232849)); p.Rect(f.Left, 93, f.Width, 2, C(0xFFCB47)); p.Rect(f.Left, 95, f.Width, 11, C(0x262E5C)); p.Rect(f.Left, 105, f.Width, 1, line);
            RoomArt.Led(p, f.Left, 43, f.Width);
            Shelf(p, 34, 58, r); Shelf(p, 82, 58, r); Shelf(p, 130, 58, r); Headphones(p, 398, 56);

            // Floor tiles, with a bright path from the door to the counter
            for (int y = f.Top, k = 0; y < f.Bottom; y += 11, k++) for (int x = f.Left - k % 2 * 12; x < f.Right; x += 24)
                {
                    int a = Math.Max(f.Left, x), b = Math.Min(f.Right, x + 24), h = Math.Min(11, f.Bottom - y); if (b <= a) continue; int c = new[] { C(0xC9CDE4), C(0xC1C6DF), C(0xD0D4E9) }[r.Next(3)];
                    p.Rect(a, y, b - a, h, c); p.Rect(a, y, b - a, 1, Pix.Light(c, 0.25f)); p.Rect(b - 1, y, 1, h, C(0xA9AFCF)); if (h == 11) p.Rect(a, y + 10, b - a, 1, C(0xA9AFCF));
                }
            p.RectA(f.Left, f.Top, f.Width, 5, line, 0.28f); p.RectA(f.Left, f.Top, 4, f.Height, line, 0.16f);
            RoomArt.Mat(p, 40, 170, 156, 38, C(0x3A4478)); RoomArt.Mat(p, 296, 174, 142, 32, C(0x3A4478));
            p.Soft(215, 202, 50, 17, C(0x2E3566), line); p.Frame(217, 204, 46, 13, C(0xFFCB47)); p.TextC("VOLT", 240, 207, C(0xFFE05A)); // doormat

            RoomArt.FrontWall(p, Volt.DoorX, C(0x5C6EBA), C(0x33407C), C(0x2A3468), C(0xF4B53C));
            return p;
        }

        static void Shelf(Pix p, int x, int y, Random r) // little boxes, phones and cables
        {
            int[] cs = { C(0xF0605A), C(0x5CE1E6), C(0xFFCB47), C(0x7BE08A), C(0xF1F2FF), C(0xF79AC0) };
            for (int k = 0; k < 2; k++)
            {
                int low = y + 13 + k * 17; for (int b = x + 2; b < x + 28; b += 7) { int h = 6 + r.Next(5), c = cs[r.Next(6)]; p.Rect(b, low - h, 6, h, Art.Line); p.Rect(b + 1, low - h + 1, 4, h - 1, c); p.Rect(b + 2, low - h + 2, 2, 2, Pix.Dark(c, 0.45f)); }
                p.Rect(x - 1, low, 34, 4, Art.Line); p.Rect(x, low, 32, 2, C(0xF1F2FF)); p.RectA(x, low + 4, 32, 2, C(0x5CE1E6), 0.35f);
            }
        }

        static void Headphones(Pix p, int x, int y)
        {
            for (int i = 0; i < 3; i++) { int a = x + i * 16, c = new[] { C(0x5CE1E6), C(0xF79AC0), C(0xFFCB47) }[i]; p.Rect(a + 5, y - 3, 1, 4, C(0x8E8AA6)); p.Rect(a + 2, y, 8, 2, Art.Line); p.Rect(a + 1, y + 2, 2, 5, Art.Line); p.Rect(a + 9, y + 2, 2, 5, Art.Line); p.Soft(a, y + 6, 4, 7, c, Art.Line); p.Soft(a + 8, y + 6, 4, 7, c, Art.Line); }
        }

        public static void Sign(Pix p, float clock) // neon on the wall behind the counter
        {
            bool off = clock % 11 > 10.8f && (int)(clock * 30) % 2 == 0; int w = Pix.Width("VOLT") * 3, x = Volt.DoorX - w / 2, y = 54, c = off ? C(0x8A7A50) : C(0xFFE05A);
            if (!off) { p.RectA(x - 10, y - 5, w + 20, 31, c, 0.08f); p.RectA(x - 6, y - 3, w + 12, 27, c, 0.10f); }
            p.Text("VOLT", x + 1, y + 2, Art.Line, 3); p.Text("VOLT", x, y, c, 3);
        }

        public static void Counter(Pix p, float clock)
        {
            var b = Volt.Counter; int x = b.X, y = b.Y - 4; p.RectA(x + 1, b.Bottom - 1, b.Width + 2, 5, Art.Line, 0.28f);
            p.Soft(x, y, b.Width, b.Height + 4, C(0x262E5C), Art.Line); p.Rect(x + 1, y + 1, b.Width - 2, 9, C(0xF1F2FF)); p.Rect(x + 1, y + 9, b.Width - 2, 1, C(0xB4B9D8));
            for (int i = 1; i < b.Width - 1; i++) p.Dot(x + i, y + 11, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 + 0.5 * Math.Sin(i * 0.07 - clock * 1.6))));
            p.Rect(x + 6, y + 14, 64, 9, C(0x141833)); for (int i = 0; i < 6; i++) { p.Rect(x + 10 + i * 10, y + 15, 5, 7, Art.Line); p.Rect(x + 11 + i * 10, y + 16, 3, 5, new[] { C(0x5CE1E6), C(0xF79AC0), C(0x7BE08A) }[(i + (int)(clock * 0.7f)) % 3]); } // phones behind glass
            p.Rect(x + 80, y + 15, 14, 7, C(0xFFCB47)); p.Line(x + 88, y + 15, x + 85, y + 18, C(0x262E5C)); p.Line(x + 85, y + 18, x + 89, y + 18, C(0x262E5C)); p.Line(x + 89, y + 18, x + 86, y + 21, C(0x262E5C));
            p.Soft(x + 76, y - 9, 18, 12, C(0x4E4A64), Art.Line); p.Rect(x + 78, y - 7, 14, 8, C(0x343A63)); p.Rect(x + 83, y + 3, 4, 2, Art.Line); // the till, seen from behind
            p.Soft(x + 8, y - 4, 10, 9, C(0xF0605A), Art.Line); p.Rect(x + 10, y - 7, 1, 4, C(0x6CC7F2)); p.Rect(x + 13, y - 8, 1, 5, C(0x7BE08A)); p.Rect(x + 15, y - 6, 1, 3, C(0xFFCB47)); // pens
        }

        public static void Chair(Pix p, int x, int y) // the comfy chair, seen from the front
        {
            int c = C(0xD9524E), d = Pix.Dark(c, 0.3f), leg = C(0x4B4358); p.Rect(x - 1, y - 8, 3, 7, leg); p.Rect(x - 8, y - 2, 17, 2, leg); foreach (int a in new[] { -8, 0, 8 }) p.Rect(x + a - 1, y, 3, 2, Art.Line);
            p.Soft(x - 5, y - 36, 11, 7, c, Art.Line); p.Soft(x - 8, y - 30, 17, 19, c, Art.Line); p.Rect(x - 4, y - 27, 9, 1, d); p.Rect(x - 4, y - 23, 9, 1, d); // head rest and back
            p.Soft(x - 9, y - 14, 19, 7, Pix.Light(c, 0.2f), Art.Line); foreach (int a in new[] { -12, 9 }) { p.Soft(x + a, y - 20, 4, 4, leg, Art.Line); p.Rect(x + a + 1, y - 16, 2, 5, Art.Line); }
        }

        public static void Tag(Pix p, int x, int y, bool owned) { p.Soft(x - 5, y, 11, 8, owned ? C(0x7BE08A) : C(0xFFFBEA), Art.Line); if (owned) { p.Line(x - 2, y + 4, x - 1, y + 5, Art.Line); p.Line(x - 1, y + 5, x + 2, y + 2, Art.Line); } else { p.Rect(x - 2, y + 2, 5, 1, C(0x565D8C)); p.Rect(x - 2, y + 4, 3, 1, C(0xF0605A)); } }
    }

    public partial class Game
    {
        Room VoltRoom()
        {
            return new Room {
                Id = "volt", Floor = Volt.Floor, Counter = Volt.Counter, Displays = Volt.Displays, Keeper = "Dot", Job = "Runs Volt", Hello = "Hi! Look around!", About = "Dot has opinions about everything in here.", Lines = Volt.Lines, Look = Volt.Dot, Person = 40, Menus = new[] { "shop" },
                Paint = VoltArt.Room, Behind = p => VoltArt.Sign(p, Clock), DrawCounter = p => VoltArt.Counter(p, Clock), DrawDisplay = DrawGoods, Prompt = GoodsPrompt, Use = UseGoods };
        }

        static Item ShopItem(string id) { return Array.Find(Data.Shop, q => q.Id == id); }
        bool OwnsDisplay(Display d) { if (d.Id == "scooter") return Scooter; var it = ShopItem(d.Id); return Own(it.Id) >= ItemMax(it); }

        string GoodsPrompt(Display d)
        {
            if (d.Id == "scooter") return "E: E-scooter, " + (Scooter ? "you have one" : Money(Data.ScooterCost));
            var it = ShopItem(d.Id); return "E: " + ItemName(it) + ", " + (!OwnsDisplay(d) ? Money(VoltPrice(it)) : it.Id == "desk" && Place == 0 ? "no room in the garage" : "you have it");
        }

        void UseGoods(Display d) { Sound("select"); Store = true; Open("shop"); Menu.Selected = d.Id == "scooter" ? Data.Shop.Length : Array.IndexOf(Data.Shop, ShopItem(d.Id)); }

        void DrawGoods(Pix p, Display d, bool near)
        {
            int x = d.X, y = d.Y;
            switch (d.Id)
            {
                case "server": Art.Server(p, x, y, Clock); break;
                case "coffee": Art.Coffee(p, x, y, true, Clock); break;
                case "plant": Art.Plant(p, x, y); break;
                case "zapper": Art.Zapper(p, x, y, Clock, false); break;
                case "board": Art.Board(p, x - 29, 57); if (near) p.Frame(x - 31, 55, 62, 34, Cyan); break;
                case "computer": Art.Desk(p, x - 24, y - 24, Math.Min(Own("computer") + 1, 3), true, Clock, 1); break;
                case "desk": Art.Desk(p, x - 24, y - 24, 1, false, Clock, 2); break;
                case "chair": p.Soft(x - 14, y - 7, 28, 9, C2, Art.Line); VoltArt.Chair(p, x, y - 3); break;
                case "scooter": p.Soft(x - 20, y - 7, 40, 9, C2, Art.Line); TownArt.Scooter(p, x, y - 3, 3); break;
            }
            if (d.H > 0) VoltArt.Tag(p, x + d.W / 2 + 1, y - 7, OwnsDisplay(d)); else VoltArt.Tag(p, x + 24, 84, OwnsDisplay(d));
        }
        static readonly int C2 = Pix.C(0xF1F2FF);
    }
}
