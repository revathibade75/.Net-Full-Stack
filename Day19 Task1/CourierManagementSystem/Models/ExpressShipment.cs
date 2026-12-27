
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class ExpressShipment : DomesticShipment,
        ITrackable, IDeliverable
    {
        public string PriorityLevel { get; set; }
        public int ExpectedDeliveryHours { get; set; }

        public ExpressShipment(
            int shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            double distance,
            string state,
            string priorityLevel,
            int expectedDeliveryHours)
            : base(shipmentId, senderName, receiverName,
                   source, destination, weight, distance, state)
        {
            PriorityLevel = priorityLevel;
            ExpectedDeliveryHours = expectedDeliveryHours;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200m;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Priority Level  : {PriorityLevel}");
            Console.WriteLine($"Expected Hours  : {ExpectedDeliveryHours}");
        }

        public void TrackShipment()
        {
            Console.WriteLine($"Tracking Express Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
        }

        public string GetCurrentLocation()
        {
            return Destination;
        }

        public void DeliverShipment()
        {
            UpdateDeliveryStatus();
            Console.WriteLine("Express shipment delivered successfully.");
        }

        public void UpdateDeliveryStatus()
        {
            DeliveryStatus = "Delivered";
        }
    }
}
