using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal class EventMapper : IEventMapper
{
    public Event ToEvent(EventRequest requestEvent)
        => new Event(requestEvent.Title, requestEvent.StartAt, requestEvent.EndAt, requestEvent.Description);

    public EventResponse ToEventResponse(Event eventItem)
        => new EventResponse(eventItem.Id, eventItem.Title, eventItem.Description, eventItem.StartAt, eventItem.EndAt);

    public Event ToUpdatedEvent(Event existingEvent, EventRequest eventRequest)
        => existingEvent.WithUpdatedData(eventRequest.Title, eventRequest.StartAt, eventRequest.EndAt, eventRequest.Description);
}