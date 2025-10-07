using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary
{
    class Car
    {
        private string make;
        private string model;
        private int year;
        private Engine carEngine;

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

        public Engine CarEngine
        {
            get { return carEngine; }
            set { carEngine = value; }
        }

        public Car()
        {
            Make = "";
            Model = "";
            Year = 0;
            carEngine = new Engine();
        }

        public Car(string newMake, string newModel, int newYear, Engine newCarEngine)
        {
            Make = newMake;
            Model = newModel;
            Year = newYear;
            this.carEngine = newCarEngine;
        }

        public void Drive()
        {
            carEngine.Start();
            Console.WriteLine("driving started");
        }

        public void Stop()
        {
            carEngine.Stop();
            Console.WriteLine("driving stopped");
        }
    }
}
