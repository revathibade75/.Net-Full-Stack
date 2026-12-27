
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment,
        ITrackable, IInsurable, IDeliverable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }

        public InternationalShipment(
            int shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            string destinationCountry,
            decimal customsCharge,
            decimal internationalShippingCharge)
            : base(shipmentId, senderName, receiverName,
                   source, destination, weight)
        {
            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = internationalShippingCharge;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return ((decimal)Weight * 500m)
                   + CustomsCharge
                   + InternationalShippingCharge;
        }

        public decimal CalculateInsurance()
        {
            return (decimal)Weight * 10m;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance():F2}");
        }

        public void TrackShipment()
        {
            Console.WriteLine($"Tracking International Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
        }

        public string GetCurrentLocation()
        {
            return DestinationCountry;
        }

        public void DeliverShipment()
        {
            UpdateDeliveryStatus();
            Console.WriteLine("International shipment delivered successfully.");
        }

        public void UpdateDeliveryStatus()
        {
            DeliveryStatus = "Delivered";
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Charge      : Rs. {CustomsCharge:F2}");
            Console.WriteLine($"International Charge: Rs. {InternationalShippingCharge:F2}");
        }
    }
}
