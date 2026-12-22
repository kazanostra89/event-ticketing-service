using EventTicketingService.Api.DTOs.Response;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс сервиса для управления бронированием</summary>
public interface IBookingService
{
    /// <summary>
    /// Получение брони по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор брони</param>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Бронь</returns>
    Task<BookingResponse> GetBookingByIdAsync(Guid id, CancellationToken token);

    /// <summary>
    /// Создание брони для указанного события
    /// </summary>
    /// <param name="eventId">Идентификатор события</param>
    /// <param name="token">Токен отмены операции</param>
    /// <returns>Бронь</returns>
    Task<BookingResponse> CreateBookingAsync(Guid eventId, CancellationToken token);
}