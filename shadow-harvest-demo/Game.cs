// Shadow Harvest: the rules and the drawing. The window is in Program.cs.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ShadowHarvest
{
    public enum Mat { Wood, Stone, Fang, Glass }
    public enum Screen { Title, Play, DayOver, Won }

    // What the player is pressing this frame.
    public class Controls
    {
        public float X, Y;                 // movement, -1..1
        public bool Act, Fast;             // held down
        public bool Burst, K1, K2, K3, Go; // pressed this frame
    }

    // A silhouette: polygons of (sideways, height) measured from the object's foot.
    // The same outline draws the object and is stretched along the ground for its shadow.
    public class Shape
    {
        public List<PointF[]> Polys = new List<PointF[]>();
        public Shape Add(params float[] v)
        {
            var p = new PointF[v.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = new PointF(v[i * 2], v[i * 2 + 1]);
            Polys.Add(p);
            return this;
        }
        public Shape Blob(float cx, float cz, float r, float wobble)
        {
            var p = new PointF[22];
            for (int i = 0; i < p.Length; i++)
            {
                double a = i * Math.PI * 2 / p.Length;
                float rr = r * (1 + wobble * (float)Math.Sin(a * 5 + cx));
                p[i] = new PointF(cx + rr * (float)Math.Cos(a), cz + rr * (float)Math.Sin(a));
            }
            Polys.Add(p);
            return this;
        }
    }

    public class Thing
    {
        public string Name;
        public float X, Y, Radius, Dir = 1, Depth = 1; // Depth: how much shadow is left to cut
        public Mat Gives;
        public Shape Shape;
        public bool Walks;
        public float WalkTimer, VX, VY;
        public List<PointF[]> Shadow = new List<PointF[]>();
        public RectangleF Bounds;
    }

    public class Creature { public float X, Y, Dir = 1, Wait; }
    public class Floater { public string Text; public float X, Y, Age; public Color Color; }

    public class Game
    {
        // ---- Settings you can play with ----
        public const float W = 1100, H = 700;
        const float DayStart = 0.30f;       // 0 = sunrise, 0.5 = noon, 1 = nightfall
        const float DaySeconds = 80;        // from DayStart to nightfall
        const float WakeTime = 0.78f;       // when shadows start to hunt
        const float PlayerSpeed = 150, CreatureSpeed = 84;
        const float HarvestCost = 0.34f, Regrow = 0.035f;
        const float LightRadius = 82, BurstRadius = 120, BurstPrice = 20;
        const float Top = 190, Bottom = 606;

        public static readonly string[] MatNames = { "Gloomwood", "Nightstone", "Shadow fang", "Duskglass" };
        static readonly Color[] MatColors = {
            Color.FromArgb(120, 190, 130), Color.FromArgb(150, 175, 215),
            Color.FromArgb(240, 130, 110), Color.FromArgb(205, 150, 255) };

        // Recipe costs in the order: wood, stone, fang, glass
        public static readonly int[][] Costs = {
            new[] { 5, 3, 0, 0 }, new[] { 6, 0, 3, 0 }, new[] { 0, 0, 4, 8 } };
        static readonly string[] RecipeNames = { "Obelisk", "Shadow sickle", "Dusk key" };
        static readonly string[] RecipeInfo = {
            "Casts a new shadow", "Harvest twice as fast", "Opens the gate" };

        public Screen Screen = Screen.Title;
        public float Time = DayStart, Clock;
        public int Day = 1;
        public float PX = 420, PY = 470, PDir = 1, Health = 100, Progress;
        public int[] Bag = new int[4];
        public bool HasSickle, HasKey;
        public List<Thing> Things = new List<Thing>();
        public List<Creature> Creatures = new List<Creature>();
        public List<Floater> Floaters = new List<Floater>();
        public Thing Gate;
        public const float LampX = 420, LampY = 430;
        public string DayTitle = "", DayText = "";
        bool woke, everCut, everGlass, moved;
        int obelisks;
        float burstFlash, hurtFlash;
        Random rng = new Random(7);

        static readonly Shape TreeShape = new Shape().Add(-6, 0, 6, 0, 4, 50, -4, 50)
            .Blob(0, 78, 32, 0.07f).Blob(-17, 62, 19, 0.06f).Blob(18, 64, 20, 0.06f);
        static readonly Shape TowerShape = new Shape().Add(
            -30, 0, 30, 0, 25, 118, 33, 124, 33, 150, 20, 150, 20, 138, 7, 138, 7, 150,
            -7, 150, -7, 138, -20, 138, -20, 150, -33, 150, -33, 124, -25, 118);
        static readonly Shape ObeliskShape = new Shape().Add(-13, 0, 13, 0, 9, 104, 0, 122, -9, 104);
        static readonly Shape GateShape = new Shape().Add(-44, 0, -28, 0, -28, 96, -44, 96)
            .Add(28, 0, 44, 0, 44, 96, 28, 96).Add(-54, 94, 54, 94, 46, 116, 0, 128, -46, 116);
        static readonly Shape LampShape = new Shape().Add(-3, 0, 3, 0, 3, 60, -3, 60)
            .Add(-10, 58, 10, 58, 7, 64, -7, 64).Add(-9, 80, 9, 80, 0, 90);
        static readonly Shape WolfShape = new Shape().Add(
            -26, 0, -21, 0, -19, 13, -10, 16, 8, 16, 11, 0, 16, 0, 18, 17, 24, 25, 36, 25, 38, 30,
            29, 36, 27, 44, 22, 37, 13, 33, -14, 30, -24, 31, -40, 20, -36, 18, -25, 22);
        static readonly Shape PlayerShape = new Shape().Add(
            -12, 0, 12, 0, 9, 24, 6, 32, 8, 40, 5, 48, -3, 53, -8, 47, -8, 38, -6, 32, -9, 24);

        public Game()
        {
            AddThing("Tree", 170, 330, 9, Mat.Wood, TreeShape);
            AddThing("Tree", 285, 520, 9, Mat.Wood, TreeShape);
            AddThing("Tree", 590, 290, 9, Mat.Wood, TreeShape);
            AddThing("Tree", 812, 345, 9, Mat.Wood, TreeShape);
            AddThing("Tree", 660, 560, 9, Mat.Wood, TreeShape);
            AddThing("Tower", 700, 325, 28, Mat.Stone, TowerShape);
            Gate = AddThing("Gate", 1010, 300, 0, Mat.Stone, GateShape);
            AddThing("Wolf", 540, 520, 0, Mat.Fang, WolfShape).Walks = true;
            AddThing("Wolf", 880, 500, 0, Mat.Fang, WolfShape).Walks = true;
            CastShadows();
        }

        Thing AddThing(string name, float x, float y, float radius, Mat gives, Shape shape)
        {
            var t = new Thing { Name = name, X = x, Y = y, Radius = radius, Gives = gives, Shape = shape };
            Things.Add(t);
            return t;
        }

        // ---------------------------------------------------------------- rules

        // How far a shadow reaches along the ground for each unit of height.
        // Short at noon, very long as the sun gets close to the horizon.
        public PointF ShadowVector()
        {
            double a = Math.PI * Math.Min(Time, 1);
            float x = (float)(-Math.Cos(a) / Math.Max(Math.Sin(a), 0.33));
            return new PointF(x, 0.42f + 0.36f * Math.Abs(x)); // slanting down the screen keeps long shadows wide
        }

        // Longer shadows give more for each cut.
        public int Yield() { return 1 + (int)(Math.Abs(ShadowVector().X) * 1.4f); }

        static PointF[] Project(PointF[] poly, float x, float y, float dir, float scale, PointF v)
        {
            var r = new PointF[poly.Length];
            for (int i = 0; i < r.Length; i++)
                r[i] = new PointF(x + (poly[i].X * dir + poly[i].Y * v.X) * scale, y + poly[i].Y * v.Y * scale);
            return r;
        }

        void CastShadows()
        {
            var v = ShadowVector();
            foreach (var t in Things)
            {
                t.Shadow.Clear();
                float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
                foreach (var poly in t.Shape.Polys)
                {
                    var p = Project(poly, t.X, t.Y, t.Dir, 1, v);
                    t.Shadow.Add(p);
                    foreach (var q in p)
                    {
                        x0 = Math.Min(x0, q.X); y0 = Math.Min(y0, q.Y);
                        x1 = Math.Max(x1, q.X); y1 = Math.Max(y1, q.Y);
                    }
                }
                t.Bounds = RectangleF.FromLTRB(x0, y0, x1, y1);
            }
        }

        static bool Inside(PointF[] p, float x, float y)
        {
            bool c = false;
            for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
                if ((p[i].Y > y) != (p[j].Y > y) &&
                    x < (p[j].X - p[i].X) * (y - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X) c = !c;
            return c;
        }

        // Checks a few points around the feet, so thin shadows aren't fiddly to stand in.
        public bool InShadow(Thing t, float x, float y)
        {
            var b = t.Bounds; b.Inflate(10, 10);
            if (!b.Contains(x, y)) return false;
            foreach (var p in t.Shadow)
                if (Inside(p, x, y) || Inside(p, x - 8, y) || Inside(p, x + 8, y) ||
                    Inside(p, x, y - 7) || Inside(p, x, y + 7)) return true;
            return false;
        }

        // Finds what can be cut here. Two different shadows together make Duskglass.
        public bool FindCut(float x, float y, out Thing a, out Thing b)
        {
            a = null; b = null;
            foreach (var t in Things)
            {
                if (t.Depth < HarvestCost || !InShadow(t, x, y)) continue;
                if (a == null) a = t;
                else if (b == null && t.Gives != a.Gives) b = t;
            }
            return a != null;
        }

        public bool InLight(float x, float y)
        {
            float dx = x - LampX, dy = (y - LampY) * 1.5f;
            return dx * dx + dy * dy < LightRadius * LightRadius;
        }

        public bool CanSleep { get { return Time > 0.72f && InLight(PX, PY); } }

        public bool CanAfford(int r)
        {
            for (int i = 0; i < 4; i++) if (Bag[i] < Costs[r][i]) return false;
            return true;
        }

        void Say(string text, float x, float y, Color c)
        {
            Floaters.Add(new Floater { Text = text, X = x, Y = y, Color = c });
        }

        public void Update(float dt, Controls c)
        {
            Clock += dt;
            if (Screen == Screen.Title) { if (c.Go) Screen = Screen.Play; return; }
            if (Screen == Screen.Won) return;
            if (Screen == Screen.DayOver) { if (c.Go) StartDay(); return; }

            Time = Math.Min(1, Time + dt * (c.Fast ? 5 : 1) * (1 - DayStart) / DaySeconds);
            burstFlash = Math.Max(0, burstFlash - dt * 2.5f);
            hurtFlash = Math.Max(0, hurtFlash - dt * 3);
            for (int i = Floaters.Count - 1; i >= 0; i--)
                if ((Floaters[i].Age += dt) > 1.5f) Floaters.RemoveAt(i);

            MovePlayer(dt, c);
            MoveWolves(dt);
            CastShadows();
            foreach (var t in Things) t.Depth = Math.Min(1, t.Depth + Regrow * dt);

            if (c.Act && CanSleep)
            {
                EndDay("You slept in the lamplight", "Your shadow has grown back.");
                return;
            }
            Harvest(dt, c);
            Craft(c);
            if (c.Burst) Burst();
            MoveCreatures(dt);

            if (Time >= 1 && !InLight(PX, PY)) Hurt(10 * dt);
            if (Health <= 0)
            {
                for (int i = 0; i < 4; i++) Bag[i] /= 2;
                EndDay("You faded away", "With no shadow left, you vanished. Half of your materials are gone.");
                return;
            }
            if (HasKey && Math.Abs(PX - Gate.X) < 34 && Math.Abs(PY - Gate.Y) < 26) Screen = Screen.Won;
        }

        void MovePlayer(float dt, Controls c)
        {
            float len = (float)Math.Sqrt(c.X * c.X + c.Y * c.Y);
            if (len > 0.01f)
            {
                moved = true;
                PX += c.X / len * PlayerSpeed * dt;
                PY += c.Y / len * PlayerSpeed * dt;
                if (Math.Abs(c.X) > 0.1f) PDir = Math.Sign(c.X);
            }
            foreach (var t in Things)
            {
                if (t.Radius <= 0) continue;
                float dx = PX - t.X, dy = (PY - t.Y) * 2, r = t.Radius + 9;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < r && d > 0.01f) { PX = t.X + dx / d * r; PY = t.Y + dy / d * r / 2; }
            }
            PX = Clamp(PX, 20, W - 20);
            PY = Clamp(PY, Top, Bottom);
        }

        static float Clamp(float v, float a, float b) { return Math.Max(a, Math.Min(b, v)); }

        void MoveWolves(float dt)
        {
            foreach (var t in Things)
            {
                if (!t.Walks) continue;
                t.WalkTimer -= dt;
                if (t.WalkTimer <= 0)
                {
                    bool rest = rng.NextDouble() < 0.55;
                    double a = rng.NextDouble() * Math.PI * 2;
                    t.VX = rest ? 0 : (float)Math.Cos(a) * 32;
                    t.VY = rest ? 0 : (float)Math.Sin(a) * 16;
                    t.WalkTimer = 2 + (float)rng.NextDouble() * 3;
                }
                t.X += t.VX * dt; t.Y += t.VY * dt;
                if (t.X < 480 || t.X > 1000) { t.VX = -t.VX; t.X = Clamp(t.X, 480, 1000); }
                if (t.Y < 430 || t.Y > 590) { t.VY = -t.VY; t.Y = Clamp(t.Y, 430, 590); }
                if (Math.Abs(t.VX) > 1) t.Dir = Math.Sign(t.VX);
            }
        }

        void Harvest(float dt, Controls c)
        {
            Thing a, b;
            if (!c.Act || !FindCut(PX, PY, out a, out b)) { Progress = 0; return; }
            Progress += dt / (HasSickle ? 0.45f : 0.9f);
            if (Progress < 1) return;
            Progress = 0;
            a.Depth -= HarvestCost;
            Mat m = a.Gives;
            int n = Yield();
            if (b != null) { b.Depth -= HarvestCost; m = Mat.Glass; n = Math.Max(1, n - 1); everGlass = true; }
            Bag[(int)m] += n;
            everCut = true;
            Say("+" + n + " " + MatNames[(int)m], PX, PY - 62, MatColors[(int)m]);
        }

        void Craft(Controls c)
        {
            int r = c.K1 ? 0 : c.K2 ? 1 : c.K3 ? 2 : -1;
            if (r < 0) return;
            string no = null;
            float ox = Clamp(PX + PDir * 34, 30, W - 30);
            if ((r == 1 && HasSickle) || (r == 2 && HasKey)) no = "You already have that";
            else if (!CanAfford(r)) no = "Not enough materials";
            else if (r == 0)
            {
                if (obelisks >= 6) no = "Six obelisks is the limit";
                foreach (var t in Things)
                    if (!t.Walks && Math.Abs(t.X - ox) < t.Radius + 18 && Math.Abs(t.Y - PY) < 18) no = "No room here";
                if (Math.Abs(LampX - ox) < 24 && Math.Abs(LampY - PY) < 18) no = "No room here";
            }
            if (no != null) { Say(no, PX, PY - 62, Color.White); return; }
            for (int i = 0; i < 4; i++) Bag[i] -= Costs[r][i];
            if (r == 0) { AddThing("Obelisk", ox, PY, 13, Mat.Stone, ObeliskShape); obelisks++; }
            if (r == 1) HasSickle = true;
            if (r == 2) HasKey = true;
            Say(RecipeNames[r] + " made!", PX, PY - 62, Color.White);
        }

        // Spend a piece of your own shadow to destroy nearby creatures.
        void Burst()
        {
            if (Health <= BurstPrice) { Say("Your shadow is too weak", PX, PY - 62, Color.White); return; }
            Health -= BurstPrice;
            burstFlash = 1;
            for (int i = Creatures.Count - 1; i >= 0; i--)
            {
                float dx = Creatures[i].X - PX, dy = Creatures[i].Y - PY;
                if (dx * dx + dy * dy > BurstRadius * BurstRadius) continue;
                Say("+2 " + MatNames[2], Creatures[i].X, Creatures[i].Y - 40, MatColors[2]);
                Bag[2] += 2;
                Creatures.RemoveAt(i);
            }
        }

        void MoveCreatures(float dt)
        {
            if (!woke && Time >= WakeTime)
            {
                woke = true;
                int extra = Math.Min(Day - 1, 3);
                foreach (var t in Things)
                {
                    if (!t.Walks && (t.Name != "Tree" || extra-- <= 0)) continue;
                    Creatures.Add(new Creature { X = t.X, Y = t.Y, Wait = 1.5f });
                    Say("It's awake!", t.X, t.Y - 60, MatColors[2]);
                }
            }
            foreach (var k in Creatures)
            {
                if (k.Wait > 0) { k.Wait -= dt; continue; }
                float dx = PX - k.X, dy = PY - k.Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 14)
                {
                    float nx = k.X + dx / d * CreatureSpeed * dt, ny = k.Y + dy / d * CreatureSpeed * dt;
                    if (!InLight(nx, ny)) { k.X = nx; k.Y = ny; }
                    if (Math.Abs(dx) > 4) k.Dir = Math.Sign(dx);
                }
                foreach (var o in Creatures) // keep them from standing on top of each other
                {
                    float ex = k.X - o.X, ey = k.Y - o.Y;
                    if (o != k && ex * ex + ey * ey < 900) { k.X += (ex >= 0 ? 1 : -1) * 30 * dt; k.Y += (ey >= 0 ? 1 : -1) * 20 * dt; }
                }
                if (d < 32 && !InLight(PX, PY)) Hurt(20 * dt);
            }
        }

        void Hurt(float n) { Health = Math.Max(0, Health - n); hurtFlash = 1; }

        void EndDay(string title, string text)
        {
            DayTitle = title; DayText = text;
            Screen = Screen.DayOver;
            Progress = 0;
        }

        void StartDay()
        {
            Day++;
            Time = DayStart; Health = 100; woke = false;
            burstFlash = hurtFlash = 0;
            Creatures.Clear(); Floaters.Clear();
            foreach (var t in Things) t.Depth = 1;
            PX = LampX; PY = LampY + 40;
            CastShadows();
            Screen = Screen.Play;
        }

        string Tip()
        {
            if (Time >= 1) return CanSleep ? "You're safe in the light. Hold E to sleep." : "Night! Everything is shadow now. Run to the lamp!";
            if (CanSleep) return "Hold E to sleep and start a new day, or go back out for more.";
            if (Creatures.Count > 0) return "The shadows are awake! Press Space to burst them, or run to the lamp.";
            if (woke && !HasKey) return "You beat the awake shadows. Keep cutting, but be at the lamp by night.";
            if (HasKey) return "You have the Dusk key. Walk into the gate on the right.";
            if (!moved) return "Move with WASD or the arrow keys.";
            if (!everCut) return "Stand in a shadow, not next to the tree itself, and hold E to cut it.";
            if (Time > 0.66f) return "The sun is setting. Longer shadows give more, but they'll wake up soon.";
            if (CanAfford(2)) return "Press 3 to make the Dusk key.";
            if (CanAfford(1) && !HasSickle) return "Press 2 to make the sickle.";
            if (CanAfford(0) && obelisks == 0) return "Press 1 to place an obelisk. Put it where its shadow will cross a tree's.";
            if (!everGlass) return "Cut where two different shadows cross (purple) to get Duskglass.";
            return "Hold T to speed up the sun. Collect 8 Duskglass and 4 fangs for the key.";
        }

        // -------------------------------------------------------------- drawing

        static readonly float[] SkyTimes = { 0.30f, 0.50f, 0.68f, 0.84f, 0.95f, 1.00f };
        static readonly Color[] SkyColors = {
            Color.FromArgb(214, 205, 150), Color.FromArgb(232, 220, 170), Color.FromArgb(238, 190, 120),
            Color.FromArgb(226, 120, 78), Color.FromArgb(116, 62, 92), Color.FromArgb(44, 36, 74) };

        static Color Mix(Color a, Color b, float k)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * k), (int)(a.G + (b.G - a.G) * k), (int)(a.B + (b.B - a.B) * k));
        }

        Color GroundColor()
        {
            for (int i = 1; i < SkyTimes.Length; i++)
                if (Time <= SkyTimes[i])
                    return Mix(SkyColors[i - 1], SkyColors[i], Clamp((Time - SkyTimes[i - 1]) / (SkyTimes[i] - SkyTimes[i - 1]), 0, 1));
            return SkyColors[SkyColors.Length - 1];
        }

        static readonly Font FTitle = new Font("Georgia", 46, FontStyle.Bold, GraphicsUnit.Pixel);
        static readonly Font FHead = new Font("Georgia", 32, FontStyle.Bold, GraphicsUnit.Pixel);
        static readonly Font FBody = new Font("Segoe UI", 18, FontStyle.Regular, GraphicsUnit.Pixel);
        static readonly Font FBold = new Font("Segoe UI", 16, FontStyle.Bold, GraphicsUnit.Pixel);
        static readonly Font FSmall = new Font("Segoe UI", 14, FontStyle.Regular, GraphicsUnit.Pixel);
        static readonly Color Ink = Color.FromArgb(28, 22, 44);
        static readonly Color Paper = Color.FromArgb(250, 242, 222);

        static void Text(Graphics g, string s, Font f, Color c, float x, float y, StringAlignment align)
        {
            using (var b = new SolidBrush(c))
            using (var sf = new StringFormat(StringFormat.GenericTypographic) { Alignment = align })
                g.DrawString(s, f, b, x, y, sf);
        }

        static void Fill(Graphics g, Color c, float x, float y, float w, float h)
        {
            using (var b = new SolidBrush(c)) g.FillRectangle(b, x, y, w, h);
        }

        static GraphicsPath PathOf(List<PointF[]> polys)
        {
            var p = new GraphicsPath(FillMode.Winding);
            foreach (var q in polys)
            {
                // All outlines must turn the same way, or overlapping parts cancel out.
                float area = 0;
                for (int i = 0, j = q.Length - 1; i < q.Length; j = i++) area += (q[j].X + q[i].X) * (q[j].Y - q[i].Y);
                if (area >= 0) { p.AddPolygon(q); continue; }
                var r = (PointF[])q.Clone(); Array.Reverse(r); p.AddPolygon(r);
            }
            return p;
        }

        static GraphicsPath Upright(Shape s, float x, float y, float dir)
        {
            var list = new List<PointF[]>();
            foreach (var poly in s.Polys) list.Add(Project(poly, x, y, dir, 1, new PointF(0, -1)));
            return PathOf(list);
        }

        public void Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            var ground = GroundColor();
            g.Clear(ground);
            DrawGround(g, ground);
            DrawShadows(g);
            DrawLight(g);
            DrawUprights(g);
            DrawEffects(g);
            if (Screen == Screen.Play) DrawHud(g);
            else DrawCard(g);
        }

        void DrawGround(Graphics g, Color ground)
        {
            var r = new Random(3);
            using (var b = new SolidBrush(Mix(ground, Ink, 0.10f)))
                for (int i = 0; i < 130; i++)
                {
                    float x = (float)r.NextDouble() * W, y = 150 + (float)r.NextDouble() * 480;
                    g.FillEllipse(b, x, y, 3 + i % 6, 2);
                }
        }

        void DrawShadows(Graphics g)
        {
            var paths = new List<GraphicsPath>();
            foreach (var t in Things)
            {
                var p = PathOf(t.Shadow);
                paths.Add(p);
                using (var b = new SolidBrush(Color.FromArgb(40 + (int)(120 * t.Depth), Ink))) g.FillPath(b, p);
            }
            // Purple where two different shadows cross.
            using (var b = new SolidBrush(Color.FromArgb(150, 150, 70, 230)))
                for (int i = 0; i < paths.Count; i++)
                    for (int j = i + 1; j < paths.Count; j++)
                    {
                        Thing s = Things[i], t = Things[j];
                        if (s.Gives == t.Gives || s.Depth < HarvestCost || t.Depth < HarvestCost || !s.Bounds.IntersectsWith(t.Bounds)) continue;
                        g.SetClip(paths[i]);
                        g.FillPath(b, paths[j]);
                        g.ResetClip();
                    }
            foreach (var p in paths) p.Dispose();

            // Your own shadow shrinks as you lose it.
            var mine = new List<PointF[]>();
            foreach (var poly in PlayerShape.Polys) mine.Add(Project(poly, PX, PY, PDir, 0.25f + 0.75f * Health / 100, ShadowVector()));
            using (var p = PathOf(mine))
            using (var b = new SolidBrush(Color.FromArgb(190, 20, 60, 90))) g.FillPath(b, p);
        }

        void DrawLight(Graphics g)
        {
            float k = Clamp((Time - 0.6f) / 0.3f, 0.12f, 1), flick = 1 + 0.02f * (float)Math.Sin(Clock * 7);
            for (int i = 0; i < 3; i++)
            {
                float r = LightRadius * (1 - i * 0.22f) * flick;
                using (var b = new SolidBrush(Color.FromArgb((int)(75 * k), 255, 225, 130)))
                    g.FillEllipse(b, LampX - r, LampY - r / 1.5f, r * 2, r * 2 / 1.5f);
            }
        }

        void DrawUprights(Graphics g)
        {
            var order = new List<KeyValuePair<float, Action>>();
            foreach (var t in Things) { var q = t; order.Add(new KeyValuePair<float, Action>(t.Y, () => DrawThing(g, q))); }
            foreach (var k in Creatures) { var q = k; order.Add(new KeyValuePair<float, Action>(k.Y, () => DrawCreature(g, q))); }
            order.Add(new KeyValuePair<float, Action>(LampY, () => DrawLamp(g)));
            order.Add(new KeyValuePair<float, Action>(PY, () => DrawPlayer(g)));
            order.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var o in order) o.Value();
        }

        void DrawThing(Graphics g, Thing t)
        {
            Color c = t.Gives == Mat.Wood ? Color.FromArgb(38, 66, 60) : t.Gives == Mat.Fang ? Color.FromArgb(84, 54, 60) : Color.FromArgb(62, 62, 92);
            c = Mix(c, Ink, Clamp((Time - 0.6f) * 2, 0, 0.7f));
            using (var p = Upright(t.Shape, t.X, t.Y, t.Dir))
            using (var b = new SolidBrush(c)) g.FillPath(b, p);
            if (t.Name == "Tower") Fill(g, Color.FromArgb(255, 214, 120), t.X - 4, t.Y - 98, 8, 16);
            if (t == Gate)
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(Clock * 3);
                Fill(g, HasKey ? Color.FromArgb(150 + (int)(90 * pulse), 190, 120, 255) : Color.FromArgb(225, 24, 18, 38), t.X - 28, t.Y - 95, 56, 95);
                if (!HasKey) Text(g, "Locked", FSmall, Paper, t.X, t.Y - 58, StringAlignment.Center);
            }
        }

        void DrawLamp(Graphics g)
        {
            using (var p = Upright(LampShape, LampX, LampY, 1))
            using (var b = new SolidBrush(Ink)) g.FillPath(b, p);
            Fill(g, Color.FromArgb(255, 226, 130), LampX - 6, LampY - 80, 12, 16);
        }

        void DrawPlayer(Graphics g)
        {
            using (var p = Upright(PlayerShape, PX, PY, PDir))
            using (var b = new SolidBrush(hurtFlash > 0.3f ? Color.FromArgb(255, 120, 110) : Color.FromArgb(20, 110, 130)))
            using (var pen = new Pen(Paper, 2)) { g.DrawPath(pen, p); g.FillPath(b, p); }
            Fill(g, Color.FromArgb(255, 235, 190), PX + (PDir > 0 ? 0 : -6), PY - 45, 6, 6);
        }

        void DrawCreature(Graphics g, Creature k)
        {
            float bob = (float)Math.Sin(Clock * 9 + k.X * 0.05f) * 2;
            using (var p = Upright(WolfShape, k.X, k.Y + bob, k.Dir))
            using (var b = new SolidBrush(Color.FromArgb(k.Wait > 0 ? 130 : 235, 14, 6, 28)))
            using (var pen = new Pen(Color.FromArgb(200, 255, 90, 80), 1.5f)) { g.FillPath(b, p); g.DrawPath(pen, p); }
            Fill(g, Color.FromArgb(255, 90, 80), k.X + 26 * k.Dir - 2, k.Y + bob - 33, 5, 4);
        }

        void DrawEffects(Graphics g)
        {
            if (burstFlash > 0)
            {
                float r = BurstRadius * (1.1f - burstFlash * 0.6f);
                using (var pen = new Pen(Color.FromArgb((int)(220 * burstFlash), 120, 230, 255), 8)) g.DrawEllipse(pen, PX - r, PY - 20 - r * 0.7f, r * 2, r * 1.4f);
            }
            if (Progress > 0)
            {
                Fill(g, Ink, PX - 27, PY - 72, 54, 9);
                Fill(g, Paper, PX - 25, PY - 70, 50 * Math.Min(1, Progress), 5);
            }
            foreach (var f in Floaters)
            {
                int a = (int)(255 * Clamp(2 - f.Age * 1.4f, 0, 1));
                float y = f.Y - f.Age * 30, w = g.MeasureString(f.Text, FBold).Width;
                Fill(g, Color.FromArgb(a * 4 / 5, Ink), f.X - w / 2 - 4, y - 2, w + 8, 25);
                Text(g, f.Text, FBold, Color.FromArgb(a, f.Color), f.X, y, StringAlignment.Center);
            }
        }

        void DrawHud(Graphics g)
        {
            Fill(g, Ink, -2, -2, W + 4, 78);
            Text(g, "Your shadow", FSmall, Paper, 20, 12, StringAlignment.Near);
            Fill(g, Color.FromArgb(70, 62, 96), 20, 36, 190, 18);
            Fill(g, Health < 35 ? Color.FromArgb(255, 110, 95) : Color.FromArgb(90, 200, 220), 20, 36, 190 * Health / 100, 18);
            Text(g, (int)Math.Ceiling(Health) + "%", FBold, Paper, 220, 34, StringAlignment.Near);

            // The sun crosses the bar from left to right.
            float x0 = 300, x1 = 610, k = (Time - DayStart) / (1 - DayStart), wake = (WakeTime - DayStart) / (1 - DayStart);
            Fill(g, Color.FromArgb(70, 62, 96), x0, 50, x1 - x0, 6);
            Fill(g, Color.FromArgb(255, 110, 95), x0 + (x1 - x0) * wake, 50, (x1 - x0) * (1 - wake), 6);
            float sx = x0 + (x1 - x0) * k, sy = 53;
            using (var b = new SolidBrush(Time >= 1 ? Color.FromArgb(200, 200, 240) : Color.FromArgb(255, 205, 90))) g.FillEllipse(b, sx - 10, sy - 10, 20, 20);
            string name = Time < 0.45f ? "Morning" : Time < 0.56f ? "Noon" : Time < 0.72f ? "Afternoon" : Time < 1 ? "Sunset" : "Night";
            Text(g, "Day " + Day + ", " + name, FBold, Paper, x0, 12, StringAlignment.Near);
            Text(g, "Each cut gives " + Yield(), FSmall, Color.FromArgb(255, 205, 90), x1, 14, StringAlignment.Far);

            for (int i = 0; i < 4; i++)
            {
                float x = 700 + i * 105;
                Text(g, Bag[i].ToString(), FHead, MatColors[i], x, 6, StringAlignment.Center);
                Text(g, MatNames[i], FSmall, Paper, x, 48, StringAlignment.Center);
            }

            string tip = Tip();
            float w = g.MeasureString(tip, FBody).Width + 30;
            Fill(g, Color.FromArgb(215, Ink), W / 2 - w / 2, 88, w, 36);
            Text(g, tip, FBody, Paper, W / 2, 93, StringAlignment.Center);

            for (int r = 0; r < 3; r++)
            {
                float x = 20 + r * 357;
                bool have = (r == 1 && HasSickle) || (r == 2 && HasKey), can = !have && CanAfford(r);
                Fill(g, can ? Color.FromArgb(92, 60, 150) : Color.FromArgb(225, Ink), x, 630, 346, 60);
                Text(g, (r + 1).ToString(), FHead, can ? Color.FromArgb(255, 205, 90) : Color.FromArgb(150, 145, 175), x + 24, 639, StringAlignment.Center);
                Text(g, RecipeNames[r], FBold, Paper, x + 50, 636, StringAlignment.Near);
                Text(g, RecipeInfo[r], FSmall, Color.FromArgb(205, 198, 225), x + 336, 638, StringAlignment.Far);
                string cost = "";
                for (int i = 0; i < 4; i++) if (Costs[r][i] > 0) cost += (cost == "" ? "" : "  +  ") + Costs[r][i] + " " + MatNames[i];
                Text(g, have ? "You have this" : cost, FSmall, can ? Paper : Color.FromArgb(205, 198, 225), x + 50, 662, StringAlignment.Near);
            }
        }

        void DrawCard(Graphics g)
        {
            Fill(g, Color.FromArgb(150, Ink), -2, -2, W + 4, H + 4);
            float h = Screen == Screen.Title ? 420 : 240, y = (H - h) / 2;
            Fill(g, Ink, 200, y, 700, h);
            string title = DayTitle, go = "Press Enter to start day " + (Day + 1);
            string[] lines = { DayText };
            if (Screen == Screen.Title)
            {
                title = "Shadow Harvest";
                go = "Press Enter to start";
                lines = new[] {
                    "You don't gather things. You gather their shadows.", "",
                    "Trees cast Gloomwood, stone casts Nightstone, wolves cast fangs.",
                    "Where two different shadows cross, you get Duskglass.",
                    "Near sunset, shadows grow long and rich. Then they wake up.",
                    "Your own shadow is your health. Get back to the lamp by night.", "",
                    "WASD: move     E: cut or sleep     Space: burst     T: speed up the sun" };
            }
            if (Screen == Screen.Won)
            {
                title = "The gate opens";
                go = "That's the end of the demo. Press Esc to close.";
                lines = new[] { "Beyond it lies a shadow as wide as the world,", "and nothing there to cast it." };
            }
            Text(g, title, Screen == Screen.Title ? FTitle : FHead, Paper, W / 2, y + 26, StringAlignment.Center);
            float ly = y + (Screen == Screen.Title ? 102 : 90);
            foreach (var l in lines) { Text(g, l, FBody, Color.FromArgb(222, 214, 236), W / 2, ly, StringAlignment.Center); ly += l == "" ? 14 : 30; }
            Text(g, go, FBody, Color.FromArgb(255, 205, 90), W / 2, y + h - 48, StringAlignment.Center);
        }
    }
}
