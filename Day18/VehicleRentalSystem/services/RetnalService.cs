
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services
{
    public class RentalService
    {
        // Method overloading based on number of parameters

        public static decimal CalculateBill(decimal price)
        {
            return price;
        }

        public decimal CalculateBill(decimal price, int days)
        {
            return price * days;
        }

        public decimal CalculateBill(decimal price, int days,
                                     decimal discount)
        {
            decimal amount = price * days;
            return amount - (amount * discount / 100);
        }

        // Method overloading based on data types

        private List<Vehicle> vehicles;

        public RentalService(List<Vehicle> vehicles)
        {
            this.vehicles = vehicles;
        }

        public Vehicle SearchVehicle(int vehicleId)
        {
            return vehicles.FirstOrDefault(
                v => v.VehicleId == vehicleId);
        }

        public Vehicle SearchVehicle(string vehicleName)
        {
            return vehicles.FirstOrDefault(
                v => v.VehicleName.Equals(
                    vehicleName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Vehicle> SearchVehicle(decimal maximumRentalPrice)
        {
            return vehicles.Where(
                v => v.RentalPricePerDay <= maximumRentalPrice).ToList();
        }

        // Method overloading based on parameter order

        public void DisplayBooking(int bookingId, string customerName)
        {
            Console.WriteLine($"Booking ID: {bookingId}");
            Console.WriteLine($"Customer: {customerName}");
        }

        public void DisplayBooking(string customerName, int bookingId)
        {
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Booking ID: {bookingId}");
        }

        // Named arguments

        public Customer RegisterCustomer(
            string customerName, string email,
            string phoneNumber, int age, string city)
        {
            Customer customer = new Customer(
                customerName, email, phoneNumber, age, city);

            return customer;
        }

        // Optional parameters

        public void BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Console.WriteLine("\nBooking Information");
            Console.WriteLine($"Vehicle ID: {vehicleId}");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Rental Days: {rentalDays}");
            Console.WriteLine($"Insurance: {insuranceRequired}");
            Console.WriteLine($"Discount: {discountPercentage}%");
        }
    }
}
