// The long run: abilities you choose, projects that change the town, and the notes left by whoever had your garage before you.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class Perk { public string Name, Info; }
    public class Milestone { public string Text; public int Need; }
    public class TownProject { public string Name, Info, Done; public int Cost; }
    public class NotePage { public int X, Y; public float From, To; public string Text, Clue; } // From, To: the hours you can find it

    public static class Growth
    {
        public const int Fast = 0, Owl = 1, Wind = 2, Net = 3, BugFriend = 4, Nose = 5, Clean = 6, Listener = 7, HeadStart = 8, Breath = 9;
        public static readonly Perk[] Perks = {
            P("Fast feet", "You walk 30% faster, everywhere."), P("Night owl", "Your focus stays high until ten, not seven."), P("Second wind", "Once a day, zero focus turns into 40."), P("Safety net", "The first mistake in a streak doesn't end it."),
            P("Bug friend", "Special bugs turn up twice as often."), P("Idea nose", "The map shows where today's ideas are."), P("Clean hands", "Half as many red blocks while you code."), P("Good listener", "The first chat of the day counts double."),
            P("Head start", "Every new app starts 10% finished."), P("Deep breath", "Breaks fill your focus 50% faster.") };
        static Perk P(string n, string i) { return new Perk { Name = n, Info = i }; }

        // Small sets with a clear end. Each one lets you choose a new ability.
        public static readonly Milestone[] Goals = {
            M("Find all 7 ideas in one day", 7), M("Reach coding level 4", 4), M("Make 3 friends", 3), M("Answer 3 requests", 3), M("Catch the 4 house bugs", 4), M("Launch 4 kinds of app", 4), M("Catch the 4 office bugs", 4), M("Have a best friend", 1), M("Catch the 4 rare bugs", 4), M("Solve the old notes", 8) };
        static Milestone M(string t, int n) { return new Milestone { Text = t, Need = n }; }

        public static readonly string[] SetNames = { "House", "Office", "Rare" };
        public static readonly int[] SetOrder = { 0, 1, 2, 4, 5, 6, 7, 8, 3, 9, 10, 11 }; // four bugs in each set

        public const int Wifi = 0, Buses = 1, Market = 2, School = 3, Lights = 4;
        public static readonly TownProject[] Projects = {
            new TownProject { Name = "Park wifi and hammocks", Cost = 25000, Info = "Breaks outdoors give you 60% more focus.", Done = "The whole park is online. Breaks outdoors are much better now." },
            new TownProject { Name = "Electric bus line", Cost = 100000, Info = "Four bus stops. Ride across town for $2.", Done = "Four new stops. Look for the green signs." },
            new TownProject { Name = "Night market", Cost = 500000, Info = "Food by the beach after six: 60 focus, even at night.", Done = "Lanterns, noodles and music by the beach, every evening after six." },
            new TownProject { Name = "Coding school", Cost = 2000000, Info = "Your whole team works 25% faster.", Done = "It stands next to the office tower. Your team works 25% faster." },
            new TownProject { Name = "Drone light show", Cost = 8000000, Info = "Every night over the lake. Launches get 15% more users.", Done = "Look up at the lake after eight. The whole country is watching." } };

        public static readonly NotePage[] Notes = {
            N(236, 270, 0, 24, "If you found this, my garage is yours now. Be kind to the roof. It leaks. - Vera, 1986", "\"I always had lunch where the water jumps.\""),
            N(550, 514, 11, 15, "My friend H. says a phone will never fit in a pocket. I say he needs bigger pockets.", "\"Early in the morning we sat west of the lake.\""),
            N(92, 544, 8, 11, "We built it! It weighs two kilos. It called the garage from right here. The ducks clapped.", "\"We told the bank. Look beside it after dark.\""),
            N(988, 274, 19, 24, "The bank laughed. H. laughed too. I didn't. That was the day we stopped talking.", "\"I took a room in the last house on the right.\""),
            N(1402, 618, 0, 24, "One long winter here, and now it fits in a pocket. I never told him.", "\"When I was sad I watched the sun set by the lighthouse.\""),
            N(1316, 882, 17, 20, "I'm leaving on the morning boat. The phone stays. It was always meant for this town.", "\"The end of the pier. After ten, when nobody looks.\""),
            N(1022, 964, 22, 24, "A small box. Inside is a phone, made by hand. It still works. One number is saved in it: H.", "Who is H.? Somebody who watches ducks now.") };
        static NotePage N(int x, int y, float a, float b, string t, string c) { return new NotePage { X = x, Y = y, From = a, To = b, Text = t, Clue = c }; }
        public const string FirstClue = "There is something yellow by your garage wall.", Hugo = "Where did you... That's her handwriting. Vera's. Forty years, and she made it fit. May I... may I call the number?", HugoLater = "She picked up. We talked until the sun came up. She says your roof still leaks.";

        public static readonly PointF[] Stops = { new PointF(250, 276), new PointF(1150, 276), new PointF(330, 384), new PointF(640, 796) }; public static readonly string[] StopNames = { "Garage and shops", "Bank and town hall", "The park", "The beach" };
        public static readonly PointF MarketAt = new PointF(262, 812);
        public static readonly float[] HourLength = { 15, 22, 8 }; public static readonly string[] PaceNames = { "Normal", "Calm", "Quick" }; // real seconds in an hour
    }

    public partial class Game
    {
        // ---- Saved ----
        public int Perks, Marks, Made, Page, Pace, SwapDay = -1, WindDay = -1, MarketDay = -1; public readonly int[] Fund = new int[Growth.Projects.Length];

        float ease; bool netUsed, askPick; float markTimer; int fundAt; public string LaunchTip = "";
        public bool Has(int perk) { return (Perks >> perk & 1) == 1; }
        public bool Built(int project) { return Fund[project] >= Growth.Projects[project].Cost; }
        static int CountBits(int v) { int n = 0; for (; v != 0; v &= v - 1) n++; return n; }
        public int Picks { get { return Math.Max(0, CountBits(Marks) - CountBits(Perks)); } }

        void ForgetGrowth() { Perks = Marks = Made = Page = Pace = 0; SwapDay = WindDay = MarketDay = -1; Array.Clear(Fund, 0, Fund.Length); ease = 0.2f; netUsed = askPick = false; }

        // ---------------------------------------------------------- goals and abilities

        public int GoalCount(int i)
        {
            int n = 0;
            switch (i)
            {
                case 0: return IdeaDay == Day ? Found.Count : 0; case 1: return Level; case 2: return FriendCount; case 3: return AsksDone; case 5: return CountBits(Made); case 9: return Page;
                case 7: for (int k = 0; k < 10; k++) if (FriendLevel(k) == 3) n++; return n;
                default: int set = i == 4 ? 0 : i == 6 ? 1 : 2; for (int k = 0; k < 4; k++) if (Caught[Growth.SetOrder[set * 4 + k]] > 0) n++; return n;
            }
        }
        public bool Marked(int goal) { return (Marks >> goal & 1) == 1; }

        void CheckMarks(float dt)
        {
            if ((markTimer += dt) > 0.4f) { markTimer = 0; for (int i = 0; i < Growth.Goals.Length; i++) if (!Marked(i) && GoalCount(i) >= Growth.Goals[i].Need) { Marks |= 1 << i; askPick = true; Chip("Goal: " + Growth.Goals[i].Text, Gold); Sound("big"); Confetti(); Save(); } }
            if (askPick && Picks > 0 && BannerTime <= 0 && soon.Count == 0 && !Talking && Screen == Screen.Play) { askPick = false; Open("perk"); }
        }

        void PerkMenu(Menu m)
        {
            m.Title = "A breakthrough!"; m.Text = "You reached a goal. Choose a new ability. You keep it forever.";
            var can = new List<int>(); for (int i = 0; i < Growth.Perks.Length; i++) if (!Has(i)) can.Add(i); var r = new Random(Perks * 31 + 7); while (can.Count > 3) can.RemoveAt(r.Next(can.Count)); // the same three until you choose
            foreach (int i in can) { int k = i; Add(Growth.Perks[k].Name, "", Growth.Perks[k].Info, true, () => { Perks |= 1 << k; Close(); Sound("big"); Confetti(); ShowBanner(Growth.Perks[k].Name, Growth.Perks[k].Info); askPick = Picks > 0; Save(); }); }
            Add("Decide later", "", "It waits for you on your phone, under Goals.", true, Close);
        }

        // ------------------------------------------------------------- projects for the town

        void HallMenu(Menu m)
        {
            bool night = Weekday == 3 && Hour >= 17; m.Title = "Town hall"; m.Text = night ? "Tech night! Laptops, stickers and free pizza." : "The town has plans, and no money. You could help.";
            if (night) Add("Show your apps to people", HallDay == Day ? "Done tonight" : "One hour", "More people will hear about every app you make.", HallDay != Day && Focus >= 8, () => { HallDay = Day; PassTime(1, false); SkipAhead(1); AddFocus(5); Fame = Math.Min(3, Fame + 0.1f); AddXp(10); Close(); Sound("big"); SayMe("Everyone wants your sticker!"); });
            for (int i = 0; i < Growth.Projects.Length; i++) { int k = i; var t = Growth.Projects[i]; Add(t.Name, Built(i) ? "Built!" : Fund[i] > 0 ? Fund[i] * 100L / t.Cost + "% of " + Money(t.Cost) : Money(t.Cost), t.Info, !Built(i), () => { fundAt = k; Open("fund"); }); }
            AddChat(); Add("Leave", "", "", true, Close);
        }

        void FundMenu(Menu m)
        {
            var t = Growth.Projects[fundAt]; int left = t.Cost - Fund[fundAt]; m.Title = t.Name; m.From = "hall"; m.Text = t.Info + " The town has " + Money(Fund[fundAt]) + " of " + Money(t.Cost) + ".";
            foreach (int part in new[] { 10, 4 }) { int give = Math.Min(left, t.Cost / part); if (give < left) Add("Give " + Money(give), "", "You can pay in parts. Nothing gets lost.", Cash >= give, () => Give(give)); }
            Add("Pay the rest", Money(left), "And it's done!", Cash >= left, () => Give(left)); AddBack("hall");
        }

        void Give(int amount)
        {
            if (amount > Cash) return; Cash -= amount; Fund[fundAt] += amount; Sound("paid"); if (!Built(fundAt)) { Save(); Open("fund"); return; }
            Close(); Fame = Math.Min(3, Fame + 0.1f); Confetti(); Sound("big"); ShowBanner(Growth.Projects[fundAt].Name + ": done!", Growth.Projects[fundAt].Done); Save();
        }

        int NearStop() { if (Built(Growth.Buses)) for (int i = 0; i < Growth.Stops.Length; i++) if (Dist(PX, PY, Growth.Stops[i].X, Growth.Stops[i].Y) < 20) return i; return -1; }
        bool NearMarket { get { return Built(Growth.Market) && Math.Abs(PX - Growth.MarketAt.X) < 74 && Math.Abs(PY - Growth.MarketAt.Y) < 16; } }

        void BusMenu(Menu m)
        {
            m.Title = "Bus stop"; m.Text = "Ten minutes and $2, wherever you go."; int here = NearStop();
            for (int i = 0; i < Growth.Stops.Length; i++) { int k = i; if (i != here) Add(Growth.StopNames[i], "$2", "", Cash >= 2, () => { Cash -= 2; SkipAhead(0.16f); PX = Growth.Stops[k].X; PY = Growth.Stops[k].Y + 8; Face = 1; Fade = 1; Close(); Sound("select"); SnapCamera(); }); } Add("Stay here", "", "", true, Close);
        }

        void MarketMenu(Menu m)
        {
            bool open = Hour >= 18; m.Title = "Night market"; m.Text = open ? "Steam, lanterns, and somebody playing the guitar." : "The stalls open at six in the evening.";
            Add("Noodles and dumplings", MarketDay == Day ? "Again tomorrow" : "$18", "60 focus, even late at night. Once a day.", open && MarketDay != Day && Cash >= 18, () => { Cash -= 18; MarketDay = Day; Eat(60); }); Add("Leave", "", "", true, Close);
        }

        // ---------------------------------------------------------------- the old notes

        public bool NoteHere { get { return Page < Growth.Notes.Length && Hour >= Growth.Notes[Page].From && Hour < Growth.Notes[Page].To; } }
        void FindNotes()
        {
            if (!NoteHere || Dist(PX, PY, Growth.Notes[Page].X, Growth.Notes[Page].Y) > 14) return;
            Page++; AddXp(6); Sound("done"); for (int k = 0; k < 16; k++) Sparks.Add(new Spark { X = PX, Y = PY - 20, VX = Rand(-50, 50), VY = Rand(-60, 10), Gravity = 110, Life = Rand(0.4f, 0.9f), Color = k % 2 == 0 ? Cyan : White }); Save(); PhoneNote = Page - 1; OpenPhone(4);
        }

        // --------------------------------------------------------------- why this many stars

        string BestTip(App a)
        {
            float code = 0.62f * (1 - Clamp((a.Done - 0.3f) / 0.9f, 0, 1)), design = 0.2f * (1 - Clamp(a.Design / (a.Needed * 0.3f), 0, 1)), bugs = Math.Min(0.45f, 0.035f * Bugs.Count), most = Math.Max(code, Math.Max(design, bugs));
            if (most < 0.05f) return a.Stars >= 5 ? "Nothing to improve. Wow." : "Nearly perfect! A higher coding level does the rest."; string stars = " (up to +" + Math.Max(0.5, Math.Round(most * 8) / 2).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " stars)";
            return "Next time: " + (most == code ? (a.Done < 1 ? "finish the code" : "polish it past 100%") : most == design ? "find ideas in town" : "catch the bugs first") + stars;
        }

        string WelcomeBack() { var t = Teasers(); return Project != null ? Project.Name + " is " + (int)(Project.Done * 100) + "% done. It's waiting on your computer." : t.Count > 0 ? "You were close to: " + t[0].Text + "." : "Everything is just how you left it."; }

        void SwapTask(int i) { if (SwapDay == Day || Tasks[i] < 0 || TaskOk(i)) { Sound("no"); return; } SwapDay = Day; int old = Tasks[i], t; do t = Rng.Next(Daily.Tasks.Length); while (t == old || !CanTask(t) || Array.IndexOf(Tasks, t) >= 0); Tasks[i] = t; TaskAt[i] = 0; Sound("done"); }
    }
}
