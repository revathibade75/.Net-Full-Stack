
using System;

namespace CourierManagement.Exceptions
{
    public class ShipmentNotFoundException : Exception
    {
        public ShipmentNotFoundException()
            : base("Shipment not found. Please enter a valid shipment ID.")
        {
        }
    }
}
