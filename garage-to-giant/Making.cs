// Making an app: the plan, the AI agents and their code, the text in the editor, and what happens out in the world.
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageToGiant
{
    public class LogLine { public string Text; public int Color; }

    public partial class Game
    {
        // ---- Not saved ----
        public App Draft;                       // the app you are planning
        public float Shown;                     // letters typed on the screen so far; follows the real work
        public readonly List<LogLine> Log = new List<LogLine>();
        public string ReviewText = ""; public bool ReviewGood;
        const float CharsPerWork = 9;
        static readonly string[] BugLines = { "error: something just moved", "error: it works, but nobody knows why", "error: expected 1, got a beetle", "error: missing ; or maybe a leg", "warning: small feet detected" };
        static readonly string[] Phases = { "Plan", "Prototype", "Full app", "Beta test", "Launch" };

        void Print(string text, int color) { Log.Add(new LogLine { Text = text, Color = color }); if (Log.Count > 30) Log.RemoveAt(0); }
        static string FileName(string s) { return s.ToLower().Replace(' ', '_'); }
        public int PhaseOf(App a) { return a.Done < Data.LaunchFrom ? 1 : a.Done < 1 ? 2 : 3; }

        // ----------------------------------------------------------- AI agents

        public int AgentRoom { get { return Math.Min(Data.MaxAgents, 1 + Own("computer")); } }

        void RunAgents(float hours, bool visible)
        {
            if (Project == null || Project.Done >= Data.PolishTo) return;
            foreach (var a in Agents)
            {
                var t = a.Info;
                if (visible && Rng.NextDouble() < t.Danger * hours) Accident(t);
                if (Changes.Count >= Agents.Count * Data.AgentQueue) { a.Time = 0; continue; } // they wait for you
                a.Time += hours;
                while (a.Time >= t.Hours && Changes.Count < Agents.Count * Data.AgentQueue)
                {
                    a.Time -= t.Hours; var c = NewChange(a.Tier); Changes.Add(c); Print(t.Name + " wrote: " + c.What.Title, Sky);
                    if (visible && Changes.Count == 1) { Sound("talk"); if (Screen == Screen.Play && !Out) { var d = DeskOf(-1); Say("New code to check", d.X + 24, d.Y - 30, Sky); } }
                }
            }
        }

        // What can go wrong when you rent a cheap AI.
        void Accident(AiTier t)
        {
            string s; int k = Rng.Next(Live.Count > 0 ? 3 : 2);
            if (k == 0) { float lost = Math.Min(Project.Work, Project.Needed * 0.12f); Project.Work -= lost; s = t.Name + " deleted a folder it did not like. You lost some work."; }
            else if (k == 1) { int bill = 150 + (int)(DailyIncome * 0.2f); CloudBill += bill; s = t.Name + " left 40 cloud computers running. That is " + Money(bill) + " on your bill."; }
            else { foreach (var a in Live) a.Users *= 0.92f; Fame = Math.Max(0.7f, Fame - 0.05f); s = t.Name + " posted your user list online. People are angry."; }
            News = s; Print("ALERT: " + s, Red); ShowBanner("AI accident!", s); Shake = 1; Sound("miss");
        }

        Change NewChange(int tier)
        {
            Snippet s; do s = Data.Snippets[Rng.Next(Data.Snippets.Length)]; while (Changes.Exists(c => c.What == s));
            return new Change { What = s, Wrong = Rng.NextDouble() < Data.Ais[tier].Wrong, Tier = tier };
        }

        void Review(bool accept)
        {
            var c = Changes[0]; Changes.RemoveAt(0); float work = Project == null ? 0 : Math.Min(Project.Needed * 0.16f, Data.Ais[c.Tier].Work * Data.ComputerPower[Own("computer")] * (1 + 0.05f * (Level - 1)));
            ReviewGood = accept != c.Wrong; Did(Daily.Review, 1);
            if (accept) AddWork(work); else if (c.Wrong) AddWork(work * 0.4f); // you fix it yourself
            if (accept && c.Wrong) { ReviewText = "Oh no. " + c.What.Why; Sound("miss"); for (int i = 0; i < 2; i++) { var d = DeskOf(-1); AddBug(d.X + 24 + Rand(-14, 14), d.Y + 46); } }
            else if (accept) { ReviewText = "Good code. It's in the app."; Sound("coin"); AddXp(1); }
            else if (c.Wrong) { ReviewText = "Good catch! " + c.What.Why; Sound("done"); AddXp(4); }
            else { ReviewText = "That one was fine. Now it's thrown away."; Sound("no"); }
            Open("review");
        }

        // -------------------------------------------------------- the big world

        // Something that happens on a Wednesday.
        string Surprise()
        {
            if (Live.Count == 0 || Rng.NextDouble() < 0.35) return "";
            App top = Live[0], best = Live[0]; foreach (var a in Live) { if (a.Users > top.Users) top = a; if (a.Stars > best.Stars) best = a; }
            string t;
            switch (Rng.Next(5))
            {
                case 0: foreach (var a in Live) a.Users *= 0.92f; t = "Half the internet went down this morning. Your apps lost some users."; break;
                case 1: if (best.Stars < 3.5f) goto default; best.Users *= 1.35f; t = "The app store put " + best.Name + " on its front page!"; break;
                case 2:
                    if (Bugs.Count < 4) { Fame = Math.Min(3, Fame + 0.06f); t = "Hackers tried to break in. Your code was too clean!"; }
                    else { foreach (var a in Live) a.Users *= 0.85f; t = "Hackers got in through a bug. Users are leaving."; }
                    break;
                case 3: top.Users *= 0.9f; t = "A big company copied " + top.Name + ". Some users switched."; break;
                default: top.Users *= 1.2f; t = "A famous streamer used " + top.Name + " for ten minutes!"; break;
            }
            return News = t;
        }

        public bool CanPost { get { return PostDay != Day && Live.Count > 0 && Hour < 23 && Focus >= 5; } }

        void PostVideo()
        {
            PostDay = Day; Did(Daily.Post, 1); Focus -= 5; PassTime(0.5f, true); SkipAhead(0.5f); var a = Live[Live.Count - 1]; double luck = Rng.NextDouble(); int views;
            if (Bugs.Count >= 6) { views = Rng.Next(90000, 400000); a.Users *= 0.92f; News = "Your video shows a bug on the wall. " + views.ToString("N0") + " people saw it."; Sound("no"); }
            else if (luck < 0.12) { views = Rng.Next(900000, 4000000); a.Users *= 1.6f; News = "It went viral! " + views.ToString("N0") + " views. Everyone is downloading " + a.Name + "."; Sound("big"); Confetti(); }
            else if (luck < 0.6) { views = Rng.Next(9000, 60000); a.Users *= 1.1f; News = views.ToString("N0") + " views. A few of them downloaded " + a.Name + "."; Sound("done"); }
            else { views = Rng.Next(40, 900); a.Users *= 1.02f; News = views.ToString("N0") + " views. Two of them were your mum."; Sound("select"); }
            Save(); Open("news");
        }

        // ------------------------------------------------- the code on the screen

        List<string> code; string codeKey = "";

        static string Camel(string s) { var w = s.Split(' '); var b = new StringBuilder(w[0].ToLower()); for (int i = 1; i < w.Length; i++) b.Append(char.ToUpper(w[i][0]) + w[i].Substring(1).ToLower()); return b.ToString(); }

        public List<string> CodeOf(App a)
        {
            string key = a.Name + a.Features; if (code != null && codeKey == key) return code;
            codeKey = key; var l = code = new List<string>(); string color = Data.Colors[a.Color].ToString("X6");
            l.AddRange(new[] { "// " + a.Name + ", by " + Company, "import { phone, cloud } from \"kit\"", "", "const app = new App(\"" + a.Name + "\")", "app.color = \"#" + color + "\"", "",
                "async function start(user) {", "  const data = await cloud.load(user.id)", "  if (data == null) return welcome(user)", "  show(home, data)", "}", "" });
            for (int i = 0; i < 5; i++)
            {
                if (a.Features != 0 && !a.Has(i)) continue; string n = a.Info.Features[i].Name, f = Camel(n);
                l.Add("// " + n); l.Add("export async function " + f + "(user) {");
                switch (i % 5)
                {
                    case 0: l.AddRange(new[] { "  const today = await cloud.get(\"today\")", "  if (user.done.has(today.id)) return", "  phone.buzz(2)", "  show(card, { title: today.name, big: true })" }); break;
                    case 1: l.AddRange(new[] { "  const others = await cloud.near(user, 50)", "  for (const o of others) {", "    connect(user, o)", "    draw(o.face, o.x * 2, o.y)", "  }" }); break;
                    case 2: l.AddRange(new[] { "  let total = 0", "  for (const item of user.items) total += item.price", "  if (total > 100) show(thanks)", "  return total" }); break;
                    case 3: l.AddRange(new[] { "  const box = new Panel(20, 60, 320, 180)", "  box.color = app.color", "  box.on(\"tap\", () => open(user))", "  await box.slideIn(0.3)" }); break;
                    default: l.AddRange(new[] { "  const list = await cloud.top(100)", "  list.sort((a, b) => b.score - a.score)", "  show(table, list)", "  cloud.save(user, list[0])" }); break;
                }
                l.AddRange(new[] { "}", "", "test(\"" + n.ToLower() + "\", async () => {", "  const anna = fakeUser(\"Anna\", 24)", "  expect(await " + f + "(anna)).toWork()", "})", "" });
            }
            return l;
        }
    }
}
