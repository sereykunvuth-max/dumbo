// Blip, the rival company. It appears once you have an office, and on Tuesdays it makes you decide something.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public partial class Game
    {
        // ---- Saved ----
        public float RivalUsers; public int RivalDay = -1, RivalSeen; public bool Overtaken;

        public const string Rival = "Blip", RivalBoss = "Dex"; bool askRival; int rivalKind, rivalPay; App rivalApp; Staff rivalWho; string rivalText = "";
        public static readonly Look RivalLook = new Look { Skin = 0xF2C197, Hair = 0xE8E4F2, Do = Do.Undercut, Shirt = 0x1E2038, Pants = 0x1E2038, Wide = 12, Tall = 16.5f, Jaw = 3.2f, Taper = 0.18f, Iris = 0x8A62D8, EyeTall = 3.2f, Slant = 0.3f, Brow = 1.8f, BrowTilt = 0.35f, Nose = 4, Mouth = 2, Studs = true, Back = 0x8A2F5A };
        void ForgetRival() { RivalUsers = 0; RivalDay = -1; RivalSeen = 0; Overtaken = askRival = false; rivalApp = null; rivalWho = null; }

        void RivalMorning()
        {
            if (Place == 0) return;
            if (RivalUsers <= 0) { RivalUsers = Math.Max(150000, TotalUsers * 1.6f); Soon("Meet your rival: " + Rival, RivalBoss + " just opened an office across the street. " + Big(RivalUsers) + " people use " + Rival + "."); return; }
            RivalUsers = Math.Min(40000000, RivalUsers * 1.02f + 1500);
            if (!Overtaken && TotalUsers > RivalUsers) { Overtaken = true; Fame = Math.Min(3, Fame + 0.15f); Soon("You are bigger than " + Rival + "!", RivalBoss + " sent a cake. It says: \"Enjoy it while it lasts.\""); }
            if (Weekday == 1 && RivalDay != Day && Live.Count > 0) { PickRival(); askRival = true; }
        }

        void PickRival()
        {
            rivalApp = Live[0]; foreach (var a in Live) if (a.Users > rivalApp.Users) rivalApp = a; rivalWho = Team.Count > 0 ? Team[Rng.Next(Team.Count)] : null;
            rivalKind = RivalSeen % 4; if (rivalKind == 1 && rivalWho == null) rivalKind = 0; if (rivalKind == 2 && Live.Count < 2) rivalKind = 3; rivalPay = (int)(IncomeOf(rivalApp) * 14 / 100) * 100 + 1000;
        }

        void CheckRival() { if (askRival && BannerTime <= 0 && soon.Count == 0 && Screen == Screen.Play && !Out && !Talking && Menu == null) Open("rival"); } // askRival stays true until you answer, so quitting can't skip it

        void Decide(string label, string right, string info, bool ok, Func<string> act) { Add(label, right, info, ok, () => { rivalText = act(); askRival = false; RivalDay = Day; RivalSeen++; Close(); Sound("select"); ShowBanner(Rival + ", " + LongDays[Weekday], rivalText); Save(); }); }

        void RivalMenu(Menu m)
        {
            m.Title = "A message from " + RivalBoss; string app = rivalApp.Name;
            switch (rivalKind)
            {
                case 0:
                    m.Text = "\"We made our own " + app + ". Ours is blue. You're welcome.\"";
                    Decide("Make yours better", "-30 focus", "A hard morning, but your app gets half a star better.", Focus >= 30, () => { Focus -= 30; rivalApp.Stars = Math.Min(5, rivalApp.Stars + 0.5f); rivalApp.Users *= 1.05f; rivalApp.Best = Math.Max(rivalApp.Best, rivalApp.Users); return app + " is clearly the better one now. People noticed."; });
                    bool ama = FriendLevel(0) >= 2; Decide("Tell the newspaper", ama ? "Ama will help" : "A gamble", ama ? "Ama is your friend, so this will be on page one." : "Half the time nobody cares. Friends at the paper would help.", true, () => { if (!ama && Rng.Next(2) == 0) return "The paper printed it on page nine. Next to the weather."; RivalUsers *= 0.9f; Fame = Math.Min(3, Fame + 0.06f); return "\"COPYCAT!\" says page one. " + Rival + " loses users, and your name is everywhere."; });
                    Decide("Ignore it", "", "Free and easy. Some of your users will try theirs.", true, () => { rivalApp.Users *= 0.92f; return "Some people left " + app + " for the blue one."; }); break;
                case 1:
                    string who = rivalWho.Info.Name; int raise = rivalWho.Info.Pay; m.Text = "\"" + who + " would look great in our office. We have a slide.\"";
                    Decide("Pay " + who + " a bonus", Money(raise), who + " stays for sure, and works faster today.", Cash >= raise, () => { Cash -= raise; rivalWho.Cheered = true; return who + " stays. \"Their slide was closed anyway.\""; });
                    Decide("Let " + who + " decide", "A gamble", "Two out of three people stay where they are happy.", true, () => { if (Rng.Next(3) > 0) { rivalWho.Cheered = true; return who + " said no without looking up from the screen."; } Team.Remove(rivalWho); foreach (var t in Team) { t.AtDesk = false; if (t.Here) t.Path = PathTo(t, SeatOf(t)); } return who + " wanted to try the slide. You can hire " + who + " back any time."; });
                    break;
                case 2:
                    m.Text = "\"I want " + app + ". " + Money(rivalPay) + ", today. Say yes.\"";
                    Decide("Sell it", "+" + Money(rivalPay), "About two weeks of its money at once. The app and its users go to " + Rival + ".", true, () => { Cash += rivalPay; RivalUsers += rivalApp.Users; Live.Remove(rivalApp); return "Sold! " + app + " is blue now."; });
                    Decide("Ask for double", "A gamble", "Half the time " + RivalBoss + " walks away.", true, () => { if (Rng.Next(2) == 0) return RivalBoss + " laughed and left. You keep " + app + "."; Cash += rivalPay * 2; RivalUsers += rivalApp.Users; Live.Remove(rivalApp); return RivalBoss + " paid double! " + Money(rivalPay * 2) + " for " + app + "."; });
                    Decide("Not for sale", "", "It's yours.", true, () => { Fame = Math.Min(3, Fame + 0.02f); return "\"Not for sale.\" People liked that."; }); break;
                default:
                    int cost = Math.Max(500, (int)(DailyIncome * 0.6f / 100) * 100); m.Text = Rival + "'s computers are down! " + Big(RivalUsers) + " people have nothing to do.";
                    Decide("Welcome their users", Money(cost), "Pay for extra cloud, and a lot of them will stay with you.", Cash >= cost, () => { Cash -= cost; float n = Math.Min(rivalApp.Users * 0.25f, RivalUsers * 0.1f); rivalApp.Users += n; RivalUsers -= n; return Big(n) + " people moved over to " + app + "."; });
                    Decide("Help " + RivalBoss + " fix it", "-25 focus", "You learn a lot, and people hear that you're kind.", Focus >= 25, () => { Focus -= 25; AddXp(30 + Level * 6); Fame = Math.Min(3, Fame + 0.08f); return "\"I owe you one,\" said " + RivalBoss + ". You learned a lot about slides, and servers."; });
                    Decide("Enjoy the quiet", "+30 focus", "Put your feet up.", true, () => { AddFocus(30); return "Best Tuesday in weeks."; }); break;
            }
        }
    }
}
