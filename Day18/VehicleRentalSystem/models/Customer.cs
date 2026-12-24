
using System;

namespace VehicleRentalSystem.Models
{
    public class Customer
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        public int Age { get; set; }
        public string City { get; set; }

        private string customerPin;

        public string CustomerPin
        {
            set
            {
                if (value.Length == 4 &&
                    int.TryParse(value, out _))
                {
                    customerPin = value;
                }
                else
                {
                    Console.WriteLine("PIN must contain exactly four digits.");
                }
            }
        }

        public Customer()
        {
        }

        public Customer(string customerName, string email,
                        string phone, int age, string city)
        {
            CustomerName = customerName;
            CustomerEmail = email;
            PhoneNumber = phone;
            Age = age;
            City = city;
        }

        public void DisplayCustomer()
        {
            Console.WriteLine($"Customer Name: {CustomerName}");
            Console.WriteLine($"Email: {CustomerEmail}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
        }
    }
}
