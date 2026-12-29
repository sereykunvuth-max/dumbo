// Everybody's face: what makes each person different, the big portraits, and the small features you see while they walk.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public enum Do { Quiff, Long, Bun, Spikes, Afro, Bald, Cap, Headband, Bob, Beanie, Braids, Undercut, Wavy, Receding }
    public enum Beard { None, Stubble, Goatee, Full, Moustache }

    public class Look
    {
        public string For; // the Id of the person in Town.People
        public int Skin, Hair, Shirt, Pants, Extra;      // Extra: colour of a cap, headband or beanie
        public Do Do; public bool Phones;
        public float Wide = 13, Tall = 15.5f, Jaw = 2.4f, Taper = 0.12f; // the shape of the head
        public int Iris = 0x5A3A28; public float EyeTall = 4, Slant; public int EyeGap = 6; public bool Lashes, Sleepy;
        public float Brow = 1.6f, BrowTilt, BrowLift, OneBrow; public int Nose = 2; // 1 small, 2 middle, 3 wide, 4 long
        public int Mouth; public int Lips;               // 0 smile, 1 grin, 2 smirk, 3 flat, 4 small, 5 gap-tooth grin
        public Beard Beard; public int BeardColor = -1; public int Glasses; // 1 round, 2 square
        public bool Freckles, Mole, Wrinkles, Hoops, Studs, Ring, Clip, Plaster; public int Back = 0x4A5FB0;
    }

    public static class Faces
    {
        static int C(int rgb) { return Pix.C(rgb); }
        const int Pale = 0xFBDDC2, Light = 0xF2C197, Tan = 0xD79B6A, Brown = 0xA96B45, Deep = 0x7A4A35;

        public static readonly Look Player = new Look { Skin = Light, Hair = 0x84502F, Do = Do.Quiff, Shirt = 0x3A7BFF, Pants = 0x2F3F73, Phones = true, Iris = 0x3F8FC0, Brow = 1.8f, Nose = 1, Mouth = 0, Plaster = true, Back = 0x35508F };

        public static readonly Look[] Team = {
            new Look { Skin = Tan, Hair = 0xE4648F, Do = Do.Spikes, Shirt = 0xFFB938, Pants = 0x2F3F73, Wide = 12.5f, Taper = 0.3f, Iris = 0x3FA36B, Slant = 0.35f, Lashes = true, Brow = 1.6f, BrowTilt = 0.35f, Nose = 1, Mouth = 2, Ring = true, Studs = true, Back = 0x7A3F78 },                        // Juno
            new Look { Skin = Pale, Hair = 0xD2CEDA, Do = Do.Bald, Shirt = 0x2FB5A0, Pants = 0x5A6188, Wide = 13.5f, Tall = 16, Jaw = 3, Iris = 0x4F8FD0, EyeTall = 3, Brow = 2.4f, Nose = 3, Mouth = 3, Beard = Beard.Full, Glasses = 1, Wrinkles = true, Back = 0x3F6F78 },                            // Otto
            new Look { Skin = Light, Hair = 0x45B3AE, Do = Do.Bun, Shirt = 0x8F6BF0, Pants = 0x453E63, Wide = 13.5f, Tall = 14.5f, Jaw = 2, Iris = 0xC98A2E, EyeTall = 5, Lashes = true, Brow = 1, BrowLift = 2, Nose = 1, Mouth = 4, Freckles = true, Studs = true, Back = 0xB8608F },                 // Pip
            new Look { Skin = Deep, Hair = 0x2A2333, Do = Do.Long, Shirt = 0xFF6F61, Pants = 0x2F3F73, Wide = 12, Tall = 16, Taper = 0.26f, Iris = 0x3A2418, Slant = 0.3f, Lashes = true, Brow = 1.2f, BrowTilt = 0.25f, Nose = 2, Mouth = 0, Lips = 0xA83A55, Mole = true, Back = 0xC9803F } };      // Bea

        public static readonly Look[] Town = {
            new Look { For = "ama", Skin = Deep, Hair = 0x3A2430, Do = Do.Braids, Extra = 0xFFCB47, Shirt = 0x2FB5A0, Pants = 0x2F3F73, Wide = 13, Tall = 15, EyeTall = 5, Iris = 0x4A2A1A, Lashes = true, Brow = 1.4f, BrowLift = 1, Nose = 3, Mouth = 1, Hoops = true, Back = 0x3F8F6F },                          // Ama
            new Look { For = "leo", Skin = Tan, Hair = 0x3A2A28, Do = Do.Headband, Extra = 0xF0605A, Shirt = 0xF1F2FF, Pants = 0x453E63, Wide = 13, Tall = 16, Jaw = 3.4f, Taper = 0.05f, Iris = 0x5A3A20, Brow = 2.6f, Nose = 4, Mouth = 1, Beard = Beard.Stubble, Back = 0x4F8DC5 },                              // Leo
            new Look { For = "mei", Skin = Pale, Hair = 0x231F33, Do = Do.Bob, Shirt = 0xFFB938, Pants = 0x5A6188, Wide = 13.5f, Tall = 14, Jaw = 2, Iris = 0x2E2430, Slant = 0.25f, Brow = 1, Nose = 1, Mouth = 4, Glasses = 2, Back = 0x6F5FC0 },                                                                    // Mei
            new Look { For = "tomas", Skin = Pale, Hair = 0xA8442E, Do = Do.Undercut, Shirt = 0x453E63, Pants = 0x2F3F73, Wide = 12, Tall = 16.5f, Jaw = 2.8f, Taper = 0.22f, Iris = 0x6F8FA0, EyeTall = 3, Brow = 1.8f, OneBrow = 3, Nose = 4, Mouth = 3, Beard = Beard.Goatee, Back = 0x5F6A78 },                     // Tomas
            new Look { For = "zuri", Skin = Brown, Hair = 0x2E2230, Do = Do.Afro, Shirt = 0xFF6F61, Pants = 0x5A6188, Wide = 12.5f, Tall = 15, Taper = 0.2f, Iris = 0x6A4020, EyeTall = 4.5f, Slant = 0.15f, Lashes = true, Brow = 1.3f, Nose = 3, Mouth = 0, Lips = 0xD0405F, Hoops = true, Back = 0xE0A03F },       // Zuri
            new Look { For = "finn", Skin = Light, Hair = 0xEBBE58, Do = Do.Cap, Extra = 0x3FA36B, Shirt = 0x3A7BFF, Pants = 0x453E63, Wide = 13.5f, Tall = 14.5f, Iris = 0x3F9FD0, EyeTall = 4.5f, Brow = 1.6f, BrowLift = 1, Nose = 1, Mouth = 5, Freckles = true, Back = 0x3F6FA0 },                               // Finn
            new Look { For = "rosa", Skin = Tan, Hair = 0x6B4A5A, Do = Do.Wavy, Shirt = 0x8F6BF0, Pants = 0x2F3F73, Wide = 14, Tall = 15, Jaw = 2.2f, Iris = 0x4A5A30, EyeTall = 3.5f, Brow = 1.4f, Nose = 2, Mouth = 0, Lips = 0xC0303F, Wrinkles = true, Studs = true, Back = 0xA05060 },                           // Rosa
            new Look { For = "kofi", Skin = Deep, Hair = 0x231F2B, Do = Do.Beanie, Extra = 0xE98B2F, Shirt = 0x5A6188, Pants = 0x453E63, Wide = 13.5f, Tall = 15.5f, Jaw = 3.2f, Taper = 0.05f, Iris = 0x3A2418, EyeTall = 3.5f, Brow = 2.2f, Nose = 3, Mouth = 0, Beard = Beard.Full, Glasses = 1, Back = 0x4F5FA0 }, // Kofi
            new Look { For = "nina", Skin = Pale, Hair = 0xD9692F, Do = Do.Wavy, Shirt = 0x2FB5A0, Pants = 0x5A6188, Wide = 12.5f, Tall = 14.5f, Taper = 0.22f, Iris = 0x3FA36B, EyeTall = 5.5f, Lashes = true, Brow = 1.2f, BrowLift = 1, Nose = 1, Mouth = 1, Freckles = true, Clip = true, Back = 0x5FA8C0 },      // Nina
            new Look { For = "hugo", Skin = Light, Hair = 0xB9B5C4, Do = Do.Receding, Shirt = 0x7A5C48, Pants = 0x5A6188, Wide = 14, Tall = 15.5f, Jaw = 3, Taper = 0.02f, Iris = 0x5F7F9F, EyeTall = 3, Sleepy = true, Brow = 2.8f, Nose = 3, Mouth = 3, Beard = Beard.Moustache, Wrinkles = true, Back = 0x6F7F5F } }; // Hugo

        // ----------------------------------------------------- big portraits

        public const int Size = 56;
        const int CX = 28, CY = 28;

        static void Fill(Pix p, int x, int y, Func<float, float, bool> inside, Func<float, float, int> color)
        {
            var m = new bool[Size + 2, Size + 2]; for (int j = 0; j < Size + 2; j++) for (int i = 0; i < Size + 2; i++) m[i, j] = inside(i - 1 - CX, j - 1 - CY);
            for (int j = 1; j <= Size; j++) for (int i = 1; i <= Size; i++)
                    if (m[i, j]) p.Dot(x + i - 1, y + j - 1, color(i - 1 - CX, j - 1 - CY)); else if (m[i - 1, j] || m[i + 1, j] || m[i, j - 1] || m[i, j + 1]) p.Dot(x + i - 1, y + j - 1, Art.Line);
        }

        static float Side(Look k, float v) // half the width of the head at this height
        {
            float t = Math.Abs(v) / k.Tall; if (t >= 1) return -1;
            return v < 0 ? k.Wide * (float)Math.Pow(1 - t * t, 0.45) : k.Wide * (float)Math.Sqrt(1 - Math.Pow(t, k.Jaw)) * (1 - k.Taper * t);
        }
        static bool Ring(Look k, float u, float v, float grow) { float a = u / (k.Wide + grow), b = v / (k.Tall + grow); return a * a + b * b < 1; }
        static bool Blob(float u, float v, float cx, float cy, float rx, float ry) { float a = (u - cx) / rx, b = (v - cy) / ry; return a * a + b * b < 1; }

        public static void Portrait(Pix p, int x, int y, Look k, float clock, bool talking)
        {
            int skin = C(k.Skin), shade = Pix.Mix(skin, C(0x6A2A48), 0.28f), glow = Pix.Mix(skin, C(0xFFFFFF), 0.28f), hair = C(k.Hair), dark = Pix.Mix(hair, C(0x1A1430), 0.4f), lite = Pix.Mix(hair, C(0xFFFFFF), 0.3f), shirt = C(k.Shirt), extra = C(k.Extra);
            var keep = p.P; int back = C(k.Back);
            for (int j = 0; j < Size; j++) for (int i = 0; i < Size; i++) { float d = (i - 14) * (i - 14) + (j - 10) * (j - 10); p.Dot(x + i, y + j, Pix.Mix(Pix.Mix(back, C(0xFFFFFF), 0.25f), Pix.Mix(back, C(0x14183A), 0.55f), Math.Min(1, (int)(d / 260) * 260 / 2300f))); }
            Func<float, float, int> strands = (u, v) => { double s = Math.Sin(u * 1.1 + Math.Sin(v * 0.3) * 1.6); return v < -k.Tall + 4 && u < 3 && s > -0.3 ? lite : s > 0.75 ? lite : s < -0.55 || u > k.Wide - 3 ? dark : hair; };
            Func<float, float, int> curls = (u, v) => { double s = Math.Sin(u * 1.7 + v * 0.6) * Math.Sin(v * 1.6 - u * 0.5); return s > 0.45 && u < 6 ? lite : s < -0.35 ? dark : hair; };

            // Hair behind the head
            float w = k.Wide, h = k.Tall;
            if (k.Do == Do.Long) Fill(p, x, y, (u, v) => Ring(k, u, v, 4) && v < 4 || Math.Abs(u) < w + 4 && v >= 0 && v < 25, strands);
            if (k.Do == Do.Wavy) Fill(p, x, y, (u, v) => Ring(k, u, v, 5) && v < 4 || Math.Abs(u) < w + 4.5f + 1.8f * Math.Sin(v * 0.75) && v >= 0 && v < 19, strands);
            if (k.Do == Do.Bob) Fill(p, x, y, (u, v) => Ring(k, u, v, 4) && v < 2 || Math.Abs(u) < w + 4 + v * 0.08f && v >= 0 && v < 12, strands);
            if (k.Do == Do.Afro) Fill(p, x, y, (u, v) => { double a = Math.Atan2(v + 6, u), r = Math.Sqrt(u * u + (v + 6) * (v + 6)); return r < 20 + 1.3 * Math.Sin(a * 11); }, curls);
            if (k.Do == Do.Bun) Fill(p, x, y, (u, v) => Blob(u, v, 1, -h - 4, 8, 7), strands);
            if (k.Do == Do.Braids) for (int s = -1; s <= 1; s += 2) for (int n = 0; n < 3; n++) { float bx = s * (w - 0.5f + n * 3.2f); int ends = 24 - n * 3; Fill(p, x, y, (u, v) => Math.Abs(u - bx) < 1.6f + 0.5f * Math.Sin(v * 1.6) && v > -8 && v < ends, (u, v) => v > ends - 4 ? extra : Math.Sin(v * 1.6) < -0.2 ? dark : hair); }

            // Clothes and neck
            Fill(p, x, y, (u, v) => v > 17 && Blob(u, v, 0, 31, 24, 14), (u, v) => u > 10 ? Pix.Mix(shirt, C(0x1A1430), 0.3f) : v < 21 && u < 0 ? Pix.Mix(shirt, C(0xFFFFFF), 0.25f) : shirt);
            Fill(p, x, y, (u, v) => Math.Abs(u) < 5.5f && v > 8 && v < 21, (u, v) => v < h + 4 ? shade : skin);
            Fill(p, x, y, (u, v) => { double o = Math.Sqrt(u * u + (v - 15) * (v - 15) * 1.6); return v > 17 && o > 7.4 && o < 11.5; }, (u, v) => Pix.Mix(shirt, C(0x1A1430), 0.18f)); // hood
            foreach (int s in new[] { -4, 4 }) { p.Rect(x + CX + s, y + CY + 24, 1, 4, C(0xF1F2FF)); }

            // Head
            foreach (int s in new[] { -1, 1 }) Fill(p, x, y, (u, v) => Blob(u, v, s * (w + 0.4f), 1.5f, 2.6f, 3.8f), (u, v) => Blob(u, v, s * (w + 0.8f), 1.5f, 1.2f, 2) ? shade : skin);
            Fill(p, x, y, (u, v) => Math.Abs(u) <= Side(k, v), (u, v) => { float e = Side(k, v); return u > e - 3.2f - v * 0.06f || v > h - 2.5f ? shade : u < -e + 4 && v < 2 && v > -9 ? glow : skin; });
            foreach (int s in new[] { -1, 1 }) for (int j = 0; j < 3; j++) for (int i = 0; i < 5; i++) if (!(i % 4 == 0 && j != 1)) p.DotA(x + CX + s * 8 - 2 + i, y + CY + 5 + j, C(0xF0506A), 0.22f);
            if (k.Wrinkles) { for (int i = -5; i <= 5; i++) { p.DotA(x + CX + i, y + CY - 8, shade, 0.7f); if (Math.Abs(i) < 4) p.DotA(x + CX + i, y + CY - 10, shade, 0.5f); } foreach (int s in new[] { -1, 1 }) { p.Dot(x + CX + s * 5, y + CY + 7, shade); p.Dot(x + CX + s * 6, y + CY + 8, shade); p.Dot(x + CX + s * 7, y + CY + 9, shade); p.Dot(x + CX + s * 10, y + CY - 1, shade); p.Dot(x + CX + s * 10, y + CY + 3, shade); } }

            // Eyes and brows
            bool blink = (clock + k.Wide * 3.1f + k.Tall) % 3.7f < 0.12f; float tall = k.EyeTall;
            foreach (int s in new[] { -1, 1 })
            {
                int ex = x + CX + s * k.EyeGap, ey = y + CY + 1; int top = (int)Math.Round(tall / 2 + 0.4), low = (int)Math.Round(tall / 2 - 0.4); if (k.Sleepy) top--;
                Func<int, int> tilt = i => (int)Math.Round(-s * i * k.Slant);
                if (blink) { for (int i = -2; i <= 2; i++) p.Dot(ex + i, ey + 1 - (Math.Abs(i) == 2 ? 1 : 0), Art.Line); }
                else
                {
                    for (int i = -2; i <= 2; i++) { int a = ey - top + tilt(i) + (Math.Abs(i) == 2 ? 1 : 0), b = ey + low - (Math.Abs(i) == 2 ? 1 : 0); for (int q = a; q <= b; q++) p.Dot(ex + i, q, C(0xFFFFFF)); p.Dot(ex + i, a - 1, Art.Line); if (k.Sleepy) p.Dot(ex + i, a - 2, shade); }
                    int ox = (int)(clock * 0.37f + k.Tall) % 5 == 0 ? 1 : 0; for (int q = ey - top + 1; q <= ey + low; q++) { p.Rect(ex - 1 + ox, q, 3, 1, C(k.Iris)); } p.Rect(ex + ox, ey - top + 1, 1, Math.Max(1, top + low - 1), Art.Line); p.Dot(ex - 1 + ox, ey - top + 1, C(0xFFFFFF));
                    if (k.Lashes) { p.Dot(ex + s * 3, ey - top - 1 + tilt(s * 3), Art.Line); p.Dot(ex + s * 3, ey - top + tilt(s * 3), Art.Line); p.Dot(ex + s * 4, ey - top - 2 + tilt(s * 3), Art.Line); }
                }
                float lift = k.BrowLift + (s > 0 ? k.OneBrow : 0); int brow = k.Do == Do.Bald || k.Do == Do.Receding ? Pix.Mix(hair, C(0x6A6478), 0.3f) : dark;
                for (int i = -3; i <= 3; i++) for (int q = 0; q < Math.Round(k.Brow); q++) if (!(Math.Abs(i) == 3 && q > 0)) p.Dot(ex + i, (int)Math.Round(ey - 6 - lift - s * i * k.BrowTilt + (Math.Abs(i) == 3 ? 0.6 : 0)) + q, brow);
            }

            // Nose
            int nx = x + CX, ny = y + CY + 6;
            if (k.Nose == 1) { p.Rect(nx - 1, ny - 1, 2, 1, shade); p.Dot(nx - 1, ny - 2, glow); }
            if (k.Nose == 2) { p.Rect(nx - 1, ny, 3, 1, shade); p.Dot(nx + 1, ny - 1, shade); p.Rect(nx - 1, ny - 3, 1, 2, glow); }
            if (k.Nose == 3) { p.Rect(nx - 3, ny, 7, 1, shade); p.Dot(nx - 3, ny - 1, shade); p.Dot(nx + 3, ny - 1, shade); p.Rect(nx - 1, ny - 3, 2, 2, glow); }
            if (k.Nose == 4) { for (int q = -6; q <= 0; q++) p.Dot(nx + 1 + (q > -3 ? 1 : 0), ny + q, shade); p.Rect(nx - 1, ny + 1, 3, 1, shade); p.Rect(nx, ny - 4, 1, 4, glow); }
            if (k.Ring) { p.Dot(nx + 2, ny, C(0xFFE08A)); p.Dot(x + CX + 10, y + CY - 5, C(0xE6EAFF)); p.Dot(x + CX + 10, y + CY - 3, C(0xE6EAFF)); }

            // Beards sit under the mouth
            int bc = k.BeardColor >= 0 ? C(k.BeardColor) : hair, bd = Pix.Mix(bc, C(0x1A1430), 0.3f);
            if (k.Beard == Beard.Full) Fill(p, x, y, (u, v) => { float e = Side(k, Math.Min(v, h - 3)); return Math.Abs(u) < e + 1 && v < h + 3 - u * u * 0.03f && v > 9 - Math.Abs(u) * 0.35f && !(Math.Abs(u) < 4 && v > 9.5f && v < 12); }, (u, v) => Math.Sin(u * 1.4 + v * 0.7) > 0.5 ? Pix.Mix(bc, C(0xFFFFFF), 0.25f) : u > 5 || Math.Sin(u * 1.2 - v) < -0.6 ? bd : bc);
            if (k.Beard == Beard.Stubble) for (int v = 5; v < h; v++) for (int u = -13; u < 14; u++) if (Math.Abs(u) < Side(k, v) - 0.5f && v > 9 - Math.Abs(u) * 0.4f && (u + v) % 2 == 0) p.DotA(x + CX + u, y + CY + v, bd, 0.55f);
            if (k.Beard == Beard.Goatee) { p.Rect(nx - 3, ny + 7, 7, 2, bc); p.Rect(nx - 2, ny + 9, 5, 1, bd); p.Dot(nx - 4, ny + 5, bc); p.Dot(nx + 4, ny + 5, bc); p.Dot(nx - 4, ny + 6, bc); p.Dot(nx + 4, ny + 6, bc); p.Rect(nx - 3, ny + 2, 7, 1, bc); }

            // Mouth
            int my = y + CY + 10, lip = k.Lips > 0 ? C(k.Lips) : Pix.Mix(shade, C(0x8A2A3A), 0.45f), inn = C(0x5A1F35); bool open = talking && Math.Sin(clock * 17) + Math.Sin(clock * 11) > 0;
            if (open) { p.Rect(nx - 2, my - 1, 5, 1, lip); p.Rect(nx - 3, my, 7, 2, inn); p.Rect(nx - 2, my, 5, 1, C(0xFFFFFF)); p.Rect(nx - 2, my + 2, 5, 1, lip); }
            else switch (k.Mouth)
                {
                    case 0: p.Rect(nx - 3, my, 7, 1, lip); p.Dot(nx - 4, my - 1, lip); p.Dot(nx + 4, my - 1, lip); if (k.Lips > 0) { p.Rect(nx - 2, my + 1, 5, 1, lip); p.Dot(nx - 1, my - 1, lip); p.Dot(nx + 1, my - 1, lip); } else p.Rect(nx - 1, my + 2, 3, 1, shade); break;
                    case 1: case 5: p.Rect(nx - 4, my - 1, 9, 1, lip); p.Rect(nx - 4, my, 9, 1, C(0xFFFFFF)); p.Rect(nx - 3, my + 1, 7, 1, C(0xFFFFFF)); p.Rect(nx - 2, my + 2, 5, 1, lip); p.Dot(nx - 4, my + 1, lip); p.Dot(nx + 4, my + 1, lip); p.Dot(nx - 5, my - 1, lip); p.Dot(nx + 5, my - 1, lip); if (k.Mouth == 5) p.Rect(nx, my, 1, 2, inn); break;
                    case 2: p.Rect(nx - 3, my + 1, 4, 1, lip); p.Rect(nx + 1, my, 2, 1, lip); p.Dot(nx + 3, my - 1, lip); p.Dot(nx + 4, my - 2, lip); break;
                    case 3: p.Rect(nx - 3, my, 7, 1, lip); break;
                    case 4: p.Rect(nx - 1, my, 3, 1, lip); p.Dot(nx - 2, my - 1, lip); p.Dot(nx + 2, my - 1, lip); break;
                }
            if (k.Beard == Beard.Moustache) Fill(p, x, y, (u, v) => { float a = Math.Abs(u); return a < 9 && v > 6.5f + a * 0.12f && v < 10.5f + a * 0.1f - (a < 1 ? 1 : 0) || a >= 7 && a < 10 && v > 5 && v < 10; }, (u, v) => Math.Sin(u * 1.3) > 0.4 ? Pix.Mix(bc, C(0xFFFFFF), 0.35f) : v > 9 ? bd : bc);
            if (k.Freckles) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 5; i++) p.Dot(x + CX + s * (5 + i % 3 * 2), y + CY + 5 + i / 3 * 2 + i % 2, Pix.Mix(skin, C(0x9A4A20), 0.5f));
            if (k.Mole) p.Dot(x + CX + 5, y + CY + 8, Art.Line);

            // Hair in front
            Func<float, float, bool> cap = (u, v) => Ring(k, u, v, 2.6f);
            switch (k.Do)
            {
                case Do.Quiff: Fill(p, x, y, (u, v) => cap(u, v) && v < -8 - 1.6f * Math.Sin(u * 0.55 + 0.6) || cap(u, v) && Math.Abs(u) > w - 1.5f && v < -1 || Blob(u, v, 4, -h - 1, 10, 5.5f) || Blob(u, v, 10, -h - 3, 4, 4), strands); break;
                case Do.Long: Fill(p, x, y, (u, v) => Ring(k, u, v, 4) && v < -h + 3 + Math.Abs(u - 3) * 1.15f && v < 0 || Math.Abs(u) > w - 1.5f && Math.Abs(u) < w + 4 && v >= -1 && v < 22, strands); break;
                case Do.Wavy: Fill(p, x, y, (u, v) => Ring(k, u, v, 5) && v < -h + 4 + (u > -5 ? (u + 5) * 0.62f : -(u + 5) * 1.3f) && v < 1 || Math.Abs(u) > w - 1.2f + Math.Sin(v * 0.75) && Math.Abs(u) < w + 4.5f + 1.8f * Math.Sin(v * 0.75) && v >= -1 && v < 18, strands); break;
                case Do.Bob: Fill(p, x, y, (u, v) => Ring(k, u, v, 4) && v < -5.5f + 0.5f * (((int)(u + 40)) % 4 == 0 ? 1 : 0) || Math.Abs(u) > w - 2 && Math.Abs(u) < w + 4 && v >= -6 && v < 12, strands); break;
                case Do.Bun: Fill(p, x, y, (u, v) => cap(u, v) && v < -10.5f + u * u * 0.055f && v < 0, strands); break;
                case Do.Braids: Fill(p, x, y, (u, v) => cap(u, v) && v < -9.5f + u * u * 0.05f && v < 1, (u, v) => Math.Abs(u % 4) < 0.6f ? dark : v < -h + 3 ? lite : hair); break;
                case Do.Afro: Fill(p, x, y, (u, v) => Ring(k, u, v, 3) && v < -8 + 1.1f * Math.Sin(u * 1.3) || Ring(k, u, v, 3) && Math.Abs(u) > w - 1.5f && v < 0, curls); break;
                case Do.Spikes: Fill(p, x, y, (u, v) => { double z = u * 0.24 + 40; double tri = Math.Abs(z - Math.Floor(z) - 0.5) * 2; return v < -7.5f + 2.5f * Math.Sin(u * 0.9) && v > -h - 1 - 9 * tri + Math.Abs(u) * 0.32f && Math.Abs(u) < w + 2.5f || Math.Abs(u) > w - 1.2f && Math.Abs(u) < w + 1.5f && v > -10 && v < -2; }, strands); break;
                case Do.Undercut: Fill(p, x, y, (u, v) => cap(u, v) && Math.Abs(u) > w - 1.6f && v > -9 && v < 0, (u, v) => (int)(u + v + 90) % 2 == 0 ? dark : Pix.Mix(hair, skin, 0.4f)); Fill(p, x, y, (u, v) => Ring(k, u, v, 4.5f) && v < -7.5f - u * 0.32f && v < -5 && u > -w - 1.5f, strands); break;
                case Do.Bald: foreach (int s in new[] { -1, 1 }) Fill(p, x, y, (u, v) => s * u > w - 2 && s * u < w + 2 && v > -6 && v < 3, strands); for (int i = 0; i < 6; i++) p.Dot(x + CX - 7 + i, y + CY - 12 - (i > 1 ? 1 : 0), C(0xFFFFFF)); break;
                case Do.Receding: Fill(p, x, y, (u, v) => cap(u, v) && (v < -12.5f + Math.Abs(Math.Abs(u) - 4) * 0.2f && Math.Abs(u) < 5 || Math.Abs(u) > w - 2.5f && v < 2 && v > -11 || v < -13.5f), strands); break;
                case Do.Headband: Fill(p, x, y, (u, v) => { double a = Math.Atan2(v + 7, u), r = Math.Sqrt(u * u + (v + 7) * (v + 7) * 1.2); return v < -9 && r < 15.5 + 1.2 * Math.Sin(a * 9); }, curls); Fill(p, x, y, (u, v) => cap(u, v) && v > -11.5f && v < -6.5f, (u, v) => v > -8 ? Pix.Mix(extra, C(0x1A1430), 0.25f) : v < -10 ? Pix.Mix(extra, C(0xFFFFFF), 0.4f) : extra); break;
                case Do.Cap:
                    Fill(p, x, y, (u, v) => cap(u, v) && Math.Abs(u) > w - 2 && v > -8 && v < 3, strands); for (int i = 0; i < 7; i++) p.Rect(x + CX - 8 + i * 2, y + CY - 8, 2, 1 + (i * 5) % 3, hair);
                    Fill(p, x, y, (u, v) => Ring(k, u, v, 4) && v < -8, (u, v) => Math.Abs(u) < 0.6f ? Pix.Mix(extra, C(0x1A1430), 0.3f) : u > 7 ? Pix.Mix(extra, C(0x1A1430), 0.25f) : v < -h && u < 2 ? Pix.Mix(extra, C(0xFFFFFF), 0.35f) : extra); Fill(p, x, y, (u, v) => Blob(u, v, 2, -7.5f, 16.5f, 2.6f), (u, v) => v < -8 ? Pix.Mix(extra, C(0xFFFFFF), 0.25f) : Pix.Mix(extra, C(0x1A1430), 0.3f)); p.Rect(x + CX - 2, y + CY - 14, 5, 4, C(0xF1F2FF)); p.Rect(x + CX - 1, y + CY - 13, 3, 2, C(0xFFCB47)); break;
                case Do.Beanie: Fill(p, x, y, (u, v) => Ring(k, u, v, 5) && v < -9, (u, v) => (int)(u + 60) % 4 == 0 ? Pix.Mix(extra, C(0x1A1430), 0.25f) : v < -h && u < 2 ? Pix.Mix(extra, C(0xFFFFFF), 0.3f) : extra); Fill(p, x, y, (u, v) => Math.Abs(u) < w + 2.5f && v > -11.5f && v < -6, (u, v) => (int)(u + 60) % 3 == 0 ? Pix.Mix(extra, C(0x1A1430), 0.35f) : Pix.Mix(extra, C(0xFFFFFF), 0.2f)); break;
            }

            // Small things that make you you
            if (k.Glasses > 0) foreach (int s in new[] { -1, 1 })
                {
                    int gx = x + CX + s * k.EyeGap, gy = y + CY + 1; for (int j = -5; j <= 5; j++) for (int i = -5; i <= 5; i++) { double d = k.Glasses == 1 ? Math.Sqrt(i * i + j * j) : Math.Max(Math.Abs(i), Math.Abs(j) + 1); if (d > 4.3 && d <= 5.4) p.Dot(gx + i, gy + j, k.Glasses == 1 ? C(0x8A6A2A) : Art.Line); else if (d <= 4.3) p.DotA(gx + i, gy + j, i + j < -4 ? C(0xFFFFFF) : C(0xBFE4FF), i + j < -4 ? 0.55f : 0.14f); }
                    if (s > 0) p.Rect(x + CX - 1, gy - 1, 3, 1, k.Glasses == 1 ? C(0x8A6A2A) : Art.Line); p.Rect(gx + (s > 0 ? 6 : -7), gy - 1, 2, 1, Art.Line);
                }
            foreach (int s in new[] { -1, 1 }) { int ax = x + CX + (int)(s * (w + 1)), ay = y + CY + 6; if (k.Hoops) { p.Frame(ax - 2, ay, 5, 5, C(0xFFCB47)); p.Dot(ax - 2, ay, C(0xFFF0B0)); } if (k.Studs) { p.Rect(ax - 1, ay - 1, 2, 2, C(0xFFE08A)); p.Dot(ax - 1, ay - 1, C(0xFFFFFF)); } }
            if (k.Clip) { int ax = x + CX - 13, ay = y + CY - 11; p.Oval(ax, ay, 4, 3, Art.Line); p.Oval(ax, ay, 3, 2, C(0xFFD83F)); p.Oval(ax + 3, ay - 3, 3, 3, Art.Line); p.Oval(ax + 3, ay - 3, 2, 2, C(0xFFD83F)); p.Rect(ax + 5, ay - 3, 2, 1, C(0xF08A2F)); p.Dot(ax + 3, ay - 4, Art.Line); } // a duck
            if (k.Plaster) { for (int i = 0; i < 6; i++) p.Rect(x + CX + 6 + i, y + CY + 6 - i / 3, 1, 3, i == 2 || i == 3 ? C(0xE8B090) : C(0xFFD9C0)); }
            if (k.Phones)
            {
                for (int i = -16; i <= 16; i++) { double a = 1 - i * i / 272.0; if (a <= 0) continue; int q = y + CY - 1 - (int)(Math.Sqrt(a) * (h + 5)); if (Math.Abs(i) > 3 || true) { p.Rect(x + CX + i, q - 1, 1, 4, Art.Line); p.Rect(x + CX + i, q, 1, 2, C(0x5A64A8)); } }
                foreach (int s in new[] { -1, 1 }) { int ax = x + CX + (int)(s * (w + 2.5f)); p.Soft(ax - 3, y + CY - 5, 7, 13, C(0x343A63), Art.Line); p.Rect(ax - 1, y + CY - 2, 3, 7, C(0x5CE1E6)); p.Rect(ax - 1, y + CY - 2, 3, 1, C(0xD8FBFF)); }
            }
        }

        // ---------------------------------------- the same face, very small

        // x, y: top left of the 16 pixel wide body. The head is 8 pixels wide.
        public static void Small(Pix p, Look k, int face, int x, int y, bool blink)
        {
            int skin = C(k.Skin), shade = Pix.Mix(skin, C(0x6A2A48), 0.28f), h = C(k.Hair), d = Pix.Dark(h, 0.35f), l = Pix.Light(h, 0.35f), e = C(k.Extra); bool side = face >= 2, front = face == 1;
            if (front)
            {
                int gap = k.EyeGap; foreach (int a in new[] { 5, 10 })
                {
                    if (!blink) { p.Dot(x + a, y + 8, Pix.Mix(Art.Line, C(k.Iris), 0.65f)); if (k.EyeTall >= 4.5f) p.Dot(x + a + (a == 5 ? 1 : -1), y + 7, C(0xFFFFFF)); if (k.EyeTall <= 3) p.Dot(x + a, y + 7, k.Sleepy ? shade : skin); }
                    int by = y + 6 - (k.BrowLift > 0 || a == 10 && k.OneBrow > 0 ? 1 : 0); if (k.Brow >= 1.5f) { p.Dot(x + a, by, d); if (k.Brow >= 2) p.Dot(x + a + (a == 5 ? 1 : -1), by, d); }
                    if (k.Lashes) p.Dot(x + a + (a == 5 ? -1 : 1), y + 7, Pix.Mix(skin, Art.Line, 0.6f));
                    if (k.Freckles) p.Dot(x + a, y + 9, Pix.Mix(skin, C(0x9A4A20), 0.5f)); else if (k.Wrinkles) p.Dot(x + a, y + 9, shade);
                }
                if (k.Nose >= 3) p.Rect(x + 7, y + 8, 2, 1, shade); if (k.Nose == 4) p.Dot(x + 8, y + 7, shade);
                if (k.Mouth == 1 || k.Mouth == 5) { p.Rect(x + 6, y + 10, 4, 1, C(0xFFFFFF)); if (k.Mouth == 5) p.Dot(x + 8, y + 10, C(0x5A1F35)); } else if (k.Lips > 0) p.Rect(x + 7, y + 10, 2, 1, C(k.Lips)); else if (k.Mouth == 2) p.Dot(x + 9, y + 9, Pix.Dark(skin, 0.45f)); else if (k.Mouth == 4) p.Dot(x + 8, y + 10, shade);
                if (k.Mole) p.Dot(x + 9, y + 9, Art.Line); if (k.Plaster) p.Rect(x + 9, y + 9, 2, 1, C(0xFFE6D6));
            }
            if (k.Beard == Beard.Full) { if (front) { p.Rect(x + 4, y + 9, 8, 1, h); p.Rect(x + 5, y + 10, 6, 1, h); p.Rect(x + 6, y + 11, 4, 1, d); p.Rect(x + 7, y + 10, 2, 1, Pix.Dark(skin, 0.45f)); } if (side) { p.Rect(x + 7, y + 9, 5, 1, h); p.Rect(x + 7, y + 10, 4, 1, h); p.Rect(x + 6, y + 11, 4, 1, d); } }
            if (k.Beard == Beard.Moustache) { if (front) { p.Rect(x + 5, y + 9, 6, 1, h); p.Dot(x + 5, y + 10, h); p.Dot(x + 10, y + 10, h); } if (side) p.Rect(x + 9, y + 9, 3, 1, h); }
            if (k.Beard == Beard.Stubble) { int c = Pix.Mix(skin, d, 0.35f); if (front) { p.Dot(x + 4, y + 9, c); p.Dot(x + 11, y + 9, c); p.Dot(x + 5, y + 10, c); p.Dot(x + 10, y + 10, c); p.Rect(x + 6, y + 11, 4, 1, c); } if (side) p.Rect(x + 7, y + 10, 3, 1, c); }
            if (k.Beard == Beard.Goatee) { if (front) p.Rect(x + 7, y + 11, 2, 1, h); if (side) p.Rect(x + 9, y + 11, 2, 1, h); }
            if (k.Glasses > 0)
            {
                int g = k.Glasses == 1 ? C(0x8A6A2A) : Art.Line; if (front) { foreach (int a in new[] { 4, 9 }) { p.Rect(x + a, y + 6, 3, 1, g); p.Rect(x + a, y + 9, 3, 1, g); p.Rect(x + a, y + 7, 1, 2, g); p.Rect(x + a + 2, y + 7, 1, 2, g); p.Rect(x + a + 1, y + 7, 1, 2, C(0xCDEBFF)); if (!blink) p.Dot(x + a + 1, y + 8, C(k.Iris)); } p.Rect(x + 7, y + 7, 2, 1, g); }
                if (side) { p.Rect(x + 9, y + 6, 3, 1, g); p.Rect(x + 9, y + 9, 3, 1, g); p.Rect(x + 9, y + 7, 1, 2, g); p.Rect(x + 10, y + 7, 2, 2, C(0xCDEBFF)); p.Rect(x + 6, y + 7, 3, 1, g); }
            }

            Action<int, int> locks = (len, wide) =>
            {
                if (front) foreach (int a in new[] { 1, 12 }) { p.Rect(x + a, y + 6, 3, len, Art.Line); p.Rect(x + (a == 1 ? 2 : 12), y + 5, 2, len, h); p.Rect(x + (a == 1 ? 3 : 12), y + 9, 1, len - 5, d); }
                else if (face == 0) { p.Rect(x + 3, y + 8, 10, len - 1, Art.Line); p.Rect(x + 4, y + 7, 8, len - 1, h); for (int i = 0; i < 3; i++) p.Rect(x + 5 + i * 3, y + 9, 1, len - 5, d); }
                else { p.Rect(x + 2, y + 6, 5, len, Art.Line); p.Rect(x + 3, y + 5, 3, len, h); p.Rect(x + 4, y + 9, 1, len - 5, d); }
            };
            switch (k.Do)
            {
                case Do.Quiff: p.Dot(x + 6, y, Art.Line); p.Dot(x + 7, y, Art.Line); p.Dot(x + 8, y - 1, Art.Line); p.Dot(x + 9, y - 1, Art.Line); p.Dot(x + 10, y, Art.Line); p.Dot(x + 8, y, h); p.Dot(x + 9, y, h); p.Dot(x + 7, y + 1, h); p.Dot(x + 8, y + 1, l); p.Dot(x + 9, y + 1, h); break;
                case Do.Long: locks(10, 0); break;
                case Do.Wavy: locks(8, 0); if (front) { p.Dot(x, y + 9, Art.Line); p.Dot(x + 1, y + 9, h); p.Dot(x + 15, y + 9, Art.Line); p.Dot(x + 14, y + 9, h); p.Rect(x + 4, y + 5, 3, 1, h); } if (k.Clip && face != 3) { p.Rect(x + 3, y + 3, 3, 2, C(0xFFD83F)); p.Dot(x + 5, y + 3, C(0xF08A2F)); } break;
                case Do.Bob: locks(6, 0); if (front) p.Rect(x + 4, y + 5, 8, 1, h); break;
                case Do.Braids: locks(10, 0); for (int i = 0; i < 2; i++) if (front) { p.Rect(x + (i == 0 ? 2 : 12), y + 13, 2, 1, e); } else if (face == 0) p.Rect(x + 5 + i * 4, y + 14, 2, 1, e); else p.Rect(x + 3, y + 13, 3, 1, e); break;
                case Do.Bun: p.Oval(x + (side ? 5 : 8), y - 1, 3.4f, 3.4f, Art.Line); p.Oval(x + (side ? 5 : 8), y - 1, 2.3f, 2.3f, h); p.Dot(x + (side ? 4 : 7), y - 2, l); p.Rect(x + (side ? 4 : 6), y + 2, 4, 1, d); break;
                case Do.Spikes: for (int i = 0; i < 4; i++) { int a = x + 4 + i * 2, t = y - (i % 2); p.Dot(a, t + 1, h); p.Dot(a + 1, t, h); p.Dot(a + 1, t + 1, l); p.Dot(a, t, Art.Line); p.Dot(a + 1, t - 1, Art.Line); p.Dot(a + 2, t, Art.Line); p.Dot(a + 2, t + 1, h); } break;
                case Do.Afro:
                    p.Rect(x + 4, y - 2, 8, 1, Art.Line); p.Rect(x + 2, y - 1, 12, 7, Art.Line); p.Rect(x + 1, y + 1, 14, 6, Art.Line); p.Rect(x + 4, y - 1, 8, 1, h); p.Rect(x + 3, y, 10, 1, h); p.Rect(x + 2, y + 1, 12, 4, h); p.Rect(x + 2, y + 5, 2, 3, h); p.Rect(x + 12, y + 5, 2, 3, h); if (side) { p.Rect(x + 3, y + 5, 5, 4, h); p.Rect(x + 12, y + 5, 3, 3, Art.Line); p.Rect(x + 8, y + 5, 4, 2, skin); p.Dot(x + 12, y + 7, Art.Line); }
                    if (front) p.Rect(x + 4, y + 5, 8, 1, skin); if (face == 0) p.Rect(x + 3, y + 5, 10, 4, h); for (int i = 0; i < 7; i++) p.Dot(x + 3 + i * 5 % 10, y + i * 3 % 5, i % 2 == 0 ? l : d); break;
                case Do.Bald: case Do.Receding:
                    p.Rect(x + 4, y + 3, 8, 2, skin); p.Rect(x + 5, y + 2, 6, 1, skin); p.Rect(x + 6, y + 2, 3, 1, Pix.Light(skin, 0.5f)); if (face != 0) p.Rect(x + (side ? 7 : 5), y + 5, side ? 5 : 6, 1, skin); else p.Rect(x + 4, y + 4, 8, 1, skin); if (k.Do == Do.Receding) { p.Rect(x + 6, y + 2, 4, 1, h); p.Rect(x + 4, y + 4, 1, 3, h); if (front) p.Rect(x + 11, y + 4, 1, 3, h); } break;
                case Do.Headband: for (int i = 0; i < 4; i++) { p.Dot(x + 5 + i * 2, y, Art.Line); p.Dot(x + 5 + i * 2, y + 1, h); } p.Rect(x + 4, y + 4, 8, 1, e); p.Dot(x + 5, y + 4, Pix.Light(e, 0.5f)); if (face == 0) p.Rect(x + 8, y + 5, 1, 3, e); break;
                case Do.Cap: p.Rect(x + 5, y, 6, 1, Art.Line); p.Rect(x + 5, y + 1, 6, 1, e); p.Rect(x + 4, y + 2, 8, 3, e); p.Rect(x + 5, y + 2, 3, 1, Pix.Light(e, 0.4f)); if (front) { p.Rect(x + 3, y + 5, 10, 1, Pix.Dark(e, 0.35f)); p.Rect(x + 7, y + 3, 2, 1, C(0xF1F2FF)); } if (side) { p.Rect(x + 8, y + 5, 7, 1, Pix.Dark(e, 0.35f)); p.Rect(x + 12, y + 4, 3, 1, Art.Line); } break;
                case Do.Beanie: p.Rect(x + 5, y, 6, 1, Art.Line); p.Rect(x + 5, y + 1, 6, 1, e); p.Rect(x + 4, y + 2, 8, 2, e); p.Rect(x + 3, y + 4, 10, 2, Pix.Light(e, 0.25f)); for (int i = 0; i < 4; i++) p.Rect(x + 4 + i * 2, y + 4, 1, 2, Pix.Dark(e, 0.15f)); break;
                case Do.Undercut: if (front) { p.Rect(x + 4, y + 5, 5, 1, h); p.Rect(x + 4, y + 6, 1, 2, Pix.Mix(h, skin, 0.5f)); p.Rect(x + 11, y + 4, 1, 4, Pix.Mix(h, skin, 0.5f)); } if (side) p.Rect(x + 4, y + 6, 4, 3, Pix.Mix(h, skin, 0.5f)); if (face == 0) p.Rect(x + 4, y + 6, 8, 3, Pix.Mix(h, skin, 0.5f)); p.Rect(x + 5, y, 6, 1, h); p.Rect(x + 5, y - 1, 6, 1, Art.Line); break;
            }
            if (k.Hoops && !side && face != 0) { p.Dot(x + 3, y + 10, C(0xFFCB47)); p.Dot(x + 12, y + 10, C(0xFFCB47)); } if (k.Studs && front) { p.Dot(x + 3, y + 9, C(0xFFE08A)); p.Dot(x + 12, y + 9, C(0xFFE08A)); }
            if (!k.Phones) return;
            int band = C(0x46508C), cup = C(0x5CE1E6);
            if (side) { p.Rect(x + 7, y + 1, 1, 6, band); p.Rect(x + 6, y + 6, 4, 4, Art.Line); p.Rect(x + 7, y + 7, 2, 2, cup); }
            else { p.Rect(x + 5, y + 1, 6, 1, band); p.Dot(x + 4, y + 2, band); p.Dot(x + 11, y + 2, band); p.Rect(x + 3, y + 3, 1, 3, band); p.Rect(x + 12, y + 3, 1, 3, band); foreach (int a in new[] { 1, 12 }) { p.Rect(x + a, y + 6, 3, 4, Art.Line); p.Rect(x + a + 1, y + 7, 1, 2, cup); } }
        }
    }

    public partial class Game
    {
        // The card at the bottom while somebody talks to you, like a video call.
        public const float TalkFor = 7;
        void DrawTalkCard(Pix p, Look look, string name, string job, string text, string help, int friend, float x, float y)
        {
            if (Dist(PX, PY, x, y) > 90) return;
            int n = (int)((TalkFor - TalkTime) * 45); bool talking = n < text.Length; int bx = 86, by = 160, w = 308; int sx = p.OX, sy = p.OY;
            int mx = (int)x + sx - 8, my = (int)y + sy - 47; p.OX = p.OY = 0;
            p.Soft(mx, my, 17, 9, White, Ink); p.Rect(mx + 7, my + 8, 3, 2, White); for (int i = 0; i < 3; i++) p.Rect(mx + 4 + i * 4, my + 4 - ((int)(Clock * 6) % 3 == i ? 1 : 0), 2, 2, Ink);
            Panel(p, bx, by, w, 68); Faces.Portrait(p, bx + 6, by + 6, look, Clock, talking); p.Frame(bx + 5, by + 5, Faces.Size + 2, Faces.Size + 2, GlassEdge);
            p.Text(name, bx + 72, by + 8, Cyan); p.TextR(job, bx + w - (friend >= 0 ? 32 : 10), by + 8, Faded); if (friend >= 0) Signal(p, bx + w - 26, by + 6, friend); if (help != "" && !talking) { int hw = Pix.Width(help) + 14; p.Soft(bx + w - hw - 6, by + 57, hw, 14, Glass, Mint); p.TextR(help, bx + w - 13, by + 60, Mint); } for (int i = 0; i < 5; i++) { int h = talking ? 2 + (int)(4 * Math.Abs(Math.Sin(Clock * 14 + i * 1.7))) : 2; p.Rect(bx + 74 + Pix.Width(name) + 4 + i * 3, by + 12 - h / 2, 2, h, talking ? Mint : GlassEdge); }
            var l = Pix.Wrap(text, w - 84); int left = n; for (int i = 0; i < l.Count; i++) { if (left <= 0) break; p.Text(l[i].Substring(0, Math.Min(left, l[i].Length)), bx + 72, by + 25 + i * Pix.LineHeight, TextLight); left -= l[i].Length + 1; }
            p.OX = sx; p.OY = sy;
        }
        public bool Talking { get { return TalkTime > 0 && (InShop && talkWalker == null ? Dist(PX, PY, KeeperX, Inside.KeeperY) <= 90 : Out ? talkWalker != null && Dist(PX, PY, talkWalker.X, talkWalker.Y) <= 90 : TalkTo != null && TalkTo.Here && Dist(PX, PY, TalkTo.X, TalkTo.Y) <= 90); } }

        // A big picture of whoever you point at on the job board.
        void DrawApplicant(Pix p, int x, int y)
        {
            bool town = Menu.Id == "contacts"; int at = Menu.Selected; if (town && at >= Friends.Length) return; var label = Menu.Options[at].Label; int who = town ? at : Array.FindIndex(Data.People, q => label.Contains(q.Name)); if (who < 0) return;
            if (bigFace == null) bigFace = new Pix(Faces.Size, Faces.Size); Faces.Portrait(bigFace, 0, 0, town ? Town.People[who].Look : Faces.Team[who], Clock, false); bool known = !town || Friends[who] > 0;
            p.RectA(x + 3, y + 4, 114, 134, Navy, 0.4f); p.Soft(x, y, 114, 134, White, Slate); for (int j = 0; j < Faces.Size; j++) for (int i = 0; i < Faces.Size; i++) { int c = bigFace.P[j * Faces.Size + i]; if (!known) c = Pix.Mix(c, Navy, 0.93f); p.Rect(x + 1 + i * 2, y + 2 + j * 2, 2, 2, c); }
            if (!known) { p.TextC("?", x + 57, y + 119, SlateSoft); return; } p.Text(town ? Town.People[who].Name : Data.People[who].Name, x + 6, y + 119, Slate); if (town) Signal(p, x + 92, y + 118, Friends[who]); else p.TextR(Data.People[who].Job, x + 108, y + 119, SlateSoft);
        }
        Pix bigFace;
    }
}
