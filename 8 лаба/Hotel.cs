using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem.Core
{
    /// <summary>
    /// Готель (агрегація з Room).
    /// </summary>
    public class Hotel : Entity, ISearchable
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        private List<Room> _rooms = new List<Room>();

        // Змінюємо на List<Room>, щоб працювали квадратні дужки [0]
        public List<Room> Rooms
        {
            get { return _rooms; }
        }

        public void AddRoom(Room room)
        {
            _rooms.Add(room);
        }
        public bool ContainsKeyword(string keyword) =>
            Name.Contains(keyword, StringComparison.OrdinalIgnoreCase);

        public void ShowStatus()
        {
            Console.WriteLine("Готель: " + Name);
            foreach (var r in _rooms)
            {
                string status = r.IsOccupied ? "Зайнято" : "Вільно";
                Console.WriteLine($"  Номер {r.Number} | Ціна: {r.PricePerDay} грн/доба | Статус: {status}");
            }
        }
        /// <summary>
        /// [1.5] Встановлення базової пропозиції готелю.
        /// </summary>
        public void SetBaseOffer(string text)
        {
            this.Description = text;
        }

        /// <summary>
        /// [1.6] Повне скасування/очищення пропозиції.
        /// </summary>
        public void ClearOffer()
        {
            this.Description = string.Empty;
        }

        /// <summary>
        /// [1.7] Редагування/Оновлення існуючої пропозиції.
        /// </summary>
        public void UpdateOffer(string newDetails)
        {
            this.Description = newDetails;
        }
    }
}