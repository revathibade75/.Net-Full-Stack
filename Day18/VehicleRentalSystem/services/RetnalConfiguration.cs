
namespace VehicleRentalSystem.Services
{
    public class RentalConfiguration
    {
        public decimal InsuranceCharge { get; private set; }
        public decimal HelmetCharge { get; private set; }
        public decimal LoadingCharge { get; private set; }

        private RentalConfiguration()
        {
            InsuranceCharge = 500;
            HelmetCharge = 100;
            LoadingCharge = 1000;
        }

        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }
    }
}
