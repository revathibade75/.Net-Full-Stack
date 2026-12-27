
using System;
using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        private Shipment[] shipments = new Shipment[100];
        private Customer[] customers = new Customer[100];

        private int shipmentCount = 0;
        private int customerCount = 0;
        private int dailyBookingCount = 0;
        private DateTime bookingDate = DateTime.Today;

        public void RegisterCustomer(Customer customer)
        {
            if (customerCount >= customers.Length)
                throw new InvalidOperationException("Customer storage is full.");

            customers[customerCount++] = customer;

            Console.WriteLine("Customer registered successfully!");
        }

        public void AddShipment(Shipment shipment)
        {
            if (bookingDate != DateTime.Today)
            {
                bookingDate = DateTime.Today;
                dailyBookingCount = 0;
            }

            if (dailyBookingCount >= 20)
                throw new DeliveryLimitExceededException();

            if (shipmentCount >= shipments.Length)
                throw new InvalidOperationException("Shipment storage is full.");

            foreach (Shipment existing in shipments)
            {
                if (existing != null &&
                    existing.ShipmentId == shipment.ShipmentId)
                {
                    throw new ArgumentException("Shipment ID already exists.");
                }
            }

            shipments[shipmentCount++] = shipment;
            dailyBookingCount++;

            Console.WriteLine("Shipment booked successfully!");
        }

        public Shipment[] GetAllShipments()
        {
            return shipments;
        }

        public Shipment GetShipmentById(int shipmentId)
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.ShipmentId == shipmentId)
                {
                    return shipment;
                }
            }

            throw new ShipmentNotFoundException();
        }

        public int GetShipmentCount()
        {
            return shipmentCount;
        }

        public void DisplayAllShipments()
        {
            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].DisplayShipmentDetails();
            }
        }

        public void CancelShipment(int shipmentId)
        {
            Shipment shipment = GetShipmentById(shipmentId);

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine("Delivered shipment cannot be cancelled.");
                return;
            }

            shipment.UpdateDeliveryStatus("Cancelled");

            Console.WriteLine("Shipment cancelled successfully.");
        }

        // Method Overloading - Early Binding

        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50m;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return (decimal)weight * 50m
                   + (decimal)distance * 2m;
        }

        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return (decimal)weight * 50m
                   + (decimal)distance * 2m
                   + insuranceCharge;
        }

        public (int TotalShipments,
                int DeliveredShipments,
                int PendingShipments,
                int CancelledShipments) GetShipmentStatistics()
        {
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            for (int i = 0; i < shipmentCount; i++)
            {
                switch (shipments[i].DeliveryStatus)
                {
                    case "Delivered":
                        delivered++;
                        break;

                    case "Cancelled":
                        cancelled++;
                        break;

                    default:
                        pending++;
                        break;
                }
            }

            return (
                shipmentCount,
                delivered,
                pending,
                cancelled
            );
        }
    }
}
