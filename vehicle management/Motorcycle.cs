using System;
using System.Collections.Generic;
using System.Text;

namespace vehicle_management
{
    class Motorcycle : Vehicle
    {
        private string fuelType;
        private int engineSize;

        public string FuelType
        {
            get { return fuelType; }
            set { fuelType = value; }
        }

        public int EngineSize
        {
            get { return engineSize; }
            set { engineSize = value; }
        }

        public Motorcycle(string brand, string model, int year, string fuelType, int engineSize)
            : base(brand, model, year)
        {
            FuelType = fuelType;
            EngineSize = engineSize;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"[Motorcycle] Brand: {Brand}, Model: {Model}, Year: {Year}, Fuel: {FuelType}, Engine: {EngineSize}cc");
        }
    }

}
