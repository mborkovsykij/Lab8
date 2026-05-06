using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem.Core
{
    public class HotelSystemManager
    {
        public List<Hotel> Hotels { get; set; } = new List<Hotel>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Booking> Bookings { get; set; } = new List<Booking>();

        public void AddHotel(Hotel h) { Hotels.Add(h); }
        public void RemoveHotel(int id) { Hotels.RemoveAll(x => x.Id == id); }
        public void AddClient(Client c) { Clients.Add(c); }
        public void RemoveClient(int id) { Clients.RemoveAll(x => x.Id == id); }

        public void ShowAllHotels() { foreach (var h in Hotels) h.ShowStatus(); }
        public void ShowAllClients() { foreach (var c in Clients) Console.WriteLine("ID: " + c.Id + " | " + c.LastName); }

        /// <summary>
        /// [3.1] Створення пропозиції/бронювання.
        /// </summary>
        public Booking CreateBooking(Client client, Room room, DateTime start, DateTime end, string offer)
        {
            Booking b = new Booking
            {
                Id = Bookings.Count + 1,
                Client = client,
                Room = room,
                Period = new BookingPeriod(start, end),
                OfferDetails = offer
            };
            room.IsOccupied = true;
            Bookings.Add(b);
            return b;
        }

        /// <summary>
        /// [1.8] Загальний звіт по пропозиціях готелів для клієнтів.
        /// </summary>

        public void ShowGlobalOffersReport()
        {
            Console.WriteLine("\n--- [1.8] ГЛОБАЛЬНИЙ ЗВІТ ПО ПРОПОЗИЦІЯХ ГОТЕЛІВ ---");
            foreach (var hotel in Hotels)
            {
                string offer = string.IsNullOrEmpty(hotel.Description) ? "Пропозиція відсутня" : hotel.Description;
                Console.WriteLine($"Готель: {hotel.Name} | Поточний оффер: {offer}");
            }
        }
        /// <summary>
        /// [2.6] Сортування клієнтів за ім'ям (A-Z).
        /// </summary>
        public IEnumerable<Client> GetClientsSortedByName()
        {
            return Clients.OrderBy(c => c.FirstName);
        }

     
        public void CancelBooking(Booking b) { b.Room.IsOccupied = false; Bookings.Remove(b); }
        public IEnumerable<Room> GetRoomsByStatus(Hotel h, bool occ) { return h.Rooms.Where(r => r.IsOccupied == occ); }
        public IEnumerable<Client> GetClientsWithBookings() { return Bookings.Select(b => b.Client).Distinct(); }
        public IEnumerable<Client> GetSortedClients() { return Clients.OrderBy(c => c.LastName); }
    }
}