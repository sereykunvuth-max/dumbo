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
            Out = false; Inside = null; Place = place; MapW = place == 0 ? 576 : 704;
            Floor = place == 0 ? new Rectangle(130, 104, 316, 126) : new Rectangle(42, 116, 620, 132);
            var bed = Spot("bed"); PX = bed.X; PY = bed.Y; Face = 1;
            foreach (var s in Team) { s.Here = s.AtDesk = false; s.Path.Clear(); }
            Bugs.Clear(); Place = place; UpdateSolids(); SnapCamera();
        }

        // Desk -1 is yours.
        public PointF DeskOf(int i) { return Place == 0 ? new PointF(152 + 70 * (i + 1), 98) : new PointF(72 + 76 * (i + 1), 110); }
        public PointF SeatOf(Staff s) { var d = DeskOf(Team.IndexOf(s)); return new PointF(d.X + 24, d.Y + 38); }

        public PointF Spot(string name)
        {
            bool g = Place == 0;
            switch (name)
            {
                case "bed": return g ? new PointF(170, 211) : new PointF(104, 224);
                case "couch": return g ? new PointF(144, 178) : new PointF(78, 190);      // top left corner
                case "coffee": return g ? new PointF(370, 118) : new PointF(476, 130);
                case "server": return g ? new PointF(400, 118) : new PointF(508, 130);
                case "plant": return g ? new PointF(432, 122) : new PointF(644, 138);
                case "zapper": return g ? new PointF(414, 190) : new PointF(470, 200);
                case "door": return g ? new PointF(296, 272) : new PointF(360, 278);
                case "table": return new PointF(186, 192);
                case "arcade": return new PointF(560, 132);
                case "cooler": return new PointF(596, 130);
            }
            return new PointF(0, 0);
        }

        // Call this whenever something new appears in the room.
        public void UpdateSolids()
        {
            solids.Clear();
            Action<float, float, float, float> add = (x, y, w, h) => solids.Add(new Rectangle((int)x, (int)y, (int)w, (int)h));
            Action<string, float, float> stand = (name, w, h) => { var p = Spot(name); add(p.X - w / 2, p.Y - h, w, h + 1); };
            int desks = 1 + Own("desk");
            for (int i = 0; i < Math.Min(desks, 1 + Data.DeskSpace[Place]); i++) { var d = DeskOf(i - 1); add(d.X, d.Y, 48, 22); }
            var c = Spot("couch"); add(c.X, c.Y + 8, 52, 16);
            if (Own("coffee") > 0) stand("coffee", 22, 14);
            if (Own("server") > 0) stand("server", 20, 12);
            if (Own("plant") > 0) stand("plant", 14, 8);
            if (Own("zapper") > 0) stand("zapper", 10, 6);
            if (Place == 0) { add(424, 200, 22, 28); add(130, 104, 14, 26); }
            else { stand("arcade", 22, 16); stand("cooler", 14, 10); var t = Spot("table"); add(t.X, t.Y + 4, 84, 20); }
        }

        // r: how wide the walker is. Bugs (4) always stay indoors.
        public bool Walkable(float x, float y, float r)
        {
            bool inside = x > Floor.Left + r && x < Floor.Right - r && y > Floor.Top + 6 && y < Floor.Bottom - 2, ok = inside;
            if (!inside && r != 4)
            {
                bool g = Place == 0;
                float l = g ? 258 : 342, rr = g ? 334 : 378;
                if (x > l + r && x < rr - r && y >= Floor.Bottom - 4 && y < 266) ok = true;                       // the way out, no gap before the street
                if (y > (g ? 250 : 264) && y < 284 && x > 12 && x < MapW - 12) ok = !g || !(x < 100 && x > 64 && y < 262); // outside
            }
            if (!ok) return false;
            foreach (var s in solids) if (x > s.Left - r && x < s.Right + r && y > s.Top - 1 && y < s.Bottom + 3) return false;
            return true;
        }

        List<PointF> PathTo(Staff s, PointF to)
        {
            var door = Spot("door"); float hall = Place == 0 ? 163 : 172, inside = Place == 0 ? 214 : 236;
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
            var a = Spot("arcade"); if (Place == 1 && Math.Abs(PX - a.X) < 18 && PY > a.Y && PY < a.Y + 24) return "arcade";
            return null;
        }

        public string Prompt()
        {
            if (Out) return TownPrompt();
            bool first = Day == 0 && Project == null && Launches == 0; string near = Nearby();
            switch (first && near == "bed" ? null : near)
            {
                case "computer": return "E: use the computer";
                case "staff": return "E: talk to " + NearStaff().Info.Name;
                case "bed": return "E: go to sleep";
                case "coffee": return TotalHours - CoffeeAt >= Data.CoffeeHours ? "E: drink coffee" : "The coffee is still brewing";
                case "arcade": return "E: play the arcade machine";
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
                case "arcade":
                    if (Focus > 90) { SayMe("New high score!"); Sound("done"); break; }
                    if (Hour > 22) { SayMe("It's too late for that."); break; }
                    PassTime(1, true); Hour += 1; PayHour(); AddFocus(12); SayMe("That was fun. +12 focus"); Sound("done"); break;
            }
        }
        public Staff TalkTo; public float TalkTime;
    }
}
