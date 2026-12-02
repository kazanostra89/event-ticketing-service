using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal class EventMapper : IEventMapper
{
    public Event ToEvent(EventRequest eventRequest)
        => new Event(eventRequest.Title!, eventRequest.StartAt!.Value, eventRequest.EndAt!.Value, eventRequest.Description);

    public EventResponse ToEventResponse(Event eventItem)
        => new EventResponse(eventItem.Id, eventItem.Title, eventItem.Description, eventItem.StartAt, eventItem.EndAt);

    public Event ToUpdatedEvent(Event existingEvent, EventRequest eventRequest)
        => existingEvent.WithUpdatedData(eventRequest.Title!, eventRequest.StartAt!.Value, eventRequest.EndAt!.Value, eventRequest.Description);
}