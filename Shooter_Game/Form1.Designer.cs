namespace Shooter_Game
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Player = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            playerHealth = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            SuspendLayout();
            // 
            // Player
            // 
            Player.BackColor = Color.Transparent;
            Player.Image = Properties.Resources.playerShip3_orange;
            Player.Location = new Point(335, 350);
            Player.Name = "Player";
            Player.Size = new Size(98, 75);
            Player.SizeMode = PictureBoxSizeMode.AutoSize;
            Player.TabIndex = 0;
            Player.TabStop = false;
            Player.Click += Player_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // playerHealth
            // 
            playerHealth.Location = new Point(317, 430);
            playerHealth.Name = "playerHealth";
            playerHealth.Size = new Size(132, 10);
            playerHealth.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Background_2_Stars;
            ClientSize = new Size(800, 450);
            Controls.Add(playerHealth);
            Controls.Add(Player);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Player;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar playerHealth;
    }
}
