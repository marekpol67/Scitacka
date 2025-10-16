using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.DataVisualization.Charting.Utilities;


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
            double exp = Math.Exp(a+b);
            textBox3Vystup.Text = exp.ToString();

        }
        

// In your Form1 class, add a method to plot the quadratic
private void PlotQuadratic()
{
    try
    {
        double a = Convert.ToDouble(textBox1A.Text);
        double b = Convert.ToDouble(textBox2B.Text);
        double c = 0; // Default to 0 (no constant term, as per your text box setup)

        // Clear previous series
        chart1.Series.Clear();

        // Create and configure the main quadratic series
        Series quadraticSeries = new Series("Quadratic");
        quadraticSeries.ChartType = SeriesChartType.Line;
        quadraticSeries.BorderWidth = 3;
        quadraticSeries.Color = Color.Blue; // Custom color
        quadraticSeries.MarkerStyle = MarkerStyle.Circle; // Add markers

        // Generate points for quadratic (e.g., x from -10 to 10)
        for (double x = -10; x <= 10; x += 0.1)
        {
            double y = a * x * x + b * x + c;
            quadraticSeries.Points.AddXY(x, y);
        }

        // Add a second series for comparison (e.g., a linear function y = b*x + c)
        Series linearSeries = new Series("Linear");
        linearSeries.ChartType = SeriesChartType.Line;
        linearSeries.BorderWidth = 2;
        linearSeries.Color = Color.Red; // Different color
        linearSeries.BorderDashStyle = ChartDashStyle.Dash; // Dashed line

        for (double x = -10; x <= 10; x += 0.1)
        {
            double y = b * x + c; // Simple linear for comparison
            linearSeries.Points.AddXY(x, y);
        }

        // Add both series to chart
        chart1.Series.Add(quadraticSeries);
        chart1.Series.Add(linearSeries);

        // Configure chart areas
        chart1.ChartAreas[0].AxisX.Title = "X";
        chart1.ChartAreas[0].AxisY.Title = "Y";
        chart1.ChartAreas[0].AxisX.Minimum = -10;
        chart1.ChartAreas[0].AxisX.Maximum = 10;
        chart1.Legends[0].Enabled = true; // Show legend for series
        chart1.Invalidate(); // Refresh display
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error in plotting: " + ex.Message);
    }
}

    }
}
