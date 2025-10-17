using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    interface IReproducible
    {
        void Reproduce();
    }

    interface IPredator
    {
        void Hunt(LivingOrganism prey);
    }

    class LivingOrganism
    {
        public string Name { get; set; }
        public double Energy { get; set; }
        public int Age { get; set; }
        public double Size { get; set; }

        public LivingOrganism(string name, double energy, int age, double size)
        {
            Name = name;
            Energy = energy;
            Age = age;
            Size = size;
        }

        public virtual void Live()
        {
            Energy -= 1;
            Age += 1;
            Console.WriteLine(Name + " живе... Енергiя: " + Energy);
        }
    }

    class Animal : LivingOrganism, IReproducible, IPredator
    {
        public string Species { get; set; }

        public Animal(string name, string species, double energy, int age, double size)
            : base(name, energy, age, size)
        {
            Species = species;
        }

        public void Hunt(LivingOrganism prey)
        {
            Console.WriteLine(Name + " полює на " + prey.Name + "...");
            Energy += prey.Size;
            prey.Energy = 0;
        }

        public void Reproduce()
        {
            Console.WriteLine(Name + " народжує потомство.");
        }
    }

    class Plant : LivingOrganism, IReproducible
    {
        public bool IsFlowering { get; set; }

        public Plant(string name, double energy, int age, double size, bool flowering)
            : base(name, energy, age, size)
        {
            IsFlowering = flowering;
        }

        public void Reproduce()
        {
            Console.WriteLine(Name + " розмножується через насiння.");
        }
    }

    class Microorganism : LivingOrganism, IReproducible
    {
        public bool IsPathogenic { get; set; }

        public Microorganism(string name, double energy, int age, double size, bool pathogenic)
            : base(name, energy, age, size)
        {
            IsPathogenic = pathogenic;
        }

        public void Reproduce()
        {
            Console.WriteLine(Name + " дiлиться на двi клiтини.");
        }
    }

    class Ecosystem
    {
        private List<LivingOrganism> organisms = new List<LivingOrganism>();

        public void AddOrganism(LivingOrganism org)
        {
            organisms.Add(org);
        }

        public void Simulate()
        {
            Console.WriteLine("=== Початок симуляцiї ===");

            foreach (LivingOrganism org in organisms)
            {
                org.Live();
                if (org is IReproducible)
                    ((IReproducible)org).Reproduce();
            }

            if (organisms.Count >= 2 && organisms[0] is IPredator)
            {
                ((IPredator)organisms[0]).Hunt(organisms[1]);
            }

            Console.WriteLine("=== Кiнець симуляцiї ===");
        }
    }

    class Program
    {
        static void Main()
        {
            Ecosystem eco = new Ecosystem();

            Animal wolf = new Animal("Вовк", "Хижак", 50, 3, 20);
            Plant oak = new Plant("Дуб", 40, 5, 15, true);
            Microorganism bacteria = new Microorganism("Бактерія", 5, 1, 0.1, true);

            eco.AddOrganism(wolf);
            eco.AddOrganism(oak);
            eco.AddOrganism(bacteria);

            eco.Simulate();

            Console.ReadKey();
        }
    }
}
