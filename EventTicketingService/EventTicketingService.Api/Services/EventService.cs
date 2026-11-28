using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal class EventService : IEventService
{
    private readonly IEventMapper _mapper;
    private readonly IEventRepository _repository;

    public EventService(IEventMapper mapper, IEventRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public DataResponse<EventResponse> GetById(Guid id)
    {
        Event? foundedEvent = _repository.GetById(id);

        if (foundedEvent is null)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = $"Не найдено событие по {nameof(Event.Id)}: {id}" };

        return new DataResponse<EventResponse>() { IsSuccess = true, Data = _mapper.ToResponseEvent(foundedEvent) };
    }

    public DataResponse<EventResponse> Create(EventRequest eventRequest)
    {
        if (eventRequest.StartAt <= DateTime.Now)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Дата начала события не может быть в прошлом!" };

        if (eventRequest.EndAt <= eventRequest.StartAt)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Дата окончания события должна быть позже даты начала!" };

        try
        {
            Event createdEvent = _mapper.ToEvent(eventRequest);

            bool result = _repository.Add(createdEvent);

            if (!result)
                return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Событие не было создано!" };

            return new DataResponse<EventResponse>() { IsSuccess = result, Data = _mapper.ToResponseEvent(createdEvent)};
        }
        catch (Exception ex)
        {
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }

    public DataResponse<EventResponse[]> GetAll()
    {
        if (_repository.Count == 0)
            return new DataResponse<EventResponse[]>() { IsSuccess = true, Data = [] };

        EventResponse[] events = _repository.GetAll()
            .Select(item => _mapper.ToResponseEvent(item))
            .ToArray();

        return new DataResponse<EventResponse[]>() { IsSuccess = true, Data = events };
    }

    public DataResponse<EventResponse> Update(Guid id, EventRequest eventRequest)
    {
        throw new NotImplementedException();

        //Event? foundedEvent = _repository.GetById(id);

        //if (foundedEvent is null)
        //    return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = $"Не найдено событие по {nameof(Event.Id)}: {id}" };

        //try
        //{
        //    _mapper.UpdateEventByEventRequest(foundedEvent, eventRequest);

        //    //bool result = _repository.Update()
        //}
        //catch (Exception ex)
        //{
        //    return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = ex.Message };
        //}

        //return new DataResponse<EventResponse>() { IsSuccess = true, Data = _mapper.ToResponseEvent(foundedEvent) };
    }

    public DataResponse<EventResponse> Delete(Guid id)
    {
        Event? foundedEvent = _repository.GetById(id);

        if (foundedEvent is null)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = $"Не найдено событие по {nameof(Event.Id)}: {id}" };

        bool result = _repository.Delete(id);

        if (!result)
            return new DataResponse<EventResponse>() { IsSuccess = false, ErrorMessage = "Событие найдено, но не было удалено!" };

        return new DataResponse<EventResponse>() { IsSuccess = true };
    }
}