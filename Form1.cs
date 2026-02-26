namespace Flappy_Bird_Kadir_Karaoğlu
{
    public partial class Form1 : Form
    {

        int pipeSpeed = 8;
        int gravity = 5;
        int score = 0;


        public Form1()
        {
            InitializeComponent();
            Gametimer.Start();
        }

        private void gameTimer(object sender, EventArgs e)
        {
            FlappyBird.Top += gravity;
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            ScoreText.Text = "Score: " + score;


            if (pipeBottom.Left < -80)
            {
                pipeBottom.Left = 800;
                score++;
            }
            if (pipeTop.Left < -80)
            {
                pipeTop.Left = 950;
                score++;
            }

            if (FlappyBird.Bounds.IntersectsWith(pipeBottom.Bounds)
                || FlappyBird.Bounds.IntersectsWith(pipeTop.Bounds)
                || FlappyBird.Bounds.IntersectsWith(ground.Bounds))
            {
                endGame();
            }
            if (score > 5)
            {
                pipeSpeed = 15;
            }
            if (score > 10)  {
                pipeSpeed = 30;
            }   
            if (FlappyBird.Top < -25)
            {
                endGame();
            }


        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -5;
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 5;
            }
        }

        private void endGame()
        {
            Gametimer.Stop();
            ScoreText.Text += " Game Over!!!";
        }
    }
}
