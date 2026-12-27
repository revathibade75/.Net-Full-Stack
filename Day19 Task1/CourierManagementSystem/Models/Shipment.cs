
using System;

namespace CourierManagement.Models
{
    public class Shipment
    {
        public int ShipmentId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public double Weight { get; set; }
        public DateTime BookingDate { get; set; }
        public string DeliveryStatus { get; set; }

        public Shipment(
            int shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight)
        {
            ShipmentId = shipmentId;
            SenderName = senderName;
            ReceiverName = receiverName;
            Source = source;
            Destination = destination;
            Weight = weight;
            BookingDate = DateTime.Now;
            DeliveryStatus = "Booked";
        }

        public virtual decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50m;
        }

        public virtual void DisplayShipmentDetails()
        {
            Console.WriteLine("\n--- Shipment Details ---");
            Console.WriteLine($"Shipment ID     : {ShipmentId}");
            Console.WriteLine($"Sender Name     : {SenderName}");
            Console.WriteLine($"Receiver Name   : {ReceiverName}");
            Console.WriteLine($"Source          : {Source}");
            Console.WriteLine($"Destination     : {Destination}");
            Console.WriteLine($"Weight          : {Weight} kg");
            Console.WriteLine($"Booking Date    : {BookingDate}");
            Console.WriteLine($"Delivery Status : {DeliveryStatus}");
            Console.WriteLine($"Delivery Charge : Rs. {CalculateDeliveryCharge():F2}");
        }

        public virtual void UpdateDeliveryStatus(string status)
        {
            DeliveryStatus = status;
        }
    }
}
