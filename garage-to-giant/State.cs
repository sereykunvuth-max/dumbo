// Everything a save remembers, in three parts: the player, their company, and the world around them.
// Online, a world is shared, a company can have several players, and a player can visit. So put a new value where it belongs.
// To add one: write the field here and one line in Keep below it, and it is saved and loaded. Old saves get the value you start it with.
using System;
using System.Collections.Generic;
using System.Linq;

namespace GarageToGiant
{
    public class PlayerState
    {
        public int Level = 1, Ideas, AsksDone, TodayBugs, Squashed, Perks, Marks, Made, Page;
        public int IdeaDay = -1, LunchDay = -1, HallDay = -1, SwapDay = -1, WindDay = -1, MarketDay = -1; // the last day you did it
        public float Focus = 100, Xp, CoffeeAt = -99, CafeAt = -99, CoolerAt = -99;
        public bool Scooter, BigIdea;
        public int[] Tasks = { -1, -1, -1 }, TaskAt = new int[3], Caught = new int[Daily.Bugs.Length], Friends = new int[Town.People.Length], TalkDay = Enumerable.Repeat(-1, Town.People.Length).ToArray();
        public List<int> Found = new List<int>(); public List<Ask> Asks = new List<Ask>();

        public void Keep(Keeper k)
        {
            k.Part = "me."; k.Int("level", ref Level, 1); k.Float("xp", ref Xp, 0); k.Float("focus", ref Focus, 0, 100); k.Int("ideas", ref Ideas, 0); k.Int("asksdone", ref AsksDone, 0); k.Int("todaybugs", ref TodayBugs, 0); k.Int("squashed", ref Squashed, 0);
            k.Int("perks", ref Perks, 0); k.Int("marks", ref Marks, 0); k.Int("made", ref Made, 0); k.Int("page", ref Page, 0, Growth.Notes.Length + 1);
            k.Int("ideaday", ref IdeaDay); k.Int("lunchday", ref LunchDay); k.Int("hallday", ref HallDay); k.Int("swapday", ref SwapDay); k.Int("windday", ref WindDay); k.Int("marketday", ref MarketDay);
            k.Float("coffeeat", ref CoffeeAt); k.Float("cafeat", ref CafeAt); k.Float("coolerat", ref CoolerAt); k.Bool("scooter", ref Scooter); k.Bool("bigidea", ref BigIdea);
            k.Ints("tasks", ref Tasks, 3, -1, Daily.Tasks.Length - 1); k.Ints("taskat", ref TaskAt, 3, 0, int.MaxValue); k.Many("found", Found, f => f.ToString(), s => Keeper.ToInt(s));
            k.Named("caught", Caught, Array.ConvertAll(Daily.Bugs, b => b.Name), 0); k.Named("friends", Friends, Array.ConvertAll(Town.People, p => p.Id), 0); k.Named("talked", TalkDay, Array.ConvertAll(Town.People, p => p.Id), -1);
            k.Many("asks", Asks, a => Town.People[a.Who].Id + ":" + Keeper.F(a.Stars), s => { var v = s.Split(':'); int who = Town.Find(v[0]); return who < 0 ? null : new Ask { Who = who, Stars = Keeper.ToFloat(v[1]) }; });
        }
    }

    public class CompanyState
    {
        public string Name = "";
        public int Cash = Data.StartCash, Pending, DayIncome, WeekIncome, Investors, Unpaid, Ads, Launches, LastKind = -1, PostDay = -1, Goal, Place; // Place: which one of Homes.All
        public float Earned, CloudBill, Owed, Fame = 1;
        public int[] Owns = new int[Data.Shop.Length];
        public App Project; public List<App> Live = new List<App>();
        public List<Staff> Team = new List<Staff>(); public List<Agent> Agents = new List<Agent>(); public List<Change> Changes = new List<Change>(); public List<Bug> Bugs = new List<Bug>(); public List<int> Past = new List<int>();
        public int[] Bag = new int[Things.All.Length]; public List<Placed> Room = new List<Placed>(); // your things: in the bag, and where they stand at home
        public bool Guided; public int[] Opened = new int[Guide.Steps.Length]; // see Guide.cs
        public int SavedBugs, SavedChanges; // only how many there are is saved, not where

        public void Keep(Keeper k)
        {
            k.Part = "company."; k.Text("name", ref Name); k.Int("cash", ref Cash); k.Int("pending", ref Pending, 0); k.Int("dayincome", ref DayIncome); k.Int("weekincome", ref WeekIncome); k.Int("investors", ref Investors, 0, 3); k.Int("unpaid", ref Unpaid, 0); k.Int("ads", ref Ads, 0, Data.MaxAds); k.Int("launches", ref Launches, 0);
            k.Int("lastkind", ref LastKind, -1, Data.Kinds.Length - 1); k.Int("postday", ref PostDay); k.Int("goal", ref Goal, 0, Data.Goals.Length); k.Id("home", ref Place, Homes.Ids); k.Float("earned", ref Earned, 0); k.Float("cloudbill", ref CloudBill); k.Float("owed", ref Owed); k.Float("fame", ref Fame, 0, 3);
            k.Named("owns", Owns, Array.ConvertAll(Data.Shop, i => i.Id), 0); for (int i = 0; i < Owns.Length; i++) Owns[i] = Math.Max(0, Math.Min(Data.Shop[i].Max, Owns[i]));
            k.Many("team", Team, s => s.Info.Id, s => { int i = Array.FindIndex(Data.People, p => p.Id == s); return i < 0 ? null : new Staff { Id = i }; }); k.Many("agents", Agents, a => a.Info.Name, s => { int i = Array.FindIndex(Data.Ais, a => a.Name == s); return i < 0 ? null : new Agent { Tier = i }; }); k.Many("past", Past, n => n.ToString(), s => Keeper.ToInt(s));
            if (!k.Reading) { SavedBugs = Bugs.Count; SavedChanges = Changes.Count; } k.Int("bugs", ref SavedBugs, 0, Data.MaxBugs); k.Int("changes", ref SavedChanges, 0, 9);
            k.Bool("guided", ref Guided); k.Named("opened", Opened, Guide.Ids, 0); k.Named("bag", Bag, Things.Ids, 0); k.Many("room", Room, q => q.Id + ":" + q.X + ":" + q.Y, s => { var v = s.Split(':'); return Things.Find(v[0]) == null ? null : new Placed { Id = v[0], X = Keeper.ToInt(v[1]), Y = Keeper.ToInt(v[2]) }; });
            string p2 = Keeper.Pack(Project); k.Text("project", ref p2); if (k.Reading) Project = Keeper.Unpack(p2); k.Many("app", Live, Keeper.Pack, Keeper.Unpack, "\t");
        }
    }

    public class WorldState
    {
        public int Day, Hot, NextHot = -1, RivalDay = -1, RivalSeen; public float Hour = 9, RivalUsers; public bool Overtaken, AskRival;
        public DateTime Start; public string News = ""; // Start: the Monday of week 1
        public int[] Fund = new int[Growth.Projects.Length];

        public void Keep(Keeper k)
        {
            k.Part = "world."; k.Int("day", ref Day, 0); k.Float("hour", ref Hour, Data.DayStart, Data.DayEnd - 0.1f); k.Date("start", ref Start); k.Text("news", ref News); k.Int("hot", ref Hot, 0, Data.Kinds.Length - 1); k.Int("nexthot", ref NextHot, -1, Data.Kinds.Length - 1);
            k.Int("rivalday", ref RivalDay); k.Int("rivalseen", ref RivalSeen, 0); k.Float("rivalusers", ref RivalUsers, 0); k.Bool("overtaken", ref Overtaken); k.Bool("askrival", ref AskRival);
            k.Named("fund", Fund, Array.ConvertAll(Growth.Projects, p => p.Id), 0); for (int i = 0; i < Fund.Length; i++) Fund[i] = Math.Max(0, Math.Min(Growth.Projects[i].Cost, Fund[i]));
        }
    }

    // The rest of the game keeps using the short names: Cash, Focus, Day...
    public partial class Game
    {
        public PlayerState Me = new PlayerState(); public CompanyState Firm = new CompanyState(); public WorldState World = new WorldState();

        public int Level { get { return Me.Level; } set { Me.Level = value; } } public int Ideas { get { return Me.Ideas; } set { Me.Ideas = value; } } public int AsksDone { get { return Me.AsksDone; } set { Me.AsksDone = value; } } public int todayBugs { get { return Me.TodayBugs; } set { Me.TodayBugs = value; } } public int Squashed { get { return Me.Squashed; } set { Me.Squashed = value; } } public int Perks { get { return Me.Perks; } set { Me.Perks = value; } } public int Marks { get { return Me.Marks; } set { Me.Marks = value; } } public int Made { get { return Me.Made; } set { Me.Made = value; } } public int Page { get { return Me.Page; } set { Me.Page = value; } } public int IdeaDay { get { return Me.IdeaDay; } set { Me.IdeaDay = value; } } public int LunchDay { get { return Me.LunchDay; } set { Me.LunchDay = value; } } public int HallDay { get { return Me.HallDay; } set { Me.HallDay = value; } } public int SwapDay { get { return Me.SwapDay; } set { Me.SwapDay = value; } } public int WindDay { get { return Me.WindDay; } set { Me.WindDay = value; } } public int MarketDay { get { return Me.MarketDay; } set { Me.MarketDay = value; } }
        public float Focus { get { return Me.Focus; } set { Me.Focus = value; } } public float Xp { get { return Me.Xp; } set { Me.Xp = value; } } public float CoffeeAt { get { return Me.CoffeeAt; } set { Me.CoffeeAt = value; } } public float CoolerAt { get { return Me.CoolerAt; } set { Me.CoolerAt = value; } } public float CafeAt { get { return Me.CafeAt; } set { Me.CafeAt = value; } }
        public bool Scooter { get { return Me.Scooter; } set { Me.Scooter = value; } } public bool BigIdea { get { return Me.BigIdea; } set { Me.BigIdea = value; } }
        public int[] Tasks { get { return Me.Tasks; } } public int[] TaskAt { get { return Me.TaskAt; } } public int[] Caught { get { return Me.Caught; } } public int[] Friends { get { return Me.Friends; } } public int[] TalkDay { get { return Me.TalkDay; } }
        public List<int> Found { get { return Me.Found; } }
        public List<Ask> Asks { get { return Me.Asks; } }
        public string Company { get { return Firm.Name; } set { Firm.Name = value; } }
        public int Cash { get { return Firm.Cash; } set { Firm.Cash = value; } } public int Pending { get { return Firm.Pending; } set { Firm.Pending = value; } } public int DayIncome { get { return Firm.DayIncome; } set { Firm.DayIncome = value; } } public int WeekIncome { get { return Firm.WeekIncome; } set { Firm.WeekIncome = value; } } public int Investors { get { return Firm.Investors; } set { Firm.Investors = value; } } public int Unpaid { get { return Firm.Unpaid; } set { Firm.Unpaid = value; } } public int Ads { get { return Firm.Ads; } set { Firm.Ads = value; } } public int Launches { get { return Firm.Launches; } set { Firm.Launches = value; } } public int LastKind { get { return Firm.LastKind; } set { Firm.LastKind = value; } } public int PostDay { get { return Firm.PostDay; } set { Firm.PostDay = value; } } public int Goal { get { return Firm.Goal; } set { Firm.Goal = value; } } public int Place { get { return Firm.Place; } set { Firm.Place = value; } }
        public float Earned { get { return Firm.Earned; } set { Firm.Earned = value; } } public float CloudBill { get { return Firm.CloudBill; } set { Firm.CloudBill = value; } } public float Owed { get { return Firm.Owed; } set { Firm.Owed = value; } } public float Fame { get { return Firm.Fame; } set { Firm.Fame = value; } }
        public int[] Owns { get { return Firm.Owns; } set { Firm.Owns = value; } }
        public App Project { get { return Firm.Project; } set { Firm.Project = value; } }
        public List<App> Live { get { return Firm.Live; } set { Firm.Live = value; } }
        public List<Staff> Team { get { return Firm.Team; } }
        public List<Agent> Agents { get { return Firm.Agents; } }
        public List<Change> Changes { get { return Firm.Changes; } }
        public List<Bug> Bugs { get { return Firm.Bugs; } }
        public List<int> Past { get { return Firm.Past; } }
        public int Day { get { return World.Day; } set { World.Day = value; } } public int Hot { get { return World.Hot; } set { World.Hot = value; } } public int NextHot { get { return World.NextHot; } set { World.NextHot = value; } } public int RivalDay { get { return World.RivalDay; } set { World.RivalDay = value; } } public int RivalSeen { get { return World.RivalSeen; } set { World.RivalSeen = value; } }
        public float Hour { get { return World.Hour; } set { World.Hour = value; } } public float RivalUsers { get { return World.RivalUsers; } set { World.RivalUsers = value; } }
        public bool Overtaken { get { return World.Overtaken; } set { World.Overtaken = value; } } bool askRival { get { return World.AskRival; } set { World.AskRival = value; } }
        public DateTime Start { get { return World.Start; } set { World.Start = value; } }
        public string News { get { return World.News; } set { World.News = value; } }
        public int[] Fund { get { return World.Fund; } }
    }
}
