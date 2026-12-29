// The rules: walking, coding, launching apps, hiring, bugs, time and money. Drawing is in Draw.cs.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    // What the player is pressing this frame.
    public class Controls
    {
        public float X, Y;                                          // held direction, -1..1
        public bool Hit, Use, Enter, Back, Up, Down, Left, Right, Mute, Phone, Map, Test;    // pressed this frame
        public bool Click, MouseMoved;
        public float MouseX = -1, MouseY = -1;
        public string Typed = "";                                   // letters typed this frame; \b is backspace
    }

    public enum Screen { Title, Naming, Play, Coding, Launch, Bills, Night }

    public class App
    {
        public string Name = "";
        public int Kind, Size, Age, Features, Model, Color = 5, Icon; // Features: one bit for each
        public float Work, Design, Users, Stars, Best;
        public AppKind Info { get { return Data.Kinds[Kind]; } }
        public bool Has(int feature) { return (Features >> feature & 1) == 1; }
        public int Count { get { int n = 0; for (int i = 0; i < 5; i++) if (Has(i)) n++; return n; } }
        float Sum(float start, Func<Feature, float> of) { if (Features == 0) return 1; for (int i = 0; i < 5; i++) if (Has(i)) start += of(Info.Features[i]); return start; }
        public float Appeal { get { return Sum(Data.BaseAppeal, f => f.Appeal); } }
        public int Needed { get { return (int)Math.Round(Data.Sizes[Size].Work * Sum(Data.BaseWork, f => f.Work)); } }
        public float Done { get { return Work / Needed; } }
        public float PayPerUser { get { return Info.PerUser * Data.Models[Model].Pay * (Kind == 0 && Model == 2 ? Data.GameExtras : 1); } }
    }

    public class Agent { public int Tier; public float Time; public AiTier Info { get { return Data.Ais[Tier]; } } }
    public class Change { public Snippet What; public bool Wrong; public int Tier; } // waiting for you to check it

    public class Staff
    {
        public int Id;
        public Person Info { get { return Data.People[Id]; } }
        public float X, Y, Walk, GoX, GoY, Think;
        public int Face = 1, Line;       // Face: 0 up, 1 down, 2 left, 3 right
        public bool Here, AtDesk, Cheered;
        public List<PointF> Path = new List<PointF>();
    }

    public class Bug { public float X, Y, VX, VY, Timer, Scared; public int Look; }
    public class Note { public float X; public bool Red, Hit; public string Text; }
    public class Spark { public float X, Y, VX, VY, Life, Gravity; public int Color; public bool OnScreen; }
    public class Pop { public string Text; public float X, Y, Age; public int Color; }

    public partial class Game
    {
        // What is saved is in State.cs
        public bool Won { get { return Goal > Data.BigGoal; } }

        // ---- Not saved ----
        public Screen Screen = Screen.Title;
        public bool Quit, Muted, MusicOff;
        public bool Out;        // walking around town
        public float PX, PY, Walk, Clock, CamX, CamY, Fade, Shake, SaveTimer, MultiplyTimer, ZapTimer, ZapFlash;
        public int Face = 1;
        public float BannerTime; public string Banner = "", BannerText = "";
        public List<Note> Notes = new List<Note>();
        public int Combo, BestCombo; public float NoteGap, HitFlash, MissFlash, LastHitGood;
        public App Launched; public float LaunchTime; public int LaunchUsers; public string[] Reviews = new string[2];
        public int BillRent, BillPay, BillCloud, BillIncome, BillBefore; public string BillText = "";
        public List<Spark> Sparks = new List<Spark>();
        public List<Pop> Pops = new List<Pop>();
        public Menu Menu;
        public Action<string> PlaySound;
        public string SavePath; // null: never save (used by the tests)
        public Random Rng;

        public Game(string savePath, int seed)
        {
            SavePath = savePath; Rng = new Random(seed);
            Reset(); LoadSound(); Open("title");
        }

        void Reset()
        {
            string name = Company; Me = new PlayerState(); Firm = new CompanyState { Name = name }; World = new WorldState(); strange.Clear();
            Cash = Data.StartCash; Day = 0; Level = 1; Launches = Investors = Unpaid = Place = Goal = Ads = DayIncome = WeekIncome = Squashed = 0; PostDay = -1; Earned = CloudBill = 0; Agents.Clear(); News = ""; Past.Clear(); Changes.Clear(); Draft = null; Log.Clear();
            Ideas = 0; IdeaDay = LunchDay = HallDay = NextHot = -1; Scooter = Out = false; Inside = null; CafeAt = -99; Found.Clear();
            Start = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));
            Hour = 9; Focus = 100; ForgetPeople(); ForgetDaily(); ForgetGrowth(); ForgetRival(); Burnt = Resting = false; Pending = PaidOut = lastCard = 0; Xp = 0; Fame = 1; CoffeeAt = -99; Owed = 0; LastKind = -1; Hot = 0;
            Owns = new int[Data.Shop.Length]; Project = null; Live.Clear(); Team.Clear(); Bugs.Clear(); Sparks.Clear(); Pops.Clear();
            SetPlace(0);
        }

        void Sound(string name) { if (PlaySound != null && !Muted) PlaySound(name); }
        float Rand(float a, float b) { return a + (float)Rng.NextDouble() * (b - a); }
        static float Clamp(float v, float a, float b) { return Math.Max(a, Math.Min(b, v)); }
        public static float Dist(float ax, float ay, float bx, float by) { float dx = ax - bx, dy = ay - by; return (float)Math.Sqrt(dx * dx + dy * dy); }

        public int Own(string id) { return Owns[Array.FindIndex(Data.Shop, i => i.Id == id)]; }
        public int Weekday { get { return Day % 5; } }
        public int Week { get { return Day / 5 + 1; } }
        public static readonly string[] DayNames = { "Mon", "Tue", "Wed", "Thu", "Fri" };
        public float TotalHours { get { return Day * 24 + Hour; } }
        public int WeeklyPay { get { int p = 0; foreach (var s in Team) p += s.Info.Pay; return p; } }
        public int AgentPay { get { int p = 0; foreach (var a in Agents) p += a.Info.Pay; return p; } }
        public int CloudAndAgents { get { return (int)CloudBill + AgentPay; } }
        public int WeeklyBills { get { return Home.Rent + WeeklyPay + CloudAndAgents; } }
        public DateTime Date { get { return Start.AddDays(Day / 5 * 7 + Weekday); } }
        public string DateText { get { return Date.ToString("ddd, MMM d", System.Globalization.CultureInfo.InvariantCulture); } }
        public float StoreFee { get { return Earned < Data.BigStoreFrom ? Data.StoreFee : Data.BigStoreFee; } }
        public float Share { get { return 1 - 0.1f * Investors; } } // your part after investors
        public float TotalUsers { get { float u = 0; foreach (var a in Live) u += a.Users; return u; } }
        public float Reach { get { return Fame * (float)Math.Pow(1 + Data.AdPower, Ads) * (Built(Growth.Lights) ? 1.15f : 1); } } // how many people hear about a new app
        public float BugDrag { get { return Math.Max(0.4f, 1 - Data.BugDrag * Bugs.Count); } }

        // Focus runs out while you code and comes back when you take a break. In the evening only sleep fills it up.
        public bool Burnt, Resting; public int PaidOut; int lastCard;
        public bool InZone { get { return Screen == Screen.Coding && Combo >= Data.ZoneAt && !Burnt; } }
        public float FocusCap { get { int late = Has(Growth.Owl) ? 22 : 19; return Hour < late ? 100 : 100 - (Hour - late) * 12; } }
        void Rest(float amount) { if (Focus < FocusCap) Focus = Math.Min(FocusCap, Focus + amount); if (Burnt && Focus >= Data.Rested) { Burnt = false; SayMe("My head is clear again"); Sound("done"); } }
        void AddFocus(float amount) { Focus = Math.Min(100, Focus + amount); Rest(0); } // coffee and food work even at night

        public float DailyIncome
        {
            get { float d = 0; foreach (var a in Live) d += IncomeOf(a); return d; }
        }

        // What reaches your bank: after the app store, your investors and the bugs.
        public float IncomeOf(App a) { return a.Users * a.PayPerUser * (1 - StoreFee) * Share * BugDrag * EarnBonus; }
        public float DailyCloud { get { float d = 0; foreach (var a in Live) d += a.Users * a.Info.Cloud; return d * (Own("server") > 0 ? 0.67f : 1); } }

        // Kinds open up as you launch more.
        public bool KindOpen(int k) { return Launches >= Data.Kinds[k].Opens; }
        public float Trend(int kind) { return (kind == Hot ? 1.5f : 1) * (kind == LastKind ? 0.8f : 1); }

        // -------------------------------------------------------------- update

        public void Update(float dt, Controls c)
        {
            Clock += dt; if (c.MouseMoved) { MouseOverX = c.MouseX; MouseOverY = c.MouseY; pointed = 3; }
            if (c.Mute && Screen != Screen.Naming) { Muted = !Muted; }
            Fade = Math.Max(0, Fade - dt * 1.6f); Shake = Math.Max(0, Shake - dt * 4); BannerTime = Math.Max(0, BannerTime - dt);
            HitFlash = Math.Max(0, HitFlash - dt * 5); MissFlash = Math.Max(0, MissFlash - dt * 3); ZapFlash = Math.Max(0, ZapFlash - dt * 4); TalkTime = Math.Max(0, TalkTime - dt); chipTime = Math.Max(0, chipTime - dt);
            for (int i = Sparks.Count - 1; i >= 0; i--)
            {
                var s = Sparks[i]; s.X += s.VX * dt; s.Y += s.VY * dt; s.VY += s.Gravity * dt;
                if ((s.Life -= dt) <= 0) Sparks.RemoveAt(i);
            }
            for (int i = Pops.Count - 1; i >= 0; i--) if ((Pops[i].Age += dt) > 1.5f) Pops.RemoveAt(i);

            if (Screen == Screen.Naming) { UpdateNaming(c); return; }
            if (Screen == Screen.Launch) { UpdateLaunch(dt, c); return; }
            if (Screen == Screen.Bills) { if (c.Use || c.Hit || c.Click) { Sound("select"); NextDay(); } return; }
            if (Screen == Screen.Night) { NightTime += dt; if (c.Use || c.Hit || c.Click) { if (NightTime < 2.4f) NightTime = 2.4f; else { Sound("select"); NextDay(); } } return; }
            if (Testing && c.Test && Screen == Screen.Play && !Placing) { PhoneOpen = MapOpen = false; Open("test"); return; }
            if (Menu != null) { UpdateMenu(c); return; }
            if (PhoneOpen) { UpdatePhone(c); return; } if (MapOpen) { UpdateMap(c); return; }
            if (Screen == Screen.Title) return; if (Placing) { UpdatePlacing(dt, c); return; }

            Tick(Out ? dt * 0.55f : dt); // time is kinder outdoors
            if (Screen != Screen.Play && Screen != Screen.Coding) return;
            if (Screen == Screen.Coding) UpdateCoding(dt, c);
            else
            {
                if (c.Back) { Open("pause"); return; } if (c.Phone || OnChip(c)) { OpenPhone(PhoneTab); return; } if (c.Map || OnMapChip(c)) { OpenMap(); return; } ShowSoon(); UpdateGuide(dt);
                MovePlayer(dt, c); Resting = true; Rest(dt * (Out && !InShop ? Data.RestOutside * (Built(Growth.Wifi) ? 1.6f : 1) : Data.RestInside) * (Has(Growth.Breath) ? 1.5f : 1) * RestBonus); CheckMarks(dt); if (Menu != null) return; CheckRival(); if (Menu != null) return;
                if (InShop) UpdateRoom(dt, c);
                else if (Out) { UpdateTown(dt); if (c.Use || c.Hit) UseTown(); }
                else if (PY > Floor.Bottom + 14) GoOut();
                else if (c.Use || c.Hit) UseNearby();
            }
            MoveCamera(dt);
        }

        // Everything that happens as time passes, whatever you're doing.
        void Tick(float dt)
        {
            float hours = dt / Growth.HourLength[Pace];
            int before = (int)Hour;
            Hour += hours;
            PassTime(hours, true);
            MoveTeam(dt); MoveBugs(dt);
            if ((int)Hour != before) PayHour();
            if ((SaveTimer += dt) > 25) Save();
            if (Hour >= Data.DayEnd) { StopCoding(); Sleep(true); }
        }

        // Work and new bugs. Also used to skip ahead when you go to bed early.
        void PassTime(float hours, bool visible)
        {
            foreach (var s in Team)
            {
                var p = s.Info;
                bool working = visible ? s.AtDesk || (p.Hunts && s.Here) : Hour >= p.Arrives && Hour < p.Leaves;
                if (!working) continue;
                float speed = BugDrag * (s.Cheered ? 1.25f : 1) * (Own("board") > 0 ? 1.15f : 1) * (Built(Growth.School) ? 1.25f : 1) * (Unpaid > 0 ? 0.6f : 1) * hours;
                if (Project != null && Project.Done < Data.PolishTo)
                {
                    AddWork(p.Code * speed);
                    Project.Design += p.Design * speed;
                    if (Rng.NextDouble() < p.BugsPerHour * hours) AddBug(s.X, s.Y + 6);
                }
                if (!visible && p.Hunts && Bugs.Count > 0 && Rng.NextDouble() < hours * 1.5f) Bugs.RemoveAt(0);
            }
            RunAgents(hours, visible);
            foreach (var a in Live)
                if (a.Users >= Data.MinUsers && Rng.NextDouble() < (0.05f + 0.035f * a.Size) * hours) { var d = DeskOf(-1); AddBug(d.X + Rand(-30, 30), d.Y + 34); }
        }

        // An hour of income and cloud costs. Returns the whole dollars you got.
        int Earn()
        {
            float day = Data.DayEnd - Data.DayStart; Owed += DailyIncome / day; CloudBill += DailyCloud / day;
            int n = (int)Owed; Owed -= n; Pending += n; WeekIncome += n; DayIncome += n;
            bool small = Earned < Data.BigStoreFrom; Earned += n;
            if (small && Earned >= Data.BigStoreFrom) ShowBanner("Your first million!", "You're a big company now, so the app store keeps 30% instead of 15%.");
            return n;
        }

        void PayHour()
        {
            int n = Earn(); if (n < 1) return;
            if (Screen == Screen.Play) Sound("coin");
            if (CardTier > lastCard) { lastCard = CardTier; ShowBanner("You got the " + CardNames[lastCard] + " card!", "The bank has noticed your company."); Sound("big"); }
        }

        // Moves the clock ahead, and pays if a new hour starts on the way.
        void SkipAhead(float hours) { int before = (int)Hour; Hour += hours; if ((int)Hour != before) PayHour(); }

        void AddWork(float w)
        {
            if (Project == null) return;
            bool ready = Project.Done >= 1; int tenth = (int)(Project.Done * 10);
            Project.Work = Math.Min(Project.Work + w, Project.Needed * Data.PolishTo);
            if ((int)(Project.Done * 10) > tenth) Print("build " + (int)(Project.Done * 10) * 10 + "%  ok", Mint);
            if (!ready && Project.Done >= 1) { ShowBanner(Project.Name + " is finished!", "Launch it at your computer, or keep going to polish it."); Sound("done"); }
        }

        // -------------------------------------------------------------- coding

        public const float HitX = 46, NotesEnd = 282, LaneX = 88, LaneY = 194;

        void StartCoding()
        {
            Close(); Screen = Screen.Coding; Shown = Project.Work * CharsPerWork; if (Log.Count == 0) Print("> run " + FileName(Project.Name) + ".app", White); Notes.Clear(); Combo = 0; NoteGap = 0.5f; HitFlash = MissFlash = 0;
            var d = DeskOf(-1); PX = d.X + 24; PY = d.Y + 38; Face = 0; Walk = 0;
        }

        void StopCoding() { if (Screen == Screen.Coding) { Screen = Screen.Play; PY += 6; Notes.Clear(); } }

        public float Multiplier { get { return 1 + Math.Min(Combo, 40) * 0.04f; } }
        public float NoteSpeed { get { return Data.NoteSpeed * (1 + Math.Min(Combo, 40) * 0.012f) * (1 - 0.2f * ease); } }
        public float GoodRange { get { return Data.GoodRange + 2 * ease; } } // coding gets a little kinder when you struggle
        static readonly string[] CodeBits = { "if", "{ }", "( )", "for", "x++", "=", "0", "1", "< >", "go", "[ ]", "==" };

        void UpdateCoding(float dt, Controls c)
        {
            if (c.Back || c.Use || Project == null) { StopCoding(); Sound("select"); Open("computer"); return; }
            Shown += (Project.Work * CharsPerWork - Shown) * Math.Min(1, dt * 9);
            foreach (var n in Notes) n.X -= NoteSpeed * dt;
            if ((NoteGap -= dt) <= 0)
            {
                bool red = Rng.NextDouble() < Data.BugNoteChance * (Has(Growth.Clean) ? 0.5f : 1) && !(Notes.Count > 0 && Notes[Notes.Count - 1].Red);
                Notes.Add(new Note { X = NotesEnd, Red = red, Text = red ? "" : CodeBits[Rng.Next(CodeBits.Length)] });
                NoteGap = (Rng.NextDouble() < 0.3 ? 0.42f : Rand(0.62f, 0.85f)) / (1 + Math.Min(Combo, 40) * 0.008f);
            }
            for (int i = Notes.Count - 1; i >= 0; i--)
                if (Notes[i].X < HitX - GoodRange - 3)
                {
                    bool red = Notes[i].Red; Notes.RemoveAt(i);
                    if (!red) Miss(Rng.NextDouble() < 0.35);
                }
            if (c.Hit || c.Click)
            {
                Note best = null;
                foreach (var n in Notes) if (best == null || Math.Abs(n.X - HitX) < Math.Abs(best.X - HitX)) best = n;
                float off = best == null ? 999 : Math.Abs(best.X - HitX);
                if (off > GoodRange + 2) Miss(false);
                else { Notes.Remove(best); if (best.Red) Miss(true); else Hit(off <= Data.PerfectRange); }
            }
            if (Project.Done >= Data.PolishTo) { StopCoding(); SayMe("It's perfect. Time to launch!"); }
        }

        void Hit(bool perfect)
        {
            ease = Math.Max(0, ease - 0.03f); Combo++; BestCombo = Math.Max(BestCombo, Combo); HitFlash = 1; LastHitGood = perfect ? 2 : 1;
            Focus = Math.Max(0, Focus - Data.FocusPerHit * (InZone ? Data.ZoneSaves : 1) * (Own("chair") > 0 ? 0.72f : 1));
            if (Focus <= 0 && !Burnt && Has(Growth.Wind) && WindDay != Day) { WindDay = Day; Focus = 40; Print("Second wind! +40 focus", Mint); Sound("done"); } else if (Focus <= 0 && !Burnt) { Burnt = true; Print("You are burnt out. Take a break.", Red); Sound("no"); } else if (Combo == Data.ZoneAt && !Burnt) { Print("In the zone!", Neon); Sound("done"); }
            float w = Data.HitWork * (perfect ? 1.4f : 1) * Multiplier * Data.ComputerPower[Own("computer")] * (1 + 0.08f * (Level - 1)) * (Burnt ? 0.4f : 1);
            AddWork(w); AddXp(perfect ? 1.4f : 1); Did(Daily.Hits, 1); Did(Daily.Streak, Combo, true);
            for (int i = 0; i < (perfect ? 9 : 5); i++) Sparks.Add(new Spark { OnScreen = true, X = LaneX + HitX, Y = LaneY, VX = Rand(-60, 60), VY = Rand(-90, -20), Gravity = 220, Life = Rand(0.2f, 0.5f), Color = perfect ? Gold : Mint });
            Sound("hit" + Math.Min(12, Combo / 2));
        }

        void Miss(bool bug)
        {
            ease = Math.Min(1, ease + 0.1f); if (Has(Growth.Net) && !netUsed && Combo >= 5) { netUsed = true; Print("Safety net! The streak goes on", Mint); } else { Combo = 0; netUsed = false; } MissFlash = 1; LastHitGood = 0; Sound("miss");
            if (!bug) return;
            Shake = 1; var d = DeskOf(-1); AddBug(d.X + 24 + Rand(-14, 14), d.Y + 46);
        }

        public float XpNeeded { get { return 70 * (float)Math.Pow(Level, 1.35); } }
        void AddXp(float x)
        {
            Xp += x;
            if (Xp < XpNeeded) return;
            Xp -= XpNeeded; Level++; Sound("done"); SayMe("Coding level " + Level + "!");
        }

        // ----------------------------------------------------------- launching

        public float ScoreOf(App a) // 0 to 1
        {
            float design = Clamp(a.Design / (a.Needed * 0.3f), 0, 1);
            float s = 0.62f * Clamp((a.Done - 0.3f) / 0.9f, 0, 1) + 0.2f * design + 0.12f * Math.Min(1, (Level - 1) / 8f) + (Own("plant") > 0 ? 0.06f : 0);
            return Clamp(s - Math.Min(0.45f, 0.035f * Bugs.Count), 0, 1);
        }

        public bool CanLaunch { get { return Project != null && Project.Done >= Data.LaunchFrom; } }

        void Launch()
        {
            var a = Launched = Project; Project = null; Close();
            var k = Data.Kinds[a.Kind];
            float score = ScoreOf(a);
            a.Stars = (float)Math.Round((1 + 4 * score) * 2) / 2;
            a.Users = a.Best = Data.Sizes[a.Size].Users * k.Users * (0.25f + 1.6f * score) * Trend(a.Kind) * Reach * a.Appeal * Data.Models[a.Model].Users; Changes.Clear();
            if (BigIdea) { int more = (int)(a.Users * (Daily.BigIdeaUsers - 1)); a.Users += more; a.Best = a.Users; BigIdea = false; Soon("Your big idea worked!", more.ToString("N0") + " more people tried " + a.Name + " on day one."); }
            LaunchUsers = (int)a.Users; LaunchTip = BestTip(a); Made |= 1 << a.Kind; if (a.Stars < 3) ease = 1;
            bool good = a.Stars >= 3;
            var from = good ? k.Good : k.Bad; int r = Rng.Next(from.Length);
            Reviews[0] = from[r];
            Reviews[1] = a.Done < 0.95f ? "It feels unfinished." : Bugs.Count >= 6 ? "So many bugs!" : a.Design > a.Needed * 0.15f ? "It looks beautiful." : good ? from[(r + 1) % from.Length] : "It's fine, I guess.";
            Fame = Clamp(Fame + (a.Stars - 2.6f) * 0.07f * (a.Size + 1), 0.7f, 3);
            Live.Add(a); LastKind = a.Kind; Launches++; if (Launches == 1) Cash += Data.FirstBonus;
            if (a.Done < 0.95f) for (int i = 0; i < 5; i++) { var d = DeskOf(-1); AddBug(d.X + Rand(-20, 60), d.Y + Rand(44, 60)); }
            Screen = Screen.Launch; LaunchTime = 0; Sound("launch");
        }

        void UpdateLaunch(float dt, Controls c)
        {
            int before = (int)(LaunchTime / 0.35f); LaunchTime += dt; int now = (int)(LaunchTime / 0.35f);
            if (now != before && now >= 2 && now - 2 < Math.Ceiling(Launched.Stars)) Sound("star" + (now - 2));
            if (LaunchTime > 2.2f && LaunchTime - dt <= 2.2f && Launched.Stars >= 4) { Sound("big"); Confetti(); }
            if ((c.Use || c.Hit || c.Click || c.Back) && LaunchTime > 0.8f)
            {
                if (LaunchTime < 3.4f) { LaunchTime = 3.4f; return; }
                Screen = Screen.Play; Sound("select"); AnswerAsks(Launched); CheckGoals(); if (Launched.Stars < 2.6f) EasyWin(); if (Launches == 1) ShowBanner("Welcome bonus: " + Money(Data.FirstBonus), "The app store says hello. From now on it pays you every morning."); Save();
            }
        }

        void Confetti()
        {
            int[] cs = { Gold, Mint, Red, Sky, Pink };
            for (int i = 0; i < 90; i++) Sparks.Add(new Spark { OnScreen = true, X = Rand(120, 360), Y = Rand(20, 60), VX = Rand(-90, 90), VY = Rand(-120, 20), Gravity = 160, Life = Rand(1, 2.4f), Color = cs[i % cs.Length] });
        }

        // ------------------------------------------------------ days and money

        void Sleep(bool fellAsleep)
        {
            // Whatever is left of the day still happens.
            while (Hour < Data.DayEnd) { int before = (int)Hour; PassTime(0.25f, false); Hour += 0.25f; if ((int)Hour != before) Earn(); }
            foreach (var s in Team) { s.Here = s.AtDesk = s.Cheered = false; s.Path.Clear(); }
            Focus = fellAsleep ? 70 : 100; Burnt = false; PaidOut = Pending; Cash += Pending; Pending = 0;
            if (Weekday == 4)
            {
                Tomorrow = Teasers(); BillBefore = Cash; BillRent = Home.Rent; BillPay = WeeklyPay; BillCloud = CloudAndAgents; CloudBill = 0; BillIncome = WeekIncome;
                Cash -= BillRent + BillPay + BillCloud; WeekIncome = 0; BillText = "";
                if (Cash < 0)
                {
                    Unpaid++;
                    BillText = "You're in debt. Your team works slower." + (Team.Count > 0 ? " If you can't pay next Friday either, " + Team[Team.Count - 1].Info.Name + " leaves." : "");
                    if (Unpaid >= 2 && Team.Count > 0) { var gone = Team[Team.Count - 1]; Team.RemoveAt(Team.Count - 1); BillText = gone.Info.Name + " hasn't been paid for two weeks and quit."; }
                    else if (Team.Count == 0) BillText = "You're in debt. Launch something soon!";
                }
                else Unpaid = 0;
                Screen = Screen.Bills; Sound(Cash < 0 ? "no" : "paid");
                return;
            }
            StartNight(fellAsleep);
        }

        void NextDay()
        {
            Day++; Hour = Data.DayStart; Fade = 1.3f; CoffeeAt = -99;
            Past.Add(DayIncome); DayIncome = 0; if (Past.Count > 14) Past.RemoveAt(0);
            foreach (var a in Live)
            {
                a.Age++;
                float bug = 1 - Math.Min(0.3f, (a.Kind == 4 ? 0.03f : 0.015f) * Bugs.Count), keep = Own("server") > 0 ? 0.3f : 0;
                float change = !a.Info.Grows ? a.Info.Keep : Clamp(1 + (a.Stars - 2.8f) * 0.07f - 0.012f * Bugs.Count, 0.8f, 1.14f);
                if (a.Model == 1) { if (a.Stars >= 4) change += (1 - Math.Min(1, change)) * 0.35f; else if (a.Stars < 3.5f) change -= 0.05f; }
                if (change < 1) change += (1 - change) * keep;
                if (a.Info.Grows && a.Users > Data.Sizes[a.Size].Users * 7 * Reach) change = Math.Min(change, 0.99f);
                a.Users *= change * bug; a.Best = Math.Max(a.Best, a.Users);
            }
            Live.RemoveAll(a => a.Users < Data.MinUsers);
            if (Bugs.Count > 0 && Bugs.Count < 6) Bugs.RemoveAt(0);
            string text = "";
            if (Weekday == 0)
            {
                var open = new List<int>(); for (int i = 0; i < Data.Kinds.Length; i++) if (KindOpen(i) && (i != Hot || Launches == 0)) open.Add(i);
                Hot = NextHot >= 0 && NextHot != Hot && KindOpen(NextHot) ? NextHot : open[Rng.Next(open.Count)]; do NextHot = Rng.Next(Data.Kinds.Length); while (NextHot == Hot || (!KindOpen(NextHot) && Launches > 0)); var k = Data.Kinds[Hot]; News = k.News[Rng.Next(k.News.Length)];
                text = News + " " + k.Name + "s are hot this week!";
            }
            else if (Weekday == 4) text = "Bills are due tonight: " + Money(WeeklyBills) + " or a bit more.";
            else if (Weekday == 2) text = Surprise();
            if (Agents.Count > 0 && Project != null) { int had = Changes.Count; RunAgents(8, false); if (text == "" && Changes.Count > had) text = "Your AI agents worked all night. Check their code!"; }
            var bed = Spot("bed"); PX = bed.X; PY = bed.Y; Face = 1; Screen = Screen.Play; Out = false; Inside = null; SnapCamera();
            ShowBanner(LongDays[Weekday] + ", " + Date.ToString("MMMM d", System.Globalization.CultureInfo.InvariantCulture), text);
            NewTasks(); NewAsk(); RivalMorning(); CheckGoals(); Save();
        }

        static readonly string[] LongDays = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };

        void ShowBanner(string title, string text) { Banner = title; BannerText = text; BannerTime = 4.5f; }

        // The next thing to work towards.
        public string GoalText(out float p) { string at; return GoalText(out p, out at); }

        // at: where you can do it now: "computer" or a place in town. null: keep going, there is nothing to do there yet
        string GoalText(out float p, out string at)
        {
            p = 0; at = null;
            if (Launches == 0)
            {
                at = "computer"; if (Project == null) return "Go to your computer and start an app";
                p = Project.Done; return p < 1 ? "Finish coding " + Project.Name : "Launch " + Project.Name + " at your computer";
            }
            if (Own("coffee") + Own("computer") == 0) { p = Cash / (float)Data.Shop[1].Cost[0]; if (p >= 1) at = "volt"; return "Buy your first gear"; }
            if (Team.Count == 0 && !Home.Big) { if (Own("desk") == 0) { p = Cash / (float)Data.Shop[2].Cost[0]; if (p >= 1) at = "volt"; return "Buy an extra desk"; } p = Cash / 1200f; if (p >= 1) at = "computer"; return "Hire your first teammate"; }
            if (!Home.Big) { p = Cash / (float)NextHome.Price; if (p >= 1) at = "tower"; return "Save $" + NextHome.Price.ToString("N0") + " to move to an " + NextHome.Name; }
            if (Team.Count < 4) { p = Team.Count / 4f; return "Hire all four people"; }
            if (Goal < Data.Goals.Length) { p = TotalUsers / Data.Goals[Goal]; return "Reach " + Data.Goals[Goal].ToString("N0") + " users"; }
            for (int i = 0; i < Growth.Projects.Length; i++) if (!Built(i)) { p = Fund[i] / (float)Growth.Projects[i].Cost; if (Cash >= 5000) at = "hall"; return "Build for the town: " + Growth.Projects[i].Name; }
            return "You made it! Keep growing " + Company;
        }

        void CheckGoals()
        {
            int before = Goal;
            while (Home.Big && Goal < Data.Goals.Length && TotalUsers >= Data.Goals[Goal]) Goal++;
            if (Goal == before) return;
            string users = Data.Goals[Goal - 1].ToString("N0"); Sound("big"); Confetti();
            if (before <= Data.BigGoal && Won) ShowBanner(Company + " is on the front page!", users + " people use your apps. The whole city knows your name.");
            else ShowBanner(users + " users!", Goal < Data.Goals.Length ? "Next stop: " + Data.Goals[Goal].ToString("N0") + "." : "From a garage to a giant. You did it.");
        }

        // ---------------------------------------------------------------- bugs

        public void AddBug(float x, float y)
        {
            if (Bugs.Count >= Data.MaxBugs) return;
            for (int i = 0; i < 30 && !Walkable(x, y, 4); i++) { var f = Floor; x = Rand(f.Left + 8, f.Right - 8); y = Rand(f.Top + 20, f.Bottom - 8); }
            Print(BugLines[Rng.Next(BugLines.Length)], Red);
            Bugs.Add(new Bug { X = x, Y = y, Look = PickBug(), Timer = 0 });
            if (!Out && (Screen == Screen.Play || Screen == Screen.Coding)) Sound("bug");
        }

        void MoveBugs(float dt)
        {
            if (Bugs.Count >= 5 && (MultiplyTimer += dt) > 45) { MultiplyTimer = 0; var b = Bugs[Rng.Next(Bugs.Count)]; AddBug(b.X, b.Y); }
            Staff hunter = Team.Find(s => s.Info.Hunts && s.Here && s.Path.Count == 0);
            for (int i = Bugs.Count - 1; i >= 0; i--)
            {
                var b = Bugs[i];
                float d = Dist(b.X, b.Y, PX, PY);
                if ((b.Timer -= dt) <= 0)
                {
                    b.Timer = Rand(0.4f, 1.6f); double a = Rng.NextDouble() * Math.PI * 2; float v = Rng.NextDouble() < 0.3 ? 0 : Data.BugSpeed * Daily.Bugs[b.Look].Speed * Rand(0.4f, 1);
                    b.VX = (float)Math.Cos(a) * v; b.VY = (float)Math.Sin(a) * v;
                }
                b.Scared = Math.Max(0, b.Scared - dt);
                if (Screen == Screen.Play && !Out && d < 30 && b.Scared <= 0 && Rng.NextDouble() < dt * 5) // runs away, but not for long
                {
                    float a = (float)Math.Atan2(b.Y - PY, b.X - PX) + Rand(-0.7f, 0.7f);
                    float v = 74 * (0.6f + 0.4f * Daily.Bugs[b.Look].Speed); b.VX = (float)Math.Cos(a) * v; b.VY = (float)Math.Sin(a) * v; b.Timer = Rand(0.25f, 0.55f); b.Scared = 1.3f;
                }
                if (Walkable(b.X + b.VX * dt, b.Y, 4)) b.X += b.VX * dt; else b.VX = -b.VX;
                if (Walkable(b.X, b.Y + b.VY * dt, 4)) b.Y += b.VY * dt; else b.VY = -b.VY;
                if (Screen == Screen.Play && !Out && d < 9) Squash(b, true);
                else if (hunter != null && Dist(b.X, b.Y, hunter.X, hunter.Y) < 9) Squash(b, false);
            }
            if (Own("zapper") > 0 && (ZapTimer += dt) > 2)
            {
                var z = Spot("zapper"); var near = Bugs.Find(b => Dist(b.X, b.Y, z.X, z.Y) < 60);
                if (near != null) { ZapTimer = 0; ZapFlash = 1; ZapX = near.X; ZapY = near.Y; Squash(near, false); Sound("zap"); }
            }
        }
        public float ZapX, ZapY;

        void Squash(Bug b, bool you)
        {
            Bugs.Remove(b); Squashed++;
                        for (int i = 0; i < 8; i++) Sparks.Add(new Spark { X = b.X, Y = b.Y, VX = Rand(-50, 50), VY = Rand(-60, 10), Gravity = 190, Life = Rand(0.2f, 0.45f), Color = Daily.Bugs[b.Look].Color });
            if (you) { Sound("squash"); AddXp(1.5f); Catch(b); } else if (Screen == Screen.Play && !Out) Sound("squash");
        }

        void Say(string text, float x, float y, int color) { Pops.Add(new Pop { Text = text, X = x, Y = y, Color = color }); }
        void SayMe(string text) { Say(text, PX, PY - 38, White); }

        // ---------------------------------------------------------------- team

        void MoveTeam(float dt)
        {
            foreach (var s in Team)
            {
                var p = s.Info; var seat = SeatOf(s);
                if (!s.Here)
                {
                    if (Hour >= p.Arrives && Hour < p.Leaves - 0.5f) { s.Here = true; var d = Spot("door"); s.X = d.X; s.Y = d.Y; s.Path = PathTo(s, seat); }
                    continue;
                }
                if (Hour >= p.Leaves && !(s.Path.Count > 0 && s.Think < 0)) { s.AtDesk = false; s.Path = PathTo(s, Spot("door")); s.Think = -1; }
                if (s.Path.Count > 0)
                {
                    s.AtDesk = false;
                    if (StepTo(s, s.Path[0].X, s.Path[0].Y, dt, Data.StaffSpeed)) s.Path.RemoveAt(0);
                    if (s.Path.Count > 0) continue;
                    if (s.Think < 0) { s.Here = false; s.Think = 0; }
                    else if (!p.Hunts) { s.AtDesk = true; s.X = seat.X; s.Y = seat.Y; s.Face = 0; }
                    continue;
                }
                s.Walk = 0;
                if (!p.Hunts) { if (Hour < p.Leaves && !s.AtDesk) s.Path = PathTo(s, seat); continue; }
                Bug best = null;
                foreach (var b in Bugs) if (best == null || Dist(b.X, b.Y, s.X, s.Y) < Dist(best.X, best.Y, s.X, s.Y)) best = b;
                if (best != null) { StepTo(s, best.X, best.Y, dt, 58); continue; }
                if ((s.Think -= dt) < 0.01f) { s.Think = Rand(2, 5); var f = Floor; s.GoX = Rand(f.Left + 40, f.Right - 40); s.GoY = Rand(f.Top + 70, f.Bottom - 16); }
                if (Dist(s.X, s.Y, s.GoX, s.GoY) > 6 && s.GoX > 0) StepTo(s, s.GoX, s.GoY, dt, 26); else s.Face = 1;
            }
        }

        bool StepTo(Staff s, float x, float y, float dt, float speed)
        {
            float dx = x - s.X, dy = y - s.Y, d = (float)Math.Sqrt(dx * dx + dy * dy), step = speed * dt;
            if (d <= step + 0.5f) { s.X = x; s.Y = y; return true; }
            float nx = s.X + dx / d * step, ny = s.Y + dy / d * step;
            if (s.Path.Count > 0 || Walkable(nx, ny, 5)) { s.X = nx; s.Y = ny; }
            else if (Walkable(nx, s.Y, 5)) s.X = nx; else if (Walkable(s.X, ny, 5)) s.Y = ny;
            s.Walk += dt; s.Face = Math.Abs(dx) > Math.Abs(dy) ? (dx < 0 ? 2 : 3) : (dy < 0 ? 0 : 1);
            return false;
        }

        public bool CanStand(float x, float y) { return InShop ? RoomFree(x, y, 6) : Out ? TownFree(x, y, 6) : Walkable(x, y, 6); }

        void MovePlayer(float dt, Controls c)
        {
            float len = Dist(c.X, c.Y, 0, 0);
            if (len < 0.01f) { Walk = 0; return; }
            float speed = !Out || InShop ? Data.WalkSpeed : Scooter ? 190 : 104, fast = Has(Growth.Fast) ? 1.3f : 1, dx = c.X / len * speed * fast * dt, dy = c.Y / len * speed * fast * dt;
            Func<float, float, bool> free = CanStand;
            Walk += dt; Face = Math.Abs(c.X) > 0.1f ? (c.X < 0 ? 2 : 3) : (c.Y < 0 ? 0 : 1);
            bool stopX = !free(PX + dx, PY), stopY; if (!stopX) PX += dx;
            stopY = !free(PX, PY + dy); if (!stopY) PY += dy;
            // Slide around a corner instead of getting caught on it.
            float slide = speed * 0.6f * dt;
            if (stopY && Math.Abs(c.X) < 0.1f) PX += Slide(k => free(PX + k, PY + dy) && free(PX + Math.Sign(k), PY), slide);
            if (stopX && Math.Abs(c.Y) < 0.1f) PY += Slide(k => free(PX + dx, PY + k) && free(PX, PY + Math.Sign(k)), slide);
        }

        static float Slide(Func<float, bool> free, float step) { for (int k = 1; k <= 6; k++) foreach (int side in new[] { -1, 1 }) if (free(k * side)) return side * step; return 0; }

        public const int ViewW = 480, ViewH = 270;
        void CameraTarget(out float x, out float y)
        {
            if (Placing) { x = Clamp(HandX - ViewW / 2, 0, MapW - ViewW); y = Clamp(HandY - 30 - ViewH / 2, 0, MapH - ViewH); return; }
            if (InShop) { x = y = 0; return; } // a room fits on the screen
            if (Out) { x = Clamp(PX - ViewW / 2, 0, TownW - ViewW); y = Clamp(PY - 40 - ViewH / 2, 0, TownH - ViewH); return; }
            x = Clamp(PX - ViewW / 2, 0, MapW - ViewW); y = Clamp(PY - 30 - ViewH / 2 + (Screen == Screen.Coding ? 50 : 0), 0, MapH - ViewH);
            if (Screen == Screen.Title || Screen == Screen.Naming) { x = (MapW - ViewW) / 2; y = 0; }
        }
        void MoveCamera(float dt) { float x, y; CameraTarget(out x, out y); float k = Math.Min(1, dt * 6); CamX += (x - CamX) * k; CamY += (y - CamY) * k; }
        public void SnapCamera() { CameraTarget(out CamX, out CamY); }
    }
}
