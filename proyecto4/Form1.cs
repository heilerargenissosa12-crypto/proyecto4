using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace MazeGameApp
{
    public class Form1 : Form
    {
        private Panel player;
        private List<Panel> walls = new();
        private Panel exitPanel;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Maze Game";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            player = new Panel { Size = new Size(20, 20), BackColor = Color.Blue, Location = new Point(20, 20) };
            Controls.Add(player);

            // Example walls (you can expand)
            AddWall(60, 0, 20, 400);
            AddWall(140, 200, 400, 20);
            AddWall(400, 60, 20, 400);
            AddWall(300, 120, 200, 20);

            exitPanel = new Panel { Size = new Size(40, 60), BackColor = Color.Green, Location = new Point(720, 500) };
            Controls.Add(exitPanel);

            foreach (var w in walls) Controls.Add(w);

            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void AddWall(int x, int y, int w, int h)
        {
            var p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.Black };
            walls.Add(p);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int step = 6;
            int nx = player.Left, ny = player.Top;
            if (e.KeyCode == Keys.Left) nx -= step;
            if (e.KeyCode == Keys.Right) nx += step;
            if (e.KeyCode == Keys.Up) ny -= step;
            if (e.KeyCode == Keys.Down) ny += step;

            var rect = new Rectangle(nx, ny, player.Width, player.Height);
            foreach (var w in walls) if (rect.IntersectsWith(w.Bounds)) return;
            player.Location = new Point(nx, ny);

            if (player.Bounds.IntersectsWith(exitPanel.Bounds))
            {
                MessageBox.Show("You win!");
                player.Location = new Point(20, 20);
            }
        }
    }
}