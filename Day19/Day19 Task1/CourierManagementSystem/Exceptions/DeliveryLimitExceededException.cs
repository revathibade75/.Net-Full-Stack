
using System;

namespace CourierManagement.Exceptions
{
    public class DeliveryLimitExceededException : Exception
    {
        public DeliveryLimitExceededException()
            : base("Daily shipment booking limit exceeded.")
        {
        }
    }
}
