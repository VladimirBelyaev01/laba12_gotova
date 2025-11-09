using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HomeWork
{
    public partial class Form1 : Form
    {

        private int time = 10;
        private int najatia = 0;
        private bool play = false;

        public Form1()
        {
            InitializeComponent();
            label1.Text = $"Время: {time}";
            label2.Text = $"Нажатий: {najatia}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!play)
            {

                play = true;
                timer1.Start();
            }

            najatia++;
            label1.Text = $"Время: {time}";
            label2.Text = $"Нажатий: {najatia}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            time = 10;
            najatia = 0;
            play = false;
            button1.Enabled = true;
            label1.Text = $"Время: {time}";
            label2.Text = $"Нажатий: {najatia}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            label1.Text = $"Время: {time}";
            label2.Text = $"Нажатий: {najatia}";

            if (time <= 0)
            {
                timer1.Stop();
                button1.Enabled = false;
                MessageBox.Show($"Ваш результат: {najatia} кликов");
            }
        }
    }
}
