using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal class EventService : IEventService
{
    private readonly IEventMapper _mapper;
    private readonly IEventRepository _repository;

    public EventService(IEventMapper mapper, IEventRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public EventResponse[] GetAll(EventFilter? eventFilter)
    {
        IEnumerable<Event> events = _repository.GetAll();

        if (!String.IsNullOrWhiteSpace(eventFilter?.Title))
            events = events.Where(item => item.Title.Contains(eventFilter.Title, StringComparison.OrdinalIgnoreCase));

        if (eventFilter?.From != null)
            events = events.Where(item => item.StartAt >= eventFilter.From);

        if (eventFilter?.To != null)
            events = events.Where(item => item.EndAt <= eventFilter.To);

        return events.Select(item => _mapper.ToEventResponse(item)).ToArray();
    }

    public EventResponse GetById(Guid id)
    {
        Event existingEvent = _repository.GetById(id)
            ?? throw new NotFoundException($"Не найдено событие по {nameof(id)}: {id}");

        return _mapper.ToEventResponse(existingEvent);
    }

    public EventResponse Create(CreateEventRequest createEventRequest)
    {
        Event createdEvent = _mapper.ToEvent(createEventRequest);

        if (!_repository.Add(createdEvent))
            throw new InvalidOperationException("Событие не было создано!");

        return _mapper.ToEventResponse(createdEvent);
    }

    public EventResponse Update(Guid id, EventRequest eventRequest)
    {
        Event existingEvent = _repository.GetById(id)
            ?? throw new NotFoundException($"Не найдено событие по {nameof(id)}: {id}");

        Event updatedEvent = _mapper.ToUpdatedEvent(existingEvent, eventRequest);

        return _repository.Update(updatedEvent)
            ? _mapper.ToEventResponse(updatedEvent)
            : throw new NotFoundException($"Не найдено событие по {nameof(id)}: {id}");
    }

    public void Delete(Guid id)
    {
        if (!_repository.Delete(id))
            throw new NotFoundException($"Не найдено событие по {nameof(id)}: {id}");
    }
}