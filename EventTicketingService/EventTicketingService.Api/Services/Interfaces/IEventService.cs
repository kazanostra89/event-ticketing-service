using EventTicketingService.Api.DTOs;

namespace EventTicketingService.Api.Services.Interfaces;

/// <summary>Интерфейс сервиса для управления событиями</summary>
public interface IEventService
{
    /// <summary>
    /// Возвращает события
    /// </summary>
    /// <returns>Результат со списком событий</returns>
    ApiResult<EventResponse[]> GetAll();

    /// <summary>
    /// Возвращает событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Результат с данными найденного события</returns>
    ApiResult<EventResponse> GetById(Guid id);

    /// <summary>
    /// Создаёт новое событие
    /// </summary>
    /// <param name="eventRequest">Данные запроса для создания события</param>
    /// <returns>Результат с данными созданного события</returns>
    ApiResult<EventResponse> Create(EventRequest eventRequest);

    /// <summary>
    /// Обновляет данные события по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <param name="eventRequest">Данные запроса для обновления события</param>
    /// <returns>Результат с обновлёнными данными события</returns>
    ApiResult<EventResponse> Update(Guid id, EventRequest eventRequest);

    /// <summary>
    /// Удаляет событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Результат удаления события</returns>
    ApiResult<EventResponse> Delete(Guid id);
}