using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mario
{
    public partial class Form1 : Form
    {
        int st_bx = 0, dr_bx = 0, bx = 0;

        int st_px = 0, dr_px = 0, px, force = 20, fall = 10;

        Timer gameTime = new Timer();
        Timer gameover = new Timer();   

        int clientWidth;

        bool jumping = false, falling = false;

        bool moving = true;
        bool key = false;
        
        int coins = 0;

        int count = 0;

        public Form1()
        {
            InitializeComponent();

            clientWidth = ClientRectangle.Width;

            px = player.Location.X;

            lblCounter.Text = "X " + coins;

            InitGameTime();
            InitOver();
        }

        private void InitOver()
        {
            gameover.Interval = 1000;
            gameover.Tick += overing;
        }

        private void overing(object sender, EventArgs e)
        {
            count++;

            if(count == 3)
            {
                gameover.Stop();
                Environment.Exit(0);
            }
        }

        private void InitGameTime()
        {
            gameTime.Interval = 1;
            gameTime.Tick += TickTock;
            gameTime.Start();
        }

        private void TickTock(object sender, EventArgs e)
        {
            if(player.Top > 600)
            {
                gameTime.Stop();
                lblOver.Text = "You died!";
                lblOver.BringToFront();
                gameover.Start();
            }

            falling = true;                  

            foreach (PictureBox pic in this.Controls.OfType<PictureBox>())
            {
                if (pic.Tag == "platform" && player.Bounds.IntersectsWith(pic.Bounds))
                {
                    // bot collision
                    if (player.Top < pic.Top && player.Bottom < pic.Bottom && player.Bottom > pic.Top && (player.Right > pic.Left || player.Left < pic.Right))
                    {
                        falling = false;
                        player.Top = pic.Top - player.Height + 1;
                    }

                    // top collision
                    if(player.Top > pic.Top && player.Bottom > pic.Bottom && player.Top < pic.Bottom && (player.Right > pic.Left || player.Left < pic.Right))
                    {
                        jumping = false;
                        falling = true;
                    }
                }

                if(pic.Tag == "coin" && player.Bounds.IntersectsWith(pic.Bounds))
                {
                    coins++;
                    this.Controls.Remove(pic);
                    lblCounter.Text = "X " + coins;
                }

                if(pic.Tag == "key" && player.Bounds.IntersectsWith(pic.Bounds))
                {
                    key = true;
                    door.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory + @"resources\door-open.jpg");
                    this.Controls.Remove(pic);
                }
                
                if(pic.Tag == "door" && player.Bounds.IntersectsWith(pic.Bounds) && key)
                {
                    gameTime.Stop();
                    lblOver.Text = "You win!";
                    lblOver.BringToFront();
                    gameover.Start();
                }
            }

            if (jumping && force > 0)
            {
                player.Top -= force;
                force -= 1;
            }
            else
            {
                if (force == 0)
                {
                    jumping = false;
                }
            }

            if (falling && !jumping)
            {
                player.Top += fall;
            }

            if (moving)  // daca se poate misca playeru
            {
                if (px + dr_px + 30 <= clientWidth / 2 || px + st_px + 30 >= clientWidth / 2)   // daca playeru nu-i in centru
                {
                    if (px + st_px + dr_px >= 0 && px + st_px + dr_px + player.Width <= clientWidth)  // daca playeru nu iese din client
                    {
                        px = px + dr_px + st_px;

                        player.Location = new Point(px, player.Location.Y);
                    }
                }
                else
                {
                    px = px + dr_px + st_px;

                    player.Location = new Point(px, player.Location.Y);

                    moving = false;  // se poate misca backgroundu
                }
            }
            else   // daca se pot misca backgroundu si obiectele
            {
                if (bx + dr_bx >= -(background.Width - clientWidth) && bx + st_bx <= 0)  // daca clientul contine o parte doar din background
                {
                    bx = bx + dr_bx + st_bx;

                    background.Location = new Point(bx, background.Location.Y);

                    foreach (PictureBox pic in this.Controls.OfType<PictureBox>())
                    {
                        if (pic.Tag == "platform" || pic.Tag == "coin" || pic.Tag == "door" || pic.Tag == "key")
                        {
                            int picx = pic.Location.X + dr_bx + st_bx;

                            pic.Location = new Point(picx, pic.Location.Y);
                        }
                    }
                }
                else  // daca clientul a ajuns la un capat al backgroundului
                {
                    moving = true;  // se poate misca playeru
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.A)
            {
                st_bx = +6;
                st_px = -6;

                player.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory + @"resources\playerl.jpg");
            }
            if(e.KeyCode == Keys.D)
            {
                dr_bx = -6;
                dr_px = +6;
                player.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory + @"resources\player.jpg");
            }
            if(e.KeyCode == Keys.Space && !jumping && !falling)
            {
                jumping = true;
                force = 20;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.A)
            {
                st_bx = 0;
                st_px = 0;
            }
            if(e.KeyCode == Keys.D)
            {
                dr_bx = 0;
                dr_px = 0;
            }
        }
    }
}
