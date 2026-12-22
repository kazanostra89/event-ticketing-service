using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories.Interfaces;

/// <summary>Интерфейс репозитория для работы с бронированием</summary>
public interface IBookingRepository
{
    /// <summary>Возвращает бронь по его идентификатору</summary>
    /// <param name="id">Идентификатор</param>
    /// <returns>Бронь или null в случаи ее отсутствия</returns>
    Booking? GetById(Guid id);

    /// <summary>Добавить бронь</summary>
    /// <param name="booking">Бронь</param>
    /// <returns>Результат добавления брони</returns>
    bool Add(Booking booking);
}