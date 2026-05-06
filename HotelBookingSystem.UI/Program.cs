using System;
using System.Linq;
using HotelBookingSystem.Core;

namespace HotelBookingSystem.UI
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var manager = new HotelSystemManager();

            // ======================================================
            // РОЗДІЛ 1. ГОТЕЛІ ТА ПРОПОЗИЦІЇ (1.1 - 1.8)
            // ======================================================
            Console.WriteLine("=== РОЗДІЛ 1. ГОТЕЛІ ТА ФОРМУВАННЯ ПРОПОЗИЦІЙ ===");

            // 1.1 Додавання готелів
            Console.WriteLine("\n[1.1] РЕЄСТРАЦІЯ: Додавання готелів у систему...");
            Hotel h1 = new Hotel { Id = 1, Name = "Дніпро-Люкс" };
            h1.AddRoom(new Room { Id = 101, Number = "101", PricePerDay = 1000 });
            Hotel h2 = new Hotel { Id = 2, Name = "Лебідь" };
            h2.AddRoom(new Room { Id = 201, Number = "201", PricePerDay = 3000 });
            manager.AddHotel(h1);
            manager.AddHotel(h2);
            Console.WriteLine("Готель додано. Загальна кількість: " + manager.Hotels.Count);

            // 1.4 Перегляд усіх
            Console.WriteLine("\n[1.4] ПЕРЕГЛЯД: Список усіх готелів:");
            manager.ShowAllHotels();

            // 1.3 Конкретний статус
            Console.WriteLine("\n[1.3] СТАТУС: Перевірка номерів готелю 'Дніпро-Люкс':");
            h1.ShowStatus();

            // 1.5 СТВОРЕННЯ ПРОПОЗИЦІЇ (База для 1.6-1.8)
            Console.WriteLine("\n[1.5] ІНІЦІАЛІЗАЦІЯ: Готель створює базову пропозицію проживання...");
            h1.Description = "Пропозиція: Стандартний номер, без додаткових послуг.";
            Console.WriteLine("Початковий опис пропозиції: " + h1.Description);

            // 1.6 ВІДМІНА ПРОПОЗИЦІЇ (Демонстрація очищення опису перед зміною)
            Console.WriteLine("\n[1.6] ОЧИЩЕННЯ: Готель скасовує стару пропозицію...");
            h1.Description = "";
            Console.WriteLine("Поточний стан опису: " + (string.IsNullOrEmpty(h1.Description) ? "Порожньо (скасовано)" : h1.Description));

            // 1.7 РЕДАГУВАННЯ / ОНОВЛЕННЯ ПРОПОЗИЦІЇ
            Console.WriteLine("\n[1.7] МОДИФІКАЦІЯ: Готель формує НОВУ покращену пропозицію...");
            h1.Description = "АКЦІЯ: Номер + Сніданок у подарунок + Ранній заїзд.";
            Console.WriteLine("Новий текст пропозиції: " + h1.Description);

            // 1.8 ЗАГАЛЬНИЙ ЗВІТ
            Console.WriteLine("\n[1.8] ЗВІТНІСТЬ: Вивід поточної пропозиції готелю для демонстрації:");
            Console.WriteLine($"Готель: {h1.Name} | Актуальна пропозиція: {h1.Description}");

            // 1.2 Видалення
            Console.WriteLine("\n[1.2] ВИДАЛЕННЯ:  вилучення готелю ...");
            manager.RemoveHotel(2); // Видаляємо неіснуючий для тесту
            Console.WriteLine("Готелів у базі: " + manager.Hotels.Count);
            manager.ShowAllHotels();


            // ======================================================
            // РОЗДІЛ 2. КЛІЄНТИ (2.1 - 2.7)
            // ======================================================
            Console.WriteLine("\n=== РОЗДІЛ 2. УПРАВЛІННЯ КЛІЄНТАМИ ===");

            // 2.1 Додавання
            manager.AddClient(new Client { Id = 1, FirstName = "Іван", LastName = "Бойко" });
            manager.AddClient(new Client { Id = 2, FirstName = "Анна", LastName = "Коваль" });
            manager.AddClient(new Client { Id = 3, FirstName = "Олег", LastName = "Шевченко" });
            Console.WriteLine("[2.1] Зареєстровано 3 клієнти.");

            // 2.5 Перегляд
            Console.WriteLine("\n[2.5] Список клієнтів:");
            manager.ShowAllClients();

            // 2.4 Конкретний
            var targetCl = manager.Clients.First();
            Console.WriteLine($"\n[2.4] Конкретний клієнт: {targetCl.FirstName} {targetCl.LastName}");

            // 2.3 Редагування
            Console.WriteLine("\n[2.3] Зміна імені клієнта...");
            targetCl.FirstName = "Іван Михайлович";
            Console.WriteLine("Нове ім'я: " + targetCl.FirstName);

            // 2.6 Сортування Ім'я
            Console.WriteLine("\n[2.6] Сортування за ІМ'ЯМ:");
            foreach (var sc in manager.GetClientsSortedByName()) Console.WriteLine(" - " + sc.FirstName);

            // 2.7 Сортування Прізвище
            Console.WriteLine("\n[2.7] Сортування за ПРІЗВИЩЕМ:");
            foreach (var sc in manager.GetSortedClients()) Console.WriteLine(" - " + sc.LastName);

            // 2.2 Видалення
            Console.WriteLine("\n[2.2] Видалення клієнта ID: 3...");
            manager.RemoveClient(3);
            Console.WriteLine("Залишилось клієнтів: " + manager.Clients.Count);


            // ======================================================
            // РОЗДІЛ 3. ЗАМОВЛЕННЯ ТА ФІНАНСИ (3.1 - 3.7)
            // ======================================================
            Console.WriteLine("\n=== РОЗДІЛ 3. БРОНЮВАННЯ ТА ФІНАНСИ ===");

            // 3.1 Бронювання Бойком
            Console.WriteLine("\n[3.1] БРОНЮВАННЯ: Іван Бойко приймає пропозицію готелю...");
            var b = manager.CreateBooking(manager.Clients[0], h1.Rooms[0], DateTime.Today, DateTime.Today.AddDays(4), h1.Description);
            Console.WriteLine("Статус номера 101: " + (h1.Rooms[0].IsOccupied ? "ЗАЙНЯТО" : "ВІЛЬНО"));

            // 3.3 Деталізація
            Console.WriteLine("\n[3.3] ДЕТАЛІЗАЦІЯ БРОНЮВАННЯ:");
            Console.WriteLine($"- Клієнт: {b.Client.LastName}\n- Номер: {b.Room.Number}\n- Ціна/день: {b.Room.PricePerDay}\n- Днів: {b.Period.TotalDays}");

            // 3.6 Фінанси
            Console.WriteLine("\n[3.6] ВАРТІСТЬ: Розрахунок послуг за обраною пропозицією:");
            Console.WriteLine($"Разом до сплати: {b.CalculateTotalCost()} грн.");

            // 3.4 Зайняті
            Console.WriteLine("\n[3.4] ЗАЙНЯТІ НОМЕРИ:");
            foreach (var r in manager.GetRoomsByStatus(h1, true)) Console.WriteLine(" - " + r.Number);

            // 3.5 Вільні
            Console.WriteLine("\n[3.5] ВІЛЬНІ НОМЕРИ:");
            foreach (var r in manager.GetRoomsByStatus(h1, false)) Console.WriteLine(" - " + r.Number);

            // 3.7 Клієнти з бронями
            Console.WriteLine("\n[3.7] КЛІЄНТИ З АКТИВНИМИ БРОНЯМИ:");
            foreach (var cl in manager.GetClientsWithBookings()) Console.WriteLine(" - " + cl.LastName);

            // 3.2 Відміна
            Console.WriteLine("\n[3.2] СКАСУВАННЯ: Відміна бронювання клієнтом...");
            manager.CancelBooking(b);
            Console.WriteLine("Статус номера після відміни: " + (h1.Rooms[0].IsOccupied ? "ЗАЙНЯТО" : "ВІЛЬНО"));


            // ======================================================
            // РОЗДІЛ 4. ПОШУК (4.1 - 4.2)
            // ======================================================
            Console.WriteLine("\n=== РОЗДІЛ 4. ПОЛІМОРФНИЙ ПОШУК ===");

            // 4.1 Пошук готелю
            Console.WriteLine("\n[4.1] ПОШУК: Готелі за словом 'Дніпро':");
            foreach (var fH in manager.Hotels)
                if (fH.ContainsKeyword("Дніпро")) Console.WriteLine("Знайдено: " + fH.Name);

            // 4.2 Пошук клієнта
            Console.WriteLine("\n[4.2] ПОШУК: Клієнти за словом 'Коваль':");
            foreach (var fC in manager.Clients)
                if (fC.ContainsKeyword("Коваль")) Console.WriteLine("Знайдено: " + fC.LastName);

            Console.WriteLine("\n=== ДЕМОНСТРАЦІЮ ВСІХ 24 ПУНКТІВ УСПІШНО ЗАВЕРШЕНО ===");
            Console.ReadKey();
        }
    }
}