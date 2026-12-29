// The town map (M): one big, clear picture instead of a small one that is always in the way.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public partial class Game
    {
        public bool MapOpen; public int MapPick; Pix townSmall;
        const int MapX = 19, MapY = 17, MapW2 = 442, MapH2 = 236, MapScale = 5, MapRow = 17;
        static TownPlace[] named; static TownPlace[] Named { get { return named ?? (named = Array.FindAll(Places, q => q.Name != "")); } }

        public void OpenMap() { MapOpen = true; MapPick = Math.Max(0, Array.FindIndex(Named, q => q.Id == (GuideTown ?? HomeDoor))); Sound("select"); }

        void UpdateMap(Controls c)
        {
            int n = Named.Length, pick = MapPick, mx = (int)c.MouseX, my = (int)c.MouseY; if (c.Up) pick--; if (c.Down) pick++; pick = (pick + n) % n;
            if (c.MouseMoved || c.Click) for (int i = 0; i < n; i++) if (mx >= MapX + 306 && mx < MapX + MapW2 - 6 && my >= MapY + 28 + i * MapRow && my < MapY + 28 + (i + 1) * MapRow || Dist(mx, my, MapX + 8 + Named[i].X / MapScale, MapY + 26 + Named[i].Y / MapScale) < 11) pick = i;
            if (pick != MapPick) { MapPick = pick; Sound("move"); }
            bool outside = c.Click && (mx < MapX || mx >= MapX + MapW2 || my < MapY || my >= MapY + MapH2); if (c.Map || c.Back || c.Use || c.Hit || c.Phone || outside) { MapOpen = false; Sound("select"); }
        }

        // The ground of the town, and the same made five times smaller by averaging. Made again only when a building changes.
        void MakeTown()
        {
            string key = Place + Company + Built(Growth.School); if (townKey == key) return; town = TownArt.Ground(HomeDoor == "tower" ? 1 : 0, Company, Built(Growth.School)); townKey = key; townSmall = new Pix(TownW / MapScale, TownH / MapScale);
            for (int y = 0; y < townSmall.H; y++) for (int x = 0; x < townSmall.W; x++)
                {
                    int r = 0, g = 0, b = 0; for (int j = 0; j < MapScale; j++) for (int i = 0; i < MapScale; i++) { int c = town.P[(y * MapScale + j) * TownW + x * MapScale + i]; r += c >> 16 & 255; g += c >> 8 & 255; b += c & 255; }
                    const int n = MapScale * MapScale; townSmall.P[y * townSmall.W + x] = Pix.C(r / n << 16 | g / n << 8 | b / n);
                }
        }

        void Pin(Pix p, float x, float y, int r, int color) { int a = MapX + 8 + (int)(x / MapScale), b = MapY + 28 + (int)(y / MapScale); p.Oval(a, b, r + 1, r + 1, Ink); p.Oval(a, b, r, r, color); }

        void DrawBigMap(Pix p)
        {
            MakeTown(); p.RectA(0, 0, ViewW, ViewH, Pix.C(0x0B0D20), 0.6f); Panel(p, MapX, MapY, MapW2, MapH2);
            p.Text("Town map", MapX + 9, MapY + 7, White, 2); p.TextR("M: close", MapX + MapW2 - 12, MapY + 12, Faded); int x = MapX + 8, y = MapY + 28; p.Frame(x - 1, y - 1, townSmall.W + 2, townSmall.H + 2, Ink); p.Blit(townSmall, x, y);
            for (int i = 0; i < Named.Length; i++) { var q = Named[i]; bool on = i == MapPick; Pin(p, q.X, q.Y - 8, on ? 4 : 3, q.Id == HomeDoor ? Mint : PlaceOpen(q) ? Sky : Faded); if (on) { int r = 7 + (int)(Clock * 3) % 2, a = x + q.X / MapScale, b = y + (q.Y - 8) / MapScale; p.Frame(a - r, b - r, r * 2 + 1, r * 2 + 1, White); } }
            if (Has(Growth.Nose)) { var s = IdeaSpots(); for (int i = 0; i < s.Count; i++) if (!Found.Contains(i)) Pin(p, s[i].X, s[i].Y, 1, Gold); }
            string goal = GuideTown; if (goal != null) { var q = Array.Find(Places, o => o.Id == goal); int gx = x + q.X / MapScale, gy = y + (q.Y - 8) / MapScale - 6 + (int)(Math.Sin(Clock * 5) * 1.5); Arrow(p, gx, gy, 0, 1); } // the next goal
            foreach (var a in Asks) { var w = Walkers.Find(q => q.Id == 20 + a.Who); if (w != null) Pin(p, w.X, w.Y, 2, HotPink); }
            var home = Array.Find(Places, q => q.Id == HomeDoor); if (Clock * 2 % 1 < 0.75f) { if (InShop) home = Array.Find(Places, q => q.Id == Inside.Id); bool walking = Out && !InShop; Pin(p, walking ? PX : home.X, walking ? PY : home.Y, 3, Red); }

            int lx = MapX + 306, ly = MapY + 28;
            for (int i = 0; i < Named.Length; i++) { var q = Named[i]; int ry = ly + i * MapRow; if (i == MapPick) Glow(p, lx, ry, MapW2 - 314, MapRow - 1); p.Oval(lx + 8, ry + 7, 3, 3, Ink); p.Oval(lx + 8, ry + 7, 2, 2, q.Id == HomeDoor ? Mint : PlaceOpen(q) ? Sky : Faded); p.Text(q.Id == "tower" && HomeDoor == "tower" ? "Your office" : q.Name, lx + 17, ry + 4, i == MapPick ? White : PlaceOpen(q) ? TextLight : Faded); }
            var at = Named[MapPick]; int by = ly + Named.Length * MapRow + 6; bool shop = at.Id != "garage" && at.Id != "tower", open = shop && ShopOpen(at.Id); if (!PlaceOpen(at)) p.Text(char.ToUpper(NeedOf(at)[0]) + NeedOf(at).Substring(1) + " first", lx + 17, by, Gold); else if (shop) p.Text(open ? "Open now" : "Closed now", lx + 17, by, open ? Mint : Gold); else p.Text(at.Id == HomeDoor ? "Home" : at.Id == "tower" ? "Free floor to rent" : "Your old garage", lx + 17, by, Faded);
            by += 19; p.Rect(lx, by - 6, MapW2 - 314, 1, GlassEdge); Action<int, string> legend = (c, t) => { p.Oval(lx + 8, by + 4, 3, 3, Ink); p.Oval(lx + 8, by + 4, 2, 2, c); p.Text(t, lx + 17, by, Faded); by += 13; };
            legend(Red, "You"); if (goal != null) { Arrow(p, lx + 8, by + 8, 0, 1); p.Text("Next goal", lx + 17, by, Faded); by += 13; } if (Asks.Count > 0) legend(HotPink, "Wants an app"); legend(Gold, "Ideas today: " + (IdeaDay == Day ? Found.Count : 0) + "/" + IdeasADay);
        }
    }
}
