using CarLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    class Program
    {
        static void Main(string[] args)
       {
            Engine engine = new Engine(4, 210);
            Car car = new Car(engine, "Ford", "Fiesta", 2016);
            car.Drive();
            car.Stop();
            Console.ReadLine();
       }
    }

