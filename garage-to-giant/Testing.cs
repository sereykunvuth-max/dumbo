// The test menu, for trying things out quickly. Start the game with test-mode.bat and press F1.
// It uses its own save, so your real company is never touched. Players never see it.
using System;

namespace GarageToGiant
{
    public partial class Game
    {
        public bool Testing;

        void TestMenu(Menu m)
        {
            m.Title = "Test menu"; m.Text = "Day " + (Day + 1) + ", " + LongDays[Weekday] + ". " + Money(Cash) + ". Living in the " + Home.Name + ".";
            Action<string, string, Action> go = (name, right, act) => Add(name, right, "", true, () => { Close(); act(); });
            go("Get money", "+$100,000", () => { Cash += 100000; Sound("paid"); Open("test"); }); go("Get a lot of money", "+$10,000,000", () => { Cash += 10000000; Sound("paid"); Open("test"); });
            go("Next morning", "", () => { LeaveQuietly(); NextDay(); }); go("Later today", "+2 hours", () => { Hour = Math.Min(Data.DayEnd - 0.5f, Hour + 2); Open("test"); }); go("Tech night", "Thursday 5 pm", () => { while (Weekday != 3) Day++; Hour = 17; });
            for (int i = 0; i < Homes.All.Length; i++) { int k = i; if (k != Place) go("Live in the " + Homes.All[k].Name, "", () => { LeaveQuietly(); PackUp(); SetPlace(k); Fade = 1; }); }
            if (Out && !InShop) go("Go home", "", GoHome); else if (!Out) go("Go to town", "", GoOut);
            foreach (var one in Rooms) { var r = one; go("Go into: " + Array.Find(Places, q => q.Id == r.Id).Name, "", () => { if (InShop) LeaveRoom(); else if (!Out) GoOut(); if (!ShopOpen(r.Id)) Hour = 12; EnterRoom(r.Id); }); }
            if (Project != null) go("Finish coding " + Project.Name, "100%", () => { Project.Work = Project.Needed; Open("test"); }); else go("Start an app", "", () => { Project = new App { Name = "Test App", Kind = 0, Size = 0 }; Open("test"); });
            go("A successful app", "100,000 users", () => { Live.Add(new App { Name = "Yap Box " + (Live.Count + 1), Kind = 2, Size = 1, Users = 100000, Best = 100000, Stars = 4.5f }); Launches++; Made |= 4; Open("test"); });
            go("Own every shop item", "", () => { for (int i = 0; i < Owns.Length; i++) Owns[i] = ItemMax(Data.Shop[i]); Scooter = true; UpdateSolids(); if (!Out) FreePlayer(); }); go("Three bugs", "", () => { for (int i = 0; i < 3; i++) AddBug(0, 0); });
            go("Everybody is a friend", "", () => { for (int i = 0; i < Friends.Length; i++) Friends[i] = Town.BestAt; Open("test"); }); go("Build the next town project", "", () => { int i = Array.FindIndex(Growth.Projects, q => !Built(Array.IndexOf(Growth.Projects, q))); if (i >= 0) Fund[i] = Growth.Projects[i].Cost; Open("test"); }); go("Full focus", "", () => { Focus = 100; Burnt = false; });
            if (Guided) go("Open everything", "", () => { Firm.Guided = false; Open("test"); });
            Add("Close", "", "", true, Close);
        }
        void LeaveQuietly() { Inside = null; Guests.Clear(); Out = false; }
    }
}
