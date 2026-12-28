// Checks what everything else is built on: saves, homes, people, items at home and the test menu.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        // A real save from version 2, as players have them. Never change it.
        const string Version2 = "version=2\ncompany=Old Friends\nnumbers=43210 8 6 4 0 0 0 1 -1 0 0 2 1 3 -1 0 1 3 -1 1 -1 -1 -1 99\nfloats=15.25 100 0 1 -99 0 1234 0 -99\nowns=2 1 3 1 0 0 1 0\nteam=2 0\nagents=2\npast=5 10\nfound=\nfriends=0 0 0 5 0 0 0 0 0 0\ntalked=-1 -1 -1 8 -1 -1 -1 -1 -1 -1\ntasks=4 0 1 0 1 0\ncaught=0 0 0 0 0 0 0 0 0 0 0 2\nextra=1 0 0\nasks=7 35\ngrowth=5 9 0 3 1 -1 -1 -1 -1 2 0 5000\nscreen=1\nsound=0 0\nrivalasks=0\nfund=0 0 777 0 0\nstart=2026-12-28\nnews=Big = news\nproject=Taco Rocket|1|2|0|50|12.5|0|0|0|5|0|3|0\nlive0=Yap Box|2|1|0|0|0|777.5|4.5|900|0|0|5|0\n";

        static void Base() { OldSave(); NewSave(); AnotherHome(); AnotherPerson(); Decorating(); TestMode(); }
        static string Clean(string name) { string path = Path.Combine(dir, name); foreach (var end in new[] { "", ".old", ".new", ".version1", ".version2" }) File.Delete(path + end); return path; }
        static Game Continue(string path) { var h = new Game(path, 1); Choose(h, "Continue"); return h; }

        static void OldSave()
        {
            string path = Clean("oldsave.txt"); File.WriteAllText(path, Version2); var h = Continue(path);
            Check(h.Screen == Screen.Play && h.Company == "Old Friends" && h.Cash == 43210 && h.Day == 8 && h.Level == 6 && h.Launches == 4 && h.Place == 1 && h.Pending == 99 && Math.Abs(h.Hour - 15.25f) < 0.1f && h.Earned == 1234 && h.Start == new DateTime(2026, 12, 28) && h.News == "Big = news", "version 2: company, money and time");
            Check(h.Owns.Take(8).SequenceEqual(new[] { 2, 1, 3, 1, 0, 0, 1, 0 }) && h.Team.Select(s => s.Id).SequenceEqual(new[] { 2, 0 }) && h.Agents.Count == 1 && h.Agents[0].Tier == 2 && h.Project.Name == "Taco Rocket" && h.Live.Count == 1 && h.Live[0].Users == 777.5f && h.Past.SequenceEqual(new[] { 5, 10 }) && h.Bugs.Count == 1 && h.Scooter, "version 2: things, team, apps and bugs");
            Check(h.Friends[3] == 5 && h.TalkDay[3] == 8 && h.Tasks.SequenceEqual(new[] { 4, 0, 1 }) && h.TaskAt[1] == 1 && h.Caught[11] == 2 && h.BigIdea && h.Asks.Count == 1 && h.Asks[0].Who == 7 && h.Perks == 5 && h.Marks == 9 && h.Page == 3 && h.Pace == 1 && h.Fund[2] == 777 && h.RivalUsers == 5000 && h.HudFull, "version 2: friends, tasks, abilities and settings");
            Check(File.ReadAllText(path + ".version2") == Version2, "version 2: the original is kept"); h.Save(); Check(File.ReadAllText(path).StartsWith("version=3") && Continue(path).SaveText() == h.SaveText(), "version 2: saved again in the new format, nothing lost"); Clean("oldsave.txt");
        }

        static void NewSave()
        {
            // Every number and switch in the three states must reach the save
            var g = New(); string text = g.SaveText(); var forgotten = new List<string>();
            foreach (var state in new object[] { g.Me, g.Firm, g.World }) foreach (var f in state.GetType().GetFields())
            {
                if (f.Name.StartsWith("Saved")) continue; var old = f.GetValue(state); object other = null;
                if (old is int) other = (int)old == 0 ? 1 : 0; else if (old is float) other = (float)old + 1; else if (old is bool) other = !(bool)old; else if (old is string) other = old + "x"; else if (old is DateTime) other = ((DateTime)old).AddDays(7);
                if (old is int[]) { var a = (int[])old; a[0]++; if (g.SaveText() == text) forgotten.Add(f.Name); a[0]--; continue; }
                if (other == null) continue; f.SetValue(state, other); if (g.SaveText() == text) forgotten.Add(f.Name); f.SetValue(state, old);
            }
            Check(forgotten.Count == 0 && g.SaveText() == text, "nothing is forgotten in a save " + string.Join(" ", forgotten.ToArray()));

            string path = Clean("newsave.txt"); g = New(path); g.Cash = 1234; g.Save(); text = File.ReadAllText(path); Func<string, Game> load = t => { File.WriteAllText(path, t); File.Delete(path + ".old"); var h = new Game(path, 1); return h.Load() ? h : null; };
            var later = load(text.Replace("end=1", "company.robots=7\r\nend=1")); Check(later != null && later.SaveText().Contains("company.robots=7"), "lines from a newer version are kept");
            Check(load(text.Replace("me.xp=", "me.nothing=")) != null, "a missing line gets its usual value"); Check(load(text.Replace("end=1", "")) == null && load(text.Substring(0, text.Length / 2)) == null, "half a save counts as damaged");
            Check(load(text.Replace("company.cash=1234", "company.cash=lots")) == null && load(text.Replace("company.home=garage", "company.home=moon")) == null, "so does one with nonsense in it");
            var shop = Data.Shop; try { var h = load(text.Replace("company.owns=", "company.owns=jetpack:1,desk:1,")); Check(h != null && h.Own("desk") == 1, "an item that no longer exists is skipped"); } finally { Clean("newsave.txt"); } Check(shop == Data.Shop, "the shop is untouched");
        }

        // A made-up third home, to be sure that adding one really is only one entry
        static void AnotherHome()
        {
            var all = Homes.All; var o = all[1]; string path = Clean("homesave.txt");
            try
            {
                Homes.All = all.Concat(new[] { new Home { Id = "loft", Name = "loft", Title = " Loft", Door = "tower", OfferTitle = "A loft", Offer = "Higher up.", Welcome = "Nice view.", Price = 400000, Rent = 9000, Investor = 90000, Desks = 5, Big = true, Rival = true, MapW = o.MapW, Floor = o.Floor, FirstDesk = o.FirstDesk, DeskStep = o.DeskStep, Spots = new Dictionary<string, PointF>(o.Spots), Walls = o.Walls, DoorLeft = o.DoorLeft, DoorRight = o.DoorRight, StreetTop = o.StreetTop, Hall = o.Hall, Inside = o.Inside, Picture = o.Picture, City = true, WindowCount = 5, WindowStep = 76, Window = o.Window, WallTop = o.WallTop, Board = o.Board, Lamps = o.Lamps } }).ToArray();
                var g = New(path); Check(g.Home.Id == "garage" && g.NextHome.Id == "office", "you start in the garage, the office is next"); Office(g); Check(g.Home.Id == "office" && g.Cash == 40000 && g.NextHome.Id == "loft", "then a bigger one is on offer");
                g.Open("move"); Check(!Choose(g, "Move in"), "which you can't have for free"); g.Cash = 500000; g.Open("move"); Choose(g, "Move in"); Check(g.Home.Id == "loft" && g.Cash == 100000 && g.WeeklyBills >= 9000 && g.NextHome == null, "a third home works");
                for (int i = 0; i < 5; i++) g.Team.Add(new Staff { Id = i % Data.People.Length }); Own(g, 2, 1, 5, 1, 1, 1, 1, 1); Run(g, 3, None); g.Draw(); Call(g, "GoOut"); Run(g, 1, None); g.Draw(); Call(g, "GoHome"); g.Open("move"); g.Draw(); g.Team.Clear(); g.Save(); Check(Continue(path).Home.Id == "loft", "and is saved by its name");
            }
            finally { Homes.All = all; Clean("homesave.txt"); }
        }

        static void AnotherPerson()
        {
            var all = GarageToGiant.Town.People; string path = Clean("peoplesave.txt");
            try
            {
                GarageToGiant.Town.People = new[] { new Townsperson { Name = "Zed", Job = all[0].Job, About = all[0].About, Help = "", Meet = all[0].Meet, Friend = all[0].Friend, Best = all[0].Best, Love = all[0].Love, Hate = all[0].Hate, Night = all[0].Night, Talk = all[0].Talk, Likes = all[0].Likes, Gift = "focus", GiftSize = 5, Look = all[0].Look } }.Concat(all).ToArray(); // in front, so every number moves
                File.WriteAllText(path, Version2); var g = New(path); g.Friends[GarageToGiant.Town.Find("tomas")] = GarageToGiant.Town.BestAt; g.Friends[0] = GarageToGiant.Town.BestAt; g.Launches = 3; Call(g, "GoOut"); g.Asks.Add(new Ask { Who = 0, Stars = 3 });
                Check(g.Friends.Length == 11 && g.Walkers.Count(w => w.Id >= 20 && w.Id < 40) == 10, "somebody without a route is not in the street"); g.Open("contacts"); g.Draw(); g.Close(); g.MapOpen = true; g.Draw(); g.MapOpen = false; g.PhoneOpen = true; g.Draw(); g.PhoneOpen = false; Run(g, 3, None); g.Draw(); g.Save();
                GarageToGiant.Town.People = all; var h = Continue(path); Check(h.Friends[GarageToGiant.Town.Find("tomas")] == GarageToGiant.Town.BestAt && h.Friends.Sum() == GarageToGiant.Town.BestAt && h.Asks.Count == 0, "friends are saved by who they are");
            }
            finally { GarageToGiant.Town.People = all; Clean("peoplesave.txt"); }
        }

        static bool PutSomewhere(Game g, string id, int skip) { var f = g.Home.Floor; for (int y = f.Bottom / 8 * 8; y > f.Top; y -= 8) for (int x = f.Left / 8 * 8; x < f.Right; x += 8) if (g.CanPut(id, x, y) && skip-- <= 0 && g.Put(id, x, y)) return true; return false; }

        static void Decorating()
        {
            string path = Clean("roomsave.txt"); var g = New(path); g.Cash = 5000; float hour = g.Hour; g.Open("pause"); Check(Choose(g, "Decorate"), "decorating is in the pause menu"); Choose(g, "Floor lamp"); Check(g.Placing && g.Holding == "lamp" && g.Cash == 4820 && g.InBag("lamp") == 1, "you buy a lamp and hold it");
            var spot = new Point(); var f = g.Home.Floor; for (int y = f.Bottom / 8 * 8; y > f.Top && spot.X == 0; y -= 8) for (int x = 200; x < f.Right; x += 8) if (g.CanPut("lamp", x, y)) { spot = new Point(x, y); break; }
            g.HandX = f.Left; g.HandY = f.Top; g.Update(Dt, new Controls { Use = true }); Check(g.Placing && g.Holding == "lamp" && g.Room.Count == 0, "it doesn't go into a wall"); g.HandX = spot.X; g.HandY = spot.Y; g.Draw(); g.Update(Dt, new Controls { Use = true }); Check(g.Room.Count == 1 && g.InBag("lamp") == 0 && !g.CanPut("cactus", spot.X, spot.Y), "it stands where you put it, and nothing else fits there");
            Run(g, 5, None); Check(g.Hour == hour && g.Placing, "time stands still"); g.HandX = spot.X; g.HandY = spot.Y; g.Update(Dt, new Controls { Use = true }); Check(g.Holding == "lamp" && g.Room.Count == 0, "you can pick it up again"); g.Update(Dt, new Controls { Back = true }); Check(g.Room.Count == 1 && g.InBag("lamp") == 0 && g.Holding == "", "Esc puts it back"); g.Update(Dt, new Controls { Back = true }); Check(!g.Placing, "and Esc again is done");
            var h = Continue(path); Check(h.Room.Count == 1 && h.Room[0].X == spot.X && h.Room[0].Y == spot.Y, "your room is saved");

            // Pick up the coffee machine and move it
            Own(g, 1, 1, 1, 1, 1, 1, 1, 1); g.Open("decorate"); Choose(g, "Move things"); var was = g.Spot("coffee"); g.HandX = was.X; g.HandY = was.Y - 6; g.Update(Dt, new Controls { Use = true }); Check(g.Holding == "coffee", "gear can be picked up"); bool moved = false;
            for (int y = f.Bottom / 8 * 8; y > f.Top && !moved; y -= 8) for (int x = 200; x < f.Right && !moved; x += 8) { g.HandX = x; g.HandY = y; g.Update(Dt, new Controls { Use = true }); moved = g.Holding == ""; }
            var now = g.Spot("coffee"); Check(moved && now != was && !g.Walkable(now.X, now.Y - 4, 4), "and moved, and it is solid there"); g.Update(Dt, new Controls { Back = true }); Check(!g.Placing, "done");

            // Fill both homes with as much as fits: everything must stay within reach
            foreach (int place in new[] { 0, 1 })
            {
                g = New(); if (place == 1) Office(g); Own(g, 2, 1, 1, 1, 1, 1, 1, 1); var r = new Random(4); int put = 0; for (int i = 0; i < 60; i++) { var t = Things.All[r.Next(Things.All.Length)]; if (t.Gear) continue; g.Firm.Bag[Array.IndexOf(Things.All, t)]++; if (PutSomewhere(g, t.Id, r.Next(60))) put++; }
                bool all = Reached(g).Exists(q => q.Y > g.Home.StreetTop); foreach (string what in new[] { "computer", "bed", "coffee" }) { bool reach = false; foreach (var q in Reached(g)) { g.PX = q.X; g.PY = q.Y; if (g.Nearby() == what) { reach = true; break; } } if (!reach) { all = false; Console.WriteLine("        can't reach: " + what); } }
                Check(put > 5 && all, g.Home.Name + ": with " + put + " things in it you still get everywhere"); g.Hour = 20; g.PX = g.Spot("door").X; g.PY = g.Home.Inside; g.Fade = g.BannerTime = 0; g.SnapCamera(); Run(g, 0.3f, None); Shot(g, "decorated " + g.Home.Name);
                g.Open("decorate"); Shot(g, "decorate menu " + g.Home.Name); Choose(g, "Beanbag"); Shot(g, "placing " + g.Home.Name); g.Placing = false; g.Holding = "";
            }
            g = New(); g.Firm.Bag[0] = 1; PutSomewhere(g, "lamp", 0); Office(g); Check(g.Room.Count == 0 && g.InBag("lamp") == 1, "when you move, your things come along in the bag");
            g.Things2(); Clean("roomsave.txt");
        }

        // Walks from the door to everywhere you can get
        static List<PointF> Reached(Game g)
        {
            var from = new PointF(g.Spot("door").X, g.Home.Inside); var seen = new HashSet<PointF> { from }; var todo = new Queue<PointF>(seen);
            while (todo.Count > 0) { var c = todo.Dequeue(); foreach (var d in new[] { new PointF(4, 0), new PointF(-4, 0), new PointF(0, 4), new PointF(0, -4) }) { var q = new PointF(c.X + d.X, c.Y + d.Y); if (g.Walkable(q.X, q.Y, 5) && seen.Add(q)) todo.Enqueue(q); } } return seen.ToList();
        }

        // Bonuses are only a possibility for now, so check them with one that is made up
        static void Things2(this Game g)
        {
            var lamp = Things.Find("lamp"); Check(Things.All.All(t => t.Earn == 0 && t.Rest == 0), "no item gives a bonus yet, so the balance is as before");
            try { lamp.Earn = 0.02f; PutSomewhere(g, "lamp", 0); Check(Math.Abs(g.EarnBonus - 1.02f) < 0.0001f, "but one can"); g.Firm.Bag[0]++; PutSomewhere(g, "lamp", 0); Check(g.Room.Count == 2 && Math.Abs(g.EarnBonus - 1.02f) < 0.0001f, "and only the first of its kind counts"); lamp.Earn = 9; Check(g.EarnBonus <= 1 + Things.MostBonus, "and never too much"); } finally { lamp.Earn = 0; }
        }

        static void TestMode()
        {
            var g = New(); g.Update(Dt, new Controls { Test = true }); Check(g.Menu == null, "players never get the test menu"); g.Testing = true; g.Update(Dt, new Controls { Test = true }); Check(g.Menu != null && g.Menu.Id == "test", "in test mode F1 opens it"); Shot(g, "test menu");
            g.Open("test"); var names = g.Menu.Options.Select(o => o.Label).ToList(); string broken = "";
            foreach (string name in names) { try { g = New(); g.Testing = true; g.Open("test"); if (!Choose(g, name)) broken += name + "; "; Run(g, 2, None); g.Draw(); if (g.Menu != null) g.Close(); g.Open("test"); Choose(g, name); Run(g, 1, None); g.Draw(); } catch (Exception e) { broken += name + ": " + e.GetType().Name + " " + e.StackTrace.Split('\n')[0].Trim() + "; "; } }
            Check(names.Count > 15 && broken == "", names.Count + " things in the test menu work " + broken);
        }
    }
}
