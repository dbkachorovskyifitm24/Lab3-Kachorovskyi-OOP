using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    interface IDriveable
    {
        void Move();
        void Stop();
    }

    class Road
    {
        public string Name { get; set; }
        public double Length { get; set; }
        public int Lanes { get; set; }
        public double TrafficLevel { get; set; } 

        public Road(string name, double length, int lanes, double traffic)
        {
            Name = name;
            Length = length;
            Lanes = lanes;
            TrafficLevel = traffic;
        }
    }

    class Vehicle : IDriveable
    {
        public string Type { get; set; }
        public double Speed { get; set; }
        public double Size { get; set; }

        public Vehicle(string type, double speed, double size)
        {
            Type = type;
            Speed = speed;
            Size = size;
        }

        public void Move()
        {
            Console.WriteLine(Type + " рухається зi швидкiстю " + Speed + " км/год");
        }

        public void Stop()
        {
            Console.WriteLine(Type + " зупиняється.");
        }
    }

    class TrafficSystem
    {
        private List<Vehicle> vehicles = new List<Vehicle>();
        private Road road;

        public TrafficSystem(Road r)
        {
            road = r;
        }

        public void AddVehicle(Vehicle v)
        {
            vehicles.Add(v);
        }

        public void Simulate()
        {
            Console.WriteLine("=== Симуляцiя трафiку на дорозi " + road.Name + " ===");
            foreach (Vehicle v in vehicles)
            {
                v.Move();

                if (road.TrafficLevel > 0.7)
                {
                    Console.WriteLine("Рух уповiльнено через затор!");
                    v.Stop();
                }
            }
            Console.WriteLine("=== Кiнець симуляцiї ===");
        }
    }

    class Program
    {
        static void Main()
        {
            Road road = new Road("Проспект Перемоги", 5.5, 4, 0.8);

            Vehicle car = new Vehicle("Автомобiль", 60, 2);
            Vehicle bus = new Vehicle("Автобус", 40, 4);

            TrafficSystem system = new TrafficSystem(road);
            system.AddVehicle(car);
            system.AddVehicle(bus);

            system.Simulate();

            Console.ReadKey();
        }
    }
}
