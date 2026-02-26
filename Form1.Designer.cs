namespace Flappy_Bird_Kadir_Karaoğlu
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
            pipeTop = new PictureBox();
            pipeBottom = new PictureBox();
            FlappyBird = new PictureBox();
            ground = new PictureBox();
            ScoreText = new Label();
            Gametimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pipeTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeBottom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FlappyBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ground).BeginInit();
            SuspendLayout();
            // 
            // pipeTop
            // 
            pipeTop.Image = Properties.Resources._38_388476_flappy_bird_pipes_png_bottlebottom;
            pipeTop.Location = new Point(447, -15);
            pipeTop.Name = "pipeTop";
            pipeTop.Size = new Size(93, 237);
            pipeTop.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeTop.TabIndex = 0;
            pipeTop.TabStop = false;
            // 
            // pipeBottom
            // 
            pipeBottom.Image = Properties.Resources._38_388476_flappy_bird_pipes_png_bottle;
            pipeBottom.Location = new Point(447, 389);
            pipeBottom.Name = "pipeBottom";
            pipeBottom.Size = new Size(93, 222);
            pipeBottom.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeBottom.TabIndex = 1;
            pipeBottom.TabStop = false;
            // 
            // FlappyBird
            // 
            FlappyBird.Image = Properties.Resources.flappy_bird21;
            FlappyBird.Location = new Point(55, 252);
            FlappyBird.Name = "FlappyBird";
            FlappyBird.Size = new Size(73, 69);
            FlappyBird.SizeMode = PictureBoxSizeMode.Zoom;
            FlappyBird.TabIndex = 2;
            FlappyBird.TabStop = false;
            // 
            // ground
            // 
            ground.Image = Properties.Resources.ground1;
            ground.Location = new Point(-5, 605);
            ground.Name = "ground";
            ground.Size = new Size(778, 198);
            ground.SizeMode = PictureBoxSizeMode.StretchImage;
            ground.TabIndex = 3;
            ground.TabStop = false;
            // 
            // ScoreText
            // 
            ScoreText.AutoSize = true;
            ScoreText.BackColor = Color.Yellow;
            ScoreText.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ScoreText.Location = new Point(195, 618);
            ScoreText.Name = "ScoreText";
            ScoreText.Size = new Size(163, 36);
            ScoreText.TabIndex = 4;
            ScoreText.Text = "Scores : 0";
            // 
            // Gametimer
            // 
            Gametimer.Interval = 20;
            Gametimer.Tick += gameTimer;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(749, 652);
            Controls.Add(ScoreText);
            Controls.Add(FlappyBird);
            Controls.Add(ground);
            Controls.Add(pipeBottom);
            Controls.Add(pipeTop);
            Cursor = Cursors.SizeNS;
            Name = "Form1";
            Text = "Flappy-Bird-Kadir-Karaoglu";
            KeyDown += gamekeyisdown;
            KeyUp += gamekeyisup;
            ((System.ComponentModel.ISupportInitialize)pipeTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeBottom).EndInit();
            ((System.ComponentModel.ISupportInitialize)FlappyBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)ground).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pipeTop;
        private PictureBox pipeBottom;
        private PictureBox FlappyBird;
        private PictureBox ground;
        private Label ScoreText;
        private System.Windows.Forms.Timer Gametimer;
    }
}
