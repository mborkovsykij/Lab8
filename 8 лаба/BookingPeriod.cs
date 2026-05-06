using System;

namespace HotelBookingSystem.Core
{
    /// <summary>
    /// Період бронювання (композиція).
    /// </summary>
    public class BookingPeriod
    {
        public DateTime Start { get; }
        public DateTime End { get; }

        public BookingPeriod(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }

        public int TotalDays => (End - Start).Days;
    }
}