using System;
namespace CarLibrary1
{
    public class Engine
    {
        private int cylinders;
        private double horsepower;

        public int Cylinders
        {
            get { return cylinders; }
            set { cylinders = value; }
        }
        public double Horsepower
        {
            get { return horsepower; }
            set { horsepower = value; }
        }
        public Engine()
        {
            cylinders = 0;
            horsepower = 0;
        }
        public Engine(int cylinders, double horsepower)
        {
            Cylinders = cylinders;
            Horsepower = horsepower;
        }
        public void Start()
        {
            Console.WriteLine("engine starting");

        }
        public void Stop()
        {
            Console.WriteLine("engine stopping");
        }

    }
}
