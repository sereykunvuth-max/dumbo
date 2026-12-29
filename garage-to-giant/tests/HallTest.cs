// Checks and screenshots for the town hall.
using System;
using System.Linq;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        static Game AtHall(int day, float hour) { var g = AtRoom("hall", 12); Call(g, "LeaveRoom"); g.Day = day; g.Hour = hour; Call(g, "EnterRoom", "hall"); g.Fade = 0; return g; }
        static readonly Controls PressE = new Controls { Use = true };

        static void HallRules()
        {
            var g = AtHall(1, 12); StandAt(g, "plan0"); string before = g.Prompt(); g.Update(Dt, PressE); int cash = g.Cash, cost = Growth.Projects[0].Cost; bool open = g.Menu != null && g.Menu.Id == "fund" && !g.OnComputer;
            bool gave = Choose(g, "Give") && g.Fund[0] == cost / 10; g.Close(); StandAt(g, "plan0"); bool shows = g.Prompt().Contains("10% paid"); g.Update(Dt, PressE); bool paid = Choose(g, "Pay the rest"); g.BannerTime = 0; StandAt(g, "plan0"); bool built = g.Prompt().EndsWith("built!"); g.Update(Dt, PressE);
            Check(before.StartsWith("E: ") && open && gave && shows && paid && built && cash - g.Cash == cost && g.Menu == null, "hall: pay for a project at its poster, until it is built");
            StandAt(g, "model"); g.Update(Dt, PressE); Check(g.Menu != null && g.Menu.Id == "hall" && g.Menu.Options.Count(o => Growth.Projects.Any(t => t.Name == o.Label)) == 5, "hall: the model shows the plans");

            bool only = true; for (int day = 0; day < 7; day++) foreach (float hour in new[] { 12f, 16.9f, 17.1f }) { g = AtHall(day, hour); if ((g.Inside.Prompt(g.Inside.Displays.First(d => d.Id == "stage")) != "") != (day == 3 && hour > 17)) only = false; }
            g = AtHall(3, 18); StandAt(g, "stage"); g.Update(Dt, PressE); float fame = g.Fame; bool show = g.Menu != null && Choose(g, "Show your apps") && g.Fame > fame; StandAt(g, "stage"); g.Update(Dt, PressE); Check(only && show && g.InShop && g.Menu == null, "hall: go on stage once, and only on tech night");
            g = AtHall(3, 21.2f); bool late = g.InShop; Run(g, 1, None); late = late && g.InShop; g.Hour = 22; Run(g, .1f, None); bool shut = !g.InShop; g = AtHall(2, 20.9f); g.Hour = 21; Run(g, .1f, None); Check(late && shut && !g.InShop, "hall: closes at ten on tech night, at nine on other days");

            string bad = ""; int most = 0; for (int day = 0; day < 14; day++) foreach (float hour in new[] { 9f, 13f, 17.5f })
                {
                    g = AtHall(day, hour); var all = Bot.Reach(g); bool tech = g.Weekday == 3 && hour > 17; if (tech ? g.Guests.Count < 6 : g.Guests.Count < 1 || g.Guests.Count > 2) bad += " crowd"; most = Math.Max(most, g.Guests.Count); if (g.Guests.Select(w => w.Id).Distinct().Count() != g.Guests.Count) bad += " twins";
                    foreach (var w in g.Guests) if (!all.Any(q => { g.PX = q.X; g.PY = q.Y; return g.Prompt() == "E: talk to " + w.Name; })) bad += " " + w.Name;
                    if (!all.Any(q => { g.PX = q.X; g.PY = q.Y; return g.AtCounter; })) bad += " counter"; foreach (var d in g.Inside.Displays) if (g.Inside.Prompt(d) != "") { StandAt(g, d.Id); if (g.NearDisplay() != d || g.Prompt() != g.Inside.Prompt(d)) bad += " " + d.Id; }
                }
            Check(bad == "", "hall: up to " + most + " guests, all within reach and in nobody's way" + bad);
            g = AtHall(3, 18); var pal = g.Guests[0]; g.PX = pal.X; g.PY = pal.Y + 12; g.Update(Dt, PressE); Check(g.Talking && g.Friends[pal.Id - 20] > 0, "hall: talk to the people at tech night");
            foreach (var t in Hall.Flyers.Concat(new[] { "Hello, WWWWWWWWWWWWWW!" })) if (Pix.Width(t) > 240 || t.Any(ch => !Pix.CanWrite(ch))) Check(false, "hall: too long: " + t);
        }

        static void HallShots()
        {
            var g = AtHall(1, 14); g.Fund[0] = Growth.Projects[0].Cost; g.Fund[1] = 40000; Settle(g); g.Pops.Clear(); Shot(g, "hall-1-room"); StandAt(g, "plan1"); Shot(g, "hall-2-poster"); g.Update(Dt, PressE); Shot(g, "hall-3-fund");
            g = AtHall(3, 18.5f); Settle(g); g.Pops.Clear(); StandAt(g, "stage"); Shot(g, "hall-4-technight"); Speed(g, "hall, tech night");
            g = AtHall(5, 20); for (int k = 0; k < 5; k++) g.Fund[k] = Growth.Projects[k].Cost; Settle(g); g.Pops.Clear(); StandAt(g, "model"); Shot(g, "hall-5-all-built");
            g.PX = 90; g.PY = 162; g.Face = 0; g.Update(Dt, PressE); Shot(g, "hall-6-counter"); Choose(g, "Chat"); Run(g, 3, None); Shot(g, "hall-7-chat");
        }
    }
}
