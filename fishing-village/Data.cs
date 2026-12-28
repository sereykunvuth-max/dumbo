// Fish, prices, upgrades and the other numbers that decide how the game feels.
using System.Drawing;

namespace FishingVillage
{
    public class FishKind
    {
        public string Name, Where;
        public int Price;            // for an average-sized one
        public float Power;          // how hard it fights
        public float MinKg, MaxKg;
        public float PierChance, BayChance; // compared with the other fish there; 0 = never
        public bool NightOnly, HotspotOnly, Junk;
        public Color Body, Belly, Fin;
        public float Height = 0.17f; // body height compared with length
        public int Pattern;          // 0 plain, 1 stripes, 2 spots, 3 line along the side
    }

    public static class Data
    {
        public const int King = 9, Boot = 10, Purse = 11, FishCount = 10, Squid = 5, Flounder = 3;

        static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        public static readonly FishKind[] Fish = {
            new FishKind { Name = "Sardine", Where = "Pier and bay", Price = 6, Power = 0.5f, MinKg = 0.1f, MaxKg = 0.3f, PierChance = 34, BayChance = 10,
                Body = C(92, 132, 164), Belly = C(214, 228, 232), Fin = C(70, 104, 134), Height = 0.13f, Pattern = 3 },
            new FishKind { Name = "Mackerel", Where = "Pier and bay", Price = 10, Power = 0.8f, MinKg = 0.4f, MaxKg = 1.2f, PierChance = 28, BayChance = 14,
                Body = C(44, 120, 128), Belly = C(222, 232, 222), Fin = C(32, 88, 98), Height = 0.14f, Pattern = 1 },
            new FishKind { Name = "Sea bream", Where = "Pier and bay", Price = 17, Power = 1.1f, MinKg = 0.6f, MaxKg = 2.4f, PierChance = 18, BayChance = 14,
                Body = C(214, 132, 122), Belly = C(250, 222, 206), Fin = C(184, 92, 92), Height = 0.23f },
            new FishKind { Name = "Flounder", Where = "Pier and bay", Price = 24, Power = 1.35f, MinKg = 0.8f, MaxKg = 3.5f, PierChance = 10, BayChance = 12,
                Body = C(150, 118, 78), Belly = C(188, 156, 110), Fin = C(118, 90, 58), Height = 0.28f, Pattern = 2 },
            new FishKind { Name = "Sea bass", Where = "Pier (rare) and bay", Price = 38, Power = 1.75f, MinKg = 1.5f, MaxKg = 6, PierChance = 5, BayChance = 16,
                Body = C(98, 116, 104), Belly = C(224, 226, 206), Fin = C(70, 84, 76), Height = 0.18f, Pattern = 3 },
            new FishKind { Name = "Squid", Where = "Pier and bay, only at night", Price = 32, Power = 1.2f, MinKg = 0.5f, MaxKg = 3, PierChance = 20, BayChance = 18, NightOnly = true,
                Body = C(222, 130, 156), Belly = C(246, 190, 202), Fin = C(190, 96, 128) },
            new FishKind { Name = "Red snapper", Where = "Bay", Price = 60, Power = 2.1f, MinKg = 2, MaxKg = 8, BayChance = 14,
                Body = C(212, 66, 58), Belly = C(250, 186, 166), Fin = C(166, 40, 44), Height = 0.22f },
            new FishKind { Name = "Barracuda", Where = "Bay", Price = 95, Power = 2.7f, MinKg = 4, MaxKg = 16, BayChance = 8,
                Body = C(90, 122, 142), Belly = C(220, 232, 234), Fin = C(52, 76, 94), Height = 0.10f, Pattern = 1 },
            new FishKind { Name = "Bluefin tuna", Where = "Bay (rare)", Price = 210, Power = 3.4f, MinKg = 40, MaxKg = 180, BayChance = 3,
                Body = C(32, 62, 112), Belly = C(206, 218, 226), Fin = C(238, 190, 70), Height = 0.20f },
            new FishKind { Name = "Harbour King", Where = "Bubbling water in the bay, after 6 pm", Price = 700, Power = 4.1f, MinKg = 120, MaxKg = 260, BayChance = 7, NightOnly = true, HotspotOnly = true,
                Body = C(86, 70, 104), Belly = C(226, 184, 120), Fin = C(232, 170, 64), Height = 0.27f, Pattern = 2 },
            new FishKind { Name = "Old boot", Where = "", Price = 1, Power = 0.3f, MinKg = 0.8f, MaxKg = 1.2f, PierChance = 5, BayChance = 2, Junk = true },
            new FishKind { Name = "Lost purse", Where = "", Price = 45, Power = 0.3f, MinKg = 0.3f, MaxKg = 0.6f, PierChance = 2, BayChance = 3, Junk = true }
        };

        // Upgrades. The first entry is what you start with.
        public static readonly string[] RodNames = { "Old rod", "Bamboo rod", "Steel rod", "Master rod" };
        public static readonly int[] RodCost = { 0, 60, 240, 700 };
        public static readonly float[] ReelSpeed = { 1, 1.3f, 1.7f, 2.2f };
        public static readonly float[] CastRange = { 150, 180, 215, 250 };

        public static readonly string[] LineNames = { "Worn line", "Strong line", "Braided line", "Steel line" };
        public static readonly int[] LineCost = { 0, 45, 200, 600 };
        public static readonly float[] LineStrength = { 1, 1.4f, 1.9f, 2.5f };

        public static readonly string[] BagNames = { "Small bag", "Canvas bag", "Big crate", "Ice box" };
        public static readonly int[] BagCost = { 0, 40, 150, 420 };
        public static readonly int[] BagSize = { 8, 14, 22, 34 };

        public const int BoatCost = 250, SmokehouseCost = 600;
        public const int RackSize = 12;
        public const float SmokeHours = 6, SmokeBonus = 1.8f, FavouriteBonus = 2;

        public const float SecondsPerHour = 21, WakeHour = 6, LatestHour = 26; // 26 = 2 am
        public const float WalkSpeed = 175, BoatSpeed = 250;

        // The fight
        public const float Reel = 40;          // pixels per second against a tiny fish
        public const float HookTime = 0.95f;   // seconds to react to a bite
        public const float WarnTime = 0.45f;   // splash before the fish pulls
        public const float SlackTime = 2.4f;   // how long a loose line stays hooked
    }
}
