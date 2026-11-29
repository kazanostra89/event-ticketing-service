using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Repositories;

internal class EventRepository : IEventRepository
{
    private readonly Lock _lock = new Lock();
    private readonly List<Event> _events = [];

    public Event? GetById(Guid id)
    {
        lock (_lock)
            return _events.FirstOrDefault(item => item.Id == id);
    }

    public IReadOnlyCollection<Event> GetAll()
    {
        lock (_lock)
            return [.._events];
    }

    public bool Add(Event eventItem)
    {
        bool result = false;

        lock (_lock)
        {
            Event? existingEvent = _events.Find(item => item.Id == eventItem.Id);

            if (existingEvent is null)
            {
                _events.Add(eventItem);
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
            int index = _events.FindIndex(item => item.Id == eventItem.Id);

            if (index != -1)
            {
                if (!ReferenceEquals(_events[index], eventItem))
                    _events[index] = eventItem;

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
            int index = _events.FindIndex(item => item.Id == id);

            if (index != -1)
            {
                _events.RemoveAt(index);
                result = true;
            }
        }

        return result;
    }
}