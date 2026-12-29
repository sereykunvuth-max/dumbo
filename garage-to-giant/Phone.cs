// Your phone: today's tasks, requests from people in town, and the bug collection.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public partial class Game
    {
        public bool PhoneOpen; public int PhoneTab, PhoneBug; const int PhX = 118, PhY = 8, PhW = 244, PhH = 254; static readonly string[] PhoneTabs = { "Today", "Requests", "Bugs", "Goals", "Notes" };
        public void OpenPhone(int tab) { PhoneOpen = true; PhoneTab = TabOpen(tab) ? tab : 0; Sound("select"); }

        void UpdatePhone(Controls c)
        {
            if (PhoneTab == 3 && Picks > 0 && (c.Hit || c.Use)) { PhoneOpen = false; Open("perk"); return; } if (PhoneTab == 0) { if (c.Up || c.Down) { PhoneTask = (PhoneTask + (c.Up ? 2 : 1)) % 3; Sound("move"); } if (c.Hit) { SwapTask(PhoneTask); return; } }
            if (c.Phone || c.Back || c.Use) { PhoneOpen = false; Sound("select"); return; }
            var tabs = OpenTabs(); int tab = tabs.IndexOf(PhoneTab); if (c.Left) tab--; if (c.Right) tab++; int my = (int)c.MouseY, mx = (int)c.MouseX;
            if (c.Click) { if (mx < PhX || mx >= PhX + PhW) { PhoneOpen = false; Sound("select"); return; } if (my >= PhY + PhH - 26) tab = Math.Max(0, Math.Min(tabs.Count - 1, (mx - PhX - 5) / 47)); }
            tab = tabs[(tab + tabs.Count) % tabs.Count]; if (tab != PhoneTab) { PhoneTab = tab; Sound("move"); }
            if (PhoneTab == 3 && (c.Up || c.Down)) { if (!PhonePerks) { PhonePerks = true; perkPage = 0; } else if (c.Up && perkPage == 0) PhonePerks = false; else perkPage = c.Up ? 0 : 1; Sound("move"); }
            if (PhoneTab == 4 && (c.Up || c.Down)) { int last = Math.Min(Page, Growth.Notes.Length) - 1; PhoneNote = Math.Max(0, Math.Min(last, PhoneNote + (c.Up ? -1 : 1))); Sound("move"); }
            if (PhoneTab != 2) return; int n = Daily.Bugs.Length, b = PhoneBug; if (c.Up) b--; if (c.Down) b++; b = (b + n) % n;
            if (c.MouseMoved || c.Click) for (int i = 0; i < n; i++) if (mx >= BugX(i) && mx < BugX(i) + 34 && my >= BugY(i) && my < BugY(i) + 32) b = i; if (b != PhoneBug) { PhoneBug = b; Sound("move"); }
        }
        static int BugX(int i) { return PhX + 62 + i % 4 * 42; } static int BugY(int i) { return PhY + 44 + i / 4 * 34; }

        // Two small buttons under the clock: the phone with a dot for each task, and in town the map. News opens the first one up for a moment.
        const int ChipY = 27; int PhoneW { get { return chipTime > 0 ? Pix.Width(chipText) + 26 : Launches == 0 ? 52 : 38; } } bool MapChip { get { return Out && chipTime <= 0; } }
        static void KeyCap(Pix p, string k, int x, int y) { p.Soft(x, y, 13, 13, Cyan, Glass); p.Text(k, x + 7 - Pix.Width(k) / 2, y + 3, Glass); }
        void DrawChip(Pix p)
        {
            int x = 5, w = PhoneW; bool news = chipTime > 0; p.Soft(x, ChipY, w, 17, Glass, news ? chipColor : GlassEdge); KeyCap(p, "Q", x + 2, ChipY + 2);
            if (news) p.Text(chipText, x + 19, ChipY + 5, chipColor); else if (Launches == 0) p.Text("Phone", x + 19, ChipY + 5, TextLight); else for (int i = 0; i < 3; i++) { bool ok = i < TasksDone; p.Rect(x + 19 + i * 5, ChipY + 7, 3, 3, ok ? Mint : Pix.C(0x5A66A8)); }
            if (!news && Asks.Count > 0) { p.Oval(x + w - 1, ChipY + 1, 3, 3, Ink); p.Oval(x + w - 1, ChipY + 1, 2, 2, HotPink); }
            if (MapChip) { x += w + 4; p.Soft(x, ChipY, 38, 17, Glass, GlassEdge); KeyCap(p, "M", x + 2, ChipY + 2); p.Text("Map", x + 18, ChipY + 5, TextLight); }
        }
        bool OnChip(Controls c) { return c.Click && c.MouseX >= 5 && c.MouseX < 5 + PhoneW && c.MouseY >= ChipY && c.MouseY < ChipY + 17; }
        bool OnMapChip(Controls c) { int x = 9 + PhoneW; return MapChip && c.Click && c.MouseX >= x && c.MouseX < x + 38 && c.MouseY >= ChipY && c.MouseY < ChipY + 17; }

        void DrawPhone(Pix p)
        {
            p.RectA(0, 0, ViewW, ViewH, Pix.C(0x0B0D20), 0.6f); p.Soft(PhX - 5, PhY - 5, PhW + 10, PhH + 10, Pix.C(0x05060F), Pix.C(0x6A74B8)); Panel(p, PhX, PhY, PhW, PhH);
            p.Text(TimeText, PhX + 12, PhY + 6, Faded); p.Soft(PhX + PhW / 2 - 18, PhY + 4, 36, 9, Pix.C(0x05060F), Pix.C(0x05060F)); for (int i = 0; i < 4; i++) p.Rect(PhX + PhW - 42 + i * 4, PhY + 12 - i * 2, 3, 2 + i * 2, TextLight); p.Frame(PhX + PhW - 23, PhY + 6, 13, 8, Faded); p.Rect(PhX + PhW - 21, PhY + 8, (int)(9 * Focus / 100), 4, FocusColor);
            string head = PhoneTab == 0 ? "Today" : PhoneTab == 1 ? "Requests" : PhoneTab == 2 ? "Bug collection" : PhoneTab == 4 ? "Old notes" : PhonePerks ? "Abilities" : "Goals"; p.Text(head, PhX + 12, PhY + 21, White, 2); p.TextR(PhoneTab == 0 ? DateText : PhoneTab == 1 ? AsksDone + " done" : PhoneTab == 2 ? Species + " of " + Caught.Length : PhoneTab == 3 ? CountBits(PhonePerks ? Perks : Marks) + " of 10" : Math.Min(Page, Growth.Notes.Length) + " found", PhX + PhW - 12, PhY + 27, Faded);
            if (PhoneTab == 0) PhoneToday(p); else if (PhoneTab == 1) PhoneAsks(p); else if (PhoneTab == 2) PhoneBugs(p); else if (PhoneTab == 4) PhoneNotes(p); else if (PhonePerks) PhonePerkList(p); else PhoneGoals(p);
            int ty = PhY + PhH - 24; p.Rect(PhX + 8, ty - 3, PhW - 16, 1, GlassEdge); var tabs = OpenTabs(); for (int k = 0; k < tabs.Count; k++) { int i = tabs[k], x = PhX + 5 + k * 47; if (i == PhoneTab) Glow(p, x, ty, 46, 18); p.TextC(PhoneTabs[i], x + 23, ty + 5, i == PhoneTab ? White : i == 3 && Picks > 0 ? Gold : Faded); }
        }

        void PhoneToday(Pix p)
        {
            float goal; string next = GoalText(out goal); p.Text(Fit(next, PhW - 24), PhX + 12, PhY + 43, White); Bar(p, PhX + 12, PhY + 55, PhW - 24, 6, goal, goal >= 1 ? Mint : NeonAt(goal * 0.5f));
            for (int i = 0; i < 3; i++)
            {
                if (Tasks[i] < 0) continue; var t = Daily.Tasks[Tasks[i]]; bool ok = TaskOk(i); int y = PhY + 67 + i * 30; p.Soft(PhX + 10, y, PhW - 20, 28, ok ? Pix.C(0x1C4A4A) : Pix.C(0x262D58), i == PhoneTask ? White : ok ? Mint : GlassEdge);
                p.Soft(PhX + 16, y + 8, 13, 13, ok ? Mint : Glass, ok ? Mint : Faded); if (ok) { p.Line(PhX + 19, y + 14, PhX + 21, y + 17, Glass); p.Line(PhX + 21, y + 17, PhX + 25, y + 11, Glass); }
                p.Text(t.Text, PhX + 36, y + 5, ok ? Faded : TextLight); Bar(p, PhX + 36, y + 19, 130, 5, TaskAt[i] / (float)t.Need, ok ? Mint : Cyan); p.TextR(ok ? "Done" : TaskAt[i] + "/" + t.Need, PhX + PhW - 17, y + 17, ok ? Mint : Faded);
            }
            int by = PhY + 159; p.Text("Each task", PhX + 12, by, Faded); p.TextR("+" + Money(TaskReward), PhX + PhW - 12, by, Mint); p.Text("All three", PhX + 12, by + 11, Faded); p.TextR("+20 focus and coding skill", PhX + PhW - 12, by + 11, Mint);
            int found = IdeaDay == Day ? Found.Count : 0; p.Text(BigIdea ? "Big idea ready!" : "Ideas found today", PhX + 12, by + 26, BigIdea ? Gold : TextLight); p.TextR(found + "/" + IdeasADay, PhX + PhW - 12, by + 26, Gold); Bar(p, PhX + 12, by + 37, PhW - 24, 5, found / (float)IdeasADay, Gold);
            p.TextC(BigIdea ? "Your next launch gets 25% more users." : SwapDay == Day ? "Find all seven ideas for a big one." : "Space: swap this task (once a day)", PhX + PhW / 2, by + 51, Faded);
        }

        void PhoneAsks(Pix p)
        {
            if (Asks.Count == 0) { p.TextC(Launches == 0 ? "Launch your first app, and people" : "Nobody needs anything right now.", PhX + PhW / 2, PhY + 110, TextLight); p.TextC(Launches == 0 ? "will start asking you for more." : "Somebody will soon.", PhX + PhW / 2, PhY + 123, TextLight); return; }
            for (int i = 0; i < Asks.Count; i++)
            {
                var a = Asks[i]; var who = Town.People[a.Who]; int y = PhY + 46 + i * 88; p.Soft(PhX + 10, y, PhW - 20, 84, Pix.C(0x262D58), GlassEdge); Faces.Portrait(p, PhX + 15, y + 5, who.Look, Clock, false); Signal(p, PhX + 36, y + 66, Friends[a.Who]);
                p.Text(who.Name, PhX + 77, y + 6, Cyan); p.TextR("No rush", PhX + PhW - 16, y + 6, Faded); var l = Pix.Wrap(Daily.Asks[a.Who], 148); for (int j = 0; j < l.Count; j++) p.Text(l[j], PhX + 77, y + 19 + j * Pix.LineHeight, TextLight);
                p.Text(Data.Kinds[who.Likes].Name + ", " + a.Stars.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " stars or more", PhX + 77, y + 56, Gold); p.Text("+" + Money(AskReward(a)) + " and friendship", PhX + 77, y + 69, Mint);
            }
        }

        void PhoneBugs(Pix p)
        {
            for (int i = 0; i < Daily.Bugs.Length; i++)
            {
                int x = BugX(i), y = BugY(i), kind = Growth.SetOrder[i]; if (i % 4 == 0) { p.Text(Growth.SetNames[i / 4], PhX + 12, y + 7, TextLight); p.Text(GoalCount(i == 0 ? 4 : i == 4 ? 6 : 8) + " of 4", PhX + 12, y + 18, Faded); } bool have = Caught[kind] > 0, on = i == PhoneBug; p.Soft(x, y, 34, 32, on ? Pix.C(0x6F7FD0) : Pix.C(0x4A558F), on ? White : GlassEdge); var s = Art.Bug(kind, have && on ? (int)(Clock * 6) % 2 : 0);
                for (int b = 0; b < s.H; b++) for (int a = 0; a < s.W; a++) { int c = s.P[b * s.W + a]; if (c != 0) p.Rect(x + 6 + a * 2, y + 7 + b * 2, 2, 2, have ? c : Pix.C(0x262D58)); }
            }
            var k = Daily.Bugs[Growth.SetOrder[PhoneBug]]; int n = Caught[Growth.SetOrder[PhoneBug]], ty = PhY + 149; p.Soft(PhX + 10, ty, PhW - 20, 58, Pix.C(0x262D58), GlassEdge); p.Text(n > 0 ? k.Name : "Not caught yet", PhX + 18, ty + 8, n > 0 ? Gold : Faded); if (n > 0) p.TextR("Caught " + n, PhX + PhW - 18, ty + 8, Faded);
            p.Text(k.Hint, PhX + 18, ty + 25, TextLight); if (n > 0) p.Text(k.Fact, PhX + 18, ty + 41, Faded); p.TextC(Species == Caught.Length ? "You found them all!" : "Walk into a bug to catch it.", PhX + PhW / 2, ty + 65, Faded);
        }

        // --------------------------------------------------------------- the evening

        void DrawNight(Pix p)
        {
            p.RectA(0, 0, ViewW, ViewH, Pix.C(0x0B0D20), 0.78f); for (int i = 0; i < 60; i++) if (Math.Sin(Clock * 1.5 + i * 7) > -0.6) p.Dot((i * i * 37 + i * 91) % ViewW, (i * i * 53 + i * 17) % ViewH, Pix.Mix(Pix.C(0x3A4380), White, (i * 31 % 10) / 14f));
            int w = 260, x = (ViewW - w) / 2, y = 20; Panel(p, x, y, w, 230); p.Text("Good night", x + 16, y + 12, Cyan, 2); p.TextR(LongDays[Weekday], x + w - 16, y + 18, Faded);
            Action<int, string, string, int> row = (i, l, r, c) => { if (NightTime < 0.25f * (i + 1)) return; p.Text(l, x + 16, y + 38 + i * 14, TextLight); p.TextR(r, x + w - 16, y + 38 + i * 14, c); };
            int shown = (int)(NightIncome * Clamp((NightTime - 0.25f) / 0.8f, 0, 1)); row(0, "Your apps earned", "+" + Money(shown), Mint); row(1, "Tasks done", TasksDone + " of 3", TasksDone == 3 ? Mint : TextLight); row(2, "Bugs you caught", NightBugs.ToString(), TextLight); row(3, "People using your apps", ((int)TotalUsers).ToString("N0", System.Globalization.CultureInfo.InvariantCulture), Cyan);
            if (NightTime < 1.3f) return; p.Rect(x + 14, y + 97, w - 28, 1, GlassEdge); p.Text(Tomorrow.Count > 0 ? "Nearly there" : "Tomorrow is a fresh start.", x + 16, y + 105, Gold);
            for (int i = 0; i < Tomorrow.Count; i++) { if (NightTime < 1.5f + i * 0.25f) break; var t = Tomorrow[i]; int ry = y + 120 + i * 22; p.Text(Fit(t.Text, w - 70), x + 16, ry, TextLight); p.TextR((int)(t.K * 100) + "%", x + w - 16, ry, Faded); Bar(p, x + 16, ry + 11, w - 32, 5, t.K * Clamp((NightTime - 1.5f - i * 0.25f) / 0.5f, 0, 1), NeonAt(i / 2f)); }
            p.TextC(NightTired ? "You fell asleep at your desk. You'll be a bit tired." : NightNote, ViewW / 2, y + 193, NightTired ? Pix.C(0xFF9A8A) : TextLight); if (NightTime > 1.6f) p.TextC("A good place to stop, or press Space for one more day", ViewW / 2, y + 212, Faded);
        }
    }
}
