using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс маппера для преобразования моделей бронирования</summary>
public interface IBookingMapper
{
    /// <summary>
    /// Преобразует бронь в данные ответа
    /// </summary>
    /// <param name="booking">Бронь</param>
    /// <returns>Данные ответа</returns>
    BookingResponse ToBookingResponse(Booking booking);
}