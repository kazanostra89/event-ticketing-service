using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

internal class EventRepository : IEventRepository
{
    private static readonly Lazy<List<Event>> _events = new(() => []);

    public Event? GetById(Guid id)
        => _events.Value.FirstOrDefault(item => item.Id == id);

    public IReadOnlyCollection<Event> GetAll()
        => [.. _events.Value];

    public void Add(Event eventItem)
        => _events.Value.Add(eventItem);

    public void Update(Event eventItem)
    {
        int index = _events.Value.FindIndex(item => item.Id == eventItem.Id);

        if (index != -1)
            _events.Value[index] = eventItem;
    }

    public void Delete(Event eventItem)
        => _events.Value.Remove(eventItem);
}