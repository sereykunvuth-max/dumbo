// Checks the rules, lets bots play whole games to measure the balance, and saves screenshots.
// It never opens a window, plays a sound or touches the player's save.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GarageToGiant
{
    static partial class PlayTest
    {
        static string dir; static int failed;
        const float Dt = 1 / 60f;
        static void Check(bool ok, string what) { if (!ok) failed++; Console.WriteLine((ok ? "  ok    " : "  FAIL  ") + what); }

        static bool Part(string asked, string one) { return asked == one || asked == "checks" || asked == "all"; }

        [STAThread]
        static int Main(string[] a)
        {
            dir = a[0]; string part = a.Length > 1 ? a[1] : "all"; // "checks" and "bots" can run at the same time
            // "checks" is everything but the bots. Each of its parts can also run alone, at the same time as the others
            if (Part(part, "rules")) { Console.WriteLine("Rules"); Rules(); Console.WriteLine("Saving"); Saving(); }
            if (Part(part, "base")) { Console.WriteLine("Base"); Base(); GuideRules(); } // saves, homes, people, items and the test menu
            if (Part(part, "sound")) { Console.WriteLine("Sound"); SoundData(); }
            if (Part(part, "window")) { Console.WriteLine("Window (not shown)"); Window(); }
            if (Part(part, "shots")) { Console.WriteLine("Screenshots and speed"); Shots(); NewShots(); }
            if (Part(part, "rooms")) { Console.WriteLine("Rooms"); AllRooms(); } // the places in town you can walk into
            if (part == "all" || part == "bots") { Console.WriteLine("Bots"); Bots(); }
            Console.WriteLine(failed == 0 ? "All checks passed." : failed + " checks FAILED.");
            return failed == 0 ? 0 : 1;
        }

        static void Run(Game g, float s, Controls c) { for (float t = 0; t < s; t += Dt) g.Update(Dt, c); }
        static readonly Controls None = new Controls();
        static Game New(string save = null, int seed = 3, bool guided = false) // guided: as a new player sees it, see GuideTest.cs
        {
            var g = new Game(save, seed); g.Update(Dt, None);
            g.Menu.Selected = g.Menu.Options.FindIndex(o => o.Label == "New game"); g.Update(Dt, new Controls { Use = true });
            if (g.Menu != null) { g.Menu.Selected = 1; g.Update(Dt, new Controls { Use = true }); }
            g.Pace = 2; g.Update(Dt, new Controls { Typed = "Pixel Pals", Use = true }); g.Update(Dt, new Controls { Enter = true, Use = true }); g.Firm.Guided = guided; return g;
        }
        static bool Choose(Game g, string label)
        {
            if (g.Menu == null) return false;
            int i = g.Menu.Options.FindIndex(o => o.Label.StartsWith(label) && o.Enabled); if (i < 0) return false;
            g.Menu.Selected = i; g.Update(Dt, new Controls { Use = true }); return true;
        }
        static bool Plan(Game g, string kind, string size)
        {
            if (!Choose(g, "Start a new app") || !Choose(g, kind) || !Choose(g, size)) return false;
            for (int i = 0; i < 6; i++) { g.Menu.Selected = i % 5; g.Update(Dt, new Controls { Use = true }); } // more than fit, and one twice
            if (g.Draft.Count < 1 || g.Draft.Count > Data.Slots(g.Draft.Size)) return false;
            return Choose(g, "Next") && Choose(g, "Extras") && Choose(g, "Colour") && Choose(g, "Next") && Choose(g, "Start building");
        }
        static void Own(Game g, params int[] owns) { Array.Copy(owns, g.Owns, owns.Length); g.UpdateSolids(); }
        static App Work(string name, int kind, int size, float done) { return new App { Name = name, Kind = kind, Size = size, Work = Data.Sizes[size].Work * done }; }
        static void Office(Game g) { g.Cash = Homes.All[1].Price + 40000; g.Open("move"); Choose(g, "Move in"); }

        static void Rules()
        {
            var g = New();
            Check(g.Screen == Screen.Play && g.Company == "Pixel Pals" && g.Cash == Data.StartCash, "name a company and start");
            g.PX = 176; g.PY = 140; g.Update(Dt, new Controls { Use = true });
            Check(g.Menu != null && g.Menu.Id == "computer", "E opens the computer");
            Check(Plan(g, "Game", "Small") && g.Screen == Screen.Coding, "start an app and sit down to code");
            g.Notes.Clear(); g.NoteGap = 9; g.Notes.Add(new Note { X = Game.HitX }); g.Update(Dt, new Controls { Hit = true });
            Check(g.Combo == 1 && g.Project.Work > 1 && g.Focus < 100, "a good hit adds work");
            g.Notes.Add(new Note { X = Game.HitX, Red = true }); int bugs = g.Bugs.Count; g.Update(Dt, new Controls { Hit = true });
            Check(g.Combo == 0 && g.Bugs.Count == bugs + 1, "hitting a red block makes a bug");
            float w = g.Project.Work; g.Notes.Add(new Note { X = Game.HitX - 8, Red = true }); g.Combo = 5; Run(g, 0.3f, None);
            Check(g.Combo == 5 && g.Project.Work == w, "letting a red block pass is safe");
            g.Update(Dt, new Controls { Back = true });
            Check(g.OnComputer && g.Screen == Screen.Play, "Esc goes back to the desktop");

            g = New(); g.Project = Work("A", 0, 0, 0.5f); Check(!g.CanLaunch, "can't launch at 50%");
            var clean = g.ScoreOf(Work("A", 0, 0, 1.2f)); float rushed = g.ScoreOf(Work("A", 0, 0, 0.6f)); for (int i = 0; i < 6; i++) g.AddBug(300, 200);
            Check(clean > rushed + 0.2f && g.ScoreOf(Work("A", 0, 0, 1.2f)) < clean - 0.15f, "rushing and bugs both cost stars");
            g.Project = Work("A", 0, 0, 1); g.Open("launch"); Choose(g, "Launch it"); Run(g, 5, None); g.Update(Dt, new Controls { Use = true });
            Check(g.Screen == Screen.Play && g.Live.Count == 1 && g.Launches == 1 && g.DailyIncome > 0, "launching puts the app live: " + (int)g.Live[0].Users + " users, $" + (int)g.DailyIncome + " a day");
            int cash = g.Cash; g.Bugs.Clear(); Run(g, 24, None); Check(g.Cash == cash && g.Pending > 0, "live apps earn money, and the store holds on to it"); int owed = g.Pending; g.Open("money"); Check(Choose(g, "Cash out") && g.Pending == 0 && g.Cash == cash + (int)(owed * 0.95f), "you can cash out early for a fee"); g.Close(); Run(g, 9, None); cash = g.Cash; g.Hour = 23.99f; int before = g.Pending; Run(g, 0.3f, None); Morning(g); Check(g.Day == 1 && g.Cash >= cash + before && g.Pending < before + 1, "the store pays in the morning");
            g.Focus = 1; g.Project = Work("F", 0, 1, 0.1f); g.Open("computer"); Choose(g, "Code"); g.Notes.Clear(); g.NoteGap = 9; g.Notes.Add(new Note { X = Game.HitX }); g.Update(Dt, new Controls { Hit = true }); Check(g.Burnt && g.Screen == Screen.Coding, "no focus left: burnt out, but you can go on"); g.Update(Dt, new Controls { Back = true }); g.Close(); g.Hour = 10; Run(g, 25, None); Check(!g.Burnt && g.Focus > 25, "a break brings your focus back"); g.Hour = 23; g.Focus = 60; Run(g, 3, None); Check(g.Focus == 60, "but not late at night"); g.Hour = 10; g.Project = null;
            g.Bugs.Clear(); g.AddBug(300, 180); for (float t = 0; t < 25 && g.Bugs.Count > 0; t += Dt) { var b = g.Bugs[0]; g.Update(Dt, new Controls { X = b.X - g.PX, Y = b.Y - g.PY }); }
            Check(g.Bugs.Count == 0 && g.Squashed > 0, "you can catch a bug by walking into it");

            Check(Data.StartCash + Data.FirstBonus - Data.People[1].Pay >= Homes.All[0].Rent + 800, "after the first app you can afford a desk, a coder and the rent");
            g = New(); g.Cash = 10000; g.Open("hire"); Check(!Choose(g, "Otto"), "no hiring without a desk");
            g.Open("shop"); Check(Choose(g, "Extra desk") && g.Cash == 9200, "buy a desk"); g.Open("hire"); Check(Choose(g, "Otto") && g.Team.Count == 1 && g.Cash == 7800, "hire Otto");
            g.Close(); g.Project = Work("A", 0, 1, 0.1f); w = g.Project.Work; Run(g, 40, None); Check(g.Team[0].AtDesk && g.Project.Work > w, "Otto walks to the desk and codes");

            for (int place = 0; place < 2; place++)
            {
                g = New(); if (place == 1) Office(g); Own(g, 3, 1, 4, 1, 1, 1, 1, 1); g.Close();
                for (int i = 0; i < Homes.All[place].Desks; i++) g.Team.Add(new Staff { Id = i });
                g.Hour = 11.2f; Run(g, 22, None); string where = place == 0 ? "garage" : "office";
                Check(g.Team.All(s => s.Here && (s.AtDesk || s.Info.Hunts)), where + ": everyone reaches their desk");
                g.Hour = 19.1f; Run(g, 25, None); Check(g.Team.All(s => !s.Here), where + ": everyone goes home");
                var need = new List<string> { "computer", "coffee", "bed" }; if (place == 1) need.Add("arcade");
                foreach (var n in need) { var path = Bot.Path(g, n); Check(path != null, where + ": you can walk to the " + n); }
                var room = Bot.Reach(g); int stuck = 0; for (int i = 0; i < 300; i++) { g.Bugs.Clear(); g.AddBug(0, 0); var b = g.Bugs[0]; if (!room.Any(q => Game.Dist(q.X, q.Y, b.X, b.Y) < 9)) stuck++; }
                Check(stuck == 0, where + ": every bug can be reached (" + stuck + " can't)");
                g.PX = 170; Check(g.Walkable(g.Spot("bed").X, g.Spot("bed").Y, 6), where + ": you wake up in a free spot");
            }

            g = New(); g.Day = 4; g.Cash = 1000; g.Open("bed"); Choose(g, "Go to sleep"); Check(g.Screen == Screen.Bills && g.Cash == 400, "Friday: rent is paid");
            g.Update(Dt, new Controls { Use = true }); Check(g.Screen == Screen.Play && g.Day == 5 && g.Unpaid == 0, "Monday comes");
            Own(g, 0, 0, 1); g.Team.Add(new Staff { Id = 0 });
            for (int i = 0; i < 2; i++) { g.Day = 4; g.Cash = 0; g.Open("bed"); Choose(g, "Go to sleep"); g.Update(Dt, new Controls { Use = true }); }
            Check(g.Unpaid == 2 && g.Team.Count == 0 && g.Cash < 0, "two weeks without pay and someone quits");
            g.Project = Work("A", 0, 0, 1); g.Open("launch"); Choose(g, "Launch it"); Run(g, 5, None); g.Update(Dt, new Controls { Use = true }); Run(g, 60, None);
            Check(g.Screen == Screen.Play && g.DailyIncome > 0, "being in debt never ends the game");
            foreach (float bed in new[] { 18, 18.1f, 20.6f })
            {
                g = New(); g.Live.Add(new App { Name = "A", Users = 100000, Stars = 4 }); g.Hour = bed; float rest = g.DailyIncome * (24 - (int)bed) / 16; Call(g, "Sleep", false);
                Check(g.DayIncome > rest * 0.7f && g.DayIncome <= rest + 1, "going to bed at " + bed.ToString("0.0") + " still pays for the rest of the day: $" + g.DayIncome);
            }
            foreach (float from in new[] { 10.2f, 10.7f })
            {
                g = New(); g.Live.Add(new App { Name = "A", Users = 100000, Stars = 4 }); g.Hour = from; Call(g, "PostVideo"); Check(g.DayIncome > 0 == from > 10.5f, "a video from " + from.ToString("0.0") + (from > 10.5f ? " pays for the hour that started" : " doesn't pay early"));
            }
            g = New(); g.Live.Add(new App { Name = "A", Users = 100000, Stars = 4 }); g.Day = 3; g.Hour = 18.3f; g.Open("hall"); Check(Choose(g, "Show your apps") && g.DayIncome > 0, "tech night doesn't cost you an hour of income");
            g = New(); g.Live.Add(new App { Name = "A", Users = 100000, Stars = 4 }); g.Fund[Growth.Buses] = Growth.Projects[Growth.Buses].Cost; g.Hour = 10.9f; g.Open("bus"); Check(Choose(g, "The beach") && g.DayIncome > 0, "nor does the bus");
            // AI agents
            g = New(); g.Cash = 9000; g.Project = Work("A", 0, 1, 0.1f); g.Open("rent"); Check(Choose(g, "Midge") && g.Agents.Count == 1 && g.Cash == 9000 - Data.Ais[1].Pay, "rent an AI agent"); g.Open("rent"); Check(!Choose(g, "Sage"), "an old laptop runs only one agent"); g.Close();
            Run(g, 60, None); Check(g.Changes.Count > 0, "it writes code while you do other things: " + g.Changes.Count);
            g.Bugs.Clear(); g.Changes[0].Wrong = false; w = g.Project.Work; g.Open("review"); Choose(g, "Use it"); Check(g.Project.Work > w && g.Bugs.Count == 0, "using good code helps");
            g.Changes.Clear(); g.Changes.Add(new Change { What = Data.Snippets[0], Wrong = true }); g.Open("review"); Choose(g, "Use it"); Check(g.Bugs.Count == 2, "using bad code makes two bugs");
            g.Changes.Clear(); g.Changes.Add(new Change { What = Data.Snippets[0], Wrong = true }); w = g.Project.Work; g.Open("review"); Choose(g, "Throw"); Check(g.Bugs.Count == 2 && g.Project.Work > w, "catching bad code is rewarded");
            int[] harm = new int[3]; for (int tier = 0; tier < 3; tier++) for (int i = 0; i < 40; i++) { var q = New(null, i); q.Project = Work("A", 0, 2, 0.3f); q.Agents.Add(new Agent { Tier = tier }); q.Hour = 9; Run(q, 60, None); if (q.News.StartsWith(Data.Ais[tier].Name)) harm[tier]++; }
            Check(harm[0] > harm[1] && harm[2] == 0, "cheap AI has accidents, the best has none: " + harm[0] + ", " + harm[1] + ", " + harm[2] + " in 40 days");
            Check(Data.Snippets.All(q => q.Good != q.Bad && Pix.Width(q.Good) < 205 && Pix.Width(q.Bad) < 205 && Pix.Width(q.Title) < 220), "every piece of code fits on the screen");
            foreach (var k in Data.Kinds) foreach (var line in g.CodeOf(new App { Name = "Sleepy Kingdom", Kind = Array.IndexOf(Data.Kinds, k) })) if (Pix.Width(line) > 252 || line.Any(ch => !Pix.CanWrite(ch))) Check(false, "code line fits: " + line);
            foreach (var s in Data.Kinds.SelectMany(k => k.Good.Concat(k.Bad))) if (Pix.Width(s) > 172) Check(false, "review fits: " + s);
            Town();

            g = New(); g.Hour = 23.9f; Run(g, 2, None); Morning(g); Check(g.Day == 1 && g.Focus < 90, "staying up past midnight costs focus");

            g = New(); Call(g, "GoOut"); Run(g, 1, None); g.Update(Dt, new Controls { Map = true }); float at = g.Hour; Run(g, 2, None); Check(g.MapOpen && g.Hour == at, "M opens the map, and the clock waits"); int pick = g.MapPick; g.Update(Dt, new Controls { Down = true }); Check(g.MapPick != pick, "arrow keys choose a place on the map"); g.Update(Dt, new Controls { Back = true }); Check(!g.MapOpen && g.Menu == null, "Esc closes the map");
            g.Update(Dt, new Controls { Click = true, MouseX = 78, MouseY = 35 }); Check(g.MapOpen, "a click on the map button opens the map"); g.MapOpen = false; g.Update(Dt, new Controls { Click = true, MouseX = 20, MouseY = 35 }); Check(g.PhoneOpen, "a click on the phone button opens the phone"); g.PhoneOpen = false;
            g.Launches = 3; g.Live.Add(new App { Name = "Goblin Golf", Users = 900, Stars = 4 }); g.Cash = 9000; for (int i = 0; i < 600; i++) { g.Update(Dt, None); g.Draw(); if (g.Menu != null) g.Close(); } g.BannerTime = 0; g.Pops.Clear(); float used = Covered(g); Check(used < 0.075f, "a quiet moment in town leaves the screen free: " + (used * 100).ToString("0.0") + "% covered");

            g = New(); g.Open("pause"); g.Update(Dt, new Controls { Down = true }); Check(g.Menu.Selected == 1, "arrow keys move in menus");
            var r = g.RowRect(0); g.Update(Dt, new Controls { Click = true, MouseX = r.X + 9, MouseY = r.Y + 5 }); Check(g.Menu == null, "menus work with the mouse");
        }

        static void Morning(Game g) { for (int i = 0; i < 2 && g.Screen == Screen.Night; i++) g.Update(Dt, new Controls { Use = true }); }
        static object Call(Game g, string name, params object[] a) { return g.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance, null, a.Select(o => o.GetType()).ToArray(), null).Invoke(g, a); }
        static void GrowthRules()
        {
            var g = New(); for (int i = 0; i < 4; i++) g.Caught[Growth.SetOrder[i]] = 1; Run(g, 6, None); Check(g.Marked(4) && g.Picks == 1 && g.Menu != null && g.Menu.Id == "perk" && g.Menu.Options.Count == 4, "a goal opens the choice of a new ability");
            string first = g.Menu.Options[0].Label; Choose(g, "Decide later"); g.OpenPhone(3); g.Update(Dt, new Controls { Hit = true }); Check(g.Menu != null && g.Menu.Options[0].Label == first, "it waits on the phone, with the same choices"); Choose(g, first); Check(g.Picks == 0 && g.Perks != 0, "and then it is yours");
            g = New(); g.Combo = 9; g.Perks = 1 << Growth.Net; Call(g, "Miss", false); Check(g.Combo == 9, "the safety net saves a streak"); Call(g, "Miss", false); Check(g.Combo == 0, "but only once");
            g = New(); g.Perks = 1 << Growth.Wind; g.Focus = 0.1f; Call(g, "Hit", true); Check(g.Focus == 40 && !g.Burnt, "second wind"); g.Focus = 0.1f; Call(g, "Hit", true); Check(g.Burnt, "once a day");
            g = New(); g.Hour = 21; Check(g.FocusCap < 80, "tired at nine"); g.Perks = 1 << Growth.Owl; Check(g.FocusCap == 100, "unless you are a night owl");
            g = New(); float slow = g.NoteSpeed; for (int i = 0; i < 9; i++) Call(g, "Miss", false); Check(g.NoteSpeed < slow * 0.9f && g.GoodRange > Data.GoodRange + 1.9f, "coding gets kinder after mistakes"); for (int i = 0; i < 60; i++) Call(g, "Hit", true); g.Combo = 0; Check(g.NoteSpeed > slow * 1.03f, "and back to normal when it goes well");
            g = New(); g.Cash = 30000; g.Hour = 12; g.Open("hall"); Choose(g, Growth.Projects[0].Name); Choose(g, "Give $2,500"); Check(g.Cash == 27500 && g.Fund[0] == 2500 && !g.Built(0) && g.Menu.Id == "fund", "pay for the town in parts"); Choose(g, "Pay the rest"); Check(g.Built(0) && g.Cash == 5000, "until it is built");
            for (int i = 0; i < 5; i++) g.Fund[i] = Growth.Projects[i].Cost; Call(g, "GoOut"); foreach (var s in Growth.Stops) Check(g.TownFree(s.X, s.Y + 8, 6), "a bus stop you can stand at"); g.PX = Growth.Stops[0].X; g.PY = Growth.Stops[0].Y; g.Open("bus"); Check(Choose(g, "The beach") && Math.Abs(g.PX - Growth.Stops[3].X) < 1, "the bus takes you there");
            g.PX = Growth.MarketAt.X; g.PY = Growth.MarketAt.Y; g.Hour = 21; g.Focus = 10; g.Open("market"); Choose(g, "Noodles"); Check(g.Focus == 70, "the night market helps even late");
            g = New(); Call(g, "GoOut"); var reach = Bot.Reach(g); foreach (var n in Growth.Notes) { g.Page = Array.IndexOf(Growth.Notes, n); g.Hour = (n.From + n.To) / 2; if (!g.NoteHere || !reach.Any(q => Game.Dist(q.X, q.Y, n.X, n.Y) < 12)) Check(false, "note " + (g.Page + 1) + " can't be reached"); if (Pix.Wrap(n.Text, 186).Count > 6 || Pix.Wrap(n.Clue, 208).Count > 3 || (n.Text + n.Clue).Any(ch => !Pix.CanWrite(ch))) Check(false, "note too long: " + n.Text); }
            g.Page = 0; g.Hour = 9; g.PX = Growth.Notes[0].X; g.PY = Growth.Notes[0].Y; Run(g, 0.1f, None); Check(g.Page == 1 && g.PhoneOpen && g.PhoneTab == 4, "walk over a note to read it"); g.PhoneOpen = false;
            g.Page = Growth.Notes.Length; Call(g, "TalkToWalker", g.Walkers[9]); Check(g.Page == 8 && g.FriendLevel(9) >= 2 && Pix.Wrap(Growth.Hugo, 224).Count <= 3 && Pix.Wrap(Growth.HugoLater, 208).Count <= 3, "Hugo solves the mystery"); 
            foreach (var t in Growth.Perks) if (Pix.Width(t.Info) > 220) Check(false, "ability text too long: " + t.Info); foreach (var t in Growth.Goals) if (Pix.Width(t.Text) > 142) Check(false, "goal text too long: " + t.Text);
            for (int kind = 0; kind < 4; kind++) for (int pick = 0; pick < 3; pick++) for (int seed = 0; seed < 4; seed++)
                    {
                        g = New(null, seed); Office(g); g.Cash = 90000; g.Team.Add(new Staff { Id = 0 }); g.Live.Add(new App { Name = "Sleepy Kingdom", Users = 50000, Stars = 4 }); g.Live.Add(new App { Name = "B", Users = 100, Stars = 3 }); g.RivalUsers = 500000; g.RivalSeen = kind; g.Day = 0; Call(g, "NextDay"); Run(g, 6, None);
                        if (g.Menu == null || g.Menu.Id != "rival") { Check(false, "the rival should ask something on Tuesday"); break; } g.Update(Dt, new Controls { Back = true }); if (g.Menu == null) Check(false, "you have to answer"); if (pick >= g.Menu.Options.Count) continue; if (seed == 0) Shot(g, "9" + kind + "-rival");
                        g.Menu.Selected = pick; g.Update(Dt, new Controls { Use = true }); if (g.Menu != null || g.RivalSeen != kind + 1 || g.Cash < 0) Check(false, "rival choice " + kind + " " + pick);
                    }
            Check(true, "every answer to the rival works");
            g = New(); g.Tasks[1] = Daily.Talk; Call(g, "SwapTask", 1); Check(g.Tasks[1] != Daily.Talk && g.Tasks.Distinct().Count() == 3, "swap a task you don't like"); int was = g.Tasks[0]; Call(g, "SwapTask", 0); Check(g.Tasks[0] == was, "once a day");
        }
        static void DailyRules()
        {
            var g = New(); Check(g.Tasks[0] == Daily.Hits && g.Tasks.Distinct().Count() == 3, "the first day starts with three tasks"); int cash = g.Cash; float xp = g.Xp;
            Call(g, "Did", Daily.Talk, 1); Check(g.TasksDone == 0 && g.Cash == cash, "half a task pays nothing"); Call(g, "Did", Daily.Talk, 1); Call(g, "Did", Daily.Talk, 1); Check(g.TasksDone == 1 && g.Cash == cash + Daily.TaskPay, "a finished task pays once");
            Call(g, "Did", Daily.Idea, 1); Call(g, "NextDay"); Check(g.Tasks.Contains(Daily.Idea) && g.TaskAt[Array.IndexOf(g.Tasks, Daily.Idea)] == 1 && !g.Tasks.Contains(Daily.Talk) && g.Tasks.Distinct().Count() == 3, "unfinished tasks wait for you, finished ones are replaced");
            for (int i = 0; i < 60; i++) { for (int k = 0; k < 3; k++) g.TaskAt[k] = 99; Call(g, "NewTasks"); if (g.Tasks.Contains(Daily.Bug) || g.Tasks.Contains(Daily.Review) || g.Tasks.Contains(Daily.Post)) { Check(false, "a task that can't be done yet"); break; } }
            g = New(); g.Asks.Add(new Ask { Who = 6, Stars = 3 }); g.Launches = 2; g.BigIdea = true; g.Project = Work("Soup Now", 1, 0, 1.2f); g.Project.Design = 99; cash = g.Cash; Call(g, "Launch"); int users = g.LaunchUsers; float got = g.Live[0].Users; Run(g, 4, None); g.Update(Dt, new Controls { Use = true }); g.Update(Dt, None); g.Update(Dt, new Controls { Use = true });
            Check(!g.BigIdea && Math.Abs(got - users) < 2 && g.Live[0].Stars >= 3 && g.Asks.Count == 0 && g.Cash > cash + 400 && g.Friends[6] == 3, "a launch answers a request and uses the big idea"); 
            g.Asks.Add(new Ask { Who = 6, Stars = 4.5f }); g.Project = Work("Bad Soup", 1, 0, 0.5f); cash = g.Cash; Call(g, "Launch"); Run(g, 4, None); g.Update(Dt, new Controls { Use = true }); g.Update(Dt, None); g.Update(Dt, new Controls { Use = true }); Check(g.Asks.Exists(q => q.Who == 6 && q.Stars == 4.5f) && g.Asks.Exists(q => q.Stars == 2.5f) && g.Cash == cash, "a bad app leaves the request open, and brings an easy one");
            g = New(); cash = g.Cash; for (int i = 0; i < Daily.Bugs.Length; i++) for (int k = 0; k < 2; k++) { var b = new Bug { X = 200, Y = 200, Look = i }; g.Bugs.Add(b); Call(g, "Squash", b, true); }
            Check(g.Species == 12 && g.Caught.All(c => c == 2) && g.Cash == cash + 11 * Daily.BugPay + 2 * Daily.GoldPay + Daily.AllBugsPay, "new bugs pay once, golden ones every time, and so does the whole collection");
            var seen = new HashSet<int>(); g = New(); g.Day = 4; g.Agents.Add(new Agent()); g.Live.Add(new App { Users = 9000 }); g.Project = Work("P", 1, 0, 1.1f); for (int i = 0; i < 9000; i++) { g.Hour = i % 2 == 0 ? 10 : 22.5f; g.Bugs.Clear(); for (int k = 0; k < 5; k++) g.Bugs.Add(new Bug()); seen.Add((int)Call(g, "PickBug")); } Check(seen.Count == 12, "every kind of bug can turn up");
            g = New(); g.Hour = 12; seen.Clear(); for (int i = 0; i < 3000; i++) seen.Add((int)Call(g, "PickBug")); Check(seen.SetEquals(new[] { 0, 1, 2, 11 }), "special bugs only come when their hint is true");
            g.Project = Work("P", 1, 0, 0.5f); Call(g, "Sleep", false); Check(g.Screen == Screen.Night && g.Day == 0 && g.Tomorrow.Count > 0, "the evening shows what you are close to"); Morning(g); Check(g.Screen == Screen.Play && g.Day == 1, "and then it is tomorrow");
            foreach (var t in Daily.Asks) if (Pix.Wrap(t, 148).Count > 3 || t.Any(ch => !Pix.CanWrite(ch))) Check(false, "request too long: " + t); foreach (var b in Daily.Bugs) if (Pix.Width(b.Hint) > 208 || Pix.Width(b.Fact) > 208) Check(false, "bug text too long: " + b.Name);
            g.Update(Dt, new Controls { Phone = true }); Check(g.PhoneOpen, "Q opens the phone"); float hour = g.Hour; Run(g, 1, None); Check(g.Hour == hour, "time stands still while you look at it"); g.Update(Dt, new Controls { Right = true }); g.Update(Dt, new Controls { Back = true }); Check(!g.PhoneOpen && g.PhoneTab == 1 && g.Menu == null, "and Esc closes it");
        }

        static Game AtRoom(string id, float hour, string save = null) { var g = New(save); Call(g, "GoOut"); g.Hour = hour; g.Cash = 90000; g.Launches = 3; var p = Game.Places.First(q => q.Id == id); g.PX = p.X; g.PY = p.Y + 6; g.Update(Dt, new Controls { Use = true }); g.Fade = g.BannerTime = 0; return g; }
        static void StandAt(Game g, string display) { var d = g.Inside.Displays.First(q => q.Id == display); var start = new PointF(g.Inside.DoorX, g.Inside.Floor.Bottom - 6); g.PX = start.X; g.PY = start.Y; foreach (var q in Bot.Reach(g)) { g.PX = q.X; g.PY = q.Y; if (!g.AtCounter && g.NearDisplay() == d && g.Prompt() == g.Inside.Prompt(d)) return; } g.PX = start.X; g.PY = start.Y; }
        static void AllRooms() { foreach (var r in New().Rooms) RoomRules(r.Id); VoltRules(); CafeRules(); HallRules(); BankRules(); VoltShots(); CafeShots(); HallShots(); BankShots(); }

        // True for every room. Things only one room has are checked in its own rules.
        static void RoomRules(string id)
        {
            var g = AtRoom(id, 12); var door = Game.Places.First(q => q.Id == id); Check(g.InShop && g.Inside.Id == id && g.Out && g.Menu == null && g.CanStand(g.PX, g.PY), id + ": E at the door takes you inside"); if (!g.InShop) return;
            var r = g.Inside; var reach = Bot.Reach(g); float x = g.PX, y = g.PY; bool counter = false; foreach (var q in reach) { g.PX = q.X; g.PY = q.Y; if (g.AtCounter) counter = true; } string missing = ""; foreach (var d in r.Displays) if (r.Prompt(d) != "") { StandAt(g, d.Id); if (g.NearDisplay() != d) missing += " " + d.Id; }
            Check(counter && missing == "", id + ": you can walk to the counter and to everything you can use" + missing);
            g.PX = r.Counter.X + r.Counter.Width / 2; g.PY = r.Counter.Bottom + 8; g.Update(Dt, new Controls { Use = true }); Check(g.Menu != null && g.Menu.Id == r.Menus[0] && !g.OnComputer && Choose(g, "Chat with " + r.Keeper) && g.Menu == null && g.Talking, id + ": " + r.Keeper + " helps you and talks to you");
            foreach (var line in r.Lines) if (Pix.Wrap(line, 224).Count > 3 || line.Any(ch => !Pix.CanWrite(ch))) Check(false, r.Keeper + " says too much: " + line);
            int ideas = g.Found.Count; g.PX = x; g.PY = y; Run(g, 1, new Controls { Y = 1 }); Check(!g.InShop && g.Out && Math.Abs(g.PX - door.X) < 2 && g.CanStand(g.PX, g.PY) && g.Found.Count == ideas, id + ": walk out of the door, back to the street");
            g = AtRoom(id, 20.95f); bool was = g.InShop; Run(g, 12, None); bool shut = was && !g.InShop && g.Out; g.PX = door.X; g.PY = door.Y + 6; g.Update(Dt, new Controls { Use = true }); Check(shut && !g.InShop, id + ": closes at nine, and you are back on the street");
            string path = Path.Combine(dir, id + "save.txt"); foreach (var f in new[] { path, path + ".old" }) File.Delete(f); g = AtRoom(id, 12, path); g.Save(); g = new Game(path, 1); Choose(g, "Continue"); Check(!g.InShop && !g.Out && g.CanStand(g.PX, g.PY), id + ": saving in here brings you back at home"); foreach (var f in new[] { path, path + ".old" }) File.Delete(f);
            g = AtRoom(id, 14); g.PY -= 30; Settle(g); g.Pops.Clear(); float hud = Covered(g); Check(hud < 0.09f, id + ": a quiet moment leaves the screen free: " + (hud * 100).ToString("0.0") + "% covered"); Speed(g, id);
        }

        static void VoltRules()
        {
            var g = AtRoom("volt", 12); Check(Data.Shop.All(i => g.Inside.Displays.Any(d => d.Id == i.Id)), "volt: everything on the list is on display");
            bool right = true; foreach (var d in g.Inside.Displays) { StandAt(g, d.Id); g.Update(Dt, new Controls { Use = true }); var item = Data.Shop.FirstOrDefault(i => i.Id == d.Id); string want = item == null ? "E-scooter" : d.Id == "computer" ? Data.ComputerNames[1] : item.Name; if (g.Menu == null || g.OnComputer || g.Menu.Options[g.Menu.Selected].Label != want) right = false; g.Close(); }
            Check(right, "volt: E at a display picks that item"); StandAt(g, "coffee"); g.Update(Dt, new Controls { Use = true }); int cash = g.Cash; Check(Choose(g, "Coffee machine") && cash - g.Cash == Data.Shop[1].Cost[0] * 9 / 10 && g.Own("coffee") == 1, "the computer shop is 10% cheaper");
        }

        static void VoltShots()
        {
            var g = AtRoom("volt", 14); Own(g, 1, 0, 1, 1); Run(g, .3f, None); Shot(g, "51-volt"); Settle(g); g.Pops.Clear(); StandAt(g, "scooter"); Shot(g, "52-volt-display"); g.PX = 240; g.PY = 162; g.Update(Dt, new Controls { Use = true }); Shot(g, "53-volt-counter"); Choose(g, "Chat"); Run(g, 3, None); Shot(g, "54-volt-chat");
        }

        static void Town()
        {
            foreach (int place in new[] { 0, 1 }) { bool every = true; foreach (float fps in new[] { 30f, 60f, 144f }) for (float s = 0; s < 3; s += 0.2f) { var o = New(); if (place == 1) Office(o); o.PX = o.Spot("door").X; o.PY = o.Floor.Bottom - 20 + s; for (int i = 0; i < fps * 2 && !o.Out; i++) o.Update(1 / fps, new Controls { Y = 1 }); if (!o.Out) { every = false; continue; } o.PY = 256; o.Update(Dt, new Controls { Use = true }); if (o.Out || !o.CanStand(o.PX, o.PY)) every = false; } Check(every, (place == 0 ? "garage" : "office") + ": you can always walk out of the door, and back in"); }
            var g = New(); g.PX = 296; g.PY = 200; Run(g, 1.2f, new Controls { Y = 1 }); Check(g.Out, "walk out of the garage into town"); g.Fade = 0;
            var reach = Bot.Reach(g); Check(Game.Places.All(p => reach.Any(q => Math.Abs(q.X - p.X) < 13 && q.Y > p.Y - 3 && q.Y < p.Y + 20)), "you can walk to every place in town");
            bool all = true; for (int day = 0; day < 60; day++) { g.Day = day; foreach (var s in g.IdeaSpots()) if (!reach.Any(q => Game.Dist(q.X, q.Y, s.X, s.Y) < 9)) all = false; } g.Day = 0; Check(all, "every idea can be reached, 60 days in a row");
            var i0 = g.IdeaSpots()[0]; g.PX = i0.X; g.PY = i0.Y; Run(g, .1f, None); Check(g.Ideas == 1 && g.Found.Count == 1, "you can pick up an idea");
            float moved = 0; foreach (var w in g.Walkers) moved -= w.X + w.Y; Run(g, 20, None); Check(g.Walkers.All(w => g.TownFree(w.X, w.Y, 0)), "nobody walks through walls");
            Action<string> go = id => { var p = Game.Places.First(q => q.Id == id); g.PX = p.X; g.PY = p.Y + 6; g.Close(); g.Update(Dt, new Controls { Use = true }); };
            g.Hour = 10;
            go("tower"); Check(g.Menu != null && g.Menu.Id == "move", "ask about the office in the tower"); g.Close();
            var wk = g.Walkers[0]; g.PX = wk.X + 14; g.PY = wk.Y; if (g.NearPlace() == null) { g.Update(Dt, new Controls { Use = true }); Check(g.TalkTime > 0, "people in town talk"); }
            var pals = New(); pals.GetType().GetMethod("GoOut", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(pals, null); var say = pals.GetType().GetMethod("TalkToWalker", BindingFlags.NonPublic | BindingFlags.Instance); pals.Project = Work("H", 1, 1, 0.1f);
            for (int day = 0; day < 9; day++) { pals.Day = day; for (int k = 0; k < 2; k++) foreach (var q in pals.Walkers) say.Invoke(pals, new object[] { q }); if (day == 1) Check(pals.FriendCount == 0, "two days of talking is not a friendship yet"); if (day == 3) Check(pals.FriendCount == 10, "after a few days everybody is a friend"); }
            Check(Enumerable.Range(0, 10).All(k => pals.FriendLevel(k) == 3) && pals.Friends[0] == 9 && pals.Project.Work > Data.Sizes[1].Work * 0.1f, "talking twice a day counts once, and friends help");
            DailyRules(); GrowthRules();
            var looks = Faces.Town.Concat(Faces.Team).Concat(new[] { Faces.Player }).Concat(g.Rooms.Select(r => r.Look)).Concat(new[] { Bank.Vesper }).ToArray(); var seen = new List<Pix>(); foreach (var l in looks) { var f = new Pix(56, 56); Faces.Portrait(f, 0, 0, l, 1, false); seen.Add(f); }
            Check(looks.Length == 20 && Enumerable.Range(0, 20).All(x => Enumerable.Range(0, x).All(y => seen[x].P.Where((c, k) => c != seen[y].P[k]).Count() > 700)), "twenty people, twenty different faces");
            foreach (var t in GarageToGiant.Town.People) foreach (var line in t.Talk.Concat(new[] { t.Meet, t.Friend, t.Best, t.Love.Replace("{app}", "Sleepy Kingdom"), t.Hate.Replace("{app}", "Sleepy Kingdom"), t.Night })) if (Pix.Wrap(line, 224).Count > 3 || line.Any(ch => !Pix.CanWrite(ch))) Check(false, t.Name + " says too much: " + line);
            foreach (var t in Data.People) foreach (var line in t.Lines) if (Pix.Wrap(line, 224).Count > 3) Check(false, "too long: " + line);
            go("garage"); Check(!g.Out && g.Walkable(g.PX, g.PY, 6), "go back inside"); g.PX = 296; g.PY = 200; Run(g, 1.2f, new Controls { Y = 1 }); g.Hour = 23.95f; Run(g, 3, None); Morning(g); Check(!g.Out && g.Day == 1, "fall asleep in town, wake up at home");
        }

        static void Saving()
        {
            string path = Path.Combine(dir, "testsave.txt"); foreach (var f in new[] { path, path + ".old", path + ".new" }) File.Delete(f);
            var g = New(path); Office(g); Own(g, 2, 1, 3, 1, 0, 0, 1, 0); g.Team.Add(new Staff { Id = 2 }); g.Team.Add(new Staff { Id = 0 });
            g.Project = Work("Taco Rocket", 1, 2, 0.4f); g.Project.Design = 12.5f; g.Live.Add(new App { Name = "Yap Box", Kind = 2, Size = 1, Users = 777.5f, Stars = 4.5f, Best = 900 }); g.Perks = 5; g.Marks = 9; g.Page = 3; g.Pace = 1; g.Fund[2] = 777; g.RivalUsers = 5000; g.RivalSeen = 2; g.TaskAt[1] = 1; g.Caught[11] = 2; g.BigIdea = true; g.Asks.Add(new Ask { Who = 7, Stars = 3.5f }); g.Friends[3] = 5; g.TalkDay[3] = 8; g.Launches = 4; g.Hour = 15.25f; g.Day = 8; g.Ads = 3; g.Goal = 2; g.AddBug(300, 200); g.Agents.Add(new Agent { Tier = 2 }); g.Changes.Add(new Change { What = Data.Snippets[0] }); g.Past.AddRange(new[] { 5, 10 }); g.News = "Big = news"; g.Ideas = 3; g.Scooter = true; g.Earned = 1234; g.Project.Features = 5; g.Project.Color = 3; g.Save(); g.Save();
            var h = new Game(path, 1); Check(h.Menu.Options[0].Label == "Continue", "the title offers Continue"); Choose(h, "Continue");
            Check(h.Tasks.SequenceEqual(g.Tasks) && h.TaskAt.SequenceEqual(g.TaskAt) && h.Caught[11] == 2 && h.BigIdea && h.Asks.Count == 1 && h.Asks[0].Who == 7 && h.Asks[0].Stars == 3.5f, "tasks, requests and the collection are saved"); Check(h.Perks == 5 && h.Marks == 9 && h.Page == 3 && h.Pace == 1 && h.Fund[2] == 777 && h.RivalUsers == 5000 && h.RivalSeen == 2 && (h.Made & 4) == 4, "abilities, notes, town projects and the rival are saved"); Check(h.Friends[3] == 5 && h.TalkDay[3] == 8 && h.TalkDay[4] == -1, "friendships are saved"); Check(h.Company == g.Company && h.Cash == g.Cash && h.Place == 1 && h.Day == 8 && Math.Abs(h.Hour - 15.25f) < 0.1f && h.Team.Count == 2 && h.Team[0].Id == 2 && h.Own("desk") == 3 && h.Project.Name == "Taco Rocket" && Math.Abs(h.Project.Design - 12.5f) < 0.01f && h.Live[0].Users == 777.5f && h.Bugs.Count == 1 && h.Ads == 3 && h.Goal == 2 && h.Agents.Count == 1 && h.Agents[0].Tier == 2 && h.Changes.Count == 1 && h.Past.Count == 2 && h.News == "Big = news" && h.Ideas == 3 && h.Scooter && h.Earned == 1234 && h.Project.Features == 5 && h.Project.Color == 3 && h.Date == g.Date, "everything comes back");
            File.WriteAllText(path, "version=1\ncompany=uu\nnumbers=340 1 2 1 0 0 0 0 0 90 5 0 0 0\nfloats=8 70 16.9 1.063 -99 0.796\nowns=0 0 0 0 0 0 0 0\nteam=\nproject=\nlive0=Angry Penguin|0|0|1|120|0|210.789|3.5|284.85\n"); h = new Game(path, 1); Choose(h, "Continue");
            Check(h.Company == "uu" && h.Cash == 3400 && h.Day == 1 && (int)h.Live[0].Users == 4215 && File.Exists(path + ".version1"), "a save from the first version still works, and a copy is kept"); File.Delete(path + ".version1"); g.Save(); g.Save();
            string older = System.Text.RegularExpressions.Regex.Replace(Version2, @"(numbers=.*) \d+(\r?\n)", "$1$2"), at2 = path + "2"; foreach (var f in new[] { at2, at2 + ".old" }) File.Delete(f); File.WriteAllText(at2, older); h = new Game(at2, 1); Check(older.Length < Version2.Length && h.Load() && h.Company == "Old Friends" && h.Pending == 0, "a save from before the bank card still loads");
            File.WriteAllText(path, "version=1\nnumbers=oops"); h = new Game(path, 1); Check(h.Load() && h.Company == "Pixel Pals", "a damaged save falls back to the backup");
            File.WriteAllText(path, ""); File.WriteAllText(path + ".old", "x"); h = new Game(path, 1); Choose(h, "Continue"); Check(h.Screen == Screen.Title && h.Menu != null, "two damaged saves don't crash");
            foreach (var f in new[] { path, path + ".old" }) File.Delete(f);
            g = New(path); g.Day = 4; g.Cash = 5000; g.Save(); g.Open("bed"); Choose(g, "Go to sleep"); g.Save(); h = new Game(path, 1); Choose(h, "Continue"); h.Open("bed"); Choose(h, "Go to sleep"); Check(h.Cash == 4400, "quitting on the bills screen doesn't charge you twice");
            foreach (var f in new[] { path, path + ".old" }) File.Delete(f);
            g = New(path); g.Muted = true; g.Save(); h = new Game(path, 1); Check(h.Muted && !h.MusicOff, "sound off is remembered, already on the title screen"); g.Muted = false; g.MusicOff = true; g.Save(); h = new Game(path, 1); Check(!h.Muted && h.MusicOff, "and so is music off");
            g = New(path); Office(g); g.Live.Add(new App { Name = "Yap Box", Kind = 2, Users = 50000, Stars = 4 }); g.RivalUsers = 500000; g.Day = 0; Call(g, "NextDay");
            h = new Game(path, 1); Choose(h, "Continue"); Run(h, 6, None); Check(h.Menu != null && h.Menu.Id == "rival", "quitting before the rival asks doesn't skip the question");
            h.Save(); h = new Game(path, 1); Choose(h, "Continue"); Run(h, 6, None); Check(h.Menu != null && h.Menu.Id == "rival", "nor does quitting while it is on the screen");
            Choose(h, "Ignore"); h = new Game(path, 1); Choose(h, "Continue"); Run(h, 6, None); Check(h.RivalSeen == 1 && h.Menu == null, "but once you answer, it is over");
            foreach (var f in new[] { path, path + ".old" }) File.Delete(f);
        }

        static void SoundData()
        {
            var s = new Sounds(false); var src = "coin done no miss launch big paid bug zap squash select move talk drink buy".Split(' ').Concat(Enumerable.Range(0, 13).Select(i => "hit" + i)).Concat(Enumerable.Range(0, 5).Select(i => "star" + i));
            Check(src.All(s.Has), "every sound the game asks for exists");
            Check(s.Names.All(n => { float m = s.Wave(n).Max(v => Math.Abs(v)); return m > 0.08f && m < 0.75f; }), "effects are neither silent nor too loud");
            var song = s.Wave("song"); float peak = song.Max(v => Math.Abs(v)); Check(peak > 0.15f && peak < 0.9f, "music: " + song.Length / Sounds.Rate + " seconds, peak " + peak.ToString("0.00"));
            using (var live = new Sounds(true)) { for (int w = 0; w < 30 && live.Played == 0; w++) Thread.Sleep(100); Thread.Sleep(700); int from = live.Played; Thread.Sleep(1000); int n = live.Played - from; Check(n == 0 || (n > 35 && n < 60), n == 0 ? "no speakers here: the game stays quiet" : "the speakers keep up (played silence): " + n + " blocks in a second"); }
            Check(Math.Abs(song[0] - song[song.Length - 1]) < 0.08f, "music loops without a click");
        }

        // The real frame loop, in a window far off the screen that never takes the keyboard.
        class HiddenWindow : GameWindow
        {
            public int Frames; public HiddenWindow() : base(null, false) { StartPosition = FormStartPosition.Manual; Location = new Point(-9000, -9000); ShowInTaskbar = false; }
            protected override bool ShowWithoutActivation { get { return true; } }
            protected override bool InFront { get { Frames++; return true; } }
        }

        static void Window()
        {
            using (var h = new HiddenWindow())
            {
                EventHandler loop = h.Loop; Application.Idle += loop; var w = Stopwatch.StartNew(); double took = 0;
                var t = new System.Windows.Forms.Timer { Interval = 2000 }; t.Tick += (s, e) => { t.Stop(); took = w.Elapsed.TotalSeconds; h.Game.Quit = true; }; t.Start();
                Application.Run(h); Application.Idle -= loop; double fps = h.Frames / took; Check(fps > 50 && fps < 70, "the game loop runs smoothly and quits: " + fps.ToString("0") + " frames a second");
            }
            string path = Path.Combine(dir, "windowsave.txt"); File.Delete(path); File.Delete(path + ".old");
            using (var w = new GameWindow(path, false))
            {
                Action<string, object> call = (n, arg) => typeof(GameWindow).GetMethod(n, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(w, new[] { arg });
                Action<Keys> tap = k => { call("OnKeyDown", new KeyEventArgs(k)); w.Step(Dt, true); call("OnKeyUp", new KeyEventArgs(k)); w.Step(Dt, true); };
                tap(Keys.Enter); foreach (char ch in "Mega Emu") call("OnKeyPress", new KeyPressEventArgs(ch)); call("OnKeyDown", new KeyEventArgs(Keys.E)); w.Step(Dt, true); call("OnKeyUp", new KeyEventArgs(Keys.E));
                Check(w.Game.Screen == Screen.Naming && w.Game.Company == "Mega Emu", "typing a name with E and M in it works"); tap(Keys.Enter);
                float x = w.Game.PX; call("OnKeyDown", new KeyEventArgs(Keys.D)); for (int i = 0; i < 30; i++) w.Step(Dt, true); call("OnKeyUp", new KeyEventArgs(Keys.D)); Check(w.Game.PX > x + 30, "D walks right");
                float hour = w.Game.Hour; for (int i = 0; i < 60; i++) w.Step(Dt, false); Check(w.Game.Hour == hour, "the game pauses when another window is in front");
                tap(Keys.Escape); Check(w.Game.Menu != null && w.Game.Menu.Id == "pause", "Esc pauses"); w.Game.Fade = 0; w.Step(Dt, true);
                using (var b = new Bitmap(w.Width, w.Height)) { w.DrawToBitmap(b, new Rectangle(0, 0, b.Width, b.Height)); b.Save(Path.Combine(dir, "window.png")); }
                call("OnFormClosing", new FormClosingEventArgs(CloseReason.UserClosing, false)); Check(File.Exists(path), "closing the window saves");
            }
            File.Delete(path); File.Delete(path + ".old");
        }

        // --------------------------------------------------------------- pictures

        static float Covered(Game g) { g.HideHud = true; var a = (int[])g.Draw().P.Clone(); g.HideHud = false; g.Draw(); var b = g.Draw().P; int n = 0; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) n++; return n / (float)a.Length; }
        static void Settle(Game g) { for (int i = 0; i < 480; i++) { g.Clock += Dt; g.Draw(); } } // lets the morning card and the goal go away

        static void Shot(Game g, string name)
        {
            var p = g.Draw(); int w = Game.ViewW * 2, h = Game.ViewH * 2;
            using (var b = new Bitmap(w, h, PixelFormat.Format32bppRgb))
            {
                var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, b.PixelFormat); var a = new int[w * h];
                for (int i = 0; i < a.Length; i++) a[i] = p.P[i / w / 2 * Game.ViewW + i % w / 2];
                Marshal.Copy(a, 0, d.Scan0, a.Length); b.UnlockBits(d); b.Save(Path.Combine(dir, name + ".png"));
            }
        }

        static void Shots()
        {
            var g = new Game(null, 3); Run(g, .3f, None); Shot(g, "00-title");
            g.Update(Dt, new Controls { Use = true }); g.Update(Dt, new Controls { Typed = "Pixel Pa" }); Shot(g, "01-naming");
            g = New(); Run(g, 1.5f, None); Shot(g, "02-first-day");
            g.BannerTime = 0; g.Project = Work("Goblin Golf", 0, 0, .45f); g.PX = 176; g.PY = 140; g.Open("computer"); Shot(g, "03-computer");
            Choose(g, "Code"); Run(g, 2.2f, None); g.Combo = 12; Shot(g, "04-coding"); g.Update(Dt, new Controls { Back = true });
            g.Open("shop"); Shot(g, "05-shop"); g.Open("hire"); Shot(g, "06-hire"); g.Open("kind"); Shot(g, "07-kind"); g.Open("bed"); Shot(g, "08-bed");
            g.Project = Work("Goblin Golf", 0, 0, 1.18f); g.Project.Design = 30; g.Level = 6; g.Open("launch"); Shot(g, "09-ask-launch"); Choose(g, "Launch it"); Run(g, 3.6f, None); Shot(g, "10-launch");
            g.Update(Dt, new Controls { Use = true }); g.Day = 4; Own(g, 1, 1, 2, 1, 1, 1, 1, 1); g.Team.Add(new Staff { Id = 1 }); g.Team.Add(new Staff { Id = 0 }); g.Cash = 9000; g.WeekIncome = 6400; g.CloudBill = 512; g.Open("bed"); Choose(g, "Go to sleep"); Shot(g, "11-bills");
            g.Update(Dt, new Controls { Use = true }); g.Project = Work("Taco Rocket", 1, 1, .68f); g.Hour = 12; Run(g, 12, None); g.Fade = 0; for (int i = 0; i < 6; i++) g.AddBug(250 + i * 20, 190 + i * 4);
            var s = g.Team[0]; g.PX = s.X + 4; g.PY = s.Y + 14; g.Face = 0; Run(g, .1f, new Controls { X = .01f }); g.Update(Dt, new Controls { Use = true }); g.SnapCamera(); Run(g, .3f, None); Shot(g, "12-talk"); Speed(g, "garage, day");
            g.Hour = 20; g.PX = 300; g.PY = 180; Run(g, .4f, new Controls { X = 1 }); g.TalkTime = 0; Shot(g, "13-garage-night"); Speed(g, "garage, night");
            g = New(); Office(g); Own(g, 3, 1, 4, 1, 1, 1, 1, 1); for (int i = 0; i < 4; i++) g.Team.Add(new Staff { Id = i }); g.Project = Work("Gossip Nest", 2, 2, .7f); g.Hour = 12; Run(g, 12, None); g.Fade = g.BannerTime = 0; g.Sparks.Clear(); g.PX = 330; g.PY = 178; g.SnapCamera(); Run(g, .3f, new Controls { X = -1 }); Shot(g, "14-office");
            g.PX = 590; g.PY = 190; g.SnapCamera(); Shot(g, "15-office-right"); g.Open("shop"); g.Menu.Selected = 8; g.Open("shop"); Shot(g, "19-ads"); g.Close(); g.Live.Add(new App { Name = "Yap Box", Kind = 2, Size = 1, Users = 83777, Stars = 4.5f, Features = 11, Color = 6, Icon = 6 }); g.Live.Add(new App { Name = "Soup Panda", Kind = 1, Size = 2, Users = 62411, Stars = 3, Color = 1 }); g.Open("apps"); Shot(g, "16-apps"); g.Open("money"); Shot(g, "17-money"); g.Close();
            g.Hour = 21; g.PX = 300; g.SnapCamera(); Run(g, .1f, None); Shot(g, "18-office-night"); Speed(g, "office, night");
        }

        static void NewShots()
        {
            var g = New(null, 5); g.Launches = 9; g.Cash = 12400; g.Past.AddRange(new[] { 120, 260, 420, 380, 610, 900, 840, 1200 }); g.DayIncome = 760; g.Live.Add(new App { Name = "Yap Box", Kind = 2, Size = 1, Users = 83777, Stars = 4.5f, Features = 11, Color = 6, Icon = 6 });
            g.Fade = g.BannerTime = 0; Shots("20-desktop", g, "computer"); Choose(g, "Start a new app"); Shot(g, "21-idea"); g.Menu.Selected = 3; Shot(g, "21-idea-ai"); g.Menu.Selected = 5; Shot(g, "21-idea-video"); g.Menu.Selected = 4; Shot(g, "21-idea-money"); Choose(g, "Chat"); Choose(g, "Medium"); Choose(g, "Stickers"); Choose(g, "Voice"); Choose(g, "Live tr"); Shot(g, "22-features"); Choose(g, "Next"); Shot(g, "23-earn"); Choose(g, "Monthly"); Choose(g, "Colour"); Shot(g, "24-look"); Choose(g, "Next"); Shot(g, "25-name");
            Choose(g, "Start building"); g.Team.Add(new Staff { Id = 1, Here = true, AtDesk = true }); g.Agents.Add(new Agent { Tier = 0 }); g.Agents.Add(new Agent { Tier = 2 }); g.Project.Work = g.Project.Needed * 0.55f; g.Shown = g.Project.Work * 9; for (int i = 0; i < 4; i++) g.AddBug(300, 200); g.Changes.Add(new Change { What = Data.Snippets[3], Wrong = true, Tier = 0 }); g.Changes.Add(new Change { What = Data.Snippets[8], Tier = 2 }); Run(g, 2, None); g.Combo = 23; Shot(g, "26-studio");
            g.Update(Dt, new Controls { Back = true }); Shot(g, "27-desktop-busy"); g.Open("rent"); Shot(g, "28-rent"); g.Open("agents"); Shot(g, "29-agents"); g.Open("review"); Shot(g, "30-review"); g.Open("news"); Shot(g, "31-news");
            g.Bugs.Clear(); g.Close(); Office(g); Own(g, 2, 1, 2, 1); g.Close(); g.GetType().GetMethod("GoOut", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, null); Run(g, 3, None); g.Fade = g.BannerTime = 0; g.Sparks.Clear(); g.Pops.Clear();
            Action<string, float, float, float> at = (n, x, y, h) => { g.PX = x; g.PY = y; g.Hour = h; g.SnapCamera(); Run(g, .2f, None); g.Pops.Clear(); g.BannerTime = 0; Shot(g, n); };
            at("40-town-home", 200, 280, 11); Settle(g); at("40b-town-quiet", 200, 280, 11); g.Asks.Add(new Ask { Who = 6, Stars = 3.5f }); g.Open("pause"); Shot(g, "92-pause"); g.Close(); g.OpenMap(); g.MapPick = 2; Shot(g, "90-map"); g.MapOpen = false; g.Asks.Clear(); g.HudFull = true; Settle(g); Shot(g, "91-everything"); g.HudFull = false; Settle(g); g.Focus = 0; g.Burnt = true; g.Pending = 1250; g.Earned = 60000; at("60-burnt", 560, 262, 11); g.Burnt = false; g.Focus = 28; g.Earned = 600000; g.Cash = 1482300; at("61-tired-gold", 560, 480, 15); g.Focus = 52; g.Earned = 6000000; at("62-late-black", 760, 275, 22.4f); g.Focus = 96; g.Pending = 0; g.Earned = 0; g.Cash = 40000; at("41-town-tower", 950, 275, 12); at("42-park", 420, 470, 14); at("43-houses", 1040, 640, 15); at("44-beach", 500, 830, 16); at("45-pier", 1220, 840, 12); at("46-hall", 1230, 280, 13); at("47-night-tower", 930, 275, 21.2f); at("48-night-beach", 1200, 820, 21.2f); at("49-sunset-park", 420, 560, 18.4f); Speed(g, "town, evening");
            var wk = g.Walkers[0]; g.Hour = 12; g.PX = wk.X + 16; g.PY = wk.Y + 2; g.Update(Dt, new Controls { Use = true }); g.SnapCamera(); Run(g, 3.2f, None); Shot(g, "50-town-talk"); g.TalkTime = 0;
            foreach (int k in new[] { 6, 9 }) { wk = g.Walkers[k]; g.Hour = k == 9 ? 19 : 10; g.Friends[k] = k == 9 ? 7 : 2; g.TalkDay[k] = -1; g.PX = wk.X + 16; g.PY = wk.Y + 2; g.GetType().GetMethod("TalkToWalker", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { wk }); g.SnapCamera(); Run(g, 3.2f, None); Shot(g, "7" + k + "-friend"); g.TalkTime = 0; }
            g.TaskAt[0] = 40; g.TaskAt[1] = 1; g.TaskAt[2] = 1; g.Asks.Clear(); g.Asks.Add(new Ask { Who = 6, Stars = 3.5f }); g.Asks.Add(new Ask { Who = 8, Stars = 4 }); for (int k = 0; k < 9; k++) g.Caught[k] = k % 5; g.Caught[11] = 1; g.PhoneBug = 3;
            for (int k = 0; k < 3; k++) { g.OpenPhone(k); Shot(g, "8" + k + "-phone"); } g.Marks = 0x215; g.Perks = 1; g.OpenPhone(3); Shot(g, "85-goals"); g.PhonePerks = true; g.Perks = 0x2D; Shot(g, "86-perks"); g.PhonePerks = false; g.Page = 3; g.PhoneNote = 2; g.OpenPhone(4); Shot(g, "87-notes"); g.PhoneOpen = false; g.Open("perk"); Shot(g, "88-perk"); g.Fund[0] = 6000; g.Hour = 12; g.Open("hall"); Shot(g, "89-hall"); g.Close();
            for (int k = 0; k < 5; k++) g.Fund[k] = Growth.Projects[k].Cost; g.Page = 0; Action<string, float, float, float> visit = (n, x, y, hh) => { g.PX = x; g.PY = y; g.Hour = hh; g.SnapCamera(); g.Update(Dt, None); g.Close(); g.PhoneOpen = false; Shot(g, n); };
            visit("a0-school", 690, 274, 13); visit("a1-market", 262, 830, 21); visit("a2-drones", 250, 600, 21.5f); visit("a3-park", 520, 560, 14); visit("a4-stop-note", 270, 285, 10); g.Fund[2] = 0; g.PX = 330; g.PY = 400; Call(g, "Did", Daily.Idea, 1); Shot(g, "83-chip"); g.Hour = 23; int dayNow = g.Day; Call(g, "StartNight", false); Run(g, 3, None); Shot(g, "84-night"); g.Screen = Screen.Play; g.Hour = 12; for (int k = 0; k < 10; k++) { g.Friends[k] = k * 2 % 11; } g.Open("computer"); g.Open("contacts"); g.Menu.Selected = 4; Shot(g, "70-contacts"); g.Menu.Selected = 0; Shot(g, "72-contacts"); Check(g.OnComputer, "contacts open on the computer"); g.Open("hire"); g.Menu.Selected = 1; Shot(g, "71-hire"); g.Close();
        }
        static void Shots(string name, Game g, string menu) { g.Open(menu); Shot(g, name); }

        static void Speed(Game g, string name)
        {
            for (int i = 0; i < 30; i++) g.Draw();
            var w = Stopwatch.StartNew(); for (int i = 0; i < 100; i++) g.Draw(); double ms = w.Elapsed.TotalMilliseconds / 100;
            Check(ms < 9, "drawing the " + name + ": " + ms.ToString("0.0") + " ms a frame");
        }

        // ------------------------------------------------------------------- bots

        static void Bots()
        {
            var bots = new List<Bot>();
            foreach (int seed in new[] { 1, 2, 3 })
            {
                bots.Add(new Bot("beginner", seed, 0.075f, 0.10f, 0.95f)); bots.Add(new Bot("average", seed, 0.05f, 0.04f, 1.05f)); bots.Add(new Bot("good", seed, 0.03f, 0.015f, 1.15f)); bots.Add(new Bot("rusher", seed, 0.05f, 0.04f, 0.62f));
            }
            for (int i = 0; i < 3; i++) for (int seed = 1; seed < 3; seed++) bots.Add(new Bot("ai " + Data.Ais[i].Tag.ToLower(), seed, 0.05f, 0.04f, 1.05f) { Ai = i });
            var marathon = new Bot("marathon", 1, 0.05f, 0.04f, 1.05f) { Ai = 1 }; bots.Add(marathon);
            Parallel.ForEach(bots, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, b => b.Play(b.Name == "marathon" ? 600 * 60 : 240 * 60, b.Name == "marathon" ? Data.Goals.Length : Data.BigGoal + 1));
            foreach (var b in bots.OrderBy(b => b.Name)) Console.WriteLine("    " + b.Report());
            Check(marathon.Goals == Data.Goals.Length, "the last goal can be reached: " + (marathon.Time / 3600).ToString("0.0") + " hours, now " + marathon.Users.ToString("N0") + " users, $" + marathon.Cash.ToString("N0") + ", town projects at minute" + marathon.Towns);
            Check(bots.All(b => b.First > 0 && b.First < 10 * 60), "every bot launches an app within 10 minutes");
            Check(bots.Where(b => b.Name != "rusher").All(b => b.OfficeAt > 0), "every careful bot reaches the office");
            Check(bots.Where(b => b.Name != "rusher").All(b => b.WonAt > 0), "every careful bot reaches the goal");
        }
    }

    // Plays through the same controls as a person, with a person's slow reactions and mistakes.
    class Bot
    {
        public string Name; public float First, Hired, OfficeAt, WonAt, Time; public int Debts, Hits, Misses, MaxBugs;
        readonly Game g; readonly Random r; readonly float slop, lapse, polish; float stars; string trouble = "";
        readonly Dictionary<Note, float> plan = new Dictionary<Note, float>();

        public int Ai = -1; int ai { get { return Ai; } } public Bot(string name, int seed, float slop, float lapse, float polish) { Name = name; r = new Random(seed); this.slop = slop; this.lapse = lapse; this.polish = polish; g = new Game(null, seed); }

        void Frame(Controls c)
        {
            var s = g.Screen; int cash = g.Unpaid; g.Update(1 / 60f, c); Time += 1 / 60f; if (g.Unpaid > cash) Debts++;
            if (s != Screen.Launch && g.Screen == Screen.Launch) { stars += g.Launched.Stars; if (First == 0) First = Time; }
            if (Hired == 0 && g.Team.Count > 0) Hired = Time; if (OfficeAt == 0 && g.Place == 1) OfficeAt = Time; if (WonAt == 0 && g.Won) WonAt = Time; MaxBugs = Math.Max(MaxBugs, g.Bugs.Count);
        }
        void Wait(float s) { for (float t = 0; t < s; t += 1 / 60f) Frame(new Controls()); }
        bool Choose(string label)
        {
            if (g.Menu == null) return false; int i = g.Menu.Options.FindIndex(o => o.Label.StartsWith(label) && o.Enabled); if (i < 0) return false;
            Wait(0.8f); g.Menu.Selected = i; Frame(new Controls { Use = true }); return true;
        }

        public string Report() { return string.Format("{0,-9} first app {1,4:0.0} min, hired {2,4:0.0}, office {3,4:0.0}, goal {4,5:0.0} | launches {5}, stars {6:0.0}, level {7}, debts {8}, hits {9:0}%, most bugs {10}, ads {12}{11}", Name, First / 60, Hired / 60, OfficeAt / 60, WonAt / 60, g.Launches, stars / Math.Max(1, g.Launches), g.Level, Debts, 100f * Hits / Math.Max(1, Hits + Misses), MaxBugs, trouble, g.Ads) + (WonAt == 0 ? ", now $" + g.Cash + " and " + (int)g.TotalUsers + " users, week " + g.Week : ""); }

        public string Towns = ""; public int Cash { get { return g.Cash; } } public int Users { get { return (int)g.TotalUsers; } } public int Goals { get { return g.Goal; } }
        public void Play(float limit, int goals)
        {
            Choose("New game"); Frame(new Controls { Typed = Name }); Wait(2); Frame(new Controls { Enter = true });
            while (Time < limit && g.Goal < goals)
            {
                if (g.Screen == Screen.Launch || g.Screen == Screen.Bills || g.Screen == Screen.Night) { Wait(g.Screen == Screen.Night ? 2.6f : 1.5f); Frame(new Controls { Use = true }); continue; }
                if (g.Menu != null && (g.Menu.Id == "perk" || g.Menu.Id == "rival")) { var ok = g.Menu.Options.Where(o => o.Enabled).ToList(); Choose(ok[r.Next(g.Menu.Id == "perk" ? ok.Count - 1 : ok.Count)].Label); continue; }
                if (g.Menu != null) { Frame(new Controls { Back = true }); continue; }
                if (g.Screen == Screen.Coding) { Code(); continue; }
                bool hunter = g.Team.Exists(s => s.Info.Hunts);
                if (g.Bugs.Count >= (hunter ? 6 : 3)) { Hunt(); continue; }
                if (g.Focus < 4)
                {
                    if (g.Own("coffee") > 0 && g.TotalHours - g.CoffeeAt >= Data.CoffeeHours && g.Hour < 21) { if (Go("coffee")) Frame(new Controls { Use = true }); Wait(0.5f); }
                    else if (g.Hour < 18) { int day = g.Day; for (int i = 0; i < 40 && g.Focus < 55 && g.Day == day && g.Screen == Screen.Play; i++) Wait(1); }
                    else if (Go("bed")) { Frame(new Controls { Use = true }); Choose("Go to sleep"); }
                    continue;
                }
                if (Go("computer")) { Frame(new Controls { Use = true }); Office(); }
            }
        }

        bool Buy(string menu, string label, int cost)
        {
            if (g.Cash - cost < g.WeeklyBills * (g.Weekday >= 2 ? 1 : 0.6f) - g.DailyIncome * (4 - g.Weekday) * 0.7f) return false;
            g.Open(menu); bool ok = Choose(label); g.Open("computer"); return ok;
        }
        bool BuyItem(string id, int upTo) { int have = g.Own(id); if (have >= upTo) return false; var it = Data.Shop.First(i => i.Id == id); return Buy("shop", id == "computer" ? Data.ComputerNames[have + 1] : it.Name, it.Cost[have]); }

        void Office()
        {
            if (g.Menu == null || g.Menu.Id != "computer") return;
            bool office = g.Place == 1; int room = g.Home.Desks;
            if (g.Launches > 0)
            {
                BuyItem("coffee", 1); if (g.Team.Count < room && g.Own("desk") == g.Team.Count) BuyItem("desk", room);
                if (g.IsOpen("hire")) foreach (int id in office ? new[] { 1, 2, 0, 3 } : new[] { 1, 2 }) if (!g.Team.Exists(s => s.Id == id) && g.Own("desk") > g.Team.Count && g.Team.Count < room) { Buy("hire", Data.People[id].Name, Data.People[id].Pay * 2); break; }
                BuyItem("computer", 1); BuyItem("chair", 1); BuyItem("plant", 1); BuyItem("board", 1); if (g.Cash > 9000 || office) BuyItem("computer", office ? 3 : 2); if (office) { BuyItem("server", 1); BuyItem("zapper", 1); if (g.Team.Count == room && g.Own("computer") == 3) Buy("shop", "Ad campaign", Data.AdCost(g.Ads)); }
                if (!office && g.IsOpen("office") && g.Cash > Homes.All[1].Price + 3000) { g.Open("move"); if (Choose("Move in")) return; g.Open("computer"); }
            }
            if (office && g.Team.Count == room) for (int i = 0; i < 5; i++) if (!g.Built(i)) { int left = Growth.Projects[i].Cost - g.Fund[i]; if (g.Cash - left > g.WeeklyBills * 2) { g.Open("hall"); Choose(Growth.Projects[i].Name); Choose("Pay the rest"); Towns += " " + (i + 1) + "@" + (Time / 60).ToString("0"); g.Close(); g.Open("computer"); } break; }
            if (g.Project == null)
            {
                g.Open("kind"); int k = g.KindOpen(g.Hot) ? g.Hot : Enumerable.Range(0, 3).Where(g.KindOpen).OrderBy(i => i == g.LastKind ? 1 : 0).ThenByDescending(i => i).First();
                Choose(Data.Kinds[k].Name); Choose(g.Place == 1 && g.Team.Count >= 3 ? "Big" : g.Team.Count >= 1 ? "Medium" : "Small");
                foreach (int i in Enumerable.Range(0, 5).OrderBy(i => r.Next()).Take(Data.Slots(g.Draft.Size))) Choose(g.Draft.Info.Features[i].Name); Choose("Next"); Choose(k == 0 ? "Extras" : "Free"); Choose("Next"); Wait(1.5f); Choose("Start building"); return;
            }
            if (ai >= 0 && g.IsOpen("ai") && g.Agents.Count < g.AgentRoom) Buy("rent", Data.Ais[ai].Name, Data.Ais[ai].Pay * 2);
            if (g.Changes.Count > 0) { g.Open("review"); while (g.Menu != null && g.Menu.Id == "review" && g.Changes.Count > 0) { Wait(3.5f); bool wrong = g.Changes[0].Wrong; if (r.NextDouble() < lapse * 2.5) wrong = !wrong; if (!Choose(wrong ? "Throw" : "Use")) break; } g.Open("computer"); if (g.Bugs.Count >= 5) return; }
            if (g.Live.Count > 0 && g.IsOpen("news") && g.CanPost && g.Bugs.Count < 4) { g.Open("news"); Choose("Post a video"); g.Open("computer"); }
            if (g.Project == null) return;
            if (g.Project.Done >= polish) { Choose("Launch"); Choose("Launch it"); return; }
            if (!Choose("Code")) Choose("Polish");
        }

        void Code()
        {
            plan.Clear(); float enough = polish;
            while (g.Screen == Screen.Coding)
            {
                if (g.Focus < 3 && Name != "rusher") { Frame(new Controls { Back = true }); g.Close(); return; } // takes a break
                if (g.Project.Done >= enough || g.Bugs.Count >= 8) { Wait(0.3f); Frame(new Controls { Back = true }); return; }
                var c = new Controls(); int combo = g.Combo;
                foreach (var n in g.Notes)
                {
                    float late; if (!plan.TryGetValue(n, out late)) plan[n] = late = n.Red ? (r.NextDouble() < lapse * 1.5 ? 0 : 99) : r.NextDouble() < lapse ? 99 : (float)(Math.Sqrt(-2 * Math.Log(1 - r.NextDouble())) * Math.Cos(6.283 * r.NextDouble())) * slop;
                    if (late < 90 && (n.X - Game.HitX) / g.NoteSpeed + late <= 0) { c.Hit = true; plan[n] = 99; break; }
                }
                Frame(c); if (c.Hit) if (g.Combo > combo) Hits++; else Misses++;
            }
        }

        void Hunt()
        {
            for (float t = 0; t < 14 && g.Bugs.Count > 1 && g.Screen == Screen.Play && g.Menu == null; )
            {
                var b = g.Bugs.OrderBy(x => Game.Dist(x.X, x.Y, g.PX, g.PY)).First(); float bx = b.X, by = b.Y;
                var path = Find(g, (x, y) => Game.Dist(x, y, bx, by) < 8); float until = t + 0.4f;
                for (int i = Math.Min(1, path == null ? 0 : path.Count - 1); t < until && g.Screen == Screen.Play && g.Menu == null; t += 1 / 60f)
                    if (path == null || i >= path.Count) Frame(new Controls { X = b.X - g.PX, Y = b.Y - g.PY }); else if (Step(path[i])) i++;
            }
        }
        bool Step(PointF p) { float dx = p.X - g.PX, dy = p.Y - g.PY; if (Math.Abs(dx) < 2.2f && Math.Abs(dy) < 2.2f) return true; Frame(new Controls { X = Math.Abs(dx) < 0.8f ? 0 : dx, Y = Math.Abs(dy) < 0.8f ? 0 : dy }); return false; }

        bool Go(string place)
        {
            var path = Path(g, place); if (path == null) { trouble = " NO WAY TO " + place; Wait(1); return false; }
            float start = Time; int day = g.Day; foreach (var p in path) while (!Step(p)) { if (g.Screen != Screen.Play || g.Day != day || g.Menu != null) return false; // fell asleep on the way
                if (Time - start > 15) { trouble = string.Format(" STUCK going to {0} at {1:0.0},{2:0.0}, wants {3:0.0},{4:0.0}", place, g.PX, g.PY, p.X, p.Y); g.PX = p.X; g.PY = p.Y; return false; } }
            return g.Nearby() == place || (place == "computer" && g.Nearby() != null);
        }

        public static List<PointF> Path(Game g, string place)
        {
            float x = g.PX, y = g.PY; var path = Find(g, (a, b) => { g.PX = a; g.PY = b; bool ok = g.Nearby() == place; g.PX = x; g.PY = y; return ok; }); return path;
        }
        public static List<PointF> Reach(Game g) { var all = new List<PointF>(); Find(g, (a, b) => { all.Add(new PointF(a, b)); return false; }); return all; }

        static List<PointF> Find(Game g, Func<float, float, bool> goal)
        {
            const int S = 4; var from = new Dictionary<Point, Point>(); var q = new Queue<Point>(); var start = new Point(0, 0); float ox = g.PX, oy = g.PY; from[start] = start; q.Enqueue(start);
            while (q.Count > 0)
            {
                var c = q.Dequeue();
                if (goal(ox + c.X * S, oy + c.Y * S)) { var path = new List<PointF>(); while (c != start) { path.Add(new PointF(ox + c.X * S, oy + c.Y * S)); c = from[c]; } path.Add(new PointF(ox, oy)); path.Reverse(); return path; }
                foreach (var d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) }) { var n = new Point(c.X + d.X, c.Y + d.Y); if (!from.ContainsKey(n) && g.CanStand(ox + n.X * S, oy + n.Y * S)) { from[n] = c; q.Enqueue(n); } }
            }
            return null;
        }
    }
}
