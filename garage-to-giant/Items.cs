// Things for your home: what you can buy, your bag, and putting them where you like. A new item is one entry in Things.All and a drawing.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class Thing
    {
        public string Id, Name, Info; public int Cost, W, H; // W and H: the floor it takes up
        public bool Flat;                                    // you can walk over it
        public bool Gear;                                    // from Data.Shop or part of the home: has its own place, can be moved, never goes in the bag
        public float Earn, Rest;                             // while it stands in your home: 0.02 is 2% more income, or 2% faster breaks. Only the first of each kind counts
        public float Light; public Action<Pix, int, int, float> Draw; // x: middle, y: bottom, clock
    }

    public class Placed { public string Id; public int X, Y; public Thing Info { get { return Things.Find(Id); } } }

    public static class Things
    {
        static int C(int rgb) { return Pix.C(rgb); }
        public const int Step = 8; public const float MostBonus = 0.25f; // everything together never gives more than this

        public static Thing[] All = {
            new Thing { Id = "lamp", Name = "Floor lamp", Info = "Warm light in the evening.", Cost = 180, W = 10, H = 6, Light = 60, Draw = Lamp },
            new Thing { Id = "rug", Name = "Neon rug", Info = "You can walk over it. Looks best at night.", Cost = 240, W = 64, H = 32, Flat = true, Draw = Rug },
            new Thing { Id = "beanbag", Name = "Beanbag", Info = "Easy to get into. Hard to get out of.", Cost = 150, W = 22, H = 10, Draw = Beanbag },
            new Thing { Id = "shelf", Name = "Low shelf", Info = "For the books you will read one day.", Cost = 320, W = 34, H = 10, Draw = Shelf },
            new Thing { Id = "cactus", Name = "Cactus", Info = "The only teammate that never asks for anything.", Cost = 60, W = 12, H = 8, Draw = Cactus },
            new Thing { Id = "robot", Name = "Robot model", Info = "It waves. Nobody has found the switch.", Cost = 900, W = 16, H = 8, Draw = Robot },
            new Thing { Id = "coffee", Name = "Coffee machine", W = 22, H = 14, Gear = true }, new Thing { Id = "server", Name = "Server", W = 20, H = 12, Gear = true }, new Thing { Id = "plant", Name = "Big plant", W = 14, H = 8, Gear = true },
            new Thing { Id = "zapper", Name = "Bug zapper", W = 10, H = 6, Gear = true }, new Thing { Id = "arcade", Name = "Arcade machine", W = 22, H = 16, Gear = true }, new Thing { Id = "cooler", Name = "Water cooler", W = 14, H = 10, Gear = true } };

        public static Thing Find(string id) { return Array.Find(All, t => t.Id == id); }
        public static string[] Ids { get { return Array.ConvertAll(All, t => t.Id); } }

        static void Lamp(Pix p, int x, int y, float clock) { p.OvalA(x, y - 1, 7, 2, Art.Line, 0.3f); p.Rect(x - 4, y - 3, 9, 3, Art.Line); p.Rect(x - 1, y - 34, 3, 32, Art.Line); p.Rect(x, y - 34, 1, 31, C(0x8E8AA6)); p.Soft(x - 7, y - 44, 15, 12, C(0xFFE8A8), Art.Line); p.Rect(x - 5, y - 35, 11, 1, C(0xFFCB47)); }
        static void Rug(Pix p, int x, int y, float clock) { RoomArt.Mat(p, x - 32, y - 32, 64, 32, C(0x3A2F6A)); for (int i = 0; i < 5; i++) p.Rect(x - 22 + i * 10, y - 18 + i % 2 * 4, 5, 2, i % 2 == 0 ? C(0x5CE1E6) : C(0xFF7AB8)); }
        static void Beanbag(Pix p, int x, int y, float clock) { p.OvalA(x + 1, y - 1, 12, 3, Art.Line, 0.3f); p.Oval(x, y - 7, 12, 8, Art.Line); p.Oval(x, y - 7, 11, 7, C(0xF0605A)); p.Oval(x - 1, y - 13, 7, 5, Art.Line); p.Oval(x - 1, y - 13, 6, 4, C(0xF0605A)); p.Oval(x - 1, y - 9, 6, 3, C(0xC9444A)); p.Rect(x - 4, y - 16, 4, 1, C(0xFFA79A)); }
        static void Shelf(Pix p, int x, int y, float clock) { p.RectA(x - 16, y - 1, 35, 3, Art.Line, 0.28f); p.Soft(x - 17, y - 22, 34, 23, C(0xF1F2FF), Art.Line); int[] cs = { 0xF0605A, 0x5CE1E6, 0xFFCB47, 0x7BE08A, 0xA682F0 }; for (int k = 0; k < 2; k++) { p.Rect(x - 14, y - 19 + k * 10, 28, 8, C(0x343A63)); for (int i = 0; i < 6; i++) { int h = 5 + (i * 7 + k * 3) % 3; p.Rect(x - 13 + i * 4, y - 11 + k * 10 - h, 3, h, C(cs[(i + k * 2) % 5])); } } }
        static void Cactus(Pix p, int x, int y, float clock) { p.OvalA(x, y - 1, 7, 2, Art.Line, 0.3f); p.Soft(x - 4, y - 24, 9, 18, C(0x3FA36B), Art.Line); p.Soft(x - 9, y - 19, 6, 8, C(0x3FA36B), Art.Line); p.Soft(x + 4, y - 16, 6, 7, C(0x3FA36B), Art.Line); for (int i = 0; i < 4; i++) p.Dot(x - 1 + i % 2 * 3, y - 21 + i * 3, C(0xE9FFD8)); p.Rect(x - 1, y - 26, 3, 3, C(0xFF7AB8)); p.Soft(x - 6, y - 8, 13, 9, C(0x5F7FA8), Art.Line); }
        static void Robot(Pix p, int x, int y, float clock)
        {
            int up = (int)(clock * 3) % 6 < 3 ? 0 : 4; p.OvalA(x, y - 1, 9, 2, Art.Line, 0.3f); p.Rect(x - 5, y - 5, 4, 5, Art.Line); p.Rect(x + 2, y - 5, 4, 5, Art.Line); p.Soft(x - 7, y - 18, 15, 14, C(0xD0D4E9), Art.Line); p.Rect(x - 3, y - 14, 7, 4, C(0x5CE1E6));
            p.Soft(x - 6, y - 29, 13, 11, C(0xF1F2FF), Art.Line); p.Rect(x - 4, y - 26, 9, 5, C(0x231F3F)); p.Rect(x - 2, y - 25, 2, 2, C(0x7BE08A)); p.Rect(x + 2, y - 25, 2, 2, C(0x7BE08A)); p.Rect(x, y - 32, 1, 3, Art.Line); p.Dot(x, y - 33, C(0xF0605A)); p.Rect(x - 10, y - 16, 3, 8, Art.Line); p.Rect(x + 8, y - 16 - up, 3, 8, Art.Line);
        }
    }

    public partial class Game
    {
        public bool Placing; public string Holding = ""; public float HandX, HandY; Placed lifted; // Holding "": an empty hand that can pick things up
        public List<Placed> Room { get { return Firm.Room; } }
        int BagAt(string id) { return Array.FindIndex(Things.All, t => t.Id == id); }
        public int InBag(string id) { return Firm.Bag[BagAt(id)]; }

        float Bonus(Func<Thing, float> of) { float sum = 0; foreach (var t in Things.All) if (Room.Exists(q => q.Id == t.Id)) sum += of(t); return Math.Min(Things.MostBonus, sum); }
        public float EarnBonus { get { return 1 + Bonus(t => t.Earn); } }
        public float RestBonus { get { return 1 + Bonus(t => t.Rest); } }

        // Before a move: everything into the bag, and gear back to where the new home has a place for it
        void PackUp() { foreach (var q in Room) if (!q.Info.Gear) Firm.Bag[BagAt(q.Id)]++; Room.Clear(); }
        // After loading: what no longer fits goes in the bag, for example when a room has changed
        void CheckRoom() { foreach (var q in new List<Placed>(Room)) { Room.Remove(q); UpdateSolids(); if (CanPut(q.Id, q.X, q.Y)) Room.Add(q); else if (!q.Info.Gear) Firm.Bag[BagAt(q.Id)]++; } UpdateSolids(); }

        bool HasGear(string id) { return Home.Has(id) && (id == "arcade" || id == "cooler" || Own(id) > 0); }

        void DecorateMenu(Menu m)
        {
            m.Title = "Decorate"; m.From = "computer"; m.Text = "Make it yours. Time stands still while you do.";
            Add("Move things", "", "Pick up anything that isn't nailed down, and put it somewhere else.", true, () => StartPlacing(""));
            foreach (var one in Things.All) { var t = one; if (t.Gear) continue; int have = InBag(t.Id); Add(t.Name, have > 0 ? have + " in your bag" : Money(t.Cost), t.Info, have > 0 || Cash >= t.Cost, () => { if (InBag(t.Id) == 0) { Cash -= t.Cost; Firm.Bag[BagAt(t.Id)]++; Sound("buy"); Save(); } StartPlacing(t.Id); }); }
            AddBack("computer");
        }

        void StartPlacing(string id) { Close(); Placing = true; Holding = id; lifted = null; HandX = Home.Floor.X + Home.Floor.Width / 2; HandY = Home.Floor.Bottom - 24; if (id == "") { HandX = PX; HandY = PY; } }

        static int Snap(float v) { return (int)Math.Round(v / Things.Step) * Things.Step; }
        public int PutX { get { return Snap(HandX); } } public int PutY { get { return Snap(HandY); } }

        static Rectangle Taken(Thing t, float x, float y) { return new Rectangle((int)x - t.W / 2, (int)y - t.H, t.W, t.H + 1); }

        // Room for it? Keeps clear of furniture, of every desk you could still buy, and of the way your team walks.
        public bool CanPut(string id, int x, int y)
        {
            var t = Things.Find(id); var r = Taken(t, x, y); var f = Home.Floor; if (r.Left < f.Left + 2 || r.Right > f.Right - 2 || r.Top < f.Top || r.Bottom > f.Bottom - 3) return false;
            if (t.Flat) return true; r.Inflate(2, 2); foreach (var s in solids) if (s.IntersectsWith(r)) return false;
            foreach (var g in Things.All) if (g.Gear && g.Id != id && Home.Has(g.Id) && !Room.Exists(q => q.Id == g.Id) && Taken(g, Home.Spots[g.Id].X, Home.Spots[g.Id].Y).IntersectsWith(r)) return false; // kept free for when you buy it
            if (r.Bottom > Home.Hall - 6 && r.Top < Home.Hall + 6) return false; var door = Home.Spots["door"]; if (r.Bottom > Home.Hall && r.Right > door.X - 16 && r.Left < door.X + 16) return false;
            return !(r.Top < Home.Hall && r.Right > Home.FirstDesk.X - 8 && r.Left < Home.FirstDesk.X + Home.DeskStep * Home.Desks + 56);
        }

        // Counts the spots a bug could sit in and you couldn't get to
        int CutOff()
        {
            const int s = 6; var f = Home.Floor; int w = f.Width / s, h = f.Height / s; var seen = new bool[w, h]; var todo = new Queue<Point>(); Func<int, int, PointF> at = (i, j) => new PointF(f.X + i * s + 3, f.Y + j * s + 3);
            var start = new Point(Math.Min(w - 1, (int)(Home.Spots["door"].X - f.X) / s), (int)(Home.Inside - f.Y) / s); seen[start.X, start.Y] = true; todo.Enqueue(start);
            while (todo.Count > 0) { var c = todo.Dequeue(); foreach (var d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) }) { int i = c.X + d.X, j = c.Y + d.Y; if (i < 0 || j < 0 || i >= w || j >= h || seen[i, j]) continue; var q = at(i, j); if (!Walkable(q.X, q.Y, 6)) continue; seen[i, j] = true; todo.Enqueue(new Point(i, j)); } }
            int lost = 0; for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) { var q = at(i, j); if (seen[i, j] || !Walkable(q.X, q.Y, 4)) continue; bool near = false; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (i + a >= 0 && j + b >= 0 && i + a < w && j + b < h && seen[i + a, j + b]) near = true; if (!near) lost++; }
            return lost;
        }

        // Puts it down, unless that would block the way
        public bool Put(string id, int x, int y)
        {
            if (!CanPut(id, x, y)) return false; int before = CutOff(); var q = new Placed { Id = id, X = x, Y = y }; string held = Holding; Holding = ""; Room.Add(q); // no longer in your hand, so it counts as solid
            UpdateSolids();
            bool blocks; float px = PX, py = PY; blocks = CutOff() > before || !Reaches("computer") || !Reaches("bed") || Own("coffee") > 0 && !Reaches("coffee") || Home.Has("arcade") && !Reaches("arcade") || Home.Has("cooler") && !Reaches("cooler"); PX = px; PY = py;
            if (blocks) { Room.Remove(q); Holding = held; UpdateSolids(); return false; }
            if (!q.Info.Gear) Firm.Bag[BagAt(id)]--; FreePlayer(); return true;
        }
        bool Reaches(string what) { var f = Home.Floor; for (PX = f.Left + 8; PX < f.Right; PX += 8) for (PY = f.Top + 10; PY < f.Bottom; PY += 6) if (Walkable(PX, PY, 6) && Nearby() == what) return true; return false; }

        // What an empty hand would pick up
        Placed Under()
        {
            Placed best = null; float least = 20; Action<string, float, float> look = (id, x, y) => { float d = Dist(HandX, HandY, x, y - 6); if (d < least) { least = d; best = new Placed { Id = id, X = (int)x, Y = (int)y }; } };
            foreach (var q in Room) look(q.Id, q.X, q.Y); foreach (var g in Things.All) if (g.Gear && HasGear(g.Id) && !Room.Exists(q => q.Id == g.Id)) look(g.Id, Home.Spots[g.Id].X, Home.Spots[g.Id].Y); return best;
        }

        void UpdatePlacing(float dt, Controls c)
        {
            HandX = Clamp(HandX + c.X * 110 * dt, Home.Floor.Left, Home.Floor.Right); HandY = Clamp(HandY + c.Y * 110 * dt, Home.Floor.Top, Home.Floor.Bottom); if (c.MouseMoved || c.Click) { HandX = Clamp(c.MouseX + CamX, Home.Floor.Left, Home.Floor.Right); HandY = Clamp(c.MouseY + CamY, Home.Floor.Top, Home.Floor.Bottom); }
            else MoveCamera(dt); // the mouse would chase a moving room
            bool act = c.Use || c.Hit || c.Click;
            if (Holding == "")
            {
                if (c.Back) { Placing = false; Save(); SnapCamera(); return; }
                var q = act ? Under() : null; if (q == null) { if (act) Sound("no"); return; }
                int had = Room.FindIndex(o => o.Id == q.Id && o.X == q.X && o.Y == q.Y); lifted = had >= 0 ? Room[had] : null; if (had >= 0) { Room.RemoveAt(had); if (!q.Info.Gear) Firm.Bag[BagAt(q.Id)]++; }
                Holding = q.Id; HandX = q.X; HandY = q.Y; UpdateSolids(); Sound("select"); return;
            }
            var t = Things.Find(Holding);
            if (c.Phone && !t.Gear) { Holding = ""; lifted = null; Sound("select"); return; } // it is in the bag already
            if (c.Back) { if (lifted != null) { Room.Add(lifted); if (!t.Gear) Firm.Bag[BagAt(Holding)]--; } Holding = ""; lifted = null; UpdateSolids(); FreePlayer(); Sound("move"); return; }
            if (!act) return; if (!Put(Holding, PutX, PutY)) { Sound("no"); Say(CanPut(Holding, PutX, PutY) ? "That would block the way" : "It doesn't fit there", PutX, PutY - 30, Red); return; }
            Sound("done"); lifted = null; Holding = ""; Save();
        }

        string PlacingPrompt { get { if (Holding == "") { var q = Under(); return q == null ? "Point at something to move it. Esc: done" : "E: pick up the " + q.Info.Name.ToLower(); } return "E: put it here" + (Things.Find(Holding).Gear ? "" : "    Q: in the bag") + "    Esc: back"; } }

        void DrawThing(Pix p, string id, int x, int y)
        {
            switch (id)
            {
                case "coffee": Art.Coffee(p, x, y, TotalHours - CoffeeAt >= Data.CoffeeHours, Clock); break; case "server": Art.Server(p, x, y, Clock); break; case "plant": Art.Plant(p, x, y); break;
                case "zapper": Art.Zapper(p, x, y, Clock, ZapFlash > 0); break; case "arcade": Art.Arcade(p, x, y, Clock); break; case "cooler": Art.Cooler(p, x, y, Clock); break; default: Things.Find(id).Draw(p, x, y, Clock); break;
            }
        }

        void DrawPlacing(Pix p)
        {
            if (Holding == "") { var q = Under(); if (q != null) { var r = Taken(q.Info, q.X, q.Y); p.Frame(r.X - 3, r.Y - 3, r.Width + 6, r.Height + 6, Cyan); } int a = (int)HandX, b = (int)HandY; p.Rect(a - 6, b - 1, 13, 3, Ink); p.Rect(a - 1, b - 6, 3, 13, Ink); p.Rect(a - 5, b, 11, 1, White); p.Rect(a, b - 5, 1, 11, White); return; }
            var t = Things.Find(Holding); var k = Taken(t, PutX, PutY); bool ok = CanPut(Holding, PutX, PutY); p.RectA(k.X - 2, k.Y - 2, k.Width + 4, k.Height + 4, ok ? Mint : Red, 0.45f); DrawThing(p, Holding, PutX, PutY); p.Frame(k.X - 3, k.Y - 3, k.Width + 6, k.Height + 6, ok ? Mint : Red);
        }
    }
}
