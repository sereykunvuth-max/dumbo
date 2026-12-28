// Inside the bank: the teller, the cash machine, the investor's desk, the income chart and the vault. Rooms.cs does the rest.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static class Bank
    {
        public static readonly Rectangle Floor = new Rectangle(24, 106, 432, 128), Counter = new Rectangle(188, 130, 104, 22), Chart = new Rectangle(312, 52, 84, 38);

        // The ones without a prompt are only in the way
        public static readonly Display[] Displays = {
            new Display { Id = "vault", X = 104, Y = 108, W = 44, H = 0 }, new Display { Id = "chart", X = 354, Y = 108, W = 76, H = 0 }, new Display { Id = "machine", X = 426, Y = 126, W = 24, H = 12 }, new Display { Id = "investor", X = 374, Y = 202, W = 58, H = 32 },
            new Display { Id = "couch", X = 92, Y = 200, W = 52, H = 18 }, new Display { Id = "plant", X = 50, Y = 126, W = 16, H = 10 }, new Display { Id = "plant", X = 154, Y = 126, W = 16, H = 10 },
            new Display { Id = "rope", X = 200, Y = 212, W = 6, H = 32 }, new Display { Id = "rope", X = 280, Y = 212, W = 6, H = 32 } };

        public static readonly string[] Lines = {
            "Good day. Please form an orderly queue. Yes, one person can be a queue.",
            "I have counted money for twenty years. It has never once counted on me.",
            "The vault door weighs four tons. I open it with my little finger. And a motor.",
            "Our pens are on chains because of 1987. We do not talk about 1987.",
            "You look like somebody with a plan. We also serve the other kind.",
            "I laughed at work once. There is a form about it. Page two is quite moving.",
            "Vesper buys a tenth of you, forever. Read that last word twice. I always do.",
            "The app store pays every morning, for free. Patience is our best product. Nobody asks for it." };

        public static readonly Look Sterling = new Look { Skin = 0x7A4A35, Hair = 0x8E8AA6, Do = Do.Receding, Shirt = 0x2F6B5C, Pants = 0x2F3F73, Wide = 11.5f, Tall = 17, Jaw = 2.6f, Taper = 0.2f, Iris = 0x5A3A28, EyeTall = 3, Sleepy = true, Brow = 2.2f, OneBrow = 3, Nose = 4, Mouth = 3, Beard = Beard.Moustache, Glasses = 2, Wrinkles = true, Back = 0xC9A03F };
        public static readonly Look Vesper = new Look { Skin = 0xF2C197, Hair = 0x2E2A4A, Do = Do.Undercut, Shirt = 0x453E63, Pants = 0x231F3F, Wide = 12, Tall = 16, Taper = 0.28f, Iris = 0x8F6BF0, Slant = 0.3f, Brow = 1.4f, Nose = 2, Mouth = 2, Studs = true, Back = 0x3F6F68 };
    }

    public static class BankArt
    {
        static int C(int rgb) { return Pix.C(rgb); }
        static readonly int Gold = Pix.C(0xE8B84A), Green = Pix.C(0x2F6B5C), Cream = Pix.C(0xF4EDDF);

        public static Pix Room()
        {
            var p = new Pix(480, 270); var r = new Random(4); var f = Bank.Floor; int line = Art.Line;
            p.Clear(C(0x16262B)); for (int y = 6; y < 40; y += 9) p.Rect(0, y, 480, 1, C(0x1E333A));

            // Back wall: cream above, green panels below, gold in between
            p.Rect(f.Left - 6, 36, f.Width + 12, 204, line);
            for (int y = 40; y < f.Top; y++) p.Rect(f.Left, y, f.Width, 1, Pix.Mix(C(0xE9E0D0), C(0xCFC3B2), (y - 40) / 62f));
            p.Rect(f.Left, 40, f.Width, 3, C(0x1E333A)); RoomArt.Led(p, f.Left, 43, f.Width);
            p.Rect(f.Left, 91, f.Width, 2, Gold); p.Rect(f.Left, 93, f.Width, 12, Green); for (int x = f.Left + 3; x < f.Right - 16; x += 20) p.Frame(x, 95, 16, 8, C(0x4A8A78)); p.Rect(f.Left, 105, f.Width, 1, line);

            // Marble floor
            for (int y = f.Top, k = 0; y < f.Bottom; y += 16, k++) for (int x = f.Left, i = 0; x < f.Right; x += 32, i++)
                {
                    int w = Math.Min(32, f.Right - x), h = Math.Min(16, f.Bottom - y), c = (i + k) % 2 == 0 ? C(0xE9E5E6) : C(0xD6D3DC); p.Rect(x, y, w, h, c); p.Rect(x, y, w, 1, Pix.Light(c, 0.3f)); p.Rect(x + w - 1, y, 1, h, C(0xBDB8C8)); p.Rect(x, y + h - 1, w, 1, C(0xBDB8C8));
                    int vx = x + 3 + r.Next(12), vy = y + 3 + r.Next(6); for (int n = 0; n < 12 && vx < x + w - 2 && vy < y + h - 2; n++) { p.Dot(vx, vy, C(0xBFBACB)); vx++; if (r.Next(3) == 0) vy++; } // a vein in the stone
                }
            p.RectA(f.Left, f.Top, f.Width, 5, line, 0.28f); p.RectA(f.Left, f.Top, 4, f.Height, line, 0.16f);

            // Green carpet from the door to the teller
            p.Rect(214, 156, 52, 78, line); p.Rect(215, 157, 50, 77, Green); p.Rect(217, 159, 1, 75, Gold); p.Rect(262, 159, 1, 75, Gold); p.Rect(217, 159, 46, 1, Gold);
            RoomArt.Mat(p, 52, 168, 80, 44, C(0x2A4F58)); RoomArt.Mat(p, 326, 176, 96, 38, C(0x2A4F58));

            foreach (int x in new[] { 28, 170, 296, 440 }) Column(p, x);
            Vault(p, 104, 71);
            string s = "BANK"; int sx = 240 - Pix.Width(s); p.Text(s, sx + 1, 57, line, 2); p.Text(s, sx, 56, C(0xB98A2E), 2); p.Rect(sx - 2, 74, Pix.Width(s) * 2 + 4, 1, Gold);
            var b = Bank.Chart; p.Soft(b.X - 3, b.Y - 3, b.Width + 6, b.Height + 6, C(0x4E4A64), line);
            RoomArt.FrontWall(p, 240, Cream, C(0x2F5F58), C(0x254C48), Gold); return p;
        }

        static void Column(Pix p, int x)
        {
            p.RectA(x + 12, 48, 3, 58, Art.Line, 0.18f); p.Rect(x, 48, 12, 60, Art.Line); p.Rect(x + 1, 48, 10, 59, Cream); p.Rect(x + 3, 54, 1, 48, C(0xD6CBBB)); p.Rect(x + 6, 54, 1, 48, C(0xD6CBBB)); p.Rect(x + 9, 48, 2, 59, C(0xC4B8AA));
            foreach (int y in new[] { 48, 102 }) { p.Rect(x - 2, y, 16, 7, Art.Line); p.Rect(x - 1, y + 1, 14, 5, C(0xFFFBEA)); p.Rect(x - 1, y + 4, 14, 1, Gold); }
        }

        static void Vault(Pix p, int x, int y) // the round door. What's behind its window is drawn by Inside
        {
            int s = C(0xAEB6C8); p.OvalA(x + 3, y + 3, 28, 28, Art.Line, 0.25f); p.Oval(x, y, 28, 28, Art.Line); p.Oval(x, y, 27, 27, C(0x7E88A0)); p.Oval(x, y, 24, 24, Art.Line); p.Oval(x, y, 23, 23, s); p.Oval(x - 2, y - 2, 19, 19, Pix.Light(s, 0.35f));
            for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6; int bx = x + (int)Math.Round(20 * Math.Cos(a)), by = y + (int)Math.Round(20 * Math.Sin(a)); p.Rect(bx - 1, by - 1, 3, 3, Art.Line); p.Dot(bx, by, Gold); }
            p.Oval(x, y, 16, 16, Art.Line); p.Oval(x, y, 15, 15, Gold);
            foreach (int h in new[] { -14, 9 }) { p.Rect(x - 32, y + h, 8, 6, Art.Line); p.Rect(x - 31, y + h + 1, 6, 4, s); } // hinges
        }

        // full: 0 empty, 1 up to the top
        public static void Inside(Pix p, int x, int y, float full, float clock)
        {
            const int R = 13; int top = R - (int)Math.Round(full * (R * 2 - 3));
            for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++)
                {
                    if (i * i + j * j > R * R + 4) continue; int c = Pix.Mix(C(0x1A2434), C(0x2C3C50), (j + R) / 26f), row = R - j;
                    if (full > 0 && j >= top + (Math.Abs(i) > 7 ? 1 : 0)) { int bar = i + 40 + row / 4 % 2 * 4; c = row % 4 == 3 || bar % 8 == 0 ? C(0x9A6A22) : row % 4 == 2 ? C(0xFFE59A) : C(0xF0B93C); }
                    p.Dot(x + i, y + j, c);
                }
            for (int i = 0; i < 9; i++) p.DotA(x - 9 + i, y - 1 - i, C(0xFFFFFF), 0.45f); // glass
            if (full > 0.1f) { int k = (int)(clock * 1.5f) % 5, a = x - 6 + k * 3, b = y + Math.Min(R - 3, top + 3 + k % 2 * 3); p.Dot(a, b, C(0xFFFFFF)); p.Dot(a - 1, b, C(0xFFF2C8)); p.Dot(a + 1, b, C(0xFFF2C8)); p.Dot(a, b - 1, C(0xFFF2C8)); p.Dot(a, b + 1, C(0xFFF2C8)); }
        }

        public static void Counter(Pix p, float clock)
        {
            var b = Bank.Counter; int x = b.X, y = b.Y - 4, w = b.Width; p.RectA(x + 1, b.Bottom - 1, w + 2, 5, Art.Line, 0.28f);
            p.RectA(x + 5, 91, w - 10, y - 91, C(0xBFEFE6), 0.16f); foreach (int s in new[] { 16, 24, 70 }) for (int i = 0; i < 26; i++) p.DotA(x + s + i / 2, y - 3 - i, C(0xFFFFFF), 0.3f); // the glass
            p.Rect(x + 3, 88, w - 6, 4, Art.Line); p.Rect(x + 4, 89, w - 8, 2, Gold); foreach (int s in new[] { 3, w - 7 }) { p.Rect(x + s, 88, 4, y - 86, Art.Line); p.Rect(x + s + 1, 89, 2, y - 88, Gold); }
            p.Soft(x, y, w, b.Height + 4, Green, Art.Line); p.Rect(x + 1, y + 1, w - 2, 8, Cream); p.Rect(x + 1, y + 7, w - 2, 1, C(0xC4B8AA)); p.Rect(x + 1, y + 9, w - 2, 1, Gold);
            for (int i = 1; i < w - 1; i++) p.Dot(x + i, y + 11, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 + 0.5 * Math.Sin(i * 0.07 - clock * 1.6))));
            for (int i = 0; i < 4; i++) p.Frame(x + 5 + i * 25, y + 14, 19, 9, C(0x4A8A78)); p.Oval(x + w / 2, y + 18, 6, 5, Art.Line); p.Oval(x + w / 2, y + 18, 5, 4, Gold); p.TextC("$", x + w / 2 + 1, y + 15, C(0x7A5A20));
            p.Rect(x + 44, y + 2, 16, 4, Art.Line); p.Rect(x + 45, y + 3, 14, 2, C(0xAEB6C8)); // where the money slides through
            for (int i = 0; i < 3; i++) { p.Rect(x + 14, y + 1 - i * 2, 9, 3, Art.Line); p.Rect(x + 15, y + 1 - i * 2, 7, 2, C(0x7BC08A)); } p.Rect(x + 18, y - 3, 1, 5, C(0xFFFBEA));
            p.Rect(x + 80, y - 2, 2, 6, Art.Line); for (int i = 0; i < 6; i++) p.Dot(x + 82 + i, y + 3 + i % 2, Gold); // the pen, on its chain
        }

        public static void Machine(Pix p, int x, int y, bool waiting, float clock)
        {
            p.RectA(x - 12, y - 2, 28, 4, Art.Line, 0.28f); p.Soft(x - 13, y - 46, 26, 47, Green, Art.Line); p.Rect(x - 11, y - 44, 22, 8, Gold); p.TextC("ATM", x, y - 43, C(0x5A3A14));
            p.Rect(x - 9, y - 34, 18, 12, Art.Line); p.Rect(x - 8, y - 33, 16, 10, C(0x14243A));
            if (waiting) { if (clock % 1 < 0.75f) p.TextC("$", x + 1, y - 32, C(0x7BE08A)); foreach (int s in new[] { -6, 5 }) p.Rect(x + s, y - 30 + (int)(clock * 3) % 3, 2, 2, C(0x5CE1E6)); } else { p.Rect(x - 5, y - 30, 10, 1, C(0x4F7F9A)); p.Rect(x - 5, y - 27, 6, 1, C(0x4F7F9A)); }
            for (int i = 0; i < 9; i++) p.Rect(x - 6 + i % 3 * 3, y - 19 + i / 3 * 3, 2, 2, C(0xF1F2FF)); p.Rect(x + 5, y - 18, 5, 2, Art.Line); p.Dot(x + 7, y - 15, waiting ? C(0x7BE08A) : C(0xF0605A));
            p.Rect(x - 9, y - 8, 18, 4, Art.Line); if (waiting) { p.Rect(x - 6, y - 7, 12, 4, C(0x7BC08A)); p.Rect(x - 1, y - 6, 2, 2, C(0xFFFBEA)); }
        }

        public static void InvestorDesk(Pix p, int x, int y, float clock)
        {
            p.RectA(x - 28, y - 1, 60, 4, Art.Line, 0.28f); p.Soft(x - 29, y - 22, 58, 23, C(0x39335A), Art.Line); p.Rect(x - 28, y - 21, 56, 9, C(0xF1F2FF)); p.Rect(x - 28, y - 13, 56, 1, C(0xB4B9D8));
            for (int i = 0; i < 56; i++) p.Dot(x - 28 + i, y - 11, Pix.Mix(Gold, C(0xF79AC0), (float)(0.5 + 0.5 * Math.Sin(i * 0.1 - clock * 1.6))));
            p.Rect(x - 13, y - 9, 26, 9, C(0x231F3F)); p.TextC("10%", x + 1, y - 8, Gold);
            p.Rect(x - 25, y - 20, 11, 7, C(0xB9B2C8)); p.Rect(x - 25, y - 20, 10, 6, C(0xFFFFFF)); for (int i = 0; i < 2; i++) p.Rect(x - 23, y - 18 + i * 2, 6, 1, C(0x8E8AA6)); p.Rect(x - 13, y - 19, 1, 5, Gold); // the contract
            p.Soft(x + 12, y - 28, 14, 11, C(0x4E4A64), Art.Line); p.Rect(x + 17, y - 24, 4, 3, Gold); p.Rect(x + 11, y - 18, 16, 3, Art.Line); // laptop, from behind
        }

        public static void Ropes(Pix p, int x, int y)
        {
            int far = y - 30; for (int j = far; j <= y - 1; j++) { float t = (j - far) / 29f; int sag = (int)(6 * 4 * t * (1 - t)); p.Rect(x - 1, j - 14 + sag, 3, 1, Art.Line); p.Dot(x, j - 14 + sag, C(0xD9455F)); }
            foreach (int b in new[] { far, y }) { p.OvalA(x + 1, b, 5, 2, Art.Line, 0.3f); p.Oval(x, b - 1, 4, 2, Art.Line); p.Rect(x - 1, b - 16, 3, 16, Art.Line); p.Rect(x, b - 16, 1, 15, Gold); p.Rect(x - 2, b - 18, 5, 4, Art.Line); p.Rect(x - 1, b - 17, 3, 2, C(0xFFE59A)); }
        }
    }

    public partial class Game
    {
        // Forever is a long time, so "Not today" comes first: pressing E twice never sells a part of your company.
        void OfferMenu(Menu m)
        {
            m.Title = "Vesper, investor"; int offer = Data.Investor[Place];
            m.Text = Investors >= 3 ? "\"I already own 30% of you. Even I know when to stop.\"" : "\"" + Money(offer) + " today. I keep 10% of everything you earn, forever.\"" + (Investors > 0 ? "\nInvestors already own " + Investors * 10 + "% of your company." : "");
            Add(Investors >= 3 ? "Leave" : "Not today", "", "", true, Close);
            if (Investors < 3) Add("Take the money", "+" + Money(offer), "10% of everything you earn is gone, forever. You can't undo this.", true, () => { Investors++; Cash += offer; Close(); Sound("paid"); SayMe("+" + Money(offer)); Save(); });
        }

        Room BankRoom()
        {
            return new Room {
                Id = "bank", Floor = Bank.Floor, Counter = Bank.Counter, Displays = Bank.Displays, Keeper = "Sterling", Job = "Bank teller", Hello = "Next, please.", About = "Sterling has seen a lot of money, and is not impressed.", Lines = Bank.Lines, Person = 43, Menus = new[] { "money" }, Look = Bank.Sterling,
                Paint = BankArt.Room, Behind = p => { BankArt.Inside(p, 104, 71, VaultFull, Clock); DrawIncome(p); }, DrawCounter = p => BankArt.Counter(p, Clock), DrawDisplay = DrawBankThing, Prompt = BankPrompt, Use = UseBank, Guests = BankGuests };
        }

        // From $1,000 to $10,000,000. Ten times the money is a quarter of the vault.
        public float VaultFull { get { return Cash <= 1000 ? 0 : Clamp((float)Math.Log10(Cash / 1000.0) / 4, 0, 1); } }

        // The last days and today, as bars from 0 to height. Any day with income gets at least 1.
        public int[] IncomeBars(int height)
        {
            var days = new List<int>(Past); days.Add(DayIncome); double most = 1; foreach (int d in days) most = Math.Max(most, d); var bars = new int[days.Count];
            for (int i = 0; i < bars.Length; i++) bars[i] = days[i] <= 0 ? 0 : Math.Max(1, (int)(days[i] / most * height)); return bars;
        }

        void DrawIncome(Pix p)
        {
            var b = Bank.Chart; p.Rect(b.X, b.Y, b.Width, b.Height, Pix.C(0x14243A)); for (int j = 14; j < b.Height; j += 7) p.Rect(b.X, b.Y + j, b.Width, 1, Pix.C(0x1E3450));
            p.Text("Today", b.X + 3, b.Y + 3, Faded); p.TextR("$" + Big(DayIncome), b.Right - 3, b.Y + 3, Mint);
            var bars = IncomeBars(b.Height - 15); int step = (b.Width - 4) / 15, x = b.Right - 3 - bars.Length * step; // up to 14 days and today
            for (int i = 0; i < bars.Length; i++) { bool today = i == bars.Length - 1; p.Rect(x + i * step, b.Bottom - 2 - bars[i], step - 1, bars[i] + 1, today ? Mint : NeonAt(i / 14f)); }
        }

        string BankPrompt(Display d)
        {
            switch (d.Id)
            {
                case "machine": return (int)(Pending * (1 - Data.CashOutFee)) < 1 ? "E: cash machine, nothing waiting" : "E: cash machine, " + Money(Pending) + " waiting";
                case "investor": return Investors >= 3 ? "E: investor, already owns 30% of you" : "E: investor, " + Money(Data.Investor[Place]) + " for 10% of all you earn, forever";
                case "chart": return "E: read the chart";
                case "vault": return "E: look into the vault";
            }
            return "";
        }

        void UseBank(Display d)
        {
            Sound("select");
            if (d.Id == "machine") { Store = true; Open("money"); Menu.Selected = 0; return; }
            if (d.Id == "investor") { Store = true; Open("offer"); return; }
            Pops.Clear();
            if (d.Id == "chart") { int best = DayIncome; foreach (int q in Past) best = Math.Max(best, q); SayMe(best <= 0 ? "A very flat line. For now." : best == DayIncome ? "Today is the best day yet!" : "Best day: " + Money(best)); return; }
            SayMe(Cash < 0 ? "Just a note. It says: you owe us." : VaultFull < 0.1f ? "One coin, and a lot of echo" : VaultFull < 0.5f ? "That's a start" : VaultFull < 0.9f ? "It's getting crowded in there" : "They need a bigger vault");
        }

        // The same people at the same time of the same day. Kofi likes mornings.
        void BankGuests(List<Walker> list)
        {
            if (Day % 2 == 0 && Hour < 15) list.Add(Guest(7, 324, 142, 0, false));
            if (Day % 3 != 1 && Hour >= 11 && Hour < 19) list.Add(Guest(new[] { 0, 6, 9, 2 }[Day % 4], 150, 196, 2, false));
        }

        void DrawBankThing(Pix p, Display d, bool near)
        {
            int x = d.X, y = d.Y;
            switch (d.Id)
            {
                case "machine": BankArt.Machine(p, x, y, Pending * (1 - Data.CashOutFee) >= 1, Clock); break;
                case "investor": DrawPerson(p, 44, Bank.Vesper, x - 4, y - 15, 1, 0, false); BankArt.InvestorDesk(p, x, y, Clock); break;
                case "couch": Art.Couch(p, x - 26, y - 24, true); break;
                case "plant": Art.Plant(p, x, y); break;
                case "rope": BankArt.Ropes(p, x, y); break;
                case "chart": if (near) p.Frame(Bank.Chart.X - 4, Bank.Chart.Y - 4, Bank.Chart.Width + 8, Bank.Chart.Height + 8, Cyan); break;
                case "vault": if (near) for (int i = 0; i < 160; i++) p.Dot(x + (int)Math.Round(29 * Math.Cos(i * Math.PI / 80)), 71 + (int)Math.Round(29 * Math.Sin(i * Math.PI / 80)), Cyan); break;
            }
        }
    }
}
