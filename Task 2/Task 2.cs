using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    interface IConnectable
    {
        void Connect(Computer other);
        void Disconnect(Computer other);
        void SendData(Computer to, string data);
    }

    class Computer
    {
        public string IP { get; set; }
        public string OS { get; set; }
        public int Power { get; set; }

        public Computer(string ip, string os, int power)
        {
            IP = ip;
            OS = os;
            Power = power;
        }
    }

    class Server : Computer, IConnectable
    {
        public int StorageCapacity { get; set; }

        public Server(string ip, string os, int power, int storage)
            : base(ip, os, power)
        {
            StorageCapacity = storage;
        }

        public void Connect(Computer other)
        {
            Console.WriteLine("Сервер " + IP + " пiд'єднався до " + other.IP);
        }

        public void Disconnect(Computer other)
        {
            Console.WriteLine("Сервер " + IP + " вiд'єднався вiд " + other.IP);
        }

        public void SendData(Computer to, string data)
        {
            Console.WriteLine("Сервер " + IP + " передав данi \"" + data + "\" до " + to.IP);
        }
    }

    class Workstation : Computer, IConnectable
    {
        public string UserName { get; set; }

        public Workstation(string ip, string os, int power, string user)
            : base(ip, os, power)
        {
            UserName = user;
        }

        public void Connect(Computer other)
        {
            Console.WriteLine("Робоча станцiя " + UserName + " пiд'єдналась до " + other.IP);
        }

        public void Disconnect(Computer other)
        {
            Console.WriteLine("Робоча станцiя " + UserName + " вiдключилась вд " + other.IP);
        }

        public void SendData(Computer to, string data)
        {
            Console.WriteLine("Робоча станцiя " + UserName + " вiдправила \"" + data + "\" до " + to.IP);
        }
    }

    class Router : Computer, IConnectable
    {
        public int PortCount { get; set; }

        public Router(string ip, string os, int power, int ports)
            : base(ip, os, power)
        {
            PortCount = ports;
        }

        public void Connect(Computer other)
        {
            Console.WriteLine("Маршрутизатор " + IP + " з'єднався з " + other.IP);
        }

        public void Disconnect(Computer other)
        {
            Console.WriteLine("Маршрутизатор " + IP + " розiрвав з'єднання з " + other.IP);
        }

        public void SendData(Computer to, string data)
        {
            Console.WriteLine("Маршрутизатор " + IP + " передає \"" + data + "\" до " + to.IP);
        }
    }

    class Network
    {
        private List<Computer> computers = new List<Computer>();

        public void Add(Computer comp)
        {
            computers.Add(comp);
        }

        public void Simulate()
        {
            Console.WriteLine("=== Симуляцiя мережi ===");

            if (computers.Count >= 2 && computers[0] is IConnectable)
            {
                IConnectable a = (IConnectable)computers[0];
                a.Connect(computers[1]);
                a.SendData(computers[1], "Test data packet");
                a.Disconnect(computers[1]);
            }

            Console.WriteLine("=== Кiнець симуляцiї ===");
        }
    }

    class Program
    {
        static void Main()
        {
            Network net = new Network();

            Server srv = new Server("192.168.0.1", "Linux", 95, 2000);
            Workstation pc = new Workstation("192.168.0.2", "Windows 10", 70, "Користувач");
            Router rt = new Router("192.168.0.254", "RouterOS", 50, 4);

            net.Add(srv);
            net.Add(pc);
            net.Add(rt);

            net.Simulate();

            Console.ReadKey();
        }
    }
}
