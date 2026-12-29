// Everything on your computer's screen: the desktop, its windows, the studio where apps are built, the phone and the app store.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace GarageToGiant
{
    public partial class Game
    {
        static readonly int Paper = Pix.C(0xF6F3FB), PaperDark = Pix.C(0xDCD7EA), Navy = Pix.C(0x1C2140), NavyLight = Pix.C(0x2A3158), NavyLine = Pix.C(0x3B4478), Slate = Pix.C(0x2B2A4A), SlateSoft = Pix.C(0x7C7DA3), Blue = Pix.C(0x4C7DF0), Dim = Pix.C(0x8D97CF);

        // ------------------------------------------------------------ symbols

        static readonly Dictionary<string, string[]> Symbols = new Dictionary<string, string[]> {
            { "Star", new[] { "....##....", "....##....", "...####...", "##########", ".########.", "..######..", "..######..", ".###..###.", ".##....##.", ".........." } },
            { "Heart", new[] { "..........", ".##....##.", "####..####", "##########", "##########", ".########.", "..######..", "...####...", "....##....", ".........." } },
            { "Bolt", new[] { ".....###..", "....###...", "...###....", "..######..", ".######...", "....###...", "...###....", "..###.....", "..##......", "..#......." } },
            { "Smile", new[] { "..######..", ".########.", "##..##..##", "##..##..##", "##########", "##########", "#.######.#", "##.####.##", ".##....##.", "..######.." } },
            { "Rocket", new[] { "....##....", "...####...", "...#..#...", "...#..#...", "...####...", "..######..", ".########.", ".#.####.#.", "....##....", "...#..#..." } },
            { "Crown", new[] { "..........", "#...##...#", "##.####.##", "##########", "##########", "##########", ".########.", "..........", ".########.", ".........." } },
            { "Bubble", new[] { ".########.", "##########", "##########", "##.##.##.#", "##########", "##########", ".########.", "..###.....", "..##......", "..#......." } },
            { "Cat", new[] { "#........#", "##......##", "###.##.###", "##########", "##.####.##", "##.####.##", "##########", "####..####", ".########.", "..######.." } },
            { "code", new[] { "............", "............", "..#......#..", ".#....#...#.", "#.....#....#", "#....#.....#", ".#...#....#.", "..#......#..", "............", "............" } },
            { "rocket", new[] { ".....##.....", "....####....", "....####....", "...##..##...", "...##..##...", "...######...", "..########..", ".##.####.##.", ".#..####..#.", ".....##.....", "....#..#....", "....#..#...." } },
            { "robot", new[] { ".....##.....", ".....##.....", "..########..", ".##########.", ".##..##..##.", "###..##..###", "###..##..###", ".##########.", ".##......##.", ".##########.", "..########..", "............" } },
            { "chart", new[] { "............", ".........##.", ".........##.", "......##.##.", "......##.##.", "...##.##.##.", "...##.##.##.", ".#.##.##.##.", ".#.##.##.##.", "............", "############", "............" } },
            { "news", new[] { "###########.", "#.........#.", "#.#######.##", "#.........##", "#.###.###.##", "#.###.....##", "#.###.###.##", "#.........##", "#.#######.##", "#.........##", "###########.", "............" } },
            { "bag", new[] { "....####....", "...#....#...", "...#....#...", ".##########.", ".##########.", ".##.####.##.", ".##########.", ".##########.", ".##########.", ".##########.", ".##########.", "............" } },
            { "people", new[] { "...##.......", "..####..##..", "..####.####.", "...##..####.", "........##..", "..####......", ".######.###.", ".######.####", ".######.####", ".######.####", "............", "............" } },
            { "coin", new[] { "....####....", "..########..", ".####..####.", ".###....###.", "####.#######", "####....####", "#######.####", ".###....###.", ".####..####.", "..########..", "....####....", "............" } },
            { "office", new[] { "..########..", "..#.##.#.#..", "..########..", "..#.##.#.#..", "..########..", "..#.##.#.#..", "..########..", "..#.##.#.#..", "..########..", "..###..###..", "..###..###..", "############" } },
            { "power", new[] { ".....##.....", ".....##.....", "..##.##.##..", ".##..##..##.", "##...##...##", "##........##", "##........##", "##........##", ".##......##.", "..########..", "....####....", "............" } }
        };
        static readonly Dictionary<string, int> IconColors = new Dictionary<string, int> { { "code", 0x4C7DF0 }, { "rocket", 0xE4574F }, { "robot", 0x2FA79C }, { "chart", 0x4FA85A }, { "news", 0xF08A3C }, { "bag", 0xE4648F }, { "people", 0x8A62D8 }, { "coin", 0xE9B02E }, { "office", 0x3E7F9F }, { "power", 0x5B5F86 } };

        static void Symbol(Pix p, string name, int x, int y, int size, int c) { var a = Symbols[name]; for (int j = 0; j < a.Length; j++) for (int i = 0; i < a[j].Length; i++) if (a[j][i] == '#') p.Rect(x + i * size, y + j * size, size, size, c); }

        // A shiny rounded square, the shape of every icon.
        static void Tile(Pix p, int x, int y, int s, int c)
        {
            int cut = s >= 28 ? 3 : 2;
            for (int j = 0; j < s; j++)
            {
                int e = Math.Max(0, cut - Math.Min(j, s - 1 - j)); if (cut == 3 && e == 1) e = 1; int col = Pix.Mix(Pix.Light(c, 0.3f), Pix.Dark(c, 0.22f), j / (float)s);
                p.Rect(x + e, y + j, s - e * 2, 1, col);
            }
            p.RectA(x + cut, y, s - cut * 2, 1, White, 0.5f);
        }
        static void AppIcon(Pix p, App a, int x, int y, int size) { Tile(p, x, y, 16 * size, Pix.C(Data.Colors[a.Color])); Symbol(p, Data.IconNames[a.Icon], x + 3 * size, y + 4 * size, size, Pix.Dark(Pix.C(Data.Colors[a.Color]), 0.35f)); Symbol(p, Data.IconNames[a.Icon], x + 3 * size, y + 3 * size, size, White); }

        static void Robot(Pix p, int x, int y, int c, float clock) // 13 wide, 12 high
        {
            p.Rect(x + 6, y, 1, 3, Ink); p.Dot(x + 6, y, c); p.Soft(x, y + 2, 13, 10, c, Ink); p.Rect(x + 2, y + 5, 9, 4, Navy); int look = (int)(clock * 0.7f) % 3 - 1;
            if (clock % 3.1f > 0.15f) { p.Rect(x + 4 + look, y + 6, 1, 2, White); p.Rect(x + 8 + look, y + 6, 1, 2, White); }
        }

        static string Fit(string s, int width) { if (Pix.Width(s) <= width) return s; while (s.Length > 1 && Pix.Width(s + "..") > width) s = s.Substring(0, s.Length - 1); return s.TrimEnd() + ".."; }

        // ------------------------------------------------------------ desktop

        static Pix wallpaper;
        static Pix Wallpaper()
        {
            if (wallpaper != null) return wallpaper; var p = wallpaper = new Pix(ViewW, ViewH); var r = new Random(12);
            for (int y = 0; y < ViewH; y++) { float k = y / 4 * 4 / 210f; p.Rect(0, y, ViewW, 1, k < 0.5f ? Pix.Mix(Pix.C(0x232860), Pix.C(0x7A4C9E), k * 2) : Pix.Mix(Pix.C(0x7A4C9E), Pix.C(0xFF9E7A), k * 2 - 1)); }
            for (int i = 0; i < 90; i++) { int y = r.Next(110); p.DotA(r.Next(ViewW), y, White, 0.8f - y / 160f); }
            p.OvalA(330, 166, 62, 62, Pix.C(0xFFD98A), 0.12f); p.OvalA(330, 166, 48, 48, Pix.C(0xFFD98A), 0.18f); p.Oval(330, 166, 34, 34, Pix.C(0xFFE3A0)); for (int j = 0; j < 5; j++) p.Rect(290, 170 + j * 6, 80, 1 + j / 2, Pix.C(0xF7906F));
            int[] cs = { 0x9C5C9C, 0x6C4488, 0x453470, 0x2A2550 };
            for (int l = 0; l < 4; l++) for (int x = 0; x < ViewW; x++)
                {
                    double h = 168 + l * 20 - 20 * Math.Sin(x * 0.012 + l * 2.1) - (12 - l * 2) * Math.Abs(Math.Sin(x * 0.031 + l * 1.3)) - 4 * Math.Sin(x * 0.11 + l); int c = Pix.C(cs[l]);
                    p.Rect(x, (int)h, 1, ViewH - (int)h, c); p.Dot(x, (int)h, Pix.Light(c, 0.3f)); if (l == 3 && x % 7 == 0) for (int t = 0; t < 9 + x * 7 % 6; t++) p.Rect(x - t / 3, (int)h - 9 - x * 7 % 6 + t, t / 3 * 2 + 1, 1, Pix.C(0x211C44));
                }
            return p;
        }

        bool ScreenOn { get { return Screen == Screen.Coding || Screen == Screen.Launch || OnComputer || (Screen == Screen.Naming && namingApp); } }

        void DrawComputer(Pix p)
        {
            p.OX = p.OY = 0; p.Blit(Wallpaper(), 0, 0);
            if (Screen == Screen.Coding) { DrawStudio(p); TopBar(p); return; }
            TopBar(p);
            if (Screen == Screen.Launch) { DrawStorePage(p); return; }
            if (Screen == Screen.Naming) { Window(p, 120, 84, 240, 92, "New app: the name"); p.TextC("What's it called?", 240, 108, Slate); p.Soft(150, 120, 180, 24, White, SlateSoft); string s = typing + ((int)(Clock * 2) % 2 == 0 ? "_" : " "); p.Text(s, 240 - Pix.Width(typing + "_"), 125, Slate, 2); p.TextC("Enter: done    Esc: back", 240, 155, SlateSoft); return; }
            if (Icons) DrawDesktop(p); else { DrawWindow(p); Taskbar(p); }
        }

        string TimeText { get { int m = (int)(Hour * 6) * 10, h = m / 60 % 24; return (h % 12 == 0 ? 12 : h % 12) + ":" + (m % 60).ToString("00") + (h < 12 ? " am" : " pm"); } }

        void TopBar(Pix p)
        {
            p.RectA(0, 0, ViewW, 13, Pix.C(0x14183A), 0.86f); p.RectA(0, 13, ViewW, 1, White, 0.12f); Symbol(p, "Bolt", 5, 2, 1, Gold); p.Text(Company, 19, 3, White); p.TextC(DateText + "   " + TimeText, ViewW / 2, 3, White);
            int x = ViewW - 6; string cash = Money(Cash); p.TextR(cash, x, 3, Cash < 0 ? Red : Gold); x -= Pix.Width(cash) + 26;
            x -= 14; Wave(p, x, 2, 30, 9, 1); x -= 14; // your focus
            for (int i = 0; i < 3; i++) p.Rect(x + i * 3, 9 - i * 3, 2, 2 + i * 3, White);
            if (Bugs.Count > 0) { string t = Bugs.Count.ToString(); x -= 10 + Pix.Width(t); p.Text(t, x, 3, Red); p.Blit(Art.Bug(0, (int)(Clock * 6) % 2), x - 13, 2); }
        }

        void DrawDesktop(Pix p)
        {
            // What you're building
            p.RectA(56, 22, 232, 50, Navy, 0.78f); p.RectA(56, 22, 232, 1, White, 0.25f);
            if (Project != null)
            {
                AppIcon(p, Project, 63, 30, 2); p.Text(Project.Name, 102, 28, White); p.TextR((int)(Project.Done * 100) + "%", 280, 28, Project.Done >= 1 ? Gold : Mint); ProjectBar(p, 102, 41, 178, 7);
                p.Text(Phases[PhaseOf(Project)] + (Changes.Count > 0 ? ". " + Changes.Count + " to check from your AI" : ""), 102, 54, Changes.Count > 0 ? Sky : Dim);
            }
            else { p.Text("Nothing in the studio", 66, 34, White); p.Text(Data.Kinds[Hot].Name + "s are hot this week. Start one?", 66, 50, Dim); }
            p.RectA(296, 22, 128, 50, Navy, 0.78f); p.RectA(296, 22, 128, 1, White, 0.25f); p.Text(Big(TotalUsers) + " users", 303, 28, White); IncomeChart(p, 303, 40, 114, 26, false);

            for (int i = 0; i < Menu.Options.Count; i++)
            {
                var o = Menu.Options[i]; var q = RowRect(i); bool on = i == Menu.Selected; int c = Pix.C(IconColors[o.Icon]), x = q.X + 18, y = q.Y + 4 - (on ? 1 + (int)(Math.Abs(Math.Sin(Clock * 5)) * 2) : 0);
                if (on) { p.RectA(q.X, q.Y, q.Width, q.Height, White, 0.22f); p.RectA(q.X, q.Y, q.Width, 1, White, 0.4f); }
                p.RectA(x + 1, q.Y + 34, 30, 3, Navy, 0.4f); Tile(p, x, y, 32, o.Enabled ? c : Pix.C(0x6A6C86)); int gy = y + (Symbols[o.Icon].Length < 12 ? 6 : 4); Symbol(p, o.Icon, x + 4, gy + 1, 2, Pix.Dark(o.Enabled ? c : Pix.C(0x6A6C86), 0.4f)); Symbol(p, o.Icon, x + 4, gy, 2, o.Enabled ? White : Pix.C(0xB5B6CC));
                p.TextO(o.Short, q.X + 34 - Pix.Width(o.Short) / 2, q.Y + 41, White, Navy, 1);
                if (o.Icon == "robot" && Changes.Count > 0) { p.Oval(x + 30, y + 2, 6, 6, Red); p.TextC(Changes.Count.ToString(), x + 31, y - 1, White); }
                string step = o.Icon == "robot" ? "ai" : o.Icon == "bag" ? "shop" : o.Icon == "people" ? "hire" : o.Icon; if ((step == "news" || step == "ai" || step == "shop" || step == "hire" || step == "office") && IsNew(step) && !(step == "ai" && Changes.Count > 0)) { p.Soft(x + 18, y - 3, 23, 11, Cyan, Navy); p.TextC("New", x + 30, y - 1, Navy); }
                if (o.Icon == "rocket" && CanLaunch) { p.Oval(x + 30, y + 2, 5, 5, Mint); p.TextC("!", x + 31, y - 1, Navy); }
            }
            var s = Menu.Options[Menu.Selected]; p.RectA(56, 206, 368, 40, Navy, 0.82f); p.RectA(56, 206, 368, 1, White, 0.25f); p.Text(s.Label, 66, 213, s.Enabled ? White : Dim); if (s.Right != "") p.TextR(s.Right, 414, 213, Gold); p.Text(s.Info, 66, 228, Dim);
            p.TextC("Arrows: move   E: open   Esc: get up", ViewW / 2, 254, Pix.C(0xC9C4E4));
        }

        void IncomeChart(Pix p, int x, int y, int w, int h, bool labels)
        {
            var days = new List<int>(Past); days.Add(DayIncome); int max = 100; foreach (int d in days) max = Math.Max(max, d); int n = Math.Max(days.Count, 10), bw = Math.Max(3, w / n);
            p.Rect(x, y + h - 1, w, 1, NavyLine);
            for (int i = 0; i < days.Count; i++) { int bh = Math.Max(1, (int)((h - 2L) * days[i] / max)); int c = i == days.Count - 1 ? Gold : Mint; p.Rect(x + i * bw, y + h - 1 - bh, bw - 1, bh, c); p.Rect(x + i * bw, y + h - 1 - bh, bw - 1, 1, Pix.Light(c, 0.5f)); }
            if (labels) p.Text("Best day " + Money(max), x, y - 11, Dim);
        }

        // ------------------------------------------------------------ windows

        static void Window(Pix p, int x, int y, int w, int h, string title)
        {
            p.RectA(x + 3, y + 4, w, h, Navy, 0.45f); p.Soft(x, y, w, h, Paper, Navy); p.Rect(x + 1, y + 1, w - 2, 17, NavyLight); p.Rect(x + 2, y + 1, w - 4, 1, NavyLine); p.Rect(x + 1, y + 18, w - 2, 1, NavyLine);
            for (int i = 0; i < 3; i++) p.Oval(x + 9 + i * 8, y + 9, 2, 2, new[] { Red, Gold, Mint }[i]); p.Text(title, x + 34, y + 6, White);
        }

        string TaskIcon { get { switch (Menu.Id) { case "launch": return "rocket"; case "agents": case "rent": case "review": return "robot"; case "shop": return "bag"; case "hire": case "contacts": return "people"; case "apps": return "chart"; case "money": return "coin"; case "news": return "news"; case "move": return "office"; } return "code"; } }

        void Taskbar(Pix p)
        {
            string[] all = { "code", "rocket", "robot", "chart", "news", "bag", "people", "coin", "office" }; int x = ViewW / 2 - all.Length * 11; p.RectA(x - 5, 249, all.Length * 22 + 8, 20, Navy, 0.75f); string now = TaskIcon;
            foreach (var s in all) { bool on = s == now; Tile(p, x, on ? 249 : 251, 16, Pix.C(IconColors[s])); Symbol(p, s, x + 2, (on ? 251 : 253) + (Symbols[s].Length < 12 ? 1 : 0), 1, White); if (on) p.Rect(x + 5, 267, 6, 1, White); x += 22; }
        }

        void DrawWindow(Pix p)
        {
            var r = MenuRect(); Window(p, r.X, r.Y, r.Width, r.Height, Menu.Title); int step = Array.IndexOf(PlanSteps, Menu.Id), top = r.Y + 26;
            if (step >= 0) for (int i = 0; i < 6; i++) p.Oval(r.Right - 52 + i * 8, r.Y + 9, i == step ? 3 : 2, i == step ? 3 : 2, i <= step ? Gold : NavyLine);
            if (Menu.Id == "money") { p.Soft(r.X + 9, r.Y + 24, r.Width - 18, 58, Navy, NavyLine); IncomeChart(p, r.X + 16, r.Y + 39, r.Width - 32, 38, true); top += 62; }
            if (Menu.Id == "review" && Changes.Count > 0) DrawReview(p, r);
            else { var t = TextLines(); for (int i = 0; i < t.Count; i++) p.Text(t[i], r.X + 14, top + i * Pix.LineHeight, Slate); }
            for (int i = 0; i < Visible; i++)
            {
                var o = Menu.Options[i + Menu.Scroll]; var q = RowRect(i); bool on = i + Menu.Scroll == Menu.Selected; int left = q.X + 7;
                if (on) { p.Rect(q.X + 1, q.Y, q.Width - 2, q.Height, o.Enabled ? Blue : PaperDark); p.Rect(q.X, q.Y + 1, q.Width, q.Height - 2, o.Enabled ? Blue : PaperDark); }
                int c = !o.Enabled ? Pix.C(0xA9A8C4) : on ? White : Slate;
                if (o.Tick >= 0) { p.Soft(left, q.Y + 2, 10, 10, o.Tick == 1 ? Mint : White, Slate); if (o.Tick == 1) { p.Line(left + 2, q.Y + 6, left + 4, q.Y + 8, Slate); p.Line(left + 4, q.Y + 8, left + 7, q.Y + 4, Slate); } left += 15; }
                if (o.Color != 0) { Robot(p, left, q.Y + 1, Pix.C(o.Color), Clock + i); left += 18; }
                if (Menu.Id == "kind" && i < Data.Kinds.Length) { Tile(p, left, q.Y - 1, 16, o.Enabled ? Pix.C(Data.Colors[(i * 3 + 2) % 8]) : PaperDark); Symbol(p, Data.IconNames[new[] { 2, 1, 6, 0, 5, 4 }[i]], left + 3, q.Y + 2, 1, White); left += 21; }
                p.Text(o.Label, left, q.Y + 3, c); if (o.Right != "") p.TextR(o.Right, q.Right - 7, q.Y + 3, !o.Enabled ? c : on ? Pix.C(0xDDE8FF) : o.Right.StartsWith("Hot") ? Pix.C(0xD8483F) : SlateSoft);
            }
            if (Menu.Scroll > 0) for (int i = 0; i < 4; i++) p.Rect(r.Right - 11 - i, r.Y + MenuTop - 5 + i, 1 + i * 2, 1, Slate); if (Menu.Scroll + Rows < Menu.Options.Count) for (int i = 0; i < 4; i++) p.Rect(r.Right - 11 - i, r.Y + MenuTop + Visible * RowH + 3 - i, 1 + i * 2, 1, Slate);
            if (FootLines > 0) { int fy = r.Y + MenuTop + Visible * RowH + 5; p.Rect(r.X + 10, fy - 2, r.Width - 20, 1, PaperDark); var info = Pix.Wrap(Menu.Options[Menu.Selected].Info, r.Width - 28); for (int i = 0; i < Math.Min(FootLines, info.Count); i++) p.Text(info[i], r.X + 14, fy + 2 + i * Pix.LineHeight, SlateSoft); }
            if (Menu.Id == "hire" || Menu.Id == "contacts") { DrawApplicant(p, r.Right + 14, 54); return; }
            if (Array.IndexOf(WithPhone, Menu.Id) < 0) return;
            // The phone shows what you're pointing at
            App a = Menu.Id == "launch" ? Project : Menu.Id == "apps" ? (Menu.Selected < Live.Count ? Live[Menu.Selected] : null) : Draft; if (a == null) return;
            if (Menu.Id == "kind" && Menu.Selected < Data.Kinds.Length) a = new App { Name = Data.Kinds[Menu.Selected].Name, Kind = Menu.Selected, Color = Draft.Color, Icon = Draft.Icon };
            if (Menu.Id == "model" && Menu.Selected < 3) a = new App { Name = Draft.Name, Kind = Draft.Kind, Color = Draft.Color, Icon = Draft.Icon, Features = Draft.Features, Model = Menu.Selected };
            if (a.Name == "") a.Name = Draft.Info.Name;
            float done = Menu.Id == "launch" ? a.Done : step >= 0 && step < 4 && Menu.Id != "kind" ? 0.62f + 0.4f * (float)Math.Abs(Math.Sin(Clock * 0.6)) : 1.2f;
            int px = r.Right + 22, py = 50; Phone(p, px, py, a, done);
            if (Menu.Id == "look" || Menu.Id == "name") { AppIcon(p, a, px + 26, 22 - 3, 2); } else p.TextO(Fit(a.Name, 100), px + 42 - Pix.Width(Fit(a.Name, 100)) / 2, 36, White, Navy, 1);
            p.TextO(Data.Models[a.Model].Name, px + 42 - Pix.Width(Data.Models[a.Model].Name) / 2, 206, Pix.C(0xD8D2F0), Navy, 1);
        }

        void DrawReview(Pix p, Rectangle r)
        {
            var c = Changes[0]; var t = Data.Ais[c.Tier]; int x = r.X + 12, y = r.Y + 23; Robot(p, x, y + 1, Pix.C(t.Color), Clock); p.Text(t.Name + " was asked to:", x + 19, y + 3, SlateSoft); p.TextR(Changes.Count + " to check", r.Right - 12, y + 3, SlateSoft);
            p.Text(c.What.Title, x + 19, y + 15, Slate); p.Text(c.What.Title, x + 20, y + 15, Slate);
            p.Soft(x, y + 29, r.Width - 24, 36, Navy, NavyLine); p.Text("41   {", x + 6, y + 33, Dim); p.Rect(x + 2, y + 42, r.Width - 28, 11, Pix.C(0x1F4A48)); p.Text("42 +", x + 6, y + 44, Mint); Code(p, c.Wrong ? c.What.Bad : c.What.Good, x + 34, y + 44, 999); p.Text("43   }", x + 6, y + 55, Dim);
            if (c.Tier == 2 && c.Wrong) p.Text("\"I'm not sure about this one.\"", x + 80, y + 55, Pix.C(t.Color));
            var l = Pix.Wrap(ReviewText == "" ? "Does the green line do what it was asked to do?" : ReviewText, r.Width - 28); for (int i = 0; i < Math.Min(2, l.Count); i++) p.Text(l[i], x + 2, y + 71 + i * Pix.LineHeight, ReviewText == "" ? SlateSoft : ReviewGood ? Pix.C(0x2E8B57) : Pix.C(0xC8403C));
        }

        // ------------------------------------------------------------- studio

        static readonly HashSet<string> Words = new HashSet<string> { "import", "from", "const", "let", "async", "function", "export", "await", "return", "if", "for", "of", "new", "while", "true", "false", "null", "test", "expect" };

        // One line of code in colours. count: how many letters have been typed.
        static int Code(Pix p, string s, int x, int y, int count)
        {
            int i = 0;
            while (i < s.Length && i < count)
            {
                int j = i, c = Pix.C(0xE6E9FF);
                if (s[i] == '/' && i + 1 < s.Length && s[i + 1] == '/') { j = s.Length; c = Pix.C(0x7480B8); }
                else if (s[i] == '"') { j = s.IndexOf('"', i + 1); j = j < 0 ? s.Length : j + 1; c = Gold; }
                else if (char.IsLetter(s[i])) { while (j < s.Length && char.IsLetterOrDigit(s[j])) j++; string w = s.Substring(i, j - i); c = Words.Contains(w) ? Pink : j < s.Length && s[j] == '(' ? Sky : c; }
                else if (char.IsDigit(s[i])) { while (j < s.Length && char.IsDigit(s[j])) j++; c = Pix.C(0xC3A6FF); }
                else { j++; c = Dim; }
                string part = s.Substring(i, Math.Min(j, count) - i); p.Text(part, x, y, c); x += Pix.Width(part) + 1; if (part == " ") x += 1; i = j;
            }
            return x;
        }

        void DrawStudio(Pix p)
        {
            var a = Project; int ox = MissFlash > 0.5f ? (int)(Math.Sin(Clock * 80) * 2) : 0;
            p.Rect(0, 13, ViewW, ViewH - 13, Navy); p.OX = ox;
            // Tab and the five steps
            p.Rect(-4, 14, ViewW + 8, 16, NavyLight); AppIcon(p, a, 3, 14, 1); p.Text(Fit(a.Name, 100), 23, 19, White); int sx = ViewW - 8, phase = PhaseOf(a); for (int i = 4; i >= 0; i--) sx -= Pix.Width(Phases[i]) + 26;
            for (int i = 0; i < 5; i++)
            {
                bool past = i < phase, now = i == phase; p.Oval(sx + 14, 22, 4, 4, past ? Mint : now ? Gold : NavyLine); if (past) { p.Line(sx + 12, 22, sx + 13, 23, Navy); p.Line(sx + 13, 23, sx + 16, 20, Navy); } p.Text(Phases[i], sx + 22, 19, past ? Mint : now ? White : Dim); if (now) p.Rect(sx + 22, 28, Pix.Width(Phases[i]), 2, Gold); sx += Pix.Width(Phases[i]) + 26;
            }

            // Left: files, and who is working
            p.Rect(-4, 30, 90, 227, Pix.C(0x232A4E)); p.Rect(86, 30, 1, 227, NavyLine); p.Text("FILES", 6, 35, Dim); int y = 47;
            var files = new List<string> { "app" }; for (int i = 0; i < 5; i++) if (a.Has(i)) files.Add(Camel(a.Info.Features[i].Name)); files.Add("tests");
            for (int i = 0; i < files.Count; i++)
            {
                float at = 1.2f * (i + 1) / files.Count; bool done = a.Done >= at - 0.001f, now = !done && a.Done >= 1.2f * i / files.Count; if (now) p.Rect(-4, y - 2, 90, 11, NavyLine);
                p.Rect(6, y, 5, 7, done ? Mint : now ? Gold : NavyLine); p.Rect(9, y, 2, 2, Pix.C(0x232A4E)); p.Text(Fit(files[i] + ".ts", 68), 15, y, done ? Pix.C(0xC9D2FF) : now ? White : Dim); y += 11;
            }
            y += 5; p.Text("WORKING", 6, y, Dim); y += 12; p.Oval(8, y + 3, 2, 2, Mint); p.Text("You", 15, y, White); y += 11;
            foreach (var s in Team) if (s.Here && y < 212) { bool on = s.AtDesk || s.Info.Hunts; p.Oval(8, y + 3, 2, 2, on ? Mint : Dim); p.Text(s.Info.Name + (s.Info.Hunts ? ", hunting" : ""), 15, y, on ? White : Dim); y += 11; }
            foreach (var g in Agents) if (y < 218) { Robot(p, 2, y - 3, Pix.C(g.Info.Color), Clock + y); p.Text(g.Info.Name + (Changes.Count >= Agents.Count * Data.AgentQueue ? " waits" : ""), 18, y, White); y += 14; }
            p.Text("Level " + Level, 6, 236, White); Bar(p, 6, 247, 74, 6, Xp / XpNeeded, Violet);

            // Middle: the code types itself as you work
            var lines = CodeOf(a); int total = 0; foreach (var l in lines) total += l.Length + 1; int left = (int)Shown, line = 0; line += left / total * lines.Count; left %= total; int k = 0; while (left > lines[k].Length) { left -= lines[k].Length + 1; k++; } line += k;
            for (int i = 0; i < 12; i++)
            {
                int n = line - Math.Min(line, 10) + i; if (n > line) break; string s = lines[n % lines.Count]; int ly = 36 + i * 11; if (n == line) p.Rect(87, ly - 2, 280, 11, Pix.C(0x262D54));
                p.TextR((n + 1).ToString(), 106, ly, n == line ? Gold : Pix.C(0x4A5590)); int end = Code(p, s, 112, ly, n == line ? left : 999); if (n == line && (Clock * 3 % 1 < 0.6f || HitFlash > 0)) p.Rect(end, ly - 1, 2, 9, White);
            }
            for (int i = 0; i < Math.Min(7, Bugs.Count); i++) { float t = Clock * (13 + i * 3) + i * 97; int bx = 95 + (int)(t % 258), by = 44 + i * 37 % 112 + (int)(5 * Math.Sin(t * 0.2)); p.Blit(Art.Bug(Bugs[i].Look, (int)(Clock * 10 + i) % 2), bx, by); }

            // The line where the blocks go past
            p.Rect(87, 170, 281, 1, NavyLine); p.Rect(87, 171, 281, 46, Pix.C(0x161A34)); int hx = (int)(LaneX + HitX), ty = (int)LaneY, good = (int)GoodRange; if (InZone) for (int j = 0; j < 46; j++) p.RectA(87, 171 + j, 281, 1, Neon, 0.05f + 0.2f * j / 46); Wave(p, 88, ty - 15, 279, 31, 0.4f); 
            int gl = HitFlash > 0 ? (LastHitGood == 2 ? Gold : Mint) : MissFlash > 0 ? Red : Sky; p.RectA(hx - good, ty - 14, good * 2 + 1, 29, gl, 0.22f + 0.4f * Math.Max(HitFlash, MissFlash)); p.Rect(hx, ty - 17, 1, 35, gl); p.Rect(hx - 1, ty - 18, 3, 2, gl); p.Rect(hx - 1, ty + 17, 3, 2, gl);
            foreach (var n in Notes)
            {
                int nx = (int)(LaneX + n.X); int tw = n.Red ? 17 : Math.Max(17, Pix.Width(n.Text) + 8 | 1); if (nx + tw / 2 > 366 || nx - tw / 2 < 88) continue;
                if (n.Red) { p.Soft(nx - 8, ty - 8, 17, 17, Pix.C(0xB8374A), Ink); p.Blit(Art.Bug(0, (int)(Clock * 10) % 2), nx - 5, ty - 4); } else { p.Soft(nx - tw / 2, ty - 8, tw, 17, Pix.C(0x3FA36B), Ink); p.TextC(n.Text, nx + 1, ty - 3, White); }
            }
            p.TextO("Focus: " + FocusText.ToLower(), 93, 207, FocusColor, Pix.C(0x161A34), 1);
            if (HitFlash > 0.35f) { string t = LastHitGood == 2 ? "Perfect!" : "Good"; p.TextO(t, hx - Pix.Width(t) / 2, ty - 29 - (int)((1 - HitFlash) * 6), LastHitGood == 2 ? Gold : Mint, Ink, 1); }
            if (Combo > 1) { string t = "x" + Multiplier.ToString("0.0", CultureInfo.InvariantCulture); p.TextO(t, 362 - Pix.Width(t) * 2, 174, Combo >= 20 ? Gold : White, Ink, 2); p.TextR(Combo + " in a row", 362, 207, Dim); } else p.TextR("Space on green. Leave the red.", 362, 207, Dim);

            // Below: the terminal
            p.Rect(87, 217, 281, 40, Pix.C(0x10132A)); p.Rect(87, 217, 281, 1, NavyLine); int from = Math.Max(0, Log.Count - 3); for (int i = from; i < Log.Count; i++) p.Text(Fit(Log[i].Text, 270), 93, 221 + (i - from) * 11, Log[i].Color);

            // Right: the app on a phone
            p.Rect(368, 30, 116, 227, Pix.C(0x232A4E)); p.Rect(367, 30, 1, 227, NavyLine); Phone(p, 382, 35, a, a.Done); p.TextC((int)(a.Done * 100) + "%", 424, 191, a.Done >= 1 ? Gold : Mint); ProjectBar(p, 378, 202, 92, 7);
            if (Changes.Count > 0) { p.Soft(374, 215, 100, 26, Pix.C(0x24506B), Sky); Robot(p, 379, 221, Pix.C(Data.Ais[Changes[0].Tier].Color), Clock); p.Text(Changes.Count + " new pieces", 396, 219, White); p.Text("of AI code", 396, 229, Sky); }
            else p.TextC(a.Done < Data.LaunchFrom ? "Launch from 60%" : a.Done < 1 ? "Rough, but it runs" : a.Done < Data.PolishTo ? "Ready. Testing.." : "Perfect!", 424, 219, Dim);

            p.OX = 0; p.Rect(0, 257, ViewW, 13, Bugs.Count >= 6 ? Pix.C(0xB03A4A) : Pix.C(0x3A62C8)); p.Text(Bugs.Count == 0 ? "No problems" : Bugs.Count + (Bugs.Count == 1 ? " problem" : " problems"), 6, 260, White); p.TextC(Data.ComputerNames[Own("computer")], ViewW / 2, 260, White); p.TextR("E: back to the desktop", ViewW - 6, 260, White);
        }

        // -------------------------------------------------------------- phone

        static readonly Pix glass = new Pix(76, 134);

        // An app on a phone, 84 x 150. Parts that aren't built yet are only outlines.
        void Phone(Pix p, int x, int y, App a, float done)
        {
            p.RectA(x + 3, y + 4, 84, 150, Pix.C(0x0C0F22), 0.5f); p.Rect(x + 3, y, 78, 150, Ink); p.Rect(x + 1, y + 1, 82, 148, Ink); p.Rect(x, y + 3, 84, 144, Ink); p.Rect(x + 3, y + 1, 78, 1, SlateSoft); p.Rect(x + 1, y + 4, 1, 142, Pix.C(0x5B4E6E)); p.Rect(x + 84, y + 34, 1, 14, Ink);
            var g = glass; int c = Pix.C(Data.Colors[a.Color]), dark = Pix.Dark(c, 0.55f), W = 76; g.Clear(a.Kind == 5 || a.Kind == 3 ? Pix.C(0x17162E) : Pix.C(0xF7F5FC));
            Action<float, int, int, int, int, Action> part = (at, bx, by, bw, bh, draw) =>
            {
                if (done >= at) { draw(); if (done - at < 0.02f) g.Frame(bx - 1, by - 1, bw + 2, bh + 2, Gold); return; }
                int l = Pix.C(a.Kind == 5 || a.Kind == 3 ? 0x4A4E7C : 0xB9B8D2); for (int i = 0; i < bw; i += 3) { g.Dot(bx + i, by, l); g.Dot(bx + i, by + bh - 1, l); } for (int i = 0; i < bh; i += 3) { g.Dot(bx, by + i, l); g.Dot(bx + bw - 1, by + i, l); } if (bw > 12 && bh > 12) { g.Line(bx, by, bx + bw - 1, by + bh - 1, Pix.Mix(g.P[0], l, 0.4f)); g.Line(bx + bw - 1, by, bx, by + bh - 1, Pix.Mix(g.P[0], l, 0.4f)); }
            };
            Action<int, int, int, int> pill = (bx, by, bw, col) => { g.Rect(bx + 1, by, bw - 2, 7, col); g.Rect(bx, by + 1, bw, 5, col); };
            int f = a.Features == 0 ? 31 : a.Features; Func<int, bool> has = i => (f >> i & 1) == 1;
            float t = Clock; int grey = Pix.C(0xD5D2E4), mid = Pix.C(0x9C9ABB);
            switch (a.Kind)
            {
                case 0: // a little game that plays itself
                    part(0.06f, 0, 10, W, 84, () => { for (int j = 0; j < 84; j++) g.Rect(0, 10 + j, W, 1, Pix.Mix(Pix.Light(c, 0.35f), Pix.C(0xFFF2C8), j / 6 * 6 / 84f)); g.Oval(58, 26, 7, 7, Pix.C(0xFFF7D0)); for (int i = 0; i < W; i++) { int h = (int)(12 + 6 * Math.Sin((i + t * 9) * 0.09)); g.Rect(i, 94 - h - 8, 1, h + 8, Pix.Mix(c, White, 0.45f)); } });
                    part(0.2f, 0, 82, W, 12, () => { g.Rect(0, 82, W, 12, Pix.C(0x6CB04F)); g.Rect(0, 82, W, 2, Pix.C(0xA9DC6C)); for (int i = 0; i < 6; i++) g.Rect((int)(i * 16 - t * 26 % 16), 87, 7, 2, Pix.C(0x4C8F45)); });
                    part(0.34f, 18, 62, 12, 20, () => { double jump = Math.Abs(Math.Sin(t * 3)) * 18; int hy = 70 - (int)jump; g.Soft(17, hy, 13, 12, c, Ink); g.Rect(24, hy + 3, 2, 3, White); g.Rect(27, hy + 3, 2, 3, White); g.Dot(25, hy + 4, Ink); g.Dot(28, hy + 4, Ink); g.Rect(19, hy + 11, 3, 2, Ink); g.Rect(25, hy + 11, 3, 2, Ink); });
                    part(0.5f, 40, 48, 30, 10, () => { for (int i = 0; i < 3; i++) { int cx = 40 + (int)((i * 30 - t * 26 % 90 + 180) % 90) - 6; g.Oval(cx, 52 + (int)(2 * Math.Sin(t * 4 + i)), 3, 4, Gold); g.Rect(cx, 50, 1, 4, Pix.C(0xC98A2E)); } int e = (int)(110 - t * 26 % 130); g.Soft(e, 73, 10, 9, Pix.C(0x7B4FA8), Ink); g.Dot(e + 3, 76, White); g.Dot(e + 6, 76, White); });
                    part(0.62f, 3, 13, 40, 9, () => { pill(3, 13, 38, Ink); g.Text(((int)(t * 37) % 10000).ToString("0000"), 8, 13, Gold); });
                    int by0 = 98; string[] gl = { "Daily gift", "Battle!", "Skins", "Boss", "Top 100" }; float gat = 0.7f; for (int i = 0; i < 5; i++) if (has(i) && by0 < 128) { int q = by0, z = i; part(gat, 4, q, 68, 10, () => { g.Soft(4, q, 68, 10, z % 2 == 0 ? c : Pix.C(0x3F82D6), dark); g.TextC(gl[z], 38, q + 1, White); }); by0 += 12; gat += 0.09f; }
                    break;
                case 1:
                    part(0.05f, 0, 9, W, 14, () => { g.Rect(0, 9, W, 14, c); g.Text(Fit(a.Name, 68), 4, 12, White); });
                    part(0.18f, 4, 26, 68, 9, () => { pill(4, 27, 68, grey); g.Text("Hungry?", 9, 27, mid); });
                    string[] dish = { "Noodles", "Burger", "Sushi" }; for (int i = 0; i < 3; i++) { int q = 38 + i * 19, z = i; part(0.3f + i * 0.13f, 4, q, 68, 17, () => { g.Soft(4, q, 68, 17, White, grey); int d = new[] { 0xE9B02E, 0xB8653A, 0x4FA85A }[z]; g.Oval(13, q + 9, 7, 4, Pix.C(0xE6E1F2)); g.Oval(13, q + 7, 5, 4, Pix.C(d)); g.Oval(12, q + 5, 2, 1, Pix.Light(Pix.C(d), 0.6f)); g.Text(dish[z], 24, q + 2, Slate); g.Text("$" + (8 + z * 3), 24, q + 10 - 1, c); if (z == 0 && has(2)) { pill(50, q + 8, 19, Mint); g.Text("Again", 50, q + 8, Slate); } if (z == 1 && has(3)) g.Oval(64, q + 5, 3, 3, Pix.C(0x4FA85A)); }); }
                    part(0.72f, 4, 97, 68, 34, () =>
                    {
                        g.Soft(4, 97, 68, 34, Pix.C(0xDDEBD0), grey); g.Rect(5, 110, 66, 4, White); g.Rect(28, 98, 4, 32, White); g.Rect(54, 98, 4, 32, White); g.Rect(34, 99, 16, 9, Pix.C(0xBFD8F0)); float u = t * 0.25f % 1; int mx = 10 + (int)(u * 54), my = 111 - (has(4) ? 6 + (int)(2 * Math.Sin(t * 8)) : 0);
                        g.Rect(10, 111, Math.Max(1, mx - 10), 2, c); g.Oval(66, 109, 3, 3, Pix.C(0xE4574F)); g.Soft(mx - 3, my - 3, 8, 6, c, Ink); if (has(4)) { g.Rect(mx - 6, my - 5, 5, 1, Ink); g.Rect(mx + 3, my - 5, 5, 1, Ink); } g.Text(has(0) ? (int)(9 - u * 8) + " min" : "On its way", 8, 119, Slate); if (has(1)) for (int i = 0; i < 3; i++) g.Oval(50 + i * 7, 124, 3, 3, Pix.C(Data.Colors[i * 2]));
                    });
                    break;
                case 2:
                    part(0.05f, 0, 9, W, 14, () => { g.Rect(0, 9, W, 14, c); g.Oval(9, 16, 5, 5, Pix.C(0xF9D2A8)); g.Rect(5, 11, 9, 3, Pix.C(0x42293A)); g.Text(has(2) ? "The gang" : "Mum", 18, 12, White); if (has(0)) { g.Rect(60, 13, 7, 6, White); g.Rect(68, 15, 1, 2, White); g.Rect(69, 14, 1, 4, White); g.Rect(70, 13, 1, 6, White); } });
                    string[] say = { "Hey! You up?", "Always", "Look at this", has(4) ? "Hola! (Hi!)" : "No way!!" };
                    for (int i = 0; i < 4; i++) { int z = i, q = 27 + i * 17 + (i > 2 && has(1) ? 14 : 0), bw = Pix.Width(say[i]) + 10; bool me = i % 2 == 1; part(0.2f + i * 0.14f, me ? 73 - bw : 3, q, bw, 13, () => { int bx = me ? 73 - bw : 3; g.Rect(bx + 2, q, bw - 4, 13, me ? c : grey); g.Rect(bx, q + 2, bw, 9, me ? c : grey); g.Rect(bx + 1, q + 1, bw - 2, 11, me ? c : grey); g.Rect(me ? 72 : 2, q + 10, 3, 3, me ? c : grey); g.Text(say[z], bx + 5, q + 3, me ? White : Slate); }); }
                    if (has(1)) part(0.68f, 6, 75, 16, 14, () => { int b = (int)(Math.Abs(Math.Sin(t * 4)) * 2); Symbol(g, "Cat", 8, 76 - b, 1, Pix.C(0xF08A3C)); g.Dot(11, 81 - b, Ink); g.Dot(14, 81 - b, Ink); });
                    part(0.8f, 3, 112, 34, 7, () => { for (int i = 0; i < 3; i++) g.Oval(7 + i * 5, 114 - (int)(Math.Max(0, Math.Sin(t * 6 - i)) * 3), 1.5f, 1.5f, mid); if (has(3)) { g.Oval(68, 113, 4, 4, mid); g.Rect(68, 111, 1, 3, White); } });
                    part(0.9f, 3, 121, 70, 10, () => { pill(3, 122, 58, grey); g.Text("Message", 8, 122, mid); g.Oval(68, 125, 4, 4, c); g.Rect(67, 124, 3, 1, White); });
                    break;
                case 3:
                    part(0.05f, 0, 9, W, 12, () => { g.TextC(Fit(a.Name, 72), W / 2, 12, White); });
                    part(0.18f, 20, 24, 36, 36, () => { for (int j = 4; j >= 0; j--) g.Oval(38, 42, 9 + j * 2 + (float)Math.Sin(t * 3 + j) * 1.5f, 9 + j * 2 + (float)Math.Cos(t * 2.6 + j) * 1.5f, Pix.Mix(Pix.C(0x17162E), j == 0 ? White : c, 0.95f - j * 0.17f)); g.Rect(34, 39, 2, 4 - (t % 3.3f < 0.12f ? 3 : 0), Slate); g.Rect(41, 39, 2, 4 - (t % 3.3f < 0.12f ? 3 : 0), Slate); });
                    part(0.36f, 14, 66, 59, 12, () => { g.Rect(16, 66, 55, 12, c); g.Rect(14, 68, 59, 8, c); g.Text(has(1) ? "Teach me!" : "Plan a trip", 19, 68, White); });
                    string ans = has(3) ? "Sure! You like short tests, so here is a fun one:" : "Of course! Here is a plan with three easy steps:"; part(0.52f, 4, 82, 66, 33, () => { int n = (int)(t * 14) % (ans.Length + 40); var l = Pix.Wrap(ans.Substring(0, Math.Min(n, ans.Length)), 68); for (int i = 0; i < Math.Min(3, l.Count); i++) g.Text(l[i], 5, 83 + i * 10, Pix.C(0xD6D9FF)); });
                    if (has(2)) part(0.75f, 52, 98, 20, 16, () => { g.Rect(52, 98, 20, 16, Sky); g.Oval(66, 102, 2, 2, Gold); for (int i = 0; i < 20; i++) g.Rect(52 + i, 110 - (int)(4 * Math.Abs(Math.Sin(i * 0.35))), 1, 4 + (int)(4 * Math.Abs(Math.Sin(i * 0.35))), Pix.C(0x4FA85A)); });
                    part(0.88f, 3, 120, 70, 11, () => { pill(3, 122, 56, NavyLine); g.Text(has(4) ? "Ask (offline)" : "Ask me..", 8, 122, Dim); g.Oval(67, 125, 5, 5, c); if (has(0)) for (int i = 0; i < 3; i++) { int h = 1 + (int)(3 * Math.Abs(Math.Sin(t * 7 + i))); g.Rect(65 + i * 2, 125 - h / 2, 1, h, White); } else g.Rect(66, 123, 1, 5, White); });
                    break;
                case 4:
                    part(0.05f, 0, 9, W, 12, () => g.Text(Fit("Hi, Anna", 60), 5, 12, Slate));
                    part(0.18f, 4, 22, 68, 30, () => { for (int j = 0; j < 30; j++) g.Rect(j == 0 || j == 29 ? 5 : 4, 22 + j, j == 0 || j == 29 ? 66 : 68, 1, Pix.Mix(Pix.Light(c, 0.2f), Pix.Dark(c, 0.3f), j / 30f)); g.Text("You have", 9, 25, Pix.Light(c, 0.7f)); g.Text("$1," + (200 + (int)(t * 2) % 90), 9, 35, White, 2); });
                    part(0.4f, 4, 56, 68, 30, () => { g.Soft(4, 56, 68, 30, White, grey); for (int i = 0; i < 7; i++) { int h = 6 + (int)((i * 37 % 17) * Math.Min(1, (t * 0.7 + 1) % 5)); if (h > 23) h = 23; g.Rect(9 + i * 9, 83 - h, 6, h, i == 5 ? c : Pix.Mix(c, White, 0.6f)); } });
                    string[] pay = { has(0) ? "Pizza, split" : "Pizza", has(1) ? "To holiday" : "Bus", has(3) ? "Blocked!" : "Books" }; for (int i = 0; i < 3; i++) { int z = i, q = 90 + i * 13; part(0.55f + i * 0.14f, 4, q, 68, 11, () => { g.Oval(8, q + 4, 3, 3, Pix.C(Data.Colors[(z * 3 + 1) % 8])); g.Text(pay[z], 14, q + 1, z == 2 && has(3) ? Pix.C(0xD8483F) : Slate); g.Rect(4, q + 10, 68, 1, grey); }); }
                    break;
                default:
                    part(0.08f, 0, 9, W, 125, () => { for (int j = 0; j < 125; j++) g.Rect(0, 9 + j, W, 1, Pix.Mix(Pix.Dark(c, 0.2f), Pix.C(0x2A1838), j / 5 * 5 / 125f)); for (int i = 0; i < 3; i++) g.OvalA(12 + i * 26, 28 + i % 2 * 9, 11 + (float)(3 * Math.Sin(t * 5 + i)), 11, White, 0.12f); g.Rect(0, 104, W, 30, Pix.C(0x3A2450)); });
                    part(0.25f, 22, 50, 26, 56, () => { int d = (int)(3 * Math.Sin(t * 7)), arm = (int)(8 * Math.Sin(t * 7)); int bx = 34 + d; g.Rect(bx - 6, 88, 4, 17, Pix.C(0x3F4F86)); g.Rect(bx + 2 - d, 88, 4, 17, Pix.C(0x3F4F86)); g.Soft(bx - 8, 68, 16, 21, Gold, Ink); g.Line(bx - 8, 71, bx - 15, 71 - arm, Pix.C(0xC78B60)); g.Line(bx - 8, 72, bx - 15, 72 - arm, Pix.C(0xC78B60)); g.Line(bx + 8, 71, bx + 15, 71 + arm, Pix.C(0xC78B60)); g.Line(bx + 8, 72, bx + 15, 72 + arm, Pix.C(0xC78B60)); g.Oval(bx, 59, 8, 8, Ink); g.Oval(bx, 60, 7, 7, Pix.C(0xC78B60)); g.Rect(bx - 7, 52, 15, 5, Pix.C(0x42293A)); g.Rect(bx - 3, 60, 2, 2, Ink); g.Rect(bx + 3, 60, 2, 2, Ink); if (has(0)) { g.Rect(bx - 6, 48, 4, 5, Pink); g.Rect(bx + 3, 48, 4, 5, Pink); g.Dot(bx, 63, Pink); } });
                    part(0.45f, 62, 54, 11, 46, () => { double b = Math.Abs(Math.Sin(t * 3)); Symbol(g, "Heart", 63, 54 - (int)(b * 2), 1, Pix.C(0xFF5A6E)); Symbol(g, "Bubble", 63, 70, 1, White); if (has(1)) { g.Oval(68, 92, 5, 5, Gold); g.Text("+", 66, 89, Ink); } for (int i = 0; i < 3; i++) { float u = (t * 0.6f + i * 0.33f) % 1; g.DotA(66 + (int)(3 * Math.Sin(u * 9)), 52 - (int)(u * 30), Pink, 1 - u); g.DotA(67 + (int)(3 * Math.Sin(u * 9)), 52 - (int)(u * 30), Pink, 1 - u); } });
                    if (has(2)) part(0.62f, 4, 13, 24, 9, () => { int lw = Pix.Width("LIVE") + 5; g.Rect(4, 13, lw, 9, Pix.C(0xE4304F)); g.Text("LIVE", 7, 14, White); g.Text(Big(1200 + (int)(t * 11) % 900), 8 + lw, 14, White); });
                    part(0.75f, 3, 108, 56, 18, () => { g.Text("@anna", 4, 107, White); g.Text(has(3) ? "\"Watch this\"" : "New dance!", 4, 117, Pix.C(0xE6DDF5)); });
                    part(0.9f, 0, 129, W, 3, () => { g.Rect(0, 130, W, 2, Pix.C(0x6A5A80)); g.Rect(0, 130, (int)(t * 12) % W, 2, White); });
                    break;
            }
            if (a.Model == 0 && done >= 0.95f && (int)(t / 5) % 3 == 2) { g.Rect(0, 120, W, 14, Gold); g.Text("AD  Buy socks!", 6, 123, Ink); }
            // Clock, battery and the notch
            bool night = a.Kind == 5 || a.Kind == 3; g.Rect(0, 0, W, 9, night ? Pix.C(0x17162E) : Pix.C(0xF7F5FC)); int m = (int)(Hour * 6) * 10; g.Text(m / 60 % 24 + ":" + (m % 60).ToString("00"), 4, 1, night ? White : Slate); g.Rect(27, 0, 22, 6, Ink); g.Rect(62, 2, 10, 5, night ? White : Slate); g.Rect(63, 3, 6, 3, Mint);
            p.Blit(g, x + 4, y + 8); p.Rect(x + 4, y + 8, 1, 1, Ink); p.Rect(x + 79, y + 8, 1, 1, Ink); p.Rect(x + 30, y + 145, 24, 1, SlateSoft); p.Rect(x + 4, y + 142, 76, 1, Ink);
        }

        // ---------------------------------------------------------- app store

        void DrawStorePage(Pix p)
        {
            var a = Launched; float t = LaunchTime; int x = 24, y = 26 + (int)(Math.Max(0, 0.25f - t) * 300), w = 324, h = 226; Window(p, x, y, w, h, "App store");
            AppIcon(p, a, x + 14, y + 28, 3); p.Text(a.Name, x + 74, y + 29, Slate, 2); p.Text("by " + Company, x + 74, y + 49, SlateSoft); p.Text(a.Info.Name + "   " + Data.Models[a.Model].Name, x + 74, y + 62, SlateSoft);
            for (int i = 0; i < 5; i++) { float at = 0.7f + i * 0.35f; Star(p, x + 14 + i * 24, y + 88 - (t > at && t < at + 0.12f ? 3 : 0), t > at ? Clamp(a.Stars - i, 0, 1) : 0); }
            if (t > 2.3f) { p.Text(a.Stars.ToString("0.0", CultureInfo.InvariantCulture), x + 140, y + 90, Slate, 2); p.Text(a.Stars >= 4.5f ? "Editor's pick!" : a.Stars >= 3.5f ? "People like it" : a.Stars >= 2.5f ? "It's okay" : "Ouch", x + 176, y + 94, a.Stars >= 3.5f ? Pix.C(0x2E8B57) : SlateSoft); }
            for (int i = 0; i < 2; i++) if (t > 2.4f + i * 0.4f) { p.Soft(x + 14, y + 116 + i * 22, 200, 18, White, PaperDark); p.Oval(x + 24, y + 125 + i * 22, 5, 5, Pix.C(Data.Colors[(i * 3 + a.Icon) % 8])); p.Text("\"" + Reviews[i] + "\"", x + 34, y + 122 + i * 22, Slate); }
            // Downloads climbing
            float k = Clamp((t - 1) / 2, 0, 1); int gx = x + 222, gy = y + 116; p.Soft(gx, gy, 90, 40, Navy, NavyLine); for (int i = 0; i < 82 * k; i++) { int gh = (int)(34 * Math.Pow(i / 82.0, 1.6) * (0.92 + 0.08 * Math.Sin(i * 0.7))); p.Rect(gx + 4 + i, gy + 37 - gh, 1, gh, Pix.C(0x2C6E62)); p.Dot(gx + 4 + i, gy + 36 - gh, Mint); p.Dot(gx + 4 + i, gy + 37 - gh, Mint); }
            p.Text(((int)(LaunchUsers * k)).ToString("N0"), x + 14, y + 164, Pix.C(0x2E8B57), 2); p.Text("users on day one", x + 20 + Pix.Width(((int)(LaunchUsers * k)).ToString("N0")) * 2, y + 170, SlateSoft);
            if (t > 3) { p.Text("You get " + Money(IncomeOf(a)) + " a day. The store keeps " + (int)Math.Round(StoreFee * 100) + "%.", x + 14, y + 186, Slate); p.Text("The cloud costs you " + Money(a.Users * a.Info.Cloud) + " a day.", x + 14, y + 197, SlateSoft); }
            if (t > 3.1f) p.Text(LaunchTip, x + 14, y + 210, Pix.C(0x3F6FE0)); if (t > 3.3f) p.TextR("Press Space", x + w - 14, y + 210, (int)(Clock * 2) % 2 == 0 ? SlateSoft : Slate);
            Phone(p, 372, 58, a, 1.2f);
        }
    }
}
