// A small picture made of pixels, with everything needed to draw on it, and our own pixel font.
using System;
using System.Collections.Generic;

namespace GarageToGiant
{
    public class Pix
    {
        public readonly int W, H;
        public readonly int[] P; // 0 = see-through, otherwise 0xFFRRGGBB
        public int OX, OY;       // added to every position, so a scene can scroll

        public Pix(int w, int h) { W = w; H = h; P = new int[w * h]; }

        public static int C(int rgb) { return unchecked((int)0xFF000000) | rgb; }

        public static int Mix(int a, int b, float k)
        {
            int m = (int)(Math.Max(0, Math.Min(1, k)) * 256), n = 256 - m;
            int rb = ((a & 0xFF00FF) * n + (b & 0xFF00FF) * m >> 8) & 0xFF00FF, g = ((a & 0xFF00) * n + (b & 0xFF00) * m >> 8) & 0xFF00;
            return C(rb | g);
        }
        public static int Dark(int c, float k) { return Mix(c, C(0x2A1838), k); }   // shadows lean purple
        public static int Light(int c, float k) { return Mix(c, C(0xFFF2C8), k); }  // light leans warm

        public void Clear(int c) { for (int i = 0; i < P.Length; i++) P[i] = c; }

        public void Dot(int x, int y, int c)
        {
            x += OX; y += OY;
            if (c != 0 && (uint)x < (uint)W && (uint)y < (uint)H) P[y * W + x] = c;
        }
        public void DotA(int x, int y, int c, float a)
        {
            x += OX; y += OY;
            if ((uint)x < (uint)W && (uint)y < (uint)H) { int i = y * W + x; if (P[i] != 0) P[i] = Mix(P[i], c, a); }
        }

        public void Rect(int x, int y, int w, int h, int c)
        {
            int x0 = Math.Max(0, x + OX), x1 = Math.Min(W, x + OX + w), y0 = Math.Max(0, y + OY), y1 = Math.Min(H, y + OY + h);
            for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) P[j * W + i] = c;
        }
        public void RectA(int x, int y, int w, int h, int c, float a) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) DotA(x + i, y + j, c, a); }
        public void Frame(int x, int y, int w, int h, int c) { Rect(x, y, w, 1, c); Rect(x, y + h - 1, w, 1, c); Rect(x, y, 1, h, c); Rect(x + w - 1, y, 1, h, c); }

        // A solid block with a dark outline, a light top edge and a darker bottom edge.
        public void Box(int x, int y, int w, int h, int c, int line)
        {
            Rect(x, y, w, h, line); Rect(x + 1, y + 1, w - 2, h - 2, c);
            Rect(x + 1, y + 1, w - 2, 1, Light(c, 0.35f)); Rect(x + 1, y + h - 2, w - 2, 1, Dark(c, 0.25f));
        }

        // The same with its corners cut off, which looks softer.
        public void Soft(int x, int y, int w, int h, int c, int line)
        {
            Rect(x + 1, y, w - 2, h, line); Rect(x, y + 1, w, h - 2, line); Rect(x + 1, y + 1, w - 2, h - 2, c);
            Rect(x + 2, y + 1, w - 4, 1, Light(c, 0.35f)); Rect(x + 2, y + h - 2, w - 4, 1, Dark(c, 0.25f));
        }

        public void Oval(int cx, int cy, float rx, float ry, int c)
        {
            for (int j = (int)-ry; j <= ry; j++) for (int i = (int)-rx; i <= rx; i++) if (i * i / (rx * rx) + j * j / (ry * ry) <= 1.02f) Dot(cx + i, cy + j, c);
        }
        public void OvalA(int cx, int cy, float rx, float ry, int c, float a)
        {
            for (int j = (int)-ry; j <= ry; j++) for (int i = (int)-rx; i <= rx; i++) if (i * i / (rx * rx) + j * j / (ry * ry) <= 1.02f) DotA(cx + i, cy + j, c, a);
        }

        public void Line(int x0, int y0, int x1, int y1, int c)
        {
            int n = Math.Max(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)), 1);
            for (int i = 0; i <= n; i++) Dot(x0 + (int)Math.Round((x1 - x0) * i / (double)n), y0 + (int)Math.Round((y1 - y0) * i / (double)n), c);
        }

        public void Blit(Pix s, int x, int y) { Blit(s, x, y, false, s.H); }
        public void Blit(Pix s, int x, int y, bool flip, int rows)
        {
            x += OX; y += OY;
            for (int j = Math.Max(0, -y); j < Math.Min(rows, H - y); j++)
                for (int i = Math.Max(0, -x); i < Math.Min(s.W, W - x); i++)
                {
                    int c = s.P[j * s.W + (flip ? s.W - 1 - i : i)];
                    if (c != 0) P[(y + j) * W + x + i] = c;
                }
        }

        // Turns rows of letters into a picture. Each letter is a colour from the list; anything else is see-through.
        public static Pix Art(string[] rows, Dictionary<char, int> colors)
        {
            int w = 0; foreach (var r in rows) w = Math.Max(w, r.Length);
            var p = new Pix(w, rows.Length);
            for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) { int c; if (colors.TryGetValue(rows[y][x], out c)) p.P[y * w + x] = c; }
            return p;
        }

        // ------------------------------------------------------------ the font

        public const int LineHeight = 11;
        static readonly Dictionary<char, string[]> font = MakeFont();

        static Dictionary<char, string[]> MakeFont()
        {
            string data = @"
A .###. #...# #...# ##### #...# #...# #...#
B ####. #...# #...# ####. #...# #...# ####.
C .###. #...# #.... #.... #.... #...# .###.
D ####. #...# #...# #...# #...# #...# ####.
E ##### #.... #.... ####. #.... #.... #####
F ##### #.... #.... ####. #.... #.... #....
G .###. #...# #.... #.### #...# #...# .###.
H #...# #...# #...# ##### #...# #...# #...#
I ### .#. .#. .#. .#. .#. ###
J ..### ...#. ...#. ...#. ...#. #..#. .##..
K #...# #..#. #.#.. ##... #.#.. #..#. #...#
L #.... #.... #.... #.... #.... #.... #####
M #...# ##.## #.#.# #.#.# #...# #...# #...#
N #...# ##..# #.#.# #..## #...# #...# #...#
O .###. #...# #...# #...# #...# #...# .###.
P ####. #...# #...# ####. #.... #.... #....
Q .###. #...# #...# #...# #.#.# #..#. .##.#
R ####. #...# #...# ####. #.#.. #..#. #...#
S .#### #.... #.... .###. ....# ....# ####.
T ##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#..
U #...# #...# #...# #...# #...# #...# .###.
V #...# #...# #...# #...# #...# .#.#. ..#..
W #...# #...# #...# #.#.# #.#.# ##.## #...#
X #...# #...# .#.#. ..#.. .#.#. #...# #...#
Y #...# #...# .#.#. ..#.. ..#.. ..#.. ..#..
Z ##### ....# ...#. ..#.. .#... #.... #####
a .... .... .##. ...# .### #..# .###
b #... #... ###. #..# #..# #..# ###.
c .... .... .### #... #... #... .###
d ...# ...# .### #..# #..# #..# .###
e .... .... .##. #..# #### #... .###
f .## .#. ### .#. .#. .#. .#.
g .... .... .### #..# #..# #..# .### ...# .##.
h #... #... ###. #..# #..# #..# #..#
i # . # # # # #
j .# .. .# .# .# .# .# .# #.
k #... #... #..# #.#. ##.. #.#. #..#
l # # # # # # #
m ..... ..... ####. #.#.# #.#.# #.#.# #.#.#
n .... .... ###. #..# #..# #..# #..#
o .... .... .##. #..# #..# #..# .##.
p .... .... ###. #..# #..# #..# ###. #... #...
q .... .... .### #..# #..# #..# .### ...# ...#
r ... ... #.# ##. #.. #.. #..
s .... .... .### #... .##. ...# ###.
t .#. .#. ### .#. .#. .#. .##
u .... .... #..# #..# #..# #..# .###
v ..... ..... #...# #...# #...# .#.#. ..#..
w ..... ..... #...# #.#.# #.#.# #.#.# .#.#.
x ..... ..... #...# .#.#. ..#.. .#.#. #...#
y .... .... #..# #..# #..# #..# .### ...# .##.
z .... .... #### ...# .##. #... ####
0 .##. #..# #..# #..# #..# #..# .##.
1 .#. ##. .#. .#. .#. .#. ###
2 .##. #..# ...# ..#. .#.. #... ####
3 ###. ...# ...# .##. ...# ...# ###.
4 #..# #..# #..# #### ...# ...# ...#
5 #### #... ###. ...# ...# #..# .##.
6 .##. #... #... ###. #..# #..# .##.
7 #### ...# ...# ..#. ..#. .#.. .#..
8 .##. #..# #..# .##. #..# #..# .##.
9 .##. #..# #..# .### ...# ...# .##.
. . . . . . . #
, .. .. .. .. .. .# .# #.
! # # # # # . #
? .##. #..# ...# ..#. .#.. .... .#..
' # # . . . . .
"" #.# #.# ... ... ... ... ...
: . . # . . # .
; .. .. .# .. .. .# #.
- ... ... ... ### ... ... ...
+ ..... ..#.. ..#.. ##### ..#.. ..#.. .....
= .... .... #### .... #### .... ....
/ ...# ...# ..#. ..#. .#.. .#.. #...
( .# #. #. #. #. #. .#
) #. .# .# .# .# .# #.
[ ## #. #. #. #. #. ##
] ## .# .# .# .# .# ##
< ... ..# .#. #.. .#. ..# ...
> ... #.. .#. ..# .#. #.. ...
% ##..# ##..# ...#. ..#.. .#... #..## #..##
$ ..#.. .#### #.#.. .###. ..#.# ####. ..#..
& .##.. #..#. #.#.. .#... #.#.# #..#. .##.#
* ..... #.#.# .###. ##### .###. #.#.# .....
# .#.#. .#.#. ##### .#.#. ##### .#.#. .#.#.
_ .... .... .... .... .... .... ####
@ .###. #...# #.### #.#.# #.### #.... .###.
{ .## .#. .#. #.. .#. .#. .##
} ##. .#. .#. ..# .#. .#. ##.
";
            var f = new Dictionary<char, string[]>();
            foreach (var raw in data.Split('\n'))
            {
                var line = raw.Trim('\r'); if (line.Length < 3) continue;
                f[line[0]] = line.Substring(line[0] == '"' && line[1] == '"' ? 3 : 2).Split(' ');
            }
            f[' '] = new[] { "..." };
            return f;
        }

        static string[] Glyph(char c) { string[] g; return font.TryGetValue(c, out g) ? g : font['?']; }

        public static int Width(string s) { int w = 0; foreach (char c in s) w += Glyph(c)[0].Length + 1; return Math.Max(0, w - 1); }
        public static bool CanWrite(char c) { return font.ContainsKey(c); }

        public void Text(string s, int x, int y, int c) { Text(s, x, y, c, 1); }
        public void Text(string s, int x, int y, int c, int size)
        {
            foreach (char ch in s)
            {
                var g = Glyph(ch);
                for (int j = 0; j < g.Length; j++) for (int i = 0; i < g[j].Length; i++) if (g[j][i] == '#') { if (size == 1) Dot(x + i, y + j, c); else Rect(x + i * size, y + j * size, size, size, c); }
                x += (g[0].Length + 1) * size;
            }
        }
        public void TextC(string s, int cx, int y, int c) { Text(s, cx - Width(s) / 2, y, c); }
        public void TextR(string s, int right, int y, int c) { Text(s, right - Width(s), y, c); }

        // Text with a one-pixel outline, readable on top of anything.
        public void TextO(string s, int x, int y, int c, int line, int size)
        {
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) if (i != 0 || j != 0) Text(s, x + i * size, y + j * size, line, size);
            Text(s, x, y, c, size);
        }

        public static List<string> Wrap(string s, int width)
        {
            var lines = new List<string>();
            foreach (var part in s.Split('\n'))
            {
                string line = "";
                foreach (var word in part.Split(' '))
                {
                    string next = line == "" ? word : line + " " + word;
                    if (Width(next) > width && line != "") { lines.Add(line); line = word; } else line = next;
                }
                lines.Add(line);
            }
            return lines;
        }
    }
}
