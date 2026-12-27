
using System;

namespace CourierManagement.Exceptions
{
    public class InvalidDestinationException : Exception
    {
        public InvalidDestinationException()
            : base("Please provide a valid shipment destination.")
        {
        }
    }
}
