namespace LR_2
{
    public class Individual
    {
        public bool[] Genome { get; set; }

        public double X { get; set; }

        public double Fitness { get; set; }

        public const double MinX = -10.0;

        public const double MaxX = 53.0;

        public const int GenomeSize = 16;

        public Individual(Random random)
        {
            Genome = new bool[GenomeSize];
            for (int i = 0; i < GenomeSize; i++)
            {
                Genome[i] = random.Next(2) == 1;
            }
            DecodeGenome();
        }

        public Individual(bool[] genome)
        {
            Genome = new bool[GenomeSize];
            Array.Copy(genome, Genome, GenomeSize);
            DecodeGenome();
        }

        public void DecodeGenome()
        {
            int value = 0;
            int genomeLength = Genome.Length;
            for (int i = 0; i < genomeLength; i++)
            {
                if (Genome[genomeLength - 1 - i])
                {
                    value += (1 << i);
                }
            }

            double range = MaxX - MinX;
            double step = range / (Math.Pow(2, genomeLength) - 1);
            X = MinX + value * step;
        }

        public void CalculateFitness()
        {
            double a = 14, b = 2, c = -26, d = 1;
            Fitness = a + b * X + c * Math.Pow(X, 2) + d * Math.Pow(X, 3);
        }

        public Individual Clone()
        {
            return new Individual(Genome);
        }
    }
}

