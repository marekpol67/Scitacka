namespace Scitacka
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.textBox1A = new System.Windows.Forms.TextBox();
            this.textBox2B = new System.Windows.Forms.TextBox();
            this.button1plus = new System.Windows.Forms.Button();
            this.textBox3Vystup = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2Sin = new System.Windows.Forms.Button();
            this.button2Odcitani = new System.Windows.Forms.Button();
            this.button3Nasobeni = new System.Windows.Forms.Button();
            this.button2Cos = new System.Windows.Forms.Button();
            this.button2Mocnina = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3Log = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1A
            // 
            this.textBox1A.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.textBox1A.Location = new System.Drawing.Point(96, 55);
            this.textBox1A.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1A.Name = "textBox1A";
            this.textBox1A.Size = new System.Drawing.Size(132, 45);
            this.textBox1A.TabIndex = 0;
            // 
            // textBox2B
            // 
            this.textBox2B.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.textBox2B.Location = new System.Drawing.Point(256, 55);
            this.textBox2B.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2B.Name = "textBox2B";
            this.textBox2B.Size = new System.Drawing.Size(132, 45);
            this.textBox2B.TabIndex = 0;
            // 
            // button1plus
            // 
            this.button1plus.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button1plus.Location = new System.Drawing.Point(95, 158);
            this.button1plus.Margin = new System.Windows.Forms.Padding(4);
            this.button1plus.Name = "button1plus";
            this.button1plus.Size = new System.Drawing.Size(133, 47);
            this.button1plus.TabIndex = 1;
            this.button1plus.Text = "A+B";
            this.button1plus.UseVisualStyleBackColor = true;
            this.button1plus.Click += new System.EventHandler(this.button1plus_Click);
            // 
            // textBox3Vystup
            // 
            this.textBox3Vystup.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.textBox3Vystup.Location = new System.Drawing.Point(427, 55);
            this.textBox3Vystup.Margin = new System.Windows.Forms.Padding(4);
            this.textBox3Vystup.Name = "textBox3Vystup";
            this.textBox3Vystup.ReadOnly = true;
            this.textBox3Vystup.Size = new System.Drawing.Size(196, 45);
            this.textBox3Vystup.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(93, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "A:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(253, 35);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "B:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(424, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Výstup:";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button1.Location = new System.Drawing.Point(95, 224);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 47);
            this.button1.TabIndex = 3;
            this.button1.Text = "A/B";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Deleno);
            // 
            // button2Sin
            // 
            this.button2Sin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2Sin.Location = new System.Drawing.Point(95, 279);
            this.button2Sin.Margin = new System.Windows.Forms.Padding(4);
            this.button2Sin.Name = "button2Sin";
            this.button2Sin.Size = new System.Drawing.Size(133, 47);
            this.button2Sin.TabIndex = 4;
            this.button2Sin.Text = "sin(a)";
            this.button2Sin.UseVisualStyleBackColor = true;
            this.button2Sin.Click += new System.EventHandler(this.button2Sin_Click);
            // 
            // button2Odcitani
            // 
            this.button2Odcitani.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2Odcitani.Location = new System.Drawing.Point(255, 158);
            this.button2Odcitani.Margin = new System.Windows.Forms.Padding(4);
            this.button2Odcitani.Name = "button2Odcitani";
            this.button2Odcitani.Size = new System.Drawing.Size(133, 47);
            this.button2Odcitani.TabIndex = 5;
            this.button2Odcitani.Text = "A-B";
            this.button2Odcitani.UseVisualStyleBackColor = true;
            this.button2Odcitani.Click += new System.EventHandler(this.button2Odcitani_Click);
            // 
            // button3Nasobeni
            // 
            this.button3Nasobeni.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button3Nasobeni.Location = new System.Drawing.Point(256, 224);
            this.button3Nasobeni.Margin = new System.Windows.Forms.Padding(4);
            this.button3Nasobeni.Name = "button3Nasobeni";
            this.button3Nasobeni.Size = new System.Drawing.Size(133, 47);
            this.button3Nasobeni.TabIndex = 6;
            this.button3Nasobeni.Text = "A*B";
            this.button3Nasobeni.UseVisualStyleBackColor = true;
            this.button3Nasobeni.Click += new System.EventHandler(this.button3Nasobeni_Click);
            // 
            // button2Cos
            // 
            this.button2Cos.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2Cos.Location = new System.Drawing.Point(256, 279);
            this.button2Cos.Margin = new System.Windows.Forms.Padding(4);
            this.button2Cos.Name = "button2Cos";
            this.button2Cos.Size = new System.Drawing.Size(133, 47);
            this.button2Cos.TabIndex = 7;
            this.button2Cos.Text = "cos(a)";
            this.button2Cos.UseVisualStyleBackColor = true;
            this.button2Cos.Click += new System.EventHandler(this.button2Cos_Click);
            // 
            // button2Mocnina
            // 
            this.button2Mocnina.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2Mocnina.Location = new System.Drawing.Point(427, 158);
            this.button2Mocnina.Margin = new System.Windows.Forms.Padding(4);
            this.button2Mocnina.Name = "button2Mocnina";
            this.button2Mocnina.Size = new System.Drawing.Size(196, 47);
            this.button2Mocnina.TabIndex = 8;
            this.button2Mocnina.Text = "(A+B)²";
            this.button2Mocnina.UseVisualStyleBackColor = true;
            this.button2Mocnina.Click += new System.EventHandler(this.button2Mocnina_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2.Location = new System.Drawing.Point(427, 224);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(196, 47);
            this.button2.TabIndex = 9;
            this.button2.Text = "√(A+B)";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3Log
            // 
            this.button3Log.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button3Log.Location = new System.Drawing.Point(427, 279);
            this.button3Log.Margin = new System.Windows.Forms.Padding(4);
            this.button3Log.Name = "button3Log";
            this.button3Log.Size = new System.Drawing.Size(196, 47);
            this.button3Log.TabIndex = 10;
            this.button3Log.Text = "log(a+b)";
            this.button3Log.UseVisualStyleBackColor = true;
            this.button3Log.Click += new System.EventHandler(this.button3Log_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button3.Location = new System.Drawing.Point(95, 349);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(267, 47);
            this.button3.TabIndex = 11;
            this.button3.Text = "exponenciala";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // chart1
            // 
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(662, 55);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(368, 407);
            this.chart1.TabIndex = 12;
            this.chart1.Text = "chart1";
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button4.Location = new System.Drawing.Point(391, 349);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(237, 67);
            this.button4.TabIndex = 13;
            this.button4.Text = "ukázat graf";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.buttonGraph);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button3Log);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button2Mocnina);
            this.Controls.Add(this.button2Cos);
            this.Controls.Add(this.button3Nasobeni);
            this.Controls.Add(this.button2Odcitani);
            this.Controls.Add(this.button2Sin);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1plus);
            this.Controls.Add(this.textBox3Vystup);
            this.Controls.Add(this.textBox2B);
            this.Controls.Add(this.textBox1A);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Kalkulačka";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1A;
        private System.Windows.Forms.TextBox textBox2B;
        private System.Windows.Forms.Button button1plus;
        private System.Windows.Forms.TextBox textBox3Vystup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2Sin;
        private System.Windows.Forms.Button button2Odcitani;
        private System.Windows.Forms.Button button3Nasobeni;
        private System.Windows.Forms.Button button2Cos;
        private System.Windows.Forms.Button button2Mocnina;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3Log;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button button4;
    }
}

