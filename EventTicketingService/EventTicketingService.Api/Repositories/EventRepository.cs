using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

internal class EventRepository : IEventRepository
{
    private static readonly Lock _lock = new Lock();
    private static readonly Lazy<List<Event>> _events = new Lazy<List<Event>>(() => []);

    public Event? GetById(Guid id)
    {
        lock (_lock)
            return _events.Value.FirstOrDefault(item => item.Id == id);
    }

    public IReadOnlyCollection<Event> GetAll()
    {
        lock (_lock)
            return [.._events.Value];
    }

    public bool Add(Event eventItem)
    {
        bool result = false;

        lock (_lock)
        {
            Event? existingEvent = _events.Value.Find(item => item.Id == eventItem.Id);

            if (existingEvent is null)
            {
                _events.Value.Add(eventItem);
                result = true;
            }
        }

        return result;
    }

    public bool Update(Event eventItem)
    {
        bool result = false;

        lock (_lock)
        {
            int index = _events.Value.FindIndex(item => item.Id == eventItem.Id);

            if (index != -1)
            {
                if (!ReferenceEquals(_events.Value[index], eventItem))
                    _events.Value[index] = eventItem;

                result = true;
            }
        }

        return result;
    }

    public bool Delete(Guid id)
    {
        bool result = false;

        lock (_lock)
        {
            int index = _events.Value.FindIndex(item => item.Id == id);

            if (index != -1)
            {
                _events.Value.RemoveAt(index);
                result = true;
            }
        }

        return result;
    }

    public int Count
    {
        get
        {
            lock (_lock)
                return _events.Value.Count;
        }
    }
}