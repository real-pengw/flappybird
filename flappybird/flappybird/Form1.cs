using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappybird
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int i = 0;
        double g = 1.5;
        double v;
        double speed = 5;
        int score = 0;
        Image[] bird = new Image[]
        {
                Image.FromFile(@"image\bird1.png"),
                Image.FromFile(@"image\bird2.png"),
                Image.FromFile(@"image\bird3.png"),
                Image.FromFile(@"image\bird4.png")
        };

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                v = 10;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Hide();
            pictureBox1.Image = bird[i];
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            timer1.Interval = 100;
            timer1.Start();
            timer2.Interval = 40;
            timer2.Start();
            timer3.Interval = 750;
            timer3.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            i = (i + 1) % 4;
            pictureBox1.Image = bird[i];
            speed += 0.01;
            labelscore.Text = "Score: " + score;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            var rX = new Random();  
            v -= g;
            pictureBox1.Top -= (int)v;
            if (v >= 10)
            {
                v = 10;
            }
            else if (v <= -15) 
            {
                v = -15;
            }

            if (pictureBox1.Top >= 340)
            {
                label1.Show();
                timer2.Stop();
                timer1.Stop();
                timer3.Stop();
            }
            pipeTop.Left -= (int)speed;
            pipeBottem.Left -= (int)speed;
            if (pipeBottem.Left <= 0)
            {
                pipeBottem.Left = rX.Next(840,1540);
            }
            else if (pipeTop.Left <= 0)
            {
                pipeTop.Left = rX.Next(840, 1540);
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (pipeBottem.Left <= pictureBox1.Left)
            {
                score += 10;
            }
            if (pipeTop.Left <= pictureBox1.Left)
            {
                score += 10;
            }
        }
    }
}
