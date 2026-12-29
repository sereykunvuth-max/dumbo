// The places in town you can walk into: going in and out, walking around, the person behind the counter, guests, and drawing it all.
// Each room has its own file that fills in a Room (Volt.cs, Cafe.cs, Hall.cs, Bank.cs). While you are in one, Out stays true and Inside is that room.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class Display { public string Id; public int X, Y, W, H; } // something to walk up to. X: middle, Y: bottom. W and H: the floor it takes up, 0 high for something on the wall

    public class Room
    {
        public string Id;                               // the same as its TownPlace
        public Rectangle Floor, Counter; public int DoorX = 240; public float KeeperY = 125; // the room is one screen, 480 x 270
        public Display[] Displays;

        public string Keeper, Job, Hello, About; public string[] Lines; public Look Look; public int Person; // Person: a number nobody else has, 40 and up. About: shown under "Chat with"
        public string[] Menus;                          // their face shows next to these. The first one opens at the counter

        public Func<Pix> Paint;                         // everything that never changes, drawn once
        public Action<Pix> Behind;                      // moving things on the back wall
        public Action<Pix> DrawCounter; public Action<Pix, Display, bool> DrawDisplay; // bool: you stand next to it
        public Action<Pix, Action<float, Action>> More; // anything else, sorted by its bottom edge
        public Func<string> CounterPrompt; public Func<Display, string> Prompt; public Action<Display> Use; // Prompt "" means there is nothing to do there
        public Action<List<Walker>> Guests;             // who is here when you come in
        public Pix Picture;
    }

    public static class RoomArt
    {
        static int C(int rgb) { return Pix.C(rgb); }

        // The wall between you and the street, with the door in it. Draw it last. The floor ends at y 234.
        public static void FrontWall(Pix p, int doorX, int top, int wall, int groove, int frame)
        {
            foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? 0 : doorX + 22, w = s == 0 ? doorX - 22 : p.W - x; p.Rect(x, 232, w, 38, Art.Line); p.Rect(x, 233, w, 5, top); p.Rect(x, 239, w, 31, wall); for (int y = 246; y < 270; y += 8) p.Rect(x, y, w, 1, groove); }
            p.Rect(doorX - 22, 234, 44, 36, C(0x9FA5C6)); p.Rect(doorX - 22, 234, 44, 1, C(0xD0D4E9)); p.RectA(doorX - 22, 252, 44, 18, C(0xFFF0B0), 0.35f);
            foreach (int x in new[] { doorX - 26, doorX + 20 }) { p.Rect(x, 222, 6, 48, Art.Line); p.Rect(x + 1, 223, 4, 47, frame); p.Rect(x + 1, 223, 1, 47, Pix.Light(frame, 0.5f)); }
        }
        public static void Mat(Pix p, int x, int y, int w, int h, int c) { p.Soft(x, y, w, h, c, Art.Line); for (int i = 2; i < w - 2; i++) { int n = Pix.Mix(C(0x5CE1E6), C(0xE26BFF), i / (float)w); p.Dot(x + i, y + 2, n); p.Dot(x + i, y + h - 3, n); } p.Rect(x + 2, y + 2, 1, h - 4, C(0x5CE1E6)); p.Rect(x + w - 3, y + 2, 1, h - 4, C(0xE26BFF)); }
        public static void Led(Pix p, int x, int y, int w) { for (int i = 0; i < w; i++) { int led = Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 - 0.5 * Math.Cos(i * 0.0145))); p.Dot(x + i, y, led); p.Dot(x + i, y + 1, led); p.DotA(x + i, y + 2, led, 0.5f); p.DotA(x + i, y + 3, led, 0.25f); } }
    }

    public partial class Game
    {
        public Room Inside; public bool InShop { get { return Inside != null; } }
        public List<Walker> Guests = new List<Walker>(); public float KeeperX; float keeperWalk; int keeperFace = 1, keeperLine; Room[] rooms;
        public Room[] Rooms { get { return rooms ?? (rooms = new[] { VoltRoom(), CafeRoom(), HallRoom(), BankRoom() }); } }

        void EnterRoom(string id)
        {
            Inside = Array.Find(Rooms, r => r.Id == id); PX = Inside.DoorX; PY = Inside.Floor.Bottom - 6; Face = 0; KeeperX = Clamp(Inside.DoorX, Inside.Counter.Left + 24, Inside.Counter.Right - 40); keeperFace = 1; keeperWalk = 0; TalkTime = 0; talkWalker = null; Pops.Clear(); Fade = 0.7f; Sound("select"); SnapCamera();
            Guests.Clear(); if (Inside.Guests != null) Inside.Guests(Guests); Say(Inside.Hello, KeeperX, Inside.KeeperY - 40, Gold);
        }

        void LeaveRoom()
        {
            var d = Array.Find(Places, q => q.Id == Inside.Id); Inside = null; Guests.Clear(); PX = d.X; PY = d.Y + 12; Face = 1; TalkTime = 0; talkWalker = null; Pops.Clear(); Fade = 0.7f; Sound("select"); SnapCamera();
        }

        // Somebody from town, for Room.Guests. who: their place in Town.People. A guest is a copy, the street carries on when you leave.
        Walker Guest(int who, float x, float y, int face, bool sits) { return new Walker { Id = 20 + who, Name = Town.People[who].Name, Look = Town.People[who].Look, X = x, Y = y, Face = face, Sits = sits }; }

        public bool RoomFree(float x, float y, float r)
        {
            var f = Inside.Floor; bool door = x > Inside.DoorX - 20 + r && x < Inside.DoorX + 20 - r && y >= f.Bottom - 4 && y < 264;
            if (!door && !(x > f.Left + r && x < f.Right - r && y > f.Top + 6 && y < f.Bottom - 2)) return false;
            var c = Inside.Counter; if (x > c.Left - r && x < c.Right + r && y < c.Bottom + 3) return false; // nobody goes behind the counter
            foreach (var d in Inside.Displays) if (d.H > 0 && x > d.X - d.W / 2 - r && x < d.X + d.W / 2 + r && y > d.Y - d.H - 1 && y < d.Y + 3) return false;
            foreach (var g in Guests) if (Math.Abs(x - g.X) < 6 + r && Math.Abs(y - g.Y) < 6) return false;
            return true;
        }

        void UpdateRoom(float dt, Controls c)
        {
            if (!ShopOpen(Inside.Id)) { string name = Array.Find(Places, q => q.Id == Inside.Id).Name; LeaveRoom(); SayMe(name + ": closed for tonight"); return; }
            if (PY > Inside.Floor.Bottom + 16) { LeaveRoom(); return; }
            // Whoever works here keeps an eye on you, and walks along behind the counter
            float to = Clamp(PX, Inside.Counter.Left + 24, Inside.Counter.Right - 40), gap = to - KeeperX;
            if (Math.Abs(gap) > (keeperWalk > 0 ? 2 : 14) && !Talking) { KeeperX += Math.Sign(gap) * Math.Min(Math.Abs(gap), 34 * dt); keeperWalk += dt; keeperFace = gap < 0 ? 2 : 3; } else { keeperWalk = 0; keeperFace = PY < Inside.Counter.Bottom || Math.Abs(PX - KeeperX) > 90 ? (PX < KeeperX ? 2 : 3) : 1; }
            if (c.Use || c.Hit) UseRoom();
        }

        // --------------------------------------------- what's near you

        public bool AtCounter { get { var c = Inside.Counter; return PX > c.Left - 4 && PX < c.Right + 4 && PY < c.Bottom + 22; } }
        Walker NearGuest() { Walker best = null; foreach (var w in Guests) if (Dist(PX, PY, w.X, w.Y) < 26 && (best == null || Dist(PX, PY, w.X, w.Y) < Dist(PX, PY, best.X, best.Y))) best = w; return best; }
        public Display NearDisplay()
        {
            Display best = null; float least = 999;
            foreach (var d in Inside.Displays)
            {
                float dx = Math.Max(0, Math.Abs(PX - d.X) - d.W / 2), dy = Math.Max(0, Math.Max(PY - d.Y, d.Y - d.H - PY)), far = dx + dy;
                if (dx < 14 && dy < 16 && far < least && Inside.Prompt(d) != "") { least = far; best = d; }
            }
            return best;
        }

        string RoomPrompt()
        {
            if (Talking) return ""; if (AtCounter) return Inside.CounterPrompt != null ? Inside.CounterPrompt() : "E: ask " + Inside.Keeper;
            var g = NearGuest(); if (g != null) return "E: talk to " + g.Name; var d = NearDisplay(); if (d != null) return Inside.Prompt(d);
            return PY > 206 && Math.Abs(PX - Inside.DoorX) < 24 ? "Walk down to leave" : "";
        }

        void UseRoom()
        {
            if (AtCounter) { Sound("select"); TalkTime = 0; Store = true; Open(Inside.Menus[0]); return; }
            var g = NearGuest(); if (g != null) { TalkToWalker(g); return; }
            var d = NearDisplay(); if (d != null) { TalkTime = 0; Inside.Use(d); }
        }

        void AddChat() { if (InShop) Add("Chat with " + Inside.Keeper, "", Inside.About, true, () => { Close(); TalkToKeeper(); }); }
        void TalkToKeeper() { int who = Town.Find(Inside.Keeper.ToLower()); if (who >= 0) { var w = Guest(who, KeeperX, Inside.KeeperY, 1, false); w.Line = keeperLine++; TalkToWalker(w); return; } // somebody from Town.People: a friend like the others
            talkWalker = null; talkText = Inside.Lines[keeperLine++ % Inside.Lines.Length]; TalkTime = TalkFor; Sound("talk"); }

        // --------------------------------------------------------- drawing

        void DrawInside(Pix p)
        {
            var r = Inside; if (r.Picture == null) r.Picture = r.Paint(); p.OX = p.OY = 0; p.Blit(r.Picture, 0, 0); if (r.Behind != null) r.Behind(p);
            var near = Screen == Screen.Play && Menu == null && !AtCounter && NearGuest() == null ? NearDisplay() : null;
            if (near != null && near.H > 0) for (int i = 0; i < 3; i++) p.OvalA(near.X, near.Y - near.H / 2, near.W / 2 + 12 - i * 3, near.H / 2 + 8 - i * 2, Cyan, 0.22f);
            var list = new List<KeyValuePair<float, Action>>(); Action<float, Action> add = (y, a) => list.Add(new KeyValuePair<float, Action>(y, a));
            foreach (var d in r.Displays) { var q = d; add(d.H == 0 ? 0 : d.Y, () => r.DrawDisplay(p, q, q == near)); }
            foreach (var g in Guests) { var q = g; add(g.Y, () => DrawPerson(p, q.Id, q.Look, q.X, q.Y, q.Face, 0, q.Sits)); }
            add(r.KeeperY, () => DrawPerson(p, r.Person, r.Look, KeeperX, r.KeeperY, keeperFace, keeperWalk, false)); add(r.Counter.Bottom, () => r.DrawCounter(p));
            if (r.More != null) r.More(p, add); add(PY, () => DrawPerson(p, 0, Faces.Player, PX, PY, Face, Walk, false));
            list.Sort((a, b) => a.Key.CompareTo(b.Key)); foreach (var i in list) i.Value();
            foreach (var s in Sparks) if (!s.OnScreen) p.Rect((int)s.X, (int)s.Y, 2, 2, s.Color);
            DrawPops(p); if (!Talking) return;
            if (talkWalker == null) DrawTalkCard(p, r.Look, r.Keeper, r.Job, talkText, "", -1, KeeperX, r.KeeperY); else { int k = talkWalker.Id - 20; DrawTalkCard(p, talkWalker.Look, talkWalker.Name, Town.People[k].Job, talkText, talkNote, Friends[k], talkWalker.X, talkWalker.Y); }
        }
        void DrawKeeperFace(Pix p, Rectangle r) { bool offer = Menu.Id == "offer"; if (!InShop || !offer && Array.IndexOf(Inside.Menus, Menu.Id) < 0) return; Panel(p, r.X - 70, r.Y, 66, 80); Faces.Portrait(p, r.X - 65, r.Y + 5, offer ? Bank.Vesper : Inside.Look, Clock, false); p.TextC(offer ? "Vesper" : Inside.Keeper, r.X - 37, r.Y + 67, Cyan); }
    }
}
