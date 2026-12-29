// Shows the game to a new player one thing at a time, and points to what comes next.
// A new step is one entry in Guide.Steps. Companies from before the guide have Guided off: everything is open and nothing is explained.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public class GuideStep
    {
        public string Id, Title, Text;   // Id: saved, so never rename it. Title and Text: said once
        public string Need;              // what to do first, for places in town
        public bool InTown;              // only said while you are out there
        public Func<Game, bool> When;    // once this has been true, the step stays open
    }

    public static class Guide
    {
        public const int GoalDays = 3, StuckAfter = 90; // days the goal stays on screen, and the seconds without progress until it comes back

        public static readonly GuideStep[] Steps = {
            new GuideStep { Id = "bugs", Title = "That's a bug!", Text = "Walk into it to squash it. Bugs cost you stars and money.", When = g => g.Bugs.Count > 0 && !g.Out },
            new GuideStep { Id = "tired", Title = "You're getting tired", Text = "Stop coding for a while. A walk outside clears your head faster.", When = g => g.Focus < 30 },
            new GuideStep { Id = "shop", Title = "New on your computer", Text = "Shop, Money and My apps. Start with your first gear.", When = g => g.Launches >= 1 },
            new GuideStep { Id = "volt", Title = "Volt, the computer shop", Text = "The same gear as online, but 10% cheaper.", Need = "launch an app", InTown = true, When = g => g.Launches >= 1 },
            new GuideStep { Id = "cafe", Title = "The cafe is open to you", Text = "Coffee and lunch bring your focus back.", Need = "buy some gear", InTown = true, When = g => g.Launches >= 1 && Array.Exists(g.Owns, n => n > 0) },
            new GuideStep { Id = "hire", Title = "You can hire people", Text = "Open People on your computer. They code while you do other things.", When = g => g.Own("desk") > 0 },
            new GuideStep { Id = "bills", Title = "Bills are due tomorrow", Text = "Every Friday: rent, pay and the cloud. Money on your computer shows how much.", When = g => g.Weekday == 3 },
            new GuideStep { Id = "news", Title = "New on your computer: News", Text = "See what people want, and post a video. It might go viral.", When = g => g.Launches >= 2 },
            new GuideStep { Id = "bank", Title = "The bank knows your name", Text = "Get your app money early, or meet an investor.", Need = "launch 3 apps", InTown = true, When = g => g.Launches >= 3 },
            new GuideStep { Id = "ai", Title = "New on your computer: AI agents", Text = "They code day and night, and make mistakes. Check their work.", When = g => g.Launches >= 2 },
            new GuideStep { Id = "hall", Title = "The town hall is open to you", Text = "Tech night is on Thursdays at five. Later you can help the town grow.", Need = "launch 4 apps", InTown = true, When = g => g.Launches >= 4 },
            new GuideStep { Id = "office", Title = "Time for a bigger place?", Text = "You're halfway to an office. Look at Office on your computer.", Need = "save $25,000", When = g => g.NextHome == null || g.Cash >= g.NextHome.Price / 2 } };

        public static int At(string id) { return Array.FindIndex(Steps, s => s.Id == id); }
        public static string[] Ids { get { return Array.ConvertAll(Steps, s => s.Id); } }
    }

    public partial class Game
    {
        // Firm.Opened, for each step: 0 not yet, 1 open, 2 explained, 3 used
        public bool Guided { get { return Firm.Guided; } }
        float guideWait, lost; int lostStep; string lostGoal = "";

        // Steps are called by name. Anything that isn't a step is always open.
        public bool IsOpen(string id) { int i = Guide.At(id); return i < 0 || !Guided || Home.Big || Firm.Opened[i] > 0 || Guide.Steps[i].When(this); }
        static string StepOf(TownPlace p) { return p.Id == "tower" ? "office" : p.Id; }
        public bool PlaceOpen(TownPlace p) { return p.Id == HomeDoor || IsOpen(StepOf(p)); }
        string NeedOf(TownPlace p) { return Guide.Steps[Guide.At(StepOf(p))].Need; }
        bool IsNew(string id) { int i = Guide.At(id); return Guided && i >= 0 && IsOpen(id) && Firm.Opened[i] < 3; }
        void Used(string id) { int i = Guide.At(id); if (i >= 0) Firm.Opened[i] = 3; }

        void UpdateGuide(float dt)
        {
            // Without progress for a while, the goal comes back by itself
            float p; string goal = GoalText(out p); int step = (int)(Clamp(p, 0, 1) * 10); if (goal != lostGoal || step != lostStep) { lostGoal = goal; lostStep = step; lost = 0; }
            if ((lost += dt) > Guide.StuckAfter) { lost = 0; goalTime = 8; }
            if (!Guided) return;

            guideWait -= dt; bool quiet = guideWait <= 0 && BannerTime <= 0 && soon.Count == 0 && !Talking && !InShop && Fade <= 0;
            for (int i = 0; i < Guide.Steps.Length; i++)
            {
                var s = Guide.Steps[i]; if (Firm.Opened[i] == 0 && (Home.Big || s.When(this))) Firm.Opened[i] = Home.Big && !s.When(this) ? 2 : 1;
                if (!quiet || Firm.Opened[i] != 1 || s.InTown && !Out) continue;
                Firm.Opened[i] = 2; quiet = false; guideWait = 7; ShowBanner(s.Title, s.Text); Sound("done"); // one at a time
            }
        }

        // ------------------------------------------------------ where to go next

        bool AtComputer { get { return Launches == 0 || CanLaunch || Project == null; } }

        // The Id of a place in town, or null when there is nowhere you need to be
        public string GuideTown
        {
            get
            {
                if (Hour > 22.5f) return HomeDoor; float p; string at; GoalText(out p, out at); var q = Array.Find(Places, o => o.Id == at);
                return q != null && PlaceOpen(q) && ShopOpen(at) ? at : at != null || AtComputer || Hour >= 20 ? HomeDoor : null;
            }
        }

        // The same for inside your home: bed, computer or door
        public string GuideHome { get { if (Hour > 22.5f) return "bed"; float p; string at; GoalText(out p, out at); return AtComputer || at != null && at != "hall" ? "computer" : at == "hall" && ShopOpen(at) ? "door" : null; } }

        // An arrow with its tip at x, y
        static void Arrow(Pix p, float x, float y, float dx, float dy)
        {
            for (int o = 0; o < 2; o++) for (int j = -13; j <= 13; j++) for (int i = -13; i <= 13; i++)
                    {
                        float back = -(i * dx + j * dy), side = Math.Abs(j * dx - i * dy), grow = o == 0 ? 1.6f : 0; if (back < -grow || back > 7 + grow || side > back + grow) continue;
                        p.Rect((int)x + i, (int)y + j, 1, 1, o == 0 ? Art.Line : back > 5.6f ? White : Gold);
                    }
        }

        void DrawPointer(Pix p)
        {
            if (Screen != Screen.Play || Menu != null || PhoneOpen || MapOpen || InShop || Talking) return; float b = (float)Math.Sin(Clock * 5) * 2.5f;
            if (!Out)
            {
                string at = GuideHome; if (at == null || at == Nearby()) return;
                if (at == "bed") { var c = Spot("couch"); Arrow(p, c.X + 26, c.Y - 9 + b, 0, 1); } else if (at == "door") Arrow(p, Spot("door").X, Home.Inside + 8 + b, 0, 1); else { var d = DeskOf(-1); Arrow(p, d.X + 24, Math.Max(d.Y - 23, 40 - p.OY) + b, 0, 1); }
                return;
            }
            string to = GuideTown; if (to == null) return; var q = Array.Find(Places, o => o.Id == to); if (NearPlace() == q) return;
            // Above the door if you can see it, otherwise at the edge of the screen
            float sx = q.X + p.OX, sy = q.Y - 52 + p.OY; if (sx > 14 && sx < ViewW - 14 && sy > 48 && sy < ViewH - 40) { Arrow(p, q.X, q.Y - 52 + b, 0, 1); return; }
            float mx = PX + p.OX, my = PY - 14 + p.OY, dx = q.X - PX, dy = q.Y - PY, len = Math.Max(1, (float)Math.Sqrt(dx * dx + dy * dy)); dx /= len; dy /= len;
            float go = Math.Min(Math.Abs(dx) < 0.01f ? 999 : ((dx > 0 ? ViewW - 14 : 14) - mx) / dx, Math.Abs(dy) < 0.01f ? 999 : ((dy > 0 ? ViewH - 44 : 62) - my) / dy); if (go < 24) go = 24;
            Arrow(p, mx + dx * (go + b) - p.OX, my + dy * (go + b) - p.OY, dx, dy);
        }

        // ------------------------------------------------------------- phone tabs

        // A tab is there once it has something in it
        public bool TabOpen(int tab) { return !Guided || tab == 0 || (tab == 1 ? Asks.Count > 0 || AsksDone > 0 : tab == 2 ? Species > 0 : tab == 3 ? Launches > 0 || Picks > 0 : Page > 0); }
        List<int> OpenTabs() { var l = new List<int>(); for (int i = 0; i < PhoneTabs.Length; i++) if (TabOpen(i)) l.Add(i); return l; }
    }
}
