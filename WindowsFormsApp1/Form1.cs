using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        bool goup, godown, goleft, goright, isGameover;

        int score, playerSpeed;

        Random random = new Random();


        public Form1()
        {
            InitializeComponent();

            resetGame();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void keyisdown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Up)
            {
                goup =  true;
            }
            if (e.KeyCode == Keys.Down)
            {
                godown = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
            }
        }





        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                goup = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                godown = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
        }

        

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void mainGameTimer(object sender, EventArgs e)
        {

            txtScore.Text = "Score: " + score;

            if (goleft == true)
            {
                Pacman.Left -= playerSpeed;
                Pacman.Image = Properties.Resources.left;
            }
            if (goright == true)
            {
                Pacman.Left += playerSpeed;
                Pacman.Image = Properties.Resources.right;
            }
            if (godown == true)
            {
                Pacman.Top += playerSpeed;
                Pacman.Image = Properties.Resources.down;
            }
            if (goup == true)
            {
                Pacman.Top -= playerSpeed;
                Pacman.Image = Properties.Resources.up;
            }


            // Wrap around the edges of the window
            if (Pacman.Left < -10) Pacman.Left = this.ClientSize.Width;
            if (Pacman.Left > this.ClientSize.Width) Pacman.Left = -10;
            if (Pacman.Top < -10) Pacman.Top = this.ClientSize.Height;
            if (Pacman.Top > this.ClientSize.Height) Pacman.Top = -10;


            if (Pacman.Bounds.IntersectsWith(cherry.Bounds))
            {
                score++;
                txtScore.Text = "Score: " + score;
                RespawnCherry();



















            }
        }
        private void RespawnCherry()
        {
            
            int cherryX = random.Next(0, this.ClientSize.Width - cherry.Width);
            int cherryY = random.Next(0, this.ClientSize.Height - cherry.Height);

            cherry.Left = cherryX;
            cherry.Top = cherryY;
        }

        private void resetGame()
        {

            txtScore.Text = "Score: 0";
            score = 0;
            isGameover = false;
            playerSpeed = 8;

            // Reset Pacman position
            Pacman.Left = 31;
            Pacman.Top = 46;

           
            RespawnCherry();

            gameTimer.Start();





        }

        private void gameOver(string message)
        {
            isGameover = true;
            gameTimer.Stop();
            txtScore.Text = "Score: " + score + " " + message;
        }
     

   

    }
}
