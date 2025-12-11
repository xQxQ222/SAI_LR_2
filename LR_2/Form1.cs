namespace LR_2
{
    public partial class Form1 : Form
    {
        private GeneticAlgorithm? ga;

        public Form1()
        {
            InitializeComponent();
            UpdateUI();
        }

        private void btnFindMaximum_Click(object sender, EventArgs e)
        {
            RunAlgorithm(true);
        }

        private void btnFindMinimum_Click(object sender, EventArgs e)
        {
            RunAlgorithm(false);
        }

        private async void RunAlgorithm(bool maximize)
        {
            try
            {
                int generations = (int)nudGenerations.Value;
                
                ga = new GeneticAlgorithm(
                    maximize: maximize,
                    seed: null
                );

                ga.InitializePopulation();
                ga.EvaluatePopulation();

                UpdateResults();
                UpdatePopulationGrid();
                Application.DoEvents();

                for (int generation = 1; generation < generations; generation++)
                {
                    ga.EvolveGeneration();
                    ga.EvaluatePopulation();

                    UpdateResults();
                    UpdatePopulationGrid();
                    
                    await Task.Delay(100);
                    Application.DoEvents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateResults()
        {
            if (ga == null) return;

            var best = ga.GetBestIndividual();
            var stats = ga.GetStatistics();

            lblBestX.Text = $"x = {best.X:F6}";
            lblBestFitness.Text = $"f(x) = {best.Fitness:F6}";
            lblBestOverall.Text = $"Лучшее значение: {stats.Best:F6}";
            lblAverageFitness.Text = $"Среднее значение: {stats.Average:F6}";
            lblWorstFitness.Text = $"Худшее значение: {stats.Worst:F6}";
            
            string mode = ga.Maximize ? "максимум" : "минимум";
            this.Text = $"Генетический алгоритм - {mode} f(x) = 14 + 2x - 26x² + x³";

            DrawFunctionChart();
        }

        private void UpdatePopulationGrid()
        {
            if (ga == null) return;

            dataGridView1.Rows.Clear();

            foreach (var individual in ga.Population)
            {
                dataGridView1.Rows.Add(
                    individual.X.ToString("F6"),
                    individual.Fitness.ToString("F6"),
                    string.Join("", individual.Genome.Select(b => b ? "1" : "0"))
                );
            }
        }

        private void UpdateUI()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ColumnX", "x");
            dataGridView1.Columns.Add("ColumnFitness", "f(x)");
            dataGridView1.Columns.Add("ColumnGenome", "Геном");
            
            dataGridView1.Columns[0].Width = 120;
            dataGridView1.Columns[1].Width = 150;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.ReadOnly = true;
        }

        private void DrawFunctionChart()
        {
            if (ga == null) return;

            var best = ga.GetBestIndividual();
            const int width = 390;
            const int height = 310;
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                using (Pen axisPen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(axisPen, 40, height - 30, width - 10, height - 30);
                    g.DrawLine(axisPen, 40, 10, 40, height - 30);
                }

                const double minX = -10;
                const double maxX = 53;
                const double rangeX = maxX - minX;
                
                double minF = double.MaxValue;
                double maxF = double.MinValue;
                for (double x = minX; x <= maxX; x += 0.1)
                {
                    double f = CalculateFunction(x);
                    if (f < minF) minF = f;
                    if (f > maxF) maxF = f;
                }
                double rangeF = maxF - minF;
                if (rangeF == 0) rangeF = 1;

                using (Pen functionPen = new Pen(Color.Blue, 2))
                {
                    List<PointF> points = new List<PointF>();
                    for (double x = minX; x <= maxX; x += 0.5)
                    {
                        double f = CalculateFunction(x);
                        int px = 40 + (int)((x - minX) / rangeX * (width - 50));
                        int py = height - 30 - (int)((f - minF) / rangeF * (height - 40));
                        points.Add(new PointF(px, py));
                    }

                    if (points.Count > 1)
                    {
                        g.DrawLines(functionPen, points.ToArray());
                    }
                }

                int bestPx = 40 + (int)((best.X - minX) / rangeX * (width - 50));
                int bestPy = height - 30 - (int)((best.Fitness - minF) / rangeF * (height - 40));
                g.FillEllipse(Brushes.Red, bestPx - 5, bestPy - 5, 10, 10);
                using (Pen redPen = new Pen(Color.DarkRed, 2))
                {
                    g.DrawEllipse(redPen, bestPx - 5, bestPy - 5, 10, 10);
                }

                using (Font font = new Font("Arial", 8))
                {
                    g.DrawString("x", font, Brushes.Black, width - 20, height - 25);
                    g.DrawString("f(x)", font, Brushes.Black, 10, 5);
                    
                    g.DrawString(minX.ToString("F0"), font, Brushes.Black, 35, height - 25);
                    g.DrawString(maxX.ToString("F0"), font, Brushes.Black, width - 30, height - 25);
                }
            }

            pictureBoxFunction.Image?.Dispose();
            pictureBoxFunction.Image = bmp;
        }

        private double CalculateFunction(double x)
        {
            double a = 14, b = 2, c = -26, d = 1;
            return a + b * x + c * x * x + d * x * x * x;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            lblBestX.Text = "x = -";
            lblBestFitness.Text = "f(x) = -";
            lblBestOverall.Text = "Лучшее значение: -";
            lblAverageFitness.Text = "Среднее значение: -";
            lblWorstFitness.Text = "Худшее значение: -";
            
            if (pictureBoxFunction.Image != null)
            {
                pictureBoxFunction.Image.Dispose();
                pictureBoxFunction.Image = null;
            }
            
            ga = null;
        }
    }
}
