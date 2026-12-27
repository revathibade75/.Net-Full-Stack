
using System;
using CourierManagement.Exceptions;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                try
                {
                    return int.Parse(input ?? "");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid whole number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large or too small.");
                }
            }
        }

        public static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                try
                {
                    double value = double.Parse(input ?? "");

                    if (double.IsNaN(value) || double.IsInfinity(value))
                    {
                        Console.WriteLine("Enter a finite number.");
                        continue;
                    }

                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large.");
                }
            }
        }

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                try
                {
                    return decimal.Parse(input ?? "");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid decimal number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large.");
                }
            }
        }

        public static double ReadWeight()
        {
            while (true)
            {
                double weight = ReadDouble("Enter package weight (kg): ");

                try
                {
                    if (weight <= 0 || weight > 50)
                        throw new InvalidWeightException();

                    return weight;
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static string ReadDestination(string source)
        {
            while (true)
            {
                string destination = ReadString("Enter destination: ");

                try
                {
                    if (string.IsNullOrWhiteSpace(destination) ||
                        string.Equals(destination, source,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDestinationException();
                    }

                    return destination;
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
