using EventTicketingService.Api.DTOs;

namespace EventTicketingService.Api.Services.Interfaces;

public interface IEventService
{
    DataResponse<EventResponse> Create(EventRequest eventRequest);
    DataResponse<EventResponse> Delete(Guid id);
    DataResponse<EventResponse[]> GetAll();
    DataResponse<EventResponse> GetById(Guid id);
    DataResponse<EventResponse> Update(Guid id, EventRequest eventRequest);
}