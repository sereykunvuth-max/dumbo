// The rules: moving, fishing, menus, time and saving. Drawing is in Draw.cs.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;

namespace FishingVillage
{
    // What the player is pressing this frame.
    public class Controls
    {
        public float X, Y;                                         // held direction, -1..1
        public bool Hold;                                          // Space or mouse button held
        public bool Press, Use, Back, Up, Down, Log, Mute, Enter;  // pressed this frame
        public bool Click;
        public float MouseX = -1, MouseY = -1;
        public bool MouseMoved;
    }

    public class Catch
    {
        public int Kind, Value;
        public float Kg;
        public bool Smoked;
        public FishKind Info { get { return Data.Fish[Kind]; } }
    }

    public class Option
    {
        public string Label, Detail = "", Right = "";
        public bool Enabled = true;
        public Action Do;
    }

    public class Menu
    {
        public string Id, Title, Text;
        public List<Option> Options = new List<Option>();
        public int Selected, Scroll;
    }

    public class Building
    {
        public string Id, Name;
        public float X, Y, W, D, Wall; // X, Y: middle of the front wall, at the ground
        public Color WallColor, RoofColor;
        public RectangleF Foot { get { return new RectangleF(X - W / 2, Y - D, W, D); } }
    }

    public class Prop { public string Type; public float X, Y, Size, R; }
    public class Villager { public float X, Y, HomeX, HomeY, Range, VX, VY, Timer, Walk; public int Look; public string[] Lines; public int Line; public bool Near, NeedsSmokehouse; }
    public class Hotspot { public float X, Y, Timer; public bool Bay; }
    public class Particle { public float X, Y, VX, VY, Life, Max, Size, Gravity; public Color Color; }
    public class Floater { public string Text; public float X, Y, Age; public Color Color; }
    public enum Fishing { None, Charge, Fly, Wait, Bite, Fight, Land, Card }
    public enum Pull { Calm, Warn, Surge }

    public partial class Game
    {
        public const float ViewW = 1100, ViewH = 700, WorldW = 2400, WorldH = 1500;
        public const float BayX = 1560, BerthX = 1052, BerthY = 1057, HotspotRadius = 62;

        // ---- Saved ----
        public int Coins, Day = 1, Rod, Line, BagLevel, Favourite = 1;
        public float Hour = Data.WakeHour;
        public bool HasBoat, HasSmokehouse, HasSold, CaughtInBay, Lucky;
        public List<Catch> Bag = new List<Catch>(), Rack = new List<Catch>();
        public float RackReady; // in hours since the first day
        public float[] Record = new float[12];
        public int[] Caught = new int[12];

        // ---- Not saved ----
        public bool Playing, InBoat, Quit, Muted;
        public float PX = 330, PY = 590, FX = 1, FY = 0, Walk, BoatX = BerthX, BoatY = BerthY, BVX, BVY, BoatDir = 1;
        public float CamX, CamY, Clock, Shake;
        public Menu Menu;
        public Fishing Fishing;
        public float Power, ChargeTime, BobX, BobY, FlyFromX, FlyFromY, FlyToX, FlyToY, StateTime, WaitTime, NibbleTime, NibbleShow;
        public Catch Hooked;
        public Pull Pull;
        public float PullTime, Tension, Slack, Energy, SwayDir = 1, SplashTime, ReelClick;
        public bool Reeling, CardIsNew, CardIsRecord;
        public float ShownCoins, Fade, SaveTimer;
        public string Banner = "", BannerText = "";
        public float BannerTime;
        public List<Building> Buildings = new List<Building>();
        public List<Prop> Props = new List<Prop>();
        public List<Villager> Villagers = new List<Villager>();
        public List<Hotspot> Hotspots = new List<Hotspot>();
        public List<Particle> Particles = new List<Particle>();
        public List<Floater> Floaters = new List<Floater>();
        public static readonly RectangleF[] Decks = {
            new RectangleF(740, 735, 520, 50), new RectangleF(1210, 640, 50, 240), new RectangleF(780, 1040, 230, 34) };
        public static readonly PointF[][] Paths = {
            new[] { new PointF(330, 600), new PointF(520, 670), new PointF(640, 740), new PointF(790, 760) },
            new[] { new PointF(640, 740), new PointF(610, 860), new PointF(560, 960), new PointF(560, 1040) },
            new[] { new PointF(560, 960), new PointF(700, 1050), new PointF(810, 1057) },
            new[] { new PointF(560, 1040), new PointF(400, 1130), new PointF(330, 1150) },
            new[] { new PointF(520, 670), new PointF(560, 500), new PointF(680, 370) } };
        public const float CatX = 706, CatY = 806;

        public Action<string> PlaySound;
        public string SavePath; // null: never save (used by the tests)
        public Random Rng;

        public Game(string savePath, int seed)
        {
            SavePath = savePath;
            Rng = new Random(seed);
            BuildWorld();
            SnapCamera();
            Open("title");
        }

        void Sound(string name) { if (PlaySound != null && !Muted) PlaySound(name); }

        // ---------------------------------------------------------------- world

        public static float CoastX(float y)
        {
            return 860 + 60 * (float)Math.Sin(y / 170) + 30 * (float)Math.Sin(y / 67 + 1);
        }

        public static bool OnDeck(float x, float y)
        {
            foreach (var d in Decks) if (d.Contains(x, y)) return true;
            return false;
        }

        public static bool IsWater(float x, float y)
        {
            return x > CoastX(y) + 4 && x < WorldW && y > 0 && y < WorldH && !OnDeck(x, y);
        }

        bool Walkable(float x, float y)
        {
            bool ok = x > 30 && y > 130 && y < WorldH - 30 && x < CoastX(y) - 6;
            foreach (var d in Decks)
                if (x >= d.Left && x <= d.Right - 7 && y >= d.Top + 6 && y <= d.Bottom - 4) ok = true;
            if (!ok) return false;
            foreach (var b in Buildings)
            {
                var f = b.Foot; f.Inflate(9, 4);
                if (f.Contains(x, y)) return false;
            }
            foreach (var p in Props)
                if (p.R > 0 && Dist(x, (y - p.Y) * 1.6f + p.Y, p.X, p.Y) < p.R + 8) return false;
            return true;
        }

        static bool BoatFits(float x, float y)
        {
            if (x > WorldW - 60 || y < 60 || y > WorldH - 60) return false;
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4;
                if (!IsWater(x + 34 * (float)Math.Cos(a), y + 22 * (float)Math.Sin(a))) return false;
            }
            return true;
        }

        public static float Dist(float ax, float ay, float bx, float by)
        {
            float dx = ax - bx, dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        static float Clamp(float v, float a, float b) { return Math.Max(a, Math.Min(b, v)); }
        float Rand(float a, float b) { return a + (float)Rng.NextDouble() * (b - a); }

        public static float PathDistance(float x, float y)
        {
            float best = 1e9f;
            foreach (var path in Paths)
                for (int i = 1; i < path.Length; i++)
                {
                    PointF a = path[i - 1], b = path[i];
                    float dx = b.X - a.X, dy = b.Y - a.Y;
                    float t = Clamp(((x - a.X) * dx + (y - a.Y) * dy) / (dx * dx + dy * dy), 0, 1);
                    best = Math.Min(best, Dist(x, y, a.X + dx * t, a.Y + dy * t));
                }
            return best;
        }

        void AddBuilding(string id, string name, float x, float y, float w, float d, float wall, Color wc, Color rc)
        {
            Buildings.Add(new Building { Id = id, Name = name, X = x, Y = y, W = w, D = d, Wall = wall, WallColor = wc, RoofColor = rc });
        }

        public Building Find(string id) { return Buildings.Find(b => b.Id == id); }

        void BuildWorld()
        {
            AddBuilding("home", "Home", 330, 560, 130, 74, 56, Color.FromArgb(240, 226, 196), Color.FromArgb(200, 92, 72));
            AddBuilding("market", "Market", 640, 690, 150, 50, 44, Color.FromArgb(176, 122, 78), Color.FromArgb(226, 92, 74));
            AddBuilding("tackle", "Tackle shop", 470, 890, 140, 76, 58, Color.FromArgb(196, 222, 218), Color.FromArgb(46, 112, 122));
            AddBuilding("smoke", "Smokehouse", 330, 1110, 150, 80, 64, Color.FromArgb(170, 104, 78), Color.FromArgb(94, 72, 76));
            AddBuilding("light", "Old lighthouse", 690, 330, 84, 50, 200, Color.FromArgb(220, 212, 198), Color.FromArgb(150, 84, 76));
            AddBuilding("radio", "Old radio tower", 210, 330, 70, 46, 160, Color.FromArgb(130, 130, 134), Color.FromArgb(130, 130, 134));
            AddBuilding("cottage", "", 150, 760, 116, 68, 50, Color.FromArgb(232, 214, 186), Color.FromArgb(106, 134, 106));
            AddBuilding("cottage", "", 200, 960, 112, 66, 50, Color.FromArgb(222, 206, 200), Color.FromArgb(126, 112, 148));

            Prop("lamp", 740, 722, 1, 5); Prop("lamp", 560, 710, 1, 5); Prop("lamp", 640, 960, 1, 5);
            Prop("lamp", 420, 1150, 1, 5); Prop("lamp", 760, 1030, 1, 5);
            Prop("barrel", 735, 690, 1, 11); Prop("barrel", 757, 684, 1, 11); Prop("crate", 548, 884, 1, 13);
            Prop("crate", 572, 890, 0.8f, 11); Prop("net", 700, 1010, 1, 0); Prop("crate", 722, 666, 1, 13);
            Prop("barrel", 380, 884, 1, 11); Prop("net", 770, 850, 1, 0);

            var r = new Random(12);
            for (int tries = 0, n = 0; tries < 4000 && n < 74; tries++)
            {
                float y = 150 + (float)r.NextDouble() * 1310, x = 20 + (float)r.NextDouble() * 900;
                if (x > CoastX(y) - 80 || PathDistance(x, y) < 62) continue;
                bool ok = true;
                foreach (var b in Buildings)
                {
                    var f = b.Foot; f.Inflate(46, 40); f.Height += 50; f.Y -= b.Wall * 0.5f;
                    if (f.Contains(x, y)) ok = false;
                }
                foreach (var p in Props) if (Dist(x, y, p.X, p.Y) < (p.Type == "tree" ? 58 : 48)) ok = false;
                if (!ok || Dist(x, y, CatX, CatY) < 60) continue;
                n++;
                if (r.NextDouble() < 0.7) Prop("tree", x, y, 0.8f + (float)r.NextDouble() * 0.5f, 10);
                else Prop(r.NextDouble() < 0.5 ? "rock" : "bush", x, y, 0.8f + (float)r.NextDouble() * 0.5f, 14);
            }

            Villagers.Add(new Villager { X = 600, Y = 790, HomeX = 610, HomeY = 790, Range = 60, Look = 0, Lines = new[] {
                "When it splashes, let go! Reel when it's calm.", "The market pays double for one fish each day.",
                "Bubbles in the water? Cast right into them.", "Squid only bite at night." } });
            Villagers.Add(new Villager { X = 440, Y = 660, HomeX = 440, HomeY = 670, Range = 70, Look = 1, Lines = new[] {
                "This harbour was full of boats once.", "A stronger line lets you fight bigger fish.",
                "The cat brings luck, if you share.", "They say a king lives out in the bay." } });
            Villagers.Add(new Villager { X = 430, Y = 1180, HomeX = 440, HomeY = 1190, Range = 60, Look = 2, NeedsSmokehouse = true, Lines = new[] {
                "I moved back when I smelled the smoke!", "Fill the racks before bed. They'll be ready by morning.",
                "Smoked tuna. Now that's worth money." } });

            Hotspots.Add(new Hotspot()); Hotspots.Add(new Hotspot { Bay = true }); Hotspots.Add(new Hotspot { Bay = true });
            foreach (var h in Hotspots) MoveHotspot(h);
        }

        void Prop(string type, float x, float y, float size, float r) { Props.Add(new Prop { Type = type, X = x, Y = y, Size = size, R = r }); }

        void MoveHotspot(Hotspot h)
        {
            for (int i = 0; i < 60; i++)
            {
                h.X = h.Bay ? Rand(BayX + 80, WorldW - 180) : Rand(1010, 1390);
                h.Y = h.Bay ? Rand(180, WorldH - 180) : Rand(560, 960);
                if (IsWater(h.X, h.Y) && IsWater(h.X - 70, h.Y) && IsWater(h.X, h.Y - 60) && IsWater(h.X, h.Y + 60) && IsWater(h.X + 70, h.Y)) break;
            }
            h.Timer = Rand(50, 80);
        }

        public bool InHotspot(float x, float y)
        {
            foreach (var h in Hotspots) if (Dist(x, y, h.X, h.Y) < HotspotRadius) return true;
            return false;
        }

        public bool IsNight { get { return Hour >= 18; } }
        public float TotalHours { get { return Day * 24 + Hour; } }
        public int BagSize { get { return Data.BagSize[BagLevel]; } }

        // -------------------------------------------------------------- update

        public void Update(float dt, Controls c)
        {
            Clock += dt;
            if (c.Mute) { Muted = !Muted; Say(Muted ? "Sound off" : "Sound on"); }
            ShownCoins += (Coins - ShownCoins) * Math.Min(1, dt * 9);
            if (Math.Abs(Coins - ShownCoins) < 0.6f) ShownCoins = Coins;
            Fade = Math.Max(0, Fade - dt * 1.4f);
            Shake = Math.Max(0, Shake - dt * 3);
            BannerTime = Math.Max(0, BannerTime - dt);
            UpdateEffects(dt);

            if (Menu != null) { UpdateMenu(c); if (!Playing) MoveCamera(dt); return; }
            if (!Playing) return;
            if (Fishing == Fishing.Card)
            {
                StateTime += dt;
                if (StateTime > 0.35f && (c.Press || c.Use || c.Enter || c.Back || c.Click)) { Fishing = Fishing.None; Hooked = null; Save(); }
                return;
            }

            Hour += dt / Data.SecondsPerHour;
            if (Hour >= Data.LatestHour)
            {
                if (Fishing == Fishing.None) { Sleep(true); return; }
                Hour = Data.LatestHour;
            }
            if ((SaveTimer += dt) > 20) Save();

            foreach (var h in Hotspots)
                if ((h.Timer -= dt) < 0 && (Fishing == Fishing.None || Dist(BobX, BobY, h.X, h.Y) > HotspotRadius)) MoveHotspot(h);
            MoveVillagers(dt);

            if (Fishing == Fishing.None)
            {
                if (c.Back) { Open("pause"); return; }
                if (c.Log) { Open("log"); return; }
                if (InBoat) MoveBoat(dt, c); else MovePlayer(dt, c);
                if (c.Use) UseNearby();
                else if (c.Press) StartCharge();
            }
            else UpdateFishing(dt, c);
            MoveCamera(dt);
        }

        void MovePlayer(float dt, Controls c)
        {
            float len = Dist(c.X, c.Y, 0, 0);
            if (len < 0.01f) { Walk = 0; return; }
            float dx = c.X / len, dy = c.Y / len, step = Data.WalkSpeed * dt;
            FX = dx; FY = dy;
            Walk += dt;
            if (Walkable(PX + dx * step, PY + dy * step)) { PX += dx * step; PY += dy * step; }
            else if (Walkable(PX + dx * step, PY)) PX += dx * step;
            else if (Walkable(PX, PY + dy * step)) PY += dy * step;
        }

        void MoveBoat(float dt, Controls c)
        {
            float len = Dist(c.X, c.Y, 0, 0), k = Math.Min(1, dt * 2.6f);
            float tx = 0, ty = 0;
            if (len > 0.01f)
            {
                FX = c.X / len; FY = c.Y / len;
                tx = FX * Data.BoatSpeed; ty = FY * Data.BoatSpeed;
                if (Math.Abs(c.X) > 0.1f) BoatDir = Math.Sign(c.X);
            }
            BVX += (tx - BVX) * k; BVY += (ty - BVY) * k;
            if (BoatFits(BoatX + BVX * dt, BoatY)) BoatX += BVX * dt;
            else { BVX = 0; if (BoatX + 80 > WorldW && c.X > 0 && Floaters.Count == 0) Say("Too rough out there for this boat"); }
            if (BoatFits(BoatX, BoatY + BVY * dt)) BoatY += BVY * dt; else BVY = 0;
            PX = BoatX; PY = BoatY;
            float speed = Dist(BVX, BVY, 0, 0);
            if (speed > 90 && Rng.NextDouble() < dt * 26)
                AddParticle(BoatX - BVX / speed * 34 + Rand(-8, 8), BoatY - BVY / speed * 14 + 8 + Rand(-5, 5), Rand(-10, 10), Rand(-6, 6), 0.9f, Rand(4, 8), 0, Color.FromArgb(190, 255, 255, 255));
        }

        void MoveVillagers(float dt)
        {
            foreach (var v in Villagers)
            {
                if (v.NeedsSmokehouse && !HasSmokehouse) continue;
                bool near = !InBoat && Dist(PX, PY, v.X, v.Y) < 74;
                if (near && !v.Near) v.Line = (v.Line + 1) % v.Lines.Length;
                v.Near = near;
                if (near) { v.Walk = 0; continue; }
                if ((v.Timer -= dt) <= 0)
                {
                    v.Timer = Rand(1.5f, 4);
                    double a = Rng.NextDouble() * Math.PI * 2;
                    bool rest = Rng.NextDouble() < 0.5;
                    v.VX = rest ? 0 : (float)Math.Cos(a) * 45; v.VY = rest ? 0 : (float)Math.Sin(a) * 45;
                }
                float nx = v.X + v.VX * dt, ny = v.Y + v.VY * dt;
                if (Dist(nx, ny, v.HomeX, v.HomeY) < v.Range && Walkable(nx, ny)) { v.X = nx; v.Y = ny; v.Walk = v.VX == 0 && v.VY == 0 ? 0 : v.Walk + dt; }
                else { v.VX = v.VY = 0; v.Walk = 0; }
            }
        }

        void CameraTarget(out float x, out float y)
        {
            x = PX; y = PY - 20;
            if (Fishing >= Fishing.Fly && Fishing <= Fishing.Fight) { x = (PX + BobX) / 2; y = (PY + BobY) / 2; }
            if (!Playing) { x = 1170; y = 790; }
            x = Clamp(x - ViewW / 2, 0, WorldW - ViewW);
            y = Clamp(y - ViewH / 2, 0, WorldH - ViewH);
        }

        void MoveCamera(float dt)
        {
            float x, y; CameraTarget(out x, out y);
            float k = Math.Min(1, dt * 5);
            CamX += (x - CamX) * k; CamY += (y - CamY) * k;
        }

        public void SnapCamera() { CameraTarget(out CamX, out CamY); }

        void UpdateEffects(float dt)
        {
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                var p = Particles[i];
                p.X += p.VX * dt; p.Y += p.VY * dt; p.VY += p.Gravity * dt;
                if ((p.Life -= dt) <= 0) Particles.RemoveAt(i);
            }
            for (int i = Floaters.Count - 1; i >= 0; i--)
                if ((Floaters[i].Age += dt) > 1.7f) Floaters.RemoveAt(i);
            if (HasSmokehouse && Rack.Count > 0 && Rng.NextDouble() < dt * 5)
            {
                var b = Find("smoke");
                AddParticle(b.X + 44, b.Y - b.Wall - b.D - 10, Rand(6, 16), Rand(-30, -18), 2.6f, Rand(8, 15), 0, Color.FromArgb(150, 236, 232, 226));
            }
        }

        void AddParticle(float x, float y, float vx, float vy, float life, float size, float gravity, Color color)
        {
            Particles.Add(new Particle { X = x, Y = y, VX = vx, VY = vy, Life = life, Max = life, Size = size, Gravity = gravity, Color = color });
        }

        void Splash(float x, float y, int n, float force)
        {
            for (int i = 0; i < n; i++)
                AddParticle(x + Rand(-6, 6), y, Rand(-50, 50) * force, Rand(-130, -50) * force, Rand(0.3f, 0.7f), Rand(3, 6), 300, Color.FromArgb(230, 240, 250, 255));
        }

        void Say(string text) { Say(text, Color.White); }
        void Say(string text, Color c)
        {
            foreach (var f in Floaters) if (f.Age < 0.5f) f.Y -= 26;
            Floaters.Add(new Floater { Text = text, X = PX, Y = PY - 78, Color = c });
        }

        void ShowBanner(string title, string text) { Banner = title; BannerText = text; BannerTime = 5; }

        // ------------------------------------------------------------- fishing

        void StartCharge()
        {
            if (Bag.Count >= BagSize) { Say("Your bag is full. Sell some fish first."); Sound("no"); return; }
            Fishing = Fishing.Charge; ChargeTime = 0; Power = 0; BVX = BVY = 0;
        }

        public PointF CastTarget()
        {
            float d = 55 + (Data.CastRange[Rod] - 55) * Power;
            return new PointF(PX + FX * d, PY + FY * d);
        }

        void UpdateFishing(float dt, Controls c)
        {
            StateTime += dt;
            if (Fishing == Fishing.Charge)
            {
                float len = Dist(c.X, c.Y, 0, 0);
                if (len > 0.01f) { FX = c.X / len; FY = c.Y / len; if (InBoat && Math.Abs(FX) > 0.1f) BoatDir = Math.Sign(FX); }
                if (c.Back) { Fishing = Fishing.None; return; }
                ChargeTime += dt;
                float t = ChargeTime * 1.15f % 2;
                Power = t < 1 ? t : 2 - t;
                if (c.Hold) return;
                var target = CastTarget();
                if (!IsWater(target.X, target.Y)) { Fishing = Fishing.None; Say("Face the water and cast again"); Sound("no"); return; }
                FlyFromX = PX; FlyFromY = PY - 40; FlyToX = target.X; FlyToY = target.Y;
                BobX = FlyFromX; BobY = FlyFromY;
                SetFishing(Fishing.Fly); Sound("cast");
            }
            else if (Fishing == Fishing.Fly)
            {
                float t = Math.Min(1, StateTime / 0.45f);
                BobX = FlyFromX + (FlyToX - FlyFromX) * t;
                BobY = FlyFromY + (FlyToY - FlyFromY) * t - 60 * (float)Math.Sin(t * Math.PI);
                if (t < 1) return;
                BobX = FlyToX; BobY = FlyToY;
                Splash(BobX, BobY, 7, 0.7f); Sound("plop");
                WaitTime = Rand(2.2f, 6) / (1 + 0.1f * Rod) * (InHotspot(BobX, BobY) ? 0.5f : 1);
                NibbleTime = Rand(0.7f, 2);
                SetFishing(Fishing.Wait);
            }
            else if (Fishing == Fishing.Wait)
            {
                NibbleShow = Math.Max(0, NibbleShow - dt);
                if (c.Press || c.Back) { StopFishing(null); return; }
                if ((NibbleTime -= dt) < 0 && WaitTime - StateTime > 0.6f) { NibbleTime = Rand(0.8f, 2.2f); NibbleShow = 0.25f; }
                if (StateTime < WaitTime) return;
                Hooked = PickCatch();
                Splash(BobX, BobY, 10, 1); Sound("bite");
                SetFishing(Fishing.Bite);
            }
            else if (Fishing == Fishing.Bite)
            {
                if (c.Press)
                {
                    Pull = Pull.Calm; PullTime = Rand(0.7f, 1.3f); Tension = 25; Slack = 0; Energy = 1;
                    Shake = 0.4f;
                    SetFishing(Fishing.Fight);
                }
                else if (StateTime > Data.HookTime) StopFishing("Too slow, it swam off");
            }
            else if (Fishing == Fishing.Fight) UpdateFight(dt, c.Hold);
            else if (Fishing == Fishing.Land)
            {
                float t = Math.Min(1, StateTime / 0.5f);
                BobX = FlyFromX + (PX - FlyFromX) * t;
                BobY = FlyFromY + (PY - 40 - FlyFromY) * t - 80 * (float)Math.Sin(t * Math.PI);
                if (t >= 1) KeepCatch();
            }
        }

        void SetFishing(Fishing f) { Fishing = f; StateTime = 0; }

        void StopFishing(string why)
        {
            Fishing = Fishing.None; Hooked = null; Reeling = false;
            if (why != null) { Say(why, Color.FromArgb(255, 170, 150)); Sound("no"); }
        }

        // Rare fish get more likely in bubbling water and when the cat likes you.
        public float Chance(int kind, bool bay, bool hot)
        {
            var f = Data.Fish[kind];
            float w = bay ? f.BayChance : f.PierChance;
            if (f.NightOnly && !IsNight) return 0;
            if (f.HotspotOnly && !hot) return 0;
            if (hot && !f.Junk && f.Price >= 20) w *= 2;
            if (Lucky && !f.Junk && f.Price >= 20) w *= 1.5f;
            return w;
        }

        public Catch PickCatch()
        {
            bool bay = BobX > BayX, hot = InHotspot(BobX, BobY);
            float total = 0;
            for (int i = 0; i < Data.Fish.Length; i++) total += Chance(i, bay, hot);
            float r = Rand(0, total);
            int kind = 0;
            for (int i = 0; i < Data.Fish.Length; i++)
            {
                float w = Chance(i, bay, hot);
                if (w <= 0) continue;
                kind = i;
                if ((r -= w) < 0) break;
            }
            return MakeCatch(kind, (float)(Rng.NextDouble() + Rng.NextDouble()) / 2);
        }

        public Catch MakeCatch(int kind, float size) // size: 0 smallest, 1 biggest
        {
            var f = Data.Fish[kind];
            return new Catch { Kind = kind, Kg = f.MinKg + (f.MaxKg - f.MinKg) * size, Value = Math.Max(1, (int)Math.Round(f.Price * (0.6f + 0.8f * size))) };
        }

        public float HookedPower()
        {
            var f = Hooked.Info;
            return f.Power * (0.85f + 0.3f * (Hooked.Kg - f.MinKg) / (f.MaxKg - f.MinKg));
        }

        void UpdateFight(float dt, bool reel)
        {
            Reeling = reel;
            float p = HookedPower(), strength = Data.LineStrength[Line];
            if ((PullTime -= dt) <= 0)
            {
                if (Pull == Pull.Calm) { Pull = Pull.Warn; PullTime = Data.WarnTime; Splash(BobX, BobY, 10, 0.9f); Sound("splash"); }
                else if (Pull == Pull.Warn) { Pull = Pull.Surge; PullTime = (0.7f + 0.28f * p) * (0.5f + 0.5f * Energy); SwayDir = Rng.Next(2) * 2 - 1; Shake = 0.5f; }
                else { Pull = Pull.Calm; PullTime = Rand(1.4f, 2.5f); Energy *= 0.86f; }
            }
            float pull = p * (0.45f + 0.55f * Energy), change, move; // move: how fast it comes closer
            if (Pull == Pull.Surge)
            {
                change = reel ? (62 + 36 * pull) / strength : (-16 + 9 * pull) / strength;
                move = reel ? 4 : -(14 + 9 * pull);
                if ((SplashTime -= dt) < 0) { SplashTime = 0.13f; Splash(BobX, BobY, 3, 0.8f); }
            }
            else
            {
                change = reel ? (15 + 9 * pull) / strength : -48;
                move = reel ? Data.Reel * Data.ReelSpeed[Rod] / (0.6f + 0.4f * pull) : -4;
            }
            Tension = Clamp(Tension + change * dt, 0, 100);
            if (reel && (ReelClick -= dt) < 0) { ReelClick = Pull == Pull.Surge ? 0.07f : 0.13f; Sound("reel"); }

            if (Tension >= 100)
            {
                bool weak = p / strength > 1.6f;
                Shake = 1; Splash(BobX, BobY, 14, 1.2f);
                StopFishing(weak ? "SNAP! You need a stronger line for that one" : "SNAP! Let go when it pulls");
                Sound("snap");
                return;
            }
            Slack = Tension <= 0 ? Slack + dt : 0;
            if (Slack > Data.SlackTime) { StopFishing("The line went loose and it slipped off"); return; }

            float d = Dist(BobX, BobY, PX, PY), ux = (PX - BobX) / d, uy = (PY - BobY) / d;
            float sway = SwayDir * (Pull == Pull.Surge ? 55 : 14) * (float)Math.Cos(Clock * 2.2f) * dt;
            if (IsWater(BobX - uy * sway, BobY + ux * sway)) { BobX -= uy * sway; BobY += ux * sway; }
            float nx = BobX + ux * move * dt, ny = BobY + uy * move * dt;
            if (move > 0 && (d < 44 || !IsWater(nx, ny))) { Land(); return; }
            if (IsWater(nx, ny)) { BobX = nx; BobY = ny; }
            if (d > Data.CastRange[Rod] + 190) StopFishing("It took all your line and got away");
        }

        void Land()
        {
            FlyFromX = BobX; FlyFromY = BobY; Reeling = false;
            Splash(BobX, BobY, 16, 1.1f); Sound("splash");
            SetFishing(Fishing.Land);
        }

        void KeepCatch()
        {
            int k = Hooked.Kind;
            CardIsNew = Caught[k] == 0;
            CardIsRecord = !CardIsNew && !Hooked.Info.Junk && Hooked.Kg > Record[k];
            Caught[k]++;
            Record[k] = Math.Max(Record[k], Hooked.Kg);
            Bag.Add(Hooked);
            if (BobX > BayX || PX > BayX) CaughtInBay = true;
            Sound(k == Data.King || Hooked.Info.Price >= 90 ? "big" : "catch");
            if (k == Data.King && Caught[k] == 1) ShowBanner("You caught the Harbour King!", "The whole village is talking about it. Keep fishing as long as you like.");
            SetFishing(Fishing.Card);
        }

        // ---------------------------------------------------------- interacting

        public string Nearby()
        {
            if (InBoat) return Dist(BoatX, BoatY, BerthX, BerthY) < 80 ? "dock" : null;
            if (Dist(PX, PY, 992, 1057) < 46) return "boat";
            if (Dist(PX, PY, CatX, CatY) < 40) return "cat";
            foreach (var b in Buildings)
                if (b.Id != "cottage" && Math.Abs(PX - b.X) < b.W / 2 + 6 && PY > b.Y - 4 && PY < b.Y + 48) return b.Id;
            return null;
        }

        void UseNearby()
        {
            string id = Nearby();
            if (id == null) return;
            if (id == "dock") { LeaveBoat(); return; }
            if (id == "boat" && HasBoat) { InBoat = true; PX = BoatX; PY = BoatY; BVX = BVY = 0; Sound("plop"); return; }
            if (id == "light" || id == "radio") { Say("It's falling apart. Maybe one day..."); return; }
            Open(id);
        }

        void LeaveBoat()
        {
            InBoat = false; BoatX = BerthX; BoatY = BerthY; BVX = BVY = 0; BoatDir = 1; PX = 985; PY = 1057; Save();
        }

        public string Prompt()
        {
            switch (Fishing)
            {
                case Fishing.Charge: return "Let go of Space to cast. WASD changes direction.";
                case Fishing.Fly: return "";
                case Fishing.Wait: return "Wait for the float to go under...";
                case Fishing.Bite: return "Press Space!";
                case Fishing.Fight: return "";
                case Fishing.Land: case Fishing.Card: return "";
            }
            switch (Nearby())
            {
                case "dock": return "E: tie up the boat";
                case "boat": return HasBoat ? "E: get in the boat" : "E: look at the broken boat";
                case "cat": return "E: say hello to the cat";
                case "home": return "E: go home";
                case "market": return "E: open the market";
                case "tackle": return "E: open the tackle shop";
                case "smoke": return HasSmokehouse ? "E: use the smokehouse" : "E: look at the old smokehouse";
                case "light": return "E: look at the old lighthouse";
                case "radio": return "E: look at the old radio tower";
            }
            if (Bag.Count >= BagSize) return "Your bag is full. Sell your fish at the market.";
            if (Caught[0] + Bag.Count == 0 && !HasSold) return "Walk with WASD to the end of the pier, face the water and hold Space.";
            if (InBoat || PX > CoastX(PY) - 60) return "Hold Space to cast";
            return "";
        }

        // The next thing to work towards, with progress from 0 to 1.
        public string Goal(out float progress)
        {
            int fish = 0; for (int i = 0; i < Data.FishCount; i++) fish += Caught[i];
            progress = 0;
            if (fish < 3 && !HasSold) { progress = fish / 3f; return "Catch 3 fish from the pier"; }
            if (!HasSold) return "Sell your fish at the market";
            if (Rod + Line + BagLevel == 0) { progress = Coins / 40f; return "Buy something at the tackle shop"; }
            if (!HasBoat) { progress = Coins / (float)Data.BoatCost; return "Save " + Data.BoatCost + " coins to repair the boat"; }
            if (!CaughtInBay) return "Take the boat out to the bay and catch something";
            if (!HasSmokehouse) { progress = Coins / (float)Data.SmokehouseCost; return "Save " + Data.SmokehouseCost + " coins to restore the smokehouse"; }
            if (Caught[Data.King] == 0) { progress = (Rod + Line) / 6f; return "Get better gear and catch the Harbour King"; }
            int kinds = 0; for (int i = 0; i < Data.FishCount; i++) if (Caught[i] > 0) kinds++;
            progress = kinds / (float)Data.FishCount;
            return kinds < Data.FishCount ? "Catch every kind of fish (" + kinds + " of " + Data.FishCount + ")" : "You've caught every fish in the harbour!";
        }

        // --------------------------------------------------------------- menus

        public void Open(string id)
        {
            int selected = Menu != null && Menu.Id == id ? Menu.Selected : 0, scroll = Menu != null && Menu.Id == id ? Menu.Scroll : 0;
            var m = Menu = new Menu { Id = id, Selected = selected, Scroll = scroll, Text = "" };
            switch (id)
            {
                case "title":
                    m.Title = "Fishing Village";
                    if (HasSave()) Add("Continue", "", "", true, () => { if (Load()) StartPlaying(); else { Reset(); Open("title"); } });
                    Add("New game", "", "", true, () => { if (HasSave()) Open("newgame"); else { Reset(); StartPlaying(); } });
                    Add("Quit", "", "", true, () => Quit = true);
                    break;
                case "newgame":
                    m.Title = "Start again?";
                    m.Text = "This replaces your saved village.";
                    Add("Keep my village", "", "", true, () => Open("title"));
                    Add("Start a new game", "", "", true, () => { Reset(); StartPlaying(); });
                    break;
                case "pause":
                    m.Title = "Paused";
                    m.Text = "WASD: move     Space: cast and reel     E: use     L: fish log";
                    Add("Continue", "", "", true, Close);
                    Add("Fish log", "", "", true, () => Open("log"));
                    Add(Muted ? "Turn sound on" : "Turn sound off", "", "", true, () => { Muted = !Muted; Open("pause"); });
                    Add("Save and quit", "", "", true, () => { Save(); Quit = true; });
                    break;
                case "log": m.Title = "Fish log"; break;
                case "market": BuildMarket(m); break;
                case "tackle":
                    m.Title = "Tackle shop";
                    m.Text = "Better gear means bigger fish.";
                    AddUpgrade("Rod", Data.RodNames, Data.RodCost, Rod, "Casts further and reels faster", () => Rod++);
                    AddUpgrade("Line", Data.LineNames, Data.LineCost, Line, "Takes more pull before it snaps", () => Line++);
                    AddUpgrade("Bag", Data.BagNames, Data.BagCost, BagLevel, BagLevel < 3 ? "Holds " + Data.BagSize[BagLevel + 1] + " instead of " + BagSize : "", () => BagLevel++);
                    Add("Leave", "", "", true, Close);
                    break;
                case "boat":
                    m.Title = "The broken boat";
                    m.Text = "Holes in the bottom and no oars. Fixed up, it could take you out to the bay, where the big fish are.";
                    Add("Repair the boat", "", Data.BoatCost + " coins", Coins >= Data.BoatCost, () =>
                    {
                        Coins -= Data.BoatCost; HasBoat = true; Sound("build"); Close(); Save();
                        ShowBanner("The boat floats!", "Press E at the end of the dock to get in, then head right to the bay.");
                    });
                    Add("Leave", "", "", true, Close);
                    break;
                case "smoke": BuildSmokehouse(m); break;
                case "home":
                    m.Title = "Home";
                    m.Text = "Sleep until 6 in the morning. The game is saved.";
                    Add("Go to sleep", "", "", true, () => { Close(); Sleep(false); });
                    Add("Not yet", "", "", true, Close);
                    break;
                case "cat":
                    m.Title = "The harbour cat";
                    var gift = Cheapest();
                    m.Text = Lucky ? "The cat purrs. You feel lucky for the rest of the day." : "The cat looks at your bag. Rare fish are more likely today if you share.";
                    if (!Lucky) Add(gift == null ? "You have no fish to share" : "Give the cat a " + gift.Info.Name.ToLower(), "", "", gift != null, () => { Bag.Remove(gift); Lucky = true; Sound("catch"); Open("cat"); });
                    Add(Lucky ? "Bye, cat" : "Not now", "", "", true, Close);
                    break;
            }
            m.Selected = Math.Max(0, Math.Min(m.Selected, m.Options.Count - 1));
            KeepSelectedVisible();
        }

        void Add(string label, string detail, string right, bool enabled, Action action)
        {
            Menu.Options.Add(new Option { Label = label, Detail = detail, Right = right, Enabled = enabled, Do = action });
        }

        void AddUpgrade(string type, string[] names, int[] cost, int level, string effect, Action buy)
        {
            if (level >= names.Length - 1) { Add(names[level], "The best " + type.ToLower() + " there is", "Owned", false, null); return; }
            int price = cost[level + 1];
            Add(names[level + 1], effect, price + " coins", Coins >= price, () => { Coins -= price; buy(); Sound("buy"); Save(); Open("tackle"); });
        }

        public int PriceOf(Catch c)
        {
            float v = c.Value;
            if (c.Smoked) v *= Data.SmokeBonus;
            if (c.Kind == Favourite) v *= Data.FavouriteBonus;
            return (int)Math.Round(v);
        }

        void BuildMarket(Menu m)
        {
            m.Title = "Market";
            m.Text = "Today's favourite: " + Data.Fish[Favourite].Name.ToLower() + ". It sells for double.";
            int total = 0;
            foreach (var c in Bag) total += PriceOf(c);
            if (Bag.Count > 0) Add("Sell everything", "", "+" + total, true, () => Sell(c => true));
            else m.Text += "\nYour bag is empty. Come back with some fish.";
            for (int smoked = 0; smoked < 2; smoked++)
                for (int k = 0; k < Data.Fish.Length; k++)
                {
                    int n = 0, sum = 0, kind = k; bool s = smoked == 1;
                    foreach (var c in Bag) if (c.Kind == kind && c.Smoked == s) { n++; sum += PriceOf(c); }
                    if (n > 0) Add((s ? "Smoked " + Data.Fish[k].Name.ToLower() : Data.Fish[k].Name) + (n > 1 ? "  x" + n : ""), kind == Favourite ? "Double today" : "", "+" + sum, true, () => Sell(c => c.Kind == kind && c.Smoked == s));
                }
            Add("Leave", "", "", true, Close);
        }

        void Sell(Predicate<Catch> which)
        {
            int sum = 0;
            foreach (var c in Bag) if (which(c)) sum += PriceOf(c);
            Bag.RemoveAll(which);
            Coins += sum; HasSold = true;
            Sound("coin");
            Say("+" + sum + " coins", Color.FromArgb(255, 220, 110));
            Save();
            if (Bag.Count == 0) Close(); else Open("market");
        }

        void BuildSmokehouse(Menu m)
        {
            if (!HasSmokehouse)
            {
                m.Title = "The old smokehouse";
                m.Text = "The roof has caved in, but the ovens still work. Smoked fish sell for 80% more.";
                Add("Restore the smokehouse", "", Data.SmokehouseCost + " coins", Coins >= Data.SmokehouseCost, () =>
                {
                    Coins -= Data.SmokehouseCost; HasSmokehouse = true; Sound("build"); Close(); Save();
                    ShowBanner("The smokehouse is open!", "Hang your fish on the racks and come back later. Someone has moved back to the village too.");
                });
                Add("Leave", "", "", true, Close);
                return;
            }
            m.Title = "Smokehouse";
            if (Rack.Count > 0)
            {
                float left = RackReady - TotalHours;
                bool ready = left <= 0;
                m.Text = ready ? "Your " + Rack.Count + " fish are ready!" : Rack.Count + " fish are smoking. Ready in about " + Math.Ceiling(left) + (Math.Ceiling(left) == 1 ? " hour." : " hours.");
                int room = BagSize - Bag.Count;
                if (ready) Add(room > 0 ? "Take the smoked fish" : "Your bag is full", "", "", room > 0, () =>
                {
                    while (Rack.Count > 0 && Bag.Count < BagSize) { Bag.Add(Rack[0]); Rack.RemoveAt(0); }
                    Sound("catch"); Save(); Open("smoke");
                });
            }
            else
            {
                var fresh = Bag.FindAll(c => !c.Smoked && !c.Info.Junk);
                fresh.Sort((a, b) => b.Value.CompareTo(a.Value));
                if (fresh.Count > Data.RackSize) fresh.RemoveRange(Data.RackSize, fresh.Count - Data.RackSize);
                m.Text = "There's room for " + Data.RackSize + " fish. Smoking takes " + (int)Data.SmokeHours + " hours and makes them worth 80% more.";
                Add(fresh.Count > 0 ? "Hang up " + fresh.Count + " fish" : "You have no fresh fish", fresh.Count > 0 ? "Your most valuable ones first" : "", "", fresh.Count > 0, () =>
                {
                    foreach (var c in fresh) { Bag.Remove(c); c.Smoked = true; Rack.Add(c); }
                    RackReady = TotalHours + Data.SmokeHours;
                    Sound("buy"); Save(); Open("smoke");
                });
            }
            Add("Leave", "", "", true, Close);
        }

        Catch Cheapest()
        {
            Catch best = null;
            foreach (var c in Bag) if (!c.Info.Junk && (best == null || PriceOf(c) < PriceOf(best))) best = c;
            return best;
        }

        public void Close() { Menu = null; }

        public const int VisibleRows = 7;
        const float MenuW = 600, RowH = 48;

        public RectangleF MenuRect()
        {
            float h = Menu.Id == "title" ? 0 : 74 + TextLines() * 26 + 14;
            float total = h + Math.Min(VisibleRows, Menu.Options.Count) * RowH + 18;
            float y = Menu.Id == "title" ? 380 : (ViewH - total) / 2;
            return new RectangleF((ViewW - MenuW) / 2, y, MenuW, total);
        }

        public int TextLines() { return Menu.Text == "" ? 0 : 1 + (Menu.Text.Contains("\n") ? 1 : 0) + (Menu.Text.Length > 72 && !Menu.Text.Contains("\n") ? 1 : 0); }

        public RectangleF RowRect(int i) // i counts from the first visible row
        {
            var r = MenuRect();
            float top = Menu.Id == "title" ? 0 : 74 + TextLines() * 26 + 14;
            return new RectangleF(r.X + 20, r.Y + top + i * RowH, r.Width - 40, RowH - 6);
        }

        void KeepSelectedVisible()
        {
            Menu.Scroll = Math.Max(0, Math.Min(Menu.Scroll, Menu.Options.Count - VisibleRows));
            if (Menu.Selected < Menu.Scroll) Menu.Scroll = Menu.Selected;
            if (Menu.Selected >= Menu.Scroll + VisibleRows) Menu.Scroll = Menu.Selected - VisibleRows + 1;
        }

        void UpdateMenu(Controls c)
        {
            if (Menu.Id == "log")
            {
                if (c.Back || c.Log || c.Use || c.Press || c.Enter || c.Click) Close();
                return;
            }
            if (c.Back)
            {
                if (Menu.Id == "newgame") Open("title"); else if (Menu.Id != "title") Close();
                return;
            }
            int n = Menu.Options.Count;
            if (c.Up) { Menu.Selected = (Menu.Selected + n - 1) % n; Sound("move"); }
            if (c.Down) { Menu.Selected = (Menu.Selected + 1) % n; Sound("move"); }
            if (c.Up || c.Down) KeepSelectedVisible();
            bool chosen = c.Use || c.Press || c.Enter;
            if (c.MouseMoved || c.Click)
                for (int i = 0; i < Math.Min(VisibleRows, n); i++)
                    if (RowRect(i).Contains(c.MouseX, c.MouseY)) { Menu.Selected = i + Menu.Scroll; chosen |= c.Click; }
            if (!chosen) return;
            var o = Menu.Options[Menu.Selected];
            if (o.Enabled && o.Do != null) o.Do(); else Sound("no");
        }

        // ------------------------------------------------------ days and saving

        void StartPlaying()
        {
            Playing = true; Close();
            PX = 330; PY = 600; FX = 1; FY = 0;
            ShownCoins = Coins; Fade = 1;
            SnapCamera(); Save();
        }

        void Sleep(bool fellAsleep)
        {
            Day++; Hour = Data.WakeHour; Lucky = false;
            InBoat = false; BoatX = BerthX; BoatY = BerthY; BVX = BVY = 0;
            Fishing = Fishing.None; Hooked = null;
            PX = 330; PY = 600; Fade = 1.4f;
            // Pick a different favourite, from fish you can reach.
            int old = Favourite;
            do Favourite = Rng.Next(HasBoat ? 8 : 6); while (Favourite == old);
            foreach (var h in Hotspots) MoveHotspot(h);
            SnapCamera(); Save();
            ShowBanner("Day " + Day, (fellAsleep ? "You nodded off, and someone carried you home. " : "") + "The market wants " + Data.Fish[Favourite].Name.ToLower() + " today.");
        }

        void Reset()
        {
            Coins = Rod = Line = BagLevel = 0; Day = 1; Favourite = 1; Hour = Data.WakeHour;
            HasBoat = HasSmokehouse = HasSold = CaughtInBay = Lucky = InBoat = false;
            Bag.Clear(); Rack.Clear(); RackReady = 0;
            Record = new float[12]; Caught = new int[12];
            BoatX = BerthX; BoatY = BerthY;
        }

        public bool HasSave() { return SavePath != null && File.Exists(SavePath); }

        static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        static float PF(string s) { return float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture); }
        static int PI(string s) { return int.Parse(s, CultureInfo.InvariantCulture); }

        static string Pack(List<Catch> list)
        {
            var parts = new List<string>();
            foreach (var c in list) parts.Add(c.Kind + ":" + F(c.Kg) + ":" + c.Value + ":" + (c.Smoked ? 1 : 0));
            return string.Join(";", parts.ToArray());
        }

        static List<Catch> Unpack(string s)
        {
            var list = new List<Catch>();
            foreach (var part in s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var v = part.Split(':');
                var c = new Catch { Kind = PI(v[0]), Kg = PF(v[1]), Value = PI(v[2]), Smoked = v[3] == "1" };
                if (c.Kind < 0 || c.Kind >= Data.Fish.Length) throw new FormatException();
                list.Add(c);
            }
            return list;
        }

        public void Save()
        {
            SaveTimer = 0;
            if (SavePath == null || !Playing) return;
            var sb = new StringBuilder();
            Action<string, string> put = (k, v) => sb.AppendLine(k + "=" + v);
            put("version", "1"); put("coins", Coins.ToString()); put("day", Day.ToString()); put("hour", F(Hour));
            put("rod", Rod.ToString()); put("line", Line.ToString()); put("baglevel", BagLevel.ToString()); put("favourite", Favourite.ToString());
            put("flags", (HasBoat ? "b" : "") + (HasSmokehouse ? "s" : "") + (HasSold ? "m" : "") + (CaughtInBay ? "y" : "") + (Lucky ? "l" : ""));
            put("bag", Pack(Bag)); put("rack", Pack(Rack)); put("rackready", F(RackReady));
            put("record", string.Join(";", Array.ConvertAll(Record, F)));
            put("caught", string.Join(";", Array.ConvertAll(Caught, n => n.ToString())));
            try
            {
                // Write to a second file first, so a crash can't leave half a save behind.
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
                string temp = SavePath + ".new";
                File.WriteAllText(temp, sb.ToString());
                if (File.Exists(SavePath)) File.Replace(temp, SavePath, SavePath + ".old"); else File.Move(temp, SavePath);
            }
            catch (IOException) { Say("Couldn't save the game"); }
            catch (UnauthorizedAccessException) { Say("Couldn't save the game"); }
        }

        public bool Load() { return TryLoad(SavePath) || TryLoad(SavePath + ".old"); }

        bool TryLoad(string path)
        {
            try
            {
                var d = new Dictionary<string, string>();
                foreach (var l in File.ReadAllLines(path)) { int i = l.IndexOf('='); if (i > 0) d[l.Substring(0, i)] = l.Substring(i + 1); }
                var bag = Unpack(d["bag"]); var rack = Unpack(d["rack"]);
                var record = Array.ConvertAll(d["record"].Split(';'), PF); var caught = Array.ConvertAll(d["caught"].Split(';'), PI);
                int coins = PI(d["coins"]), day = PI(d["day"]), rod = PI(d["rod"]), line = PI(d["line"]), bl = PI(d["baglevel"]), fav = PI(d["favourite"]);
                float hour = PF(d["hour"]), ready = PF(d["rackready"]); string flags = d["flags"];
                if (record.Length != 12 || caught.Length != 12 || Math.Min(rod, Math.Min(line, bl)) < 0 || Math.Max(rod, Math.Max(line, bl)) > 3 || fav < 0 || fav >= Data.FishCount) return false;
                Reset();
                Coins = coins; Day = day; Rod = rod; Line = line; BagLevel = bl; Favourite = fav;
                Hour = Clamp(hour, Data.WakeHour, Data.LatestHour - 0.1f); RackReady = ready;
                Bag = bag; Rack = rack; Record = record; Caught = caught;
                HasBoat = flags.Contains("b"); HasSmokehouse = flags.Contains("s"); HasSold = flags.Contains("m");
                CaughtInBay = flags.Contains("y"); Lucky = flags.Contains("l");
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
