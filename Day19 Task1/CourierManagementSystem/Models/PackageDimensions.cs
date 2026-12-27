
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public struct PackageDimensions : IMeasurable
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public PackageDimensions(
            double length,
            double width,
            double height)
        {
            Length = length;
            Width = width;
            Height = height;
        }

        public double CalculateVolume()
        {
            return Length * Width * Height;
        }

        public double CalculateVolumetricWeight()
        {
            return CalculateVolume() / 5000;
        }
    }
}
