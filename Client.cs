using System;

namespace HotelBookingSystem.Core
{
    /// <summary>
    /// Клієнт готелю.
    /// </summary>
    public class Client : Entity, ISearchable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public bool ContainsKeyword(string keyword) =>
            LastName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            FirstName.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }
}