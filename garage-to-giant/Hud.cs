// What floats over the world: the focus wave, the bank card, and the dark glass panels.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public partial class Game
    {
        static readonly int Glass = Pix.C(0x171B38), GlassTop = Pix.C(0x242B55), GlassEdge = Pix.C(0x465092), Cyan = Pix.C(0x5CE1E6), Neon = Pix.C(0x9D7BFF), HotPink = Pix.C(0xFF7AB8);
        static int NeonAt(float k) { return k < 0.5f ? Pix.Mix(Cyan, Neon, k * 2) : Pix.Mix(Neon, HotPink, k * 2 - 1); } // along every neon edge

        static void Panel(Pix p, int x, int y, int w, int h)
        {
            p.RectA(x + 2, y + 3, w, h, Pix.C(0x0B0D20), 0.35f);
            for (int j = 0; j < h; j++) { int cut = j == 0 || j == h - 1 ? 2 : j == 1 || j == h - 2 ? 1 : 0; p.RectA(x + cut, y + j, w - cut * 2, 1, Pix.Mix(GlassTop, Glass, Math.Min(1, j / 22f)), 0.95f); }
            p.Rect(x + 2, y + h - 1, w - 4, 1, GlassEdge); p.Rect(x, y + 2, 1, h - 4, GlassEdge); p.Rect(x + w - 1, y + 2, 1, h - 4, GlassEdge); p.Dot(x + 1, y + h - 2, GlassEdge); p.Dot(x + w - 2, y + h - 2, GlassEdge); p.Dot(x + 1, y + 1, Cyan); p.Dot(x + w - 2, y + 1, HotPink);
            for (int i = 2; i < w - 2; i++) p.Dot(x + i, y, NeonAt(i / (float)w));
        }

        static void Glow(Pix p, int x, int y, int w, int h) { for (int i = 0; i < w; i++) p.Rect(x + i, y + (i == 0 || i == w - 1 ? 1 : 0), 1, h - (i == 0 || i == w - 1 ? 2 : 0), Pix.Mix(Pix.C(0x3F7DF0), Pix.C(0x9A5CF0), i / (float)w)); }

        static void Bar(Pix p, int x, int y, int w, int h, float k, int c) { p.Rect(x, y, w, h, Pix.C(0x0E1128)); p.Rect(x + 1, y + 1, w - 2, h - 2, Pix.C(0x343C6E)); int f = (int)((w - 2) * Clamp(k, 0, 1)); p.Rect(x + 1, y + 1, f, h - 2, c); p.Rect(x + 1, y + 1, f, 1, Pix.Light(c, 0.45f)); }

        // --------------------------------------------------------------- focus

        string FocusText { get { return Burnt ? "Burnt out" : InZone ? "In the zone" : Resting && Focus < FocusCap ? "Resting" : Focus > 65 ? "Sharp" : Focus > 30 ? "Okay" : "Tired"; } }
        int FocusColor { get { return Burnt ? Red : InZone ? Neon : Focus > 50 ? Pix.Mix(Gold, Cyan, (Focus - 50) / 30) : Pix.Mix(Red, Gold, (Focus - 10) / 40); } }

        // A brain wave. The lit part is how much focus you have; the shape is how it feels.
        void Wave(Pix p, int x, int y, int w, int h, float strength)
        {
            float k = Focus / 100, wild = Burnt ? 1 : Clamp((45 - Focus) / 45, 0, 1), speed = InZone ? 9 : 4.5f, last = -1; int lit = (int)(w * k), color = FocusColor;
            for (int i = 0; i < w; i++)
            {
                double calm = Math.Sin(i * 0.3 - Clock * speed) * (0.65 + 0.35 * Math.Sin(i * 0.07 + Clock * 1.3)), rough = Math.Sin(i * 1.9 + Clock * 23) * Math.Sin(i * 0.53 - Clock * 7);
                float v = (float)(calm * (1 - wild) + rough * wild) * (InZone ? 1 : 0.55f + 0.35f * k), now = y + h / 2f + v * (h / 2f - 1); if (last < 0) last = now;
                int a = (int)Math.Min(last, now), b = (int)Math.Max(last, now), c = InZone ? NeonAt((i / (float)w + Clock * 0.5f) % 1) : color;
                if (i < lit || Burnt) { p.RectA(x + i, a - 1, 1, b - a + 3, c, 0.3f * strength); p.RectA(x + i, a, 1, b - a + 1, c, i < lit ? strength : 0.6f * strength); if (i > lit - 3 && i < lit) p.RectA(x + i, a, 1, b - a + 1, White, strength); }
                else p.RectA(x + i, a, 1, b - a + 1, Pix.C(0x6A74B8), 0.4f * strength);
                last = now;
            }
        }

        // Small when all is well. The word appears when it changes what you should do.
        void DrawFocus(Pix p)
        {
            bool say = Burnt || InZone || Focus <= 30 || HudFull || Launches == 0; string t = Launches == 0 && !Burnt && !InZone && Focus > 30 ? "Focus" : FocusText; int wave = 56, w = wave + 12 + (say ? Pix.Width(t) + 7 : 0), x = ViewW - w - 5, y = ViewH - PillH - 5; focusLeft = x; if (InZone || Burnt) p.RectA(x - 2, y - 2, w + 4, PillH + 4, FocusColor, 0.25f + 0.12f * (float)Math.Sin(Clock * 6));
            Panel(p, x, y, w, PillH); if (say) p.Text(t, x + 7, y + 6, FocusColor); x = ViewW - 11 - wave; Wave(p, x, y + 3, wave, 13, 1);
            if (FocusCap < 99) { int cx = x + (int)(wave * FocusCap / 100); p.RectA(cx, y + 2, x + wave - cx, 14, Pix.C(0x0B0D20), 0.6f); for (int j = 0; j < 14; j += 2) p.Dot(cx, y + 2 + j, Faded); }
        }

        // --------------------------------------------------------------- money

        public static readonly string[] CardNames = { "blue", "teal", "gold", "black" };
        static readonly int[,] CardColors = { { 0x3B6FF0, 0x7A3FD0 }, { 0x1FA39A, 0x1C5FA8 }, { 0xF2BE4A, 0xC9702E }, { 0x3A3A4C, 0x0E0E18 } };
        public int CardTier { get { return Earned >= 5000000 ? 3 : Earned >= 500000 ? 2 : Earned >= 50000 ? 1 : 0; } }

        // Weeks until the money runs out. -1: you earn more than you spend.
        public float Runway { get { float loss = Home.Rent + WeeklyPay + AgentPay + DailyCloud * 5 - DailyIncome * 5; return loss <= 0 ? -1 : Math.Max(0, Cash + Pending) / loss; } }
        public int FridayGap { get { return (int)(Cash + Pending + DailyIncome * (4 - Weekday + (Data.DayEnd - Hour) / (Data.DayEnd - Data.DayStart)) - WeeklyBills - DailyCloud * (4 - Weekday)); } }
        string RunwayText(out int color)
        {
            if (FridayGap < 0) { color = Red; return Money(-FridayGap) + " short on Friday"; }
            float r = Runway; if (r < 0) { color = Mint; return "Making a profit"; }
            color = r < 3 ? Gold : Cyan; int weeks = Math.Min(99, (int)r); return "Money for " + weeks + (weeks == 1 ? " week" : " weeks");
        }

        float cardCash, hudClock, hudDt, noteTime, cardOpen, cardSize, goalTime; int hudDay = -1, goalStep; string goalSeen = ""; int cardSeen; string cardOwner = null, note = ""; int noteColor;

        void DrawCard(Pix p)
        {
            // The numbers roll to the new amount, and a note says what changed.
            float dt = hudDt;
            if (cardOwner != Company) { cardOwner = Company; cardCash = cardSeen = Cash; noteTime = 0; }
            if (Cash != cardSeen) { int d = Cash - cardSeen; note = (d > 0 ? "+" : "-") + Money(Math.Abs(d)); if (d > 0 && PaidOut > 0 && d == PaidOut) note += " from the app store"; PaidOut = 0; noteColor = d > 0 ? Mint : Pix.C(0xFF9A8A); noteTime = 3; cardSeen = Cash; }
            cardCash += (Cash - cardCash) * Math.Min(1, dt * 5); if (Math.Abs(Cash - cardCash) < 2) cardCash = Cash; noteTime -= dt;

            // A slim strip that opens into the whole card in the morning, or when you point at it.
            bool wide = HudFull || cardOpen > 0 || pointed > 0 && MouseOverX >= ViewW - 124 && MouseOverY >= 0 && MouseOverY < (cardSize > 0.5f ? 60 : 25); cardSize = Clamp(cardSize + (wide ? dt : -dt) * 6, 0, 1);
            string cash = Money((int)cardCash); int slim = Math.Max(64, Pix.Width(cash) + 32), w = slim + (int)((118 - slim) * cardSize), h = PillH + (int)((54 - PillH) * cardSize), x = ViewW - w - 5, y = 5, tier = CardTier, a = Pix.C(CardColors[tier, 0]), b = Pix.C(CardColors[tier, 1]); bool dark = tier != 2; int ink = dark ? White : Pix.C(0x4A2410), soft = dark ? Pix.Mix(a, White, 0.65f) : Pix.C(0x7A4218);
            p.RectA(x + 2, y + 3, w, h, Pix.C(0x0B0D20), 0.35f); float shine = Clock * 0.16f % 1 * 5 - 1;
            for (int j = 0; j < h; j++)
            {
                int cut = j == 0 || j == h - 1 ? 3 : j == 1 || j == h - 2 ? 2 : j == 2 || j == h - 3 ? 1 : 0;
                for (int i = cut; i < w - cut; i++)
                {
                    float u = i / (float)w, v = j / (float)h, ring = (float)Math.Sqrt((i - w) * (i - w) + (j - 4) * (j - 4)); int c = Pix.Mix(a, b, Clamp(u * 0.6f + v * 0.5f, 0, 1)); if ((int)ring % 22 < 10 && ring < 76) c = Pix.Mix(c, a, 0.35f);
                    float s = Math.Abs(u + v * 0.35f - shine); if (s < 0.09f) c = Pix.Mix(c, tier == 3 ? NeonAt(u) : White, s < 0.05f ? 0.35f : 0.18f);
                    if (j == 0 || i == cut && j < h - 3) c = Pix.Mix(c, White, 0.35f); p.Dot(x + i, y + j, c);
                }
            }
            int money = Cash < 0 ? (dark ? Pix.C(0xFFB0A0) : Pix.C(0xA02020)) : ink;
            if (cardSize < 1) { p.Rect(x + 7, y + 5, 11, 9, Pix.C(0x7A5420)); p.Rect(x + 8, y + 6, 9, 7, Pix.C(0xF6D27A)); p.Rect(x + 11, y + 6, 1, 7, Pix.C(0xB98A3A)); p.Rect(x + 8, y + 9, 9, 1, Pix.C(0xB98A3A)); p.TextR(cash, x + w - 8, y + 6, money); }
            else
            {
            p.Text(Fit(Company, w - 34), x + 8, y + 6, ink); for (int i = 0; i < 3; i++) p.Line(x + w - 17 + i * 4, y + 8 - i, x + w - 17 + i * 4, y + 10 + i, soft); // tap to pay
            p.Rect(x + 8, y + 20, 13, 10, Pix.C(0x7A5420)); p.Rect(x + 9, y + 21, 11, 8, Pix.C(0xF6D27A)); p.Rect(x + 12, y + 21, 1, 8, Pix.C(0xB98A3A)); p.Rect(x + 16, y + 21, 1, 8, Pix.C(0xB98A3A)); p.Rect(x + 9, y + 24, 11, 1, Pix.C(0xB98A3A)); // the chip
            int size = Pix.Width(cash) * 2 > w - 36 ? 1 : 2; if (size == 2) p.Text(cash, x + w - 9 - Pix.Width(cash) * 2, y + 18, Pix.Mix(b, Ink, 0.5f), 2); p.Text(cash, x + w - 8 - Pix.Width(cash) * size, y + (size == 2 ? 17 : 21), money, size);
            p.Text(Pending > 0 ? "+" + Money(Pending) + " tomorrow" : "Nothing waiting", x + 8, y + 40, soft);
            }

            // Under the card: money that just came or went, or a warning that stays until it is solved.
            int col; string t = RunwayText(out col); if (noteTime <= 0 && cardSize < 1 && FridayGap >= 0 && col != Gold) return; if (noteTime > 0) { t = note; col = noteColor; } int tw = Pix.Width(t) + (noteTime > 0 ? 12 : 20), tx = x + w - tw, ty = y + h + 4 + (int)(4 * Clamp(noteTime - 2.8f, 0, 0.2f) * 5);
            p.Soft(tx, ty, tw, 14, Glass, GlassEdge); if (noteTime <= 0) p.Oval(tx + 8, ty + 6, 2, 2, col); p.TextR(t, x + w - 6, ty + 3, noteTime > 0 ? col : TextLight);
        }

        // ------------------------------------------------- the rest of the HUD

        // Two or three small groups at the edges. Everything else shows up only when it changes, needs you, or is asked for.
        public bool HudFull, HideHud; const int PillH = 19; int focusLeft = ViewW; float pointed, MouseOverX, MouseOverY;

        void DrawHud(Pix p)
        {
            if (HideHud) return; hudDt = Clamp(Clock - hudClock, 0, 0.1f); hudClock = Clock; pointed -= hudDt; bool play = Screen == Screen.Play;
            if (hudDay != Day || cardOwner != Company) { hudDay = Day; cardOpen = goalTime = 6; goalSeen = ""; } if (Menu == null && !PhoneOpen) cardOpen -= hudDt;

            // Date and time
            string date = DateText; int w = Pix.Width(date) + Pix.Width(TimeText) + 35; Panel(p, 5, 5, w, PillH);
            if (Night < 0.6f) p.Oval(15, 14, 4, 4, Pix.Mix(Gold, HotPink, Sunset)); else { p.Oval(15, 14, 4, 4, Pix.C(0xEDEBFF)); p.Oval(17, 13, 3, 3, Glass); }
            p.Text(date, 24, 11, TextLight); p.TextR(TimeText, w - 2, 11, Cyan);

            // The goal: always there until your first launch, after that when it moves on
            float g; string goal = GoalText(out g); int step = (int)(Clamp(g, 0, 1) * 10); if (goal != goalSeen) { goalTime = 6; goalSeen = goal; goalStep = step; } else if (step > goalStep) { goalTime = 5; goalStep = step; }
            bool keep = Launches == 0 || HudFull || Guided && Day < Guide.GoalDays && !InShop; // also for the first days, and when you seem stuck (Guide.cs)
            if (keep || goalTime > 0)
            {
                if (Menu == null && !PhoneOpen) goalTime -= hudDt; int room = 2 * Math.Min(ViewW / 2 - w - 12, 111); w = Math.Min(room, Pix.Width(goal) + 18); int gx = (ViewW - w) / 2, gy = 5 - (keep ? 0 : (int)(26 * Clamp(1 - goalTime * 4, 0, 1)));
                Panel(p, gx, gy, w, PillH); p.TextC(Fit(goal, w - 8), ViewW / 2, gy + 3, TextLight); Bar(p, gx + 7, gy + 13, w - 14, 4, g, g >= 1 ? Mint : NeonAt(g * 0.5f));
            }
            DrawCard(p); DrawFocus(p);

            int left = 5, by = ViewH - PillH - 5;
            if (Project != null && play && (!Out || HudFull))
            {
                string done = (int)(Project.Done * 100) + "%"; w = Math.Max(92, Pix.Width(Project.Name) + Pix.Width(done) + 24); Panel(p, left, by, w, PillH); p.Text(Project.Name, left + 7, by + 3, TextLight); p.TextR(done, left + w - 7, by + 3, Project.Done >= 1 ? Gold : Cyan); ProjectBar(p, left + 7, by + 13, w - 14, 4); left += w + 4;
            }
            bool bad = Bugs.Count >= 6; if (Bugs.Count > 0 && (!Out || bad || HudFull)) { string t = "x" + Bugs.Count; w = 24 + Pix.Width(t); p.Soft(left, by, w, PillH, bad ? Pix.C(0x7A2440) : Glass, bad ? Red : GlassEdge); p.Blit(Art.Bug(0, (int)(Clock * 6) % 2), left + 5, by + 5); p.Text(t, left + 18, by + 6, TextLight); left += w + 4; }

            if (play || chipTime > 0) DrawChip(p);

            string tip = Screen == Screen.Coding ? "" : Prompt(); w = Pix.Width(tip) + 16; bool high = ViewW / 2 - w / 2 < left + 2 || ViewW / 2 + w / 2 > focusLeft - 4;
            if (tip != "" && Menu == null && !(Talking && high)) { int x = (ViewW - w) / 2, y = high ? ViewH - 48 : by; p.Soft(x, y, w, PillH, Glass, GlassEdge); p.Text(tip, x + 8, y + 6, TextLight); if (tip.StartsWith("E: ")) { p.Soft(x + 4, y + 3, 12, 13, Cyan, Glass); p.Text("E", x + 8, y + 6, Glass); p.Rect(x + 16, y + 4, 3, 10, Glass); } }
        }

        void ProjectBar(Pix p, int x, int y, int w, int h)
        {
            Bar(p, x, y, w, h, Project.Done / Data.PolishTo, Project.Done >= 1 ? Gold : Project.Done >= Data.LaunchFrom ? Mint : Pix.C(0x4F8DF5));
            foreach (float m in new[] { Data.LaunchFrom, 1 }) p.Rect(x + (int)(w * m / Data.PolishTo), y, 1, h, White);
        }
    }
}
