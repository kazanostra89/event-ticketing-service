using EventTicketingService.Api.DTOs;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс сервиса для управления событиями</summary>
public interface IEventService
{
    /// <summary>
    /// Возвращает события
    /// </summary>
    /// <returns>События</returns>
    EventResponse[] GetAll();

    /// <summary>
    /// Возвращает событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Событие или null при его отсутствии</returns>
    EventResponse? GetById(Guid id);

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
    /// <returns>Обновленное событие или null при его отсутствии</returns>
    EventResponse? Update(Guid id, EventRequest eventRequest);

    /// <summary>
    /// Удаляет событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Успешность удаления события</returns>
    bool Delete(Guid id);
}