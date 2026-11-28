using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal class EventMapper : IEventMapper
{
    public Event ToEvent(EventRequest requestEvent)
        => new Event(requestEvent.Title, requestEvent.StartAt, requestEvent.EndAt, requestEvent.Description);

    public EventResponse ToResponseEvent(Event eventItem)
        => new EventResponse()
        {
            Id = eventItem.Id,
            Title = eventItem.Title,
            StartAt = eventItem.StartAt,
            EndAt = eventItem.EndAt,
            Description = eventItem.Description
        };

    public void UpdateEventByEventRequest(Event eventItem, EventRequest eventRequest)
    {
        eventItem.Title = eventRequest.Title;
        eventItem.Description = eventRequest.Description;
        eventItem.StartAt = eventRequest.StartAt;
        eventItem.EndAt = eventRequest.EndAt;
    }
}