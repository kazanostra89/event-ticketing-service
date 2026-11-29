using EventTicketingService.Api.DTOs;

namespace EventTicketingService.Api.Services.Interfaces;

public interface IEventService
{
    ApiResult<EventResponse[]> GetAll();

    ApiResult<EventResponse> GetById(Guid id);

    ApiResult<EventResponse> Create(EventRequest eventRequest);

    ApiResult<EventResponse> Update(Guid id, EventRequest eventRequest);

    ApiResult<EventResponse> Delete(Guid id);
}