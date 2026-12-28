// The places you live and work in, smallest first. Everything that differs between them is here, so a new home is one more entry and a picture.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public class Home
    {
        public string Id, Name, Title, Door;            // Door: the TownPlace you leave through. Title: after the company name
        public string Offer, OfferTitle, Welcome;       // what you read before and after you move in
        public int Price, Rent, Investor, Desks;        // Rent: a week. Investor: what each one pays. Desks: for your team
        public bool Big, Rival;                         // Big: big apps, ad campaigns and user goals. Rival: Blip notices you

        public int MapW; public Rectangle Floor;
        public PointF FirstDesk; public float DeskStep; // yours, then the team's to the right of it
        public Dictionary<string, PointF> Spots;        // where things stand until you move them. Things you don't have here have no spot
        public Rectangle[] Walls;                       // parts of the picture you can't walk through
        public float DoorLeft, DoorRight, StreetTop; public Rectangle StreetBlock;
        public float Hall, Inside;                      // your team walks along Hall, and to the door through Inside

        public Func<string, Pix> Picture; public bool City; // City: skyline and a modern look. Otherwise a garden, string lights and a neon sign
        public int WindowCount, WindowStep, WallTop; public Rectangle Window; public Point Board; public float[][] Lamps; // Lamps: x, y, size, strength
        public bool Has(string spot) { return Spots.ContainsKey(spot); }
    }

    public static class Homes
    {
        static PointF P(float x, float y) { return new PointF(x, y); }

        public static Home[] All = {
            new Home { Id = "garage", Name = "garage", Title = ", garage", Door = "garage", Rent = 600, Investor = 7500, Desks = 2, MapW = 576, Floor = new Rectangle(130, 104, 316, 126), FirstDesk = P(152, 98), DeskStep = 70,
                Spots = new Dictionary<string, PointF> { { "bed", P(170, 211) }, { "couch", P(144, 178) }, { "coffee", P(370, 118) }, { "server", P(400, 118) }, { "plant", P(432, 122) }, { "zapper", P(414, 190) }, { "door", P(296, 272) } },
                Walls = new[] { new Rectangle(424, 200, 22, 28), new Rectangle(130, 104, 14, 26) }, DoorLeft = 258, DoorRight = 334, StreetTop = 250, StreetBlock = new Rectangle(64, 0, 36, 262), Hall = 163, Inside = 214,
                Picture = c => Art.Garage(), WindowCount = 1, Window = new Rectangle(284, 61, 42, 28), WallTop = 52, Board = new Point(218, 61),
                Lamps = new[] { L(290, 160, 175, 0.85f), L(150, 66, 40, 0.4f), L(206, 66, 40, 0.4f), L(262, 66, 40, 0.4f), L(318, 66, 40, 0.4f), L(374, 66, 40, 0.4f), L(430, 66, 40, 0.4f), L(296, 250, 70, 0.5f) } },
            new Home { Id = "office", Name = "office", Title = " HQ", Door = "tower", Price = 50000, Rent = 4500, Investor = 50000, Desks = 4, Big = true, Rival = true, MapW = 704, Floor = new Rectangle(42, 116, 620, 132), FirstDesk = P(72, 110), DeskStep = 76,
                OfferTitle = "A real office", Offer = "Big windows, room for four people, and big apps.", Welcome = "You can hire four people now, and make big apps.",
                Spots = new Dictionary<string, PointF> { { "bed", P(104, 224) }, { "couch", P(78, 190) }, { "coffee", P(476, 130) }, { "server", P(508, 130) }, { "plant", P(644, 138) }, { "zapper", P(470, 200) }, { "door", P(360, 278) }, { "table", P(186, 192) }, { "arcade", P(560, 132) }, { "cooler", P(596, 130) } },
                Walls = new Rectangle[0], DoorLeft = 342, DoorRight = 378, StreetTop = 264, Hall = 172, Inside = 236,
                Picture = Art.Office, City = true, WindowCount = 5, WindowStep = 76, Window = new Rectangle(66, 54, 60, 38), WallTop = 46, Board = new Point(450, 58),
                Lamps = new[] { L(120, 165, 150, 0.75f), L(275, 165, 150, 0.75f), L(430, 165, 150, 0.75f), L(585, 165, 150, 0.75f), L(121, 240, 80, 0.8f), L(561, 240, 80, 0.8f), L(352, 22, 110, 0.6f), L(360, 262, 50, 0.4f) } } };

        static float[] L(float x, float y, float size, float strength) { return new[] { x, y, size, strength }; }
        public static string[] Ids { get { return Array.ConvertAll(All, h => h.Id); } }
    }

    public partial class Game
    {
        public Home Home { get { return Homes.All[Place]; } }
        public Home NextHome { get { return Place + 1 < Homes.All.Length ? Homes.All[Place + 1] : null; } }

        void MoveMenu(Menu m)
        {
            var next = NextHome; m.From = "computer"; if (next == null) { m.Title = "The biggest place in town"; m.Text = "There is nothing bigger to rent. Yet."; }
            else
            {
                m.Title = next.OfferTitle; m.Text = next.Offer + " Rent is " + Money(next.Rent) + " a week. All your things come with you.";
                Add("Move in!", Money(next.Price), "", Cash >= next.Price, () => { Cash -= next.Price; Close(); PackUp(); SetPlace(Place + 1); Fade = 1.5f; Sound("big"); Confetti(); ShowBanner("Welcome to " + Company + Home.Title + "!", next.Welcome); Save(); });
            }
            if (Store) Add("Not yet", "", "", true, Close); else Add("Not yet", "", "", true, () => Open("computer"));
        }
    }
}
