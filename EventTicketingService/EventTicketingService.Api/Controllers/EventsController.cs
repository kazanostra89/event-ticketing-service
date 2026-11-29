using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
        => _eventService = eventService;

    [HttpGet]
    public ActionResult<ApiResult<EventResponse[]>> GetAll()
    {
        ApiResult<EventResponse[]> result = _eventService.GetAll();

        return result.IsSuccess ? Ok(result) : StatusCode(StatusCodes.Status500InternalServerError, result);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<ApiResult<EventResponse>> GetById(Guid id)
    {
        ApiResult<EventResponse> result = _eventService.GetById(id);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }

    [HttpPost]
    public ActionResult<ApiResult<EventResponse>> Create(EventRequest eventRequest)
    {
        ApiResult<EventResponse> result = _eventService.Create(eventRequest);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : StatusCode(StatusCodes.Status500InternalServerError, result);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<ApiResult<EventResponse>> Update(Guid id, EventRequest eventRequest)
    {
        ApiResult<EventResponse> result = _eventService.Update(id, eventRequest);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public ActionResult<ApiResult<EventResponse>> Delete(Guid id)
    {
        ApiResult<EventResponse> result = _eventService.Delete(id);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }
}