using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;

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
}