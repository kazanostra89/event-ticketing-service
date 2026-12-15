using EventTicketingService.Api.DTOs.Request;
using EventTicketingService.Api.DTOs.Response;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс сервиса для управления событиями</summary>
public interface IEventService
{
    /// <summary>
    /// Возвращает результат пагинации событий
    /// </summary>
    /// <param name="eventFilter">Фильтр событий</param>
    /// <param name="paginationFilter">Пагинация</param>
    /// <returns>Результат пагинации</returns>
    PaginatedResult GetAll(EventFilter? eventFilter, PaginationFilter paginationFilter);

    /// <summary>
    /// Возвращает событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Событие</returns>
    EventResponse GetById(Guid id);

    /// <summary>
    /// Создаёт новое событие
    /// </summary>
    /// <param name="createEventRequest">Данные запроса для создания события</param>
    /// <returns>Созданное событие</returns>
    EventResponse Create(CreateEventRequest createEventRequest);

    /// <summary>
    /// Обновляет данные события по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <param name="eventRequest">Данные запроса для обновления события</param>
    /// <returns>Обновленное событие</returns>
    EventResponse Update(Guid id, EventRequest eventRequest);

    /// <summary>
    /// Удаляет событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    void Delete(Guid id);
}