// Menus, naming things, and saving. Most menus are windows on your computer; Computer.cs draws them.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace GarageToGiant
{
    public class Option { public string Label, Right = "", Info = "", Short = "", Icon = ""; public int Tick = -1, Color; public bool Enabled = true; public Action Do; } // Tick: 0 empty box, 1 ticked
    public class Menu { public string Id, Title, Text = "", From; public List<Option> Options = new List<Option>(); public int Selected, Scroll; }

    public partial class Game
    {
        bool namingApp; string typing = "";
        static string Money(double n) { return (n < 0 ? "-$" : "$") + Math.Abs(Math.Round(n)).ToString("N0", CultureInfo.InvariantCulture); }
        static string Big(double n) { return n >= 1e6 ? (n / 1e6).ToString("0.0", CultureInfo.InvariantCulture) + "M" : n >= 10000 ? (n / 1000).ToString("0", CultureInfo.InvariantCulture) + "K" : ((int)n).ToString("N0", CultureInfo.InvariantCulture); }

        Option Add(string label, string right, string info, bool enabled, Action action) { var o = new Option { Label = label, Right = right, Info = info, Enabled = enabled, Do = action }; Menu.Options.Add(o); return o; }
        void AddIcon(string icon, string shortName, string label, string right, string info, bool enabled, Action action) { var o = Add(label, right, info, enabled, action); o.Icon = icon; o.Short = shortName; }
        void AddBack(string to) { if (Store && to == "computer") Add("Leave", "", "", true, Close); else Add("Back", "", "", true, () => Open(to)); }

        // The menus that are windows on your computer.
        static readonly string[] Windows = { "computer", "kind", "size", "features", "model", "look", "name", "launch", "agents", "rent", "review", "shop", "hire", "contacts", "apps", "money", "news", "move" };
        static readonly string[] WithPhone = { "kind", "size", "features", "model", "look", "name", "launch", "apps" };
        public static readonly string[] PlanSteps = { "kind", "size", "features", "model", "look", "name" };
        public bool OnComputer { get { return Menu != null && !Store && Array.IndexOf(Windows, Menu.Id) >= 0; } }
        public bool Store; // shopping in the town shop, not on your computer

        public void Open(string id)
        {
            bool same = Menu != null && Menu.Id == id;
            var m = new Menu { Id = id, Selected = same ? Menu.Selected : 0, Scroll = same ? Menu.Scroll : 0 }; Menu = m;
            if (id == "computer") Store = false;
            switch (id)
            {
                case "title":
                    if (HasSave()) Add("Continue", "", "", true, () => { if (Load()) StartPlaying(); else { Reset(); Open("title"); } });
                    Add("New game", "", "", true, () => { if (HasSave()) Open("newgame"); else StartNaming(); });
                    Add("Quit", "", "", true, () => Quit = true);
                    break;
                case "newgame":
                    m.Title = "Start again?"; m.Text = "This replaces the company you have saved."; m.From = "title";
                    Add("Keep my company", "", "", true, () => Open("title"));
                    Add("Start a new company", "", "", true, StartNaming);
                    break;
                case "pause":
                    m.Title = "Paused"; m.Text = "WASD: move    E: use    Space: code in time\nQ: phone    M: map    N: sound    F11: full screen";
                    Add("Continue", "", "", true, Close);
                    Add("Sound", Muted ? "Off" : "On", "", true, () => { Muted = !Muted; Open("pause"); });
                    Add("Music", MusicOff ? "Off" : "On", "", true, () => { MusicOff = !MusicOff; Open("pause"); });
                    Add("Days", Growth.PaceNames[Pace], "How fast the clock runs. A calm day is half as long again.", true, () => { Pace = (Pace + 1) % 3; Open("pause"); });
                    Add("Screen", HudFull ? "Everything" : "Clean", "Clean shows things when they matter. Everything keeps them on screen.", true, () => { HudFull = !HudFull; Open("pause"); });
                    Add("Save and quit", "", "", true, () => { Save(); Quit = true; });
                    break;
                case "bed":
                    m.Title = "Your couch";
                    m.Text = Weekday == 4 ? "Bills are due tonight: about " + Money(WeeklyBills + DailyCloud * 0.3f) + ". You have " + Money(Cash) + "." : "Sleep until 8 in the morning. The game is saved.";
                    Add("Go to sleep", "", "", true, () => { Close(); Sleep(false); }); Add("Not yet", "", "", true, Close);
                    break;
                case "computer": ComputerMenu(m); break;

                // ---- Planning a new app, one step at a time
                case "kind":
                    m.Title = "New app: the idea"; m.From = "computer"; if (Draft == null) Draft = new App { Color = Rng.Next(8), Icon = Rng.Next(8) };
                    for (int i = 0; i < Data.Kinds.Length; i++)
                    {
                        int k = i; var d = Data.Kinds[i]; bool open = KindOpen(i);
                        Add(d.Name, !open ? "Launch " + (d.Opens - Launches) + " more" : i == Hot ? "Hot this week!" : i == LastKind ? "Same as last time" : "", open ? d.Info + (i == Hot ? " Hot: 50% more users." : i == LastKind ? " 20% fewer users." : "") : "Launch more apps to open this.", open, () => { if (Draft.Kind != k) Draft.Features = 0; Draft.Kind = k; Draft.Name = MakeName(); Open("size"); });
                    }
                    AddBack("computer");
                    break;
                case "size":
                    m.Title = "New app: how big?"; m.From = "kind";
                    for (int i = 0; i < 3; i++) { int z = i; var d = Data.Sizes[i]; bool open = i < 2 || Place > 0; Add(d.Name, open ? Data.Slots(i) + " features" : "Needs an office", d.Info, open, () => { Draft.Size = z; while (Draft.Count > Data.Slots(z)) Draft.Features &= Draft.Features - 1; Open("features"); }); }
                    AddBack("kind");
                    break;
                case "features":
                    int slots = Data.Slots(Draft.Size); m.Title = "New app: features"; m.Text = "Pick up to " + slots + ". You have " + Draft.Count + ". More users also means more work."; m.From = "size";
                    for (int i = 0; i < 5; i++)
                    {
                        int k = i; var f = Draft.Info.Features[i]; bool on = Draft.Has(i);
                        Add(f.Name, "+" + (int)Math.Round(f.Appeal * 100) + "% users", (int)Math.Round(f.Work * 100) + "% more work.", on || Draft.Count < slots, () => { Draft.Features ^= 1 << k; Open("features"); }).Tick = on ? 1 : 0;
                    }
                    Add("Next", Draft.Count == 0 ? "Pick at least one" : (int)Math.Round(Draft.Needed / Data.HitWork / 1.3f / Data.ComputerPower[Own("computer")]) + " good hits to build", "", Draft.Count > 0, () => Open("model"));
                    AddBack("size");
                    break;
                case "model":
                    m.Title = "New app: how it earns"; m.From = "features";
                    for (int i = 0; i < 3; i++) { int k = i; var d = Data.Models[i]; Add(d.Name, "", d.Info, true, () => { Draft.Model = k; Open("look"); }); }
                    AddBack("features");
                    break;
                case "look":
                    m.Title = "New app: the look"; m.From = "model";
                    Add("Colour", Data.ColorNames[Draft.Color], "Press E to change it.", true, () => { Draft.Color = (Draft.Color + 1) % 8; Open("look"); });
                    Add("Icon", Data.IconNames[Draft.Icon], "Press E to change it.", true, () => { Draft.Icon = (Draft.Icon + 1) % 8; Open("look"); });
                    Add("Next", "", "", true, () => Open("name")); AddBack("model");
                    break;
                case "name":
                    m.Title = "New app: the name"; m.Text = "\"" + Draft.Name + "\", a " + Data.Sizes[Draft.Size].Name.ToLower() + " " + Draft.Info.Name.Replace("Game", "game").Replace("Food", "food").Replace("Chat", "chat").Replace("Money", "money").Replace("Video", "video") + "." + (Ideas > 0 ? " Your " + Ideas + (Ideas == 1 ? " idea" : " ideas") + " from town will make it look better." : ""); m.From = "look";
                    Add("Start building!", "", "", true, () => { Project = Draft; Draft = null; if (Has(Growth.HeadStart)) Project.Work = Project.Needed * 0.1f; Project.Design = Project.Needed * 0.03f * Math.Min(10, Ideas); Ideas = 0; Log.Clear(); Sound("done"); StartCoding(); });
                    Add("Think of another name", "", "", true, () => { Draft.Name = MakeName(); Open("name"); });
                    Add("Type my own name", "", "", true, () => { Close(); namingApp = true; typing = ""; Screen = Screen.Naming; });
                    AddBack("look");
                    break;

                case "launch":
                    m.Title = "Send " + Project.Name + " to the store?"; m.From = "computer";
                    m.Text = Project.Done < 0.95f ? "It's only " + (int)(Project.Done * 100) + "% done. People will notice, and more bugs will get out." : Bugs.Count >= 4 ? "There are " + Bugs.Count + " bugs in the room. Each one costs you stars." : Project.Done < 1.1f ? "It's finished. A little more testing would earn better reviews." : "It's tested and ready.";
                    Add("Launch it!", "About " + StarText(1 + 4 * ScoreOf(Project)), "", true, Launch); Add("Not yet", "", "", true, () => Open("computer"));
                    break;
                case "agents": AgentsMenu(m); break;
                case "rent":
                    m.Title = "Rent an AI agent"; m.From = "agents"; m.Text = "They write code while you do other things. You pay by the week, and the first week is due now.";
                    for (int i = 0; i < Data.Ais.Length; i++) { int k = i; var a = Data.Ais[i]; Add(a.Name + ", " + a.Tag.ToLower(), Money(a.Pay) + " a week", a.Info, Cash >= a.Pay && Agents.Count < AgentRoom, () => { Cash -= a.Pay; Agents.Add(new Agent { Tier = k }); Print(a.Name + " is online", Mint); Sound("done"); Save(); Open("agents"); }).Color = a.Color; }
                    AddBack("agents");
                    break;
                case "review":
                    m.Title = "Check the code"; m.From = "agents";
                    if (Changes.Count == 0) { m.Text = "Nothing left to check."; AddBack("agents"); break; }
                    Add("Use it", "", "", true, () => Review(true)); Add("Throw it away", "", "", true, () => Review(false)); AddBack("agents");
                    break;
                case "shop":
                    m.Title = Store ? "Volt, the computer shop: 10% off" : "Online shop"; m.From = Store ? null : "computer";
                    foreach (var it in Data.Shop) AddItem(it);
                    if (Place > 0 && Ads < Data.MaxAds && !Store) { int ad = Data.AdCost(Ads); Add("Ad campaign " + (Ads + 1), Money(ad), "Every app you launch from now on gets 15% more users.", Cash >= ad, () => { Cash -= ad; Ads++; Sound("buy"); Save(); Open("shop"); }); }
                    if (Store) Add("E-scooter", Scooter ? "Owned" : Money(Data.ScooterCost), "Gets you around town almost twice as fast.", !Scooter && Cash >= Data.ScooterCost, () => { Cash -= Data.ScooterCost; Scooter = true; Sound("buy"); Save(); Open("shop"); });
                    AddChat();
                    AddBack("computer");
                    break;
                case "hire": HireMenu(m); break;
                case "contacts": ContactsMenu(m); break;
                case "apps":
                    m.Title = "Your apps"; m.From = "computer";
                    if (Live.Count == 0) m.Text = "Nothing is live right now.";
                    foreach (var a in Live) Add(a.Name, Big(a.Users) + " users", StarText(a.Stars) + ". " + Data.Models[a.Model].Name + ". You get " + Money(IncomeOf(a)) + " a day, and the cloud costs " + Money(a.Users * a.Info.Cloud) + ".", true, null);
                    AddBack("computer");
                    break;
                case "money":
                    m.Title = "Money"; m.From = "computer";
                    m.Text = "You get " + Money(DailyIncome) + " a day. The app store keeps " + (int)Math.Round(StoreFee * 100) + "%" + (Bugs.Count > 0 ? ", and " + Bugs.Count + " bugs slow you down" : "") + ".\nFriday's bills so far: " + Money(WeeklyBills) + ".";
                    int offer = Data.Investor[Place];
                    int now = (int)(Pending * (1 - Data.CashOutFee)); Add("Cash out now", now < 1 ? "Nothing yet" : "+" + Money(now), "The app store pays you every morning. Getting it now costs 5%.", now >= 1, () => { Cash += now; Pending = 0; Sound("paid"); Save(); Open("money"); });
                    if (Investors < 3) Add("Take an investor's money", "+" + Money(offer), "They keep 10% of everything you earn, forever.", true, () => { Investors++; Cash += offer; Sound("paid"); Save(); Open("money"); });
                    else Add("No more investors", "", "They already own 30% of your company.", false, null);
                    AddChat();
                    AddBack("computer");
                    break;
                case "news":
                    m.Title = "News"; m.From = "computer"; m.Text = (News == "" ? "A quiet day. Nothing new." : News) + (RivalUsers > 0 ? "\n" + Rival + " has " + Big(RivalUsers) + " users. You have " + Big(TotalUsers) + "." : "") + "\nHot this week: " + Data.Kinds[Hot].Name.ToLower().Replace("ai ", "AI ") + "s.";
                    Add("Post a video about " + (Live.Count > 0 ? Live[Live.Count - 1].Name : "your app"), Live.Count == 0 ? "Launch something first" : PostDay == Day ? "Again tomorrow" : "Half an hour", "It might go viral. Clean the room first, or people will film the bugs.", CanPost, PostVideo);
                    AddBack("computer");
                    break;
                case "move":
                    m.Title = "A real office"; m.Text = "Big windows, room for four people, and big apps. Rent is " + Money(Data.Rent[1]) + " a week. All your things come with you."; m.From = "computer";
                    Add("Move in!", Money(Data.OfficeCost), "", Cash >= Data.OfficeCost, () =>
                    {
                        Cash -= Data.OfficeCost; Close(); SetPlace(1); Fade = 1.5f; Sound("big"); Confetti(); ShowBanner("Welcome to " + Company + " HQ!", "You can hire four people now, and make big apps."); Save();
                    });
                    if (Store) Add("Not yet", "", "", true, Close); else Add("Not yet", "", "", true, () => Open("computer"));
                    break;
                default: TownMenu(m); break;
            }
            if (Store && m.From == "computer") m.From = null;
            m.Selected = Math.Max(0, Math.Min(m.Selected, m.Options.Count - 1)); KeepVisible();
        }

        static string StarText(float s) { s = (float)Math.Round(s * 2) / 2; return s.ToString("0.#", CultureInfo.InvariantCulture) + (s == 1 ? " star" : " stars"); }

        void ComputerMenu(Menu m)
        {
            m.Title = Company + (Place == 0 ? ", garage" : " HQ");
            if (Project != null)
            {
                bool full = Project.Done >= Data.PolishTo;
                AddIcon("code", "Studio", Project.Done >= 1 ? "Polish " + Project.Name : "Code " + Project.Name, (int)(Project.Done * 100) + "%", full ? "It can't get any better. Launch it!" : "Press Space when a block reaches the line. Let the red ones pass.", !full, StartCoding);
            }
            else AddIcon("code", "Studio", "Start a new app", "", Data.Kinds[Hot].Name + "s are hot this week.", true, () => { Draft = null; Open("kind"); });
            AddIcon("rocket", "Launch", "Launch", Project == null ? "Nothing to launch" : CanLaunch ? "About " + StarText(1 + 4 * ScoreOf(Project)) : "From 60%", "You can launch early, but it costs you stars.", CanLaunch, () => Open("launch"));
            AddIcon("robot", "AI agents", "AI agents", Changes.Count > 0 ? Changes.Count + " to check" : Agents.Count + " running", "They write code all day and night. Somebody should check it.", true, () => Open(Changes.Count > 0 ? "review" : "agents"));
            AddIcon("chart", "My apps", "Your apps", Live.Count + " live", "See what each one earns.", true, () => Open("apps"));
            AddIcon("news", "News", "News", PostDay == Day || Live.Count == 0 ? "" : "Post a video", "What the world wants, and a chance to go viral.", true, () => Open("news"));
            AddIcon("bag", "Shop", "Shop", "", "Better gear for you and the room.", true, () => Open("shop"));
            AddIcon("people", "People", "Hire people, see your contacts", Team.Count + " of " + Data.DeskSpace[Place], "They work on your app while you do other things.", true, () => Open("hire"));
            AddIcon("coin", "Money", "Money", Money(DailyIncome) + " a day", "Bills and investors.", true, () => Open("money"));
            if (Place == 0) AddIcon("office", "Office", "Move to an office", Money(Data.OfficeCost), "The next big step.", true, () => Open("move"));
            AddIcon("power", "Get up", "Get up", "", "Back to the room.", true, Close);
        }

        void AgentsMenu(Menu m)
        {
            m.Title = "AI agents"; m.From = "computer"; ReviewText = "";
            m.Text = Agents.Count == 0 ? "An AI agent writes code day and night. Your computer can run " + AgentRoom + "." : "Running " + Agents.Count + " of " + AgentRoom + (AgentRoom < Data.MaxAgents ? ". A better computer can run more." : ".") + (Project == null ? " They have nothing to build." : "");
            Add("Check their code", Changes.Count == 0 ? "Nothing to check" : Changes.Count + " waiting", "Read each piece. Does it do what the title says?", Changes.Count > 0, () => Open("review"));
            Add("Rent an agent", Agents.Count >= AgentRoom ? "No room" : "", "Three kinds, from cheap to safe.", Agents.Count < AgentRoom, () => Open("rent"));
            for (int i = 0; i < Agents.Count; i++) { var a = Agents[i]; Add("Stop " + a.Info.Name, Money(a.Info.Pay) + " a week", a.Info.Info, true, () => { Agents.Remove(a); Sound("no"); Save(); Open("agents"); }).Color = a.Info.Color; }
            AddBack("computer");
        }

        int ItemMax(Item it) { return it.Id == "desk" ? Data.DeskSpace[Place] : it.Max; }
        string ItemName(Item it) { return it.Id == "computer" ? Data.ComputerNames[Math.Min(Own(it.Id) + 1, 3)] : it.Name; }
        int VoltPrice(Item it) { return it.Cost[Own(it.Id)] * 9 / 10; }

        void AddItem(Item it)
        {
            int have = Own(it.Id), max = ItemMax(it); string name = ItemName(it);
            if (have >= max) { Add(name, it.Id == "desk" && Place == 0 ? "Garage is full" : "Owned", it.Info, false, null); return; }
            int cost = Store ? VoltPrice(it) : it.Cost[have];
            Add(name, Money(cost), it.Info, Cash >= cost, () => { Cash -= cost; Owns[Array.IndexOf(Data.Shop, it)]++; UpdateSolids(); if (!Out) FreePlayer(); Sound("buy"); Save(); Open("shop"); });
        }

        // If something new lands where you're standing, step out of it.
        void FreePlayer() { for (int i = 0; i < 60 && !Walkable(PX, PY, 6); i++) PY += 1; }

        void HireMenu(Menu m)
        {
            m.Title = "Job board"; m.From = "computer";
            m.Text = Team.Count >= Data.DeskSpace[Place] ? (Place == 0 ? "The garage is full. An office has room for four." : "Your team is complete.") : Own("desk") <= Team.Count ? "You need another desk before you can hire." : "Pay is due every Friday. The first week is due now.";
            for (int i = 0; i < Data.People.Length; i++)
            {
                int id = i; var p = Data.People[i]; bool have = Team.Exists(s => s.Id == id), ok = !have && Own("desk") > Team.Count && Team.Count < Data.DeskSpace[Place] && Cash >= p.Pay;
                Add(p.Name + ", " + p.Job.ToLower(), have ? "On your team" : Money(p.Pay) + " a week", p.Info, ok, () => { Cash -= p.Pay; Team.Add(new Staff { Id = id }); Sound("done"); Save(); Open("hire"); ShowBanner(p.Name + " joined the team!", p.Arrives > 9 ? "Just don't expect anyone before 11." : "Say hello each day to cheer them up."); });
            }
            Add("Town contacts", FriendCount + (FriendCount == 1 ? " friend" : " friends"), "Everybody you have met in town.", true, () => Open("contacts"));
            foreach (var s in Team) { var who = s; Add("Let " + s.Info.Name + " go", "", "They leave today. You stop paying them.", true, () => { Team.Remove(who); foreach (var t in Team) { t.AtDesk = false; if (t.Here) t.Path = PathTo(t, SeatOf(t)); } Sound("no"); Save(); Open("hire"); }); }
            AddBack("computer");
        }

        string MakeName() { var k = Draft.Info; string n; do n = k.First[Rng.Next(k.First.Length)] + " " + k.Second[Rng.Next(k.Second.Length)]; while (n == Draft.Name || Live.Exists(a => a.Name == n)); return n; }

        public void Close() { Menu = null; Store = false; }

        // ------------------------------------------------------- menu controls

        public const int Rows = 9, RowH = 15, MenuW = 268, IconCols = 5;
        public bool Icons { get { return Menu.Id == "computer"; } }
        public int Visible { get { return Icons ? Menu.Options.Count : Math.Min(Rows, Menu.Options.Count); } }
        public int FootLines { get { return Menu.Options.Exists(o => o.Info != "") ? 2 : 0; } }
        public List<string> TextLines() { return Menu.Text == "" ? new List<string>() : Pix.Wrap(Menu.Text, MenuW - 28); }
        public int MenuTop { get { return Menu.Id == "review" && Changes.Count > 0 ? 126 : 27 + (Menu.Id == "money" && OnComputer ? 62 : 0) + (Menu.Text == "" ? 0 : TextLines().Count * Pix.LineHeight + 5); } }

        public Rectangle MenuRect()
        {
            if (Menu.Id == "title") return new Rectangle((ViewW - 130) / 2, 166, 130, Menu.Options.Count * 20);
            int h = MenuTop + Visible * RowH + 9 + (FootLines > 0 ? FootLines * Pix.LineHeight + 7 : 0), x = (ViewW - MenuW) / 2;
            if (OnComputer) return new Rectangle(Array.IndexOf(WithPhone, Menu.Id) >= 0 || Menu.Id == "hire" || Menu.Id == "contacts" ? 46 : x, 16 + (232 - h) / 2, MenuW, h);
            return new Rectangle(x, (ViewH - h) / 2, MenuW, h);
        }

        public Rectangle RowRect(int i) // counted from the first visible row
        {
            if (Icons) return new Rectangle(54 + i % IconCols * 76, 84 + i / IconCols * 58, 68, 54);
            var r = MenuRect();
            return Menu.Id == "title" ? new Rectangle(r.X, r.Y + i * 20, r.Width, 18) : new Rectangle(r.X + 9, r.Y + MenuTop + i * RowH, r.Width - 18, RowH - 1);
        }

        void KeepVisible()
        {
            if (Icons) { Menu.Scroll = 0; return; }
            Menu.Scroll = Math.Max(0, Math.Min(Menu.Scroll, Menu.Options.Count - Rows));
            if (Menu.Selected < Menu.Scroll) Menu.Scroll = Menu.Selected;
            if (Menu.Selected >= Menu.Scroll + Rows) Menu.Scroll = Menu.Selected - Rows + 1;
        }

        void UpdateMenu(Controls c)
        {
            if (c.Back) { if (Menu.Id == "title" || Menu.Id == "rival") return; Sound("select"); if (Menu.From != null) Open(Menu.From); else Close(); return; }
            int n = Menu.Options.Count, was = Menu.Selected;
            if (Icons)
            {
                if (c.Left) Menu.Selected = (was + n - 1) % n; if (c.Right) Menu.Selected = (was + 1) % n;
                if (c.Up || c.Down) { int to = was + (c.Down ? IconCols : -IconCols); Menu.Selected = to < 0 || to >= n ? (c.Down && was < IconCols ? n - 1 : was) : to; }
                if (Menu.Selected != was) Sound("move");
            }
            else if (c.Up || c.Down) { Menu.Selected = (was + (c.Up ? n - 1 : 1)) % n; Sound("move"); KeepVisible(); }
            bool chosen = c.Use || c.Hit;
            if (c.MouseMoved || c.Click)
                for (int i = 0; i < Visible; i++) if (RowRect(i).Contains((int)c.MouseX, (int)c.MouseY)) { Menu.Selected = i + Menu.Scroll; chosen |= c.Click; }
            if (!chosen) return;
            var o = Menu.Options[Menu.Selected];
            if (o.Enabled && o.Do != null) { Sound("select"); o.Do(); } else Sound("no");
        }

        // -------------------------------------------------------------- naming

        void StartNaming() { Reset(); Close(); Screen = Screen.Naming; namingApp = false; typing = Company = ""; }

        void UpdateNaming(Controls c)
        {
            foreach (char ch in c.Typed)
            {
                if (ch == '\b') { if (typing.Length > 0) { typing = typing.Substring(0, typing.Length - 1); Sound("move"); } }
                else if (ch >= ' ' && Pix.CanWrite(ch) && typing.Length < 14 && !(ch == ' ' && typing == "")) { typing += ch; Sound("move"); }
            }
            if (!namingApp) Company = typing;
            if (c.Back) { if (namingApp) { Screen = Screen.Play; Open("name"); } else { Screen = Screen.Title; Company = ""; Open("title"); } return; }
            if (!c.Enter) return;
            string name = typing.Trim();
            if (namingApp) { if (name != "") Draft.Name = name; Screen = Screen.Play; Open("name"); Sound("select"); return; }
            Company = name == "" ? "Pixel Garage" : name;
            Sound("launch"); StartPlaying();
        }

        void StartPlaying()
        {
            Close(); Screen = Screen.Play; Fade = 1.2f; UpdateSolids(); FreePlayer(); SnapCamera(); Save();
            if (Day > 0 || Launches > 0) ShowBanner("Welcome back!", WelcomeBack()); else ShowBanner(Company, "Day one. One old laptop, " + Money(Cash) + " and a garage.");
        }

        // -------------------------------------------------------------- saving

        public bool HasSave() { return SavePath != null && File.Exists(SavePath); }
        static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        static float PF(string s) { return float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture); }
        static int PI(string s) { return int.Parse(s, CultureInfo.InvariantCulture); }
        static string List(IEnumerable<int> l) { return string.Join(" ", l.Select(n => n.ToString(CultureInfo.InvariantCulture)).ToArray()); }
        static int[] List(string s) { return Array.ConvertAll(s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), PI); }
        static string Pack(App a) { return a == null ? "" : a.Name + "|" + string.Join("|", new[] { a.Kind, a.Size, a.Age }.Select(n => n.ToString()).ToArray()) + "|" + string.Join("|", new[] { a.Work, a.Design, a.Users, a.Stars, a.Best, a.Features, a.Model, a.Color, a.Icon }.Select(F).ToArray()); }
        static App Unpack(string s)
        {
            var v = s.Split('|'); var a = new App { Name = v[0], Kind = PI(v[1]), Size = PI(v[2]), Age = PI(v[3]), Work = PF(v[4]), Design = PF(v[5]), Users = PF(v[6]), Stars = PF(v[7]), Best = PF(v[8]) };
            if (v.Length > 9) { a.Features = PI(v[9]); a.Model = PI(v[10]); a.Color = PI(v[11]); a.Icon = PI(v[12]); }
            if (a.Kind < 0 || a.Kind >= Data.Kinds.Length || a.Size < 0 || a.Size > 2 || a.Model < 0 || a.Model > 2 || a.Color < 0 || a.Color > 7 || a.Icon < 0 || a.Icon > 7 || a.Features < 0 || a.Features > 31) throw new FormatException();
            return a;
        }

        public void Save()
        {
            SaveTimer = 0;
            if (SavePath == null || Screen == Screen.Title || (Screen == Screen.Naming && !namingApp) ) return;
            if (Screen == Screen.Bills || Screen == Screen.Night) { NextDay(); return; } // the day is over, so start the next one before saving
            var sb = new StringBuilder(); Action<string, string> put = (k, v) => sb.AppendLine(k + "=" + v);
            put("version", "2"); put("company", Company);
            put("numbers", List(new[] { Cash, Day, Level, Launches, Investors, Unpaid, Hot, Place, LastKind, WeekIncome, Squashed, Goal, Bugs.Count, Ads, PostDay, DayIncome, Changes.Count, Ideas, IdeaDay, Scooter ? 1 : 0, LunchDay, HallDay, NextHot, Pending }));
            put("floats", string.Join(" ", Array.ConvertAll(new[] { Hour, Focus, Xp, Fame, CoffeeAt, Owed, Earned, CloudBill, CafeAt }, F)));
            put("owns", List(Owns)); put("team", List(Team.Select(s => s.Id))); put("agents", List(Agents.Select(a => a.Tier))); put("past", List(Past)); put("found", List(Found)); put("friends", List(Friends)); put("talked", List(TalkDay));
            put("tasks", List(Tasks.Concat(TaskAt))); put("caught", List(Caught)); put("extra", List(new[] { BigIdea ? 1 : 0, AsksDone, todayBugs })); put("asks", string.Join(" ", Asks.Select(a => a.Who + " " + (int)(a.Stars * 10))));
            put("growth", List(new[] { Perks, Marks, Made, Page, Pace, SwapDay, WindDay, MarketDay, RivalDay, RivalSeen, Overtaken ? 1 : 0, (int)RivalUsers })); put("screen", HudFull ? "1" : "0"); put("sound", (Muted ? "1" : "0") + " " + (MusicOff ? "1" : "0")); put("rivalasks", askRival ? "1" : "0"); put("fund", List(Fund));
            put("start", Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)); put("news", News);
            put("project", Pack(Project)); foreach (var a in Live) put("live" + Live.IndexOf(a), Pack(a));
            try
            {
                // Write to a second file first, so a crash can't leave half a save behind.
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath)); string temp = SavePath + ".new"; File.WriteAllText(temp, sb.ToString());
                if (File.Exists(SavePath)) File.Replace(temp, SavePath, SavePath + ".old"); else File.Move(temp, SavePath);
            }
            catch (IOException) { SayMe("Couldn't save the game"); }
            catch (UnauthorizedAccessException) { SayMe("Couldn't save the game"); }
        }

        public bool Load() { return TryLoad(SavePath) || TryLoad(SavePath + ".old"); }

        // Read as soon as the game starts, so the title screen is quiet too.
        void LoadSound()
        {
            if (SavePath == null) return;
            foreach (string path in new[] { SavePath, SavePath + ".old" })
                try
                {
                    if (!File.Exists(path)) continue;
                    foreach (string l in File.ReadAllLines(path)) if (l.StartsWith("sound=")) { Muted = l.StartsWith("sound=1"); MusicOff = l.EndsWith(" 1"); return; }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
        }

        // Saves from before the phone simply start with new tasks.
        void LoadDaily(Dictionary<string, string> d)
        {
            foreach (var a in Live) Made |= 1 << a.Kind;
            HudFull = d.ContainsKey("screen") && d["screen"] == "1";
            if (d.ContainsKey("growth"))
            {
                var g = List(d["growth"]); var u = List(d["fund"]); Perks = g[0] & 1023; Marks = g[1] & 1023; Made |= g[2] & 63; Page = Math.Max(0, Math.Min(Growth.Notes.Length + 1, g[3])); Pace = g[4] < 0 || g[4] > 2 ? 0 : g[4]; SwapDay = g[5]; WindDay = g[6]; MarketDay = g[7]; RivalDay = g[8]; RivalSeen = Math.Max(0, g[9]); Overtaken = g[10] == 1; RivalUsers = Math.Max(0, g[11]);
                for (int i = 0; i < Math.Min(u.Length, Fund.Length); i++) Fund[i] = Math.Max(0, Math.Min(Growth.Projects[i].Cost, u[i])); askPick = Picks > 0;
            }
            if (d.ContainsKey("rivalasks") && d["rivalasks"] == "1" && Place > 0 && Live.Count > 0) { PickRival(); askRival = true; }
            if (!d.ContainsKey("tasks")) { if (Launches > 0) NewTasks(); return; }
            var t = List(d["tasks"]); var c = List(d["caught"]); var e = List(d["extra"]); var q = List(d["asks"]);
            for (int i = 0; i < 3; i++) if (t[i] >= 0 && t[i] < Daily.Tasks.Length) { Tasks[i] = t[i]; TaskAt[i] = Math.Max(0, t[i + 3]); } for (int i = 0; i < Math.Min(c.Length, Caught.Length); i++) Caught[i] = Math.Max(0, c[i]);
            BigIdea = e[0] == 1; AsksDone = e[1]; todayBugs = e[2]; for (int i = 0; i + 1 < q.Length; i += 2) if (q[i] >= 0 && q[i] < 10) Asks.Add(new Ask { Who = q[i], Stars = q[i + 1] / 10f });
        }

        bool TryLoad(string path)
        {
            try
            {
                var d = new Dictionary<string, string>(); var live = new List<App>();
                foreach (var l in File.ReadAllLines(path)) { int i = l.IndexOf('='); if (i <= 0) continue; if (l.StartsWith("live")) live.Add(Unpack(l.Substring(i + 1))); else d[l.Substring(0, i)] = l.Substring(i + 1); }
                var n = List(d["numbers"]); var f = Array.ConvertAll(d["floats"].Split(' '), PF); var owns = List(d["owns"]); var team = List(d["team"]); var project = d["project"] == "" ? null : Unpack(d["project"]);
                bool first = d["version"] == "1"; // saves from the first version
                if (!first && n.Length == 23) n = n.Concat(new[] { 0 }).ToArray(); // from before the store paid once a day
                if (n.Length != (first ? 14 : 24) || f.Length != (first ? 6 : 9)) return false;
                if (first)
                {
                    // Prices became realistic: 10 times the money, 20 times the users.
                    File.Copy(path, SavePath + ".version1", true);
                    n = n.Concat(new[] { -1, 0, 0, 0, -1, 0, -1, -1, -1, 0 }).ToArray(); f = f.Concat(new[] { 0f, 0, -99 }).ToArray(); n[0] *= 10; n[9] *= 10; f[5] *= 10; n[13] = Math.Min(n[13], Data.MaxAds);
                    foreach (var a in live) { a.Users *= 20; a.Best *= 20; }
                }
                var agents = first ? new int[0] : List(d["agents"]); var past = first ? new int[0] : List(d["past"]); var found = first ? new int[0] : List(d["found"]);
                if (owns.Length != Data.Shop.Length || n[7] < 0 || n[7] > 1 || n[6] < 0 || n[6] >= Data.Kinds.Length || n[1] < 0 || n[11] < 0 || n[11] > Data.Goals.Length || n[13] < 0 || n[13] > Data.MaxAds || n[17] < 0 || n[22] < -1 || n[22] >= Data.Kinds.Length || team.Length > 4 || agents.Length > Data.MaxAgents) return false;
                for (int i = 0; i < owns.Length; i++) if (owns[i] < 0 || owns[i] > Data.Shop[i].Max) return false;
                foreach (int t in team) if (t < 0 || t >= Data.People.Length) return false;
                foreach (int t in agents) if (t < 0 || t >= Data.Ais.Length) return false;
                var start = first ? DateTime.MinValue : DateTime.ParseExact(d["start"], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                Reset(); Company = d["company"];
                Owns = owns; foreach (int t in team) Team.Add(new Staff { Id = t }); foreach (int t in agents) Agents.Add(new Agent { Tier = t });
                SetPlace(n[7]);
                Cash = n[0]; Day = n[1]; Level = Math.Max(1, n[2]); Launches = n[3]; Investors = n[4]; Unpaid = n[5]; Hot = n[6]; LastKind = n[8]; WeekIncome = n[9]; Squashed = n[10]; Goal = n[11]; Ads = n[13];
                PostDay = n[14]; DayIncome = n[15]; Ideas = n[17]; IdeaDay = n[18]; Scooter = n[19] == 1; LunchDay = n[20]; HallDay = n[21]; NextHot = n[22]; CafeAt = f[8]; Past.AddRange(past); Found.AddRange(found); if (!first) { Start = start; News = d["news"]; }
                Hour = Clamp(f[0], Data.DayStart, Data.DayEnd - 0.1f); Focus = Clamp(f[1], 0, 100); Xp = f[2]; Fame = f[3]; CoffeeAt = f[4]; Owed = f[5]; Earned = f[6]; CloudBill = f[7]; Pending = Math.Max(0, n[23]); Burnt = Focus < 1; string fr; if (d.TryGetValue("friends", out fr)) { var a = List(fr); var b = List(d["talked"]); for (int i = 0; i < 10; i++) { Friends[i] = Math.Max(0, a[i]); TalkDay[i] = b[i]; } } lastCard = CardTier;
                Project = project; Live = live; LoadDaily(d);
                if (Project != null && Agents.Count > 0) for (int i = 0; i < Math.Min(n[16], 9); i++) Changes.Add(NewChange(Agents[i % Agents.Count].Tier));
                for (int i = 0; i < Math.Min(n[12], Data.MaxBugs); i++) AddBug(0, 0);
                return true;
            }
            catch (Exception e)
            {
                if (e is IOException || e is FormatException || e is OverflowException || e is KeyNotFoundException || e is IndexOutOfRangeException || e is UnauthorizedAccessException) return false;
                throw;
            }
        }
    }
}
