using static System.Windows.Forms.LinkLabel;

namespace Tapsiriqq10
{
    public partial class Form1 : Form
    {
        int speed = 0;
        int moveSpeed = 5;
        int maxSpeed = 20;
        int minSpeed = 0;
        int carY;
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);


        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && car.Left > 0)
                car.Left -= moveSpeed;
            if (e.KeyCode == Keys.Right && car.Right < panelRoad.Width)
                car.Left += moveSpeed;
            if (e.KeyCode == Keys.Down && car.Bottom < panelRoad.Height)
                car.Top += 5;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (speed < maxSpeed)
                speed += 5;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (speed > minSpeed)
                speed -= 5;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            line1.Top += speed;
            line2.Top += speed;
            line3.Top += speed;
            if (line1.Top > panelRoad.Height) line1.Top = -80;
            if (line2.Top > panelRoad.Height) line2.Top = -80;
            if (line3.Top > panelRoad.Height) line3.Top = -80;
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            if (car.Left > 0)
                car.Left -= moveSpeed;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (car.Right < panelRoad.Width)
                car.Left += moveSpeed;
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            if (car.Bottom < panelRoad.Height)
                car.Top += moveSpeed;
        }
    }
}
