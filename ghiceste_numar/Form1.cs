using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ghiceste_numar
{
    public partial class Form1 : Form
    {
        private int timpRamase;
        private Timer timer;
        private int randomNumber;
        private bool timerRunning = false;
        public Form1()
        {
            InitializeComponent();
            Random random = new Random();
            randomNumber = random.Next(0, 100);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!timerRunning)
            {
                label3.Text = "TREBUIE SA PORNESTI JOCUL MAI INTAI";
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text)) {
                label3.Text = "CASETA NU POATE FI GOALA!!!";
            }

            int input = int.Parse(textBox1.Text);

            if (input == randomNumber)
            {
                label6.Visible = true;
                label5.Visible = false;
                label4.Visible = false;
            }
            else if(input < randomNumber)
            {
                label4.Visible = true;
                label5.Visible = false;
            }
            else if (input > randomNumber)
            {
                label5.Visible = true;
                label4.Visible = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timerRunning = true;
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += timer1_Tick;

            if(radioButton1.Checked == true)
            {
                timpRamase = 30;
            }else if(radioButton2.Checked == true)
            {
                timpRamase = 15;
            } else if(radioButton3.Checked == true)
            {
                timpRamase = 10;
            }
                label2.Text = timpRamase.ToString();
            timer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timpRamase--;
            label2.Text = timpRamase.ToString();

            if(timpRamase < 0)
            {
                timer.Stop();
                MessageBox.Show("TIMPUL A EXPIRAT");
                Form1 Form1 = new Form1();
                Form1.Show();
                this.Hide();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}
