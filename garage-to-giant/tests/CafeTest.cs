// Checks and screenshots for the Bean There cafe.
using System;
using System.Collections.Generic;
using System.Linq;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        static void CafeRules()
        {
            var use = new Controls { Use = true }; var g = AtRoom("cafe", 12); g.PX = 240; g.PY = 160; g.Focus = 20; g.Update(Dt, use); int cash = g.Cash;
            Check(Choose(g, "Coffee") && g.Focus > 39 && cash - g.Cash == 5 && g.InShop && g.Menu == null, "cafe: coffee costs $5 and wakes you up"); g.Update(Dt, use); Check(!Choose(g, "Coffee"), "cafe: one coffee every two hours"); g.Close();
            StandAt(g, "pastry"); g.Focus = 20; g.Update(Dt, use); bool lunch = g.Menu != null && g.Menu.Options[g.Menu.Selected].Label == "Lunch"; cash = g.Cash; lunch &= Choose(g, "Lunch") && cash - g.Cash == 14 && g.Focus > 59; g.Update(Dt, use); Check(lunch && g.Menu != null && !Choose(g, "Lunch"), "cafe: the pastry case sells lunch, once a day"); g.Close();
            g = AtRoom("cafe", 12); StandAt(g, "window"); g.Focus = 20; float hour = g.Hour; g.Update(Dt, use); Check(Math.Abs(g.Hour - hour - 1) < 0.05f && g.Focus > 33.9f && g.Focus < 35, "cafe: an hour by the window gives 14 focus");
            g.Hour = 20.3f; g.Focus = 20; g.Update(Dt, use); Check(g.Hour < 20.4f && g.Focus < 21 && g.InShop, "cafe: no sitting down just before closing");
            foreach (var s in Cafe.Notices) if (Pix.Wrap(s, 250).Count > 3 || s.Any(ch => !Pix.CanWrite(ch))) Check(false, "notice too long: " + s);

            // Whoever is here: you can get to them, and to everything else
            g = AtRoom("cafe", 12); string bad = ""; var seen = new HashSet<int>(); var places = new HashSet<string>(); var sizes = new HashSet<int>();
            for (int day = 0; day < 14; day++) for (int h = 8; h < 21; h++)
                {
                    g.Day = day; g.Hour = h; Call(g, "EnterRoom", "cafe"); sizes.Add(g.Guests.Count); var first = g.Guests.Select(q => q.Id).ToArray(); Call(g, "EnterRoom", "cafe"); if (!first.SequenceEqual(g.Guests.Select(q => q.Id)) || first.Distinct().Count() != first.Length) bad += " random" + day + "/" + h;
                    foreach (var q in g.Guests) seen.Add(q.Id); string key = string.Join(",", g.Guests.Select(q => q.X + ":" + q.Y).OrderBy(q => q).ToArray()); if (!places.Add(key)) continue; // the same chairs were checked before
                    if (!g.CanStand(g.PX, g.PY)) bad += " door" + day + "/" + h; var talk = new HashSet<string>(); var near = new HashSet<string>(); bool counter = false;
                    foreach (var q in Bot.Reach(g)) { g.PX = q.X; g.PY = q.Y; if (g.AtCounter) { counter = true; continue; } string t = g.Prompt(); if (t.StartsWith("E: talk to ")) talk.Add(t.Substring(11)); else if (g.NearDisplay() != null) near.Add(g.NearDisplay().Id); }
                    if (!counter || near.Count != 3 || !g.Guests.All(q => talk.Contains(q.Name))) bad += " " + day + "/" + h;
                }
            Check(bad == "" && seen.Count == 10 && sizes.Count > 2, "cafe: everybody comes by, you can reach them, and nobody is in the way" + bad);
        }

        static bool CafeTalk(Game g) { foreach (var q in Bot.Reach(g)) { g.PX = q.X; g.PY = q.Y; if (g.Prompt().StartsWith("E: talk to ")) { g.Update(Dt, new Controls { Use = true }); return true; } } return false; }

        static void CafeShots()
        {
            var g = AtRoom("cafe", 12.5f); Settle(g); g.Pops.Clear(); Shot(g, "cafe-1-room"); CafeTalk(g); Run(g, 3, None); Shot(g, "cafe-2-guest"); g.TalkTime = 0;
            g.PX = 240; g.PY = 162; g.Update(Dt, new Controls { Use = true }); Shot(g, "cafe-3-counter"); Choose(g, "Chat"); Run(g, 3, None); Shot(g, "cafe-4-basil");
            g = AtRoom("cafe", 19.8f); Settle(g); StandAt(g, "window"); g.Pops.Clear(); Shot(g, "cafe-5-evening"); StandAt(g, "notices"); g.Update(Dt, new Controls { Use = true }); Run(g, .7f, None); Shot(g, "cafe-6-notices");
        }
    }
}
