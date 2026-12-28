// Checks the rules, measures the fights and plays the whole game with a bot.
// Usage: PlayTest.exe <folder for screenshots>. It never touches the player's save.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using FishingVillage;

static class PlayTest
{
    const float Dt = 1 / 60f;
    static string folder;
    static int failed;

    // Runs independent simulations side by side on half of the processor's cores, then prints them in order.
    static void SideBySide(int count, Func<int, string> run)
    {
        var lines = new string[count];
        Parallel.For(0, count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, i => lines[i] = run(i));
        foreach (var l in lines) Console.WriteLine(l);
    }

    static void Check(bool ok, string what) { Console.WriteLine((ok ? "  ok    " : "  FAIL  ") + what); if (!ok) failed++; }

    static void Shot(Game g, string name)
    {
        using (var b = new Bitmap(1100, 700, PixelFormat.Format32bppPArgb))
        {
            using (var gr = Graphics.FromImage(b)) g.Draw(gr, 1, 0, 0);
            b.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
        }
    }

    static Game NewGame(string save, int seed) { var g = new Game(save, seed); Pick(g, "New game"); return g; }

    static void Run(Game g, float seconds, Controls c) { for (float t = 0; t < seconds; t += Dt) g.Update(Dt, c); }

    static bool Pick(Game g, string label)
    {
        if (g.Menu == null) return false;
        int i = g.Menu.Options.FindIndex(o => o.Label.StartsWith(label));
        if (i < 0 || !g.Menu.Options[i].Enabled) return false;
        g.Menu.Selected = i; g.Update(Dt, new Controls { Use = true });
        return true;
    }

    static void Stand(Game g, float x, float y, float fx, float fy) { g.PX = x; g.PY = y; g.FX = fx; g.FY = fy; g.SnapCamera(); }

    // Reacts to the splash after a delay, like a person would. style: 0 good player, 1 beginner, 2 never lets go
    static bool Fight(Game g, int style, out float seconds)
    {
        float delay = style == 0 ? 0.25f : 0.5f, limit = style == 0 ? 80 : 90, since = 0; bool pulling = false, hold = true; seconds = 0;
        while (g.Fishing == Fishing.Fight && seconds < 180)
        {
            bool p = g.Pull != Pull.Calm; if (p != pulling) { pulling = p; since = 0; }
            since += Dt;
            if (style == 2) hold = true;
            else if (since > delay) hold = !pulling && g.Tension < limit - (hold ? 0 : 30);
            g.Update(Dt, new Controls { Hold = hold }); seconds += Dt;
        }
        return g.Fishing == Fishing.Land;
    }

    static void Hook(Game g, int kind, float size, float distance)
    {
        g.Hooked = g.MakeCatch(kind, size); g.BobX = g.PX + g.FX * distance; g.BobY = g.PY;
        g.Fishing = Fishing.Bite; g.StateTime = 0; g.Update(Dt, new Controls { Press = true, Hold = true });
    }

    static void FightTable()
    {
        Console.WriteLine("\nLanded out of 60, and average seconds (good player / beginner / never lets go)");
        SideBySide(4 * Data.FishCount, job =>
        {
            int gear = job / Data.FishCount, k = job % Data.FishCount;
            {
                string row = (k == 0 ? " Rod and line level " + gear + "\n" : "") + "  " + Data.Fish[k].Name.PadRight(14);
                for (int style = 0; style < 3; style++)
                {
                    int won = 0; float total = 0;
                    for (int n = 0; n < 60; n++)
                    {
                        var g = NewGame(null, n * 7 + k); g.Rod = g.Line = gear; g.Hour = 12;
                        Stand(g, 1245, 760, 1, 0);
                        Hook(g, k, 0.5f, Data.CastRange[gear] * 0.85f);
                        float s; if (Fight(g, style, out s)) won++; total += s;
                    }
                    row += string.Format("{0,4} ({1,4:0.0}s)", won, total / 60);
                }
                return row;
            }
        });
    }

    static void Rules()
    {
        Console.WriteLine("Rules");
        string save = Path.Combine(folder, "test-save", "save.txt");
        if (Directory.Exists(Path.GetDirectoryName(save))) Directory.Delete(Path.GetDirectoryName(save), true);
        var g = NewGame(save, 1);
        Check(g.Playing && g.HasSave(), "a new game starts and saves");

        g.Update(Dt, new Controls { Back = true }); Check(g.Menu != null && g.Menu.Id == "pause", "Esc opens the pause menu"); Shot(g, "15-pause");
        float hour = g.Hour; Run(g, 2, new Controls { X = 1 }); Check(g.Hour == hour && g.PX == 330, "nothing moves while paused");
        g.Update(Dt, new Controls { Back = true }); Check(g.Menu == null, "Esc closes it again");

        // Walk from home to the end of the pier using only the direction keys.
        PointF[] way = { new PointF(520, 670), new PointF(640, 740), new PointF(790, 760), new PointF(1235, 760) };
        foreach (var p in way)
            for (int i = 0; i < 900 && Game.Dist(g.PX, g.PY, p.X, p.Y) > 5; i++) g.Update(Dt, new Controls { X = p.X - g.PX, Y = p.Y - g.PY });
        Check(Game.Dist(g.PX, g.PY, 1235, 760) < 8, "you can walk from home to the end of the pier");
        Run(g, 3, new Controls { X = 1 });
        Check(Game.OnDeck(g.PX, g.PY), "you can't walk off the pier");

        g.FX = 1; g.FY = 0;
        g.Update(Dt, new Controls { Press = true, Hold = true }); Run(g, 0.7f, new Controls { Hold = true }); g.Update(Dt, new Controls());
        Check(g.Fishing == Fishing.Fly, "letting go of Space casts");
        Run(g, 0.6f, new Controls());
        Check(g.Fishing == Fishing.Wait && Game.IsWater(g.BobX, g.BobY), "the float lands in the water");
        for (int i = 0; i < 900 && g.Fishing == Fishing.Wait; i++) g.Update(Dt, new Controls());
        Check(g.Fishing == Fishing.Bite, "something bites");
        Run(g, 1.2f, new Controls());
        Check(g.Fishing == Fishing.None && g.Bag.Count == 0, "it gets away if you don't press Space");

        Hook(g, 0, 0.5f, 100); float s; Check(Fight(g, 0, out s), "a sardine can be landed");
        Run(g, 1, new Controls()); Check(g.Fishing == Fishing.Card && g.Bag.Count == 1, "it goes in the bag");
        Shot(g, "03-catch"); g.Update(Dt, new Controls { Press = true });
        Check(g.Fishing == Fishing.None, "Space closes the catch card");

        Stand(g, 640, 700, 0, -1); g.Update(Dt, new Controls { Use = true });
        Check(g.Menu != null && g.Menu.Id == "market", "E opens the market");
        g.Bag.Add(g.MakeCatch(4, 0.5f)); g.Bag.Add(g.MakeCatch(1, 0.5f)); g.Open("market");
        int expected = 0; foreach (var c in g.Bag) expected += g.PriceOf(c);
        Shot(g, "05-market"); Pick(g, "Sell everything");
        Check(g.Coins == expected && g.Bag.Count == 0, "selling pays the price shown (" + expected + " coins)");

        g.Coins = 59; g.Open("tackle"); Check(!Pick(g, "Bamboo rod") && g.Rod == 0, "you can't buy what you can't afford");
        g.Coins = 60; g.Open("tackle"); Check(Pick(g, "Bamboo rod") && g.Rod == 1 && g.Coins == 0, "buying a rod takes the money");
        Shot(g, "06-tackle"); g.Close();

        for (int i = 0; i < 8; i++) g.Bag.Add(g.MakeCatch(i % 5, 0.5f));
        Stand(g, 1235, 760, 1, 0); g.Update(Dt, new Controls { Press = true, Hold = true });
        Check(g.Fishing == Fishing.None, "a full bag stops you casting");

        g.HasSmokehouse = true; var first = g.Bag[4]; int before = g.PriceOf(first); g.Open("smoke"); Pick(g, "Hang up 8");
        Check(g.Rack.Count == 8 && g.Bag.Count == 0, "fish go on the racks");
        g.Close(); g.Update(Dt, new Controls()); g.Open("smoke"); Check(!Pick(g, "Take"), "they aren't ready straight away");
        g.Close(); g.Open("home"); Pick(g, "Go to sleep");
        Check(g.Day == 2 && g.Hour < 6.1f, "sleeping starts the next day");
        g.Favourite = 5; g.Open("smoke"); Check(Pick(g, "Take") && g.Bag.Count == 8, "they're ready in the morning");
        Check(Math.Abs(g.PriceOf(first) - before * 1.8f) <= 1, "smoked fish sell for 80% more"); g.Close();

        g.Coins = 1234; g.HasBoat = true; g.Save(); var h = new Game(save, 2); Pick(h, "Continue");
        Check(h.Coins == 1234 && h.HasBoat && h.HasSmokehouse && h.Rod == 1 && h.Bag.Count == 8 && h.Bag[0].Smoked && h.Day == 2 && h.Caught[0] == 1, "saving and loading keeps everything");
        File.WriteAllText(save, "coins=banana"); h = new Game(save, 2); Pick(h, "Continue"); Check(h.Playing && h.Rod == 1, "a damaged save falls back to the previous one");

        Stand(g, 990, 1057, 1, 0); g.Update(Dt, new Controls { Use = true }); Check(g.InBoat, "you can get in the boat");
        Run(g, 6, new Controls { X = 1 }); Check(g.PX > Game.BayX, "the boat reaches the bay");
        Run(g, 12, new Controls { X = 1 }); Check(g.PX < Game.WorldW - 50, "the boat stays on the map");
        Run(g, 14, new Controls { X = -1 }); Check(Game.IsWater(g.PX, g.PY), "the boat can't drive onto land");
        g.BoatX = g.PX = Game.BerthX + 20; g.BoatY = g.PY = Game.BerthY; g.Update(Dt, new Controls { Use = true }); Check(!g.InBoat && Game.OnDeck(g.PX, g.PY), "you can tie up and get out");
        g.Hour = 25.99f; Run(g, 1, new Controls()); Check(g.Day == 3, "you fall asleep at 2 am");
        foreach (var spot in new[] { "home", "market", "tackle", "smoke", "light", "radio" }) { var b = g.Find(spot); Stand(g, b.X, b.Y + 16, 0, -1); Check(g.Nearby() == spot, "you can use: " + b.Name); }
        Stand(g, Game.CatX, Game.CatY + 20, 0, -1); Check(g.Nearby() == "cat", "you can reach the cat");
        Directory.Delete(Path.GetDirectoryName(save), true);
    }

    // Plays the game like a careful person. Walking is counted as time, not acted out.
    static string Bot(int seed, out bool finished)
    {
        var g = NewGame(null, seed); float real = 0; int lost = 0, landed = 0; string log = ""; bool boat = false, smoke = false, bay = false; float cooldown = 0;
        Action<float> wait = s => { real += s; g.Hour = Math.Min(25.9f, g.Hour + s / Data.SecondsPerHour); };
        while (g.Caught[Data.King] == 0 && real < 5 * 3600)
        {
            if (g.Hour > 25 || (g.HasSmokehouse && g.Rack.Count > 0 && g.Hour > 24)) { g.Menu = null; g.Open("home"); Pick(g, "Go to sleep"); real += 10; bay = false; }
            if (g.Bag.Count >= g.BagSize)
            {
                wait(bay ? 32 : 12); bay = false;
                if (g.HasSmokehouse) { g.Open("smoke"); if (g.Rack.Count == 0) Pick(g, "Hang up"); else if (Pick(g, "Take")) { } g.Close(); wait(8); }
                g.Open("market"); Pick(g, "Sell everything"); g.Close();
                g.Open("tackle");
                bool more = true; while (more) { more = false; foreach (var n in new[] { Data.LineNames, Data.RodNames, Data.BagNames }) for (int i = 1; i < 4; i++) if (g.Menu != null && (g.HasBoat || i == 1) && (g.HasSmokehouse || i <= 2) && Pick(g, n[i])) more = true; }
                g.Close();
                if (!g.HasBoat) { g.Open("boat"); if (Pick(g, "Repair")) { log += string.Format(" boat {0:0}m", real / 60); boat = true; } g.Close(); }
                else if (!g.HasSmokehouse) { g.Open("smoke"); if (Pick(g, "Restore")) { log += string.Format(" smokehouse {0:0}m", real / 60); smoke = true; } g.Close(); }
                wait(8);
                continue;
            }
            if (g.HasBoat && !bay) { wait(14); bay = true; }
            g.InBoat = bay; g.BannerTime = 0;
            if (bay) { var h = g.Hotspots[1]; g.BoatX = h.X - 100; g.BoatY = h.Y; Stand(g, h.X - 100, h.Y, 1, 0); if (cooldown <= 0) { wait(4); cooldown = 60; } } else Stand(g, 1245, 760, 1, 0);
            float t = 0; Action<Controls> step = c => { g.Update(Dt, c); t += Dt; };
            step(new Controls { Press = true, Hold = true }); while (g.Fishing == Fishing.Charge && t < (bay ? 0.35f : 0.8f)) step(new Controls { Hold = true });
            while (g.Fishing == Fishing.Charge || g.Fishing == Fishing.Fly || g.Fishing == Fishing.Wait) step(new Controls());
            if (g.Fishing == Fishing.Bite) { for (int i = 0; i < 20; i++) step(new Controls()); step(new Controls { Press = true, Hold = true }); }
            float s; if (Fight(g, 1, out s)) landed++; else lost++;
            t += s; while (g.Fishing == Fishing.Land) step(new Controls());
            Run(g, 0.5f, new Controls()); g.Update(Dt, new Controls { Press = true }); real += t + 2; cooldown -= t + 2;
        }
        finished = boat && smoke && g.Caught[Data.King] > 0;
        return string.Format("  seed {0}: king after {1:0} min, day {2}, landed {3}, lost {4}, coins {5}, gear {6}{7}{8},{9}", seed, real / 60, g.Day, landed, lost, g.Coins, g.Rod, g.Line, g.BagLevel, log);
    }

    static void Screenshots()
    {
        var t = new Game(null, 3); Run(t, 0.5f, new Controls()); Shot(t, "00-title");
        var g = NewGame(null, 3); Run(g, 2, new Controls()); g.BannerTime = 0; Shot(g, "01-home");
        Stand(g, 640, 770, 0, 1); g.Coins = 34; Run(g, 0.6f, new Controls()); Shot(g, "02-village");
        g.Hour = 12; Stand(g, 1245, 760, 1, 0); Hook(g, 4, 0.7f, 130);
        for (int i = 0; i < 900 && !(g.Pull == Pull.Surge && g.PullTime < 0.6f); i++) g.Update(Dt, new Controls { Hold = g.Pull == Pull.Calm && g.Tension < 60 }); Shot(g, "04-fight");
        var b = NewGame(null, 4); b.HasBoat = b.HasSmokehouse = b.HasSold = b.InBoat = true; b.Rod = b.Line = 2; b.Hour = 14; b.Coins = 480;
        var h = b.Hotspots[1]; h.X = 1900; h.Y = 700; b.BoatX = 1760; b.BoatY = 720; Stand(b, 1760, 720, 1, 0); Run(b, 0.4f, new Controls { X = 1 }); Shot(b, "07-bay");
        var n = NewGame(null, 5); n.HasSmokehouse = n.HasBoat = n.HasSold = true; n.Hour = 21.5f; n.Rack.Add(n.MakeCatch(4, 0.5f)); Stand(n, 420, 1180, -1, 0); Run(n, 3, new Controls()); n.BannerTime = 0; Shot(n, "08-night");
        var r = NewGame(null, 5); r.HasSold = true; r.Hour = 18.3f; Stand(r, 420, 1160, -1, 0); Run(r, 0.6f, new Controls()); Shot(r, "09-ruin");
        r.Caught = new[] { 4, 3, 2, 1, 1, 2, 0, 0, 1, 0, 1, 0 }; r.Record = new[] { 0.3f, 1, 2, 3, 5, 2, 0, 0, 120, 0, 1, 0 }; r.Open("log"); Shot(r, "10-log");
        var k = NewGame(null, 6); k.Hour = 20; Stand(k, 1245, 760, 1, 0); k.Rod = k.Line = 3; Hook(k, Data.King, 0.6f, 60); float s; while (!Fight(k, 0, out s)) { Hook(k, Data.King, 0.6f, 60); } Run(k, 1, new Controls()); Shot(k, "11-king");
        Stand(r, 690, 420, 0, -1); r.Close(); r.Hour = 10; Run(r, 0.5f, new Controls()); Shot(r, "12-lighthouse");
        Stand(r, 985, 1057, 1, 0); r.Coins = 300; r.Rod = 1; Run(r, 0.5f, new Controls()); r.Open("boat"); Shot(r, "13-boat"); r.Close(); Shot(r, "14-dock");

        using (var bmp = new Bitmap(1650, 1050, PixelFormat.Format32bppPArgb)) using (var gr = Graphics.FromImage(bmp))
        {
            n.Draw(gr, 1.5f, 0, 0); var w = Stopwatch.StartNew(); for (int i = 0; i < 100; i++) { n.Clock += Dt; n.Draw(gr, 1.5f, 0, 0); }
            double ms = w.ElapsedMilliseconds / 100.0; Console.WriteLine("\nDrawing a big frame at night takes {0:0.0} ms", ms); Check(ms < 15, "fast enough for smooth movement");
        }
    }

    static int Main(string[] a)
    {
        folder = a[0]; Directory.CreateDirectory(folder);
        Rules(); Screenshots(); FightTable();
        Console.WriteLine("\nWhole game, played by a bot with beginner reactions"); var done = new bool[5]; SideBySide(5, i => Bot(i + 1, out done[i])); Check(Array.TrueForAll(done, d => d), "every bot can finish the game");
        Console.WriteLine(failed == 0 ? "\nAll checks passed." : "\n" + failed + " checks FAILED."); return failed;
    }
}
