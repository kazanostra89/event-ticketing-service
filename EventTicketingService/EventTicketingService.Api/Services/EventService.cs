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

    private static ApiResult<T> GetInnerError<T>() where T : class
        => new ApiResult<T>() { IsSuccess = false, Message = "Внутренняя ошибка сервера", ErrorType = ErrorType.InnerError };

    private bool TryGetEventOrResult<T>(Guid id, out Event? existingEvent, out ApiResult<T>? errorResult) where T : class
    {
        existingEvent = _repository.GetById(id);

        errorResult = existingEvent is not null
            ? null
            : new ApiResult<T>()
            {
                IsSuccess = false,
                ErrorType = ErrorType.NotFound,
                Message = $"Не найдено событие по {nameof(id)}: {id}"
            };

        return existingEvent is not null;
    }

    public ApiResult<EventResponse[]> GetAll()
    {
        try
        {
            EventResponse[] events = _repository.GetAll().Select(item => _mapper.ToEventResponse(item)).ToArray();

            return new ApiResult<EventResponse[]>()
            {
                IsSuccess = true,
                Data = events,
                Message = events.Length == 0 ? "События отсутствуют!" : $"Всего событий: {events.Length}"
            };
        }
        catch (Exception)
        {
            return GetInnerError<EventResponse[]>();
        }
    }

    public ApiResult<EventResponse> GetById(Guid id)
    {
        try
        {
            if (!TryGetEventOrResult(id, out var existingEvent, out ApiResult<EventResponse>? errorResult))
                return errorResult!;

            EventResponse eventResponse = _mapper.ToEventResponse(existingEvent!);

            return new ApiResult<EventResponse>()
            {
                IsSuccess = true,
                Data = eventResponse,
                Message = $"Событие найдено по {nameof(id)}: {id}"
            };
        }
        catch (Exception)
        {
            return GetInnerError<EventResponse>();
        }
    }

    public ApiResult<EventResponse> Create(EventRequest eventRequest)
    {
        try
        {
            Event createdEvent = _mapper.ToEvent(eventRequest);

            if (!_repository.Add(createdEvent))
            {
                return new ApiResult<EventResponse>()
                {
                    IsSuccess = false,
                    ErrorType = ErrorType.InnerError,
                    Message = "Событие не было создано!"
                };
            }

            EventResponse eventResponse = _mapper.ToEventResponse(createdEvent);

            return new ApiResult<EventResponse>()
            {
                IsSuccess = true,
                Data = eventResponse,
                Message = $"Событие успешно создано {nameof(EventResponse.Id).ToLower()}: {eventResponse.Id}"
            };
        }
        catch (Exception)
        {
            return GetInnerError<EventResponse>();
        }
    }

    public ApiResult<EventResponse> Update(Guid id, EventRequest eventRequest)
    {
        try
        {
            if (!TryGetEventOrResult(id, out var existingEvent, out ApiResult<EventResponse>? errorResult))
                return errorResult!;

            _mapper.UpdateFromRequest(existingEvent!, eventRequest);

            if (!_repository.Update(existingEvent!))
            {
                return new ApiResult<EventResponse>()
                {
                    IsSuccess = false,
                    ErrorType = ErrorType.InnerError,
                    Message = "Событие не было обновлено!"
                };
            }

            EventResponse eventResponse = _mapper.ToEventResponse(existingEvent!);

            return new ApiResult<EventResponse>()
            {
                IsSuccess = true,
                Data = eventResponse,
                Message = $"Событие успешно обновлено {nameof(EventResponse.Id).ToLower()}: {eventResponse.Id}"
            };
        }
        catch (Exception)
        {
            return GetInnerError<EventResponse>();
        }
    }

    public ApiResult<EventResponse> Delete(Guid id)
    {
        try
        {
            if (!TryGetEventOrResult(id, out var existingEvent, out ApiResult<EventResponse>? errorResult))
                return errorResult!;

            if (!_repository.Delete(id))
            {
                return new ApiResult<EventResponse>()
                {
                    IsSuccess = false,
                    ErrorType = ErrorType.InnerError,
                    Message = "Событие не было удалено!"
                };
            }

            return new ApiResult<EventResponse>() { IsSuccess = true, Message = $"Событие успешно удалено {nameof(id)}: {id}" };
        }
        catch (Exception)
        {
            return GetInnerError<EventResponse>();
        }
    }
}