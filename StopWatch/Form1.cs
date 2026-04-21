using System;
using System.Windows.Forms;

namespace StopWatch
{
    public partial class Form1 : Form
    {
        int hours = 0;
        int minutes = 0;
        int seconds = 0;

        Timer timer1 = new Timer();

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 1000; // 1 second
            timer1.Tick += timer1_Tick;
        }

        // START
        private void button1_Click_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        // STOP
        private void button2_Click_1(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        // RESET
        private void button3_Click_1(object sender, EventArgs e)
        {
            timer1.Stop();

            hours = 0;
            minutes = 0;
            seconds = 0;

            Hours.Text = "00";
            Minutes.Text = "00";
            Seconds.Text = "00";
        }

        // TIMER LOGIC
        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;

            if (seconds == 60)
            {
                seconds = 0;
                minutes++;
            }

            if (minutes == 60)
            {
                minutes = 0;
                hours++;
            }

            Hours.Text = $"{hours:D2}";
            Minutes.Text = $"{minutes:D2}";
            Seconds.Text = $"{seconds:D2}";
        }
    }
}