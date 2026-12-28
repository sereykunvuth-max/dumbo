// All drawing. Everything is made of simple shapes, so there are no image files.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace FishingVillage
{
    public partial class Game
    {
        static readonly Color Navy = Color.FromArgb(29, 46, 66), Cream = Color.FromArgb(255, 246, 224), Coral = Color.FromArgb(230, 98, 74),
            Teal = Color.FromArgb(36, 132, 138), Gold = Color.FromArgb(246, 190, 72), Wood = Color.FromArgb(162, 116, 76), Muted_ = Color.FromArgb(118, 116, 112);

        static Font MakeFont(string name, float size, FontStyle style) { return new Font(name, size, style, GraphicsUnit.Pixel); }
        static readonly Font FTitle = MakeFont("Georgia", 74, FontStyle.Bold), FHead = MakeFont("Georgia", 30, FontStyle.Bold), FBig = MakeFont("Segoe UI", 24, FontStyle.Bold),
            FBody = MakeFont("Segoe UI", 18, FontStyle.Regular), FBold = MakeFont("Segoe UI", 18, FontStyle.Bold), FSmall = MakeFont("Segoe UI", 14, FontStyle.Regular), FSign = MakeFont("Segoe UI", 13, FontStyle.Bold);

        Bitmap ground;
        readonly Dictionary<int, Bitmap> glows = new Dictionary<int, Bitmap>();
        readonly Dictionary<string, Bitmap> pictures = new Dictionary<string, Bitmap>();
        float groundScale;

        // ------------------------------------------------------------- helpers

        static Color A(int alpha, Color c) { return Color.FromArgb(Math.Max(0, Math.Min(255, alpha)), c.R, c.G, c.B); }

        static Color Mix(Color a, Color b, float k)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * k), (int)(a.G + (b.G - a.G) * k), (int)(a.B + (b.B - a.B) * k));
        }

        static void Rect(Graphics g, Color c, float x, float y, float w, float h) { using (var b = new SolidBrush(c)) g.FillRectangle(b, x, y, w, h); }
        static void Oval(Graphics g, Color c, float cx, float cy, float w, float h) { using (var b = new SolidBrush(c)) g.FillEllipse(b, cx - w / 2, cy - h / 2, w, h); }

        static PointF[] Pts(params float[] v)
        {
            var p = new PointF[v.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = new PointF(v[i * 2], v[i * 2 + 1]);
            return p;
        }
        static void Poly(Graphics g, Color c, params float[] v) { using (var b = new SolidBrush(c)) g.FillPolygon(b, Pts(v)); }
        static void Stroke(Graphics g, Color c, float width, params float[] v)
        {
            using (var p = new Pen(c, width) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(p, Pts(v));
        }

        static GraphicsPath RoundPath(float x, float y, float w, float h, float r)
        {
            var p = new GraphicsPath();
            r = Math.Min(r, Math.Min(w, h) / 2); float d = r * 2;
            p.AddArc(x, y, d, d, 180, 90); p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90); p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
        static void Round(Graphics g, Color c, float x, float y, float w, float h, float r)
        {
            if (w <= 1 || h <= 1) return;
            using (var p = RoundPath(x, y, w, h, r)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
        }

        static void Text(Graphics g, string s, Font f, Color c, float x, float y, StringAlignment align)
        {
            using (var b = new SolidBrush(c))
            using (var sf = new StringFormat(StringFormat.GenericTypographic) { Alignment = align })
            { sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces; g.DrawString(s, f, b, x, y, sf); }
        }
        static void Wrapped(Graphics g, string s, Font f, Color c, RectangleF r, StringAlignment align)
        {
            using (var b = new SolidBrush(c)) using (var sf = new StringFormat { Alignment = align }) g.DrawString(s, f, b, r, sf);
        }
        static float Width(Graphics g, string s, Font f) { return g.MeasureString(s, f, 2000, StringFormat.GenericTypographic).Width; }

        static void Panel(Graphics g, float x, float y, float w, float h)
        {
            Round(g, Color.FromArgb(70, 0, 0, 0), x + 3, y + 7, w, h, 16);
            Round(g, Wood, x, y, w, h, 16);
            Round(g, Cream, x + 5, y + 5, w - 10, h - 10, 12);
        }

        // ---------------------------------------------------------------- frame

        // Draws the 1100 x 700 view, scaled by s, with its corner at (ox, oy).
        public void Draw(Graphics g, float s, float ox, float oy)
        {
            if (ground == null || Math.Abs(groundScale - s) > 0.0001f) { if (ground != null) ground.Dispose(); ground = DrawGround(s); groundScale = s; foreach (var b in glows.Values) b.Dispose(); glows.Clear(); foreach (var b in pictures.Values) b.Dispose(); pictures.Clear(); }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
            float shake = Shake * Shake * 5;
            int cx = (int)Math.Round((CamX + shake * Math.Sin(Clock * 71)) * s), cy = (int)Math.Round((CamY + shake * Math.Cos(Clock * 83)) * s);
            cx = Math.Max(0, Math.Min(cx, ground.Width - (int)(ViewW * s))); cy = Math.Max(0, Math.Min(cy, ground.Height - (int)(ViewH * s)));
            int vw = (int)Math.Ceiling(ViewW * s), vh = (int)Math.Ceiling(ViewH * s);
            g.ResetTransform();
            g.SetClip(new Rectangle((int)ox, (int)oy, vw, vh));
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(ground, new Rectangle((int)ox, (int)oy, vw, vh), new Rectangle(cx, cy, vw, vh), GraphicsUnit.Pixel);
            g.CompositingMode = CompositingMode.SourceOver;
            g.InterpolationMode = InterpolationMode.Bilinear;

            var world = new Matrix(s, 0, 0, s, (int)ox - cx, (int)oy - cy);
            var view = new Matrix(s, 0, 0, s, (int)ox, (int)oy);
            float vx = cx / s, vy = cy / s;
            g.Transform = world;
            DrawWater(g, vx, vy);
            DrawFishingUnder(g);
            DrawSprites(g, vx, vy);
            DrawFishingOver(g);
            foreach (var p in Particles) { float k = p.Life / p.Max; Oval(g, A((int)(p.Color.A * Math.Min(1, k * 1.6f)), p.Color), p.X, p.Y, p.Size * (1.5f - k * 0.5f), p.Size * (1.5f - k * 0.5f)); }
            g.Transform = view;
            DrawDarkness(g);
            g.Transform = world;
            DrawGlows(g);
            if (Playing) { DrawMarker(g, vx, vy); DrawBubbles(g); DrawFloaters(g); }
            g.Transform = view;
            if (Playing)
            {
                DrawHud(g);
                if (Fishing == Fishing.Fight) DrawFight(g);
                if (Fishing == Fishing.Card) DrawCard(g);
            }
            if (Fade > 0) Rect(g, A((int)(255 * Math.Min(1, Fade)), Navy), -2, -2, ViewW + 4, ViewH + 4);
            if (BannerTime > 0 && Menu == null && Fishing != Fishing.Card) DrawBanner(g);
            if (Menu != null) DrawMenu(g);
            g.ResetTransform(); g.ResetClip();
            world.Dispose(); view.Dispose();
        }

        // Draws something that doesn't move once, keeps the picture, and reuses it. The box is in world coordinates.
        void Still(Graphics g, string key, float left, float top, float w, float h, Action<Graphics> draw)
        {
            Bitmap b;
            if (!pictures.TryGetValue(key, out b))
            {
                b = new Bitmap((int)Math.Ceiling(w * groundScale), (int)Math.Ceiling(h * groundScale), PixelFormat.Format32bppPArgb);
                using (var q = Graphics.FromImage(b))
                {
                    q.SmoothingMode = SmoothingMode.AntiAlias; q.TextRenderingHint = TextRenderingHint.AntiAlias;
                    q.ScaleTransform(groundScale, groundScale); q.TranslateTransform(-left, -top);
                    draw(q);
                }
                pictures[key] = b;
            }
            var p = new[] { new PointF(left, top) };
            using (var m = g.Transform) { m.TransformPoints(p); g.ResetTransform(); g.DrawImageUnscaled(b, (int)Math.Round(p[0].X), (int)Math.Round(p[0].Y)); g.Transform = m; }
        }

        // Lights are drawn once at their final size and brightness, then reused. Blending them fresh every frame is far too slow.
        Bitmap Glow(int radius, int step)
        {
            int key = radius * 100 + step; Bitmap b;
            if (glows.TryGetValue(key, out b)) return b;
            b = new Bitmap(radius * 2, (int)(radius * 1.6f), PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(b))
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, b.Width, b.Height);
                using (var br = new PathGradientBrush(path) { CenterColor = Color.FromArgb(15 * step, 255, 214, 130), SurroundColors = new[] { Color.FromArgb(0, 255, 190, 90) } }) g.FillPath(br, path);
            }
            return glows[key] = b;
        }

        // ------------------------------------------------- ground (drawn once)

        static GraphicsPath CoastShape(float offset)
        {
            var pts = new List<PointF>();
            for (float y = -20; y <= WorldH + 20; y += 10) pts.Add(new PointF(CoastX(y) + offset * (1 + 0.12f * (float)Math.Sin(y / 90 + offset)), y));
            pts.Add(new PointF(-20, WorldH + 20)); pts.Add(new PointF(-20, -20));
            var p = new GraphicsPath(); p.AddPolygon(pts.ToArray()); return p;
        }

        Bitmap DrawGround(float s)
        {
            var bmp = new Bitmap((int)Math.Ceiling(WorldW * s) + 2, (int)Math.Ceiling(WorldH * s) + 2, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Clear(Color.FromArgb(24, 84, 122));
                g.ScaleTransform(s, s);
                float[] offs = { 1080, 720, 470, 270, 130, 46 };
                Color[] sea = { Color.FromArgb(28, 98, 136), Color.FromArgb(34, 114, 150), Color.FromArgb(42, 132, 164), Color.FromArgb(56, 152, 178), Color.FromArgb(82, 176, 192), Color.FromArgb(126, 204, 206) };
                for (int i = 0; i < offs.Length; i++) using (var p = CoastShape(offs[i])) using (var b = new SolidBrush(sea[i])) g.FillPath(b, p);
                using (var p = CoastShape(6)) using (var b = new SolidBrush(Color.FromArgb(196, 172, 122))) g.FillPath(b, p);
                using (var p = CoastShape(0)) using (var b = new SolidBrush(Color.FromArgb(240, 220, 168))) g.FillPath(b, p);
                var r = new Random(5);
                for (int i = 0; i < 500; i++) { float y = (float)r.NextDouble() * WorldH; Oval(g, Color.FromArgb(70, 176, 146, 96), CoastX(y) - 6 - (float)r.NextDouble() * 60, y, 4, 2.5f); }
                using (var p = CoastShape(-66)) using (var b = new SolidBrush(Color.FromArgb(120, 164, 92))) g.FillPath(b, p);
                using (var p = CoastShape(-74)) using (var b = new SolidBrush(Color.FromArgb(142, 186, 104))) g.FillPath(b, p);
                for (int i = 0; i < 44; i++) // soft patches in the grass
                {
                    float y = (float)r.NextDouble() * WorldH, x = (float)r.NextDouble() * (CoastX(y) - 210);
                    Oval(g, i % 2 == 0 ? Color.FromArgb(60, 170, 206, 118) : Color.FromArgb(50, 100, 152, 84), x, y, 90 + r.Next(110), 40 + r.Next(50));
                }
                foreach (var path in Paths) using (var pen = new Pen(Color.FromArgb(196, 164, 112), 46) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawCurve(pen, path, 0.4f);
                foreach (var path in Paths) using (var pen = new Pen(Color.FromArgb(222, 194, 142), 38) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawCurve(pen, path, 0.4f);
                for (int i = 0; i < 900; i++)
                {
                    float y = (float)r.NextDouble() * WorldH, x = (float)r.NextDouble() * (CoastX(y) - 84);
                    float d = PathDistance(x, y);
                    if (d < 17) { if (i % 3 == 0) Oval(g, Color.FromArgb(90, 160, 128, 84), x, y, 6, 3.5f); continue; }
                    if (d < 26) continue;
                    if (i % 7 == 0) { Color f = i % 3 == 0 ? Color.FromArgb(250, 240, 220) : i % 3 == 1 ? Color.FromArgb(244, 186, 86) : Color.FromArgb(236, 130, 130); Oval(g, f, x - 3, y, 4, 4); Oval(g, f, x + 3, y + 1, 4, 4); Oval(g, f, x, y - 3, 4, 4); }
                    else Stroke(g, Color.FromArgb(150, 96, 148, 78), 1.6f, x - 4, y - 6, x - 1, y, x + 1, y - 8, x + 2, y, x + 6, y - 5);
                }
                foreach (var d in Decks) Rect(g, Color.FromArgb(60, 10, 40, 60), Math.Max(d.X, CoastX(d.Y)), d.Y + 16, d.Right + 8 - Math.Max(d.X, CoastX(d.Y)), d.Height + 6);
                foreach (var d in Decks) for (float x = d.X + 14; x < d.Right; x += 60) if (x > CoastX(d.Bottom) - 10) Rect(g, Color.FromArgb(96, 66, 46), x, d.Bottom - 4, 9, 18);
                foreach (var d in Decks) Deck(g, d);
                // Cover the seam where the pier's two parts meet.
                Rect(g, Color.FromArgb(186, 140, 94), 1206, 740, 8, 40);
            }
            return bmp;
        }

        static void Deck(Graphics g, RectangleF d)
        {
            Rect(g, Color.FromArgb(122, 86, 58), d.X, d.Y, d.Width, d.Height + 6);
            Rect(g, Color.FromArgb(186, 140, 94), d.X, d.Y, d.Width, d.Height);
            var r = new Random((int)(d.X + d.Y));
            bool wide = d.Width > d.Height;
            for (float p = 0; p < (wide ? d.Width : d.Height); p += 14)
            {
                var c = Color.FromArgb(r.Next(10, 46), r.Next(2) == 0 ? Color.FromArgb(120, 78, 46) : Color.FromArgb(240, 200, 150));
                if (wide) { Rect(g, c, d.X + p, d.Y, Math.Min(14, d.Width - p), d.Height); Rect(g, Color.FromArgb(120, 116, 78, 50), d.X + p, d.Y, 1.5f, d.Height); }
                else { Rect(g, c, d.X, d.Y + p, d.Width, Math.Min(14, d.Height - p)); Rect(g, Color.FromArgb(120, 116, 78, 50), d.X, d.Y + p, d.Width, 1.5f); }
            }
        }

        // ---------------------------------------------------------------- water

        void DrawWater(Graphics g, float vx, float vy)
        {
            var state = g.Save();
            foreach (var d in Decks) g.SetClip(new RectangleF(d.X, d.Y, d.Width, d.Height + 6), CombineMode.Exclude);
            for (int pass = 0; pass < 2; pass++)
            {
                var pts = new List<PointF>();
                float move = (float)Math.Sin(Clock * 0.9f + pass * 2) * 5 + 8 + pass * 13;
                for (float y = (float)Math.Floor(vy / 20) * 20 - 20; y < vy + ViewH + 40; y += 20) pts.Add(new PointF(CoastX(y) + move + 3 * (float)Math.Sin(y / 23 + Clock), y));
                using (var pen = new Pen(Color.FromArgb(pass == 0 ? 190 : 80, 255, 255, 255), pass == 0 ? 4 : 2.5f)) g.DrawCurve(pen, pts.ToArray());
            }
            g.Restore(state);
            for (int gx = (int)(vx / 84) - 1; gx <= (vx + ViewW) / 84 + 1; gx++)
                for (int gy = (int)(vy / 56) - 1; gy <= (vy + ViewH) / 56 + 1; gy++)
                {
                    int h = unchecked(gx * 73856093 ^ gy * 19349663) & 0xffff;
                    float x = gx * 84 + h % 70 + 8 * (float)Math.Sin(Clock * 0.5f + h), y = gy * 56 + h / 70 % 44;
                    float a = (float)Math.Sin(Clock * 1.1f + h * 0.7f);
                    if (a < 0.1f || !IsWater(x - 40, y) || !IsWater(x + 24, y) || !IsWater(x, y - 12)) continue;
                    using (var pen = new Pen(Color.FromArgb((int)(90 * a), 230, 250, 255), 2) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawCurve(pen, Pts(x - 11, y, x - 5, y - 3, x, y, x + 5, y - 3, x + 11, y));
                }
            for (int i = 0; i < 22; i++) // small fish swimming about
            {
                float bx = 1010 + i * 137 % 1300, by = 120 + i * 311 % 1280, t = Clock * (0.14f + i % 5 * 0.03f) + i;
                float x = bx + 60 * (float)Math.Sin(t), y = by + 34 * (float)Math.Cos(t * 1.3f);
                if (x < vx - 40 || x > vx + ViewW + 40 || y < vy - 40 || y > vy + ViewH + 40 || !IsWater(x - 20, y) || !IsWater(x + 20, y) || !IsWater(x, y - 16) || !IsWater(x, y + 16)) continue;
                Shadow(g, x, y, (float)Math.Atan2(-34 * 1.3f * Math.Sin(t * 1.3f), 60 * Math.Cos(t)), 20 + i % 4 * 6, 46, i);
            }
            foreach (var h in Hotspots)
            {
                if (h.X < vx - 90 || h.X > vx + ViewW + 90 || h.Y < vy - 90 || h.Y > vy + ViewH + 90) continue;
                Oval(g, Color.FromArgb(38, 255, 255, 255), h.X, h.Y, HotspotRadius * 2, HotspotRadius * 1.5f);
                using (var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 2) { DashStyle = DashStyle.Dash, DashOffset = Clock * 3 }) g.DrawEllipse(pen, h.X - HotspotRadius, h.Y - HotspotRadius * 0.75f, HotspotRadius * 2, HotspotRadius * 1.5f);
                for (int i = 0; i < 3; i++) { float t = Clock * 0.8f + i * 2.1f; Shadow(g, h.X + 34 * (float)Math.Cos(t), h.Y + 22 * (float)Math.Sin(t), (float)Math.Atan2(22 * Math.Cos(t), -34 * Math.Sin(t)), 28 + i * 5, 80, i); }
                for (int i = 0; i < 14; i++)
                {
                    float t = (Clock * (0.5f + i % 3 * 0.15f) + i * 0.37f) % 1, a = i * 2.4f, r = 10 + i * 13 % 44;
                    using (var pen = new Pen(Color.FromArgb((int)(220 * (1 - t)), 255, 255, 255), 2)) { float z = 3 + 9 * t; g.DrawEllipse(pen, h.X + r * (float)Math.Cos(a) - z / 2, h.Y + r * 0.7f * (float)Math.Sin(a) - t * 10 - z / 2, z, z); }
                }
            }
        }

        void Shadow(Graphics g, float x, float y, float angle, float size, int alpha, float seed)
        {
            var old = g.Transform;
            g.TranslateTransform(x, y); g.RotateTransform(angle * 57.2958f);
            float wag = (float)Math.Sin(Clock * 9 + seed * 2) * 0.12f;
            var c = Color.FromArgb(alpha, 8, 38, 62);
            Oval(g, c, 0, 0, size, size * 0.36f);
            Poly(g, c, -size * 0.42f, 0, -size * 0.7f, size * (0.2f + wag), -size * 0.7f, size * (-0.2f + wag));
            g.Transform = old; old.Dispose();
        }

        // -------------------------------------------------------------- sprites

        void DrawSprites(Graphics g, float vx, float vy)
        {
            var list = new List<KeyValuePair<float, Action>>();
            Action<float, Action> add = (y, a) => list.Add(new KeyValuePair<float, Action>(y, a));
            foreach (var b in Buildings)
            {
                var q = b;
                if (b.X + b.W < vx || b.X - b.W > vx + ViewW || b.Y < vy - 40 || b.Y - b.D - b.Wall - 60 > vy + ViewH) continue;
                string key = q.Id + q.X + (WindowsLit ? " lit" : "") + (HasSmokehouse ? " open" : "");
                add(b.Y, () => Still(g, key, q.X - q.W / 2 - 24, q.Y - q.Wall - q.D - 44, q.W + 64, q.Wall + q.D + 60, z =>
                    { if (q.Id == "market") DrawMarket(z, q); else if (q.Id == "light") DrawLighthouse(z, q); else if (q.Id == "radio") DrawRadio(z, q); else DrawHouse(z, q); }));
            }
            foreach (var p in Props)
            {
                var q = p;
                if (p.X < vx - 60 || p.X > vx + ViewW + 60 || p.Y < vy - 20 || p.Y > vy + ViewH + 110) continue;
                string key = q.Type + q.X + " " + q.Y + (q.Type == "lamp" && WindowsLit ? " lit" : "");
                add(p.Y, () => Still(g, key, q.X - 50, q.Y - 104, 104, 122, z => DrawProp(z, q)));
            }
            foreach (var v in Villagers) if (!v.NeedsSmokehouse || HasSmokehouse) { var q = v; add(v.Y, () => DrawVillager(g, q)); }
            add(CatY, () => DrawCat(g));
            if (Playing && !InBoat) add(PY, () => DrawPlayer(g, PX, PY));
            add(BoatY, () => DrawBoat(g));
            list.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var i in list) i.Value();
        }

        bool WindowsLit { get { return Hour > 18.2f || Hour < 6.6f; } }

        void Window(Graphics g, float x, float y, float w, float h, bool broken)
        {
            Rect(g, Color.FromArgb(92, 66, 50), x - 3, y - 3, w + 6, h + 6);
            Rect(g, broken ? Color.FromArgb(48, 46, 54) : WindowsLit ? Color.FromArgb(255, 214, 116) : Color.FromArgb(150, 204, 216), x, y, w, h);
            if (broken) { Stroke(g, Color.FromArgb(142, 108, 78), 5, x - 3, y + 4, x + w + 3, y + h - 4); return; }
            Rect(g, Color.FromArgb(92, 66, 50), x + w / 2 - 1, y, 2, h); Rect(g, Color.FromArgb(92, 66, 50), x, y + h / 2 - 1, w, 2);
        }

        void DrawHouse(Graphics g, Building b)
        {
            bool ruin = b.Id == "smoke" && !HasSmokehouse;
            Color wall = ruin ? Mix(b.WallColor, Color.Gray, 0.45f) : b.WallColor, roof = ruin ? Mix(b.RoofColor, Color.Gray, 0.35f) : b.RoofColor;
            float l = b.X - b.W / 2, r = b.X + b.W / 2, top = b.Y - b.Wall, eave = top + 8, ridge = top - b.D * 0.55f, back = top - b.D * 0.85f;
            Poly(g, Color.FromArgb(50, 20, 40, 30), l, b.Y - 6, r + 26, b.Y - 6, r + 16, b.Y + 9, l + 4, b.Y + 9);
            Rect(g, wall, l, top, b.W, b.Wall);
            for (float y = top + 14; y < b.Y; y += 11) Rect(g, Color.FromArgb(28, 0, 0, 0), l, y, b.W, 1.5f);
            Rect(g, Mix(wall, Navy, 0.35f), l, b.Y - 7, b.W, 7);
            Rect(g, Color.FromArgb(36, 0, 0, 0), l, eave, b.W, 7);
            Rect(g, Color.FromArgb(84, 58, 44), b.X - 16, b.Y - 42, 32, 42);
            Rect(g, ruin ? Color.FromArgb(104, 82, 64) : Mix(roof, Color.White, 0.12f), b.X - 12, b.Y - 38, 24, 38);
            Oval(g, Gold, b.X + 7, b.Y - 18, 4, 4);
            Window(g, l + 16, b.Y - 38, 22, 20, ruin); Window(g, r - 38, b.Y - 38, 22, 20, ruin);
            // Roof
            Poly(g, Mix(roof, Navy, 0.35f), l + 2, back, r - 2, back, r + 9, ridge, l - 9, ridge);
            Poly(g, roof, l - 9, ridge, r + 9, ridge, r + 12, eave, l - 12, eave);
            for (int i = 1; i < 5; i++) { float y = ridge + (eave - ridge) * i / 5; Rect(g, Color.FromArgb(40, 0, 0, 0), l - 9 - i * 0.6f, y, b.W + 18 + i * 1.2f, 2); }
            for (int i = 0; i < 40; i++) { int row = i % 5; float x = l - 4 + (i / 5) * (b.W / 7.4f) + (row % 2) * 9, y = ridge + (eave - ridge) * row / 5; if (x < r + 4) Rect(g, Color.FromArgb(34, 0, 0, 0), x, y, 1.6f, (eave - ridge) / 5); }
            Rect(g, Mix(roof, Color.White, 0.25f), l - 9, ridge - 2, b.W + 18, 4);
            Rect(g, Mix(roof, Navy, 0.45f), l - 12, eave - 2, b.W + 24, 4);
            if (b.Id == "smoke" || b.Id == "home")
            {
                float cx = b.X + 44, cy = ridge + 8;
                Rect(g, Color.FromArgb(132, 92, 84), cx - 10, cy - 38, 20, 40); Rect(g, Color.FromArgb(96, 66, 62), cx - 13, cy - 42, 26, 8);
            }
            if (ruin)
            {
                Poly(g, Color.FromArgb(38, 32, 40), l + 24, ridge + 8, l + 54, ridge + 4, l + 66, ridge + 26, l + 44, eave - 10, l + 20, ridge + 30);
                Stroke(g, Color.FromArgb(142, 108, 78), 5, l + 20, ridge + 28, l + 64, ridge + 12);
                Stroke(g, Color.FromArgb(142, 108, 78), 6, b.X - 18, b.Y - 34, b.X + 18, b.Y - 14); Stroke(g, Color.FromArgb(142, 108, 78), 6, b.X - 18, b.Y - 12, b.X + 18, b.Y - 30);
                for (int i = 0; i < 5; i++) Stroke(g, Color.FromArgb(104, 146, 82), 3, l + 6 + i * 7, b.Y + 2, l + 4 + i * 8, b.Y - 12 - i % 3 * 6);
            }
            if (b.Name != "") Sign(g, b.Name, b.X, eave + 2);
        }

        void Sign(Graphics g, string name, float x, float y)
        {
            float w = Width(g, name, FSign) + 20;
            Round(g, Color.FromArgb(92, 62, 44), x - w / 2 - 2, y - 13, w + 4, 24, 5);
            Round(g, Color.FromArgb(246, 226, 182), x - w / 2, y - 11, w, 20, 4);
            Text(g, name, FSign, Navy, x, y - 10, StringAlignment.Center);
        }

        void DrawMarket(Graphics g, Building b)
        {
            float l = b.X - b.W / 2, r = b.X + b.W / 2, y = b.Y;
            Poly(g, Color.FromArgb(50, 20, 40, 30), l, y - 6, r + 24, y - 6, r + 14, y + 9, l + 4, y + 9);
            Rect(g, Color.FromArgb(104, 74, 54), l + 4, y - 74, b.W - 8, 60);
            // The seller
            Oval(g, Color.FromArgb(232, 188, 150), b.X, y - 54, 19, 20); Rect(g, Coral, b.X - 13, y - 45, 26, 16); Rect(g, Cream, b.X - 7, y - 45, 14, 16);
            Oval(g, Color.FromArgb(82, 56, 46), b.X, y - 62, 20, 11); Oval(g, Navy, b.X - 4, y - 53, 2.6f, 2.6f); Oval(g, Navy, b.X + 4, y - 53, 2.6f, 2.6f);
            Rect(g, Color.FromArgb(142, 98, 64), l, y - 30, b.W, 30); Rect(g, Color.FromArgb(198, 150, 102), l - 4, y - 34, b.W + 8, 9);
            for (float x = l + 10; x < r; x += 18) Rect(g, Color.FromArgb(40, 0, 0, 0), x, y - 24, 2, 24);
            for (int i = 0; i < 4; i++)
            {
                if (i == 1 || i == 2) continue;
                float x = l + 6 + i * 36;
                Rect(g, Color.FromArgb(226, 240, 244), x, y - 42, 32, 10);
                for (int k = 0; k < 3; k++) DrawFish(g, (i + k) % 5, x + 8 + k * 8, y - 41, 17, 0, false);
            }
            Rect(g, Color.FromArgb(92, 62, 44), l - 2, y - 90, 5, 90); Rect(g, Color.FromArgb(92, 62, 44), r - 3, y - 90, 5, 90);
            int n = 8; float w = (b.W + 24) / n;
            for (int i = 0; i < n; i++)
            {
                float x = l - 12 + i * w; var c = i % 2 == 0 ? b.RoofColor : Cream;
                Poly(g, c, x + (n / 2f - i) * 2, y - 122, x + w + (n / 2f - i - 1) * 2, y - 122, x + w, y - 84, x, y - 84);
                using (var br = new SolidBrush(Mix(c, Navy, 0.12f))) g.FillPie(br, x, y - 92, w, 16, 0, 180);
            }
            Sign(g, b.Name, b.X, y - 118);
        }

        void DrawLighthouse(Graphics g, Building b)
        {
            float x = b.X, y = b.Y;
            Poly(g, Color.FromArgb(50, 20, 40, 30), x - 40, y - 8, x + 74, y - 8, x + 54, y + 10, x - 34, y + 10);
            Poly(g, b.WallColor, x - 40, y, x + 40, y, x + 25, y - 172, x - 25, y - 172);
            for (int i = 0; i < 3; i++) { float a = 28 + i * 54, k = a / 172, k2 = (a + 27) / 172; Poly(g, b.RoofColor, x - 40 + 15 * k, y - a, x + 40 - 15 * k, y - a, x + 40 - 15 * k2, y - a - 27, x - 40 + 15 * k2, y - a - 27); }
            Poly(g, Color.FromArgb(34, 0, 0, 0), x + 12, y, x + 40, y, x + 25, y - 172, x + 8, y - 172);
            Rect(g, Color.FromArgb(74, 70, 78), x - 32, y - 180, 64, 9); Rect(g, Color.FromArgb(66, 74, 86), x - 16, y - 206, 32, 27);
            Stroke(g, Color.FromArgb(120, 150, 160), 2, x - 10, y - 204, x - 2, y - 190, x - 8, y - 181);
            Poly(g, Color.FromArgb(120, 72, 68), x - 21, y - 205, x + 21, y - 205, x + 4, y - 226, x - 9, y - 222);
            Rect(g, Color.FromArgb(84, 60, 48), x - 13, y - 36, 26, 36); Stroke(g, Color.FromArgb(152, 118, 86), 6, x - 17, y - 26, x + 17, y - 12);
            Stroke(g, Color.FromArgb(120, 90, 80, 76), 2.5f, x + 14, y - 120, x + 6, y - 102, x + 15, y - 88, x + 8, y - 70);
            for (int i = 0; i < 6; i++) Oval(g, Color.FromArgb(106, 150, 84), x - 36 + i * 3, y - 8 - i * 11, 15 - i, 13 - i);
        }

        void DrawRadio(Graphics g, Building b)
        {
            float x = b.X, y = b.Y, h = 190;
            Poly(g, Color.FromArgb(50, 20, 40, 30), x - 34, y - 8, x + 60, y - 8, x + 46, y + 10, x - 28, y + 10);
            Color c = Color.FromArgb(142, 126, 118), rust = Color.FromArgb(168, 104, 74);
            Stroke(g, c, 5, x - 32, y, x - 5, y - h); Stroke(g, c, 5, x + 32, y, x + 5, y - h);
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f, d = (i + 1) / 6f, wa = 32 - 27 * a, wd = 32 - 27 * d;
                Stroke(g, i % 2 == 0 ? rust : c, 3, x - wa, y - h * a, x + wd, y - h * d); if (i != 3) Stroke(g, i % 2 == 0 ? c : rust, 3, x + wa, y - h * a, x - wd, y - h * d);
                Stroke(g, c, 3, x - wd, y - h * d, x + wd, y - h * d);
            }
            Stroke(g, c, 4, x, y - h, x + 7, y - h - 34); // bent aerial
            Rect(g, Color.FromArgb(126, 136, 132), x - 14, y - 30, 28, 30); Rect(g, Color.FromArgb(78, 84, 86), x - 8, y - 24, 16, 24);
        }

        void DrawProp(Graphics g, Prop p)
        {
            float x = p.X, y = p.Y, s = p.Size;
            switch (p.Type)
            {
                case "tree":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 6, y, 50 * s, 18 * s);
                    Rect(g, Color.FromArgb(116, 80, 56), x - 5 * s, y - 26 * s, 10 * s, 27 * s);
                    Color a = (int)x % 3 == 0 ? Color.FromArgb(76, 134, 92) : Color.FromArgb(84, 146, 84);
                    Oval(g, Mix(a, Navy, 0.28f), x, y - 40 * s, 62 * s, 46 * s);
                    Oval(g, a, x - 9 * s, y - 50 * s, 44 * s, 38 * s); Oval(g, a, x + 11 * s, y - 48 * s, 40 * s, 36 * s);
                    Oval(g, Mix(a, Color.FromArgb(214, 226, 120), 0.35f), x - 4 * s, y - 60 * s, 34 * s, 26 * s);
                    break;
                case "bush":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 3, y, 36 * s, 12 * s);
                    Oval(g, Color.FromArgb(72, 124, 80), x, y - 9 * s, 36 * s, 24 * s); Oval(g, Color.FromArgb(108, 160, 92), x - 4 * s, y - 14 * s, 22 * s, 14 * s);
                    Oval(g, Coral, x + 8 * s, y - 10 * s, 5, 5); Oval(g, Coral, x - 9 * s, y - 6 * s, 5, 5);
                    break;
                case "rock":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 4, y, 38 * s, 12 * s);
                    Poly(g, Color.FromArgb(134, 136, 142), x - 17 * s, y, x - 13 * s, y - 15 * s, x - 2 * s, y - 22 * s, x + 12 * s, y - 16 * s, x + 18 * s, y);
                    Poly(g, Color.FromArgb(176, 178, 180), x - 13 * s, y - 15 * s, x - 2 * s, y - 22 * s, x + 12 * s, y - 16 * s, x, y - 11 * s);
                    break;
                case "barrel":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 4, y, 26, 10);
                    Round(g, Color.FromArgb(150, 100, 64), x - 11, y - 26, 22, 27, 7); Rect(g, Color.FromArgb(92, 88, 92), x - 11.5f, y - 20, 23, 3); Rect(g, Color.FromArgb(92, 88, 92), x - 11.5f, y - 8, 23, 3);
                    Oval(g, Color.FromArgb(112, 72, 46), x, y - 25, 20, 8);
                    break;
                case "crate":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 4, y, 32 * s, 10);
                    Rect(g, Color.FromArgb(190, 146, 98), x - 13 * s, y - 20 * s, 26 * s, 21 * s); Rect(g, Color.FromArgb(214, 174, 124), x - 13 * s, y - 29 * s, 26 * s, 10 * s);
                    Stroke(g, Color.FromArgb(142, 102, 66), 2, x - 13 * s, y - 20 * s, x + 13 * s, y - 20 * s, x + 13 * s, y, x - 13 * s, y, x - 13 * s, y - 20 * s, x + 13 * s, y);
                    break;
                case "net":
                    using (var pen = new Pen(Color.FromArgb(170, 96, 120, 116), 1.6f)) for (int i = 0; i < 6; i++) { g.DrawLine(pen, x - 26 + i * 9, y - 9, x - 17 + i * 6, y + 9); g.DrawLine(pen, x + 26 - i * 9, y - 9, x + 17 - i * 6, y + 9); }
                    Oval(g, Coral, x - 22, y - 7, 8, 8); Oval(g, Coral, x + 5, y + 8, 8, 8); Oval(g, Coral, x + 24, y - 6, 8, 8);
                    break;
                case "lamp":
                    Oval(g, Color.FromArgb(50, 20, 40, 30), x + 3, y, 16, 6);
                    Rect(g, Color.FromArgb(62, 66, 78), x - 2.5f, y - 62, 5, 63); Rect(g, Color.FromArgb(62, 66, 78), x - 8, y - 78, 16, 4);
                    Rect(g, WindowsLit ? Color.FromArgb(255, 226, 140) : Color.FromArgb(206, 214, 206), x - 6, y - 74, 12, 13);
                    break;
            }
        }

        void Person(Graphics g, float x, float y, float fx, float fy, float walk, Color coat, Color hat, Color skin)
        {
            float step = walk > 0 ? (float)Math.Sin(walk * 13) : 0, bob = walk > 0 ? Math.Abs(step) * 2.5f : (float)Math.Sin(Clock * 2.2f + x) * 0.6f;
            Oval(g, Color.FromArgb(64, 10, 30, 40), x, y, 28, 10);
            Round(g, Navy, x - 9 + step * 3, y - 10 - Math.Max(0, step) * 4, 8, 11, 3); Round(g, Navy, x + 1 - step * 3, y - 10 - Math.Max(0, -step) * 4, 8, 11, 3);
            y -= bob;
            Color dark = Mix(coat, Navy, 0.3f);
            Poly(g, dark, x - 13, y - 6, x + 13, y - 6, x + 9, y - 34, x - 9, y - 34);
            Poly(g, coat, x - 11, y - 8, x + 11, y - 8, x + 8, y - 33, x - 8, y - 33);
            Round(g, dark, x - 14 - step, y - 30, 6, 16, 3); Round(g, dark, x + 8 + step, y - 30, 6, 16, 3);
            if (fy > -0.5f) { Rect(g, dark, x - 0.8f, y - 30, 1.6f, 22); Oval(g, Cream, x + 3, y - 24, 2.6f, 2.6f); Oval(g, Cream, x + 3, y - 17, 2.6f, 2.6f); }
            Oval(g, skin, x, y - 40, 20, 20);
            if (fy > -0.5f)
            {
                float ex = fx * 3.5f;
                Oval(g, Navy, x + ex - 3.6f, y - 39, 2.8f, 3.4f); Oval(g, Navy, x + ex + 3.6f, y - 39, 2.8f, 3.4f);
                Oval(g, Color.FromArgb(90, 230, 100, 80), x + ex - 6.5f, y - 35.5f, 4, 2.6f); Oval(g, Color.FromArgb(90, 230, 100, 80), x + ex + 6.5f, y - 35.5f, 4, 2.6f);
            }
            else Oval(g, Mix(hat, Navy, 0.25f), x, y - 41, 21, 17);
            Oval(g, Mix(hat, Navy, 0.25f), x, y - 45.5f, 30, 10); Oval(g, hat, x, y - 47, 28, 9); Oval(g, hat, x, y - 51, 19, 15);
        }

        void DrawPlayer(Graphics g, float x, float y)
        {
            bool rod = Fishing != Fishing.None && Fishing != Fishing.Card;
            if (rod && FY < -0.5f) DrawRod(g);
            Person(g, x, y, FX, FY, Fishing == Fishing.None && !InBoat ? Walk : 0, Color.FromArgb(246, 196, 66), Color.FromArgb(250, 206, 82), Color.FromArgb(240, 196, 158));
            if (rod && FY >= -0.5f) DrawRod(g);
        }

        PointF RodTip()
        {
            float back = Fishing == Fishing.Charge ? -Power * 26 : 0, bend = Fishing == Fishing.Fight ? Tension * 0.16f : 0;
            return new PointF(PX + FX * (40 + back - bend * 0.3f) + (Fishing == Fishing.Charge ? -FX * Power * 30 : 0), PY - 52 + FY * 12 - (Fishing == Fishing.Charge ? Power * 14 : 0) + bend);
        }

        void DrawRod(Graphics g)
        {
            var t = RodTip(); float hx = PX + FX * 11, hy = PY - 21;
            Color[] rods = { Color.FromArgb(124, 86, 56), Color.FromArgb(182, 158, 76), Color.FromArgb(152, 166, 178), Color.FromArgb(196, 68, 66) };
            using (var pen = new Pen(rods[Rod], 3.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, hx, hy, hx + (t.X - hx) * 0.4f, hy + (t.Y - hy) * 0.6f, hx + (t.X - hx) * 0.8f, Math.Min(hy, t.Y) - 5, t.X, t.Y);
            Oval(g, Color.FromArgb(60, 60, 70), hx + FX * 3, hy - 1, 8, 8); Oval(g, Color.FromArgb(240, 196, 158), hx, hy + 1, 7, 7);
        }

        void DrawVillager(Graphics g, Villager v)
        {
            Color[] coats = { Color.FromArgb(86, 132, 170), Color.FromArgb(176, 92, 104), Color.FromArgb(98, 140, 98) }, hats = { Color.FromArgb(52, 82, 118), Color.FromArgb(226, 206, 160), Color.FromArgb(142, 96, 62) }, skins = { Color.FromArgb(202, 150, 112), Color.FromArgb(242, 204, 172), Color.FromArgb(142, 98, 72) };
            float fx = v.Near ? Math.Sign(PX - v.X) : Math.Sign(v.VX);
            Person(g, v.X, v.Y, fx, v.Near ? 1 : v.VY < -20 ? -1 : 1, v.Walk, coats[v.Look], hats[v.Look], skins[v.Look]);
        }

        void DrawCat(Graphics g)
        {
            float x = CatX, y = CatY, t = (float)Math.Sin(Clock * 2.5f); Color c = Color.FromArgb(232, 150, 78), d = Color.FromArgb(196, 112, 54);
            Oval(g, Color.FromArgb(56, 10, 30, 40), x, y, 28, 9);
            using (var pen = new Pen(d, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, x + 9, y - 4, x + 20, y - 3, x + 19 + t * 3, y - 16, x + 15 + t * 5, y - 21);
            Oval(g, c, x, y - 9, 21, 20); Oval(g, Cream, x - 3, y - 6, 10, 12);
            Poly(g, d, x - 12, y - 24, x - 11, y - 34, x - 4, y - 28); Poly(g, d, x + 6, y - 24, x + 5, y - 34, x - 2, y - 28);
            Oval(g, c, x - 3, y - 22, 20, 16);
            for (int i = 0; i < 3; i++) Rect(g, d, x + 3 + i * 3, y - 14 + i * 2, 2, 7);
            if (Clock % 4 < 0.15f || Lucky) { Stroke(g, Navy, 1.5f, x - 9, y - 22, x - 6, y - 22); Stroke(g, Navy, 1.5f, x, y - 22, x + 3, y - 22); }
            else { Oval(g, Navy, x - 7, y - 22, 3, 4); Oval(g, Navy, x + 1, y - 22, 3, 4); }
            Oval(g, Coral, x - 3, y - 19, 3, 2.4f);
            if (Lucky) Text(g, "\u2665", FBody, Coral, x + 14, y - 46 + t * 2, StringAlignment.Center);
        }

        void DrawBoat(Graphics g)
        {
            float x = BoatX, y = BoatY + (float)Math.Sin(Clock * 1.7f) * 1.6f, d = BoatDir;
            Color hull = HasBoat ? Color.FromArgb(206, 78, 64) : Color.FromArgb(130, 110, 96), wood = HasBoat ? Color.FromArgb(196, 146, 96) : Color.FromArgb(126, 106, 90);
            var old = g.Transform;
            if (!HasBoat) { g.TranslateTransform(x, y + 5); g.RotateTransform(9); g.TranslateTransform(-x, -y); }
            Oval(g, Color.FromArgb(70, 8, 38, 62), x, y + 14, 108, 22);
            Poly(g, Mix(wood, Navy, 0.45f), x - 44 * d, y - 9, x + 34 * d, y - 11, x + 54 * d, y - 13, x + 38 * d, y + 5, x - 40 * d, y + 6);
            Rect(g, wood, x - 26, y - 8, 9, 13); Rect(g, wood, x + 14, y - 8, 9, 13);
            if (InBoat) DrawPlayer(g, PX, y + 5);
            Poly(g, hull, x - 47 * d, y - 6, x - 40 * d, y + 3, x + 36 * d, y + 3, x + 56 * d, y - 14, x + 44 * d, y + 13, x + 34 * d, y + 18, x - 38 * d, y + 18);
            Poly(g, Cream, x - 46 * d, y - 3, x - 40 * d, y + 3, x + 36 * d, y + 3, x + 54 * d, y - 11, x + 52 * d, y - 5, x + 38 * d, y + 7, x - 41 * d, y + 7);
            if (!HasBoat)
            {
                Poly(g, Color.FromArgb(40, 40, 52), x - 20, y + 6, x - 6, y + 5, x - 3, y + 13, x - 15, y + 15); Poly(g, Color.FromArgb(40, 40, 52), x + 14, y + 7, x + 25, y + 6, x + 22, y + 14);
                Oval(g, Color.FromArgb(150, 82, 176, 192), x - 26, y + 20, 70, 13);
            }
            g.Transform = old; old.Dispose();
            if (!InBoat && HasBoat) Stroke(g, Color.FromArgb(226, 208, 168), 2, x - 44, y - 2, x - 54, y + 5, 1002, 1062);
        }

        // ----------------------------------------------------------------- fish

        // A fish facing left, drawn around (x, y). Dark means "not discovered yet".
        public static void DrawFish(Graphics g, int kind, float x, float y, float size, float wag, bool dark)
        {
            var f = Data.Fish[kind];
            Color body = dark ? Color.FromArgb(196, 184, 160) : f.Body, belly = dark ? body : f.Belly, fin = dark ? body : f.Fin;
            var old = g.Transform; g.TranslateTransform(x, y); g.ScaleTransform(size, size);
            if (kind == Data.Boot)
            {
                Poly(g, Color.FromArgb(104, 74, 56), -0.12f, -0.3f, 0.2f, -0.3f, 0.22f, 0.22f, -0.36f, 0.22f, -0.38f, 0.08f, -0.14f, 0);
                Rect(g, Color.FromArgb(62, 46, 40), -0.38f, 0.2f, 0.62f, 0.07f); Rect(g, Color.FromArgb(140, 104, 78), -0.14f, -0.33f, 0.36f, 0.08f);
                for (int i = 0; i < 3; i++) Rect(g, Cream, -0.13f, -0.18f + i * 0.08f, 0.13f, 0.025f);
            }
            else if (kind == Data.Purse)
            {
                Oval(g, Color.FromArgb(150, 60, 92), 0, 0.06f, 0.62f, 0.46f); Oval(g, Color.FromArgb(182, 82, 114), -0.05f, 0.02f, 0.44f, 0.3f);
                Rect(g, Gold, -0.22f, -0.2f, 0.44f, 0.07f); Oval(g, Gold, 0, -0.23f, 0.1f, 0.1f); Oval(g, Gold, 0.3f, 0.25f, 0.13f, 0.13f); Oval(g, Gold, 0.4f, 0.2f, 0.12f, 0.12f);
            }
            else if (kind == Data.Squid)
            {
                using (var pen = new Pen(fin, 0.045f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    for (int i = 0; i < 6; i++) { float ty = -0.1f + i * 0.04f; g.DrawBezier(pen, 0.08f, ty, 0.22f, ty * 2 + wag, 0.34f, ty * 1.4f - 0.05f - wag, 0.46f, ty * 2.6f + wag); }
                Poly(g, fin, -0.5f, 0, -0.26f, -0.24f, -0.18f, 0, -0.26f, 0.24f);
                Oval(g, body, -0.18f, 0, 0.6f, 0.27f); Oval(g, belly, -0.2f, 0.045f, 0.44f, 0.12f); Oval(g, body, 0.08f, 0, 0.2f, 0.23f);
                if (!dark) { Oval(g, Color.White, 0.09f, -0.04f, 0.085f, 0.085f); Oval(g, Navy, 0.09f, -0.04f, 0.045f, 0.05f); }
            }
            else
            {
                float h = f.Height;
                Poly(g, fin, 0.3f, 0, 0.5f, -h * 0.95f - 0.03f + wag, 0.45f, wag * 0.6f, 0.5f, h * 0.95f + 0.03f + wag);
                Poly(g, fin, -0.18f, -h * 0.85f, 0.02f, -h * 1.45f, 0.24f, -h * 0.5f); Poly(g, fin, -0.02f, h * 0.8f, 0.12f, h * 1.35f, 0.2f, h * 0.5f);
                using (var p = new GraphicsPath())
                {
                    p.AddClosedCurve(Pts(-0.5f, 0.01f, -0.36f, -h * 0.68f, -0.12f, -h, 0.14f, -h * 0.7f, 0.35f, -0.025f, 0.35f, 0.025f, 0.14f, h * 0.7f, -0.12f, h, -0.36f, h * 0.72f), 0.45f);
                    using (var b = new SolidBrush(body)) g.FillPath(b, p);
                    if (!dark)
                    {
                        var state = g.Save(); g.SetClip(p, CombineMode.Intersect);
                        Oval(g, belly, -0.1f, h * 0.95f, 0.95f, h * 1.35f);
                        if (f.Pattern == 1) for (int i = 0; i < 7; i++) Stroke(g, A(150, fin), 0.026f, -0.2f + i * 0.075f, -h, -0.17f + i * 0.075f, -h * 0.1f);
                        if (f.Pattern == 2) for (int i = 0; i < 12; i++) Oval(g, A(130, fin), -0.24f + i * 0.618f % 1 * 0.5f, -h * 0.75f + i / 12f * h, 0.05f, 0.045f);
                        if (f.Pattern == 3) Stroke(g, A(170, fin), 0.018f, -0.3f, -h * 0.15f, 0.34f, 0);
                        Stroke(g, A(120, fin), 0.016f, -0.25f, -h * 0.55f, -0.22f, 0, -0.25f, h * 0.55f);
                        g.Restore(state);
                    }
                }
                Poly(g, fin, -0.14f, h * 0.15f, 0.04f, h * 0.55f + wag, 0.01f, h * 0.05f);
                if (!dark) { Oval(g, Color.White, -0.36f, -h * 0.2f, 0.07f, 0.07f); Oval(g, Navy, -0.365f, -h * 0.2f, 0.04f, 0.045f); }
                if (kind == Data.King && !dark) Poly(g, Gold, -0.4f, -h * 0.72f, -0.43f, -h * 1.32f, -0.35f, -h * 1.02f, -0.29f, -h * 1.5f, -0.24f, -h * 1.1f, -0.16f, -h * 1.45f, -0.17f, -h * 0.9f);
            }
            g.Transform = old; old.Dispose();
        }

        // -------------------------------------------------------------- fishing

        void DrawFishingUnder(Graphics g)
        {
            if (Fishing == Fishing.Charge)
            {
                var t = CastTarget(); bool ok = IsWater(t.X, t.Y); var c = ok ? Color.White : Coral;
                using (var pen = new Pen(A(230, c), 3)) g.DrawEllipse(pen, t.X - 15, t.Y - 10, 30, 20);
                Oval(g, A(180, c), t.X, t.Y, 6, 4);
            }
            if ((Fishing == Fishing.Bite || Fishing == Fishing.Fight) && Hooked != null)
            {
                float a = (float)Math.Atan2(BobY - PY, BobX - PX) + (Fishing == Fishing.Fight ? 0.35f * (float)Math.Sin(Clock * (Pull == Pull.Surge ? 11 : 3)) : 0);
                Shadow(g, BobX, BobY + 6, a, 24 + HookedPower() * 15, Pull == Pull.Surge && Fishing == Fishing.Fight ? 190 : 140, 1);
            }
        }

        void DrawFishingOver(Graphics g)
        {
            if (Fishing < Fishing.Fly || Fishing > Fishing.Land) return;
            var t = RodTip();
            float bx = BobX, by = BobY;
            if (Fishing == Fishing.Wait) by += (float)Math.Sin(Clock * 3) * 1.5f + (NibbleShow > 0 ? 5 : 0);
            if (Fishing == Fishing.Bite) by += 7;
            if (Fishing != Fishing.Land)
            {
                bool fight = Fishing == Fishing.Fight; float sag = fight ? 26 * (1 - Tension / 100) : 26, jit = fight && Tension > 70 ? (float)Math.Sin(Clock * 90) * 2 : 0;
                using (var pen = new Pen(fight ? Mix(Color.White, Coral, Clamp((Tension - 45) / 45, 0, 1)) : Color.FromArgb(220, 255, 255, 255), 1.7f)) g.DrawBezier(pen, t.X, t.Y, t.X + (bx - t.X) * 0.35f, t.Y + (by - t.Y) * 0.35f + sag + jit, t.X + (bx - t.X) * 0.7f, t.Y + (by - t.Y) * 0.7f + sag - jit, bx, by - 3);
            }
            if (Fishing == Fishing.Land) { DrawFish(g, Hooked.Kind, bx, by, 34 + HookedPower() * 10, (float)Math.Sin(Clock * 30) * 0.05f, false); return; }
            if (Fishing == Fishing.Wait || Fishing == Fishing.Bite)
            {
                float z = StateTime * 0.9f % 1;
                using (var pen = new Pen(Color.FromArgb((int)(150 * (1 - z)), 255, 255, 255), 2)) g.DrawEllipse(pen, bx - 8 - z * 16, by - 4 - z * 9, 16 + z * 32, 8 + z * 18);
            }
            if (Fishing != Fishing.Fight) { Oval(g, Cream, bx, by - 2, 10, 10); using (var b = new SolidBrush(Coral)) g.FillPie(b, bx - 5, by - 7, 10, 10, 180, 180); }
            if (Fishing == Fishing.Bite)
            {
                float pop = 1 + 0.25f * (float)Math.Sin(Clock * 24);
                Oval(g, Coral, PX, PY - 86, 38 * pop, 38 * pop); Text(g, "!", FHead, Color.White, PX, PY - 105, StringAlignment.Center);
            }
        }

        void DrawFight(Graphics g)
        {
            string label = Pull == Pull.Calm ? (Reeling ? "Reeling in..." : "REEL! Hold Space") : Pull == Pull.Warn ? "Get ready..." : "LET GO!";
            Color c = Pull == Pull.Calm ? Color.FromArgb(74, 158, 98) : Pull == Pull.Warn ? Color.FromArgb(222, 150, 40) : Coral;
            float x = 290, y = 566, w = 520;
            Panel(g, x, y, w, 112);
            Round(g, c, x + 16, y + 15, w - 32, 34, 9);
            Text(g, label, FBig, Color.White, x + w / 2, y + 15, StringAlignment.Center);
            float bx = x + 96, bw = w - 200, by = y + 60;
            Text(g, "Tension", FSmall, Navy, x + 22, by + 1, StringAlignment.Near);
            Round(g, Color.FromArgb(222, 210, 186), bx, by, bw, 20, 10);
            Round(g, Mix(Color.FromArgb(74, 158, 98), Coral, Clamp((Tension - 40) / 40, 0, 1)), bx, by, bw * Tension / 100, 20, 10);
            Rect(g, Color.FromArgb(150, Navy), bx + bw * 0.8f, by - 2, 2.5f, 24);
            Text(g, "Snap", FSmall, Coral, x + w - 24, by + 1, StringAlignment.Far);
            float d = Dist(BobX, BobY, PX, PY), max = Data.CastRange[Rod] + 190, fx = bx + bw * Clamp(d / max, 0, 1);
            Text(g, "Distance", FSmall, Navy, x + 22, by + 24, StringAlignment.Near);
            Rect(g, Color.FromArgb(222, 210, 186), bx, by + 31, bw, 5);
            Oval(g, Teal, bx, by + 33.5f, 11, 11); Shadow(g, fx, by + 33, 0, 26, 255, 1);
            Text(g, ((int)(d / 10)) + " m", FSmall, Navy, x + w - 24, by + 24, StringAlignment.Far);
        }

        void DrawCard(Graphics g)
        {
            float k = Math.Min(1, StateTime / 0.18f), w = 470, h = 356, x = (ViewW - w) / 2, y = (ViewH - h) / 2 + (1 - k) * 30;
            Rect(g, Color.FromArgb((int)(110 * k), 10, 24, 40), -2, -2, ViewW + 4, ViewH + 4);
            Panel(g, x, y, w, h);
            var f = Hooked.Info;
            Round(g, Hooked.Kind == Data.King ? Color.FromArgb(120, 82, 140) : Color.FromArgb(150, 208, 216), x + 24, y + 24, w - 48, 164, 10);
            for (int i = 0; i < 7; i++) Oval(g, Color.FromArgb(70, 255, 255, 255), x + 60 + i * 57, y + 160 - (Clock * 26 + i * 47) % 120, 6 + i % 3 * 4, 6 + i % 3 * 4);
            DrawFish(g, Hooked.Kind, x + w / 2, y + 108, FitSize(Hooked.Kind, 250, 150), (float)Math.Sin(Clock * 6) * 0.02f, false);
            if (CardIsNew || CardIsRecord)
            {
                string tag = CardIsNew ? "New!" : "New record!"; float tw = Width(g, tag, FBold) + 26;
                Round(g, Coral, x + w - tw - 34, y + 34, tw, 30, 15); Text(g, tag, FBold, Color.White, x + w - tw / 2 - 34, y + 37, StringAlignment.Center);
            }
            Text(g, f.Name, FHead, Navy, x + w / 2, y + 200, StringAlignment.Center);
            string value = "Worth " + PriceOf(Hooked) + (PriceOf(Hooked) == 1 ? " coin" : " coins") + (Hooked.Kind == Favourite ? " (double today)" : "");
            Text(g, f.Junk ? value : Kg(Hooked.Kg) + "     " + value, FBody, Navy, x + w / 2, y + 246, StringAlignment.Center);
            Text(g, "Bag: " + Bag.Count + " of " + BagSize, FSmall, Muted_, x + w / 2, y + 278, StringAlignment.Center);
            Text(g, "Press Space", FSmall, Teal, x + w / 2, y + 310, StringAlignment.Center);
        }

        // The biggest size at which a fish, with its fins, still fits in a box.
        static float FitSize(int kind, float size, float boxHeight) { return Math.Min(size, boxHeight / (Data.Fish[kind].Height * 2.95f)); }

        static string Kg(float kg) { return kg >= 20 ? Math.Round(kg) + " kg" : kg.ToString("0.0") + " kg"; }

        // ------------------------------------------------------------ night time

        float Darkness() { return Hour < 7 ? Clamp((7 - Hour) * 0.13f, 0, 0.13f) : Clamp((Hour - 17.5f) / 4, 0, 1) * 0.6f; }

        void DrawDarkness(Graphics g)
        {
            float sunset = Clamp(1 - Math.Abs(Hour - 18.4f) / 1.8f, 0, 1), dark = Darkness();
            // Both tints go on in one fill, without edge smoothing, because covering the whole screen is slow.
            float s = 0.22f * sunset, a = dark + s * (1 - dark);
            if (a < 0.01f) return;
            float k = dark / a;
            g.SmoothingMode = SmoothingMode.None;
            Rect(g, A((int)(255 * a), Mix(Color.FromArgb(255, 120, 50), Color.FromArgb(16, 24, 66), k)), 0, 0, ViewW + 1, ViewH + 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
        }

        void DrawGlows(Graphics g)
        {
            float k = Darkness() / 0.6f;
            if (k < 0.12f) return;
            Action<float, float, float, float> light = (x, y, r, strength) =>
            {
                if (x + r < CamX || x - r > CamX + ViewW || y + r < CamY || y - r > CamY + ViewH) return;
                int step = (int)Math.Round(Math.Min(1, k * 1.2f) * strength * 10); if (step < 1) return;
                var b = Glow((int)(r * groundScale), step); var p = new[] { new PointF(x, y) };
                using (var m = g.Transform) { m.TransformPoints(p); g.ResetTransform(); g.DrawImageUnscaled(b, (int)p[0].X - b.Width / 2, (int)p[0].Y - b.Height / 2); g.Transform = m; }
            };
            foreach (var p in Props) if (p.Type == "lamp") light(p.X, p.Y - 50, 120, 1);
            foreach (var b in Buildings) if (b.Id == "market" || b.Id == "home" || b.Id == "tackle" || b.Id == "cottage" || (b.Id == "smoke" && HasSmokehouse)) light(b.X, b.Y - 18, 100, 0.8f);
            if (Playing) light(PX, PY - 24, 90, 0.4f);
        }

        // ------------------------------------------------------------------ HUD

        bool GoalTarget(out float x, out float y)
        {
            x = y = 0; float p; string goal = Goal(out p); Building b = null;
            if (Bag.Count >= BagSize && !InBoat) b = Find("market");
            else if (goal.StartsWith("Catch 3")) { if (PX > 1150) return false; x = 1235; y = 700; return true; }
            if (goal.StartsWith("Sell")) b = Find("market");
            else if (goal.StartsWith("Buy")) { if (p < 1) return false; b = Find("tackle"); }
            else if (goal.Contains("repair the boat")) { if (p < 1) return false; x = BerthX; y = BerthY - 20; return true; }
            else if (goal.StartsWith("Take the boat")) { if (PX > BayX) return false; if (InBoat) { x = BayX + 200; y = 900; } else { x = BerthX; y = BerthY - 20; } return true; }
            else if (goal.Contains("smokehouse")) { if (p < 1) return false; b = Find("smoke"); }
            if (b == null) return false;
            x = b.X; y = b.Y - b.Wall - b.D - 8; return true;
        }

        void DrawMarker(Graphics g, float vx, float vy)
        {
            float x, y;
            if (Fishing != Fishing.None || Menu != null || !GoalTarget(out x, out y)) return;
            float bob = (float)Math.Sin(Clock * 5) * 5, l = vx + 40, r = vx + ViewW - 40, t = vy + 110, d = vy + ViewH - 80;
            if (x > l && x < r && y > t - 20 && y < d) { Poly(g, Navy, x - 16, y - 27 + bob, x + 16, y - 27 + bob, x, y - 3 + bob); Poly(g, Gold, x - 12, y - 25 + bob, x + 12, y - 25 + bob, x, y - 7 + bob); return; }
            float cx = vx + ViewW / 2, cy = vy + ViewH / 2, dx = x - cx, dy = y - cy;
            float k = Math.Min(dx == 0 ? 9e9f : Math.Abs((dx > 0 ? r - cx : l - cx) / dx), dy == 0 ? 9e9f : Math.Abs((dy > 0 ? d - cy : t - cy) / dy));
            var old = g.Transform; g.TranslateTransform(cx + dx * k, cy + dy * k); g.RotateTransform((float)Math.Atan2(dy, dx) * 57.2958f); g.TranslateTransform(bob, 0);
            Poly(g, Navy, -16, -18, -16, 18, 18, 0); Poly(g, Gold, -12, -12, -12, 12, 11, 0);
            g.Transform = old; old.Dispose();
        }

        void DrawBubbles(Graphics g)
        {
            foreach (var v in Villagers)
            {
                if (!v.Near || (v.NeedsSmokehouse && !HasSmokehouse)) continue;
                string s = v.Lines[v.Line]; float w = Width(g, s, FSmall) + 28, y = v.Y - 96;
                Round(g, Navy, v.X - w / 2 - 2, y - 2, w + 4, 36, 12); Poly(g, Navy, v.X - 9, y + 32, v.X + 9, y + 32, v.X, y + 43);
                Round(g, Cream, v.X - w / 2, y, w, 32, 11); Poly(g, Cream, v.X - 6, y + 31, v.X + 6, y + 31, v.X, y + 39);
                Text(g, s, FSmall, Navy, v.X, y + 6, StringAlignment.Center);
            }
        }

        void DrawFloaters(Graphics g)
        {
            foreach (var f in Floaters)
            {
                int a = (int)(255 * Clamp((1.7f - f.Age) * 2.5f, 0, 1)); float w = Width(g, f.Text, FBold) + 24, y = f.Y - 26 * Math.Min(1, f.Age * 2);
                Round(g, A(a * 220 / 255, Navy), f.X - w / 2, y - 3, w, 31, 10); Text(g, f.Text, FBold, A(a, f.Color), f.X, y, StringAlignment.Center);
            }
        }

        static void Coin(Graphics g, float x, float y, float r) { Oval(g, Color.FromArgb(196, 132, 34), x, y + 1.5f, r * 2, r * 2); Oval(g, Gold, x, y, r * 2, r * 2); Oval(g, Color.FromArgb(255, 222, 130), x - r * 0.15f, y - r * 0.15f, r * 1.1f, r * 1.1f); }

        void DrawHud(Graphics g)
        {
            Panel(g, 16, 14, 218, 58);
            Coin(g, 46, 43, 11); Text(g, ((int)Math.Round(ShownCoins)).ToString(), FBold, Navy, 64, 31, StringAlignment.Near);
            DrawFish(g, 0, 160, 43, 32, 0, false); bool full = Bag.Count >= BagSize;
            Text(g, Bag.Count + "/" + BagSize, FBold, full ? Coral : Navy, 182, 31, StringAlignment.Near);

            Panel(g, ViewW - 214, 14, 198, 58);
            bool night = Hour >= 19 || Hour < 6;
            if (night) { Oval(g, Color.FromArgb(110, 122, 168), ViewW - 184, 43, 22, 22); Oval(g, Cream, ViewW - 178, 40, 18, 18); } else Oval(g, Gold, ViewW - 184, 43, 23, 23);
            Text(g, "Day " + Day, FSmall, Muted_, ViewW - 160, 24, StringAlignment.Near); Text(g, ClockText(), FBold, Navy, ViewW - 160, 39, StringAlignment.Near);

            float p; string goal = Goal(out p); p = Clamp(p, 0, 1);
            float w = Math.Max(300, Width(g, goal, FBody) + 48), x = (ViewW - w) / 2;
            Panel(g, x, 14, w, 58); Text(g, goal, FBody, Navy, ViewW / 2, 25, StringAlignment.Center);
            Round(g, Color.FromArgb(222, 210, 186), x + 22, 53, w - 44, 7, 3.5f); Round(g, p >= 1 ? Color.FromArgb(74, 158, 98) : Teal, x + 22, 53, (w - 44) * p, 7, 3.5f);

            string tip = Prompt();
            if (tip == "" || Menu != null) return;
            w = Width(g, tip, FBody) + 44;
            Round(g, A(225, Navy), (ViewW - w) / 2, ViewH - 62, w, 40, 14); Text(g, tip, FBody, Cream, ViewW / 2, ViewH - 55, StringAlignment.Center);
        }

        string ClockText()
        {
            int m = (int)(Hour * 6) * 10, h = m / 60 % 24;
            return (h % 12 == 0 ? 12 : h % 12) + ":" + (m % 60).ToString("00") + (h < 12 ? " am" : " pm");
        }

        void DrawBanner(Graphics g)
        {
            float k = Clamp(Math.Min((5 - BannerTime) * 4, BannerTime * 2), 0, 1), w = 700, x = (ViewW - w) / 2, y = 96 - (1 - k) * 40;
            if (k <= 0.05f) return;
            Round(g, A((int)(240 * k), Navy), x, y, w, 112, 16);
            Text(g, Banner, FHead, A((int)(255 * k), Gold), ViewW / 2, y + 12, StringAlignment.Center);
            Wrapped(g, BannerText, FBody, A((int)(255 * k), Cream), new RectangleF(x + 24, y + 52, w - 48, 56), StringAlignment.Center);
        }

        void DrawMenu(Graphics g)
        {
            if (Menu.Id == "log") { DrawLog(g); return; }
            var r = MenuRect(); bool title = Menu.Id == "title";
            if (title)
            {
                Rect(g, Color.FromArgb(70, 10, 30, 52), -2, -2, ViewW + 4, ViewH + 4);
                Text(g, Menu.Title, FTitle, A(120, Navy), ViewW / 2 + 4, 156, StringAlignment.Center); Text(g, Menu.Title, FTitle, Cream, ViewW / 2, 150, StringAlignment.Center);
                Text(g, "An old rod, a broken boat and a harbour to bring back", FBig, Cream, ViewW / 2, 254, StringAlignment.Center);
            }
            else
            {
                Rect(g, Color.FromArgb(120, 10, 24, 40), -2, -2, ViewW + 4, ViewH + 4);
                Panel(g, r.X, r.Y, r.Width, r.Height);
                Text(g, Menu.Title, FHead, Navy, r.X + 26, r.Y + 22, StringAlignment.Near);
                Coin(g, r.Right - 38, r.Y + 41, 11); Text(g, Coins.ToString(), FBold, Navy, r.Right - 56, r.Y + 29, StringAlignment.Far);
                Wrapped(g, Menu.Text, FBody, Navy, new RectangleF(r.X + 22, r.Y + 68, r.Width - 40, TextLines() * 26 + 12), StringAlignment.Near);
            }
            for (int i = 0; i < Math.Min(VisibleRows, Menu.Options.Count); i++)
            {
                var o = Menu.Options[i + Menu.Scroll]; var q = RowRect(i); bool on = i + Menu.Scroll == Menu.Selected;
                if (title) { q.X += 130; q.Width -= 260; }
                Round(g, on ? (o.Enabled ? Teal : Color.FromArgb(150, 148, 142)) : title ? A(235, Cream) : Color.FromArgb(240, 226, 196), q.X, q.Y, q.Width, q.Height, 9);
                Color c = on ? Color.White : o.Enabled ? Navy : Color.FromArgb(150, 142, 128);
                if (title) { Text(g, o.Label, FBold, c, q.X + q.Width / 2, q.Y + 9, StringAlignment.Center); continue; }
                Text(g, o.Label, FBold, c, q.X + 16, q.Y + 9, StringAlignment.Near);
                float lw = Width(g, o.Label, FBold);
                if (o.Detail != "") Text(g, o.Detail, FSmall, on ? A(225, Color.White) : Muted_, q.X + 30 + lw, q.Y + 12, StringAlignment.Near);
                if (o.Right != "") Text(g, o.Right, FBold, c, q.Right - 16, q.Y + 9, StringAlignment.Far);
            }
            if (Menu.Scroll > 0) Poly(g, Teal, r.Right - 40, r.Y + 68, r.Right - 24, r.Y + 68, r.Right - 32, r.Y + 58);
            if (Menu.Scroll + VisibleRows < Menu.Options.Count) Poly(g, Teal, r.X + r.Width / 2 - 8, r.Bottom - 20, r.X + r.Width / 2 + 8, r.Bottom - 20, r.X + r.Width / 2, r.Bottom - 10);
        }

        void DrawLog(Graphics g)
        {
            Rect(g, Color.FromArgb(120, 10, 24, 40), -2, -2, ViewW + 4, ViewH + 4);
            Panel(g, 40, 56, 1020, 588);
            Text(g, "Fish log", FHead, Navy, 68, 78, StringAlignment.Near); Text(g, "Esc: close", FSmall, Muted_, 1030, 90, StringAlignment.Far);
            for (int i = 0; i < Data.FishCount; i++)
            {
                float x = 64 + i % 5 * 196, y = 130 + i / 5 * 250; bool seen = Caught[i] > 0; var f = Data.Fish[i];
                Round(g, Color.FromArgb(240, 226, 196), x, y, 186, 238, 12); Round(g, seen ? Color.FromArgb(150, 208, 216) : Color.FromArgb(224, 210, 180), x + 10, y + 10, 166, 96, 8);
                DrawFish(g, i, x + 93, y + 60, FitSize(i, 130, 88), 0, !seen);
                Text(g, seen ? f.Name : "???", FBold, Navy, x + 93, y + 114, StringAlignment.Center);
                Wrapped(g, f.Where, FSmall, Muted_, new RectangleF(x + 6, y + 140, 174, 58), StringAlignment.Center);
                if (seen) Text(g, "Caught " + Caught[i] + ", best " + Kg(Record[i]), FSmall, Teal, x + 93, y + 208, StringAlignment.Center);
            }
        }
    }
}
