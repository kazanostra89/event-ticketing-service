using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.Controllers;

/// <summary>Контроллер для управления событиями</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    /// <summary>Инициализирует новый экземпляр контроллера событий</summary>
    /// <param name="eventService">Сервис для работы с событиями</param>
    public EventsController(IEventService eventService)
        => _eventService = eventService;

    /// <summary>
    /// Получить список всех событий
    /// </summary>
    /// <returns>События</returns>
    /// <response code="200">События успешно получены</response>
    [HttpGet]
    [ProducesResponseType(typeof(EventResponse[]), StatusCodes.Status200OK)]
    public ActionResult<EventResponse[]> GetAll()
    {
        EventResponse[] result = _eventService.GetAll();
        return Ok(result);
    }

    /// <summary>
    /// Получить событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Событие</returns>
    /// <response code="200">Событие найдено</response>
    /// <response code="404">Событие с указанным идентификатором не найдено</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<EventResponse> GetById(Guid id)
    {
        EventResponse? result = _eventService.GetById(id);
        return result is not null ? Ok(result) : EventNotFound(id);
    }

    /// <summary>
    /// Создать новое событие
    /// </summary>
    /// <param name="eventRequest">Данные для создания события</param>
    /// <returns>Событие</returns>
    /// <response code="201">Событие успешно создано</response>
    /// <response code="400">Некорректные данные</response>
    [HttpPost]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<EventResponse> Create(EventRequest eventRequest)
    {
        EventResponse result = _eventService.Create(eventRequest);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Обновить событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <param name="eventRequest">Новые данные события</param>
    /// <returns>Обновлённые данные события</returns>
    /// <response code="200">Событие успешно обновлено</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="404">Событие с указанным идентификатором не найдено</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<EventResponse> Update(Guid id, EventRequest eventRequest)
    {
        EventResponse? result = _eventService.Update(id, eventRequest);
        return result is not null ? Ok(result) : EventNotFound(id);
    }

    /// <summary>
    /// Удалить событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемого события</param>
    /// <returns>Результат удаления</returns>
    /// <response code="204">Событие успешно удалено</response>
    /// <response code="404">Событие с указанным идентификатором не найдено</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
        => _eventService.Delete(id) ? NoContent() : EventNotFound(id);

    private ObjectResult EventNotFound(Guid id)
        => Problem(statusCode: StatusCodes.Status404NotFound, title: "Событие не найдено!", detail: $"Не найдено событие по {nameof(id)}: {id}");
}