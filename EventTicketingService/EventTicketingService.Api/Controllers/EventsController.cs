using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Services;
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

    [HttpPost]
    public ActionResult<DataResponse<EventResponse>> CreateEvent(EventRequest eventRequest)
    {
        DataResponse<EventResponse> result = _eventService.CreateEvent(eventRequest);

        if (!result.IsSuccess)
            return BadRequest(result);

        //return CreatedAtAction("GetById", result.Date!.Id, result);
        return Ok(result);
    }
}