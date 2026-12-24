
namespace VehicleRentalSystem.Models
{
    public class Vehicle
    {
        protected int vehicleId;
        protected string vehicleName;
        protected string registrationNumber;
        protected decimal rentalPricePerDay;
        protected bool isAvailable;

        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        public const decimal GST_RATE = 18;
        public const int MAX_RENTAL_DAYS = 30;

        public readonly DateTime registrationDate;

        public int VehicleId => vehicleId;

        public string VehicleName { get; set; }
        public string VehicleColor { get; set; }

        public string RegistrationNumber
        {
            get => registrationNumber;
            init => registrationNumber = value;
        }

        public decimal RentalPricePerDay
        {
            get => rentalPricePerDay;
            set
            {
                if (value > 0)
                    rentalPricePerDay = value;
                else
                    Console.WriteLine("Rental price must be greater than zero.");
            }
        }

        public int RentalDays { get; set; }

        public decimal TotalRentalAmount =>
            RentalPricePerDay * RentalDays;

        public decimal GSTAmount =>
            TotalRentalAmount * GST_RATE / 100;

        public bool IsAvailable => isAvailable;

        static Vehicle()
        {
            companyName = "City Wheels Rental";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle class initialized.");
        }

        public Vehicle() : this(0, "Unknown Vehicle", 500)
        {
            Console.WriteLine("Parameterless constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 500)
        {
            Console.WriteLine("Two-parameter constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName,
                       decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.VehicleName = vehicleName;
            this.rentalPricePerDay = rentalPricePerDay > 0
                ? rentalPricePerDay : 500;

            this.isAvailable = true;
            this.registrationDate = DateTime.Now;
            this.RentalDays = 1;

            totalVehicles++;

            Console.WriteLine("Three-parameter constructor executed.");
        }

        public Vehicle(Vehicle other)
            : this(totalVehicles + 101, other.VehicleName,
                   other.RentalPricePerDay)
        {
            VehicleColor = other.VehicleColor;
            RegistrationNumber = "COPY" + VehicleId;
        }

        public virtual decimal CalculateRental(int days)
        {
            return RentalPricePerDay * days;
        }

        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine($"Vehicle ID: {VehicleId}");
            Console.WriteLine($"Vehicle Name: {VehicleName}");
            Console.WriteLine($"Registration Number: {RegistrationNumber}");
            Console.WriteLine($"Color: {VehicleColor}");
            Console.WriteLine($"Rental Price/Day: Rs. {RentalPricePerDay}");
            Console.WriteLine($"Availability: {(isAvailable ? "Available" : "Rented")}");
            Console.WriteLine($"Registration Date: {registrationDate}");
        }

        public void RentVehicle()
        {
            isAvailable = false;
        }

        public void ReturnVehicle()
        {
            isAvailable = true;
        }

        public decimal CalculateRentalAmount(int days)
        {
            return CalculateRental(days);
        }

        public void UpdateRentalPrice(decimal price)
        {
            RentalPricePerDay = price;
        }

        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        public static bool ValidateRentalDays(int days)
        {
            return days >= 1 && days <= MAX_RENTAL_DAYS;
        }

        public static void DisplayCompanyDetails()
        {
            Console.WriteLine($"Company: {companyName}");
            Console.WriteLine("Vehicle Rental Management System");
        }

        public static void DisplayStatistics()
        {
            Console.WriteLine($"Total Vehicles: {totalVehicles}");
            Console.WriteLine($"Total Bookings: {totalBookings}");
            Console.WriteLine($"Total Revenue: Rs. {totalRevenue}");
        }

        public void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine($"Rental Price: Rs. {price}");
        }

        public void CalculateRentalBill(
            decimal price, int days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = price * days;
            gstAmount = CalculateGST(baseAmount);
            finalAmount = baseAmount + gstAmount;
        }

        public decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
                total += charge;

            return total;
        }
        public void ShowCurrentVehicle()
{
    this.DisplayVehicleDetails();
}
    }
}
