using System;

namespace WeAreCars.Models
{
    public class Booking
    {
        public string BookingID { get; }
        public Customer Customer { get; }
        public Car Car { get; }
        public DateTime StartDate { get; }
        public int Duration { get; } // in days
        public bool UnlimitedMileage { get; }
        public bool BreakdownCover { get; }

        public Booking(string bookingID, Customer customer, Car car, DateTime startDate,
                      int duration, bool unlimitedMileage, bool breakdownCover)
        {
            BookingID = bookingID;
            Customer = customer;
            Car = car;
            StartDate = startDate;
            Duration = duration;
            UnlimitedMileage = unlimitedMileage;
            BreakdownCover = breakdownCover;
        }

        public decimal CalculateTotal()
        {
            decimal basePrice = 25m * Duration;
            decimal carTypePrice = Car.GetCarTypePrice();
            decimal fuelTypePrice = Car.GetFuelTypePrice();
            decimal unlimitedMileagePrice = UnlimitedMileage ? 10m * Duration : 0m;
            decimal breakdownCoverPrice = BreakdownCover ? 2m * Duration : 0m;

            return basePrice + carTypePrice + fuelTypePrice + unlimitedMileagePrice + breakdownCoverPrice;
        }
    }
}