// Apps, people, prices and the other numbers that decide how the game feels.
namespace GarageToGiant
{
    public class Feature { public string Name; public float Appeal, Work; } // more users, more work

    public class AppKind
    {
        public string Name, Info;
        public int Opens;       // after this many launches
        public float Users;     // compared with the other kinds
        public float PerUser;   // dollars a day from each user
        public float Keep;      // how much of its users stay each day
        public bool Grows;      // good ones gain users every day instead
        public float Cloud;     // what each user costs you a day
        public string[] First, Second; // for made-up app names
        public string[] Good, Bad;     // reviews
        public string[] News;          // headlines when it's hot
        public Feature[] Features;
    }

    // How an app earns money.
    public class Model { public string Name, Info; public float Users, Pay; }

    // An AI you can rent by the week.
    public class AiTier { public string Name, Tag, Info; public int Pay, Color; public float Hours, Work, Wrong, Danger; } // Hours: for one piece of code. Danger: chance of an accident in an hour.

    // Something an AI agent wrote. The title says what it should do; one version is wrong.
    public class Snippet { public string Title, Good, Bad, Why; public Snippet(string t, string g, string b, string w) { Title = t; Good = g; Bad = b; Why = w; } }

    public class AppSize { public string Name, Info; public int Work, Users; }

    public class Person
    {
        public string Name, Job, Info;
        public int Pay;                 // a week; the first week is paid when hired
        public float Code, Design;      // work done in an hour
        public float BugsPerHour;
        public float Arrives, Leaves;
        public bool Hunts;              // walks around squashing bugs
                public string[] Lines;
    }

    public class Item { public string Id, Name, Info; public int[] Cost; public int Max { get { return Cost.Length; } } }

    public static class Data
    {
        static Feature F(string name, float appeal, float work) { return new Feature { Name = name, Appeal = appeal, Work = work }; }

        public static readonly AppKind[] Kinds = {
            new AppKind { Name = "Game", Info = "Lots of money at launch, then players move on quickly.", Opens = 0, Users = 1, PerUser = 0.5f, Keep = 0.74f, Cloud = 0.01f,
                First = new[] { "Turbo", "Tiny", "Captain", "Goblin", "Mega", "Sleepy", "Laser", "Pocket", "Wizard", "Angry" },
                Second = new[] { "Golf", "Farm", "Racer", "Kingdom", "Penguin", "Quest", "Pizza", "Tower", "Goat", "Island" },
                Good = new[] { "I forgot to eat dinner.", "My boss plays it too.", "One more round. One more." },
                Bad = new[] { "I fell through the floor.", "My save file is gone.", "The horse is upside down." },
                News = new[] { "Streamers can't stop playing small indie games.", "The biggest game of the year is late. Players want something new." },
                Features = new[] { F("Daily challenge", .12f, .1f), F("Online battles", .3f, .3f), F("Skins shop", .15f, .12f), F("Boss fights", .2f, .2f), F("Leaderboards", .1f, .08f) } },
            new AppKind { Name = "Food app", Info = "Steady money. People keep ordering for weeks.", Opens = 1, Users = 1, PerUser = 0.145f, Keep = 0.93f, Cloud = 0.007f,
                First = new[] { "Snack", "Noodle", "Taco", "Soup", "Pancake", "Dumpling", "Burger", "Curry", "Waffle", "Sushi" },
                Second = new[] { "Rocket", "Express", "Buddy", "Now", "Cart", "Drop", "Panda", "Hero", "Scooter", "Bell" },
                Good = new[] { "Soup in nine minutes!", "I no longer own a pan.", "The tracking map is so cute." },
                Bad = new[] { "I got someone else's soup.", "It delivered to my old house.", "Ordered 1 taco. Got 100." },
                News = new[] { "Rain all week. Everyone is ordering in.", "People are too busy to cook, a new study says." },
                Features = new[] { F("Live map", .2f, .18f), F("Group orders", .15f, .14f), F("Order again", .1f, .07f), F("Healthy filter", .08f, .06f), F("Drone delivery", .28f, .3f) } },
            new AppKind { Name = "Chat app", Info = "Starts small. Grows every day if it's good and has no bugs.", Opens = 2, Users = 0.7f, PerUser = 0.075f, Grows = true, Cloud = 0.005f,
                First = new[] { "Yap", "Hey", "Blab", "Ping", "Gossip", "Buzz", "Hello", "Mumble", "Wave", "Chitter" },
                Second = new[] { "Box", "Loop", "Hub", "Nest", "Room", "Bird", "Club", "Line", "Cloud", "Space" },
                Good = new[] { "My grandma sends stickers now.", "Everyone I know is on it.", "Finally, a chat app I like." },
                Bad = new[] { "It sent that to my boss.", "Every message arrives twice.", "It logged me in as Kevin." },
                News = new[] { "A big chat app was down all weekend. People want another one.", "People want smaller, more private group chats." },
                Features = new[] { F("Voice calls", .25f, .25f), F("Stickers", .12f, .08f), F("Group chats", .18f, .15f), F("Vanishing texts", .15f, .12f), F("Live translation", .25f, .22f) } },
            new AppKind { Name = "AI helper", Info = "Everyone will pay for it, but every answer costs you cloud money.", Opens = 3, Users = 0.8f, PerUser = 0.36f, Keep = 0.88f, Cloud = 0.09f,
                First = new[] { "Ask", "Brainy", "Clever", "Genie", "Neuro", "Smart", "Think", "Oracle", "Wise", "Copilot" },
                Second = new[] { "Owl", "Pal", "Bot", "Mind", "Buddy", "Spark", "Desk", "Fox", "Muse", "Lamp" },
                Good = new[] { "It planned my whole holiday.", "It explained maths in one minute.", "I say please and thank you to it." },
                Bad = new[] { "It told me to put glue on pizza.", "It made up three books.", "It said I was wrong. I'm not." },
                News = new[] { "AI helpers are all anyone talks about.", "Schools start letting pupils use AI helpers." },
                Features = new[] { F("Talk out loud", .25f, .22f), F("Homework help", .18f, .15f), F("Makes pictures", .3f, .3f), F("Remembers you", .15f, .15f), F("Works offline", .12f, .12f) } },
            new AppKind { Name = "Money app", Info = "People stay for years, but never forgive bugs.", Opens = 5, Users = 0.6f, PerUser = 0.19f, Keep = 0.965f, Cloud = 0.005f,
                First = new[] { "Penny", "Coin", "Piggy", "Budget", "Pocket", "Vault", "Thrifty", "Nest", "Clear", "Split" },
                Second = new[] { "Wise", "Bank", "Pal", "Track", "Jar", "Pilot", "Egg", "Wallet", "Point", "Flow" },
                Good = new[] { "I finally saved for a holiday.", "Splitting rent takes two taps.", "I can see where my money goes. Ouch." },
                Bad = new[] { "It says I have minus a million.", "It paid my neighbour's rent.", "It locked me out on payday." },
                News = new[] { "Prices are up again. People want to save money.", "Young people are leaving old banks for apps." },
                Features = new[] { F("Split the bill", .18f, .14f), F("Savings goals", .12f, .08f), F("Spending charts", .12f, .1f), F("Fraud alerts", .2f, .2f), F("Face unlock", .15f, .14f) } },
            new AppKind { Name = "Video app", Info = "Can grow enormous. All those videos make a big cloud bill.", Opens = 7, Users = 1.1f, PerUser = 0.08f, Grows = true, Cloud = 0.017f,
                First = new[] { "Clip", "Loop", "Reel", "Flick", "Snap", "Vibe", "Swipe", "Blink", "Zoom", "Scroll" },
                Second = new[] { "Star", "Wave", "Jam", "Party", "Pop", "Land", "Stage", "Cat", "Drip", "World" },
                Good = new[] { "I blinked and it was 3 am.", "My cat is famous now.", "My dad learned the dance." },
                Bad = new[] { "It only shows me spoons.", "All my videos are upside down.", "It posted while I was asleep." },
                News = new[] { "A new dance is everywhere. Everyone is filming it.", "People watch two hours of short videos a day." },
                Features = new[] { F("Face filters", .15f, .12f), F("Duets", .15f, .14f), F("Live streams", .28f, .3f), F("Auto captions", .12f, .08f), F("Smart feed", .25f, .25f) } }
        };

        public static readonly AppSize[] Sizes = {
            new AppSize { Name = "Small", Info = "Room for 2 features. About a day of coding on your own.", Work = 100, Users = 3000 },
            new AppSize { Name = "Medium", Info = "Room for 3 features. Much easier with a little help.", Work = 300, Users = 12000 },
            new AppSize { Name = "Big", Info = "Room for 4 features. Needs a real team, and a real office.", Work = 950, Users = 56000 }
        };
        public static int Slots(int size) { return size + 2; }
        public const float BaseAppeal = 0.66f, BaseWork = 0.7f;        // before any features

        public static readonly Model[] Models = {
            new Model { Name = "Free with ads", Info = "The most users. A little money from each one.", Users = 1, Pay = 1 },
            new Model { Name = "Monthly plan", Info = "Fewer users, who each pay more. They stay for 4 stars and leave below 3.5.", Users = 0.55f, Pay = 1.85f },
            new Model { Name = "Extras to buy", Info = "Free, with things to buy inside. Works best in games.", Users = 0.85f, Pay = 1.15f }
        };
        public const float GameExtras = 1.25f;

        public static readonly string[] ColorNames = { "Red", "Orange", "Gold", "Green", "Teal", "Blue", "Violet", "Pink" };
        public static readonly int[] Colors = { 0xE4574F, 0xF08A3C, 0xE9B02E, 0x4FA85A, 0x2FA79C, 0x3F82D6, 0x8A62D8, 0xE4648F };
        public static readonly string[] IconNames = { "Star", "Heart", "Bolt", "Smile", "Rocket", "Crown", "Bubble", "Cat" };

        public static readonly Snippet[] Snippets = {
            new Snippet("Add one like", "likes = likes + 1", "likes = likes - 1", "Every like would have taken one away."),
            new Snippet("Check the password", "if (typed == password) open()", "if (typed != password) open()", "Only wrong passwords would have worked."),
            new Snippet("Charge the right price", "charge(user, price)", "charge(user, price * 100)", "It charged 100 times too much."),
            new Snippet("Delete photos older than a year", "if (days > 365) delete(photo)", "if (days > 0) delete(photo)", "It would have deleted everyone's photos."),
            new Snippet("Save, then close", "save(); close();", "close(); save();", "It closed before it saved."),
            new Snippet("Hide the password when saving it", "store(encrypt(password))", "store(password)", "Anyone could have read the passwords."),
            new Snippet("Take $5 off", "price = price - 5", "price = price + 5", "The discount made it more expensive."),
            new Snippet("Show the user's name", "show(user.name)", "show(user.password)", "It showed everyone's password."),
            new Snippet("Adults only", "if (age >= 18) enter()", "if (age <= 18) enter()", "It let children in and kept adults out."),
            new Snippet("Ask before deleting the account", "if (sure) deleteAccount()", "if (!sure) deleteAccount()", "Saying no would have deleted the account."),
            new Snippet("Send one alert", "send(alert)", "while (true) send(alert)", "It would have sent alerts forever."),
            new Snippet("Newest posts first", "sort(posts, \"newest\")", "sort(posts, \"oldest\")", "The oldest posts came first."),
            new Snippet("Give the buyer a refund", "pay(order.buyer, price)", "pay(order.seller, price)", "The wrong person got the money."),
            new Snippet("Only send to friends", "send(photo, user.friends)", "send(photo, everyone)", "Private photos would have gone to everyone."),
            new Snippet("Count down from 10", "for (i = 10; i > 0; i--)", "for (i = 10; i > 0; i++)", "It counted up and never stopped."),
            new Snippet("Turn the sound off", "sound.volume = 0", "sound.volume = 100", "It turned the sound all the way up.")
        };

        public static readonly Person[] People = {
            new Person { Name = "Juno", Job = "Coder", Info = "Brilliant and very fast. Never here before 11, and leaves bugs behind.", Pay = 2600, Code = 8.5f, BugsPerHour = 0.32f, Arrives = 11, Leaves = 19,
                Lines = new[] { "Morning! What do you mean, it's noon?", "I rewrote everything. Again.", "Tests? I am the test.", "I renamed everything after my cats.", "Sleep is for people with free evenings.", "It worked on the first try. I'm scared.", "I do my best work after lunch." } },
            new Person { Name = "Otto", Job = "Coder", Info = "Slow and careful. Never makes a single bug.", Pay = 1400, Code = 4, BugsPerHour = 0, Arrives = 8, Leaves = 18,
                Lines = new[] { "I read it four times. It is correct.", "No rush. Rushing makes bugs.", "I labelled all the cables.", "I arrived at 7:58. Early is on time.", "I saved. Then I saved again.", "Juno broke it. I fixed it. We don't discuss it.", "My tea is exactly 80 degrees." } },
            new Person { Name = "Pip", Job = "Designer", Info = "Makes apps beautiful, which means better reviews.", Pay = 1700, Code = 1.5f, Design = 3.5f, BugsPerHour = 0.06f, Arrives = 9, Leaves = 18,
                Lines = new[] { "What if the button was rounder?", "I dreamed about a new blue.", "This corner is one pixel sad.", "I made you an icon. It's you, but as a toast.", "White space is not empty. It's resting.", "Users will feel this shadow.", "Please don't stretch the logo." } },
            new Person { Name = "Bea", Job = "Tester", Info = "Hunts bugs around the room all day, so you don't have to.", Pay = 1200, Code = 1, BugsPerHour = 0, Arrives = 8.5f, Leaves = 19, Hunts = true,
                Lines = new[] { "I heard something behind the desk.", "Got nine today. Personal best.", "The purple ones are clever. Respect them.", "I clicked it 400 times. Click 401, boom.", "I don't hate bugs. I just win.", "They fear me.", "Shh. Don't move. It's right there." } }
        };

        public static readonly Item[] Shop = {
            new Item { Id = "computer", Name = "Computer", Info = "Everything you write counts for more, and it can run more AI agents.", Cost = new[] { 1600, 6500, 19000 } },
            new Item { Id = "coffee", Name = "Coffee machine", Info = "A cup gives you back 40 focus, every 4 hours.", Cost = new[] { 800 } },
            new Item { Id = "desk", Name = "Extra desk", Info = "A desk and a computer for one more person.", Cost = new[] { 800, 1200, 2000, 3000 } },
            new Item { Id = "chair", Name = "Comfy chair", Info = "Coding tires you out more slowly.", Cost = new[] { 1100 } },
            new Item { Id = "plant", Name = "Big plant", Info = "A nicer room makes nicer apps.", Cost = new[] { 400 } },
            new Item { Id = "zapper", Name = "Bug zapper", Info = "Zaps any bug that comes too close.", Cost = new[] { 2800 } },
            new Item { Id = "board", Name = "Smart board", Info = "Your whole team works 15% faster.", Cost = new[] { 2400 } },
            new Item { Id = "server", Name = "Server", Info = "Apps load faster, so users stay longer. Cuts your cloud bill by a third.", Cost = new[] { 4500 } }
        };

        public static readonly float[] ComputerPower = { 1, 1.3f, 1.75f, 2.4f };
        public static readonly string[] ComputerNames = { "Old laptop", "Home computer", "Fast computer", "Dream setup" };

        public const int ScooterCost = 900, StartCash = 2500, OfficeCost = 50000;
        public static readonly int[] Goals = { 200000, 500000, 1000000, 2500000, 5000000, 10000000, 25000000 }; // users
        public const int BigGoal = 2;                                  // the one that puts you on the front page
        public const int MaxAds = 30;
        public const float AdPower = 0.15f;                            // extra users from each ad campaign, for good; they multiply
        public static int AdCost(int had) { return (int)(15000 * System.Math.Pow(1.38, had) / 100) * 100; }
        public static readonly int[] Rent = { 600, 4500 };
        public static readonly int[] Investor = { 7500, 50000 };       // what each one gives you
        public const float StoreFee = 0.15f, BigStoreFee = 0.3f, BigStoreFrom = 1000000; // the app store keeps more once you have earned this much
        public const int MinUsers = 200;                               // an app with fewer closes

        // AI agents. You get what you pay for.
        public static readonly AiTier[] Ais = {
            new AiTier { Name = "Bargo", Tag = "Cheap", Info = "Fast and nearly free. Half its code is wrong, and it can delete work or leak data.", Pay = 90, Hours = 1.3f, Work = 28, Wrong = 0.5f, Danger = 0.03f, Color = 0xF0605A },
            new AiTier { Name = "Midge", Tag = "Good", Info = "Solid work. Check its code, because about one in four is wrong. Rarely does harm.", Pay = 450, Hours = 1.6f, Work = 34, Wrong = 0.25f, Danger = 0.003f, Color = 0xFFCB47 },
            new AiTier { Name = "Sage", Tag = "Best", Info = "Careful and safe. Checks its own work, tells you when it is unsure, and never does harm.", Pay = 1600, Hours = 1.5f, Work = 50, Wrong = 0.05f, Danger = 0, Color = 0x7BE08A }
        };
        public const int MaxAgents = 3, AgentQueue = 3;
        public static readonly int[] DeskSpace = { 2, 4 };

        public const float DayStart = 8, DayEnd = 24;
        public const float WalkSpeed = 88, StaffSpeed = 52, BugSpeed = 34;
        public const int MaxBugs = 24;

        // Coding
        public const float HitWork = 1.15f;        // work from one good hit, before bonuses
        public const float FocusPerHit = 1.0f, ZoneSaves = 0.5f, RestInside = 1.3f, RestOutside = 2.4f, Rested = 25; // rest: focus back in a second. Rested: no longer burnt out.
        public const int ZoneAt = 15;              // hits in a row to be in the zone
        public const float CashOutFee = 0.05f;
        public const int FirstBonus = 1500;        // the app store welcomes you, so you can hire without waiting for payday
        public const float NoteSpeed = 105;        // pixels per second
        public const float GoodRange = 8, PerfectRange = 3.2f;
        public const float BugNoteChance = 0.2f;   // red blocks you must not press
        public const float LaunchFrom = 0.6f, PolishTo = 1.2f;

        public const int CoffeeFocus = 40; public const float CoffeeHours = 4;
        public const float BugDrag = 0.03f;        // how much each bug slows staff and income
    }
}
