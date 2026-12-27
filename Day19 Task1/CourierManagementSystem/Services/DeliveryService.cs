
using System;
using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        public (decimal Subtotal,
                decimal GSTAmount,
                decimal FinalAmount)
        CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge + insuranceCharge + customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // Interface parameter demonstrates loose coupling.
        public void TrackShipment(ITrackable trackable)
        {
            trackable.TrackShipment();

            Console.WriteLine(
                "Current Location: " +
                trackable.GetCurrentLocation()
            );
        }

        public void DeliverShipment(IDeliverable deliverable)
        {
            deliverable.DeliverShipment();
        }

        public void DisplayInsurance(IInsurable insurable)
        {
            insurable.DisplayInsuranceDetails();
        }

        public void DisplayPackageDimensions(IMeasurable measurable)
        {
            Console.WriteLine(
                $"Volume: {measurable.CalculateVolume():F2} cubic cm"
            );

            Console.WriteLine(
                $"Volumetric Weight: {measurable.CalculateVolumetricWeight():F2} kg"
            );
        }
    }
}
