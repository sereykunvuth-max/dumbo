// The town you can walk around in: the map, its people, cars and birds, and what you can do at each place.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class TownPlace { public string Id, Name; public int X, Y; }
    public class Walker { public string Name; public Look Look; public PointF[] Route; public int Step, Id, Line, Face = 1; public float X, Y, Speed, Walk, Wait; public bool Scooter, Sits; }
    public class Car { public float X, Speed, Now; public int Y, Color, Kind; } // Kind: 0 car, 1 bus, 2 delivery van
    public class Bird { public float X, Y, VX, VY, Up, Timer; public bool Gull; }

    public partial class Game
    {
        public const int TownW = 1440, TownH = 1000, IdeasADay = 7;

        // ---- Saved ----
        public int Ideas, IdeaDay = -1, LunchDay = -1, HallDay = -1, NextHot = -1; public bool Scooter; public float CafeAt = -99;
        public List<int> Found = new List<int>();

        // ---- Not saved ----
        public List<Walker> Walkers = new List<Walker>(); public List<Car> Cars = new List<Car>(); public List<Bird> Birds = new List<Bird>();
        List<PointF> ideaSpots; int ideaSpotsDay = -1; Walker talkWalker;

        public static readonly TownPlace[] Places = {
            new TownPlace { Id = "garage", Name = "Your garage", X = 118, Y = 250 }, new TownPlace { Id = "volt", Name = "Volt computers", X = 330, Y = 250 }, new TownPlace { Id = "cafe", Name = "Bean There cafe", X = 495, Y = 250 },
            new TownPlace { Id = "tower", Name = "Office tower", X = 880, Y = 250 }, new TownPlace { Id = "bank", Name = "Bank", X = 1065, Y = 250 }, new TownPlace { Id = "hall", Name = "Town hall", X = 1260, Y = 250 },
            new TownPlace { Id = "truck", Name = "Taco truck", X = 420, Y = 792 }, new TownPlace { Id = "house", Name = "", X = 875, Y = 610 }, new TownPlace { Id = "house", Name = "", X = 1025, Y = 610 }, new TownPlace { Id = "house", Name = "", X = 1175, Y = 610 }, new TownPlace { Id = "house", Name = "", X = 1325, Y = 610 },
            new TownPlace { Id = "bench", Name = "", X = 430, Y = 438 }, new TownPlace { Id = "bench", Name = "", X = 590, Y = 590 }, new TownPlace { Id = "bench", Name = "", X = 120, Y = 604 }, new TownPlace { Id = "bench", Name = "", X = 760, Y = 792 }, new TownPlace { Id = "bench", Name = "", X = 1200, Y = 792 }
        };
        public static readonly Rectangle[] Buildings = { new Rectangle(50, 100, 170, 150), new Rectangle(270, 120, 120, 130), new Rectangle(430, 130, 130, 120), new Rectangle(800, 0, 160, 250), new Rectangle(1000, 110, 130, 140), new Rectangle(1170, 90, 180, 160),
            new Rectangle(820, 480, 110, 130), new Rectangle(970, 480, 110, 130), new Rectangle(1120, 480, 110, 130), new Rectangle(1270, 480, 110, 130) };
        public static readonly Rectangle Truck = new Rectangle(380, 756, 80, 34), Pier = new Rectangle(1000, 850, 44, 130), Fountain = new Rectangle(520, 470, 60, 34), Lighthouse = new Rectangle(1340, 850, 44, 40);
        public static readonly Point[] Trees = { new Point(30, 236), new Point(244, 238), new Point(410, 236), new Point(600, 238), new Point(640, 230), new Point(780, 238), new Point(980, 238), new Point(1150, 238), new Point(1380, 238), new Point(1416, 230),
            new Point(60, 430), new Point(110, 450), new Point(180, 424), new Point(300, 430), new Point(370, 460), new Point(480, 430), new Point(620, 430), new Point(650, 500), new Point(50, 520), new Point(40, 600), new Point(180, 640), new Point(270, 632), new Point(350, 644), new Point(440, 600), new Point(500, 640), new Point(650, 620), new Point(420, 530),
            new Point(820, 440), new Point(950, 450), new Point(950, 560), new Point(1100, 440), new Point(1100, 560), new Point(1250, 450), new Point(1250, 560), new Point(1400, 450), new Point(1410, 560) };
        public static readonly Point[] Palms = { new Point(60, 830), new Point(210, 860), new Point(320, 822), new Point(560, 850), new Point(700, 826), new Point(880, 856), new Point(1130, 830), new Point(1260, 858) };
        public static readonly int[] LampX = { 40, 160, 290, 410, 580, 660, 800, 980, 1140, 1370 };

        public bool InLake(float x, float y, float r) { float a = (x - 240) / (128 + r), b = (y - 530) / (56 + r * 0.7f); return a * a + b * b < 1; }

        public bool TownFree(float x, float y, float r)
        {
            if (x < 14 || x > TownW - 14 || y < 246) return false;
            bool pier = x > Pier.Left + 5 && x < Pier.Right - 5 && y < Pier.Bottom - 6; if (y > 892 && !pier) return false;
            foreach (var b in Buildings) if (x > b.Left - r && x < b.Right + r && y > b.Top && y < b.Bottom + 2) return false;
            if (InLake(x, y, r)) return false;
            foreach (var b in new[] { Truck, Fountain, Lighthouse }) if (x > b.Left - r && x < b.Right + r && y > b.Top + 8 && y < b.Bottom + 1) return false;
            foreach (var t in Trees) if (Math.Abs(x - t.X) < 5 + r && y > t.Y - 6 && y < t.Y + 3) return false;
            foreach (var t in Palms) if (Math.Abs(x - t.X) < 3 + r && y > t.Y - 5 && y < t.Y + 3) return false;
            return true;
        }

        // ------------------------------------------------------ going in and out

        public string HomeDoor { get { return Place == 0 ? "garage" : "tower"; } }

        void GoOut()
        {
            if (Walkers.Count == 0) FillTown();
            Out = true; var d = Array.Find(Places, q => q.Id == HomeDoor); PX = d.X; PY = d.Y + 12; Face = 1; Fade = 0.7f; Sound("select"); SnapCamera();
        }

        void GoHome()
        {
            Out = false; var d = Spot("door"); PX = d.X; PY = Floor.Bottom - 8; Face = 0; Fade = 0.7f; Sound("select"); SnapCamera(); Save();
        }

        void FillTown()
        {
            var r = new Random(7); Walkers.Clear(); Cars.Clear(); Birds.Clear();
            float[][] routes = { new float[] { 40, 272, 660, 272, 660, 376, 40, 376 }, new float[] { 660, 370, 30, 370, 30, 272, 660, 266 }, new float[] { 800, 272, 1410, 272, 1410, 372, 800, 372 }, new float[] { 1400, 632, 700, 632, 700, 736, 1400, 736 }, new float[] { 300, 410, 560, 410, 610, 540, 560, 640, 400, 640, 400, 480 },
                new float[] { 60, 736, 1400, 736, 1400, 626, 60, 626 }, new float[] { 120, 810, 900, 800, 960, 870, 300, 874 }, new float[] { 1390, 376, 780, 376, 780, 620, 1390, 620 }, new float[] { 1100, 800, 1300, 820, 1200, 880, 1060, 876 }, new float[] { 392, 420, 392, 650, 90, 652, 90, 470, 200, 440 } };
            for (int i = 0; i < 10; i++)
            {
                var p = new List<PointF>(); for (int k = 0; k < routes[i].Length; k += 2) p.Add(new PointF(routes[i][k], routes[i][k + 1])); int at = r.Next(p.Count);
                Walkers.Add(new Walker { Id = 20 + i, Name = Town.People[i].Name, Look = Faces.Town[i], Route = p.ToArray(), Step = (at + 1) % p.Count, X = p[at].X, Y = p[at].Y, Speed = i == 5 ? 90 : i == 1 ? 58 : 22 + i * 2, Scooter = i == 5 });
            }
            int[] ys = { 311, 337, 671, 697 }; for (int i = 0; i < 9; i++) Cars.Add(new Car { X = r.Next(TownW), Y = ys[i % 4], Speed = (i % 2 == 0 ? -1 : 1) * (54 + r.Next(26)), Color = i % 6, Kind = i == 3 ? 1 : i % 4 == 2 ? 2 : 0 });
            for (int i = 0; i < 16; i++) Birds.Add(new Bird { X = i < 9 ? 470 + r.Next(170) : 100 + r.Next(1100), Y = i < 9 ? 512 + r.Next(50) : 820 + r.Next(66), Gull = i >= 9 });
        }

        public List<PointF> IdeaSpots()
        {
            if (ideaSpotsDay == Day) return ideaSpots;
            var r = new Random(Day * 31 + 7); ideaSpots = new List<PointF>(); ideaSpotsDay = Day;
            while (ideaSpots.Count < IdeasADay) { int x = 30 + r.Next(TownW - 60), y = 256 + r.Next(630); if (TownFree(x, y, 12) && !OnRoad(y) && ideaSpots.TrueForAll(q => Dist(q.X, q.Y, x, y) > 180)) ideaSpots.Add(new PointF(x, y)); }
            return ideaSpots;
        }
        static bool OnRoad(float y) { return y > 296 && y < 352 || y > 656 && y < 712; }

        // --------------------------------------------------------------- moving

        void UpdateTown(float dt)
        {
            if (IdeaDay != Day) { IdeaDay = Day; Found.Clear(); }
            var spots = IdeaSpots();
            for (int i = 0; i < spots.Count; i++) if (!Found.Contains(i) && Dist(PX, PY, spots[i].X, spots[i].Y) < 13)
                {
                    Found.Add(i); Did(Daily.Idea, 1); Rest(10); Sound("star" + Math.Min(4, Found.Count - 1)); for (int k = 0; k < 12; k++) Sparks.Add(new Spark { X = PX, Y = PY - 22, VX = Rand(-50, 50), VY = Rand(-60, 10), Gravity = 120, Life = Rand(0.3f, 0.7f), Color = k % 2 == 0 ? Gold : White });
                    if (Project != null) { Project.Design += Project.Needed * 0.03f; SayMe("Idea! " + Project.Name + " looks better"); } else { Ideas++; SayMe("An idea for your next app!"); }
                    if (Found.Count == IdeasADay) { AddXp(20); BigIdea = true; Confetti(); Sound("big"); ShowBanner("You have a BIG idea!", "All seven found. Your next launch gets 25% more users."); }
                }
            FindNotes();
            foreach (var w in Walkers)
            {
                if (w.Wait > 0) { w.Wait -= dt; w.Walk = 0; continue; }
                var t = w.Route[w.Step]; float dx = t.X - w.X, dy = t.Y - w.Y, d = (float)Math.Sqrt(dx * dx + dy * dy), step = w.Speed * dt;
                if (d <= step + 1) { w.Step = (w.Step + 1) % w.Route.Length; continue; }
                float nx = w.X + dx / d * step, ny = w.Y + dy / d * step; if (Dist(nx, ny, PX, PY) < 12) { w.Walk = 0; continue; } // waits for you to move
                w.X = nx; w.Y = ny; w.Walk += dt; w.Face = Math.Abs(dx) > Math.Abs(dy) ? (dx < 0 ? 2 : 3) : (dy < 0 ? 0 : 1);
            }
            foreach (var c in Cars)
            {
                int dir = Math.Sign(c.Speed), half = c.Kind == 1 ? 40 : 24; bool stop = false; Func<float, float, bool> ahead = (x, y) => y > c.Y - 14 && y < c.Y + 8 && (x - c.X) * dir > 0 && (x - c.X) * dir < half + 38;
                if (ahead(PX, PY)) { stop = true; if (Math.Abs(c.Now) > 30) Sound("no"); }
                foreach (var w in Walkers) if (ahead(w.X, w.Y)) stop = true;
                foreach (var o in Cars) if (o != c && o.Y == c.Y && (o.X - c.X) * dir > 0 && (o.X - c.X) * dir < half + (o.Kind == 1 ? 40 : 24) + 14) stop = true;
                c.Now += ((stop ? 0 : c.Speed) - c.Now) * Math.Min(1, dt * (stop ? 9 : 2)); c.X += c.Now * dt; if (c.X > TownW + 90) c.X = -90; if (c.X < -90) c.X = TownW + 90;
            }
            foreach (var b in Birds)
            {
                if (b.Up <= 0 && Dist(b.X, b.Y, PX, PY) < 34) { float a = (float)Math.Atan2(b.Y - PY, b.X - PX) + Rand(-0.6f, 0.6f); b.VX = (float)Math.Cos(a) * 80; b.VY = (float)Math.Sin(a) * 50; b.Up = 0.1f; b.Timer = Rand(1.4f, 2.4f); }
                if (b.Up > 0) { b.Timer -= dt; b.X += b.VX * dt; b.Y += b.VY * dt; b.Up = b.Timer > 0 ? Math.Min(34, b.Up + dt * 50) : b.Up - dt * 40; if (b.Up <= 0) { b.Up = 0; b.X = Clamp(b.X, 20, TownW - 20); b.Y = Clamp(b.Y, 390, 886); } }
                else if (Rng.NextDouble() < dt * 0.8) { b.X += Rng.Next(-3, 4); b.VX = Rng.Next(2) == 0 ? -1 : 1; }
            }
        }

        // ------------------------------------------------------ what's near you

        Walker NearWalker() { Walker best = null; foreach (var w in Walkers) if (Dist(PX, PY, w.X, w.Y) < 26 && (best == null || Dist(PX, PY, w.X, w.Y) < Dist(PX, PY, best.X, best.Y))) best = w; return best; }
        public TownPlace NearPlace() { foreach (var p in Places) if (Math.Abs(PX - p.X) < (p.Id == "truck" ? 34 : 15) && PY > p.Y - 4 && PY < p.Y + 22) return p; return null; }

        string TownPrompt()
        {
            if (InShop) return RoomPrompt();
            var p = NearPlace(); if (p != null)
            {
                if (p.Id == HomeDoor) return "E: go inside"; if (p.Id == "tower") return "E: ask about the free floor"; if (p.Id == "garage") return "Your old garage. It smells of pizza."; if (p.Id == "house") return "Somebody lives here"; if (p.Id == "bench") return "E: sit down for an hour";
                return ShopOpen(p.Id) ? "E: " + (Array.Exists(Rooms, r => r.Id == p.Id) ? "go into " : "") + (p.Id == "volt" ? "Volt" : p.Id == "bank" || p.Id == "hall" ? "the " + p.Name.ToLower() : p.Name) + (p.Id == "hall" && Weekday == 3 && Hour >= 17 ? ": tech night!" : "") : p.Name + ": closed, opens at 8 am";
            }
            var w = NearWalker(); if (w != null) return "E: talk to " + w.Name; if (NearStop() >= 0) return "E: take the bus"; if (NearMarket) return "E: Night market";
            if (Day == 0 && Found.Count == 0) return "Look for ideas around town. New ones every day.";
            return "";
        }

        bool ShopOpen(string id) { return id == "hall" ? Hour < (Weekday == 3 ? 22 : 21) : id == "truck" ? Hour >= 10 : Hour < 21; }

        void UseTown()
        {
            var p = NearPlace();
            if (p == null)
            {
                var w = NearWalker(); if (w != null) TalkToWalker(w); else if (NearStop() >= 0) { Sound("select"); Open("bus"); } else if (NearMarket) { Sound("select"); Open("market"); }
                return;
            }
            if (p.Id == HomeDoor) { GoHome(); return; }
            switch (p.Id)
            {
                case "garage": case "house": Sound("no"); return;
                case "tower": Store = true; Open("move"); return;
                case "bench": if (Hour > 22) { SayMe("It's late. Better go home."); return; } PassTime(1, false); Hour += 1; PayHour(); AddFocus(14); Face = 1; Sound("done"); SayMe("Ahh. +14 focus"); return;
            }
            if (!ShopOpen(p.Id)) { Sound("no"); return; }
            if (Array.Exists(Rooms, r => r.Id == p.Id)) { EnterRoom(p.Id); return; }
            Sound("select"); Store = true; Open(p.Id);
        }

        void TownMenu(Menu m)
        {
            switch (m.Id)
            {
                case "cafe":
                    m.Title = "Bean There cafe"; m.Text = "It smells of coffee and laptops.";
                    Add("Coffee", "$5", "Gives you 20 focus. One every 2 hours.", TotalHours - CafeAt >= 2 && Cash >= 5, () => { Cash -= 5; CafeAt = TotalHours; Eat(20); });
                    Add("Lunch", LunchDay == Day ? "Again tomorrow" : "$14", "Gives you 40 focus. Once a day.", LunchDay != Day && Cash >= 14, () => { Cash -= 14; LunchDay = Day; Eat(40); }); AddChat();
                    Add("Leave", "", "", true, Close); break;
                case "truck":
                    m.Title = "Taco truck"; m.Text = "\"Three tacos? I'll make it four.\"";
                    Add("Tacos by the sea", LunchDay == Day ? "Again tomorrow" : "$11", "Gives you 40 focus. One lunch a day.", LunchDay != Day && Cash >= 11, () => { Cash -= 11; LunchDay = Day; Eat(40); });
                    Add("Leave", "", "", true, Close); break;
                case "hall": HallMenu(m); break;
                case "offer": OfferMenu(m); break;
                case "fund": FundMenu(m); break;
                case "bus": BusMenu(m); break;
                case "market": MarketMenu(m); break;
                case "perk": PerkMenu(m); break;
                case "rival": RivalMenu(m); break;
            }
        }
        void Eat(int focus) { if (focus >= 40) Did(Daily.Lunch, 1); AddFocus(focus); Close(); Sound("drink"); SayMe("+" + focus + " focus"); Save(); }
    }
}
