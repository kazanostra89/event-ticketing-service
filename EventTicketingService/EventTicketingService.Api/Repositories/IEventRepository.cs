using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

public interface IEventRepository
{
    /// <summary>Возвращает мероприятие по его идентификатору</summary>
    /// <param name="id">Идентификатор</param>
    /// <returns>Мероприятие или null в случаи его отсутствия</returns>
    Event? GetById(Guid id);

    /// <summary>Добавить мероприятие</summary>
    /// <param name="eventItem">Мероприятие</param>
    /// <returns>Результат добавления мероприятия</returns>
    bool Add(Event eventItem);

    /// <summary>Обновить мероприятие</summary>
    /// <param name="eventItem">Мероприятие</param>
    void Update(Event eventItem);

    /// <summary>Удалить мероприятие</summary>
    /// <param name="eventItem">Мероприятие</param>
    void Delete(Event eventItem);

    /// <summary>Возвращает все мероприятия</summary>
    /// <returns>Мероприятия</returns>
    IReadOnlyCollection<Event> GetAll();
}