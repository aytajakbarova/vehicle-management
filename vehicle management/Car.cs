using System;
using System.Collections.Generic;
using System.Text;

namespace vehicle_management
{
    class Car : Vehicle
    {
        private string fuelType;
        private int doorCount;

        public string FuelType
        {
            get { return fuelType; }
            set { fuelType = value; }
        }

        public int DoorCount
        {
            get { return doorCount; }
            set { doorCount = value; }
        }

        public Car(string brand, string model, int year, string fuelType, int doorCount)
            : base(brand, model, year)
        {
            FuelType = fuelType;
            DoorCount = doorCount;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"[Car] Brand: {Brand}, Model: {Model}, Year: {Year}, Fuel: {FuelType}, Doors: {DoorCount}");
        }
    }

}
