// Reasons to play one more day: small tasks, requests from people in town, a bug collection and the evening recap.
// Nothing here punishes you for stopping: tasks wait for you, requests have no deadline, and there are no streaks to lose.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class TaskKind { public string Text; public int Need; }
    public class BugKind { public string Name, Hint, Fact; public int Shape, Color, Second; public float Speed; }
    public class Ask { public int Who; public float Stars; }

    public static class Daily
    {
        public const int Talk = 0, Idea = 1, Bug = 2, Streak = 3, Hits = 4, Lunch = 5, Review = 6, Post = 7;
        public static readonly TaskKind[] Tasks = {
            new TaskKind { Text = "Talk to 2 people in town", Need = 2 }, new TaskKind { Text = "Find 3 ideas in town", Need = 3 }, new TaskKind { Text = "Catch 3 bugs yourself", Need = 3 }, new TaskKind { Text = "Get a streak of 15 in code", Need = 15 },
            new TaskKind { Text = "Write 40 good bits of code", Need = 40 }, new TaskKind { Text = "Have lunch in town", Need = 1 }, new TaskKind { Text = "Check 2 pieces of AI code", Need = 2 }, new TaskKind { Text = "Post a video", Need = 1 } };
        public const int TaskPay = 80, AskPay = 500, BugPay = 60, GoldPay = 300, AllBugsPay = 2500;
        public const float TaskShare = 0.04f, AskShare = 0.5f, BigIdeaUsers = 1.25f, RareChance = 0.35f, GoldChance = 0.012f; // shares are of a day's income
        public const int MaxAsks = 2, Gold = 11;

        // The first three can always turn up. The others only when their hint is true.
        public static readonly BugKind[] Bugs = {
            B("Red Loopie", 0, 0xF0605A, 0xF0605A, 1, "Common. It turns up anywhere.", "Goes round and round, and round."), B("Typo Tick", 0, 0x6FCB6B, 0x6FCB6B, 1, "Common. It turns up anywhere.", "Lives in worsd like this one."),
            B("Copy Beetle", 0, 0xA57BF0, 0xA57BF0, 1, "Common. It turns up anywhere.", "There is always a second one."), B("Null Moth", 1, 0xB9C4E8, 0x7F8CC0, 1.25f, "Flies in the evening, after six.", "Looks like something. Is nothing."),
            B("Cookie Crawler", 2, 0xD9A066, 0x8A5A3B, 0.8f, "An early one. Look before eleven.", "Remembers every room it visited."), B("Lag Snail", 3, 0x5CC8D8, 0xF2C8A0, 0.35f, "Comes when five bugs are around.", "It will arrive. Any minute now."),
            B("Cloud Moth", 1, 0xFFFFFF, 0x7FD0F5, 1.2f, "Comes when 5,000 people use your apps.", "Light, fluffy and very expensive."), B("Robot Weevil", 0, 0x9AA3B5, 0x5CE1E6, 1.1f, "Comes with AI agents.", "Very sure of itself. Always wrong."),
            B("Polish Mite", 2, 0xFF9AD0, 0xE05AA8, 0.9f, "Comes when an app is over 100%.", "Only perfect code is good enough."), B("Friday Fever", 0, 0xFF9F45, 0xF0605A, 1.35f, "Only on Fridays.", "Do not launch near this animal."),
            B("Midnight Snail", 3, 0x6B4FC0, 0xC9B8F0, 0.4f, "Very late. After ten at night.", "It should sleep. So should you."), B("Golden Bug", 0, 0xFFD24A, 0xFFF0A8, 1.6f, "Very rare. It can be anywhere.", "Worth money every single time.") };
        static BugKind B(string name, int shape, int color, int second, float speed, string hint, string fact) { return new BugKind { Name = name, Shape = shape, Color = Pix.C(color), Second = Pix.C(second), Speed = speed, Hint = hint, Fact = fact }; }

        // What each of the ten people says when they need an app
        public static readonly string[] Asks = {
            "I need a safe way to talk to my sources. Quickly, please!", "My class wants to train together on video. Let's GO!", "Could you, um, make a helper that explains maths?", "Every budget app I tried is wrong. Impress me.", "Tech night needs a game. Something loud, darling!",
            "Customers order, I zoom. I just need the app!", "People want to order my soup from home, dear.", "Our customers deserve a tidy money app. Please.", "The ducks need a bigger stage. Gerald insists.", "I'd like to write to my grandson. Keep it simple." };
    }

    public partial class Game
    {
        // ---- Saved ----
        public readonly int[] Tasks = { -1, -1, -1 }, TaskAt = new int[3], Caught = new int[Daily.Bugs.Length]; public bool BigIdea; public List<Ask> Asks = new List<Ask>(); public int AsksDone;

        public bool TaskOk(int slot) { return Tasks[slot] >= 0 && TaskAt[slot] >= Daily.Tasks[Tasks[slot]].Need; }
        public int TasksDone { get { int n = 0; for (int i = 0; i < 3; i++) if (TaskOk(i)) n++; return n; } }
        public int Species { get { int n = 0; foreach (int c in Caught) if (c > 0) n++; return n; } }
        public int TaskReward { get { return Daily.TaskPay + (int)(DailyIncome * Daily.TaskShare); } }
        public int AskReward(Ask a) { return (int)((Daily.AskPay + DailyIncome * Daily.AskShare) * (a.Stars - 2) / 50) * 50; }

        void ForgetDaily()
        {
            for (int i = 0; i < 3; i++) { Tasks[i] = -1; TaskAt[i] = 0; } Array.Clear(Caught, 0, Caught.Length); BigIdea = PhoneOpen = MapOpen = false; Asks.Clear(); AsksDone = 0; soon.Clear(); chipTime = 0; todayBugs = 0;
            Tasks[0] = Daily.Hits; Tasks[1] = Daily.Talk; Tasks[2] = Daily.Idea; // a good first day
        }

        // ---------------------------------------------------------------- tasks

        bool CanTask(int t) { return t == Daily.Bug || t == Daily.Post ? Live.Count > 0 : t != Daily.Review || Agents.Count > 0; }

        // Finished tasks are replaced in the morning. The others wait for you.
        void NewTasks()
        {
            for (int i = 0; i < 3; i++)
            {
                if (Tasks[i] >= 0 && !TaskOk(i) && CanTask(Tasks[i])) continue;
                int old = Tasks[i], t; do t = Rng.Next(Daily.Tasks.Length); while (t == old || !CanTask(t) || Array.IndexOf(Tasks, t) >= 0); Tasks[i] = t; TaskAt[i] = 0;
            }
        }

        void Did(int task, int n) { Did(task, n, false); }
        void Did(int task, int n, bool best)
        {
            int i = Array.IndexOf(Tasks, task); if (i < 0 || TaskOk(i)) return;
            int before = TaskAt[i], need = Daily.Tasks[task].Need; TaskAt[i] = Math.Min(need, best ? Math.Max(before, n) : before + n); if (TaskAt[i] == before) return;
            if (!TaskOk(i)) { if (need <= 3 || TaskAt[i] * 2 / need != before * 2 / need) Chip(Daily.Tasks[task].Text + "  " + TaskAt[i] + "/" + need, Cyan); return; }
            int pay = TaskReward; Cash += pay; AddXp(5); Sound("done"); Chip("Done: " + Daily.Tasks[task].Text + "  +" + Money(pay), Mint);
            if (TasksDone < 3) return;
            Fame = Math.Min(3, Fame + 0.02f); AddXp(15); AddFocus(20); Soon("That's the whole list!", "You feel great: +20 focus, and you learned something.");
        }

        // ------------------------------------------------------------- requests

        void NewAsk()
        {
            if (Launches < 1 || Asks.Count >= Daily.MaxAsks || !(Asks.Count == 0 || Weekday == 0 || Weekday == 2)) return;
            var known = new List<int>(); var all = new List<int>(); for (int i = 0; i < 10; i++) if (KindOpen(Town.People[i].Likes) && !Asks.Exists(a => Town.People[a.Who].Likes == Town.People[i].Likes)) { all.Add(i); if (Friends[i] > 0) known.Add(i); }
            if (all.Count == 0) return; var from = known.Count > 0 ? known : all; var ask = new Ask { Who = from[Rng.Next(from.Count)], Stars = Math.Min(4.5f, 3 + 0.5f * Rng.Next(0, 2 + Math.Min(2, AsksDone / 2))) }; Asks.Add(ask);
            Chip("New request from " + Town.People[ask.Who].Name, HotPink);
        }

        // After a bad launch somebody asks for something you can certainly do
        void EasyWin()
        {
            var can = new List<int>(); for (int i = 0; i < 10; i++) if (KindOpen(Town.People[i].Likes) && !Asks.Exists(a => Town.People[a.Who].Likes == Town.People[i].Likes)) can.Add(i); if (can.Count == 0) return;
            if (Asks.Count >= Daily.MaxAsks) { Asks[0].Stars = Math.Min(Asks[0].Stars, 2.5f); return; } var ask = new Ask { Who = can[Rng.Next(can.Count)], Stars = 2.5f }; Asks.Add(ask); Chip(Town.People[ask.Who].Name + " believes in you: a new request", HotPink);
        }

        // After a launch: did somebody want this?
        void AnswerAsks(App a)
        {
            var ask = Asks.Find(q => Town.People[q.Who].Likes == a.Kind); if (ask == null) return; var who = Town.People[ask.Who];
            if (a.Stars < ask.Stars) { Soon(who.Name + " tried " + a.Name, "It's not quite " + ask.Stars.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " stars yet. The request stays open, so try again."); return; }
            int pay = AskReward(ask); Cash += pay; Asks.Remove(ask); AsksDone++; Friends[ask.Who] += 3; Fame = Math.Min(3, Fame + 0.03f); AddXp(15);
            Soon(who.Name + " loves " + a.Name + "!", "You got " + Money(pay) + ", and you're closer friends now.");
        }

        // --------------------------------------------------------------- the bug collection

        public bool Around(int bug)
        {
            switch (bug)
            {
                case 3: return Hour >= 18; case 4: return Hour < 11; case 5: return Bugs.Count >= 5; case 6: return TotalUsers >= 5000; case 7: return Agents.Count > 0;
                case 8: return Project != null && Project.Done > 1; case 9: return Weekday == 4; case 10: return Hour >= 22; default: return true;
            }
        }

        int PickBug()
        {
            int more = Has(Growth.BugFriend) ? 2 : 1; if (Rng.NextDouble() < Daily.GoldChance * more) return Daily.Gold; if (Rng.NextDouble() > Daily.RareChance * more) return Rng.Next(3);
            var can = new List<int>(); for (int i = 3; i < Daily.Gold; i++) if (Around(i)) can.Add(i); return can.Count == 0 ? Rng.Next(3) : can[Rng.Next(can.Count)];
        }

        void Catch(Bug b)
        {
            var k = Daily.Bugs[b.Look]; Caught[b.Look]++; todayBugs++; Did(Daily.Bug, 1);
            if (b.Look == Daily.Gold) { int pay = Daily.GoldPay + (int)(DailyIncome * 0.1f); Cash += pay; Sound("big"); Say("Golden Bug! +" + Money(pay), b.X, b.Y - 14, Gold); }
            if (Caught[b.Look] != 1) { if (b.Look != Daily.Gold) Say("Fixed!", b.X, b.Y - 14, Mint); return; }
            if (b.Look != Daily.Gold) { Cash += Daily.BugPay; Say("New: " + k.Name + "!", b.X, b.Y - 14, Gold); Sound("done"); } AddXp(6); Chip("New bug: " + k.Name + "  " + Species + "/" + Caught.Length, Gold);
            if (Species == Caught.Length) { int all = Daily.AllBugsPay + (int)(DailyIncome * 3); Cash += all; Fame = Math.Min(3, Fame + 0.15f); Soon("Every bug in the book!", "A museum pays " + Money(all) + " for your collection."); }
        }

        // ------------------------------------------------------------- news that waits its turn

        readonly List<string[]> soon = new List<string[]>(); string chipText = ""; int chipColor; float chipTime;
        void Soon(string title, string text) { soon.Add(new[] { title, text }); }
        void ShowSoon() { if (soon.Count == 0 || BannerTime > 0 || Screen != Screen.Play || Menu != null) return; ShowBanner(soon[0][0], soon[0][1]); soon.RemoveAt(0); Sound("big"); }
        void Chip(string text, int color) { chipText = text; chipColor = color; chipTime = 3.5f; }

        // --------------------------------------------------------------- the evening

        public class Teaser { public string Text; public float K; }
        public float NightTime; public int NightIncome, todayBugs, NightBugs; public List<Teaser> Tomorrow = new List<Teaser>();

        void StartNight(bool fellAsleep) { NightIncome = DayIncome; NightBugs = todayBugs; todayBugs = 0; NightTime = 0; NightTired = fellAsleep; Tomorrow = Teasers(); Screen = Screen.Night; Sound("done"); }
        public bool NightTired;

        // The three things you are closest to
        List<Teaser> Teasers()
        {
            var t = new List<Teaser>(); Action<string, float> add = (s, k) => t.Add(new Teaser { Text = s, K = Clamp(k, 0, 1) });
            if (Project != null) add(Project.Done >= 1 ? Project.Name + " is ready to launch" : Project.Name + " is getting there", Project.Done);
            if (Launches > 0) { float g; string goal = GoalText(out g); add(goal, g); } add("Coding level " + (Level + 1), Xp / XpNeeded);
            int best = -1; for (int i = 0; i < 10; i++) { int next = Friends[i] < Town.FriendAt ? Town.FriendAt : Town.BestAt; if (Friends[i] > 0 && Friends[i] < Town.BestAt && (best < 0 || next - Friends[i] < (Friends[best] < Town.FriendAt ? Town.FriendAt : Town.BestAt) - Friends[best])) best = i; }
            if (best >= 0) { int next = Friends[best] < Town.FriendAt ? Town.FriendAt : Town.BestAt; add((next - Friends[best] == 1 ? "One more chat: " : "Getting closer: ") + Town.People[best].Name + (next == Town.FriendAt ? ", friend" : ", best friend"), Friends[best] / (float)next); }
            for (int i = 0; i < Growth.Goals.Length; i++) { int n = GoalCount(i); if (i != 0 && i != 1 && i != 2 && i != 7 && !Marked(i) && n > 0) add(Growth.Goals[i].Text, n / (float)Growth.Goals[i].Need); }
            for (int i = 0; i < Fund.Length; i++) if (Fund[i] > 0 && !Built(i)) add("For the town: " + Growth.Projects[i].Name, Fund[i] / (float)Growth.Projects[i].Cost);
            if (RivalUsers > 0 && !Overtaken) add("Getting bigger than " + Rival, TotalUsers / RivalUsers);
            t.RemoveAll(q => q.K < 0.05f); t.Sort((a, b) => b.K.CompareTo(a.K)); if (t.Count > 3) t.RemoveRange(3, t.Count - 3); return t;
        }
        string NightNote { get { int d = (Day + 1) % 5; return d == 4 ? "Bills are due tomorrow evening." : d == 3 ? "Tomorrow at five: tech night at the town hall." : d == 2 ? "Wednesdays always bring a surprise." : "Seven new ideas will be waiting in town."; } }
    }
}
