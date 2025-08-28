using System;

namespace WeAreCars.Models
{
    public class Car
    {
        public string Model { get; }
        public CarType Type { get; }
        public FuelType Fuel { get; }

        public Car(string model, CarType type, FuelType fuel)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
            Type = type;
            Fuel = fuel;
        }

        public decimal GetCarTypePrice()
        {
            switch (Type)
            {
                case CarType.Hatchback:
                    return 0m;
                case CarType.Saloon:
                    return 10m;
                case CarType.SUV:
                    return 20m;
                case CarType.Van:
                    return 30m;
                default:
                    throw new InvalidOperationException($"Unknown car type: {Type}");
            }
        }

        public decimal GetFuelTypePrice()
        {
            switch (Fuel)
            {
                case FuelType.Petrol:
                    return 0m;
                case FuelType.Diesel:
                    return 5m;
                case FuelType.Hybrid:
                    return 10m;
                case FuelType.Electric:
                    return 15m;
                default:
                    throw new InvalidOperationException($"Unknown fuel type: {Fuel}");
            }
        }

        public override string ToString() => $"{Model} ({Type}, {Fuel})";
    }

    public enum CarType { Hatchback, Saloon, SUV, Van }
    public enum FuelType { Petrol, Diesel, Hybrid, Electric }
}