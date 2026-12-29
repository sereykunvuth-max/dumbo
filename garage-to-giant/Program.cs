// The window: reads the keyboard and mouse, runs the game and shows it on screen.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace GarageToGiant
{
    public class GameWindow : Form
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("winmm.dll")] static extern int timeBeginPeriod(int ms);
        [DllImport("winmm.dll")] static extern int timeEndPeriod(int ms);
        [StructLayout(LayoutKind.Sequential)] struct Message { public IntPtr Window; public uint Id; public IntPtr W, L; public uint Time; public Point At; }
        [DllImport("user32.dll")] static extern bool PeekMessage(out Message m, IntPtr window, uint from, uint to, uint remove);
        [StructLayout(LayoutKind.Sequential)] struct ImageInfo { public int Size, Width, Height; public short Planes, Bits; public int Compression, Bytes, PerX, PerY, Used, Important, Extra; }
        [DllImport("gdi32.dll")] static extern int StretchDIBits(IntPtr dc, int x, int y, int w, int h, int sx, int sy, int sw, int sh, int[] pixels, ref ImageInfo info, int usage, int how);
        [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc, int mode);

        public readonly Game Game;
        readonly Sounds sounds;
        readonly HashSet<Keys> down = new HashSet<Keys>(), pressed = new HashSet<Keys>();
        readonly StringBuilder typed = new StringBuilder();
        readonly Stopwatch watch = Stopwatch.StartNew();
        double last;
        bool clicked, mouseMoved, full;
        Point mouse = new Point(-1, -1);
        Rectangle view, before; int[] picture;

        public GameWindow(string savePath, bool speakers)
        {
            timeBeginPeriod(1); // lets the game loop wait in steps of 1 ms instead of 16
            Text = "Garage to Giant"; BackColor = Color.FromArgb(24, 16, 32);
            AutoScaleMode = AutoScaleMode.None; StartPosition = FormStartPosition.CenterScreen;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
            var area = System.Windows.Forms.Screen.PrimaryScreen.WorkingArea;
            int s = Math.Max(1, Math.Min((area.Width - 20) / Game.ViewW, (area.Height - 50) / Game.ViewH));
            ClientSize = new Size(Game.ViewW * s, Game.ViewH * s); MinimumSize = SizeFromClientSize(new Size(Game.ViewW, Game.ViewH));
            Game = new Game(savePath, Environment.TickCount); sounds = new Sounds(speakers); Game.PlaySound = sounds.Play;
            Step(0, true);
        }

        protected override bool ProcessDialogKey(Keys k) { return false; } // let arrow keys and Enter reach OnKeyDown
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11 || (e.Alt && e.KeyCode == Keys.Enter)) { FullScreen(); e.SuppressKeyPress = true; return; }
            if (e.Alt) return; // leave Alt+F4 to Windows
            if (down.Add(e.KeyCode)) pressed.Add(e.KeyCode);
        }
        protected override void OnKeyUp(KeyEventArgs e) { down.Remove(e.KeyCode); }
        protected override void OnKeyPress(KeyPressEventArgs e) { typed.Append(e.KeyChar); e.Handled = true; }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { clicked = true; mouse = e.Location; } }
        protected override void OnMouseMove(MouseEventArgs e) { if (e.Location != mouse) { mouse = e.Location; mouseMoved = true; } }
        protected override void OnDeactivate(EventArgs e) { down.Clear(); base.OnDeactivate(e); }
        protected override void OnFormClosing(FormClosingEventArgs e) { Game.Save(); base.OnFormClosing(e); }
        protected override void Dispose(bool all) { if (all && sounds != null) { sounds.Dispose(); timeEndPeriod(1); } base.Dispose(all); }

        void FullScreen()
        {
            full = !full;
            if (full) { before = Bounds; FormBorderStyle = FormBorderStyle.None; Bounds = System.Windows.Forms.Screen.FromControl(this).Bounds; }
            else { FormBorderStyle = FormBorderStyle.Sizable; Bounds = before; }
        }

        int Held(Keys a, Keys b) { return down.Contains(a) || down.Contains(b) ? 1 : 0; }
        bool Pressed(Keys a, Keys b) { return pressed.Contains(a) || pressed.Contains(b); }

        // One frame. The game pauses while another window is in front.
        public void Step(float dt, bool active)
        {
            sounds.MusicOn = active && !Game.Muted && !Game.MusicOff;
            if (active)
            {
                Measure();
                var c = new Controls
                {
                    X = Held(Keys.D, Keys.Right) - Held(Keys.A, Keys.Left), Y = Held(Keys.S, Keys.Down) - Held(Keys.W, Keys.Up),
                    Hit = pressed.Contains(Keys.Space), Use = Pressed(Keys.E, Keys.Enter), Enter = pressed.Contains(Keys.Enter), Back = pressed.Contains(Keys.Escape),
                    Up = Pressed(Keys.W, Keys.Up), Down = Pressed(Keys.S, Keys.Down), Left = Pressed(Keys.A, Keys.Left), Right = Pressed(Keys.D, Keys.Right), Mute = pressed.Contains(Keys.N), Map = pressed.Contains(Keys.M), Test = pressed.Contains(Keys.F1), Phone = Pressed(Keys.Q, Keys.Tab),
                    Click = clicked, MouseMoved = mouseMoved, Typed = typed.ToString(),
                    MouseX = (mouse.X - view.X) * (float)Game.ViewW / view.Width, MouseY = (mouse.Y - view.Y) * (float)Game.ViewH / view.Height
                };
                Game.Update(dt, c); picture = Game.Draw().P;
            }
            pressed.Clear(); typed.Length = 0; clicked = mouseMoved = false;
        }

        // Whole-number zoom keeps every pixel the same size.
        void Measure()
        {
            int s = Math.Max(1, Math.Min(ClientSize.Width / Game.ViewW, ClientSize.Height / Game.ViewH)), w = Game.ViewW * s, h = Game.ViewH * s;
            view = new Rectangle((ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2, w, h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Measure();
            using (var edge = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(edge, 0, 0, Width, view.Top); e.Graphics.FillRectangle(edge, 0, view.Bottom, Width, Height);
                e.Graphics.FillRectangle(edge, 0, 0, view.Left, Height); e.Graphics.FillRectangle(edge, view.Right, 0, Width, Height);
            }
            var info = new ImageInfo { Size = 40, Width = Game.ViewW, Height = -Game.ViewH, Planes = 1, Bits = 32 };
            var dc = e.Graphics.GetHdc();
            SetStretchBltMode(dc, 3);
            StretchDIBits(dc, view.X, view.Y, view.Width, view.Height, 0, 0, Game.ViewW, Game.ViewH, picture, ref info, 0, 0x00CC0020);
            e.Graphics.ReleaseHdc(dc);
        }

        protected virtual bool InFront { get { return ActiveForm == this && WindowState != FormWindowState.Minimized; } }

        public void Loop(object sender, EventArgs e)
        {
            Message m;
            while (!IsDisposed && !PeekMessage(out m, IntPtr.Zero, 0, 0, 0))
            {
                double now = watch.Elapsed.TotalSeconds;
                if (now - last < 1 / 60.0 - 0.0005) { Thread.Sleep(1); continue; }
                float dt = (float)Math.Min(0.05, now - last); last = now;
                bool active = InFront;
                Step(dt, active);
                if (Game.Quit) { Close(); return; }
                if (active) { Invalidate(); Update(); } else Thread.Sleep(40);
            }
        }

        [STAThread]
        static void Main(string[] args)
        {
            SetProcessDPIAware(); Application.EnableVisualStyles();
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GarageToGiant");
            bool test = Array.IndexOf(args, "test") >= 0; // the test menu, with a save of its own
            using (var window = new GameWindow(Path.Combine(folder, test ? "test-save.txt" : "save.txt"), true)) { window.Game.Testing = test; if (test) window.Text += " (test mode, F1)"; Application.Idle += window.Loop; Application.Run(window); }
        }
    }
}
