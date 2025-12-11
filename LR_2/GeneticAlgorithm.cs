namespace LR_2
{
    public class GeneticAlgorithm
    {
        private readonly Random random;
        private readonly int populationSize;
        private readonly int crossoverCount;
        private readonly int mutationCount;
        private readonly bool maximize;
        
        public bool Maximize => maximize;
        public List<Individual> Population { get; private set; }

        public GeneticAlgorithm(int populationSize = 4, int crossoverCount = 2, 
            int mutationCount = 1, bool maximize = true, int? seed = null)
        {
            this.populationSize = populationSize;
            this.crossoverCount = crossoverCount;
            this.mutationCount = mutationCount;
            this.maximize = maximize;
            this.random = seed.HasValue ? new Random(seed.Value) : new Random();
            
            Population = new List<Individual>();
        }

        public void InitializePopulation()
        {
            Population.Clear();

            for (int i = 0; i < populationSize; i++)
            {
                Population.Add(new Individual(random));
            }
        }

        public void EvaluatePopulation()
        {
            foreach (var individual in Population)
            {
                individual.CalculateFitness();
            }

            Population.Sort((x, y) => 
                maximize ? y.Fitness.CompareTo(x.Fitness) : x.Fitness.CompareTo(y.Fitness));
        }

        private Individual SelectParent()
        {
            double minFitness = Population.Min(ind => ind.Fitness);
            double offset = minFitness < 0 ? Math.Abs(minFitness) + 1 : 0;

            double totalFitness = Population.Sum(ind => ind.Fitness + offset);
            double randomValue = random.NextDouble() * totalFitness;

            double cumulative = 0;
            foreach (var individual in Population)
            {
                cumulative += individual.Fitness + offset;
                if (cumulative >= randomValue)
                {
                    return individual;
                }
            }

            return Population[Population.Count - 1];
        }

        private Individual Crossover(Individual parent1, Individual parent2)
        {
            int crossoverPoint = random.Next(1, parent1.Genome.Length);

            bool[] newGenome = new bool[parent1.Genome.Length];
            
            for (int i = 0; i < crossoverPoint; i++)
            {
                newGenome[i] = parent1.Genome[i];
            }
            for (int i = crossoverPoint; i < parent1.Genome.Length; i++)
            {
                newGenome[i] = parent2.Genome[i];
            }

            return new Individual(newGenome);
        }

        private void Mutate(Individual individual)
        {
            int mutationPoint = random.Next(individual.Genome.Length);
            individual.Genome[mutationPoint] = !individual.Genome[mutationPoint];
            individual.DecodeGenome();
        }

        public void EvolveGeneration()
        {
            List<Individual> newPopulation = new List<Individual>();

            int eliteCount = 1;
            for (int i = 0; i < eliteCount; i++)
            {
                newPopulation.Add(Population[i].Clone());
            }

            for (int i = 0; i < crossoverCount; i++)
            {
                Individual parent1 = SelectParent();
                Individual parent2 = SelectParent();
                
                while (parent1 == parent2)
                {
                    parent2 = SelectParent();
                }

                Individual offspring = Crossover(parent1, parent2);
                newPopulation.Add(offspring);
            }

            while (newPopulation.Count < populationSize)
            {
                newPopulation.Add(new Individual(random));
            }

            for (int i = 0; i < mutationCount && newPopulation.Count > eliteCount; i++)
            {
                int mutationIndex = random.Next(eliteCount, newPopulation.Count);
                Mutate(newPopulation[mutationIndex]);
            }

            Population = newPopulation;
        }

        public Individual GetBestIndividual()
        {
            return Population[0];
        }

        public (double Best, double Average, double Worst) GetStatistics()
        {
            if (Population.Count == 0)
                return (0, 0, 0);

            double best = Population[0].Fitness;
            double worst = Population[Population.Count - 1].Fitness;
            double average = Population.Average(ind => ind.Fitness);

            return (best, average, worst);
        }
    }
}

