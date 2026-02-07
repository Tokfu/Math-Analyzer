using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;  
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Math_Analyzer
{
    public partial class MathAnalyzer : Form
    {
        public MathAnalyzer()
        {
            InitializeComponent();
        }
       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            double value;
            double.TryParse(textBox1.Text, out value);

        }
           
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            double value;
            double.TryParse(textBox3.Text, out value);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            double value;
            double.TryParse(textBox2.Text, out value);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5, result;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double abValue1 = Math.Abs(num1);
            double abValue2 = Math.Abs(num2);
            double abValue3 = Math.Abs(num3);
            double abValue4 = Math.Abs(num4);
            double abValue5 = Math.Abs(num5);

            double sqr1 = Math.Round(Math.Sqrt(num1), 2);
            double sqr2 = Math.Round(Math.Sqrt(num2), 2);
            double sqr4 = Math.Round(Math.Sqrt(num3), 2);
            double sqr3 = Math.Round(Math.Sqrt(num4), 2);
            double sqr5 = Math.Round(Math.Sqrt(num5), 2);

            double floorVal1 = Math.Floor(num1);
            double floorVal2 = Math.Floor(num2);
            double floorVal3 = Math.Floor(num3);
            double floorVal4 = Math.Floor(num4);
            double floorVal5 = Math.Floor(num5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);

            labelResult.Text =$"Absolute Value: {abValue1}, {abValue2}, {abValue3}, {abValue4}, {abValue5}\n"  +
                $"\nSquare Root: {sqr1}, {sqr2}, {sqr3}, {sqr4}, {sqr5}\n" +
                $"\nAbsolute Value: {floorVal1},{floorVal2}, {floorVal3}, {floorVal4}, {floorVal1}\n" +
                $"\nMinimum: {min} \n" + 
                $"\nMaximum: {max}" ;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void MaxValue_Click(object sender, EventArgs e)
        {

        }

        private void MinValue_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
