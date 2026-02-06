using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt11_2_v9_trifonov
{
    public partial class Form1 : Form
    {
        List<Figure> allFigures = new List<Figure>();
        public Form1()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                if (comboBox1.Text == "Прямоугольник")
                {
                    double w = Convert.ToDouble(txt1.Text);
                    double h = Convert.ToDouble(txt2.Text);
                    allFigures.Add(new Rectangle(w, h));
                }
                else if (comboBox1.Text == "Круг")
                {
                    double r = Convert.ToDouble(txt1.Text);
                    allFigures.Add(new Circle(r));
                }
                else if (comboBox1.Text == "Треугольник")
                {
                    double a = Convert.ToDouble(txt1.Text);
                    double b = Convert.ToDouble(txt2.Text);
                    double c = Convert.ToDouble(txt3.Text);
                    allFigures.Add(new Triangle(a, b, c));
                }

                
                ShowAll();
            }
            catch
            {
                MessageBox.Show("Пожалуйста, введите корректные числа!");
            }
        }

        

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl1.Visible = txt1.Visible = true;
            lbl2.Visible = txt2.Visible = true;
            lbl3.Visible = txt3.Visible = true;

            if (comboBox1.Text == "Прямоугольник")
            {
                lbl1.Text = "Ширина:";
                lbl2.Text = "Высота:";
                lbl3.Visible = txt3.Visible = false;
            }
            else if (comboBox1.Text == "Круг")
            {
                lbl1.Text = "Радиус:";
                lbl2.Visible = txt2.Visible = false;
                lbl3.Visible = txt3.Visible = false; 
            }
            else if (comboBox1.Text == "Треугольник")
            {
                lbl1.Text = "Сторона A:";
                lbl2.Text = "Сторона B:";
                lbl3.Text = "Сторона C:";
            }
        }
        void ShowAll()
        {
            richTextBox1.Clear();
            for (int i = 0; i < allFigures.Count; i++)
            {
                richTextBox1.Text += allFigures[i].GetInfo() + "\n";
            }
        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt3_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl2_Click(object sender, EventArgs e)
        {

        }
    }
}
