// The two places you work in: what's where, where you can walk, and what E does there.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public partial class Game
    {
        public static readonly int Gold = Pix.C(0xFFCB47), Mint = Pix.C(0x7BE08A), Red = Pix.C(0xF0605A), Sky = Pix.C(0x6CC7F2), Pink = Pix.C(0xF79AC0), White = Pix.C(0xFFFBEA), Violet = Pix.C(0xA682F0), Ink = Pix.C(0x231F3F);

        public int MapW, MapH = 320;
        public Rectangle Floor;                 // inside
        readonly List<Rectangle> solids = new List<Rectangle>();

        void SetPlace(int place)
        {
            Out = false; Inside = null; Place = place; Placing = false; MapW = Home.MapW; Floor = Home.Floor;
            var bed = Spot("bed"); PX = bed.X; PY = bed.Y; Face = 1;
            foreach (var s in Team) { s.Here = s.AtDesk = false; s.Path.Clear(); }
            Bugs.Clear(); Place = place; UpdateSolids(); SnapCamera();
        }

        // Desk -1 is yours.
        public PointF DeskOf(int i) { return new PointF(Home.FirstDesk.X + Home.DeskStep * (i + 1), Home.FirstDesk.Y); }
        public PointF SeatOf(Staff s) { var d = DeskOf(Team.IndexOf(s)); return new PointF(d.X + 24, d.Y + 38); }

        // Where something stands: where you put it, or its usual place in this home
        public PointF Spot(string name)
        {
            var put = Room.Find(q => q.Id == name); if (put != null) return new PointF(put.X, put.Y); PointF at; return Home.Spots.TryGetValue(name, out at) ? at : new PointF(0, 0);
        }

        // Call this whenever something new appears in the room.
        public void UpdateSolids()
        {
            solids.Clear();
            Action<float, float, float, float> add = (x, y, w, h) => solids.Add(new Rectangle((int)x, (int)y, (int)w, (int)h));
            Action<string, float, float> stand = (name, w, h) => { var p = Spot(name); add(p.X - w / 2, p.Y - h, w, h + 1); };
            int desks = 1 + Own("desk");
            for (int i = 0; i < Math.Min(desks, 1 + Home.Desks); i++) { var d = DeskOf(i - 1); add(d.X, d.Y, 48, 22); }
            var c = Spot("couch"); add(c.X, c.Y + 8, 52, 16);
            foreach (var g in Things.All) if (g.Gear && HasGear(g.Id) && !(Placing && Holding == g.Id)) stand(g.Id, g.W, g.H);
            foreach (var q in Room) if (!q.Info.Gear && !q.Info.Flat) add(q.X - q.Info.W / 2, q.Y - q.Info.H, q.Info.W, q.Info.H + 1);
            solids.AddRange(Home.Walls); if (Home.Has("table")) { var t = Spot("table"); add(t.X, t.Y + 4, 84, 20); }
        }

        // r: how wide the walker is. Bugs (4) always stay indoors.
        public bool Walkable(float x, float y, float r)
        {
            bool inside = x > Floor.Left + r && x < Floor.Right - r && y > Floor.Top + 6 && y < Floor.Bottom - 2, ok = inside;
            if (!inside && r != 4)
            {
                float l = Home.DoorLeft, rr = Home.DoorRight; var no = Home.StreetBlock;
                if (x > l + r && x < rr - r && y >= Floor.Bottom - 4 && y < 266) ok = true;                       // the way out, no gap before the street
                if (y > Home.StreetTop && y < 284 && x > 12 && x < MapW - 12) ok = !(x < no.Right && x > no.Left && y < no.Bottom); // outside
            }
            if (!ok) return false;
            foreach (var s in solids) if (x > s.Left - r && x < s.Right + r && y > s.Top - 1 && y < s.Bottom + 3) return false;
            return true;
        }

        List<PointF> PathTo(Staff s, PointF to)
        {
            var door = Spot("door"); float hall = Home.Hall, inside = Home.Inside;
            var path = new List<PointF>();
            if (to == door) { path.Add(new PointF(s.X, hall)); path.Add(new PointF(door.X, hall)); path.Add(new PointF(door.X, inside)); path.Add(door); }
            else { path.Add(new PointF(door.X, inside)); path.Add(new PointF(door.X, hall)); path.Add(new PointF(to.X, hall)); path.Add(to); }
            return path;
        }

        public Staff NearStaff()
        {
            Staff best = null;
            foreach (var s in Team) if (s.Here && Dist(PX, PY, s.X, s.Y) < 24 && (best == null || Dist(PX, PY, s.X, s.Y) < Dist(PX, PY, best.X, best.Y))) best = s;
            return best;
        }

        public string Nearby()
        {
            var d = DeskOf(-1);
            if (PX > d.X - 6 && PX < d.X + 54 && PY > d.Y + 10 && PY < d.Y + 48) return "computer";
            if (NearStaff() != null) return "staff";
            var b = Spot("bed"); if (Dist(PX, PY, b.X, b.Y) < 26) return "bed";
            var c = Spot("coffee"); if (Own("coffee") > 0 && Math.Abs(PX - c.X) < 18 && PY > c.Y && PY < c.Y + 24) return "coffee";
            var a = Spot("arcade"); if (Home.Has("arcade") && Math.Abs(PX - a.X) < 18 && PY > a.Y && PY < a.Y + 24) return "arcade";
            var w = Spot("cooler"); if (Home.Has("cooler") && Math.Abs(PX - w.X) < 14 && PY > w.Y && PY < w.Y + 24) return "cooler";
            return null;
        }

        public string Prompt()
        {
            if (Placing) return PlacingPrompt; if (Out) return TownPrompt();
            bool first = Day == 0 && Project == null && Launches == 0; string near = Nearby();
            switch (first && near == "bed" ? null : near)
            {
                case "computer": return "E: use the computer";
                case "staff": return "E: talk to " + NearStaff().Info.Name;
                case "bed": return "E: go to sleep";
                case "coffee": return TotalHours - CoffeeAt >= Data.CoffeeHours ? "E: drink coffee" : "The coffee is still brewing";
                case "arcade": return "E: play the arcade machine";
                case "cooler": return TotalHours - CoolerAt >= 2 ? "E: drink some water" : "You just had some water";
            }
            if (first) return "Move with WASD. Your computer is at the top.";
            if (Bugs.Count > 0) return "Walk into bugs to squash them";
            if (Day < 3 && Launches > 0) return "Walk out of the door to see the town";
            return "";
        }

        void UseNearby()
        {
            switch (Nearby())
            {
                case "computer": Sound("select"); Open("computer"); break;
                case "bed": Sound("select"); Open("bed"); break;
                case "staff":
                    var s = NearStaff(); s.Line = (s.Line + 1) % s.Info.Lines.Length; TalkTo = s; TalkTime = TalkFor; Sound("talk");
                    if (!s.Cheered) { s.Cheered = true; Say("Cheered up! Works faster today", s.X, s.Y - 52, Mint); }
                    break;
                case "coffee":
                    if (TotalHours - CoffeeAt < Data.CoffeeHours) { Sound("no"); break; }
                    CoffeeAt = TotalHours; AddFocus(Data.CoffeeFocus); SayMe("Mmm. +" + Data.CoffeeFocus + " focus"); Sound("drink"); break;
                case "cooler":
                    if (TotalHours - CoolerAt < 2) { Sound("no"); break; }
                    CoolerAt = TotalHours; Rest(4); SayMe("Fresh and cold. +4 focus"); Sound("drink"); break;
                case "arcade":
                    if (Focus > 90) { SayMe("New high score!"); Sound("done"); break; }
                    if (Hour > 22) { SayMe("It's too late for that."); break; }
                    PassTime(1, true); Hour += 1; PayHour(); AddFocus(12); SayMe("That was fun. +12 focus"); Sound("done"); break;
            }
        }
        public Staff TalkTo; public float TalkTime;
    }
}
