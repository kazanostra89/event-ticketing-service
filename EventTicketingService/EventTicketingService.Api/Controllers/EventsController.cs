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
    {
        _eventService = eventService;   
    }

    [HttpGet]
    public ActionResult<DataResponse<EventResponse[]>> GetAll()
    {
        DataResponse<EventResponse[]> result = _eventService.GetAll();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<DataResponse<EventResponse>> GetById(Guid id)
    {
        DataResponse<EventResponse> result = _eventService.GetById(id);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost]
    public ActionResult<DataResponse<EventResponse>> Create(EventRequest eventRequest)
    {
        DataResponse<EventResponse> result = _eventService.Create(eventRequest);
        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<DataResponse<EventResponse>> UpdateById(Guid id, EventRequest eventRequest)
    {
        throw new NotImplementedException();
        //DataResponse<EventResponse> result = _eventService.Update(id, eventRequest);
        //return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public ActionResult<DataResponse<EventResponse>> DeleteById(Guid id)
    {
        DataResponse<EventResponse> result = _eventService.Delete(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}