
using System;

namespace VehicleRentalSystem.Models
{
    public class Bike : Vehicle
    {
        public int EngineCapacity { get; set; }
        public bool HelmetAvailable { get; set; }
        public decimal Mileage { get; set; }

        public Bike(int id, string name, decimal price,
                    int engine, bool helmet, decimal mileage,
                    string registration)
            : base(id, name, price)
        {
            EngineCapacity = engine;
            HelmetAvailable = helmet;
            Mileage = mileage;
            registrationNumber = registration;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 100;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine("Vehicle Type: Bike");
            Console.WriteLine($"Engine Capacity: {EngineCapacity} CC");
            Console.WriteLine($"Helmet Available: {(HelmetAvailable ? "Yes" : "No")}");
            Console.WriteLine($"Mileage: {Mileage} KM/L");
        }
    }
}
