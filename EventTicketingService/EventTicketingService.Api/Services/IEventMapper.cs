using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Services;

public interface IEventMapper
{
    Event ToEvent(EventRequest requestEvent);

    EventResponse ToResponseEvent(Event eventItem);
}