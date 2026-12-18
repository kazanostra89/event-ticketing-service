using EventTicketingService.Api.DTOs.Request;
using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal sealed class EventMapper : IEventMapper
{
    public Event ToEvent(CreateEventRequest createEventRequest)
        => new Event(createEventRequest.Title!, createEventRequest.StartAt!.Value, createEventRequest.EndAt!.Value, createEventRequest.Description);

    public EventResponse ToEventResponse(Event eventItem)
        => new EventResponse(eventItem.Id, eventItem.Title, eventItem.Description, eventItem.StartAt, eventItem.EndAt);

    public Event ToUpdatedEvent(Event existingEvent, EventRequest eventRequest)
        => existingEvent.WithUpdatedData(eventRequest.Title!, eventRequest.StartAt!.Value, eventRequest.EndAt!.Value, eventRequest.Description);
}