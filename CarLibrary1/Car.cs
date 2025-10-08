using CarLibrary1;
using System;


namespace CarLibrary1
{
    public class Car
    {
        private Engine engine;
        private string make;
        private string model;
        private int year;

        public string Make
        {
            get { return make; }
            set { make = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        public int Year
        {
            get { return year; }
            set { year = value; }
        }
        public Engine Engine { get { return engine; } }
        public Car()
        {
            engine = new Engine();
            make = " ";
            model = string.Empty;
            year = 0;
        }
        public Car(Engine engine, string make, string model, int year)
        {
            this.engine = engine;
            Make = make;
            Model = model;
            Year = year;
        }
        public void Drive()
        {
            Console.WriteLine("Driving started");
        }
        public void Stop()
        {
            Console.WriteLine("Driving stopped");
        }
    }
}

