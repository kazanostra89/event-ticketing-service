using EventTicketingService.Api.DTOs;

namespace EventTicketingService.Api.Services;

public interface IEventService
{
    DataResponse<EventResponse> CreateEvent(EventRequest eventRequest);
}