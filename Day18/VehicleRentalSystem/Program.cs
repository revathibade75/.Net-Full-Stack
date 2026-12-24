
using System;
using System.Collections.Generic;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem
{
    class Program
    {
        static List<Vehicle> vehicles = new List<Vehicle>();
        static List<Rental> bookings = new List<Rental>();
        static List<Customer> customers = new List<Customer>();

        static RentalService service;
        static int nextBookingId = 1001;

        static void Main(string[] args)
        {
            LoadSampleVehicles();

            service = new RentalService(vehicles);

            Vehicle.DisplayCompanyDetails();
            // Private constructor demonstration
RentalConfiguration config =
    RentalConfiguration.CreateConfiguration();

Console.WriteLine(
    $"Insurance Configuration: Rs. {config.InsuranceCharge}");

            // Demonstrate constructor types and copy constructor
            Vehicle copy = new Vehicle(vehicles[0]);
            copy.DisplayVehicleDetails();

            // Demonstrate type casting
            DemonstrateTypeCasting();

            // Demonstrate method overloading
            DemonstrateOverloading();

            int choice;

            do
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("     VEHICLE RENTAL MANAGEMENT SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Display All Vehicles");
                Console.WriteLine("3. Display Available Vehicles");
                Console.WriteLine("4. Register Customer");
                Console.WriteLine("5. Search Vehicle");
                Console.WriteLine("6. Book Vehicle");
                Console.WriteLine("7. Return Vehicle");
                Console.WriteLine("8. Calculate Rental Bill");
                Console.WriteLine("9. Display Booking History");
                Console.WriteLine("10. Display Company Statistics");
                Console.WriteLine("11. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddVehicle();
                        break;

                    case 2:
                        DisplayAllVehicles();
                        break;

                    case 3:
                        DisplayAvailableVehicles();
                        break;

                    case 4:
                        RegisterCustomer();
                        break;

                    case 5:
                        SearchVehicle();
                        break;

                    case 6:
                        BookVehicle();
                        break;

                    case 7:
                        ReturnVehicle();
                        break;

                    case 8:
                        CalculateBill();
                        break;

                    case 9:
                        DisplayBookingHistory();
                        break;

                    case 10:
                        Vehicle.DisplayStatistics();
                        break;

                    case 11:
                        Console.WriteLine("Thank you for using City Wheels Rental!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 11);
        }

        static void LoadSampleVehicles()
        {
            vehicles.Add(new Car(
                101, "Hyundai Creta", 1500,
                5, "Petrol", true, "AP39AB1234"));

            vehicles.Add(new Car(
                102, "Tata Nexon", 1800,
                5, "Diesel", true, "AP39CD5678"));

            vehicles.Add(new Bike(
                201, "Royal Enfield", 500,
                350, true, 35, "AP39EF1234"));

            vehicles.Add(new Bike(
                202, "Honda Activa", 300,
                110, true, 45, "AP39GH5678"));

            vehicles.Add(new Truck(
                301, "Tata Truck", 3000,
                10, 6, 15, "AP39IJ1234"));

            vehicles.Add(new Truck(
                302, "Ashok Leyland", 3500,
                15, 10, 20, "AP39KL5678"));
        }

        static void AddVehicle()
        {
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Truck");
            Console.Write("Select vehicle type: ");

            if (!int.TryParse(Console.ReadLine(), out int type) ||
                type < 1 || type > 3)
            {
                Console.WriteLine("Invalid vehicle type.");
                return;
            }

            Console.Write("Enter Vehicle ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            if (service.SearchVehicle(id) != null)
            {
                Console.WriteLine("Vehicle ID already exists.");
                return;
            }

            Console.Write("Enter Vehicle Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Rental Price Per Day: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
                price <= 0)
            {
                Console.WriteLine("Invalid rental price.");
                return;
            }

            Console.Write("Enter Registration Number: ");
            string registration = Console.ReadLine() ?? "";

            Vehicle vehicle;

            if (type == 1)
            {
                Console.Write("Number of Seats: ");
                if (!int.TryParse(Console.ReadLine(), out int seats))
                    return;

                Console.Write("Fuel Type: ");
                string fuel = Console.ReadLine() ?? "";

                Console.Write("AC Available (true/false): ");
                if (!bool.TryParse(Console.ReadLine(), out bool ac))
                    return;

                vehicle = new Car(id, name, price, seats,
                                  fuel, ac, registration);
            }
            else if (type == 2)
            {
                Console.Write("Engine Capacity: ");
                if (!int.TryParse(Console.ReadLine(), out int engine))
                    return;

                Console.Write("Helmet Available (true/false): ");
                if (!bool.TryParse(Console.ReadLine(), out bool helmet))
                    return;

                Console.Write("Mileage: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal mileage))
                    return;

                vehicle = new Bike(id, name, price, engine,
                                   helmet, mileage, registration);
            }
            else
            {
                Console.Write("Loading Capacity: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal capacity))
                    return;

                Console.Write("Number of Wheels: ");
                if (!int.TryParse(Console.ReadLine(), out int wheels))
                    return;

                Console.Write("Maximum Load: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal load))
                    return;

                vehicle = new Truck(id, name, price, capacity,
                                    wheels, load, registration);
            }

            vehicles.Add(vehicle);
            service = new RentalService(vehicles);

            Console.WriteLine("Vehicle added successfully!");
        }

        static void DisplayAllVehicles()
        {
            Console.WriteLine("\n========== ALL VEHICLES ==========");

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("----------------------------------");
            }
        }

        static void DisplayAvailableVehicles()
        {
            Console.WriteLine("\n========== AVAILABLE VEHICLES ==========");

            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.IsAvailable)
                {
                    vehicle.DisplayVehicleDetails();
                    Console.WriteLine("----------------------------------");
                }
            }
        }

        static void RegisterCustomer()
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
                return;

            Console.Write("Enter City: ");
            string city = Console.ReadLine() ?? "";

            Customer customer = service.RegisterCustomer(
                city: city,
                age: age,
                phoneNumber: phone,
                email: email,
                customerName: name);

            Console.Write("Enter 4-digit PIN: ");
            customer.CustomerPin = Console.ReadLine() ?? "";

            customers.Add(customer);

            Console.WriteLine("Customer registered successfully!");
        }

        static void SearchVehicle()
        {
            Console.WriteLine("\n1. Search by Vehicle ID");
            Console.WriteLine("2. Search by Vehicle Name");
            Console.WriteLine("3. Search by Maximum Rental Price");

            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int option))
                return;

            if (option == 1)
            {
                Console.Write("Enter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int id))
                    return;

                Vehicle vehicle = service.SearchVehicle(id);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found.");
            }
            else if (option == 2)
            {
                Console.Write("Enter Vehicle Name: ");
                string name = Console.ReadLine() ?? "";

                Vehicle vehicle = service.SearchVehicle(name);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found.");
            }
            else if (option == 3)
            {
                Console.Write("Enter Maximum Price: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                    return;

                List<Vehicle> result = service.SearchVehicle(price);

                foreach (Vehicle vehicle in result)
                    vehicle.DisplayVehicleDetails();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        static void BookVehicle()
        {
            Console.Write("Enter Vehicle ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Vehicle vehicle = service.SearchVehicle(id);

            if (vehicle == null || !vehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle not found or already rented.");
                return;
            }

            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Customer customer = customers.Find(
                c => c.CustomerName.Equals(
                    name, StringComparison.OrdinalIgnoreCase));

            if (customer == null)
            {
                Console.WriteLine("Please register the customer first.");
                return;
            }

            Console.Write("Enter Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int days) ||
                !Vehicle.ValidateRentalDays(days))
            {
                Console.WriteLine("Rental days must be between 1 and 30.");
                return;
            }

            Console.Write("Enter Discount Percentage: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal discount) ||
                discount < 0 || discount > 100)
            {
                Console.WriteLine("Invalid discount.");
                return;
            }

            Console.Write("Insurance Required (true/false): ");

            if (!bool.TryParse(Console.ReadLine(), out bool insurance))
                return;

            // Demonstrate optional parameters and named arguments
            service.BookVehicle(
                vehicleId: id,
                customerName: name,
                rentalDays: days,
                insuranceRequired: insurance,
                discountPercentage: discount);

            decimal baseAmount = vehicle.CalculateRental(days);

            decimal extraCharges = insurance ? 500 : 0;

            decimal subtotal = baseAmount + extraCharges;
            decimal discountAmount = subtotal * discount / 100;
            decimal taxableAmount = subtotal - discountAmount;
            decimal gst = Vehicle.CalculateGST(taxableAmount);
            decimal finalAmount = taxableAmount + gst;

            vehicle.RentVehicle();

            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            Rental rental = new Rental(
                nextBookingId++,
                vehicle,
                customer,
                days,
                baseAmount,
                extraCharges,
                discountAmount,
                gst,
                finalAmount);

            bookings.Add(rental);

            rental.DisplayInvoice();

            Console.WriteLine("Vehicle Booked Successfully!");
        }

        static void ReturnVehicle()
        {
            Console.Write("Enter Vehicle ID to return: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Vehicle vehicle = service.SearchVehicle(id);

            if (vehicle == null || vehicle.IsAvailable)
            {
                Console.WriteLine("Invalid vehicle or vehicle is not rented.");
                return;
            }

            vehicle.ReturnVehicle();

            Console.WriteLine("Vehicle returned successfully!");
        }

        static void CalculateBill()
        {
            Console.Write("Enter Rental Price Per Day: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
                price <= 0)
                return;

            Console.Write("Enter Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int days) ||
                !Vehicle.ValidateRentalDays(days))
                return;

            decimal baseAmount;
            decimal gst;
            decimal finalAmount;

            Vehicle temp = vehicles[0];

            temp.CalculateRentalBill(
                price, days,
                out baseAmount,
                out gst,
                out finalAmount);

            Console.WriteLine($"Base Amount: Rs. {baseAmount}");
            Console.WriteLine($"GST: Rs. {gst}");
            Console.WriteLine($"Final Amount: Rs. {finalAmount}");
        }

        static void DisplayBookingHistory()
        {
            Console.WriteLine("\n========== BOOKING HISTORY ==========");

            if (bookings.Count == 0)
            {
                Console.WriteLine("No bookings available.");
                return;
            }

            foreach (Rental rental in bookings)
                rental.DisplayInvoice();
        }

        static void DemonstrateTypeCasting()
        {
            Console.WriteLine("\n========== TYPE CASTING ==========");

            // Implicit casting
            byte b = 10;
            int i = b;

            int number = 100;
            long l = number;
            double d = number;

            char ch = 'A';
            int charValue = ch;

            Console.WriteLine($"byte to int: {b} -> {i}");
            Console.WriteLine($"int to long: {number} -> {l}");
            Console.WriteLine($"int to double: {number} -> {d}");
            Console.WriteLine($"char to int: {ch} -> {charValue}");

            // Explicit casting
            double decimalValue = 123.45;
            int convertedInt = (int)decimalValue;

            decimal amount = 456.78m;
            int convertedAmount = (int)amount;

            long largeNumber = 1000;
            int smallNumber = (int)largeNumber;

            int ascii = 65;
            char convertedChar = (char)ascii;

            Console.WriteLine($"double to int: {decimalValue} -> {convertedInt}");
            Console.WriteLine($"decimal to int: {amount} -> {convertedAmount}");
            Console.WriteLine($"long to int: {largeNumber} -> {smallNumber}");
            Console.WriteLine($"int to char: {ascii} -> {convertedChar}");

            // Upcasting
            Vehicle vehicle = new Car(
                501, "Test Car", 1500,
                5, "Petrol", true, "TEST501");

            vehicle.DisplayVehicleDetails();

            // Downcasting using pattern matching
            if (vehicle is Car car)
            {
                Console.WriteLine($"Car seats: {car.NumberOfSeats}");
            }

            Vehicle bikeVehicle = new Bike(
                502, "Test Bike", 500,
                150, true, 40, "TEST502");

            if (bikeVehicle is Bike bike)
            {
                Console.WriteLine($"Bike mileage: {bike.Mileage}");
            }

            Vehicle truckVehicle = new Truck(
                503, "Test Truck", 3000,
                10, 6, 15, "TEST503");

            if (truckVehicle is Truck truck)
            {
                Console.WriteLine($"Truck load: {truck.MaximumLoad}");
            }
        }

        static void DemonstrateOverloading()
        {
            Console.WriteLine("\n========== METHOD OVERLOADING ==========");

            Console.WriteLine(RentalService.CalculateBill(1000));

            Console.WriteLine(service.CalculateBill(1000, 5));

            Console.WriteLine(service.CalculateBill(1000, 5, 10));

            service.DisplayBooking(1001, "Ravi Kumar");
            service.DisplayBooking("Ravi Kumar", 1001);

            Console.WriteLine("\nAdditional Charges:");

            Vehicle vehicle = vehicles[0];

            Console.WriteLine(vehicle.CalculateTotalAdditionalCharges());
            Console.WriteLine(vehicle.CalculateTotalAdditionalCharges(100, 500));
            Console.WriteLine(vehicle.CalculateTotalAdditionalCharges(100, 500, 200));
            Console.WriteLine(vehicle.CalculateTotalAdditionalCharges(
                100, 200, 300, 400, 500));

            decimal price = 1500;
            vehicle.DisplayRentalPrice(in price);
        }
    }
}
