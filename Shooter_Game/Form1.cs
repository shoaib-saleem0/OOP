
using EZInput;
using Shooter_Game.Properties;
using System.Diagnostics.Metrics;
using static System.Net.WebRequestMethods;

namespace Shooter_Game
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            playerHealth.Value = 100;
        }
        PictureBox enemyblack;
        PictureBox enemyblue;
        string blackenemyDirection = "MovingRight";
        string blueenemyDirection = "MovingLeft";
        int enemyBlackTimeToFire = 5; 
        int enemyBlueTimeToFire = 8;
        int enemyBlackLastTimeToFire = 0;
        int enemyBlueLastTimeToFire = 0;
        int meteorGenerationTime = 10;
        int lastMeteorGenerationTime = 0;
        bool isblacklive = true;
        bool isbluelive = true;
        Random rand = new Random();
        List<PictureBox> fires = new List<PictureBox>();
        List<PictureBox> enemyfires = new List<PictureBox>();
        List<PictureBox> meteors = new List<PictureBox>();
        private void Form1_Load(object sender, EventArgs e)
        {
            enemyblack = createenemy(Resources.enemyBlack4);
            enemyblue = createenemy(Resources.enemyBlue4);
            this.Controls.Add(enemyblack);
            this.Controls.Add(enemyblue);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(isblacklive == false && isbluelive == false)
            {
                MessageBox.Show("YOU WON");
                this.Close();
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                Player.Left = Player.Left - 25;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                Player.Left = Player.Left + 25;
            }


            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image FireImage = Resources.laserRed01;
                PictureBox Fire = createFire(FireImage, Player);
                fires.Add(Fire);
                this.Controls.Add(Fire);
            }

            foreach (PictureBox fire in fires)
            {
                fire.Top = fire.Top - 20;
            }

            for (int i = 0; i < fires.Count; i++)
            {
                if (fires[i].Bottom < 0)
                {
                    fires.Remove(fires[i]);
                }
            }

            moveEnemy(enemyblack, ref blackenemyDirection);
            moveEnemy(enemyblue, ref blueenemyDirection);

            enemyBlackLastTimeToFire++;
            enemyBlueLastTimeToFire++;
            if (enemyBlackLastTimeToFire >= enemyBlackTimeToFire)
            {
                Image enemyfireImage = Resources.laserGreen09;
                PictureBox fire = createFire(enemyfireImage, enemyblack);
                enemyfires.Add(fire);
                this.Controls.Add(fire);
                enemyBlackLastTimeToFire = 0;
            }

            if (enemyBlueLastTimeToFire >= enemyBlueTimeToFire)
            {
                Image enemyfireImage = Resources.laserGreen09;
                PictureBox fire = createFire(enemyfireImage, enemyblue);
                enemyfires.Add(fire);
                this.Controls.Add(fire);
                enemyBlueLastTimeToFire = 0;
            }

            foreach (PictureBox fire in enemyfires)
            {
                fire.Top = fire.Top + 20;
            }

            for (int i = 0; i < enemyfires.Count; i++)
            {
                if (enemyfires[i].Top > this.Height)
                {
                    enemyfires.Remove(enemyfires[i]);
                }
            }


            foreach (PictureBox bullet in enemyfires)
            {
                if (bullet.Bounds.IntersectsWith(Player.Bounds))
                {
                    if (playerHealth.Value <= 0)
                    {
                        Player.Hide();
                        playerHealth.Hide();
                    }
                    else
                    {
                        bullet.Hide();
                        bullet.Dispose();
                        playerHealth.Value -= 10;

                    }


                }

            }
            foreach (PictureBox bullet in fires)
            {
                if (bullet.Bounds.IntersectsWith(enemyblack.Bounds))
                {
                    enemyblack.Hide();
                    isblacklive = false;
                }

                if (bullet.Bounds.IntersectsWith(enemyblue.Bounds))
                {
                    enemyblue.Hide();
                    isbluelive = false;
                }

            }

            lastMeteorGenerationTime++;
            if (lastMeteorGenerationTime >= meteorGenerationTime)
            {

                Image img = Properties.Resources.meteorGrey_small1;
                PictureBox Meteor = createMeteor(img);
                meteors.Add(Meteor);
                this.Controls.Add(Meteor);
                lastMeteorGenerationTime = 0;

            }

            foreach (PictureBox meteor in meteors)
            {
                meteor.Top = meteor.Top + 10;
            }
            

        }
        private PictureBox createMeteor(Image img)
        {
            PictureBox enemy = new PictureBox();
            int left = rand.Next(0, this.Width);
            int right = rand.Next(0, img.Height + 20);

            enemy.Left = left;
            enemy.Top = Top;
            enemy.Height = img.Height;
            enemy.Width = img.Width;
            enemy.BackColor = Color.Transparent;
            enemy.Image = img;
            return enemy;
        }
        private PictureBox createFire(Image fireImage, PictureBox source)
        {
            PictureBox Fire = new PictureBox();
            Image firstimage = Resources.laserRed01;
            Fire.Image = firstimage;
            Fire.Width = firstimage.Width;
            Fire.Height = firstimage.Height;
            Fire.BackColor = Color.Transparent;
            System.Drawing.Point firelocation = new System.Drawing.Point();
            firelocation.X = source.Left + (source.Width / 2) - 5;
            firelocation.Y = source.Top;
            Fire.Location = firelocation;
            return Fire;

        }
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left += 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left -= 10;
            }
            if ((enemy.Left + enemy.Width) > this.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }
        private PictureBox createenemy(Image img)
        {
            PictureBox enemy = new PictureBox();
            int left = rand.Next(30, this.Width);
            int right = rand.Next(5, img.Height + 20);

            enemy.Left = left;
            enemy.Top = Top;
            enemy.Height = img.Height;
            enemy.Width = img.Width;
            enemy.BackColor = Color.Transparent;
            enemy.Image = img;
            return enemy;

        }

        private void Player_Click(object sender, EventArgs e)
        {

        }

        private void playerHealth_Click(object sender, EventArgs e)
        {

        }
    }
}
