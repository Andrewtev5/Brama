using System;
using System.Drawing;
using System.Windows.Forms;

namespace Brama
{
    public partial class Form1 : Form
    {
        private Random random;
        private Timer timer1;
        private Timer timer2;
        private Timer timer3;

        public Form1()
        {
            InitializeComponent();
            random = new Random();

            timer1 = new Timer();
            timer1.Interval = 1000;
            timer1.Tick += new EventHandler(Timer1_Tick);

            timer2 = new Timer();
            timer2.Interval = 1000;
            timer2.Tick += new EventHandler(Timer2_Tick);

            timer3 = new Timer();
            timer3.Interval = 1000;
            timer3.Tick += new EventHandler(Timer3_Tick);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangePanelColor(panel1);
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangePanelColor(panel2);
            timer2.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangePanelColor(panel3);
            timer3.Start();
        }

        private void ChangePanelColor(Panel panel)
        {
            int colorChoice = random.Next(10);

            if (colorChoice < 8)
            {
                panel.BackColor = Color.Red;
            }
            else
            {
                panel.BackColor = Color.Green;
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            panel1.BackColor = SystemColors.ControlDark;
            timer1.Stop();
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            panel2.BackColor = SystemColors.ControlDark;
            timer2.Stop();
        }

        private void Timer3_Tick(object sender, EventArgs e)
        {
            panel3.BackColor = SystemColors.ControlDark;
            timer3.Stop();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}