using System;
using System.Collections.Generic;
using System.Linq;

namespace WeAreCars.Models
{
    public sealed class RentalSystem
    {
        private static readonly Lazy<RentalSystem> _instance =
            new Lazy<RentalSystem>(() => new RentalSystem());
        private readonly List<Booking> _bookings;
        private readonly List<Car> _availableCars;
        private readonly object _lockObj = new object();

        // Singleton pattern with thread-safe Lazy initialization
        public static RentalSystem Instance => _instance.Value;

        private RentalSystem()
        {
            _bookings = new List<Booking>();
            _availableCars = InitializeAvailableCars();
        }

        private List<Car> InitializeAvailableCars()
        {
            return new List<Car>
            {
                new Car("VW Golf", CarType.Hatchback, FuelType.Petrol),
                new Car("Ford Focus", CarType.Hatchback, FuelType.Diesel),
                new Car("Toyota Prius", CarType.Hatchback, FuelType.Hybrid),
                new Car("BMW 3 Series", CarType.Saloon, FuelType.Petrol),
                new Car("Mercedes E-Class", CarType.Saloon, FuelType.Diesel),
                new Car("Tesla Model 3", CarType.Saloon, FuelType.Electric),
                new Car("Range Rover", CarType.SUV, FuelType.Diesel),
                new Car("Toyota RAV4", CarType.SUV, FuelType.Hybrid),
                new Car("Audi Q7", CarType.SUV, FuelType.Petrol),
                new Car("Ford Transit", CarType.Van, FuelType.Diesel),
                new Car("Mercedes Sprinter", CarType.Van, FuelType.Diesel)
            };
        }

        public IReadOnlyList<Car> GetAvailableCars()
        {
            lock (_lockObj)
            {
                return _availableCars.AsReadOnly();
            }
        }

        public IReadOnlyList<Booking> GetAllBookings()
        {
            lock (_lockObj)
            {
                return _bookings.AsReadOnly();
            }
        }

        public bool CreateBooking(Booking booking)
        {
            if (booking?.Customer == null || booking?.Car == null)
                return false;

            lock (_lockObj)
            {
                // Check if car is still available
                if (!_availableCars.Contains(booking.Car))
                    return false;

                _bookings.Add(booking);
                _availableCars.Remove(booking.Car);
                return true;
            }
        }

        public IEnumerable<Car> SearchAvailableCars(Func<Car, bool> predicate)
        {
            lock (_lockObj)
            {
                return _availableCars.Where(predicate).ToList();
            }
        }

        public decimal CalculateRentalPrice(Car car, int days)
        {
            if (days <= 0) throw new ArgumentException("Days must be positive", nameof(days));

            return days * (car.GetCarTypePrice() + car.GetFuelTypePrice());
        }
    }
}