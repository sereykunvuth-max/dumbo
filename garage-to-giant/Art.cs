// The pixel art: people, bugs, furniture and the two places. Everything is original and made in code.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace GarageToGiant
{
    public static class Art
    {
        static int C(int rgb) { return Pix.C(rgb); }
        public static readonly int Line = C(0x231F3F), Wood = C(0xDDE1F2), WoodDark = C(0x565D8C), WoodLight = C(0xFFFFFF);

        // -------------------------------------------------------------- people

        static readonly string[] Front = {
            "................",
            ".....KKKKKK.....",
            "....KHHGGHHK....",
            "...KHHGGHHHHK...",
            "...KHHHHHHHHK...",
            "...KHSSHHSSHK...",
            "...KHSSSSSSHK...",
            "...KSESSSSESK...",
            "...KSESSSSESK...",
            "...KsSSSSSSsK...",
            "....KsSmmSsK....",
            ".....KssssK.....",
            "....KTtsstTK....",
            "...KTTTttTTTK...",
            "..KTTTTLLTTTTK..",
            "..KTKTTTTTTKTK..",
            "..KTKTTTTTTKTK..",
            "..KTKTTTTTTKTK..",
            "..KtKTttttTKtK..",
            "..KSKTttttTKSK..",
            "...KKttttttKK..." };
        static readonly string[] Back = {
            "................",
            ".....KKKKKK.....",
            "....KHHGGHHK....",
            "...KHHGGHHHHK...",
            "...KHHHHHHHHK...",
            "...KHHHHHHHHK...",
            "...KHHHHHHHHK...",
            "...KHHHHHHHHK...",
            "...KhHHHHHHhK...",
            "...KshhhhhhsK...",
            "....KssssssK....",
            ".....KssssK.....",
            "....KTTTTTTK....",
            "...KTttttttTK...",
            "..KTTTttttTTTK..",
            "..KTKTTttTTKTK..",
            "..KTKTTTTTTKTK..",
            "..KTKTTTTTTKTK..",
            "..KtKTTTTTTKtK..",
            "..KSKTTTTTTKSK..",
            "...KKttttttKK..." };
        static readonly string[] Side = {
            "................",
            ".....KKKKKK.....",
            "....KHHGGHHK....",
            "...KHHGGHHHHK...",
            "...KHHHHHHHHK...",
            "...KHHHHHSSSK...",
            "...KHHHSSSSSK...",
            "...KHHsSSSESK...",
            "...KhHsSSSESSK..",
            "...KhhSSSSSSK...",
            "....KhSSSSmK....",
            ".....KssssK.....",
            ".....KTTtTK.....",
            "....KTTTTTTK....",
            "....KTTTTTTK....",
            "....KTTKTKTK....",
            "....KTTKTKTK....",
            "....KTTKTKTK....",
            "....KTTKtKtK....",
            "....KttKSKtK....",
            "....KttKKttK...." };
        static readonly string[][] LegsFront = {
            new[] { "....KPPPPPPK....", "....KPPppPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KBBKKBBK....", "....KKKKKKKK...." },
            new[] { "....KPPPPPPK....", "....KPPppPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KBBKKPPK....", "....KKKKKPPK....", "........KBBK....", "........KKKK...." },
            new[] { "....KPPPPPPK....", "....KPPppPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKPPK....", "....KPPKKBBK....", "....KPPKKKKK....", "....KBBK........", "....KKKK........" } };
        static readonly string[][] LegsSide = {
            new[] { "....KPPPPPPK....", "....KPPPPPPK....", ".....KPPpPK.....", ".....KPPpPK.....", ".....KPPpPK.....", ".....KPPpPK.....", ".....KPPpPK.....", ".....KBBBBBK....", ".....KKKKKKK...." },
            new[] { "....KPPPPPPK....", "....KPPPPPPK....", "....KPPKpPPK....", "...KPPK.KPPK....", "...KPPK.KPPK....", "..KPPK...KPPK...", "..KBBK...KPPK...", "..KKKK...KBBBK..", ".........KKKKK.." },
            new[] { "....KPPPPPPK....", "....KPPPPPPK....", ".....KPpPPK.....", ".....KPpPPK.....", "....KppKPPK.....", "...KBBKKPPK.....", "...KKKKKPPK.....", "......KBBBBK....", "......KKKKKK...." } };

        static readonly Dictionary<int, Pix> people = new Dictionary<int, Pix>();
        public const int PersonW = 20, PersonH = 40, FootY = 37; // feet are at (10, FootY)

        // face: 0 up, 1 down, 2 left, 3 right. step: 0 standing, 1 and 2 walking.
        public static Pix Person(int id, Look look, int face, int step, bool blink)
        {
            int key = id * 1000 + face * 100 + step * 10 + (blink ? 1 : 0); Pix p;
            if (people.TryGetValue(key, out p)) return p;
            int skin = C(look.Skin), hair = C(look.Hair), shirt = C(look.Shirt), pants = C(look.Pants);
            var cs = new Dictionary<char, int> {
                { 'K', Line }, { 'H', hair }, { 'G', Pix.Light(hair, 0.35f) }, { 'h', Pix.Dark(hair, 0.35f) }, { 'S', skin }, { 's', Pix.Dark(skin, 0.22f) }, { 'C', Pix.Mix(skin, C(0xF0605A), 0.4f) },
                { 'W', blink ? Pix.Dark(skin, 0.22f) : C(0xFFFFFF) }, { 'E', blink ? Pix.Dark(skin, 0.5f) : Line }, { 'm', Pix.Dark(skin, 0.45f) },
                { 'T', shirt }, { 't', Pix.Dark(shirt, 0.28f) }, { 'P', pants }, { 'p', Pix.Dark(pants, 0.3f) }, { 'B', C(0xF1F2FF) }, { 'L', Pix.Light(shirt, 0.6f) } };
            bool side = face >= 2;
            var top = Pix.Art(face == 0 ? Back : side ? Side : Front, cs); var legs = Pix.Art((side ? LegsSide : LegsFront)[step], cs);
            p = new Pix(PersonW, PersonH);
            int oy = 8 - (step > 0 && !side ? 1 : step == 1 ? 1 : 0);
            p.Blit(legs, 2, oy + 21); p.Blit(top, 2, oy);
            Faces.Small(p, look, face, 2, oy, blink);
            if (face == 2) { var f = new Pix(PersonW, PersonH); f.Blit(p, 0, 0, true, PersonH); p = f; }
            return people[key] = p;
        }

        public static void Chair(Pix p, int x, int y, bool comfy, bool front) // x, y: where the sitter's feet are
        {
            int c = comfy ? C(0xD9524E) : C(0x5F7FA8), d = Pix.Dark(c, 0.3f);
            if (!front)
            {
                p.OvalA(x, y - 1, 9, 3, Line, 0.3f);
                p.Rect(x - 1, y - 8, 2, 6, C(0x4B4358)); p.Rect(x - 6, y - 3, 12, 2, C(0x4B4358)); p.Dot(x - 7, y - 1, Line); p.Dot(x + 6, y - 1, Line); p.Dot(x, y, Line);
                p.Soft(x - 8, y - 13, 16, 6, d, Line);
            }
            else p.Soft(x - 8, y - (comfy ? 22 : 18), 16, comfy ? 14 : 10, c, Line);
        }

        // ---------------------------------------------------------------- bugs

        static readonly string[][] BugArt = {
            new[] { "..K.....K..", "...KkKkK...", "..KWKkKWK..", "K.KRRKRRK.K", ".KRQRKRRRK.", "K.KRRKRQK.K", ".KRRRKRRRK.", "K.KRRKRRK.K", "...KKKKK..." },
            new[] { ".K.......K.", "..KKkKkKK..", ".KKWKkKWKK.", "..KRRKRRK..", "KKRQRKRRRKK", "..KRRKRQK..", "KKRRRKRRRKK", "..KRRKRRK..", ".K.KKKKK.K." },
            new[] { "KK...K...KK", "KRRK.K.KRRK", "KRQRKkKRQRK", "KRRRKWKRRRK", ".KSRKkKRSK.", "..KKKWKKK..", ".KSRKkKRSK.", ".KRK.K.KRK.", "..K.....K.." },
            new[] { "...K...K...", "..KRK.KRK..", "..KRRKRRK..", "..KSRkRSK..", "..KRQWQRK..", "...KKkKK...", "..KSRWRSK..", "...KRKRK...", "....K.K...." },
            new[] { "...........", "........K.K", ".......KKKK", ".KK.KK.KRRK", "KRRKSSKRRWK", "KRQKSSKRRKK", "KRRKSSKRRRK", ".KKKKKKKKK.", ".K.K.K.K.K." },
            new[] { "........K.K", "....KK.KKKK", "...KSSKKRRK", ".KKKSSKRRWK", "KRRKSSKRRKK", "KRQKSSKRRRK", "KRRK.K.KRRK", ".KKK...KKK.", ".K.K...K.K." },
            new[] { "..KKKK.....", ".KRRRRK.K.K", "KRRKKRRKK.K", "KRKQQKRKSWK", "KRKQKKRKSSK", "KRRKRRRKSSK", ".KRRRRKSSSK", "KSSSSSSSSK.", ".KKKKKKKK.." },
            new[] { "..KKKK.....", ".KRRRRK..K.", "KRRKKRRKKK.", "KRKQQKRKSWK", "KRKQKKRKSSK", "KRRKRRRKSSK", ".KRRRRKSSK.", ".KSSSSSSSSK", "..KKKKKKKK." } };
        static readonly Pix[] bugs = new Pix[Daily.Bugs.Length * 2];
        public static Pix Bug(int look, int step)
        {
            int k = look * 2 + step;
            if (bugs[k] == null) { var b = Daily.Bugs[look]; int c = b.Color; bugs[k] = Pix.Art(BugArt[b.Shape * 2 + step], new Dictionary<char, int> { { 'K', Line }, { 'k', C(0x5D4468) }, { 'W', C(0xFFFFFF) }, { 'R', c }, { 'S', b.Second }, { 'Q', Pix.Light(c, 0.5f) } }); }
            return bugs[k];
        }

        // ----------------------------------------------------------- furniture

        public static void Desk(Pix p, int x, int y, int computer, bool on, float clock, int seed)
        {
            p.RectA(x + 1, y + 23, 48, 4, Line, 0.28f);
            p.Rect(x + 1, y + 14, 5, 12, Line); p.Rect(x + 2, y + 14, 3, 11, WoodDark); p.Rect(x + 42, y + 14, 5, 12, Line); p.Rect(x + 43, y + 14, 3, 11, WoodDark);
            p.Rect(x + 29, y + 15, 14, 9, Line); p.Rect(x + 30, y + 16, 12, 7, Pix.Dark(Wood, 0.12f)); p.Rect(x + 30, y + 19, 12, 1, WoodDark); p.Dot(x + 36, y + 17, Pix.C(0xFFE08A)); p.Dot(x + 36, y + 21, Pix.C(0xFFE08A));
            p.Rect(x, y, 48, 16, Line); p.Rect(x + 1, y + 1, 46, 11, Wood); p.Rect(x + 1, y + 1, 46, 1, WoodLight); p.Rect(x + 1, y + 12, 46, 3, WoodDark);
            for (int i = 0; i < 46; i++) { float t = (float)(0.5 + 0.5 * Math.Sin(i * 0.09 - clock * 1.6 + seed)); p.Dot(x + 1 + i, y + 14, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), t)); }
            int grey = C(0x4E4A64), lite = C(0xD8D5E4);
            if (computer == 0) // laptop
            {
                Monitor(p, x + 15, y - 7, 18, 12, grey, on, clock, seed); p.Rect(x + 13, y + 5, 22, 5, Line); p.Rect(x + 14, y + 5, 20, 4, C(0x8E8AA6)); p.Rect(x + 16, y + 6, 16, 2, C(0x68647F));
            }
            else
            {
                p.Rect(x + 21, y + 1, 6, 3, Line); p.Rect(x + 18, y + 3, 12, 2, Line);
                if (computer == 1) Monitor(p, x + 13, y - 14, 22, 16, lite, on, clock, seed);
                if (computer == 2) { Monitor(p, x + 9, y - 16, 30, 18, grey, on, clock, seed); }
                if (computer == 3) { Monitor(p, x + 1, y - 16, 23, 18, grey, on, clock, seed); Monitor(p, x + 24, y - 16, 23, 18, grey, on, clock, seed + 5); }
                p.Rect(x + 15, y + 7, 18, 4, Line); p.Rect(x + 16, y + 7, 16, 3, computer == 3 ? C(0xF79AC0) : lite); for (int i = 0; i < 5; i++) p.Dot(x + 17 + i * 3, y + 8, C(0x8E8AA6));
            }
            if (seed % 2 == 0) { p.Rect(x + 38, y + 4, 6, 6, Line); p.Rect(x + 39, y + 4, 4, 5, C(0xF0605A)); p.Rect(x + 39, y + 4, 4, 1, C(0x5A3426)); p.Dot(x + 44, y + 6, Line); }
            else { p.Rect(x + 38, y + 5, 7, 5, C(0xFFFBEA)); p.Rect(x + 39, y + 6, 5, 1, C(0xB9B2C8)); p.Rect(x + 39, y + 8, 4, 1, C(0xB9B2C8)); }
            if (computer < 3) { p.Rect(x + 4, y + 4, 6, 6, Line); p.Rect(x + 5, y + 4, 4, 5, C(0xF6D06A)); p.Dot(x + 5, y + 2, C(0x6CC7F2)); p.Dot(x + 7, y + 1, C(0xF0605A)); p.Dot(x + 5, y + 3, C(0x6CC7F2)); p.Rect(x + 7, y + 2, 1, 2, C(0xF0605A)); }
        }

        static void Monitor(Pix p, int x, int y, int w, int h, int c, bool on, float clock, int seed)
        {
            p.Rect(x + 1, y, w - 2, h, Line); p.Rect(x, y + 1, w, h - 2, Line); p.Rect(x + 1, y + 1, w - 2, h - 2, c); p.Rect(x + 1, y + 1, w - 2, 1, Pix.Light(c, 0.4f));
            p.Rect(x + 3, y + 2, w - 6, h - 5, on ? C(0x1F2A4A) : C(0x2E2A40));
            if (!on) { p.Line(x + 4, y + h - 5, x + 8, y + 3, C(0x453F5C)); return; }
            int[] ink = { C(0x7BE08A), C(0x6CC7F2), C(0xF79AC0), C(0xFFCB47) };
            int scroll = (int)(clock * 3) + seed * 7;
            for (int i = 0; i < (h - 6) / 2; i++) { int r = (scroll + i) * 7919 & 1023; p.Rect(x + 4 + r % 3 * 2, y + 3 + i * 2, Math.Min(3 + r / 8 % 8, w - 9 - r % 3 * 2), 1, ink[r % 4]); }
        }

        public static void Couch(Pix p, int x, int y, bool office)
        {
            int c = office ? C(0x2F9C9C) : C(0x6A5ACB), d = Pix.Dark(c, 0.25f), l = Pix.Light(c, 0.25f);
            p.RectA(x + 1, y + 24, 53, 4, Line, 0.28f);
            p.Rect(x + 3, y + 23, 4, 4, Line); p.Rect(x + 45, y + 23, 4, 4, Line);
            p.Soft(x + 2, y - 4, 48, 18, c, Line); p.Rect(x + 25, y - 2, 1, 12, d); for (int i = 0; i < 2; i++) p.Dot(x + 14 + i * 24, y + 3, d);
            p.Soft(x + 6, y + 9, 40, 9, l, Line); p.Rect(x + 26, y + 10, 1, 7, d); p.Rect(x + 6, y + 17, 40, 7, Line); p.Rect(x + 7, y + 18, 38, 5, d);
            p.Soft(x, y + 4, 8, 20, c, Line); p.Soft(x + 44, y + 4, 8, 20, c, Line);
            p.Soft(x + 9, y + 3, 11, 9, office ? C(0xFFB938) : C(0xFF7AB8), Line); // cushion
            if (!office) { p.Rect(x + 30, y + 10, 15, 9, Line); for (int i = 0; i < 13; i++) for (int j = 0; j < 8; j++) p.Dot(x + 31 + i, y + 10 + j, (i / 3 + j / 3) % 2 == 0 ? C(0x5CE1E6) : C(0x2E3566)); }
        }

        public static void Coffee(Pix p, int x, int y, bool ready, float clock) // x: middle, y: bottom
        {
            p.RectA(x - 10, y - 2, 23, 4, Line, 0.28f); p.Box(x - 11, y - 16, 22, 17, Wood, Line); p.Rect(x - 10, y - 15, 20, 3, WoodLight); p.Rect(x, y - 11, 1, 10, WoodDark); p.Dot(x - 3, y - 7, C(0xFFE08A)); p.Dot(x + 3, y - 7, C(0xFFE08A));
            p.Soft(x - 8, y - 33, 15, 19, C(0xD9524E), Line); p.Rect(x - 6, y - 25, 11, 8, C(0x42293A)); p.Rect(x - 4, y - 31, 7, 3, C(0xFFE8BE)); p.Dot(x + 5, y - 28, ready ? C(0x7BE08A) : C(0xFFCB47));
            p.Rect(x - 3, y - 22, 6, 5, C(0xBFE3EE)); if (ready) p.Rect(x - 3, y - 20, 6, 3, C(0x6B3A24)); p.Dot(x + 3, y - 20, C(0xBFE3EE)); p.Rect(x - 1, y - 25, 2, 2, C(0x8E8AA6));
            if (ready) for (int i = 0; i < 3; i++) { float t = (clock * 0.5f + i / 3f) % 1; p.DotA(x + (int)(Math.Sin(clock * 3 + i) * 2), y - 34 - (int)(t * 12), C(0xFFFFFF), 0.8f * (1 - t)); }
        }

        public static void Server(Pix p, int x, int y, float clock)
        {
            p.RectA(x - 9, y - 2, 21, 4, Line, 0.28f); p.Soft(x - 10, y - 38, 20, 39, C(0x4E4A64), Line);
            for (int i = 0; i < 5; i++)
            {
                p.Rect(x - 7, y - 35 + i * 7, 14, 5, C(0x2E2A40)); p.Rect(x - 6, y - 34 + i * 7, 6, 1, C(0x68647F)); p.Rect(x - 6, y - 32 + i * 7, 6, 1, C(0x68647F));
                bool a = Math.Sin(clock * (3 + i) + i * 2) > 0; p.Dot(x + 2, y - 33 + i * 7, a ? C(0x7BE08A) : C(0x3F7A50)); p.Dot(x + 4, y - 33 + i * 7, !a ? C(0x6CC7F2) : C(0x3A6A86));
            }
        }

        public static void Plant(Pix p, int x, int y)
        {
            p.RectA(x - 7, y - 2, 16, 4, Line, 0.28f);
            int g = C(0x4C9A54), l = C(0x86CC62), d = C(0x2F6B4C); int[] ax = { -10, -7, -2, 3, 8, 10, -5, 5 }, ay = { -22, -31, -37, -36, -29, -20, -18, -19 };
            for (int i = 0; i < 8; i++) { p.Line(x, y - 11, x + ax[i], y + ay[i], d); p.Oval(x + ax[i], y + ay[i], 3.4f, 4.4f, Line); p.Oval(x + ax[i], y + ay[i], 2.4f, 3.4f, i % 2 == 0 ? g : Pix.Light(g, 0.15f)); p.Line(x + ax[i] - 1, y + ay[i] - 2, x + ax[i], y + ay[i] + 1, l); }
            p.Soft(x - 7, y - 13, 14, 14, C(0xD97B4A), Line); p.Rect(x - 7, y - 11, 14, 2, C(0xF2A56C)); p.Rect(x - 5, y - 13, 10, 1, C(0x5A3426));
        }

        public static void Zapper(Pix p, int x, int y, float clock, bool zap)
        {
            p.RectA(x - 5, y - 2, 13, 4, Line, 0.28f); p.Rect(x - 1, y - 14, 3, 14, Line); p.Rect(x, y - 14, 1, 13, C(0x8E8AA6)); p.Rect(x - 5, y - 1, 11, 2, Line);
            p.Soft(x - 6, y - 31, 13, 18, C(0x4E4A64), Line); int blue = zap ? C(0xFFFFFF) : Math.Sin(clock * 20) > -0.8 ? C(0x9AD8FF) : C(0x6CA8E8);
            p.Rect(x - 4, y - 28, 9, 12, C(0x2E2A5C)); for (int i = 0; i < 3; i++) p.Rect(x - 3 + i * 3, y - 27, 1, 10, blue);
        }

        public static void Board(Pix p, int x, int y) // on the wall
        {
            p.Box(x, y, 58, 30, C(0xFAF7F0), C(0x6E6880)); p.Rect(x + 6, y + 5, 20, 1, C(0x3F82D6)); p.Rect(x + 6, y + 8, 14, 1, C(0x3F82D6)); p.Rect(x + 6, y + 11, 17, 1, C(0x3F82D6));
            p.Line(x + 32, y + 22, x + 38, y + 15, C(0xDB554F)); p.Line(x + 38, y + 15, x + 43, y + 18, C(0xDB554F)); p.Line(x + 43, y + 18, x + 52, y + 6, C(0xDB554F)); p.Line(x + 52, y + 6, x + 48, y + 6, C(0xDB554F)); p.Line(x + 52, y + 6, x + 52, y + 10, C(0xDB554F));
            p.Frame(x + 7, y + 16, 9, 8, C(0x5FA05C)); p.Line(x + 16, y + 20, x + 20, y + 20, C(0x5FA05C)); p.Rect(x + 21, y + 17, 6, 6, C(0xFFCB47)); p.Rect(x + 4, y + 29, 50, 2, C(0x8E8AA6));
        }

        public static void Arcade(Pix p, int x, int y, float clock)
        {
            p.RectA(x - 11, y - 2, 25, 4, Line, 0.28f); p.Soft(x - 12, y - 46, 24, 47, C(0x7A4FC0), Line); p.Rect(x - 10, y - 44, 20, 7, C(0xFFCB47)); p.TextC("GO!", x, y - 43, C(0xB03A5B));
            p.Rect(x - 9, y - 35, 18, 14, Line); p.Rect(x - 8, y - 34, 16, 12, C(0x1F2A4A)); int t = (int)(clock * 6);
            for (int i = 0; i < 4; i++) p.Rect(x - 6 + i * 4, y - 32 + (t / 4 + i) % 2, 2, 2, C(0xF79AC0)); p.Rect(x - 7 + (t % 24 < 12 ? t % 12 : 11 - t % 12), y - 25, 4, 1, C(0x7BE08A)); p.Dot(x - 5 + t % 9, y - 30 + t % 6, C(0xFFFFFF));
            p.Rect(x - 11, y - 20, 22, 5, C(0x4E3488)); p.Rect(x - 7, y - 22, 1, 4, Line); p.Dot(x - 7, y - 23, C(0xF0605A)); p.Dot(x + 2, y - 18, C(0xF0605A)); p.Dot(x + 5, y - 18, C(0x6CC7F2)); p.Rect(x - 5, y - 11, 10, 8, C(0x4E3488)); p.Rect(x - 1, y - 9, 2, 3, C(0xFFCB47));
        }

        public static void Cooler(Pix p, int x, int y, float clock)
        {
            p.RectA(x - 6, y - 2, 15, 4, Line, 0.28f); p.Soft(x - 7, y - 20, 14, 21, C(0xF2EFF7), Line); p.Rect(x - 4, y - 14, 8, 6, C(0x8E8AA6)); p.Dot(x - 2, y - 13, C(0x6CC7F2)); p.Dot(x + 2, y - 13, C(0xF0605A));
            p.Soft(x - 6, y - 35, 12, 16, C(0x8FD6F2), Line); p.Rect(x - 4, y - 33, 2, 10, C(0xD6F2FC)); int b = (int)(clock * 7) % 12; p.Dot(x + 2, y - 22 - b, C(0xFFFFFF));
        }

        public static void Table(Pix p, int x, int y)
        {
            p.RectA(x + 2, y + 23, 84, 4, Line, 0.28f); p.Rect(x + 5, y + 15, 4, 11, Line); p.Rect(x + 75, y + 15, 4, 11, Line);
            p.Soft(x, y - 2, 84, 20, Wood, Line); p.Rect(x + 1, y + 13, 82, 4, WoodDark); p.Rect(x + 2, y - 1, 80, 1, WoodLight);
            p.Rect(x + 12, y + 3, 9, 6, C(0xFFFBEA)); p.Rect(x + 14, y + 5, 5, 1, C(0xB9B2C8)); p.Rect(x + 60, y + 2, 12, 8, C(0x8E8AA6)); p.Rect(x + 61, y + 3, 10, 6, C(0x4E4A64));
            p.Oval(x + 40, y + 5, 7, 4, Line); p.Oval(x + 40, y + 5, 6, 3, C(0xFFE8BE)); p.Dot(x + 37, y + 4, C(0xD98A4A)); p.Dot(x + 41, y + 5, C(0xF79AC0)); p.Dot(x + 39, y + 6, C(0xD98A4A)); p.Dot(x + 43, y + 4, C(0xD98A4A));
        }

        // ------------------------------------------------------------ outdoors

        // City trees: tall, neat crowns with flat bands of light. Every third one is in blossom.
        static readonly int[,] Crowns = { { 0x1C5A63, 0x2A8276, 0x4DB58F, 0x9BE3B4 }, { 0x7A3A78, 0xB9588F, 0xEC8FB0, 0xFFD0DC }, { 0x245068, 0x35748A, 0x5BAAA8, 0xA9E2D0 } };
        public static void Tree(Pix p, int x, int y, int seed, float size) // x, y: bottom of the trunk
        {
            int k = seed % 3; Func<int, int> col = i => C(Crowns[k, i]); float rx = 14 * size, ry = 23 * size; int cy = y - 14 - (int)ry;
            p.OvalA(x + 5, y, 15 * size, 4 * size, Line, 0.3f);
            p.Rect(x - 6, y - 2, 13, 4, Line); p.Rect(x - 5, y - 2, 11, 2, C(0x8C86A0)); p.Rect(x - 3, y - 20, 6, 19, Line); p.Rect(x - 2, y - 20, 4, 18, C(0x6E5266)); p.Rect(x - 2, y - 20, 1, 18, C(0x96758A));
            for (int j = (int)-ry - 1; j <= ry + 1; j++)
            {
                Func<float, float, int> half = (a, b) => { double v = Math.Abs(j / b); return v >= 1 ? -1 : (int)(a * Math.Pow(1 - Math.Pow(v, 2.6), 1 / 2.6)); };
                int o = half(rx + 1.5f, ry + 1.5f), h = half(rx, ry); if (o >= 0) p.Rect(x - o, cy + j, o * 2 + 1, 1, Line); if (h < 0) continue;
                for (int i = -h; i <= h; i++)
                {
                    float light = -i / rx * 0.62f - j / ry * 0.6f + 0.13f * (float)Math.Sin(i * 0.9 + j * 0.45 + seed) + 0.1f * (float)Math.Sin(j * 0.8 - i * 0.3 + seed * 2);
                    p.Dot(x + i, cy + j, col(light > 0.62f ? 3 : light > 0.14f ? 2 : light > -0.4f ? 1 : 0));
                }
            }
            if (k == 1) { var r = new Random(seed); for (int i = 0; i < 9; i++) { int a = x - 17 + r.Next(36), b = y - 4 + r.Next(9); p.Rect(a, b, 2, 1, C(0xFFC2D4)); } } // petals
        }

        // A clipped hedge.
        static void Bush(Pix p, int x, int y, int seed)
        {
            p.OvalA(x + 2, y, 13, 3, Line, 0.3f); p.Soft(x - 12, y - 13, 24, 14, C(0x2A8276), Line); p.Rect(x - 11, y - 12, 22, 4, C(0x4DB58F)); p.Rect(x - 10, y - 12, 20, 1, C(0x9BE3B4)); p.Rect(x - 11, y - 3, 22, 3, C(0x1C5A63));
            for (int i = 0; i < 9; i++) p.Dot(x - 10 + (i * 7 + seed * 3) % 20, y - 7 + i % 3 * 2, C(0x4DB58F));
        }

        public static void GrassField(Pix p, int x, int y, int w, int h, int seed) { Grass(p, x, y, w, h, seed); }
        public static void BrickWall(Pix p, int x, int y, int w, int h, int c) { Bricks(p, x, y, w, h, c); }
        static void Grass(Pix p, int x, int y, int w, int h, int seed)
        {
            // A lawn, mown in stripes
            var r = new Random(seed); int g = C(0x68B58C), d = C(0x5CA882), l = C(0x86CDA0);
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) p.Dot(x + i, y + j, ((x + i + (y + j) * 2) / 36 & 1) == 0 ? g : d);
            for (int i = 0; i < w * h / 260; i++) { int a = x + 2 + r.Next(Math.Max(1, w - 6)), b = y + 3 + r.Next(Math.Max(1, h - 5)); if (i % 14 == 0) { p.Rect(a, b, 2, 2, C(0xF4FAFF)); p.Dot(a, b, C(0xD8E6FF)); } else { p.Dot(a, b, l); p.Dot(a + 1, b - 1, l); } }
        }

        static void Road(Pix p, int w, int y, bool city)
        {
            var r = new Random(4);
            int walk = city ? C(0xBDB3C2) : C(0xCFC3B4); p.Rect(0, y, w, 24, walk);
            for (int x = 0; x < w; x += 24) p.Rect(x, y, 1, 22, Pix.Dark(walk, 0.2f)); p.Rect(0, y + 11, w, 1, Pix.Dark(walk, city ? 0.2f : 0.08f));
            for (int i = 0; i < w / 5; i++) p.Dot(r.Next(w), y + r.Next(21), Pix.Dark(walk, 0.15f));
            p.Rect(0, y, w, 1, Pix.Light(walk, 0.4f)); p.Rect(0, y + 20, w, 2, Pix.Light(walk, 0.5f)); p.Rect(0, y + 22, w, 3, Pix.Dark(walk, 0.4f));
            p.Rect(0, y + 25, w, 60, C(0x625A72)); for (int i = 0; i < w; i++) p.Dot(r.Next(w), y + 25 + r.Next(34), r.Next(2) == 0 ? C(0x574F68) : C(0x71697F));
            for (int x = 8; x < w; x += 40) p.Rect(x, y + 42, 20, 2, C(0xF4DFA0));
        }

        static void Bricks(Pix p, int x, int y, int w, int h, int c)
        {
            p.Rect(x, y, w, h, c); var r = new Random(x + y);
            for (int j = 0; j < h; j += 5) { p.Rect(x, y + j + 4, w, 1, Pix.Dark(c, 0.28f)); for (int i = (j / 5 % 2) * 5; i < w; i += 10) p.Rect(x + i, y + j, 1, Math.Min(4, h - j), Pix.Dark(c, 0.28f)); }
            for (int i = 0; i < w * h / 160; i++) { int a = r.Next(w / 10) * 10, b = r.Next(Math.Max(1, h / 5)); p.RectA(x + a + (b % 2) * 5 + 1, y + b * 5, Math.Min(9, Math.Max(0, w - a - 6)), 4, r.Next(2) == 0 ? C(0xFFF2C8) : Line, 0.12f); }
        }

        // ---------------------------------------------------------- the garage

        public static Pix Garage()
        {
            var p = new Pix(576, 320); var r = new Random(9);
            Grass(p, 0, 0, 576, 262, 3); Road(p, 576, 262, false);
            for (int j = 0; j < 4; j++) { p.Rect(0, 8 + j * 6, 576, 5, Line); p.Rect(0, 8 + j * 6, 576, 4, C(0x5B6390)); p.Rect(0, 8 + j * 6, 576, 1, C(0x8890BE)); } for (int x = 6; x < 576; x += 48) { p.Rect(x, 5, 5, 28, Line); p.Rect(x + 1, 6, 3, 26, C(0x3A4070)); }
            foreach (int x in new[] { 26, 70, 500, 548 }) Tree(p, x, 78 + x % 7 * 4, x, 1); Tree(p, 34, 176, 5, 1.1f); Tree(p, 524, 168, 8, 1.1f);
            Bush(p, 112, 244, 1); Bush(p, 92, 248, 2); Bush(p, 474, 246, 3); Bush(p, 500, 250, 4);
            // Driveway
            p.Rect(254, 232, 84, 32, C(0xB9BDD0)); p.Rect(254, 232, 1, 30, C(0x8C91AC)); p.Rect(337, 232, 1, 30, C(0x8C91AC)); p.Rect(254, 248, 84, 1, C(0x8C91AC)); p.Line(270, 252, 281, 258, C(0x8C91AC)); p.Line(281, 258, 288, 257, C(0x8C91AC));
            // Roof
            p.Rect(116, 26, 344, 26, Line); for (int j = 0; j < 24; j++) p.Rect(117, 27 + j, 342, 1, Pix.Mix(C(0x5B6390), C(0x3E4470), j / 24f)); p.Rect(117, 27, 342, 2, C(0xA9B2E0)); p.Rect(117, 47, 342, 1, C(0x2C3158));
            for (int i = 0; i < 6; i++) { int x = 132 + i * 53; p.Rect(x, 31, 46, 15, Line); for (int j = 0; j < 13; j++) p.Rect(x + 1, 32 + j, 44, 1, Pix.Mix(C(0x3C6FD0), C(0x1F3A86), j / 13f)); for (int k = 1; k < 4; k++) p.Rect(x + k * 11, 32, 1, 13, C(0x9DB9F0)); p.Rect(x + 1, 38, 44, 1, C(0x9DB9F0)); p.Line(x + 4, 36, x + 8, 32, C(0xD6E6FF)); } // solar panels
            // Walls
            p.Rect(122, 50, 332, 190, Line); int wall = C(0x5E6796);
            Bricks(p, 130, 52, 316, 52, wall); foreach (int x in new[] { 130, 212, 350, 440 }) { p.Rect(x, 52, 6, 52, Line); p.Rect(x + (x > 400 ? 1 : 0), 52, 5, 52, C(0x343A63)); p.Rect(x + 1, 52, 1, 52, C(0x6C75A8)); }
            p.Rect(130, 52, 316, 4, C(0x343A63)); p.Rect(130, 56, 316, 1, Line); p.Rect(130, 98, 316, 6, C(0x343A63)); for (int i = 0; i < 316; i++) p.Dot(130 + i, 98, Pix.Mix(C(0x5CE1E6), C(0xE26BFF), i / 316f)); // LED strip
            // Floor
            int f = C(0xAAB0C8); p.Rect(130, 104, 316, 128, f); for (int i = 0; i < 1500; i++) p.Dot(130 + r.Next(316), 104 + r.Next(128), r.Next(2) == 0 ? Pix.Dark(f, 0.08f) : Pix.Light(f, 0.2f));
            for (int x = 130 + 52; x < 446; x += 53) { p.Rect(x, 104, 1, 128, Pix.Dark(f, 0.25f)); p.Rect(x + 1, 104, 1, 128, Pix.Light(f, 0.2f)); } for (int y = 104 + 42; y < 232; y += 43) { p.Rect(130, y, 316, 1, Pix.Dark(f, 0.25f)); p.Rect(130, y + 1, 316, 1, Pix.Light(f, 0.2f)); }
            p.OvalA(366, 196, 20, 8, Line, 0.18f); p.OvalA(372, 198, 11, 4, Line, 0.2f); p.OvalA(340, 210, 5, 2, Line, 0.18f);
            p.Line(394, 150, 402, 158, Pix.Dark(f, 0.3f)); p.Line(402, 158, 400, 166, Pix.Dark(f, 0.3f)); p.Line(402, 158, 410, 160, Pix.Dark(f, 0.3f));
            Rug(p, 142, 122, 68, 42, C(0x2E3566), C(0x5CE1E6), C(0x7A5CF0)); Rug(p, 142, 200, 60, 26, C(0x7A3F78), C(0xFFB0CC), C(0xFF7AB8));
            p.RectA(130, 104, 316, 5, Line, 0.28f); p.RectA(130, 104, 4, 128, Line, 0.18f);
            // On the wall
            Tools(p, 398, 60); Shelf(p, 136, 60); Poster(p, 190, 62, 0); Poster(p, 330, 61, 1);
            for (int i = 0; i < 24; i++) { int x = 138 + i * 13, y = 58 + (int)(3 * Math.Sin(i * 1.05)); if (i > 0) p.Line(x - 13, 58 + (int)(3 * Math.Sin((i - 1) * 1.05)), x, y, Line); }
            // Bottom wall
            foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? 122 : 334, w = s == 0 ? 136 : 120; p.Rect(x, 228, w, 16, Line); p.Rect(x + 1, 229, w - 2, 5, C(0x3A4070)); int c = C(0xE9ECFA); p.Rect(x + 1, 234, w - 2, 9, c); p.Rect(x + 1, 238, w - 2, 1, C(0xA9AFD2)); p.Rect(x + 1, 242, w - 2, 1, C(0xA9AFD2)); }
            p.Rect(130, 226, 128, 2, Pix.Dark(f, 0.2f)); foreach (int x in new[] { 252, 334 }) { p.Rect(x, 222, 7, 23, Line); p.Rect(x + 1, 223, 5, 21, C(0xFFF6D8)); p.Rect(x + 4, 223, 2, 21, C(0xB4B9D8)); }
            p.Rect(259, 228, 75, 4, C(0x8C91AC)); p.Rect(259, 231, 75, 1, Line);
            // Clutter
            Boxes(p, 424, 200); Heater(p, 130, 98); Mailbox(p, 356, 262); Bike(p, 214, 262);
            return p;
        }

        static void Rug(Pix p, int x, int y, int w, int h, int a, int b, int c)
        {
            p.Rect(x, y, w, h, Line); p.Rect(x + 1, y + 1, w - 2, h - 2, a); p.Frame(x + 3, y + 3, w - 6, h - 6, b); p.Frame(x + 5, y + 5, w - 10, h - 10, c);
            for (int i = 0; i < w - 14; i++) { int k = (i + 400) % 24; if (k < 12) for (int j = 0; j < h - 14; j++) if ((i + j) % 24 < 5) p.Dot(x + 7 + i, y + 7 + j, Pix.Mix(a, b, 0.45f)); } // slanted stripes
        }

        static void Tools(Pix p, int x, int y)
        {
            p.Box(x, y, 40, 30, C(0xB98652), Line); for (int j = 0; j < 6; j++) for (int i = 0; i < 9; i++) p.Dot(x + 4 + i * 4, y + 4 + j * 4, C(0x4A5080));
            p.Rect(x + 5, y + 5, 7, 3, C(0xD8D5E4)); p.Rect(x + 8, y + 8, 2, 14, C(0x7A4A2B)); // hammer
            p.Rect(x + 17, y + 6, 3, 10, C(0xB9B2C8)); p.Rect(x + 16, y + 16, 5, 8, C(0xDB554F)); // screwdriver
            p.Line(x + 27, y + 7, x + 33, y + 24, C(0xD8D5E4)); p.Line(x + 28, y + 7, x + 34, y + 24, C(0x8E8AA6)); p.Rect(x + 25, y + 5, 2, 4, C(0xD8D5E4)); p.Rect(x + 29, y + 4, 2, 4, C(0xD8D5E4)); // wrench
        }

        static void Shelf(Pix p, int x, int y)
        {
            for (int k = 0; k < 2; k++) { int b = y + 12 + k * 16; p.Rect(x, b, 48, 3, Line); p.Rect(x + 1, b, 46, 2, C(0x4A5080)); }
            int[] cs = { C(0xDB554F), C(0x3F82D6), C(0xFFCB47), C(0x5FA05C) };
            for (int i = 0; i < 4; i++) { p.Rect(x + 3 + i * 9, y + 4, 8, 8, Line); p.Rect(x + 4 + i * 9, y + 5, 6, 7, C(0xD8D5E4)); p.Rect(x + 4 + i * 9, y + 7, 6, 3, cs[i]); }
            p.Box(x + 2, y + 18, 16, 10, C(0xD3A067), Line); p.Rect(x + 8, y + 19, 4, 8, C(0xE8CFA0)); p.Box(x + 21, y + 20, 12, 8, C(0xC48B52), Line); for (int i = 0; i < 3; i++) { p.Rect(x + 36 + i * 4, y + 18 + i % 2, 3, 10 - i % 2, cs[(i + 1) % 4]); }
        }

        static void Poster(Pix p, int x, int y, int k)
        {
            p.Box(x, y, 18, 24, k == 0 ? C(0x2F4A7F) : C(0xF4B53C), Line);
            if (k == 0) { p.Oval(x + 9, y + 9, 5, 5, C(0xFFE8BE)); p.Dot(x + 7, y + 8, C(0xB4B9D8)); p.Rect(x + 10, y + 10, 2, 2, C(0xB4B9D8)); p.Dot(x + 3, y + 4, C(0xFFFFFF)); p.Dot(x + 15, y + 17, C(0xFFFFFF)); p.Dot(x + 4, y + 16, C(0xFFFFFF)); p.Rect(x + 4, y + 20, 10, 1, C(0xF79AC0)); }
            else { p.Rect(x + 4, y + 13, 10, 5, C(0x3A2238)); p.Rect(x + 7, y + 5, 5, 8, C(0xDB554F)); p.Dot(x + 9, y + 4, C(0xDB554F)); p.Rect(x + 8, y + 7, 2, 2, C(0xFFFFFF)); p.Rect(x + 4, y + 20, 10, 1, C(0x3A2238)); }
        }

        static void Boxes(Pix p, int x, int y)
        {
            p.RectA(x, y + 26, 24, 4, Line, 0.28f); p.Box(x, y + 10, 21, 18, C(0xD3A067), Line); p.Rect(x + 8, y + 11, 5, 16, C(0xE8CFA0)); p.Rect(x + 2, y + 21, 5, 3, C(0x4A5080));
            p.Box(x + 3, y - 4, 16, 15, C(0xC48B52), Line); p.Rect(x + 9, y - 3, 4, 13, C(0xE8CFA0));
        }

        static void Heater(Pix p, int x, int y) { p.Soft(x, y - 14, 14, 44, C(0xE6E1EC), Line); p.Rect(x + 2, y - 12, 2, 38, C(0xFFFFFF)); p.Rect(x + 10, y - 12, 2, 38, C(0xBDB7C8)); p.Rect(x + 4, y + 12, 6, 6, C(0x8E8AA6)); p.Dot(x + 6, y + 14, C(0xF0605A)); p.Rect(x + 4, y - 26, 3, 12, Line); p.Rect(x + 5, y - 26, 1, 12, C(0xD98A4A)); p.RectA(x, y + 30, 16, 3, Line, 0.28f); }

        static void Mailbox(Pix p, int x, int y) { p.OvalA(x + 1, y, 7, 2, Line, 0.3f); p.Rect(x - 1, y - 14, 4, 14, Line); p.Rect(x, y - 14, 2, 13, C(0x4A5080)); p.Soft(x - 8, y - 24, 18, 11, C(0x3F82D6), Line); p.Rect(x - 6, y - 22, 5, 7, C(0x2F62A6)); p.Rect(x + 5, y - 28, 1, 7, Line); p.Rect(x + 6, y - 28, 3, 3, C(0xDB554F)); }

        static void Bike(Pix p, int x, int y)
        {
            p.OvalA(x + 1, y, 18, 2, Line, 0.25f);
            foreach (int s in new[] { -10, 11 }) for (int a = 0; a < 40; a++) { double t = a * Math.PI / 20; p.Dot(x + s + (int)Math.Round(6 * Math.Cos(t)), y - 6 + (int)Math.Round(6 * Math.Sin(t)), Line); p.DotA(x + s + (int)Math.Round(3 * Math.Cos(t)), y - 6 + (int)Math.Round(3 * Math.Sin(t)), C(0xFFFFFF), 0.3f); }
            int c = C(0xE98B55); p.Line(x - 10, y - 6, x - 4, y - 14, c); p.Line(x - 4, y - 14, x + 7, y - 14, c); p.Line(x + 7, y - 14, x, y - 6, c); p.Line(x, y - 6, x - 10, y - 6, c); p.Line(x, y - 6, x - 4, y - 15, c); p.Line(x + 7, y - 16, x + 11, y - 6, c); p.Rect(x - 7, y - 17, 6, 2, Line); p.Rect(x + 5, y - 18, 6, 2, Line);
        }

        // ---------------------------------------------------------- the office

        public static Pix Office(string company)
        {
            var p = new Pix(704, 320); var r = new Random(5);
            Bricks(p, 0, 0, 704, 262, C(0x565E8E)); Road(p, 704, 264, true);
            for (int x = 14; x < 704; x += 62) { p.Rect(x, 6, 30, 26, Line); p.Rect(x + 2, 8, 26, 22, C(0x7FA8C8)); p.Rect(x + 2, 8, 26, 8, C(0xA9CFE2)); p.Rect(x + 14, 8, 2, 22, C(0xE9ECFA)); p.Rect(x - 2, 31, 34, 4, Line); p.Rect(x - 1, 31, 32, 3, C(0xE9ECFA)); }
            // Company sign
            int w = Pix.Width(company) * 2 + 28; int sx = 352 - w / 2; p.Soft(sx, 8, w, 28, C(0x3B3560), Line); p.Frame(sx + 3, 11, w - 6, 22, C(0xF79AC0)); p.Text(company, sx + 14, 15, C(0x9FF3F5), 2);
            // Walls
            p.Rect(34, 42, 636, 210, Line); int wall = C(0xE3E7F6); p.Rect(42, 46, 620, 70, wall); for (int j = 0; j < 52; j++) p.Rect(42, 46 + j, 620, 1, Pix.Mix(C(0xF3F5FF), C(0xCBD1EA), j / 52f));
            p.Rect(42, 46, 620, 4, C(0x343A63)); p.Rect(42, 50, 620, 1, Line); p.Rect(42, 98, 620, 18, C(0x3A4070)); for (int x = 42; x < 662; x += 5) p.Rect(x, 100, 3, 16, C(0x565E98)); // slats
            for (int i = 0; i < 620; i++) { p.Dot(42 + i, 97, Line); int led = Pix.Mix(C(0x5CE1E6), C(0xE26BFF), (float)(0.5 - 0.5 * Math.Cos(i * 0.0101))); p.Dot(42 + i, 98, led); p.Dot(42 + i, 99, led); p.DotA(42 + i, 96, led, 0.5f); }
            // Wooden floor
            int[] planks = { C(0xD3CDD6), C(0xCBC4D0), C(0xDAD5DC), C(0xC4BCCA) };
            for (int y = 116, k = 0; y < 250; y += 7, k++) for (int x = 42 - k * 23 % 52; x < 662; x += 52)
                {
                    int a = Math.Max(42, x), b = Math.Min(662, x + 52); if (b <= a) continue; int c = planks[r.Next(4)]; int h = Math.Min(7, 250 - y);
                    p.Rect(a, y, b - a, h, c); p.Rect(a, y, b - a, 1, Pix.Light(c, 0.18f)); if (h == 7) p.Rect(a, y + 6, b - a, 1, Pix.Dark(c, 0.3f)); p.Rect(b - 1, y, 1, h, Pix.Dark(c, 0.35f));
                    for (int i = 0; i < 2; i++) p.Rect(a + r.Next(Math.Max(1, b - a - 10)), y + 2 + r.Next(3), 5 + r.Next(6), h > 5 ? 1 : 0, Pix.Dark(c, 0.12f));
                }
            Rug(p, 172, 180, 112, 48, C(0x2E3566), C(0x5CE1E6), C(0x7A5CF0)); Rug(p, 66, 200, 76, 40, C(0x7A3F78), C(0xFFB0CC), C(0xFF7AB8));
            p.RectA(42, 116, 620, 5, Line, 0.28f); p.RectA(42, 116, 4, 134, Line, 0.16f);
            // Bookshelf and pictures on the wall
            Books(p, 612, 58); Poster(p, 540, 60, 1); Poster(p, 584, 62, 0);
            // Front wall with a glass door
            foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? 34 : 378, ww = s == 0 ? 308 : 292; p.Rect(x, 246, ww, 19, Line); p.Rect(x + 1, 247, ww - 2, 5, C(0x3A4070)); Bricks(p, x + 1, 252, ww - 2, 12, C(0x6B74A8)); }
            p.Rect(342, 250, 36, 14, C(0x8E8AA6)); p.Rect(342, 250, 36, 1, C(0xB9B2C8)); foreach (int x in new[] { 338, 376 }) { p.Rect(x, 238, 6, 27, Line); p.Rect(x + 1, 239, 4, 25, C(0xE9ECFA)); }
            foreach (int x in new[] { 316, 396 }) { p.Soft(x, 256, 16, 11, C(0xD97B4A), Line); p.Oval(x + 8, 252, 9, 7, Line); p.Oval(x + 8, 252, 8, 6, C(0x2A8276)); p.Oval(x + 6, 250, 4, 3, C(0x6CCB9A)); }
            foreach (int x in new[] { 120, 560 }) { p.OvalA(x + 1, 284, 6, 2, Line, 0.3f); p.Rect(x - 1, 236, 4, 48, Line); p.Rect(x, 236, 2, 47, C(0x4E4A64)); p.Soft(x - 6, 224, 14, 13, C(0xFFE8A8), Line); p.Rect(x - 7, 223, 16, 2, Line); }
            return p;
        }

        static void Books(Pix p, int x, int y)
        {
            p.Box(x, y, 42, 40, C(0x4A5080), Line); int[] cs = { C(0xDB554F), C(0x3F82D6), C(0xFFCB47), C(0x5FA05C), C(0x9A6CDA), C(0xE9ECFA) }; var r = new Random(2);
            for (int k = 0; k < 3; k++) { p.Rect(x + 3, y + 3 + k * 12, 36, 10, C(0x5D3A2C)); int b = x + 4; while (b < x + 34) { int w = 2 + r.Next(3), h = 6 + r.Next(3); if (r.Next(6) > 0) { int c = cs[r.Next(6)]; p.Rect(b, y + 13 + k * 12 - h, w, h, c); p.Dot(b, y + 13 + k * 12 - h + 1, Pix.Light(c, 0.5f)); } b += w + (r.Next(4) == 0 ? 2 : 0); } }
        }
    }
}
