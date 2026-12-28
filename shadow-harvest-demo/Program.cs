// The window: reads the keyboard, runs the game and shows it on screen.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShadowHarvest
{
    public class GameWindow : Form
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        readonly Game game = new Game();
        readonly HashSet<Keys> down = new HashSet<Keys>();
        readonly HashSet<Keys> pressed = new HashSet<Keys>();
        readonly Timer timer = new Timer { Interval = 15 };
        readonly Stopwatch watch = Stopwatch.StartNew();
        double last;

        public GameWindow()
        {
            Text = "Shadow Harvest (demo)";
            DoubleBuffered = true;
            BackColor = Color.FromArgb(28, 22, 44);
            var area = System.Windows.Forms.Screen.PrimaryScreen.WorkingArea;
            float s = Math.Min(area.Width * 0.85f / Game.W, area.Height * 0.85f / Game.H);
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size((int)(Game.W * s), (int)(Game.H * s));
            StartPosition = FormStartPosition.CenterScreen;
            timer.Tick += Tick;
            timer.Start();
        }

        protected override bool ProcessDialogKey(Keys k) { return false; } // let arrow keys reach OnKeyDown

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { Close(); return; }
            if (down.Add(e.KeyCode)) pressed.Add(e.KeyCode);
        }
        protected override void OnKeyUp(KeyEventArgs e) { down.Remove(e.KeyCode); }
        protected override void OnDeactivate(EventArgs e) { down.Clear(); base.OnDeactivate(e); }

        bool Down(Keys a, Keys b) { return down.Contains(a) || down.Contains(b); }

        void Tick(object sender, EventArgs e)
        {
            double now = watch.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, now - last);
            last = now;
            if (ActiveForm != this) return; // paused while another window is in front
            var c = new Controls
            {
                X = (Down(Keys.D, Keys.Right) ? 1 : 0) - (Down(Keys.A, Keys.Left) ? 1 : 0),
                Y = (Down(Keys.S, Keys.Down) ? 1 : 0) - (Down(Keys.W, Keys.Up) ? 1 : 0),
                Act = down.Contains(Keys.E),
                Fast = down.Contains(Keys.T),
                Burst = pressed.Contains(Keys.Space),
                K1 = pressed.Contains(Keys.D1) || pressed.Contains(Keys.NumPad1),
                K2 = pressed.Contains(Keys.D2) || pressed.Contains(Keys.NumPad2),
                K3 = pressed.Contains(Keys.D3) || pressed.Contains(Keys.NumPad3),
                Go = pressed.Contains(Keys.Enter)
            };
            pressed.Clear();
            game.Update(dt, c);
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float s = Math.Min(ClientSize.Width / Game.W, ClientSize.Height / Game.H);
            if (s <= 0) return;
            g.Clear(BackColor);
            var view = new RectangleF((ClientSize.Width - Game.W * s) / 2, (ClientSize.Height - Game.H * s) / 2, Game.W * s, Game.H * s);
            using (var frame = new Bitmap(Math.Max(1, (int)view.Width), Math.Max(1, (int)view.Height), System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            {
                using (var fg = Graphics.FromImage(frame)) { fg.ScaleTransform(s, s); game.Draw(fg); }
                g.DrawImageUnscaled(frame, (int)view.X, (int)view.Y);
            }
        }

        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.Run(new GameWindow());
        }
    }
}
