// Reads saves from versions 1 and 2, which were rows of numbers in a fixed order. Nothing here changes any more: new values go in State.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GarageToGiant
{
    public partial class Game
    {
        static int[] OldInts(string s) { return Array.ConvertAll(s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), Keeper.ToInt); }
        static void Fill(int[] to, int[] from, int min) { for (int i = 0; i < Math.Min(to.Length, from.Length); i++) to[i] = Math.Max(min, from[i]); }

        bool LoadOld(Dictionary<string, string> d, int version)
        {
            var live = new List<App>(); for (int i = 0; d.ContainsKey("live" + i); i++) live.Add(Keeper.Unpack(d["live" + i]));
            var n = OldInts(d["numbers"]); var f = Array.ConvertAll(d["floats"].Split(' '), Keeper.ToFloat); var owns = OldInts(d["owns"]); var team = OldInts(d["team"]); var project = Keeper.Unpack(d["project"]); bool first = version == 1;
            if (!first && n.Length == 23) n = n.Concat(new[] { 0 }).ToArray(); // from before the store paid once a day
            if (n.Length != (first ? 14 : 24) || f.Length != (first ? 6 : 9)) return false;
            if (first)
            {
                // Prices became realistic: 10 times the money, 20 times the users.
                n = n.Concat(new[] { -1, 0, 0, 0, -1, 0, -1, -1, -1, 0 }).ToArray(); f = f.Concat(new[] { 0f, 0, -99 }).ToArray(); n[0] *= 10; n[9] *= 10; f[5] *= 10; n[13] = Math.Min(n[13], Data.MaxAds);
                foreach (var a in live) { a.Users *= 20; a.Best *= 20; }
            }
            var agents = first ? new int[0] : OldInts(d["agents"]); var past = first ? new int[0] : OldInts(d["past"]); var found = first ? new int[0] : OldInts(d["found"]);
            if (owns.Length != 8 || n[7] < 0 || n[7] > 1 || n[6] < 0 || n[6] >= Data.Kinds.Length || n[1] < 0 || n[11] < 0 || n[11] > Data.Goals.Length || n[13] < 0 || n[13] > Data.MaxAds || n[17] < 0 || n[22] < -1 || n[22] >= Data.Kinds.Length || team.Length > 4 || agents.Length > Data.MaxAgents) return false;
            for (int i = 0; i < 8; i++) if (owns[i] < 0 || owns[i] > Data.Shop[i].Max) return false;
            foreach (int t in team) if (t < 0 || t >= Data.People.Length) return false;
            foreach (int t in agents) if (t < 0 || t >= Data.Ais.Length) return false;
            var start = first ? DateTime.MinValue : DateTime.ParseExact(d["start"], "yyyy-MM-dd", CultureInfo.InvariantCulture);

            Reset(); Company = d["company"]; Fill(Owns, owns, 0); foreach (int t in team) Team.Add(new Staff { Id = t }); foreach (int t in agents) Agents.Add(new Agent { Tier = t }); Past.AddRange(past); Found.AddRange(found); if (!first) { Start = start; News = d["news"]; } Project = project; Live.AddRange(live);
            Cash = n[0]; Day = n[1]; Level = Math.Max(1, n[2]); Launches = n[3]; Investors = n[4]; Unpaid = n[5]; Hot = n[6]; Place = n[7]; LastKind = n[8]; WeekIncome = n[9]; Squashed = n[10]; Goal = n[11]; Firm.SavedBugs = n[12]; Ads = n[13]; PostDay = n[14]; DayIncome = n[15]; Firm.SavedChanges = n[16]; Ideas = n[17]; IdeaDay = n[18]; Scooter = n[19] == 1; LunchDay = n[20]; HallDay = n[21]; NextHot = n[22]; Pending = Math.Max(0, n[23]);
            Hour = Clamp(f[0], Data.DayStart, Data.DayEnd - 0.1f); Focus = Clamp(f[1], 0, 100); Xp = f[2]; Fame = f[3]; CoffeeAt = f[4]; Owed = f[5]; Earned = f[6]; CloudBill = f[7]; CafeAt = f[8];
            string s; HudFull = d.TryGetValue("screen", out s) && s == "1"; askRival = d.TryGetValue("rivalasks", out s) && s == "1"; if (d.ContainsKey("friends")) { Fill(Friends, OldInts(d["friends"]), 0); Fill(TalkDay, OldInts(d["talked"]), -1); }
            if (d.ContainsKey("growth"))
            {
                var g = OldInts(d["growth"]); Perks = g[0] & 1023; Marks = g[1] & 1023; Made |= g[2] & 63; Page = Math.Max(0, Math.Min(Growth.Notes.Length + 1, g[3])); Pace = g[4] < 0 || g[4] > 2 ? 0 : g[4]; SwapDay = g[5]; WindDay = g[6]; MarketDay = g[7]; RivalDay = g[8]; RivalSeen = Math.Max(0, g[9]); Overtaken = g[10] == 1; RivalUsers = Math.Max(0, g[11]);
                Fill(Fund, OldInts(d["fund"]), 0); for (int i = 0; i < Fund.Length; i++) Fund[i] = Math.Min(Growth.Projects[i].Cost, Fund[i]);
            }
            if (!d.ContainsKey("tasks")) { if (Launches > 0) NewTasks(); return true; } // from before the phone: simply start with new tasks
            var t2 = OldInts(d["tasks"]); var e = OldInts(d["extra"]); var q = OldInts(d["asks"]); Fill(Caught, OldInts(d["caught"]), 0);
            for (int i = 0; i < 3; i++) if (t2[i] >= 0 && t2[i] < Daily.Tasks.Length) { Tasks[i] = t2[i]; TaskAt[i] = Math.Max(0, t2[i + 3]); }
            BigIdea = e[0] == 1; AsksDone = e[1]; todayBugs = e[2]; for (int i = 0; i + 1 < q.Length; i += 2) if (q[i] >= 0 && q[i] < 10) Asks.Add(new Ask { Who = q[i], Stars = q[i + 1] / 10f });
            return true;
        }
    }
}
