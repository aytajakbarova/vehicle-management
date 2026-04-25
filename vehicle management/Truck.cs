using System;
using System.Collections.Generic;
using System.Text;

namespace vehicle_management
{
    class Truck : Vehicle
    {
        private int loadCapacity;

        public int LoadCapacity
        {
            get { return loadCapacity; }
            set { loadCapacity = value; }
        }

        public Truck(string brand, string model, int year, int loadCapacity)
            : base(brand, model, year)
        {
            LoadCapacity = loadCapacity;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"[Truck] Brand: {Brand}, Model: {Model}, Year: {Year}, Load Capacity: {LoadCapacity} kg");
        }
    }

}
