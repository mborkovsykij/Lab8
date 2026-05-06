namespace HotelBookingSystem.Core
{
    /// <summary>
    /// Інтерфейс для пошуку.
    /// </summary>
    public interface ISearchable
    {
        bool ContainsKeyword(string keyword);
    }
}