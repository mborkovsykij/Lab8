using System;

namespace HotelBookingSystem.Core
{
    /// <summary>
    /// UML: Клас Бронювання (або Пропозиція готелю).
    /// Поєднує Клієнта та Номер на певний період.
    /// </summary>
    public class Booking : Entity
    {
        public Client Client { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public BookingPeriod Period { get; set; } = null!;

        /// <summary>
        /// [1.7] Текст пропозиції готелю (наприклад, "Сніданок включено", "Вид на море").
        /// </summary>
        public string OfferDetails { get; set; } = string.Empty;

        /// <summary>
        /// [3.6] Розрахунок повної вартості проживання.
        /// </summary>
        public decimal CalculateTotalCost()
        {
            int days = Period.TotalDays;
            if (days <= 0)
            {
                days = 1;
            }
            return days * Room.PricePerDay;
        }
    }
}