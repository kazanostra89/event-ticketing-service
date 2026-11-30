using EventTicketingService.Api.DTOs;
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

    public EventResponse[] GetAll()
        => _repository.GetAll().Select(item => _mapper.ToEventResponse(item)).ToArray();

    public EventResponse? GetById(Guid id)
    {
        Event? existingEvent = _repository.GetById(id);

        if (existingEvent is null)
            return null;

        return _mapper.ToEventResponse(existingEvent);
    }

    public EventResponse Create(EventRequest eventRequest)
    {
        Event createdEvent = _mapper.ToEvent(eventRequest);

        if (!_repository.Add(createdEvent))
            throw new InvalidOperationException("Событие не было создано!");

        return _mapper.ToEventResponse(createdEvent);
    }

    public EventResponse? Update(Guid id, EventRequest eventRequest)
    {
        Event? existingEvent = _repository.GetById(id);

        if (existingEvent is null)
            return null;

        Event updatedEvent = _mapper.ToUpdatedEvent(existingEvent, eventRequest);

        if (!_repository.Update(updatedEvent))
            throw new InvalidOperationException("Событие не было обновлено!");

        return _mapper.ToEventResponse(updatedEvent);
    }

    public bool Delete(Guid id)
        => _repository.Delete(id);
}