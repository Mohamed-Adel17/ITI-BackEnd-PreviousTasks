

namespace Task5
{
    public partial class Form1 : Form
    {
        private int ballX = 0;
        private int ballY;
        private int ballDiameter = 60;
        private int step = 5;
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.Width = 800;
            this.Height = 600;

            ballY = this.ClientSize.Height / 2 - ballDiameter / 2;

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 25;
            timer.Tick += Timer_Tick;
            timer.Start();

            this.Paint += MovingBallForm_Paint;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ballX += step;

       
            if (ballX > this.ClientSize.Width)
            {
                ballX = -ballDiameter;
            }

            this.Invalidate(); 
        }

        private void MovingBallForm_Paint(object sender, PaintEventArgs e)
        {
            using (Brush brush = new SolidBrush(Color.Red))
            {
                e.Graphics.FillEllipse(brush, ballX, ballY, ballDiameter, ballDiameter);
            }
        }
    }
}
