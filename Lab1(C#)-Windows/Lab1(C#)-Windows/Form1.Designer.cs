namespace Lab1_C__Windows
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            txtA = new TextBox();
            txtB = new TextBox();
            txtE = new TextBox();
            txtFunc = new TextBox();
            lblA = new Label();
            lblB = new Label();
            lblE = new Label();
            lblFunc = new Label();
            lblResult = new Label();
            chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            menuStrip1 = new MenuStrip();
            рассчитатьToolStripMenuItem = new ToolStripMenuItem();
            очиститьToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)chart).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtA
            // 
            txtA.Location = new Point(57, 30);
            txtA.Name = "txtA";
            txtA.Size = new Size(120, 27);
            txtA.TabIndex = 0;
            // 
            // txtB
            // 
            txtB.Location = new Point(247, 30);
            txtB.Name = "txtB";
            txtB.Size = new Size(120, 27);
            txtB.TabIndex = 1;
            // 
            // txtE
            // 
            txtE.Location = new Point(437, 30);
            txtE.Name = "txtE";
            txtE.Size = new Size(120, 27);
            txtE.TabIndex = 2;
            // 
            // txtFunc
            // 
            txtFunc.Location = new Point(57, 70);
            txtFunc.Name = "txtFunc";
            txtFunc.Size = new Size(300, 27);
            txtFunc.TabIndex = 3;
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new Point(17, 33);
            lblA.Name = "lblA";
            lblA.Size = new Size(20, 20);
            lblA.TabIndex = 4;
            lblA.Text = "a:";
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Location = new Point(212, 33);
            lblB.Name = "lblB";
            lblB.Size = new Size(21, 20);
            lblB.TabIndex = 5;
            lblB.Text = "b:";
            // 
            // lblE
            // 
            lblE.AutoSize = true;
            lblE.Location = new Point(402, 33);
            lblE.Name = "lblE";
            lblE.Size = new Size(20, 20);
            lblE.TabIndex = 6;
            lblE.Text = "e:";
            // 
            // lblFunc
            // 
            lblFunc.AutoSize = true;
            lblFunc.Location = new Point(17, 73);
            lblFunc.Name = "lblFunc";
            lblFunc.Size = new Size(34, 20);
            lblFunc.TabIndex = 7;
            lblFunc.Text = "f(x):";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblResult.Location = new Point(20, 100);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(93, 23);
            lblResult.TabIndex = 10;
            lblResult.Text = "Результат:";
            // 
            // chart
            // 
            chartArea1.Name = "ChartArea1";
            chart.ChartAreas.Add(chartArea1);
            chart.Location = new Point(20, 130);
            chart.Name = "chart";
            chart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Name = "f";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
            series2.MarkerSize = 10;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series2.Name = "min";
            chart.Series.Add(series1);
            chart.Series.Add(series2);
            chart.Size = new Size(740, 400);
            chart.TabIndex = 11;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { рассчитатьToolStripMenuItem, очиститьToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 12;
            menuStrip1.Text = "menuStrip1";
            // 
            // рассчитатьToolStripMenuItem
            // 
            рассчитатьToolStripMenuItem.Name = "рассчитатьToolStripMenuItem";
            рассчитатьToolStripMenuItem.Size = new Size(98, 24);
            рассчитатьToolStripMenuItem.Text = "Рассчитать";
            рассчитатьToolStripMenuItem.Click += рассчитатьToolStripMenuItem_Click;
            // 
            // очиститьToolStripMenuItem
            // 
            очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            очиститьToolStripMenuItem.Size = new Size(87, 24);
            очиститьToolStripMenuItem.Text = "Очистить";
            очиститьToolStripMenuItem.Click += очиститьToolStripMenuItem_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 550);
            Controls.Add(chart);
            Controls.Add(lblResult);
            Controls.Add(lblFunc);
            Controls.Add(lblE);
            Controls.Add(lblB);
            Controls.Add(lblA);
            Controls.Add(txtFunc);
            Controls.Add(txtE);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Метод дихотомии — Лабораторная №1";
            ((System.ComponentModel.ISupportInitialize)chart).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtE;
        private System.Windows.Forms.TextBox txtFunc;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblE;
        private System.Windows.Forms.Label lblFunc;
        private System.Windows.Forms.Label lblResult;

        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1;
        private System.Windows.Forms.DataVisualization.Charting.Series seriesF;
        private System.Windows.Forms.DataVisualization.Charting.Series seriesMin;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem рассчитатьToolStripMenuItem;
        private ToolStripMenuItem очиститьToolStripMenuItem;
    }
}
