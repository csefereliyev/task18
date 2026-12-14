namespace task18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            pictureBox1.Visible = false;

        }
        int score;
        int timeleft;
        Random random = new Random();
        private void button1_Click(object sender, EventArgs e)
        {
            score = 0;
            timeleft = 30;
            label2.Text = "0";
            label3.Text = "30";
            pictureBox1.Visible = true;
            pictureBox1.Location = new Point(random.Next(0, 500), random.Next(0, 900));
            timer1.Start();
            timer2.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Location = new Point(random.Next(0, 500), random.Next(0, 900));
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timeleft--;
            label3.Text = timeleft.ToString();
            if (timeleft <= 0)
            {
                timer1.Stop();
                timer2.Stop();
                pictureBox1.Visible = false;
                MessageBox.Show("Oyun bitdi");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            score++;
            label2.Text=score.ToString();
            pictureBox1.Location = new Point(random.Next(0, 500), random.Next(0, 900));
            timer1.Stop();
            timer1.Start();
        }
    }
}
