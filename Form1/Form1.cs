using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Form1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BackColor = Color.Pink;
            // задание 6
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            // задание 8
            label9.Text = "начало работы";
            // задание 10
            textBox9.Text = "+++++";
            // задание 15
            textBox10.Text = "Готов к работе";
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            // задание 5
            label3.BackColor = Color.White;
            label4.BackColor = Color.White;
            label5.BackColor = Color.White;
            // задание 14
            button42.Enabled = true;
            button43.Enabled = true;
            button44.Enabled = true;
            button45.Enabled = true;
            // задание 17
            label14.Text = "начало работы";
            textBox15.Clear();
            // задание 18
            textBox16.Visible = false;
            button50.Visible = false;
            button51.Visible = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // задание 13
            button38.Enabled = true;
            button39.Enabled = true;
            button40.Enabled = true;
            button41.Enabled = true;
            // задание 16
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();

        }


        //==========
        // задание 1
        //==========

        private void button1_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Red;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Blue;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Yellow;
        }

        //==========
        // задание 2
        //==========
        private void button5_Click(object sender, EventArgs e)
        {
            label1.Text = "hi";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label1.Text = "bye";
        }

        //=========
        // задание3
        //=========
        private void button7_Click(object sender, EventArgs e)
        {
            label2.Text = textBox1.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label2.Text = textBox2.Text;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label2.Text = textBox3.Text;
        }

        //==========
        // задание 4
        //==========
        private void button10_Click(object sender, EventArgs e)
        {
            button10.Text = textBox4.Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            button11.Text = textBox4.Text;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            button12.Text = textBox4.Text;
        }

        //==========
        // задание 5
        //==========
        private void button13_Click(object sender, EventArgs e)
        {
            label4.BackColor = Color.Red;
            label5.BackColor = Color.Red;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            label3.BackColor = Color.Blue;
            label4.BackColor = Color.Blue;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            label3.BackColor = Color.Green;
            label5.BackColor = Color.Green;
        }

        //==========
        // задание 6
        //==========
        private void button16_Click(object sender, EventArgs e)
        {
            label6.Visible = true;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            label7.Visible = true;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            label8.Visible = true;
        }

        //==========
        // задание 7
        //==========
        private void button19_Click(object sender, EventArgs e)
        {
            this.Text = textBox5.Text;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            this.Text = textBox6.Text;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            this.Text = textBox7.Text;
        }

        //==========
        // задание 8
        //==========
        private void button22_Click(object sender, EventArgs e)
        {
            label9.Visible = false;
        }

        private void button23_Click(object sender, EventArgs e)
        {
            label9.Visible = true;
        }

        //==========
        // задание 9
        //==========

        private void button24_Click(object sender, EventArgs e)
        {
            textBox8.Visible = false;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            textBox8.Visible = true;
        }

        private void button26_Click(object sender, EventArgs e)
        {
            textBox8.Clear();
        }

        //===========
        // задание 10
        //===========
        private void button27_Click(object sender, EventArgs e)
        {
            textBox9.Text = "******";
        }

        private void button28_Click(object sender, EventArgs e)
        {
            textBox9.Clear();
        }


        //===========
        // задание 11
        //===========
        private void button29_Click(object sender, EventArgs e)
        {
            button30.Visible = !button30.Visible;
            button32.Visible = !button32.Visible;
        }

        private void button30_Click(object sender, EventArgs e)
        {
            button29.Visible = !button29.Visible;
            button31.Visible = !button31.Visible;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            button30.Visible = !button30.Visible;
            button33.Visible = !button33.Visible;
        }

        private void button32_Click(object sender, EventArgs e)
        {
            button29.Visible = !button29.Visible;
            button33.Visible = !button33.Visible;
        }

        private void button33_Click(object sender, EventArgs e)
        {
            button30.Visible = !button30.Visible;
            button32.Visible = !button32.Visible;
        }

        //===========
        // задание 12
        //===========
        private void button34_Click(object sender, EventArgs e)
        {
            label10.Visible = !label10.Visible;
            label11.Visible = !label11.Visible;
        }

        private void button35_Click(object sender, EventArgs e)
        {
            label11.Visible = !label11.Visible;
            label12.Visible = !label12.Visible;
        }

        private void button36_Click(object sender, EventArgs e)
        {
            label12.Visible = !label12.Visible;
            label13.Visible = !label13.Visible;
        }

        private void button37_Click(object sender, EventArgs e)
        {
            label10.Visible = !label10.Visible;
            label13.Visible = !label13.Visible;
        }

        //===========
        // задание 13
        //===========
        private void button38_Click(object sender, EventArgs e)
        {
            button38.Enabled = false;
        }

        private void button39_Click(object sender, EventArgs e)
        {
            button39.Enabled = false;
        }

        private void button40_Click(object sender, EventArgs e)
        {
            button40.Enabled = false;
        }

        private void button41_Click(object sender, EventArgs e)
        {
            button41.Enabled = false;
        }

        //===========
        // задание 14
        //===========
        private void button42_Click(object sender, EventArgs e)
        {
            button43.Enabled = false;
        }

        private void button43_Click(object sender, EventArgs e)
        {
            button44.Enabled = false;
        }

        private void button44_Click(object sender, EventArgs e)
        {
            button45.Enabled = false;
        }

        private void button45_Click(object sender, EventArgs e)
        {
            button42.Enabled = false;
        }

        //===========
        // задание 15
        //===========
        private void button46_Click(object sender, EventArgs e)
        {
            textBox10.Text = button46.Text;
        }

        private void button47_Click(object sender, EventArgs e)
        {
            textBox10.Text = button47.Text;
        }

        private void button48_Click(object sender, EventArgs e)
        {
            textBox10.Text = button48.Text;
        }

        //===========
        // задание 16
        //===========
        private void textBox11_Click(object sender, EventArgs e)
        {
            textBox11.Text = "1";
        }

        private void textBox12_Click(object sender, EventArgs e)
        {
            textBox12.Text = "2";
        }

        private void textBox13_Click(object sender, EventArgs e)
        {
            textBox13.Text = "3";
        }

        private void textBox14_Click(object sender, EventArgs e)
        {
            textBox14.Text = "4";
        }

        //===========
        // задание 17
        //===========
        private void button49_Click(object sender, EventArgs e)
        {
            label14.Text = textBox15.Text;
        }

        //===========
        // задание 18
        //===========
        private void button50_Click(object sender, EventArgs e)
        {
            textBox16.Enabled = false;
        }

        private void button51_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
        }

        //===========
        // задание 20
        //===========
        private void button52_Click(object sender, EventArgs e)
        {
            button53.Left = 30;
            button53.Top = 300;
            button53.Width = 130;
            button53.Height = 33;

            button54.Left = 300;
            button54.Top = 130;
            button54.Width = 30;
            button54.Height = 30;

        }

        private void button53_Click(object sender, EventArgs e)
        {
            button52.Left = 13;
            button52.Top = 13;
            button52.Width = 300;
            button52.Height = 30;

            button55.Left = 333;
            button55.Top = 30;
            button55.Width = 33;
            button55.Height = 30;
        }

        private void button54_Click(object sender, EventArgs e)
        {
            button53.Left = 130;
            button53.Top = 300;
            button53.Width = 330;
            button53.Height = 130;

            button55.Left = 300;
            button55.Top = 130;
            button55.Width = 113;
            button55.Height = 30;
        }

        private void button55_Click(object sender, EventArgs e)
        {
            button52.Left = 130;
            button52.Top = 30;
            button52.Width = 130;
            button52.Height = 33;

            button53.Left = 30;
            button53.Top = 330;
            button53.Width = 130;
            button53.Height = 33;
        }

        private void button7_Click_1(object sender, EventArgs e)
        {

        }
    }
}
