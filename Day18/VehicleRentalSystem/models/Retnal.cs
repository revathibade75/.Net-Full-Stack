
namespace VehicleRentalSystem.Models
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Vehicle Vehicle { get; set; }
        public Customer Customer { get; set; }
        public int RentalDays { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal Discount { get; set; }
        public decimal GST { get; set; }
        public decimal FinalAmount { get; set; }

        public Rental(int bookingId, Vehicle vehicle,
                      Customer customer, int days,
                      decimal baseAmount, decimal extraCharges,
                      decimal discount, decimal gst,
                      decimal finalAmount)
        {
            BookingId = bookingId;
            Vehicle = vehicle;
            Customer = customer;
            RentalDays = days;
            BaseAmount = baseAmount;
            ExtraCharges = extraCharges;
            Discount = discount;
            GST = gst;
            FinalAmount = finalAmount;
        }

        public void DisplayInvoice()
        {
            Console.WriteLine("\n========== RENTAL INVOICE ==========");
            Console.WriteLine($"Booking ID: {BookingId}");
            Console.WriteLine($"Customer: {Customer.CustomerName}");
            Console.WriteLine($"Vehicle: {Vehicle.VehicleName}");
            Console.WriteLine($"Rental Days: {RentalDays}");
            Console.WriteLine($"Base Amount: Rs. {BaseAmount}");
            Console.WriteLine($"Additional Charges: Rs. {ExtraCharges}");
            Console.WriteLine($"Discount: Rs. {Discount}");
            Console.WriteLine($"GST: Rs. {GST}");
            Console.WriteLine($"Final Amount: Rs. {FinalAmount}");
            Console.WriteLine("====================================");
        }
    }
}
