
using System;

namespace CourierManagement.Models
{
    public record TrackingDetails(
        int TrackingId,
        string CurrentLocation,
        string DeliveryStatus,
        DateTime UpdatedDate
    );
}
