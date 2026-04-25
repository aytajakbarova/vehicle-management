using System;
using System.Collections.Generic;
using System.Text;

namespace vehicle_management
{ class Vehicle
    {
        private string brand;
        private string model;
        private int year;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value >= 1900)
                    year = value;
                else
                    Console.WriteLine("Year 1900-dən kiçik ola bilməz!");
            }
        }

        public Vehicle(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Model: {Model}, Year: {Year}");
        }
    }
}

   