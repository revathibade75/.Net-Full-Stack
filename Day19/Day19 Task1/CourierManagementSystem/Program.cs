using System.IO;
using System;
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Utilities;
using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using Microsoft.CSharp.RuntimeBinder;

namespace CourierManagement
{
    class Program
    {
        static ShipmentService shipmentService = new ShipmentService();
        static DeliveryService deliveryService = new DeliveryService();

        static int nextShipmentId = 1001;
        static int nextCustomerId = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine(" COURIER AND LOGISTICS MANAGEMENT");
            Console.WriteLine("======================================");

            DemonstrateLanguageFeatures();
            DemonstrateExceptionHandling();

            bool running = true;

            while (running)
            {
                try
                {
                    DisplayMenu();

                    int choice = InputHelper.ReadInt("Enter your choice: ");

                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            BookDomesticShipment();
                            break;

                        case 3:
                            BookInternationalShipment();
                            break;

                        case 4:
                            BookExpressShipment();
                            break;

                        case 5:
                            shipmentService.DisplayAllShipments();
                            break;

                        case 6:
                            TrackShipment();
                            break;

                        case 7:
                            CalculateDeliveryCharges();
                            break;

                        case 8:
                            CalculatePackageDimensions();
                            break;

                        case 9:
                            UpdateShipmentStatus();
                            break;

                        case 10:
                            CancelShipment();
                            break;

                        case 11:
                            DisplayShipmentStatistics();
                            break;

                        case 12:
                            running = false;
                            Console.WriteLine("Thank you for using our system!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Select 1 to 12.");
                            break;
                    }
                }
                catch (ShipmentNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (DeliveryLimitExceededException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Invalid input format: " + ex.Message);
                }
                catch (OverflowException ex)
                {
                    Console.WriteLine("Input value is too large.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Invalid argument: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected error: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Exit");
            Console.WriteLine("===============================");
        }

        static void RegisterCustomer()
        {
            Console.WriteLine("\n--- Customer Registration ---");

            string name = InputHelper.ReadString("Enter customer name: ");
            string email = InputHelper.ReadString("Enter email: ");
            string phone = InputHelper.ReadString("Enter phone number: ");
            string address = InputHelper.ReadString("Enter address: ");

            Customer customer = new Customer(
                nextCustomerId++,
                name,
                email,
                phone,
                address
            );

            shipmentService.RegisterCustomer(customer);

            Console.WriteLine(customer);
        }

        static void BookDomesticShipment()
        {
            Console.WriteLine("\n--- Domestic Shipment Booking ---");

            string sender = InputHelper.ReadString("Enter sender name: ");
            string receiver = InputHelper.ReadString("Enter receiver name: ");
            string source = InputHelper.ReadString("Enter source: ");
            string destination = InputHelper.ReadDestination(source);
            double weight = InputHelper.ReadWeight();
            double distance = InputHelper.ReadDouble("Enter distance (km): ");
            string state = InputHelper.ReadString("Enter state: ");

            if (distance <= 0)
                throw new ArgumentException("Distance must be greater than zero.");

            DomesticShipment shipment = new DomesticShipment(
                nextShipmentId++,
                sender,
                receiver,
                source,
                destination,
                weight,
                distance,
                state
            );

            shipmentService.AddShipment(shipment);

            decimal charge = shipment.CalculateDeliveryCharge();

            DisplayBill(charge, 0m, 0m);
            shipment.DisplayShipmentDetails();
        }

        static void BookExpressShipment()
        {
            Console.WriteLine("\n--- Express Shipment Booking ---");

            string sender = InputHelper.ReadString("Enter sender name: ");
            string receiver = InputHelper.ReadString("Enter receiver name: ");
            string source = InputHelper.ReadString("Enter source: ");
            string destination = InputHelper.ReadDestination(source);
            double weight = InputHelper.ReadWeight();
            double distance = InputHelper.ReadDouble("Enter distance (km): ");
            string state = InputHelper.ReadString("Enter state: ");
            string priority = InputHelper.ReadString("Enter priority level: ");
            int hours = InputHelper.ReadInt("Enter expected delivery hours: ");

            if (distance <= 0 || hours <= 0)
                throw new ArgumentException("Distance and delivery hours must be positive.");

            ExpressShipment shipment = new ExpressShipment(
                nextShipmentId++,
                sender,
                receiver,
                source,
                destination,
                weight,
                distance,
                state,
                priority,
                hours
            );

            shipmentService.AddShipment(shipment);

            decimal insurance = (decimal)weight * 10m;
            decimal charge = shipment.CalculateDeliveryCharge();

            DisplayBill(charge, insurance, 0m);
            shipment.DisplayShipmentDetails();
        }

        static void BookInternationalShipment()
        {
            Console.WriteLine("\n--- International Shipment Booking ---");

            string sender = InputHelper.ReadString("Enter sender name: ");
            string receiver = InputHelper.ReadString("Enter receiver name: ");
            string source = InputHelper.ReadString("Enter source: ");
            string destination = InputHelper.ReadDestination(source);
            double weight = InputHelper.ReadWeight();
            string country = InputHelper.ReadString("Enter destination country: ");
            decimal customs = InputHelper.ReadDecimal("Enter customs charge: ");
            decimal internationalCharge =
                InputHelper.ReadDecimal("Enter international shipping charge: ");

            if (customs < 0 || internationalCharge < 0)
                throw new ArgumentException("Charges cannot be negative.");

            InternationalShipment shipment = new InternationalShipment(
                nextShipmentId++,
                sender,
                receiver,
                source,
                destination,
                weight,
                country,
                customs,
                internationalCharge
            );

            shipmentService.AddShipment(shipment);

            decimal insurance = shipment.CalculateInsurance();
            decimal charge = shipment.CalculateDeliveryCharge();

            // Customs is included separately in the bill.
            decimal deliveryWithoutCustoms = charge - customs;

            DisplayBill(deliveryWithoutCustoms, insurance, customs);
            shipment.DisplayShipmentDetails();
            shipment.DisplayInsuranceDetails();
        }

        static void DisplayBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            var bill = deliveryService.CalculateShipmentBill(
                deliveryCharge,
                insuranceCharge,
                customsCharge
            );

            Console.WriteLine("\n--------- SHIPMENT BILL ---------");
            Console.WriteLine($"Delivery Charge : Rs. {deliveryCharge:F2}");
            Console.WriteLine($"Insurance       : Rs. {insuranceCharge:F2}");
            Console.WriteLine($"Customs         : Rs. {customsCharge:F2}");
            Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal:F2}");
            Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount:F2}");
            Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount:F2}");
            Console.WriteLine("---------------------------------");
        }

        static void TrackShipment()
        {
            Console.WriteLine("\n--- Track Shipment ---");

            int id = InputHelper.ReadInt("Enter shipment ID: ");
            Shipment shipment = shipmentService.GetShipmentById(id);

            if (shipment is ITrackable trackable)
            {
                deliveryService.TrackShipment(trackable);
            }
            else
            {
                Console.WriteLine($"Shipment ID: {shipment.ShipmentId}");
                Console.WriteLine($"Current Status: {shipment.DeliveryStatus}");
                Console.WriteLine($"Current Location: {shipment.Source}");
            }

            TrackingDetails tracking = new TrackingDetails(
                shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now
            );

            Console.WriteLine("\nTracking Record:");
            Console.WriteLine(tracking);
        }

        static void CalculateDeliveryCharges()
        {
            Console.WriteLine("\n--- Delivery Charge Calculation ---");

            double weight = InputHelper.ReadWeight();

            Console.WriteLine("1. Calculate using weight");
            Console.WriteLine("2. Calculate using weight and distance");
            Console.WriteLine("3. Calculate using weight, distance and insurance");

            int choice = InputHelper.ReadInt("Choose calculation type: ");

            decimal charge;

            switch (choice)
            {
                case 1:
                    charge = shipmentService.CalculateCharge(weight);
                    break;

                case 2:
                    double distance =
                        InputHelper.ReadDouble("Enter distance (km): ");

                    if (distance <= 0)
                        throw new ArgumentException("Distance must be positive.");

                    charge = shipmentService.CalculateCharge(weight, distance);
                    break;

                case 3:
                    double km = InputHelper.ReadDouble("Enter distance (km): ");
                    decimal insurance =
                        InputHelper.ReadDecimal("Enter insurance charge: ");

                    if (km <= 0 || insurance < 0)
                        throw new ArgumentException("Invalid distance or insurance.");

                    charge = shipmentService.CalculateCharge(
                        weight, km, insurance
                    );
                    break;

                default:
                    Console.WriteLine("Invalid calculation choice.");
                    return;
            }

            Console.WriteLine($"Calculated Charge: Rs. {charge:F2}");
        }

        static void CalculatePackageDimensions()
        {
            Console.WriteLine("\n--- Package Dimensions ---");

            double length = InputHelper.ReadDouble("Enter length (cm): ");
            double width = InputHelper.ReadDouble("Enter width (cm): ");
            double height = InputHelper.ReadDouble("Enter height (cm): ");

            if (length <= 0 || width <= 0 || height <= 0)
                throw new ArgumentException("Dimensions must be positive.");

            PackageDimensions dimensions =
                new PackageDimensions(length, width, height);

            deliveryService.DisplayPackageDimensions(dimensions);

            // Demonstrating struct value-copy behavior.
            PackageDimensions copiedDimensions = dimensions;
            copiedDimensions.Length = copiedDimensions.Length + 10;

            Console.WriteLine("\nStruct Value Copy Demonstration:");
            Console.WriteLine($"Original Length: {dimensions.Length}");
            Console.WriteLine($"Copied Length  : {copiedDimensions.Length}");
        }

        static void UpdateShipmentStatus()
        {
            Console.WriteLine("\n--- Update Shipment Status ---");

            int id = InputHelper.ReadInt("Enter shipment ID: ");
            Shipment shipment = shipmentService.GetShipmentById(id);

            Console.WriteLine("1. Booked");
            Console.WriteLine("2. In Transit");
            Console.WriteLine("3. Out for Delivery");
            Console.WriteLine("4. Delivered");

            int choice = InputHelper.ReadInt("Select new status: ");

            string status = choice switch
            {
                1 => "Booked",
                2 => "In Transit",
                3 => "Out for Delivery",
                4 => "Delivered",
                _ => ""
            };

            if (status == "")
            {
                Console.WriteLine("Invalid status choice.");
                return;
            }

            if (shipment.DeliveryStatus == "Cancelled")
            {
                Console.WriteLine("Cancelled shipment cannot be updated.");
                return;
            }

            shipment.UpdateDeliveryStatus(status);

            Console.WriteLine("Shipment status updated successfully.");
            Console.WriteLine($"New Status: {shipment.DeliveryStatus}");
        }

        static void CancelShipment()
        {
            Console.WriteLine("\n--- Cancel Shipment ---");

            int id = InputHelper.ReadInt("Enter shipment ID: ");

            shipmentService.CancelShipment(id);
        }

        static void DisplayShipmentStatistics()
        {
            Console.WriteLine("\n--- Shipment Statistics ---");

            var statistics = shipmentService.GetShipmentStatistics();

            Console.WriteLine($"Total Shipments     : {statistics.TotalShipments}");
            Console.WriteLine($"Delivered Shipments : {statistics.DeliveredShipments}");
            Console.WriteLine($"Pending Shipments   : {statistics.PendingShipments}");
            Console.WriteLine($"Cancelled Shipments : {statistics.CancelledShipments}");

            // Tuple deconstruction demonstration.
            var (total, delivered, pending, cancelled) = statistics;

            Console.WriteLine("\nStatistics using deconstruction:");
            Console.WriteLine($"Total: {total}, Delivered: {delivered}, Pending: {pending}, Cancelled: {cancelled}");
        }

        static void DisplayTrackingInformation(dynamic information)
        {
            Console.WriteLine($"Value: {information}");
            Console.WriteLine($"Runtime Type: {information.GetType()}");
        }

        static void DemonstrateLanguageFeatures()
        {
            Console.WriteLine("\n--- C# Feature Demonstrations ---");

            // Record equality and with-expression.
            Customer customer1 = new Customer(
                1, "Ravi", "ravi@example.com", "9876543210", "Vijayawada"
            );

            Customer customer2 = new Customer(
                1, "Ravi", "ravi@example.com", "9876543210", "Vijayawada"
            );

            Console.WriteLine($"Record value equality: {customer1 == customer2}");

            Customer updatedCustomer = customer1 with
            {
                Address = "Gudivada"
            };

            Console.WriteLine($"Original Address: {customer1.Address}");
            Console.WriteLine($"Copied Address  : {updatedCustomer.Address}");

            // Dynamic type demonstration.
            dynamic value = 100;
            DisplayTrackingInformation(value);

            value = "Shipment in transit";
            DisplayTrackingInformation(value);

            TrackingDetails details = new TrackingDetails(
                101, "Vijayawada", "In Transit", DateTime.Now
            );

            value = details;
            DisplayTrackingInformation(value);

            value = true;
            DisplayTrackingInformation(value);

            // Invalid dynamic member access: runtime exception.
            try
            {
                dynamic invalidValue = "Courier";
                Console.WriteLine(invalidValue.UnknownMember);
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine("Dynamic runtime error handled: " + ex.Message);
            }

            // var is statically typed.
            var city = "Vijayawada";
            Console.WriteLine($"var example: {city}, Type: {city.GetType()}");

            // Tuple example.
            var sampleBill = deliveryService.CalculateShipmentBill(
                500m, 100m, 0m
            );

            Console.WriteLine(
                $"Sample Bill: Subtotal={sampleBill.Subtotal}, GST={sampleBill.GSTAmount}, Final={sampleBill.FinalAmount}"
            );
        }

static void DemonstrateExceptionHandling()
{
    Console.WriteLine("\n--- Exception Handling Demonstrations ---");

    // DivideByZeroException
    try
    {
        int number = 10;
        int zero = 0;
        Console.WriteLine(number / zero);
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine("DivideByZeroException handled: " + ex.Message);
    }

    // NullReferenceException
    try
    {
        string? name = null;
        Console.WriteLine(name!.Length);
    }
    catch (NullReferenceException ex)
    {
        Console.WriteLine("NullReferenceException handled: " + ex.Message);
    }

    // IndexOutOfRangeException
    try
    {
        int[] numbers = { 10, 20, 30 };
        Console.WriteLine(numbers[10]);
    }
    catch (IndexOutOfRangeException ex)
    {
        Console.WriteLine("IndexOutOfRangeException handled: " + ex.Message);
    }

    // FileNotFoundException
    try
    {
        File.ReadAllText("missing-file.txt");
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine("FileNotFoundException handled: " + ex.Message);
    }

    // Exception filter using when
    try
    {
        throw new ArgumentException("Invalid shipment argument.");
    }
    catch (Exception ex) when (ex is ArgumentException)
    {
        Console.WriteLine("Exception filter handled: " + ex.Message);
    }
}

    }
}
