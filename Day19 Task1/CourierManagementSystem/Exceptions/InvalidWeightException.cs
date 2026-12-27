
using System;

namespace CourierManagement.Exceptions
{
    public class InvalidWeightException : Exception
    {
        public InvalidWeightException()
            : base("Package weight must be greater than 0 and not exceed 50 kg.")
        {
        }
    }
}
