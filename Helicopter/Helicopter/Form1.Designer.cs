
namespace Helicopter
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.explosion = new System.Windows.Forms.PictureBox();
            this.player = new System.Windows.Forms.PictureBox();
            this.pillar2 = new System.Windows.Forms.PictureBox();
            this.pillar1 = new System.Windows.Forms.PictureBox();
            this.ufo = new System.Windows.Forms.PictureBox();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.BulletUFOTimer = new System.Windows.Forms.Timer(this.components);
            this.lblScore = new System.Windows.Forms.Label();
            this.lblBullet = new System.Windows.Forms.Label();
            this.btnstarten = new System.Windows.Forms.Button();
            this.btnplaymusi = new System.Windows.Forms.Button();
            this.btnrestart = new System.Windows.Forms.Button();
            this.playerLife = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BoosterTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.explosion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pillar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pillar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ufo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playerLife)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // explosion
            // 
            this.explosion.Image = global::Helicopter.Properties.Resources.explosion;
            this.explosion.Location = new System.Drawing.Point(55, 61);
            this.explosion.Name = "explosion";
            this.explosion.Size = new System.Drawing.Size(56, 49);
            this.explosion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.explosion.TabIndex = 0;
            this.explosion.TabStop = false;
            // 
            // player
            // 
            this.player.Image = global::Helicopter.Properties.Resources.Halicopter;
            this.player.Location = new System.Drawing.Point(41, 125);
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(81, 58);
            this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player.TabIndex = 0;
            this.player.TabStop = false;
            // 
            // pillar2
            // 
            this.pillar2.Image = global::Helicopter.Properties.Resources.pillar;
            this.pillar2.Location = new System.Drawing.Point(343, 321);
            this.pillar2.Name = "pillar2";
            this.pillar2.Size = new System.Drawing.Size(56, 160);
            this.pillar2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pillar2.TabIndex = 0;
            this.pillar2.TabStop = false;
            this.pillar2.Tag = "pillar";
            // 
            // pillar1
            // 
            this.pillar1.Image = global::Helicopter.Properties.Resources.pillar;
            this.pillar1.Location = new System.Drawing.Point(511, -3);
            this.pillar1.Name = "pillar1";
            this.pillar1.Size = new System.Drawing.Size(56, 160);
            this.pillar1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pillar1.TabIndex = 0;
            this.pillar1.TabStop = false;
            this.pillar1.Tag = "pillar";
            // 
            // ufo
            // 
            this.ufo.Image = global::Helicopter.Properties.Resources.alien1;
            this.ufo.Location = new System.Drawing.Point(857, 206);
            this.ufo.Name = "ufo";
            this.ufo.Size = new System.Drawing.Size(67, 64);
            this.ufo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ufo.TabIndex = 0;
            this.ufo.TabStop = false;
            // 
            // GameTimer
            // 
            this.GameTimer.Enabled = true;
            this.GameTimer.Interval = 20;
            this.GameTimer.Tick += new System.EventHandler(this.MainTimerEvent);
            // 
            // BulletUFOTimer
            // 
            this.BulletUFOTimer.Interval = 1500;
            this.BulletUFOTimer.Tick += new System.EventHandler(this.BulletUFOTimer_Tick);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.Location = new System.Drawing.Point(12, 9);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(76, 20);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Score: 0";
            // 
            // lblBullet
            // 
            this.lblBullet.AutoSize = true;
            this.lblBullet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBullet.Location = new System.Drawing.Point(822, 9);
            this.lblBullet.Name = "lblBullet";
            this.lblBullet.Size = new System.Drawing.Size(79, 20);
            this.lblBullet.TabIndex = 1;
            this.lblBullet.Text = "lBullet: 0";
            // 
            // btnstarten
            // 
            this.btnstarten.Location = new System.Drawing.Point(798, 436);
            this.btnstarten.Name = "btnstarten";
            this.btnstarten.Size = new System.Drawing.Size(126, 30);
            this.btnstarten.TabIndex = 2;
            this.btnstarten.Text = "starten";
            this.btnstarten.UseVisualStyleBackColor = true;
            this.btnstarten.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnplaymusi
            // 
            this.btnplaymusi.Location = new System.Drawing.Point(555, 433);
            this.btnplaymusi.Name = "btnplaymusi";
            this.btnplaymusi.Size = new System.Drawing.Size(120, 32);
            this.btnplaymusi.TabIndex = 3;
            this.btnplaymusi.TabStop = false;
            this.btnplaymusi.Text = "playmusik";
            this.btnplaymusi.UseVisualStyleBackColor = true;
            this.btnplaymusi.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnrestart
            // 
            this.btnrestart.Location = new System.Drawing.Point(442, 430);
            this.btnrestart.Name = "btnrestart";
            this.btnrestart.Size = new System.Drawing.Size(69, 34);
            this.btnrestart.TabIndex = 4;
            this.btnrestart.Text = "Restart";
            this.btnrestart.UseVisualStyleBackColor = true;
            this.btnrestart.Click += new System.EventHandler(this.button3_Click);
            // 
            // playerLife
            // 
            this.playerLife.BackColor = System.Drawing.Color.YellowGreen;
            this.playerLife.Location = new System.Drawing.Point(706, 12);
            this.playerLife.Name = "playerLife";
            this.playerLife.Size = new System.Drawing.Size(100, 17);
            this.playerLife.TabIndex = 5;
            this.playerLife.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.YellowGreen;
            this.pictureBox1.Location = new System.Drawing.Point(706, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 17);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // BoosterTimer
            // 
            this.BoosterTimer.Interval = 10000;
            this.BoosterTimer.Tick += new System.EventHandler(this.BoosterTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(925, 478);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.playerLife);
            this.Controls.Add(this.btnrestart);
            this.Controls.Add(this.btnplaymusi);
            this.Controls.Add(this.btnstarten);
            this.Controls.Add(this.lblBullet);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.ufo);
            this.Controls.Add(this.pillar1);
            this.Controls.Add(this.pillar2);
            this.Controls.Add(this.player);
            this.Controls.Add(this.explosion);
            this.Name = "Form1";
            this.Text = "Helicopter Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyIsDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.KeyIsUp);
            ((System.ComponentModel.ISupportInitialize)(this.explosion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pillar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pillar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ufo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playerLife)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox explosion;
        private System.Windows.Forms.PictureBox player;
        private System.Windows.Forms.PictureBox pillar2;
        private System.Windows.Forms.PictureBox pillar1;
        private System.Windows.Forms.PictureBox ufo;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Timer BulletUFOTimer;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblBullet;
        private System.Windows.Forms.Button btnstarten;
        private System.Windows.Forms.Button btnplaymusi;
        private System.Windows.Forms.Button btnrestart;
        private System.Windows.Forms.PictureBox playerLife;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer BoosterTimer;
    }
}

