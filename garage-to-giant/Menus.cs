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
            lost = 0; var m = new Menu { Id = id, Selected = same ? Menu.Selected : 0, Scroll = same ? Menu.Scroll : 0 }; Menu = m;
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
                    if (!Out) Add("Decorate", "", "Buy things for your home, and put everything where you like it.", true, () => { Open("decorate"); });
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
                    for (int i = 0; i < 3; i++) { int z = i; var d = Data.Sizes[i]; bool open = i < 2 || Home.Big; Add(d.Name, open ? Data.Slots(i) + " features" : "Needs an office", d.Info, open, () => { Draft.Size = z; while (Draft.Count > Data.Slots(z)) Draft.Features &= Draft.Features - 1; Open("features"); }); }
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
                    if (Home.Big && Ads < Data.MaxAds && !Store) { int ad = Data.AdCost(Ads); Add("Ad campaign " + (Ads + 1), Money(ad), "Every app you launch from now on gets 15% more users.", Cash >= ad, () => { Cash -= ad; Ads++; Sound("buy"); Save(); Open("shop"); }); }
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
                    int offer = Home.Investor;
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
                case "move": MoveMenu(m); break;
                case "decorate": DecorateMenu(m); break;
                case "test": TestMenu(m); break;
                default: TownMenu(m); break;
            }
            if (Store && m.From == "computer") m.From = null;
            m.Selected = Math.Max(0, Math.Min(m.Selected, m.Options.Count - 1)); KeepVisible();
        }

        static string StarText(float s) { s = (float)Math.Round(s * 2) / 2; return s.ToString("0.#", CultureInfo.InvariantCulture) + (s == 1 ? " star" : " stars"); }

        void ComputerMenu(Menu m)
        {
            m.Title = Company + Home.Title;
            if (Project != null)
            {
                bool full = Project.Done >= Data.PolishTo;
                AddIcon("code", "Studio", Project.Done >= 1 ? "Polish " + Project.Name : "Code " + Project.Name, (int)(Project.Done * 100) + "%", full ? "It can't get any better. Launch it!" : "Press Space when a block reaches the line. Let the red ones pass.", !full, StartCoding);
            }
            else AddIcon("code", "Studio", "Start a new app", "", Data.Kinds[Hot].Name + "s are hot this week.", true, () => { Draft = null; Open("kind"); });
            AddIcon("rocket", "Launch", "Launch", Project == null ? "Nothing to launch" : CanLaunch ? "About " + StarText(1 + 4 * ScoreOf(Project)) : "From 60%", "You can launch early, but it costs you stars.", CanLaunch, () => Open("launch"));
            if (IsOpen("ai")) AddIcon("robot", "AI agents", "AI agents", Changes.Count > 0 ? Changes.Count + " to check" : Agents.Count + " running", "They write code all day and night. Somebody should check it.", true, () => { Used("ai"); Open(Changes.Count > 0 ? "review" : "agents"); });
            if (IsOpen("shop")) AddIcon("chart", "My apps", "Your apps", Live.Count + " live", "See what each one earns.", true, () => Open("apps"));
            if (IsOpen("news")) AddIcon("news", "News", "News", PostDay == Day || Live.Count == 0 ? "" : "Post a video", "What the world wants, and a chance to go viral.", true, () => { Used("news"); Open("news"); });
            if (IsOpen("shop")) AddIcon("bag", "Shop", "Shop", "", "Better gear for you and the room.", true, () => { Used("shop"); Open("shop"); });
            if (IsOpen("hire")) AddIcon("people", "People", "Hire people, see your contacts", Team.Count + " of " + Home.Desks, "They work on your app while you do other things.", true, () => { Used("hire"); Open("hire"); });
            if (IsOpen("shop")) AddIcon("coin", "Money", "Money", Money(DailyIncome) + " a day", "Bills and investors.", true, () => Open("money"));
            if (NextHome != null && IsOpen("office")) AddIcon("office", "Office", "Move to an " + NextHome.Name, Money(NextHome.Price), "The next big step.", true, () => { Used("office"); Open("move"); });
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

        int ItemMax(Item it) { return it.Id == "desk" ? Home.Desks : it.Max; }
        string ItemName(Item it) { return it.Id == "computer" ? Data.ComputerNames[Math.Min(Own(it.Id) + 1, 3)] : it.Name; }
        int VoltPrice(Item it) { return it.Cost[Own(it.Id)] * 9 / 10; }

        void AddItem(Item it)
        {
            int have = Own(it.Id), max = ItemMax(it); string name = ItemName(it);
            if (have >= max) { Add(name, it.Id == "desk" && !Home.Big ? "Garage is full" : "Owned", it.Info, false, null); return; }
            int cost = Store ? VoltPrice(it) : it.Cost[have];
            Add(name, Money(cost), it.Info, Cash >= cost, () => { Cash -= cost; Owns[Array.IndexOf(Data.Shop, it)]++; UpdateSolids(); if (!Out) FreePlayer(); Sound("buy"); Save(); Open("shop"); });
        }

        // If something new lands where you're standing, step out of it.
        void FreePlayer() { for (int i = 0; i < 60 && !Walkable(PX, PY, 6); i++) PY += 1; }

        void HireMenu(Menu m)
        {
            m.Title = "Job board"; m.From = "computer";
            m.Text = Team.Count >= Home.Desks ? (!Home.Big ? "The garage is full. An office has room for four." : "Your team is complete.") : Own("desk") <= Team.Count ? "You need another desk before you can hire." : "Pay is due every Friday. The first week is due now.";
            for (int i = 0; i < Data.People.Length; i++)
            {
                int id = i; var p = Data.People[i]; bool have = Team.Exists(s => s.Id == id), ok = !have && Own("desk") > Team.Count && Team.Count < Home.Desks && Cash >= p.Pay;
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

        void StartNaming() { Reset(); Firm.Guided = true; Close(); Screen = Screen.Naming; namingApp = false; typing = Company = ""; }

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

    }
}
