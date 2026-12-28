// The window: reads the keyboard and mouse, runs the game and shows it on screen.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FishingVillage
{
    public class GameWindow : Form
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        readonly Game game;
        readonly HashSet<Keys> down = new HashSet<Keys>(), pressed = new HashSet<Keys>();
        readonly Timer timer = new Timer { Interval = 15 };
        readonly Stopwatch watch = Stopwatch.StartNew();
        double last;
        bool clicked, mouseMoved;
        Point mouse = new Point(-1, -1);
        float scale = 1, offsetX, offsetY;

        public GameWindow()
        {
            Text = "Fishing Village";
            DoubleBuffered = true;
            BackColor = Color.FromArgb(16, 28, 44);
            AutoScaleMode = AutoScaleMode.None;
            var area = Screen.PrimaryScreen.WorkingArea;
            float s = Math.Min(area.Width * 0.9f / Game.ViewW, area.Height * 0.88f / Game.ViewH);
            ClientSize = new Size((int)(Game.ViewW * s), (int)(Game.ViewH * s));
            MinimumSize = new Size(660, 460);
            StartPosition = FormStartPosition.CenterScreen;
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingVillage");
            game = new Game(Path.Combine(folder, "save.txt"), Environment.TickCount);
            game.PlaySound = new Sounds().Play;
            timer.Tick += Tick;
            timer.Start();
        }

        protected override bool ProcessDialogKey(Keys k) { return false; } // let arrow keys and Tab reach OnKeyDown
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Alt) return; // leave Alt+F4 to Windows
            if (down.Add(e.KeyCode)) pressed.Add(e.KeyCode);
            e.SuppressKeyPress = true;
        }
        protected override void OnKeyUp(KeyEventArgs e) { down.Remove(e.KeyCode); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { clicked = true; mouse = e.Location; } }
        protected override void OnMouseMove(MouseEventArgs e) { if (e.Location != mouse) { mouse = e.Location; mouseMoved = true; } }
        protected override void OnDeactivate(EventArgs e) { down.Clear(); base.OnDeactivate(e); }
        protected override void OnFormClosing(FormClosingEventArgs e) { timer.Stop(); game.Save(); base.OnFormClosing(e); }

        int Down(Keys a, Keys b) { return down.Contains(a) || down.Contains(b) ? 1 : 0; }
        bool Pressed(Keys a, Keys b) { return pressed.Contains(a) || pressed.Contains(b); }

        void Tick(object sender, EventArgs e)
        {
            double now = watch.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, now - last);
            last = now;
            if (ActiveForm != this) { clicked = false; return; } // paused while another window is in front
            var c = new Controls
            {
                X = Down(Keys.D, Keys.Right) - Down(Keys.A, Keys.Left), Y = Down(Keys.S, Keys.Down) - Down(Keys.W, Keys.Up),
                Hold = down.Contains(Keys.Space), Press = pressed.Contains(Keys.Space),
                Use = pressed.Contains(Keys.E), Enter = pressed.Contains(Keys.Enter), Back = pressed.Contains(Keys.Escape),
                Up = Pressed(Keys.W, Keys.Up), Down = Pressed(Keys.S, Keys.Down), Log = Pressed(Keys.L, Keys.Tab), Mute = pressed.Contains(Keys.M),
                Click = clicked, MouseMoved = mouseMoved, MouseX = (mouse.X - offsetX) / scale, MouseY = (mouse.Y - offsetY) / scale
            };
            pressed.Clear(); clicked = mouseMoved = false;
            game.Update(dt, c);
            if (game.Quit) { Close(); return; }
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (ClientSize.Width < 50 || ClientSize.Height < 50) return;
            scale = Math.Min(ClientSize.Width / Game.ViewW, ClientSize.Height / Game.ViewH);
            offsetX = (int)((ClientSize.Width - Game.ViewW * scale) / 2); offsetY = (int)((ClientSize.Height - Game.ViewH * scale) / 2);
            e.Graphics.Clear(BackColor);
            game.Draw(e.Graphics, scale, offsetX, offsetY);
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
