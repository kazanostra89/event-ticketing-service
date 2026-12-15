using EventTicketingService.Api.DTOs.Request;
using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.Controllers;

/// <summary>Контроллер для управления событиями</summary>
[ApiController]
[Route("api/[controller]")]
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
    /// <param name="eventFilter">Фильтр событий</param>
    /// <param name="paginationFilter">Пагинация</param>
    /// <returns>Результат пагинации</returns>
    /// <response code="200">Результат пагинации успешно получен</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public ActionResult<PaginatedResult> GetAll([FromQuery] EventFilter eventFilter, [FromQuery] PaginationFilter paginationFilter)
    {
        PaginatedResult result = _eventService.GetAll(eventFilter, paginationFilter);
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public ActionResult<EventResponse> GetById(Guid id)
    {
        EventResponse eventResponse = _eventService.GetById(id);
        return Ok(eventResponse);
    }

    /// <summary>
    /// Создать новое событие
    /// </summary>
    /// <param name="createEventRequest">Данные для создания события</param>
    /// <returns>Событие</returns>
    /// <response code="201">Событие успешно создано</response>
    /// <response code="400">Некорректные данные</response>
    [HttpPost]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public ActionResult<EventResponse> Create(CreateEventRequest createEventRequest)
    {
        EventResponse result = _eventService.Create(createEventRequest);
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
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public ActionResult<EventResponse> Update(Guid id, EventRequest eventRequest)
    {
        EventResponse eventResponse = _eventService.Update(id, eventRequest);
        return Ok(eventResponse);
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public IActionResult Delete(Guid id)
    {
        _eventService.Delete(id);
        return NoContent();
    }
}