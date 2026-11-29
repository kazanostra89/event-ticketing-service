using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

/// <summary>Интерфейс репозитория для работы с событиями</summary>
public interface IEventRepository
{
    /// <summary>Возвращает событие по его идентификатору</summary>
    /// <param name="id">Идентификатор</param>
    /// <returns>Событие или null в случаи его отсутствия</returns>
    Event? GetById(Guid id);

    /// <summary>Добавить событие</summary>
    /// <param name="eventItem">Событие</param>
    /// <returns>Результат добавления события</returns>
    bool Add(Event eventItem);

    /// <summary>Обновить событие</summary>
    /// <param name="eventItem">Событие</param>
    /// <returns>Результат обновления события</returns>
    bool Update(Event eventItem);

    /// <summary>Удалить событие</summary>
    /// <param name="id">Идентификатор</param>
    /// <returns>Результат удаления события</returns>
    bool Delete(Guid id);

    /// <summary>Возвращает все события</summary>
    /// <returns>События</returns>
    IReadOnlyCollection<Event> GetAll();

    /// <summary>Количество событий</summary>
    int Count { get; }
}