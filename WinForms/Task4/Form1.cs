namespace Task4
{
    public partial class Form1 : Form
    {
        private bool isLeftDown = false;
        private bool isRightDown = false;
        private const int paintSize = 30;

        public Form1()
        {
            InitializeComponent();

            this.BackColor = Color.Blue;

            this.MouseDown += PaintForm_MouseDown;
            this.MouseMove += PaintForm_MouseMove;
            this.MouseUp += PaintForm_MouseUp;
        }

        private void PaintForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                isLeftDown = true;
            else if (e.Button == MouseButtons.Right)
                isRightDown = true;

            PaintAtPoint(e.Location);
        }

        private void PaintForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (isLeftDown || isRightDown)
                PaintAtPoint(e.Location);
        }

        private void PaintForm_MouseUp(object sender, MouseEventArgs e)
        {
            isLeftDown = false;
            isRightDown = false;
        }

        private void PaintAtPoint(Point location)
        {
            Color color = isLeftDown ? Color.Black : Color.Blue;
            using (Graphics g = this.CreateGraphics())
            {
                using (SolidBrush brush = new SolidBrush(color))
                {
                    g.FillRectangle(brush, location.X - paintSize / 2, location.Y - paintSize / 2, paintSize, paintSize);
                }
            }
        }
    }
}
