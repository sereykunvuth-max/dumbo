// The ten people in town: who they are, how they talk, and what happens when you become friends.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public class Townsperson
    {
        public string Id { get { return Name.ToLower(); } } // saves use this, so a new name for somebody would lose the friendship
        public string Gift; public int GiftSize; // how a friend helps, see FriendHelps
        public float[] Route; public float Speed; public bool Scooter; // where they walk in town, x and y in turn. Without a route you only meet them in a room
        Look look; public Look Look { get { return look ?? (look = Array.Find(Faces.Town, l => l.For == Id)); } set { look = value; } }
        public string Name, Job, About, Help;   // Help: what a friend does for you, once a day
        public int Likes;                       // the kind of app this person wants
        public string Meet, Friend, Best, Love, Hate, Night; // {app} becomes the name of an app
        public string[] Talk;
    }

    public static class Town
    {
        public const int FriendAt = 3, BestAt = 8; // days you have talked, more if they love your app
        public static readonly string[] Levels = { "Stranger", "You have met", "Friend", "Best friend" };

        public static int Find(string id) { return Array.FindIndex(People, p => p.Id == id); }
        public static Townsperson[] People = {
            new Townsperson { Name = "Ama", Gift = "news", Speed = 22, Route = new float[] { 40, 272, 660, 272, 660, 376, 40, 376 }, Job = "Town reporter", Likes = 2, About = "Knows everything about everyone, usually before they do.", Help = "Tells you what will be hot next week.",
                Meet = "Oh! The garage person! I'm Ama. I write the local news. So, what are you hiding in there?", Friend = "You know what? You're my favourite source. Off the record: I hear things first. I'll share.", Best = "I wrote a whole page about you. I had to cut it. It was too nice.",
                Love = "{app} is how I get half my stories now. Don't ask about the other half.", Hate = "I tried {app}. I'm a kind person, so I won't print what I think.", Night = "The best news happens after ten. Did you see that light?",
                Talk = new[] { "Somebody moved the bench two steps to the left. I'm looking into it.", "Tomas gave the new bakery one star. The bakery isn't open yet.", "Between us? Hugo talks to the ducks.", "No comment? That's a comment.", "I can keep a secret. For about an hour." } },
            new Townsperson { Name = "Leo", Gift = "focus", GiftSize = 15, Speed = 58, Route = new float[] { 660, 370, 30, 370, 30, 272, 660, 266 }, Job = "Fitness coach", Likes = 5, About = "Has never sat down. Believes in you a bit too loudly.", Help = "Gets you moving: +15 focus.",
                Meet = "Hey! New legs in town! I'm Leo. Do you stretch? You look like you don't stretch.", Friend = "Look at you, out here every day! You're on Team Leo now. Shake it out, breathe, GO!", Best = "I tell all my clients about you. 'Even a coder can do it,' I say. It works!",
                Love = "I film every workout for {app} now! Even the sad ones!", Hate = "{app} froze in the middle of my squats. I was down there for ten minutes.", Night = "Night run! The stars are my timer!",
                Talk = new[] { "Three laps before breakfast. Then breakfast. Then three laps.", "Your back is shaped like a question mark, my friend.", "Sleep is training too! Lazy, beautiful training.", "Water! Drink it! That's the whole tip.", "I tried sitting once. Not for me." } },
            new Townsperson { Name = "Mei", Gift = "learn", Speed = 26, Route = new float[] { 800, 272, 1410, 272, 1410, 372, 800, 372 }, Job = "Student", Likes = 3, About = "Shy, brilliant, and always one question away from a new idea.", Help = "Swaps coding tricks: you learn faster.",
                Meet = "Um. Hi. You're the one with the garage, right? I'm Mei. I read your code. All of it.", Friend = "I made a list of things we could talk about. There are 40. Is that... too many?", Best = "I got the top grade! I wrote about your company. I hope that's okay.",
                Love = "{app} explained my homework better than my teacher. Don't tell my teacher.", Hate = "I found eleven mistakes in {app}. I wrote them down for you. Sorry.", Night = "I'm not studying late. I'm studying early for tomorrow.",
                Talk = new[] { "The cheap AI deleted my homework. Buy the good one.", "If you name things well, half the bugs never happen.", "I like the lake. It never asks questions.", "I taught my toaster to say hello. It's a start.", "Do you ever dream in code? No? Me neither. Never." } },
            new Townsperson { Name = "Tomas", Gift = "debug", Speed = 28, Route = new float[] { 1400, 632, 700, 632, 700, 736, 1400, 736 }, Job = "App critic", Likes = 4, About = "Hard to please. If Tomas says 'fine', frame it.", Help = "Points out a bug, so you can remove it.",
                Meet = "Tomas. I review apps for a living. I have 214 on my phone and I respect three.", Friend = "You keep coming back. Fine. I will tell you what's wrong with your work. That is friendship.", Best = "Four stars. For you, I mean. As a person. Do not tell anyone.",
                Love = "{app} is... fine. No. Good. It is good. This conversation never happened.", Hate = "{app}. One star. I would give less, but the button wouldn't work.", Night = "Even the moon could be better placed.",
                Talk = new[] { "If an app has one bug, I'm gone.", "That tree is out of line. Nobody else sees it.", "I timed the traffic light. Four seconds too long.", "People say 'user friendly'. I say 'prove it'.", "I smiled in March. It was overrated." } },
            new Townsperson { Name = "Zuri", Gift = "fame", Speed = 30, Route = new float[] { 300, 410, 560, 410, 610, 540, 560, 640, 400, 640, 400, 480 }, Job = "Event host", Likes = 0, About = "Turns any Tuesday into a party. Knows all the right people.", Help = "Talks about you: more people know your name.",
                Meet = "Finally, somebody new! I'm Zuri, I run tech night at the town hall. Thursday at five. You're coming.", Friend = "I told forty people about you yesterday. Forty! And I was only buying bread!", Best = "When you're famous, I want to host the party. I already picked the cake.",
                Love = "We played {app} at tech night and nobody went home! Nobody!", Hate = "I put {app} on the big screen. Then it crashed. On the BIG screen, darling.", Night = "Home? At this hour? The night just put its shoes on!",
                Talk = new[] { "You need a jacket that says 'I made this'.", "Everyone is interesting. Some people hide it well.", "I have three phones and they are all ringing.", "Bring stickers on Thursday. Trust me on stickers.", "Smile! No, with the eyes. There it is!" } },
            new Townsperson { Name = "Finn", Gift = "idea", Speed = 90, Scooter = true, Route = new float[] { 60, 736, 1400, 736, 1400, 626, 60, 626 }, Job = "Scooter courier", Likes = 1, About = "Fast, cheeky, and never late. Well, hardly ever.", Help = "Has a crazy idea for you.",
                Meet = "Whoa, nearly got you! I'm Finn. I deliver everything. Lunch, letters, one time a goose.", Friend = "You're all right, you know that? I get my best ideas at top speed. You can have some.", Best = "I named my scooter after you. It's an honour. It's very fast and a bit broken.",
                Love = "{app} sent me nine orders before noon! I'm rich! I bought gum!", Hate = "{app} sent me to the middle of the lake. With soup.", Night = "Night shift! It's just me, the road, and one very rude cat.",
                Talk = new[] { "Volt sells these scooters. Get one and race me.", "Tacos by the beach. Trust me.", "The goose was fine, by the way. Great passenger.", "I know every shortcut. Some are even legal.", "Can't stop! I mean, I did stop. But I can't!" } },
            new Townsperson { Name = "Rosa", Gift = "focus", GiftSize = 25, Speed = 34, Route = new float[] { 120, 810, 900, 800, 960, 870, 300, 874 }, Job = "Cafe owner", Likes = 1, About = "Feeds everybody. Worries about you, and says so.", Help = "Gives you something to eat: +25 focus.",
                Meet = "You're so thin! I'm Rosa, the cafe is mine. When did you last eat something that wasn't noodles?", Friend = "Here, I packed you something. Don't argue. You're one of mine now.", Best = "My daughter called. I talked about you so long, she thinks she has a new brother or sister.",
                Love = "People order with {app} and I have time to sit down! Me! Sitting!", Hate = "{app} ordered 300 lemons. Do you know what I did with 300 lemons, my dear?", Night = "Why are you awake? Go home. Take a biscuit and go home.",
                Talk = new[] { "Coffee is not a meal. I sell it, so I should know.", "My daughter works from the beach. What a world.", "I can see your garage light from my window. Sleep!", "The secret is butter. It's always butter.", "Leo ran through my cafe again. Through it!" } },
            new Townsperson { Name = "Kofi", Gift = "cash", Speed = 36, Route = new float[] { 1390, 376, 780, 376, 780, 620, 1390, 620 }, Job = "Banker", Likes = 4, About = "Calm as a stone. Finds numbers beautiful.", Help = "Finds a little money you forgot about.",
                Meet = "Good day. Kofi, from the bank. I have seen your account. We should talk now and then.", Friend = "I looked at your numbers again last night. For fun. I found a small mistake, in your favour.", Best = "Some people collect stamps. I have a chart of your company on my wall. It goes up. Lovely.",
                Love = "{app} adds up to the last cent. I nearly cried.", Hate = "{app} rounds the wrong way. I noticed. I always notice.", Night = "The bank is closed. My mind, sadly, is not.",
                Talk = new[] { "Money for six weeks is good. Money for twelve is sleep.", "An investor gives you speed, and takes a slice forever.", "I count my steps. Not for health. For joy.", "Rent is like rain. Expect it.", "I knitted this hat. The pattern is a spreadsheet." } },
            new Townsperson { Name = "Nina", Gift = "fans", Speed = 38, Route = new float[] { 1100, 800, 1300, 820, 1200, 880, 1060, 876 }, Job = "Duck video star", Likes = 5, About = "40,000 people watch the ducks. Nina knows each duck by name.", Help = "Shows your newest app to the duck fans.",
                Meet = "Shh, you'll scare Gerald! ... He's a duck. I'm Nina! 40,000 people watch us. Say hi!", Friend = "The ducks like you! They don't like just anyone. I'm putting your app in my next video!", Best = "We named a duckling after your company! It fell in the pond. But bravely!",
                Love = "Gerald has more fans on {app} than the mayor! Than the MAYOR!", Hate = "{app} turned my video upside down. The ducks looked so confused.", Night = "They sleep with one eye open, you know. The ducks. Not me. Well.",
                Talk = new[] { "Gerald and Beatrice are not speaking today.", "Ducks don't need apps. That's why they're happy.", "The light at the lake is best before nine.", "One quack is hello. Two quacks is gossip.", "I tried cat videos once. Too much drama." } },
            new Townsperson { Name = "Hugo", Gift = "fix", Speed = 40, Route = new float[] { 392, 420, 392, 650, 90, 652, 90, 470, 200, 440 }, Job = "Retired engineer", Likes = 2, About = "Built phones when phones had wires. Pretends not to miss it.", Help = "Fixes a bit of your app while you chat.",
                Meet = "Hm? Oh. Hugo. Forty years an engineer. Now I watch ducks. They have fewer meetings.", Friend = "I looked at your program. I moved one line. It is faster now. Don't make a fuss.", Best = "I dug out my old toolbox last night. Haven't done that in ten years. That's your fault. Thank you.",
                Love = "My grandson and I write on {app} every evening. That's all. That's the whole story.", Hate = "{app} has a button with no name. In my day we were fired for that.", Night = "Can't sleep. Old engineers never do. Something is always humming.",
                Talk = new[] { "In my day a phone had one app. Phone.", "Measure twice, launch once.", "I'm retired. I still get work emails.", "Computers got faster. People got impatient. It evened out.", "That duck there? Fine engineering." } } };
    }

    public partial class Game
    {
        string talkText = "", talkNote = "";
        public int FriendLevel(int i) { return Friends[i] >= Town.BestAt ? 3 : Friends[i] >= Town.FriendAt ? 2 : Friends[i] > 0 ? 1 : 0; }
        public int FriendCount { get { int n = 0; for (int i = 0; i < Friends.Length; i++) if (FriendLevel(i) >= 2) n++; return n; } }
        void ForgetPeople() { for (int i = 0; i < Friends.Length; i++) { Friends[i] = 0; TalkDay[i] = -1; } talkText = talkNote = ""; talkWalker = null; }

        void TalkToWalker(Walker w)
        {
            int i = w.Id - 20, before = FriendLevel(i); var t = Town.People[i]; w.Wait = TalkFor; w.Line++; talkWalker = w; TalkTime = TalkFor; Sound("talk"); talkNote = "";
            w.Face = Math.Abs(PX - w.X) > Math.Abs(PY - w.Y) ? (PX < w.X ? 2 : 3) : (PY < w.Y ? 0 : 1); Face = w.Face == 2 ? 3 : w.Face == 3 ? 2 : 1 - w.Face;
            App mine = null; foreach (var a in Live) if (a.Kind == t.Likes && (mine == null || a.Stars > mine.Stars)) mine = a; bool good = mine != null && mine.Stars >= 3.5f;
            bool first = TalkDay[i] != Day; if (first) { TalkDay[i] = Day; Did(Daily.Talk, 1); Friends[i] += (good ? 2 : 1) * (Has(Growth.Listener) ? 2 : 1); }
            int now = FriendLevel(i);
            if (before == 0) talkText = t.Meet; else if (now > before && now == 2) { talkText = t.Friend; ShowFriend(t.Name + " is now your friend!"); } else if (now > before) { talkText = t.Best; ShowFriend(t.Name + " is your best friend!"); }
            else if (first && mine != null && w.Line % 2 == 1) talkText = (good ? t.Love : t.Hate).Replace("{app}", mine.Name);
            else if (Hour >= 20.5f && w.Line % 3 == 0) talkText = t.Night; else talkText = t.Talk[(w.Line + Day * 2) % t.Talk.Length];
            if (t.Id == "hugo" && Page == Growth.Notes.Length) { Page++; talkText = Growth.Hugo; Friends[i] += 3; w.Wait = TalkTime = TalkFor + 3; } else if (t.Id == "hugo" && Page > Growth.Notes.Length && w.Line % 4 == 0) talkText = Growth.HugoLater;
            if (first && now >= 2) FriendHelps(i, now == 3 ? 2 : 1); if (first) Save();
        }
        void ShowFriend(string s) { Sound("done"); for (int k = 0; k < 14; k++) Sparks.Add(new Spark { X = PX, Y = PY - 24, VX = Rand(-55, 55), VY = Rand(-70, 5), Gravity = 120, Life = Rand(0.4f, 0.9f), Color = NeonAt(k / 14f) }); Print(s, Mint); }

        // A friend helps once a day. Best friends help twice as much.
        void FriendHelps(int i, int k)
        {
            var t = Town.People[i]; switch (t.Gift)
            {
                case "news": talkNote = NextHot >= 0 ? "Next week: " + Data.Kinds[NextHot].Name.ToLower().Replace("ai ", "AI ") + "s!" : ""; break;
                case "focus": AddFocus(t.GiftSize * k); talkNote = "+" + t.GiftSize * k + " focus"; break;
                case "learn": AddXp(6 * k * (1 + Level * 0.3f)); talkNote = "You learned something"; break;
                case "debug": { int n = Math.Min(k, Bugs.Count); for (int q = 0; q < n; q++) Bugs.RemoveAt(0); talkNote = n > 0 ? n + (n == 1 ? " bug gone" : " bugs gone") : "No bugs to report"; break; }
                case "fame": Fame = Math.Min(3, Fame + 0.015f * k); talkNote = "More people know you"; break;
                case "idea": if (Project != null) Project.Design += Project.Needed * 0.03f * k; else Ideas += k; talkNote = k == 1 ? "+1 idea" : "+2 ideas"; break;
                case "cash": { int n = k * (40 + (int)(DailyIncome * 0.03f)); Cash += n; talkNote = "+" + Money(n); break; }
                case "fans": if (Live.Count > 0) { var a = Live[Live.Count - 1]; float n = a.Users * 0.02f * k; a.Users += n; talkNote = "+" + Big(n) + " users"; } else talkNote = "Launch something first"; break;
                case "fix": if (Project != null) { AddWork(Project.Needed * 0.015f * k); talkNote = "The app moved forward"; } else talkNote = "Nothing to fix today"; break;
            }
        }

        void ContactsMenu(Menu m)
        {
            m.Title = "Contacts"; m.From = "hire"; m.Text = FriendCount == 0 ? "Talk to people in town every day, and they become friends." : "Friends help you once a day, when you talk to them.";
            for (int i = 0; i < Friends.Length; i++) { var t = Town.People[i]; int l = FriendLevel(i); if (l == 0) Add("Somebody in town", Town.Levels[0], "You haven't met yet.", true, null); else Add(t.Name + ", " + t.Job.ToLower(), Town.Levels[l], l >= 2 ? t.Help : t.About, true, null); }
            AddBack("hire");
        }

        // Friendship, shown like phone signal
        static void Signal(Pix p, int x, int y, int points)
        {
            int[] need = { 1, Town.FriendAt, (Town.FriendAt + Town.BestAt) / 2 + 1, Town.BestAt }; for (int i = 0; i < 4; i++) { int h = 3 + i * 2; p.Rect(x + i * 4, y + 9 - h, 3, h, points >= need[i] ? NeonAt(i / 3f) : Pix.C(0x39427A)); }
        }
    }
}
