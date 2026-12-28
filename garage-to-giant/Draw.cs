// Puts each frame together: the room, light, people, and everything on top such as menus.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public partial class Game
    {
        static readonly int TextLight = Pix.C(0xF1F2FF), Faded = Pix.C(0x9AA3DA), Editor = Pix.C(0x252C4E), EditorLight = Pix.C(0x343E68);
        readonly Pix frame = new Pix(ViewW, ViewH);
        Pix room; string roomKey = "";
        readonly float[] light = new float[ViewW * ViewH];

        // Drawn over the garage, the office and the town alike
        void DrawOverlays(Pix p) { if (Screen == Screen.Bills) DrawBills(p); if (Screen == Screen.Night) DrawNight(p); if (PhoneOpen && Menu == null && Screen == Screen.Play) DrawPhone(p); if (MapOpen && Menu == null && Screen == Screen.Play) DrawBigMap(p); }

        public Pix Draw()
        {
            var p = frame; if (ScreenOn) { DrawComputer(p); if (Fade > 0) p.RectA(0, 0, ViewW, ViewH, Pix.C(0x1B1430), Math.Min(1, Fade)); foreach (var s in Sparks) if (s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color); return p; }
            if (Out) return DrawTown(p);
            string key = Place + Company;
            if (roomKey != key) { room = Place == 0 ? Art.Garage() : Art.Office(Company); roomKey = key; }
            int shake = Shake > 0 ? (int)(Math.Sin(Clock * 70) * Shake * 2.5f) : 0;
            p.OX = -(int)Math.Round(CamX) + shake; p.OY = -(int)Math.Round(CamY);
            p.Blit(room, 0, 0);
            DrawWindows(p); DrawThings(p);
            foreach (var s in Sparks) if (!s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color);
            DrawLight(p);
            if (ZapFlash > 0) { var z = Spot("zapper"); int x0 = (int)z.X, y0 = (int)z.Y - 22; for (int i = 0; i < 4; i++) { int x1 = (int)(z.X + (ZapX - z.X) * (i + 1) / 4) + (i < 3 ? Rng.Next(-4, 5) : 0), y1 = (int)(z.Y - 22 + (ZapY - z.Y + 22) * (i + 1) / 4) + (i < 3 ? Rng.Next(-4, 5) : 0); p.Line(x0, y0, x1, y1, White); p.Line(x0, y0 + 1, x1, y1 + 1, Sky); x0 = x1; y0 = y1; } }
            bool playing = Screen == Screen.Play || Screen == Screen.Coding;
            if (playing) { DrawPointer(p); DrawPops(p); if (Screen == Screen.Play) DrawTalk(p); }
            p.OX = p.OY = 0;
            if (playing) { DrawHud(p); }
            if (Fade > 0) p.RectA(0, 0, ViewW, ViewH, Pix.C(0x1B1430), Math.Min(1, Fade));
            if (BannerTime > 0 && Menu == null && playing && Screen != Screen.Coding) DrawBanner(p);
            if (Screen == Screen.Title) DrawTitle(p);
            if (Screen == Screen.Naming) DrawNaming(p);
            DrawOverlays(p);
            if (Menu != null) DrawMenu(p);
            foreach (var s in Sparks) if (s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color);
            return p;
        }

        // --------------------------------------------------------------- scene

        float Night { get { return Screen == Screen.Title || Screen == Screen.Naming ? 0.75f : Clamp((Hour - 17.5f) / 3, 0, 1); } }
        float Sunset { get { return Screen == Screen.Title || Screen == Screen.Naming ? 0.4f : Clamp(1 - Math.Abs(Hour - 18.3f) / 1.6f, 0, 1); } }

        void DrawWindows(Pix p)
        {
            float n = Night, s = Sunset; int top = Pix.Mix(Pix.Mix(Pix.C(0x6FC3F0), Pix.C(0x8A5FB0), s), Pix.C(0x1B2150), n), low = Pix.Mix(Pix.Mix(Pix.C(0xC8EEF8), Pix.C(0xFFAE6B), s), Pix.C(0x3C4A86), n);
            int count = Place == 0 ? 1 : 5;
            for (int i = 0; i < count; i++)
            {
                int x = Place == 0 ? 284 : 66 + 76 * i, y = Place == 0 ? 61 : 54, w = Place == 0 ? 42 : 60, h = Place == 0 ? 28 : 38;
                p.Rect(x - 3, y - 3, w + 6, h + 7, Art.Line); p.Rect(x - 2, y - 2, w + 4, h + 4, Pix.C(0xF1F3FF));
                for (int j = 0; j < h; j++) p.Rect(x, y + j, w, 1, Pix.Mix(top, low, (float)(j / 4 * 4) / h));
                if (Place == 0) { int g = Pix.Mix(Pix.C(0x5CA882), Pix.C(0x1F3A48), n); for (int j = 0; j < w; j++) { int hh = 7 + (int)(3 * Math.Sin(j * 0.35) + 2 * Math.Sin(j * 0.9)); p.Rect(x + j, y + h - hh, 1, hh, g); p.Dot(x + j, y + h - hh, Pix.Light(g, 0.3f)); } }
                else for (int layer = 0; layer < 2; layer++)
                    for (int b = 0; b < 8; b++)
                    {
                        int hash = (i * 8 + b + layer * 50) * 7919 & 1023, bw = 8 + hash % 7, bh = (layer == 0 ? 14 : 6) + hash / 8 % 14, bx = b * 8 + hash % 3;
                        int c = Pix.Mix(Pix.C(layer == 0 ? 0x8FB8D8 : 0x5F86B4), Pix.C(layer == 0 ? 0x34407A : 0x232A58), Math.Max(n, s * 0.5f));
                        for (int k = 0; k < bw && bx + k < w; k++) { p.Rect(x + bx + k, y + h - bh, 1, bh, c); if (layer == 1 && k % 3 == 1) for (int j = 2; j < bh; j += 3) if (((hash + k * 13 + j * 7) & 3) != 0) p.Dot(x + bx + k, y + h - bh + j, n > 0.3f ? Pix.C(0xFFD97A) : Pix.C(0x9FC4E0)); }
                    }
                if (n > 0.5f) for (int k = 0; k < 6; k++) p.Dot(x + (k * 37 + i * 11) % w, y + (k * 17 + i * 5) % 12, Pix.C(0xFFFBEA));
                else for (int k = 0; k < 2; k++) { int cx = (int)(Clock * 2 + k * 45 + i * 76) % (w + 30) - 15; for (int a = -7; a <= 7; a++) if (cx + a >= 0 && cx + a < w) p.RectA(x + cx + a, y + 6 + k * 6 - (Math.Abs(a) < 4 ? 2 : 0), 1, Math.Abs(a) < 4 ? 4 : 2, White, 0.7f); }
                p.Rect(x + w / 2 - 1, y, 2, h, Pix.C(0xF1F3FF)); p.Rect(x + w / 2 + 1, y, 1, h, Pix.C(0xB4B9D8)); if (Place == 0) p.Rect(x, y + h / 2, w, 2, Pix.C(0xF1F3FF)); p.Rect(x - 4, y + h + 2, w + 8, 3, Art.Line); p.Rect(x - 3, y + h + 2, w + 6, 2, Pix.C(0xF1F3FF));
            }
            if (Place == 0) for (int i = 0; i < 24; i++) { int x = 138 + i * 13, y = 60 + (int)(3 * Math.Sin(i * 1.05)); int c = new[] { Gold, Red, Mint, Sky }[i % 4]; p.Rect(x, y - 1, 2, 3, n > 0.2f ? Pix.Light(c, 0.5f) : c); }
            if (Place == 0) { bool off = Clock % 9 > 8.8f && (int)(Clock * 30) % 2 == 0; int nx = 356, ny = 64, w2 = Pix.Width("</>") * 2, c = off ? Pix.C(0x7A4A78) : HotPink; if (!off) { p.RectA(nx - 5, ny - 4, w2 + 10, 22, HotPink, 0.12f); p.RectA(nx - 3, ny - 2, w2 + 6, 18, HotPink, 0.14f); } p.Text("</>", nx + 1, ny + 1, Art.Line, 2); p.Text("</>", nx, ny, c, 2); if (!off) p.Text("</>", nx, ny, Pix.Light(HotPink, 0.3f), 2); } // neon sign
            // Sunshine on the floor
            float sun = (1 - n) * 0.16f;
            if (sun > 0.02f) for (int i = 0; i < count; i++) { int x = Place == 0 ? 284 : 66 + 76 * i, w = Place == 0 ? 42 : 60, sl = (int)((Hour - 13) * 5); for (int j = 0; j < 34; j++) p.RectA(x + 4 + sl * j / 34 + j / 3, Floor.Top + 28 + j, w - 8, 1, Pix.C(0xFFF0B0), sun); }
        }

        int LookOf(Staff s) { return s.Id + 1; }

        void DrawPerson(Pix p, int id, Look look, float x, float y, int face, float walk, bool sitting)
        {
            int step = walk > 0 ? new[] { 1, 0, 2, 0 }[(int)(walk * 8) % 4] : 0;
            var s = Art.Person(id, look, face, step, (Clock + id * 1.7f) % 4.2f < 0.13f);
            int ix = (int)Math.Round(x), iy = (int)Math.Round(y);
            if (!sitting) { p.OvalA(ix, iy - 1, 7, 2.5f, Art.Line, 0.35f); p.Blit(s, ix - 10, iy - Art.FootY); return; }
            int bob = (int)(Clock * 7 + id) % 2;
            p.Blit(s, ix - 10, iy - Art.FootY - 3, false, Art.FootY - 6);
            int shirt = p.OX; // hands on the keyboard, one after the other
            p.Rect(ix - 7, iy - 20 - bob, 3, 3, Art.Line); p.Rect(ix + 4, iy - 21 + bob, 3, 3, Art.Line);
            Art.Chair(p, ix, iy, Own("chair") > 0 && id == 0, true);
        }

        void DrawThings(Pix p)
        {
            var list = new List<KeyValuePair<float, Action>>(); Action<float, Action> add = (y, a) => list.Add(new KeyValuePair<float, Action>(y, a));
            int desks = Math.Min(1 + Own("desk"), 1 + Data.DeskSpace[Place]);
            for (int i = 0; i < desks; i++)
            {
                int k = i; var d = DeskOf(i - 1); Staff who = i > 0 && i <= Team.Count ? Team[i - 1] : null; bool sat = i == 0 ? Screen == Screen.Coding : who != null && who.AtDesk;
                add(d.Y + 22, () => Art.Desk(p, (int)d.X, (int)d.Y, k == 0 ? Own("computer") : 1, k == 0 ? Project != null : sat && Project != null, Clock, k + 1));
                if (!sat) add(d.Y + 38, () => Art.Chair(p, (int)d.X + 24, (int)d.Y + 38, k == 0 && Own("chair") > 0, false));
            }
            Action<string, Action<int, int>> stand = (name, draw) => { var s = Spot(name); add(s.Y, () => draw((int)s.X, (int)s.Y)); };
            var c = Spot("couch"); add(c.Y + 24, () => Art.Couch(p, (int)c.X, (int)c.Y, Place == 1));
            if (Own("coffee") > 0) stand("coffee", (x, y) => Art.Coffee(p, x, y, TotalHours - CoffeeAt >= Data.CoffeeHours, Clock));
            if (Own("server") > 0) stand("server", (x, y) => Art.Server(p, x, y, Clock));
            if (Own("plant") > 0) stand("plant", (x, y) => Art.Plant(p, x, y));
            if (Own("zapper") > 0) stand("zapper", (x, y) => Art.Zapper(p, x, y, Clock, ZapFlash > 0));
            if (Own("board") > 0) add(0, () => Art.Board(p, Place == 0 ? 218 : 450, Place == 0 ? 61 : 58));
            if (Place == 1) { stand("arcade", (x, y) => Art.Arcade(p, x, y, Clock)); stand("cooler", (x, y) => Art.Cooler(p, x, y, Clock)); var t = Spot("table"); add(t.Y + 24, () => Art.Table(p, (int)t.X, (int)t.Y)); }
            foreach (var s in Team) if (s.Here) { var q = s; var look = Faces.Team[s.Id]; add(s.Y, () => { DrawPerson(p, LookOf(q), look, q.X, q.Y, q.Face, q.Walk, q.AtDesk); }); }
            if (Screen != Screen.Title && Screen != Screen.Naming) add(PY, () => DrawPerson(p, 0, Faces.Player, PX, PY, Face, Walk, Screen == Screen.Coding));
            foreach (var b in Bugs) { var q = b; add(b.Y, () => { bool m = Math.Abs(q.VX) + Math.Abs(q.VY) > 4; p.OvalA((int)q.X, (int)q.Y + 1, 5, 2, Art.Line, 0.3f); p.Blit(Art.Bug(q.Look, m ? (int)(Clock * 12) % 2 : 0), (int)q.X - 5, (int)q.Y - 7); }); }
            for (int i = 0; i < 2; i++) { int k = i; float x = (Clock * (52 + i * 17) + i * 600) % (MapW + 700) - 100; if (i == 1) x = MapW - x; if (x > -60 && x < MapW + 60) add(400 + i, () => DrawCar(p, (int)x, k == 0 ? 318 : 303, k == 0, k)); }
            list.Sort((a, b) => a.Key.CompareTo(b.Key)); foreach (var i in list) i.Value();
        }

        void DrawCar(Pix p, int x, int y, bool right, int k)
        {
            int c = new[] { Pix.C(0xF4B53C), Pix.C(0x5EB3B0) }[k], d = right ? 1 : -1;
            p.RectA(x - 22, y - 2, 45, 4, Art.Line, 0.35f); p.Soft(x - 14 - d * 2, y - 19, 26, 11, c, Art.Line); p.Rect(x - 12 - d * 2, y - 17, 10, 6, Pix.C(0xBFE3EE)); p.Rect(x - d * 2, y - 17, 10, 6, Pix.C(0xBFE3EE)); p.Soft(x - 22, y - 11, 44, 10, c, Art.Line); p.Rect(x - 20, y - 5, 40, 1, Pix.Dark(c, 0.3f));
            foreach (int w in new[] { -13, 13 }) { p.Oval(x + w, y - 2, 4, 4, Art.Line); p.Oval(x + w, y - 2, 2, 2, Pix.C(0xB9B2C8)); }
            p.Rect(x + d * 20 - (right ? 1 : 0), y - 9, 2, 3, Pix.C(0xFFF6B0)); p.Rect(x - d * 20 - (right ? 0 : 1), y - 9, 2, 3, Red);
        }

        // --------------------------------------------------------------- light

        void Lamp(float x, float y, float r, float strength)
        {
            x += frame.OX; y += frame.OY; float ry = r * 0.8f;
            int x0 = Math.Max(0, (int)(x - r)), x1 = Math.Min(ViewW - 1, (int)(x + r)), y0 = Math.Max(0, (int)(y - ry)), y1 = Math.Min(ViewH - 1, (int)(y + ry));
            for (int j = y0; j <= y1; j++) for (int i = x0; i <= x1; i++)
                {
                    float dx = (i - x) / r, dy = (j - y) / ry, d = 1 - (dx * dx + dy * dy); if (d <= 0) continue;
                    light[j * ViewW + i] += d * d * strength;
                }
        }

        void DrawLight(Pix p)
        {
            float n = Night, s = Sunset; if (n <= 0 && s <= 0) return;
            Array.Clear(light, 0, light.Length);
            if (n > 0.05f)
            {
                if (Place == 0) { Lamp(290, 160, 175, 0.85f); for (int i = 0; i < 6; i++) Lamp(150 + i * 56, 66, 40, 0.4f); Lamp(296, 250, 70, 0.5f); }
                else { for (int i = 0; i < 4; i++) Lamp(120 + i * 155, 165, 150, 0.75f); foreach (int x in new[] { 121, 561 }) Lamp(x, 240, 80, 0.8f); Lamp(352, 22, 110, 0.6f); Lamp(360, 262, 50, 0.4f); }
                int desks = Math.Min(1 + Own("desk"), 1 + Data.DeskSpace[Place]); if (Project != null) for (int i = 0; i < desks; i++) if (i == 0 || (i <= Team.Count && Team[i - 1].AtDesk)) { var d = DeskOf(i - 1); Lamp(d.X + 24, d.Y - 2, 34, 0.5f); }
                for (int i = 0; i < 2; i++) { float x = (Clock * (52 + i * 17) + i * 600) % (MapW + 700) - 100; if (i == 1) x = MapW - x; Lamp(x + (i == 0 ? 44 : -44), i == 0 ? 312 : 297, 40, 0.8f); }
                if (Own("zapper") > 0) { var z = Spot("zapper"); Lamp(z.X, z.Y - 20, ZapFlash > 0 ? 90 : 30, 0.5f); }
            }
            int left = Floor.Left + p.OX, right = Floor.Right + p.OX, top = (Place == 0 ? 52 : 46) + p.OY, bottom = Floor.Bottom + p.OY;
            for (int y = 0; y < ViewH; y++) for (int x = 0; x < ViewW; x++)
                {
                    bool inside = x >= left && x < right && y >= top && y < bottom; int i = y * ViewW + x, c = p.P[i]; float l = Math.Min(1, light[i]);
                    // How much red, green and blue is left. Outside gets darker and bluer than inside.
                    float r = inside ? 1 - 0.42f * n : 1 - 0.68f * n + 0.06f * s, g = inside ? 1 - 0.46f * n : 1 - 0.62f * n - 0.14f * s, b = inside ? 1 - 0.28f * n : 1 - 0.36f * n - 0.26f * s;
                    r += (1.08f - r) * l; g += (1.0f - g) * l; b += (0.86f - b) * l;
                    int rr = Math.Min(255, (int)(((c >> 16) & 255) * r)), gg = Math.Min(255, (int)(((c >> 8) & 255) * g)), bb = Math.Min(255, (int)((c & 255) * b));
                    p.P[i] = Pix.C(rr << 16 | gg << 8 | bb);
                }
        }

        // ------------------------------------------------------- over the scene

        void DrawPointer(Pix p)
        {
            if (Screen != Screen.Play || Menu != null) return;
            bool computer = (Launches == 0 || CanLaunch || Project == null) && Nearby() != "computer", bed = Hour > 22.5f; if (!computer && !bed) return;
            int b = (int)(Math.Sin(Clock * 5) * 2.5), x, y; if (bed) { var c = Spot("couch"); x = (int)c.X + 26; y = (int)c.Y - 16 + b; } else { var d = DeskOf(-1); x = (int)d.X + 24; y = (int)d.Y - 30 + b; }
            for (int i = 0; i < 7; i++) p.Rect(x - 7 + i, y + i, 15 - i * 2, 1, Art.Line); for (int i = 0; i < 5; i++) p.Rect(x - 5 + i, y + 1 + i, 11 - i * 2, 1, Gold); p.Rect(x - 5, y + 1, 11, 1, White);
        }

        void DrawPops(Pix p)
        {
            foreach (var f in Pops)
            {
                int w = Pix.Width(f.Text), x = (int)f.X - w / 2, y = (int)(f.Y - 16 * Math.Min(1, f.Age * 1.6f)); if (f.Age > 1.3f && (int)(f.Age * 30) % 2 == 0) continue;
                x = Math.Max(3 - p.OX, Math.Min(ViewW - w - 3 - p.OX, x)); p.TextO(f.Text, x, y, f.Color, Ink, 1);
            }
        }

        void DrawTalk(Pix p)
        {
            if (TalkTo == null || TalkTime <= 0 || !TalkTo.Here) return;
            DrawTalkCard(p, Faces.Team[TalkTo.Id], TalkTo.Info.Name, TalkTo.Info.Job, TalkTo.Info.Lines[TalkTo.Line], "", -1, TalkTo.X, TalkTo.Y);
        }

        // ------------------------------------------------------- panels and HUD

        static bool InStar(float dx, float dy) // five points, 9 pixels from the middle to each tip
        {
            double a = Math.Atan2(dx, -dy), part = Math.PI * 2 / 5; a = Math.Abs(a - Math.Round(a / part) * part);
            double r = Math.Sqrt(dx * dx + dy * dy), x = r * Math.Cos(a), y = r * Math.Sin(a), ix = 4.6 * Math.Cos(part / 2), iy = 4.6 * Math.Sin(part / 2);
            return y <= (10 - x) * iy / (10 - ix);
        }
        static void Star(Pix p, int x, int y, float fill)
        {
            for (int o = 0; o < 2; o++) for (int j = -10; j <= 9; j++) for (int i = -10; i <= 10; i++)
                    {
                        if (!InStar(i, j)) continue; int a = x + 9 + i, b = y + 10 + j;
                        if (o == 0) p.Rect(a - 1, b - 1, 3, 3, Ink); else p.Dot(a, b, i > (fill - 0.5f) * 20 ? Pix.C(0xB98F6B) : i + j < -3 ? Pix.C(0xFFE89A) : i + j > 6 ? Pix.C(0xE79A2E) : Gold);
                    }
        }

        void DrawBanner(Pix p)
        {
            float k = Clamp(Math.Min((4.5f - BannerTime) * 5, BannerTime * 3), 0, 1); var lines = BannerText == "" ? new List<string>() : Pix.Wrap(BannerText, 250); int w = Pix.Width(Banner) * 2; foreach (var l in lines) w = Math.Max(w, Pix.Width(l)); w += 36; int h = 32 + lines.Count * Pix.LineHeight, x = (ViewW - w) / 2, y = 46 - (int)((1 - k) * 16); if (k < 0.1f) return;
            Panel(p, x, y, w, h); p.Text(Banner, (ViewW - Pix.Width(Banner) * 2) / 2, y + 9, Cyan, 2); for (int i = 0; i < lines.Count; i++) p.TextC(lines[i], ViewW / 2, y + 27 + i * Pix.LineHeight, TextLight);
        }

        // ------------------------------------------------------------- screens

        void DrawTitle(Pix p)
        {
            p.RectA(0, 0, ViewW, ViewH, Pix.C(0x2A1838), 0.28f);
            Logo(p, "Garage to", 44, 3, Pix.C(0xFFFFFF), Pix.C(0x9FE8FF)); Logo(p, "GIANT", 76, 9, Pix.C(0x7CF0F5), Pix.C(0xC25CF5));
            p.TextO("One old laptop. One big idea.", (ViewW - Pix.Width("One old laptop. One big idea.")) / 2, 149, White, Ink, 1);
        }

        void Logo(Pix p, string s, int y, int size, int top, int low)
        {
            int w = (Pix.Width(s)) * size, x = (ViewW - w) / 2; var t = new Pix(w + 20, 9 * size + 20); t.Text(s, 6, 6, White, size);
            for (int pass = 0; pass < 2; pass++) for (int j = 0; j < t.H; j++) for (int i = 0; i < t.W; i++)
                    {
                        if (t.P[j * t.W + i] == 0) continue; int a = x + i - 6, b = y + j - 6;
                        if (pass == 0) { p.Rect(a - 2, b - 2, 5, 5 + size / 2, Ink); } else { int c = Pix.Mix(top, low, (j - 6) / (7f * size)); p.Dot(a, b, t.P[Math.Max(0, j - 1) * t.W + i] == 0 ? White : t.P[(j + 1) * t.W + i] == 0 ? Pix.Dark(c, 0.35f) : c); }
                    }
        }

        void DrawNaming(Pix p)
        {
            p.RectA(0, 0, ViewW, ViewH, Pix.C(0x2A1838), 0.4f); Panel(p, 120, 84, 240, 92); p.TextC("What's your company called?", 240, 97, TextLight);
            p.Soft(150, 113, 180, 24, White, Ink); string s = typing + ((int)(Clock * 2) % 2 == 0 ? "_" : " "); p.Text(s, 240 - Pix.Width(Company + "_"), 118, Ink, 2);
            p.TextC(Company == "" ? "Type a name, or press Enter for Pixel Garage" : "Enter: start", 240, 147, Faded); p.TextC("Esc: back", 240, 159, Faded);
        }

        void DrawBills(Pix p)
        {
            p.RectA(0, 0, ViewW, ViewH, Pix.C(0x1B1430), 0.75f); int w = 240, h = 188, x = (ViewW - w) / 2, y = 6; Panel(p, x, y, w, h + 70); p.Text("Friday bills", ViewW / 2 - Pix.Width("Friday bills"), y + 12, Cyan, 2);
            Action<int, string, string, int> row = (i, l, r, c) => { p.Text(l, x + 24, y + 38 + i * 15, TextLight); p.TextR(r, x + w - 24, y + 38 + i * 15, c); };
            row(0, "Earned this week", "+" + Money(BillIncome), Mint); row(1, "Money you had", Money(BillBefore), TextLight); row(2, "Rent", "-" + Money(BillRent), Pix.C(0xFF9A8A)); row(3, "Pay for your team", "-" + Money(BillPay), Pix.C(0xFF9A8A)); p.Rect(x + 22, y + 109, w - 44, 1, Faded); row(4, "Cloud and AI", "-" + Money(BillCloud), Pix.C(0xFF9A8A)); row(5, "Left over", Money(Cash), Cash < 0 ? Red : TextLight);
            var lines = Pix.Wrap(BillText == "" ? (Cash > BillBefore / 2 ? "Another week survived. Nice work!" : "You made it, just about.") : BillText, w - 40); for (int i = 0; i < lines.Count; i++) p.TextC(lines[i], ViewW / 2, y + 135 + i * Pix.LineHeight, BillText == "" ? Faded : Pix.C(0xFF9A8A)); p.Rect(x + 14, y + 163, w - 28, 1, GlassEdge); if (Tomorrow.Count > 0) p.Text("Nearly there", x + 24, y + 169, Gold); for (int i = 0; i < Tomorrow.Count; i++) { int ry = y + 183 + i * 19; p.Text(Fit(Tomorrow[i].Text, w - 84), x + 24, ry, TextLight); p.TextR((int)(Tomorrow[i].K * 100) + "%", x + w - 24, ry, Faded); Bar(p, x + 24, ry + 10, w - 48, 5, Tomorrow[i].K, NeonAt(i / 2f)); } p.TextC("Press Space for Monday", ViewW / 2, y + 242, Faded);
        }

        void DrawMenu(Pix p)
        {
            bool title = Menu.Id == "title"; var r = MenuRect(); int n = Math.Min(Rows, Menu.Options.Count);
            if (!title)
            {
                p.RectA(0, 0, ViewW, ViewH, Pix.C(0x2A1838), 0.45f); Panel(p, r.X, r.Y, r.Width, r.Height); p.Rect(r.X + 10, r.Y + 20, r.Width - 20, 1, GlassEdge); p.Text(Menu.Title, r.X + 12, r.Y + 8, Cyan);
                if (Company != "" && Screen == Screen.Play) { string c = Money(Cash); p.TextR(c, r.Right - 12, r.Y + 8, White); }
                var t = TextLines(); for (int i = 0; i < t.Count; i++) p.Text(t[i], r.X + 14, r.Y + 26 + i * Pix.LineHeight, TextLight);
            }
            for (int i = 0; i < n; i++)
            {
                var o = Menu.Options[i + Menu.Scroll]; var q = RowRect(i); bool on = i + Menu.Scroll == Menu.Selected;
                if (title) { p.RectA(q.X + 1, q.Y + 2, q.Width, q.Height, Ink, 0.4f); p.Soft(q.X, q.Y, q.Width, q.Height - 1, Glass, on ? White : GlassEdge); if (on) Glow(p, q.X + 1, q.Y + 1, q.Width - 2, q.Height - 3); p.TextC(o.Label, q.X + q.Width / 2, q.Y + 5, TextLight); continue; }
                if (on) { if (o.Enabled) Glow(p, q.X, q.Y, q.Width, q.Height); else p.Rect(q.X, q.Y, q.Width, q.Height, Pix.C(0x2C3462)); }
                int col = o.Enabled ? TextLight : Pix.C(0x737CB4); p.Text(o.Label, q.X + 7, q.Y + 3, col); if (o.Right != "") p.TextR(o.Right, q.Right - 7, q.Y + 3, o.Enabled ? (on ? TextLight : Pix.C(0xA9E6F5)) : col);
            }
            if (title) return; DrawKeeperFace(p, r);
            if (Menu.Id == "rival") { Panel(p, r.X - 70, r.Y, 66, 80); Faces.Portrait(p, r.X - 65, r.Y + 5, RivalLook, Clock, Clock % 4 < 2); p.TextC(RivalBoss + ", " + Rival, r.X - 37, r.Y + 67, Cyan); }
            if (Menu.Scroll > 0) for (int i = 0; i < 4; i++) p.Rect(r.Right - 11 - i, r.Y + MenuTop - 5 + i, 1 + i * 2, 1, Cyan); if (Menu.Scroll + Rows < Menu.Options.Count) for (int i = 0; i < 4; i++) p.Rect(r.Right - 11 - i, r.Y + MenuTop + n * RowH + 3 - i, 1 + i * 2, 1, Cyan);
            if (FootLines > 0) { int fy = r.Y + MenuTop + n * RowH + 5; p.Rect(r.X + 10, fy - 2, r.Width - 20, 1, GlassEdge); var info = Pix.Wrap(Menu.Options[Menu.Selected].Info, r.Width - 28); for (int i = 0; i < Math.Min(FootLines, info.Count); i++) p.Text(info[i], r.X + 14, fy + 2 + i * Pix.LineHeight, Faded); }
        }
    }
}
