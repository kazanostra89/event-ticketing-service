using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories;

namespace EventTicketingService.Api.Services;

internal class EventService : IEventService
{
    private readonly IEventRepository _repository;
    private readonly IEventMapper _mapper;

    public EventService(IEventRepository repository, IEventMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public DataResponse<EventResponse> CreateEvent(EventRequest eventRequest)
    {
        if (eventRequest.StartAt <= DateTime.Now)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Дата начала мероприятия не может быть в прошлом!" };

        if (eventRequest.EndAt <= eventRequest.StartAt)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Дата окончания мероприятия должна быть позже даты начала!" };

        try
        {
            Event createdEvent = _mapper.ToEvent(eventRequest);

            bool result = _repository.Add(createdEvent);

            return new DataResponse<EventResponse>()
            {
                IsSuccess = result,
                Date = result ? _mapper.ToResponseEvent(createdEvent) : null,
                ErrorMessage = result ? null : "Мероприятие не было добавлено!"
            };
        }
        catch (Exception ex)
        {
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }
}