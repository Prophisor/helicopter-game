using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;
using System.Reflection;
using WMPLib;



namespace Helicopter
{
    public partial class Form1 : Form
    {
        // Global Variablen
        bool goUp, goDown, goLeft, goRight, shot, gameOver;
        int score = 0;
        int speed = 8;
        int UFOspeed = 10;
        int playerSpeed = 7;
        int index = 0;
      
        Random rand = new Random();
        int playerBulletCount = 3;
        PictureBox explosionUFO = new PictureBox();
        PictureBox Bo = new PictureBox();
        PictureBox explosionPlayer = new PictureBox();
        PictureBox AddPlayerLife = new PictureBox();
        int playerLifeCount = 100;
        Timer addLifeTime = new Timer();

        //private Control x;

        public Form1()
        {
            InitializeComponent();
            explosion.Visible = false;
            // btnplaymusi.Enabled = false;
            btnrestart.Enabled = false;
            btnstarten.Enabled = false;
            btnplaymusi.Enabled = false;
            playerLife.Width = 100;
            // StartSound();
            //BackgroundSound();
            //  ShootSound();
            //ExplosionSound();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            //BackgroundSound();
            BulletUFOTimer.Start();
            BoosterTimer.Start();
            // ShootSound();
            // StartSound();
        }

        private void MainTimerEvent(object sender, EventArgs e)
        {
           
            
            lblScore.Text = "Score: " + score;
            if (playerBulletCount >= 0)
            {
                lblBullet.Text = "Bullet: " + playerBulletCount;
            }

            if (goUp == true && player.Top > 0)
            {
                player.Top -= playerSpeed;
            }
            if (goDown == true && player.Top + player.Height < this.ClientSize.Height)
            {
                player.Top += playerSpeed;
            }

            if (goRight == true && player.Right < this.ClientSize.Width)
            {
                player.Left += playerSpeed;
            }
            if (goLeft == true && player.Left > 0)
            {
                player.Left -= playerSpeed;
            }

            ufo.Left -= UFOspeed;
            if (ufo.Left + ufo.Width < 0)
            {
                ChangeUfa();
            }

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "pillar")
                {
                    x.Left -= speed;
                    if (x.Left < -200)
                    {
                        x.Left = 1000;
                    }
                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {

                        ExplosionPlayer();
                        GameOver();


                    }
                }
                if (x is PictureBox && (string)x.Tag == "bullet")
                {
                    x.Left += 25;
                    if (x.Left > 941)
                    {
                        RemoveBullet(((PictureBox)x));
                    }
                    if (ufo.Bounds.IntersectsWith(x.Bounds))
                    {
                        ExplosionUFO(x);
                        RemoveBullet(((PictureBox)x));
                        score += 1;
                        ChangeUfa();
                    }
                    if (pillar1.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBullet(((PictureBox)x));
                    }
                    if (pillar2.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBullet(((PictureBox)x));
                    }
                }



                if (x is PictureBox && (string)x.Tag == "bulletUFO")
                {
                    x.Left -= 25;
                    if (x.Left > 941)
                    {
                        RemoveBulletUFO(((PictureBox)x));
                    }
                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        PlayerLIFE();
                        RemoveBulletUFO(((PictureBox)x));


                    }
                    if (pillar1.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBulletUFO(((PictureBox)x));
                    }
                    if (pillar2.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBulletUFO(((PictureBox)x));
                    }
                }
            }
            if (player.Bounds.IntersectsWith(ufo.Bounds))
            {
                ExplosionPlayer();
                GameOver();
            }
            if (player.Bounds.IntersectsWith(Bo.Bounds))
            {
                PlayerLifeCount();
            }
            ChangeSpeed();
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                goUp = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
            }
            if (e.KeyCode == Keys.Space && shot == false && gameOver == false)
            {
                MakeBullet();
                shot = true;
                ShootSound();
                playerBulletCount--;
            }
            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }
            if (shot == true)
            {
                shot = false;
                //  playerBulletCount++;
            }

            if (e.KeyCode == Keys.Enter && gameOver == true)
            {
                RestartGame();
            }
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
        }
        private void RestartGame()
        {
            // Code zum Neustarten des Spiels

            foreach (Control control in this.Controls)
            {
                if (control is PictureBox && (string)control.Tag == "bulletUFO")
                {
                    RemoveBulletUFO(((PictureBox)control));
                }
            }
            foreach (Control control in this.Controls)
            {
                if (control is PictureBox && (string)control.Tag == "bullet")
                {
                    RemoveBullet(((PictureBox)control));
                }
            }
            
            goUp = false;
            goDown = false;
            goRight = false;
            goLeft = false;
            shot = false;
            gameOver = false;
          
            score = 0;
            speed = 10;
            UFOspeed = 11;
            lblScore.Text = "Score: " + score;
            lblBullet.Text = "Bullet: " + playerBulletCount;
            //this.Controls.Add(pillar1);
            //this.Controls.Add(pillar2);
            //this.Controls.Add(ufo);
            //this.Controls.Add(player);
            //this.Controls.Add(explosion);
            //BulletUFOTimer.Start();
            ChangeUfa();
            player.Top = 125;
            pillar1.Left = 515;
            pillar2.Left = 160;
            playerBulletCount = 3;
            GameTimer.Start();
            explosion.Visible = false;
            playerLifeCount = 100;
            playerLife.Width = 100;
            pictureBox1.Width = 100;
            pictureBox1.BackColor = Color.YellowGreen;
            playerLife.BackColor = Color.YellowGreen;
            RemoveAddPlayerLIFE();
            



        }
        private void GameOver()
        {
            pictureBox1.BackColor = Color.Red;
            playerLife.BackColor = Color.Red;
            GameTimer.Stop();
            lblScore.BringToFront();
            lblScore.Text = "Score: " + score + " Game over, press enter to retry!";
            lblBullet.Text = "Bullet: " + playerBulletCount;
            gameOver = true;

        }

        private void RemoveBullet(PictureBox bullet)
        {
            this.Controls.Remove(bullet);
            // komplett entfernen
            bullet.Dispose();
            playerBulletCount++;
        }
        private void RemoveBulletUFO(PictureBox bulletUFO)
        {
            this.Controls.Remove(bulletUFO);
            // komplett entfernen
            bulletUFO.Dispose();
        }

        private void MakeBullet()
        {
            if (playerBulletCount <= 3 || playerBulletCount <= 0)
            {
                PictureBox bullet = new PictureBox();
                bullet.BackColor = Color.Maroon;
                bullet.Height = 3;
                bullet.Width = 8;
                // Wo die Schüsse starten
                bullet.Left = player.Left + player.Width;
                bullet.Top = player.Top + player.Height / 2;
                bullet.Tag = "bullet";
                this.Controls.Add(bullet);
                // ShootSound();
            }

        }

        private void MakeBulletUFO()
        {
            //PictureBox bulletUFO = new PictureBox();
            //bulletUFO.BackColor = Color.Olive;
            //bulletUFO.Height = 3;
            //bulletUFO.Width = 8;
            //// Wo die Schüsse starten
            //bulletUFO.Left = ufo.Left;
            //bulletUFO.Top = ufo.Top + ufo.Height / 2;
            //bulletUFO.Tag = "bulletUFO";
            //this.Controls.Add(bulletUFO);
            //ShootSound();


            PictureBox bulletUFO = new PictureBox();
            bulletUFO.BackColor = Color.Olive;
            bulletUFO.Height = 3;
            bulletUFO.Width = 8;
            bulletUFO.Tag = "bulletUFO";
            this.Controls.Add(bulletUFO);

            // Die Position des Spielers verwenden, um die Position des Schusses zu berechnen
            int playerX = player.Left + player.Width / 2;          
            int playerY = player.Top + player.Height / 2;
            
            int ufoX = ufo.Left;
            int ufoY = ufo.Top + ufo.Height / 2;
            int deltaX = playerX - ufoX;
            int deltaY = playerY - ufoY;
            double angle = Math.Atan2(deltaY, deltaX);
            int bulletSpeed = 10;
            int bulletXSpeed = (int)(bulletSpeed * Math.Cos(angle));
            int bulletYSpeed = (int)(bulletSpeed * Math.Sin(angle));

            bulletUFO.Left = ufo.Left;
            bulletUFO.Top = ufo.Top + ufo.Height / 2;

            // Die Geschwindigkeit des Schusses setzen, um auf den Spieler ausgerichtet zu sein
            bulletUFO.Tag = "bulletUFO";
            this.Controls.Add(bulletUFO);
            BulletUFOTimer.Enabled = true;
            BulletUFOTimer.Start();
            bulletUFO.BringToFront();
            bulletUFO.Location = new Point(ufo.Left, ufo.Top + ufo.Height / 2);
            bulletUFO.Visible = true;
            bulletUFO.BringToFront();
            //bulletMove = true;
            bulletUFO.Left += bulletXSpeed;
            bulletUFO.Top += bulletYSpeed;






        }

        private void ChangeUfa()
        {
            if (index > 5)
            {
                index = 1;
            }
            else
            {
                index += 1;
            }

            switch (index)
            {
                case 1:

                    ufo.Image = Properties.Resources.alien1;
                    ufo.BackColor = Color.Transparent;

                    break;
                case 2:

                    ufo.Image = Properties.Resources.alien2;
                    ufo.BackColor = Color.Transparent;
                    break;
                case 3:

                    ufo.Image = Helicopter.Properties.Resources.alien3;
                    ufo.BackColor = Color.Transparent;
                    break;
                case 4:
                    ufo.Image = Helicopter.Properties.Resources.alien4;
                    ufo.BackColor = Color.Transparent;
                    break;
                case 5:
                    ufo.Image = Helicopter.Properties.Resources.alien5;
                    ufo.BackColor = Color.Transparent;
                    break;
            }
            ufo.Left = 1000;
            ufo.Top = rand.Next(20, this.ClientSize.Height - ufo.Height);
        }

        private void BulletUFOTimer_Tick(object sender, EventArgs e)
        {
           
            BulletUFOTimer.Start();
            MakeBulletUFO();

        }

        private void ChangeSpeed()
        {
            if (score > 0)
            {
               // MovePlayer();
            }
            

            if (score > 10)
            {              
                speed = 12;
                UFOspeed = 12;
                this.BackColor = Color.IndianRed;
            }
            if (score > 15)
            {               
                speed = 13;
                UFOspeed = 14;
                this.BackColor = Color.DeepSkyBlue;
            }
            if (score > 20)
            {
              
                speed = 12;
                UFOspeed = 15;
            }
        }

        
        
        private void ExplosionPlayer()
        {
            explosion.Visible = true;
            player.Controls.Add(explosion);
            explosion.Location = new Point(40, 5);
            explosion.BackColor = Color.Transparent;
            explosion.BringToFront();
            //ExplosionSound();

            Timer explosionPlayerTimer = new Timer();
            explosionPlayerTimer.Interval = 1000;
            explosionPlayerTimer.Tick += (sender, args) =>
            {
                this.Controls.Remove(explosion);
                explosionPlayerTimer.Stop();
            };
            explosionPlayerTimer.Start();
        }

        private void ExplosionUFO(Control x)
        {
            explosionUFO.Image = Properties.Resources.explosion;
            explosionUFO.SizeMode = PictureBoxSizeMode.StretchImage;
            explosionUFO.Location = x.Location;
            explosionUFO.Height = 51;
            explosionUFO.Width = 52;
            explosionUFO.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(explosionUFO);
            // ExplosionSound();

            Timer explosionUFoTimer = new Timer();
            explosionUFoTimer.Interval = 700;
            explosionUFoTimer.Tick += (sender, args) =>
            {
                this.Controls.Remove(explosionUFO);
                explosionUFoTimer.Stop();
            };
            explosionUFoTimer.Start();
        }
        private void ExplosionSound()
        {
            // Die hit.wav liegt in Debug Ordner. sie soll mit exe immer zusammen sein. sonnst kommt einen Fehler
            // SoundPlayer explosionSound = new System.Media.SoundPlayer(@"hit.wav");

            // die hit Datei durch Properties -> Resourses.resx -> Audio -> Hinzufügen und unten auf rechte Setie in Eigenschaft muss Persistence zu Enbedded in .resx
            // so wird die Datei in Resources als audio anerkannt. 
            SoundPlayer explosionSound = new SoundPlayer(@"C:\BackgroundSound.wav");
            Console.WriteLine(explosionSound);
            explosionSound.Play();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GameTimer.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            ExplosionSound();
            btnplaymusi.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RestartGame();
            GameTimer.Enabled = true;
        }

        private void ShootSound()
        {
            System.Media.SoundPlayer backgroundSound = new System.Media.SoundPlayer(Properties.Resources.ShootSound1);
            backgroundSound.Play();
        }
        private void BackgroundSound()
        {
            //System.Media.SoundPlayer backgroundSound = new System.Media.SoundPlayer(@"C: \Users\Abde_Siyamend\Desktop\Debug\BackgroundSound.wav");
            //backgroundSound.Play();
        }

        private void StartSound()
        {
            //    WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();
            //    wplayer.URL = "StartSound.mp3";
            //   // wplayer.URL = new Uri(Application.StartupPath + "\\Resources\\StartSound.mp3").AbsolutePath;
            //   // wplayer.URL = @"C: \Users\Abde_Siyamend\Desktop\Neuer Ordner\BackgroundSound.wav";
            //    wplayer.controls.play();

            //    //Assembly assembly = Assembly.GetExecutingAssembly();
            //    //Stream stream = assembly.GetManifestResourceStream("Helicopter.StartSound.mp3");
            //    //SoundPlayer soundPlayer = new SoundPlayer(stream);
            //    //soundPlayer.Play();
            //    //"D:\Entwicklung\C#-Programme\Helicopter\Helicopter\Resources\StartSound.mp3"
            //    // SoundPlayer sound = new SoundPlayer(Helicopter.Properties.Resources.BackgroundSound);
            //    // sound.Play();
        }


        private void PlayerLIFE()
        {
            if (playerLifeCount > 35)
            {
                playerLifeCount -= 35;
                playerLife.Width = playerLifeCount;
                Console.WriteLine(playerLife.Width);
                playerLife.BringToFront();
                playerLife.BackColor = Color.YellowGreen;
                pictureBox1.BackColor = Color.Red;

            }
            else
            {
                pictureBox1.BackColor = Color.Red;
                playerLife.BackColor = Color.Red;
                ExplosionPlayer();
                GameOver();
            }
        }
        private void AddPlayerLIFE()
        {
            //if (playerLifeCount < 100)
            //{
            //    AddPlayerLife.Image = Properties.Resources.shoot2;
            //    AddPlayerLife.SizeMode = PictureBoxSizeMode.StretchImage;
            //    AddPlayerLife.Height = 30;
            //    AddPlayerLife.Width = 18;
            //    AddPlayerLife.Location = new Point(41, 433);
            //    this.Controls.Add(AddPlayerLife);
            //    AddPlayerLife.BackColor = System.Drawing.Color.Transparent;
               
            //    //AddPlayerLife.Location = new Point((this.ClientSize.Width - AddPlayerLife.Width) / 2, (this.ClientSize.Height - AddPlayerLife.Height) / 2);
              

            //}


        }

        private void BoosterTimer_Tick(object sender, EventArgs e)
        {
           // BoosterTimer.Start();
           // AddPlayerLIFE();
            TT();
        }

        
        private void PlayerLifeCount()
        {

            if (playerLifeCount < 100)
            {
                RemoveAddPlayerLIFE();
                playerLifeCount += 35;
                playerLife.Width = playerLifeCount;
                playerLife.BackColor = Color.YellowGreen;
            }
        }
        private void RemoveAddPlayerLIFE()
        {
            this.Controls.Remove(Bo);
            AddPlayerLife.Dispose();
        }
        // Boster
        private void TT()
        {
            //Bo.Image = Properties.Resources.shoot3;
            //Bo.SizeMode = PictureBoxSizeMode.StretchImage;
            //// Bo.Location = t.Location;
            //Bo.Location = new Point(41, 333);
            //Bo.Height = 50;
            //Bo.Width = 60;
            //Bo.BackColor = System.Drawing.Color.Transparent;
            //this.Controls.Add(Bo);
            //// ExplosionSound();
            ///

            Bo.Image = Properties.Resources.shoot3;
            Bo.SizeMode = PictureBoxSizeMode.StretchImage;
            Bo.Height = 50;
            Bo.Width = 60;
            Bo.BackColor = System.Drawing.Color.Transparent;

            // Zufällige X- und Y-Koordinaten innerhalb der Grenzen des Formulars generieren
            Random random = new Random();
            int maxX = this.ClientSize.Width - Bo.Width ; // maximale x-Koordinate
            int maxY = this.ClientSize.Height - Bo.Height; // maximale y-Koordinate
            int randomX = random.Next(maxX);
            int randomY = random.Next(maxY);
            Bo.Location = new Point(randomX, randomY);

            this.Controls.Add(Bo);

            Timer ttimer = new Timer();
            ttimer.Interval = 3000;
            ttimer.Tick += (Ssender, args) =>
            {
                this.Controls.Remove(Bo);
                ttimer.Stop();
            };
            ttimer.Start();
        }
        private void MovePlayer()
        {
            goRight = true;
            goLeft = false;
            goDown = false;
            goUp = false;

            if (goRight = true && player.Right < this.ClientSize.Width + player.Width)
            {
                this.Controls.Remove(pillar1);
                this.Controls.Remove(pillar2);
                this.Controls.Remove(ufo);
                this.Controls.Remove(explosion);
                BulletUFOTimer.Stop();
                // GameTimer.Stop();
                player.Left += playerSpeed;
            }
        }

        //private void MakeBulletUFO1()
        //{
            
        //    // Erstellen einer neuen PictureBox für den Schuss
        //    PictureBox bulletUFO = new PictureBox();
        //    bulletUFO.BackColor = Color.Olive;
        //    bulletUFO.Height = 3;
        //    bulletUFO.Width = 8;
        //    bulletUFO.Tag = "bulletUFO";
        //    this.Controls.Add(bulletUFO);

        //    // Berechnen der Schussposition
        //    int playerX = player.Left + player.Width / 2;
        //    int playerY = player.Top + player.Height / 2;

        //    int ufoX = ufo.Left;
        //    int ufoY = ufo.Top + ufo.Height / 2;

        //    int deltaX = playerX - ufoX;
        //    int deltaY = playerY - ufoY;

        //    double angle = Math.Atan2(deltaY, deltaX);
        //    int bulletSpeed = 10;

        //    int bulletXSpeed = (int)(bulletSpeed * Math.Cos(angle));
        //    int bulletYSpeed = (int)(bulletSpeed * Math.Sin(angle));

        //    // Positionieren des Schusses auf dem UFO
        //    bulletUFO.Left = ufo.Left;
        //    bulletUFO.Top = ufo.Top + ufo.Height / 2;

        //    // Aktualisieren der Schusspositionen in jedem Schritt
        //    while (bulletUFO.Left >= 0 && bulletUFO.Left <= this.ClientSize.Width &&
        //           bulletUFO.Top >= 0 && bulletUFO.Top <= this.ClientSize.Height)
        //    {
        //        bulletUFO.Left += bulletXSpeed;
        //        bulletUFO.Top += bulletYSpeed;
        //        // Überprüfen, ob der Schuss den Spieler trifft
        //        if (bulletUFO.Bounds.IntersectsWith(player.Bounds))
        //        {
        //           // playerHit();
        //            bulletUFO.Dispose();
        //            break;
        //        }
        //        // Aktualisieren der Schussposition in jedem Timer-Schritt
        //        Application.DoEvents();
        //        System.Threading.Thread.Sleep(20);
        //    }
        //    // Entfernen des Schusses, wenn er den Rand erreicht
        //    if (bulletUFO.Left < 0 || bulletUFO.Left > this.ClientSize.Width ||
        //        bulletUFO.Top < 0 || bulletUFO.Top > this.ClientSize.Height)
        //    {
        //        bulletUFO.Dispose();
        //    }
       // }

    }
}
