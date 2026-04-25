using System;
using System.Collections.Generic;

namespace vehicle_management
{ 

    class Program
    {
        static void Main(string[] args)
        {
            Garage garage = new Garage();

            Console.WriteLine("=== Car məlumatları ===");
            Console.Write("Brand: ");
            string cBrand = Console.ReadLine();

            Console.Write("Model: ");
            string cModel = Console.ReadLine();

            Console.Write("Year: ");
            int cYear = int.Parse(Console.ReadLine());

            Console.Write("Fuel Type: ");
            string cFuel = Console.ReadLine();

            Console.Write("Door Count: ");
            int cDoor = int.Parse(Console.ReadLine());

            garage.AddVehicle(new Car(cBrand, cModel, cYear, cFuel, cDoor));

   
            Console.WriteLine("\n=== Motorcycle məlumatları ===");
            Console.Write("Brand: ");
            string mBrand = Console.ReadLine();

            Console.Write("Model: ");
            string mModel = Console.ReadLine();

            Console.Write("Year: ");
            int mYear = int.Parse(Console.ReadLine());

            Console.Write("Fuel Type: ");
            string mFuel = Console.ReadLine();

            Console.Write("Engine Size: ");
            int mEngine = int.Parse(Console.ReadLine());

            garage.AddVehicle(new Motorcycle(mBrand, mModel, mYear, mFuel, mEngine));

            Console.WriteLine("\n=== Truck məlumatları ===");
            Console.Write("Brand: ");
            string tBrand = Console.ReadLine();

            Console.Write("Model: ");
            string tModel = Console.ReadLine();

            Console.Write("Year: ");
            int tYear = int.Parse(Console.ReadLine());

            Console.Write("Load Capacity (kg): ");
            int tLoad = int.Parse(Console.ReadLine());

            garage.AddVehicle(new Truck(tBrand, tModel, tYear, tLoad));

            Console.WriteLine("\n=== Garage Vehicles ===");
            garage.ShowAllVehicles();
        }
    }
}
