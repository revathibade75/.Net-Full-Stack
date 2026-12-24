
using System;

namespace VehicleRentalSystem.Models
{
    public class Truck : Vehicle
    {
        public decimal LoadingCapacity { get; set; }
        public int NumberOfWheels { get; set; }
        public decimal MaximumLoad { get; set; }

        public Truck(int id, string name, decimal price,
                     decimal capacity, int wheels, decimal maximumLoad,
                     string registration)
            : base(id, name, price)
        {
            LoadingCapacity = capacity;
            NumberOfWheels = wheels;
            MaximumLoad = maximumLoad;
            registrationNumber = registration;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 1000;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine("Vehicle Type: Truck");
            Console.WriteLine($"Loading Capacity: {LoadingCapacity} Tons");
            Console.WriteLine($"Number Of Wheels: {NumberOfWheels}");
            Console.WriteLine($"Maximum Load: {MaximumLoad} Tons");
        }
    }
}
