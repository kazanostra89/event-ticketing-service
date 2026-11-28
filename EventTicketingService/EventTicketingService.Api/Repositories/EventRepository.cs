using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

internal class EventRepository : IEventRepository
{
    private static readonly Lock _lock = new Lock();
    private static readonly Lazy<List<Event>> _events = new Lazy<List<Event>>(() => new List<Event>());

    public Event? GetById(Guid id)
        => _events.Value.FirstOrDefault(item => item.Id == id);

    public IReadOnlyCollection<Event> GetAll()
        => [.. _events.Value];

    public bool Add(Event eventItem)
    {
        bool result = false;

        lock (_lock)
        {
            Event? foundedEvent = _events.Value.Find(item => item.Id == eventItem.Id);

            if (foundedEvent is null)
            {
                _events.Value.Add(eventItem);
                result = true;
            }
        }

        return result;
    }

    public void Update(Event eventItem)
    {
        int index = _events.Value.FindIndex(item => item.Id == eventItem.Id);

        if (index != -1)
            _events.Value[index] = eventItem;
    }

    public void Delete(Event eventItem)
        => _events.Value.Remove(eventItem);
}