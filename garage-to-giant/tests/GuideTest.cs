// Checks what a new player sees: things open one at a time, are explained once, and there is always a way to the next goal.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        static string Icons(Game g) { g.Open("computer"); string s = string.Join(" ", g.Menu.Options.Select(o => o.Short).ToArray()); g.Close(); return s; }
        static List<string> Explained(Game g, float seconds) { var l = new List<string>(); string last = ""; for (float t = 0; t < seconds; t += Dt) { g.Update(Dt, None); if (g.BannerTime > 0 && g.Banner != last) { last = g.Banner; if (Guide.Steps.Any(s => s.Title == last)) l.Add(last); } } return l; }

        static void GuideRules()
        {
            var g = New(null, 3, true); Check(Icons(g) == "Studio Launch Get up", "day one: three icons on the computer"); g.OpenPhone(3); Check(g.PhoneTab == 0, "and one page on the phone"); g.Update(Dt, new Controls { Right = true }); Check(g.PhoneTab == 0, "with nowhere else to go"); Shot(g, "g0-phone"); g.PhoneOpen = false;
            g.BannerTime = 0; g.Fade = 0; g.Open("computer"); Shot(g, "g1-computer"); g.Close(); Run(g, 1, None); Check(g.GuideHome == "computer" && g.GuideTown == "garage", "the arrow points at the computer"); Shot(g, "g2-garage");

            Call(g, "GoOut"); var volt = Game.Places.First(p => p.Id == "volt"); g.PX = volt.X; g.PY = volt.Y + 6; Check(!g.PlaceOpen(volt) && g.Prompt() == "Volt computers: launch an app first", "a place that isn't open yet says what to do: " + g.Prompt()); g.Update(Dt, new Controls { Use = true }); Check(!g.InShop && g.Menu == null, "and stays closed"); Call(g, "GoHome");
            foreach (var p in Game.Places.Where(p => p.Name != "")) { g.PX = p.X; g.PY = p.Y + 6; if (!g.PlaceOpen(p)) { Call(g, "GoOut"); g.PX = p.X; g.PY = p.Y + 6; if (Pix.Width(g.Prompt()) > 300) Check(false, "too long: " + g.Prompt()); Call(g, "GoHome"); } }
            foreach (var s in Guide.Steps) if (Pix.Width(s.Title) * 2 > 400 || Pix.Wrap(s.Text, 250).Count > 2 || (s.Title + s.Text).Any(c => !Pix.CanWrite(c))) Check(false, "says too much: " + s.Title);

            // The first launch, through the same screens as a player
            g.Bugs.Clear(); g.Project = Work("Goblin Golf", 0, 0, 1.1f); Call(g, "Launch"); Run(g, 4, None); g.Update(Dt, new Controls { Use = true }); g.Update(Dt, None); g.Update(Dt, new Controls { Use = true }); g.Bugs.Clear();
            Check(Icons(g) == "Studio Launch My apps Shop Money Get up", "after the first launch: the shop, money and your apps: " + Icons(g)); g.Focus = 100; for (int i = 0; i < 1200 && !(g.Banner == "New on your computer" && g.BannerTime > 0 && g.BannerTime < 3); i++) g.Update(Dt, None); Shot(g, "g7-explained"); Check(g.Banner == "New on your computer", "what is new is explained once"); while (g.BannerTime > 0) g.Update(Dt, None); var said = Explained(g, 40); g.Bugs.Clear(); Check(!said.Contains("New on your computer") && !said.Contains("Volt, the computer shop"), "explained once, and the town waits until you are there");
            Check(g.GuideTown == "volt" && g.GuideHome == "computer", "you can afford something, so the arrow points at Volt"); g.Day = 0; g.Hour = 11; Call(g, "GoOut"); g.Fade = 0; said = Explained(g, 20); Check(said.Contains("Volt, the computer shop"), "Volt is explained in town"); g.Hour = 11; g.BannerTime = 0; g.Pops.Clear(); g.SnapCamera(); Shot(g, "g3-town-arrow"); g.PX = 700; g.PY = 420; g.SnapCamera(); Run(g, 0.2f, None); Shot(g, "g4-town-far"); g.OpenMap(); Shot(g, "g5-map"); g.MapOpen = false;
            g.BannerTime = 0; Settle(g); g.Pops.Clear(); float used = Covered(g); Check(used < 0.09f, "with the goal on screen, a quiet moment still leaves it free: " + (used * 100).ToString("0.0") + "% covered"); Call(g, "GoHome");
            Own(g, 1, 0, 0, 0, 0, 0, 0, 0); Check(g.IsOpen("cafe") && !g.IsOpen("hire") && !g.IsOpen("news"), "gear opens the cafe"); int desk = Array.FindIndex(Data.Shop, i => i.Id == "desk"); g.Owns[desk] = 1; g.Update(Dt, None); Check(Icons(g).Contains("People"), "a desk opens hiring"); g.Owns[desk] = 0; Check(g.IsOpen("hire"), "and what is open stays open");
            g.Launches = 2; Check(Icons(g).Contains("News") && Icons(g).Contains("AI agents") && !g.IsOpen("bank"), "two apps: news and AI agents"); g.Launches = 3; Check(g.IsOpen("bank") && !g.IsOpen("hall"), "three apps: the bank"); g.Launches = 4; Check(g.IsOpen("hall") && !Icons(g).Contains("Office"), "four apps: the town hall"); g.Cash = 25000; Check(Icons(g).Contains("Office"), "half the money: the office");
            g.Open("computer"); Shot(g, "g6-computer-new"); g.Close();

            // Saved, and off for companies from before
            string path = Clean("guidesave.txt"); g = New(path, 3, true); g.Launches = 2; g.Update(Dt, None); g.Fade = 0; Explained(g, 30); g.Save(); var h = Continue(path); Check(h.Guided && h.Firm.Opened.SequenceEqual(g.Firm.Opened) && Explained(h, 20).All(s => !Explained(g, 0).Contains(s)), "what was explained is saved");
            File.WriteAllText(path, Version2); File.Delete(path + ".old"); h = Continue(path); Check(!h.Guided && Icons(h).Split(' ').Length >= 9 && Game.Places.All(p => h.PlaceOpen(p)) && Enumerable.Range(0, 5).All(h.TabOpen), "a company from before keeps everything");
            g = New(path, 3, true); string text = g.SaveText().Replace("company.guided=1\r\n", ""); File.WriteAllText(path, text); File.Delete(path + ".old"); Check(!Continue(path).Guided, "also one from before the guide, in the same format"); Clean("guidesave.txt");
            g = New(null, 3, true); Office(g); Check(Icons(g).Contains("AI agents") && Game.Places.All(p => g.PlaceOpen(p)), "in the office everything is open");

            // Every step can be reached, and each goal shows a way that is open
            foreach (var s in Guide.Steps) if (Game.Places.Any(p => p.Id == s.Id) && s.Need == null) Check(false, "no reason given: " + s.Id);
            g = New(null, 3, true); g.Launches = 1; g.Cash = 100; g.Project = Work("A", 0, 0, 0.1f); Check(g.GuideTown == null && g.GuideHome == null, "nothing to do right now: no arrow"); g.Hour = 23; Check(g.GuideHome == "bed" && g.GuideTown == "garage", "late at night: to bed"); g.Hour = 12; g.Day = 6; Settle(g); g.Update(Dt, None);
            g.Fade = 0; Run(g, 2, None); Settle(g); float quiet = Covered(g); for (int i = 0; i < Guide.StuckAfter + 1; i++) { Run(g, 1, None); g.Hour = 12; g.Bugs.Clear(); } g.Draw(); g.BannerTime = 0; Check(Covered(g) > quiet + 0.015f, "stuck for a while: the goal comes back");

            // The water cooler
            g = New(); Office(g); g.Focus = 50; var w = g.Spot("cooler"); g.PX = w.X; g.PY = w.Y + 10; Check(g.Nearby() == "cooler", "you can reach the water cooler"); g.Update(Dt, new Controls { Use = true }); float f = g.Focus; g.Update(Dt, new Controls { Use = true }); Check(f > 53 && f < 55 && g.Focus < f + 1, "a glass of water every two hours");
        }
    }
}
