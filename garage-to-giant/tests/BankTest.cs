// Checks and screenshots for the bank.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        static void BankRules()
        {
            var e = new Controls { Use = true }; var g = AtRoom("bank", 12); g.Pending = 1000; StandAt(g, "machine"); Check(g.Prompt().Contains("$1,000"), "bank: the cash machine shows what is waiting");
            int cash = g.Cash; g.Update(Dt, e); bool opened = g.Menu != null && g.Menu.Id == "money" && !g.OnComputer && g.Menu.Options[g.Menu.Selected].Label == "Cash out now" && g.Cash == cash; g.Update(Dt, e); Check(opened && g.Cash - cash == 950 && g.Pending == 0, "bank: the cash machine pays out for the 5% fee");
            g.Close(); cash = g.Cash; string empty = g.Prompt(); g.Update(Dt, e); bool off = !g.Menu.Options[g.Menu.Selected].Enabled; g.Update(Dt, e); Check(empty.Contains("nothing") && off && g.Cash == cash, "bank: an empty cash machine pays nothing");

            g = AtRoom("bank", 12); StandAt(g, "investor"); string say = g.Prompt(); cash = g.Cash; g.Update(Dt, e); bool right = g.Menu != null && g.Menu.Id == "offer" && g.Menu.Options[g.Menu.Selected].Label == "Not today";
            Check(right && say.Contains("10%") && say.Contains("forever") && g.Cash == cash && g.Investors == 0, "bank: the investor says what it costs, and takes nothing until you choose"); g.Update(Dt, new Controls { Back = true }); Check(g.Menu == null && g.InShop && g.Investors == 0, "bank: and you can walk away");
            g.Update(Dt, e); g.Update(Dt, e); Check(g.Menu == null && g.Investors == 0 && g.Cash == cash, "bank: pressing E twice doesn't sell anything"); g.Update(Dt, e); Choose(g, "Take the money"); Check(g.Investors == 1 && g.Cash == cash + Homes.All[0].Investor, "bank: or take the money"); g.Close(); g.Investors = 3; cash = g.Cash; say = g.Prompt(); g.Update(Dt, e); g.Update(Dt, e); Check(say.Contains("30%") && g.Investors == 3 && g.Cash == cash, "bank: after three investors there is nothing left to sell");
            foreach (int place in new[] { 0, 1 }) foreach (int n in new[] { 0, 3 }) { g.Place = place; g.Investors = n; g.Pending = int.MaxValue; foreach (var d in g.Inside.Displays) if (Pix.Width(g.Inside.Prompt(d)) > 300) Check(false, "bank: prompt too long: " + g.Inside.Prompt(d)); }

            // The chart must stay inside its screen, whatever the numbers are
            bool fits = true; var frame = Bank.Chart; foreach (int most in new[] { -1, 0, 1, 90000, int.MaxValue })
            {
                g = AtRoom("bank", 12); g.Past.Clear(); g.DayIncome = 0; g.HideHud = true; g.Pops.Clear(); g.PX = 60; g.PY = 226; var before = (int[])g.Draw().P.Clone(); if (most >= 0) for (int i = 0; i < 14; i++) g.Past.Add(i % 2 == 0 ? most : most / 3); g.DayIncome = Math.Max(0, most); var after = g.Draw().P;
                for (int i = 0; i < after.Length; i++) if (after[i] != before[i] && !frame.Contains(i % 480, i / 480)) fits = false; if (g.IncomeBars(23).Any(b => b < 0 || b > 23)) fits = false; if (Pix.Width("Today") + Pix.Width("$" + g.GetType().GetMethod("Big", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { (float)g.DayIncome })) > frame.Width - 8) fits = false;
            }
            Check(fits, "bank: the chart fits, with no income and with far too much");
            var full = new List<float>(); foreach (int c in new[] { -5000, 0, 5000, 90000, 2000000, int.MaxValue }) { g.Cash = c; full.Add(g.VaultFull); g.Draw(); } Check(full[0] == 0 && full[5] == 1 && Enumerable.Range(1, 5).All(i => full[i] >= full[i - 1]), "bank: more money, fuller vault");

            var kinds = new HashSet<string>(); bool free = true, few = true; g = AtRoom("bank", 12); g.Close();
            for (int day = 0; day < 12; day++) foreach (float hour in new[] { 9f, 12, 16, 20 })
                {
                    g.Day = day; g.Hour = hour; Call(g, "LeaveRoom"); Call(g, "EnterRoom", "bank"); if (g.Guests.Count > 2) few = false; if (!kinds.Add(string.Join(",", g.Guests.Select(q => q.Name).ToArray()))) continue; // checked already
                    float x = g.PX, y = g.PY; if (!g.CanStand(x, y)) free = false; var reach = Bot.Reach(g); var seen = new HashSet<string>(); bool counter = false; foreach (var q in reach) { g.PX = q.X; g.PY = q.Y; if (g.AtCounter) counter = true; else if (g.Prompt().StartsWith("E: talk to ")) seen.Add(g.Prompt().Substring(11)); else if (g.NearDisplay() != null) seen.Add(g.NearDisplay().Id); }
                    if (!counter || !g.Guests.All(q => seen.Contains(q.Name)) || !g.Inside.Displays.All(d => g.Inside.Prompt(d) == "" || seen.Contains(d.Id))) free = false; g.PX = x; g.PY = y;
                }
            Check(few && free && kinds.Count > 4, "bank: you can talk to every guest, and nobody is in the way");
        }

        static void BankShots()
        {
            var g = AtRoom("bank", 14); g.Past.AddRange(new[] { 120, 260, 420, 380, 610, 900, 840, 1200, 1100, 1650 }); g.DayIncome = 1430; g.Pending = 1250; Settle(g); g.Pops.Clear(); g.PX = 240; g.PY = 200; Shot(g, "bank-1-room");
            StandAt(g, "vault"); Shot(g, "bank-2-vault"); StandAt(g, "machine"); Shot(g, "bank-3-machine"); g.Update(Dt, new Controls { Use = true }); Shot(g, "bank-4-cash-out"); g.Close();
            StandAt(g, "investor"); Shot(g, "bank-5-investor"); g.Update(Dt, new Controls { Use = true }); Shot(g, "bank-6-offer"); g.Close(); g.PX = 240; g.PY = 160; g.Update(Dt, new Controls { Use = true }); Choose(g, "Chat"); Run(g, 3, None); Shot(g, "bank-7-chat");
        }
    }
}
