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

    /// <summary>Обновить бронь</summary>
    /// <param name="booking">Бронь</param>
    /// <returns>Результат обновления брони</returns>
    bool Update(Booking booking);

    /// <summary>
    /// Возвращает бронь, ожидающую обработки
    /// </summary>
    /// <param name="booking">Найденная бронь в статусе BookingStatus.Pending или null, если таких броней нет</param>
    /// <returns>True, если бронь найдена, в противном случае - false</returns>
    bool TryGetPending(out Booking? booking);
}