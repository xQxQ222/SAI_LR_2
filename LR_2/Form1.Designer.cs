namespace LR_2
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnFindMaximum = new Button();
            btnFindMinimum = new Button();
            nudGenerations = new NumericUpDown();
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblBestOverall = new Label();
            lblAverageFitness = new Label();
            lblWorstFitness = new Label();
            lblBestFitness = new Label();
            lblBestX = new Label();
            dataGridView1 = new DataGridView();
            groupBox2 = new GroupBox();
            pictureBoxFunction = new PictureBox();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)nudGenerations).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFunction).BeginInit();
            SuspendLayout();
            // 
            // btnFindMaximum
            // 
            btnFindMaximum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFindMaximum.Location = new Point(12, 12);
            btnFindMaximum.Name = "btnFindMaximum";
            btnFindMaximum.Size = new Size(180, 40);
            btnFindMaximum.TabIndex = 0;
            btnFindMaximum.Text = "Найти максимум";
            btnFindMaximum.UseVisualStyleBackColor = true;
            btnFindMaximum.Click += btnFindMaximum_Click;
            // 
            // btnFindMinimum
            // 
            btnFindMinimum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFindMinimum.Location = new Point(198, 12);
            btnFindMinimum.Name = "btnFindMinimum";
            btnFindMinimum.Size = new Size(180, 40);
            btnFindMinimum.TabIndex = 1;
            btnFindMinimum.Text = "Найти минимум";
            btnFindMinimum.UseVisualStyleBackColor = true;
            btnFindMinimum.Click += btnFindMinimum_Click;
            // 
            // nudGenerations
            // 
            nudGenerations.Font = new Font("Segoe UI", 10F);
            nudGenerations.Location = new Point(120, 58);
            nudGenerations.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudGenerations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGenerations.Name = "nudGenerations";
            nudGenerations.Size = new Size(100, 25);
            nudGenerations.TabIndex = 2;
            nudGenerations.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(12, 60);
            label1.Name = "label1";
            label1.Size = new Size(83, 19);
            label1.TabIndex = 3;
            label1.Text = "Поколений:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblBestOverall);
            groupBox1.Controls.Add(lblAverageFitness);
            groupBox1.Controls.Add(lblWorstFitness);
            groupBox1.Controls.Add(lblBestFitness);
            groupBox1.Controls.Add(lblBestX);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Location = new Point(384, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(404, 140);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Результаты (x ∈ [-10, 53])";
            // 
            // lblBestOverall
            // 
            lblBestOverall.AutoSize = true;
            lblBestOverall.Font = new Font("Segoe UI", 10F);
            lblBestOverall.Location = new Point(6, 25);
            lblBestOverall.Name = "lblBestOverall";
            lblBestOverall.Size = new Size(134, 19);
            lblBestOverall.TabIndex = 4;
            lblBestOverall.Text = "Лучшее значение: -";
            // 
            // lblAverageFitness
            // 
            lblAverageFitness.AutoSize = true;
            lblAverageFitness.Font = new Font("Segoe UI", 10F);
            lblAverageFitness.Location = new Point(6, 70);
            lblAverageFitness.Name = "lblAverageFitness";
            lblAverageFitness.Size = new Size(139, 19);
            lblAverageFitness.TabIndex = 3;
            lblAverageFitness.Text = "Среднее значение: -";
            // 
            // lblWorstFitness
            // 
            lblWorstFitness.AutoSize = true;
            lblWorstFitness.Font = new Font("Segoe UI", 10F);
            lblWorstFitness.Location = new Point(6, 95);
            lblWorstFitness.Name = "lblWorstFitness";
            lblWorstFitness.Size = new Size(133, 19);
            lblWorstFitness.TabIndex = 2;
            lblWorstFitness.Text = "Худшее значение: -";
            // 
            // lblBestFitness
            // 
            lblBestFitness.AutoSize = true;
            lblBestFitness.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBestFitness.ForeColor = Color.DarkGreen;
            lblBestFitness.Location = new Point(200, 50);
            lblBestFitness.Name = "lblBestFitness";
            lblBestFitness.Size = new Size(56, 19);
            lblBestFitness.TabIndex = 1;
            lblBestFitness.Text = "f(x) = -";
            // 
            // lblBestX
            // 
            lblBestX.AutoSize = true;
            lblBestX.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBestX.ForeColor = Color.DarkBlue;
            lblBestX.Location = new Point(6, 50);
            lblBestX.Name = "lblBestX";
            lblBestX.Size = new Size(41, 19);
            lblBestX.TabIndex = 0;
            lblBestX.Text = "x = -";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 158);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(366, 140);
            dataGridView1.TabIndex = 5;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBoxFunction);
            groupBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox2.Location = new Point(384, 158);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(404, 346);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "График функции f(x)";
            // 
            // pictureBoxFunction
            // 
            pictureBoxFunction.BackColor = Color.White;
            pictureBoxFunction.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxFunction.Location = new Point(6, 25);
            pictureBoxFunction.Name = "pictureBoxFunction";
            pictureBoxFunction.Size = new Size(392, 315);
            pictureBoxFunction.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFunction.TabIndex = 0;
            pictureBoxFunction.TabStop = false;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Location = new Point(226, 58);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 516);
            Controls.Add(btnClear);
            Controls.Add(groupBox2);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(nudGenerations);
            Controls.Add(btnFindMinimum);
            Controls.Add(btnFindMaximum);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Генетический алгоритм - f(x) = 14 + 2x - 26x² + x³";
            ((System.ComponentModel.ISupportInitialize)nudGenerations).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFunction).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFindMaximum;
        private System.Windows.Forms.Button btnFindMinimum;
        private System.Windows.Forms.NumericUpDown nudGenerations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblBestX;
        private System.Windows.Forms.Label lblBestFitness;
        private System.Windows.Forms.Label lblBestOverall;
        private System.Windows.Forms.Label lblAverageFitness;
        private System.Windows.Forms.Label lblWorstFitness;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox pictureBoxFunction;
    }
}
