using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scitacka
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double a = 0;
        double b = 0;

        private void button1plus_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)  
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);
            
            }
            textBox3Vystup.Text = (a + b).ToString();  
        }

        private void button1_Deleno(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            textBox3Vystup.Text = (a / b).ToString();
        }

        private void button2Sin_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla ve atupních!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            //na radiany 
            a = a * Math.PI / 180; 
            double mezivysledek = Math.Round( Math.Sin(a),15);
            textBox3Vystup.Text = mezivysledek.ToString();
        }

        private void button2Odcitani_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            textBox3Vystup.Text = (a - b).ToString();
        }

        private void button3Nasobeni_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            textBox3Vystup.Text = (a * b).ToString();
        }

        private void button2Cos_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla ve atupních!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            //na radiany 
            a = a * Math.PI / 180;
            double mezivysledek = Math.Round(Math.Cos(a), 15);
            textBox3Vystup.Text = mezivysledek.ToString();
        }

        private void button2Mocnina_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            ;  
            textBox3Vystup.Text = ((a+b)*(a+b)).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            double odmocnina = Math.Sqrt(a + b );
            textBox3Vystup.Text = odmocnina.ToString();
        }

        private void button3Log_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            double log = Math.Log10(a+b);
            textBox3Vystup.Text = log.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1A.Text);
                b = Convert.ToDouble(textBox2B.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zadávej pouze čísla!");
                //textBox1A.Text = "";
                //textBox2B.Text = "";

                //skutečná chyba
                MessageBox.Show(ex.Message);

            }
            double exp = Math.Exp(a*b);
            textBox3Vystup.Text = exp.ToString();

        }
    }
}
