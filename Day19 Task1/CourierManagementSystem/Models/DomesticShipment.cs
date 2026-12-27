
using System;

namespace CourierManagement.Models
{
    public class DomesticShipment : Shipment
    {
        public double Distance { get; set; }
        public string State { get; set; }

        public DomesticShipment(
            int shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            double distance,
            string state)
            : base(shipmentId, senderName, receiverName,
                   source, destination, weight)
        {
            Distance = distance;
            State = state;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50m;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Distance        : {Distance} km");
            Console.WriteLine($"State           : {State}");
        }
    }
}
