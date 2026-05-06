namespace HotelBookingSystem.Core
{
    /// <summary>
    /// Номер готелю.
    /// </summary>
    public class Room : Entity
    {
        public string Number { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsOccupied { get; set; }
    }
}