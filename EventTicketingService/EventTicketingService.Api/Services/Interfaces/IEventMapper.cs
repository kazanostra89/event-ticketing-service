using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Services.Interfaces;

public interface IEventMapper
{
    Event ToEvent(EventRequest eventRequest);

    EventResponse ToEventResponse(Event eventItem);

    void UpdateFromRequest(Event eventItem, EventRequest eventRequest);
}