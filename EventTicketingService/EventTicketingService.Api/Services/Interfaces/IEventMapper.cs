using EventTicketingService.Api.DTOs.Request;
using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс маппера для преобразования моделей событий</summary>
public interface IEventMapper
{
    /// <summary>
    /// Преобразует данные запроса в событие
    /// </summary>
    /// <param name="createEventRequest">Данные запроса</param>
    /// <returns>Событие</returns>
    Event ToEvent(CreateEventRequest createEventRequest);

    /// <summary>
    /// Преобразует событие в данные ответа
    /// </summary>
    /// <param name="eventItem">Событие</param>
    /// <returns>Данные ответа</returns>
    EventResponse ToEventResponse(Event eventItem);

    /// <summary>
    /// Обновляет событие данными из запроса
    /// </summary>
    /// <param name="eventItem">Событие</param>
    /// <param name="eventRequest">Данные запроса</param>
    /// <returns>Обновленная копия события</returns>
    Event ToUpdatedEvent(Event eventItem, EventRequest eventRequest);
}