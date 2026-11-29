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
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<EventResponse[]>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<EventResponse[]>), StatusCodes.Status500InternalServerError)]
    public ActionResult<ApiResult<EventResponse[]>> GetAll()
    {
        ApiResult<EventResponse[]> result = _eventService.GetAll();

        return result.IsSuccess ? Ok(result) : StatusCode(StatusCodes.Status500InternalServerError, result);
    }

    /// <summary>
    /// Получить событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор события</param>
    /// <returns>Событие</returns>
    /// <response code="200">Событие найдено</response>
    /// <response code="404">Событие с указанным идентификатором не найдено</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status500InternalServerError)]
    public ActionResult<ApiResult<EventResponse>> GetById(Guid id)
    {
        ApiResult<EventResponse> result = _eventService.GetById(id);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }

    /// <summary>
    /// Создать новое событие
    /// </summary>
    /// <param name="eventRequest">Данные для создания события</param>
    /// <returns>Событие</returns>
    /// <response code="201">Событие успешно создано</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status500InternalServerError)]
    public ActionResult<ApiResult<EventResponse>> Create(EventRequest eventRequest)
    {
        ApiResult<EventResponse> result = _eventService.Create(eventRequest);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : StatusCode(StatusCodes.Status500InternalServerError, result);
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
    ///<response code="500">Внутренняя ошибка сервера</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status500InternalServerError)]
    public ActionResult<ApiResult<EventResponse>> Update(Guid id, EventRequest eventRequest)
    {
        ApiResult<EventResponse> result = _eventService.Update(id, eventRequest);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }

    /// <summary>
    /// Удалить событие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемого события</param>
    /// <returns>Результат удаления</returns>
    /// <response code="204">Событие успешно удалено</response>
    /// <response code="404">Событие с указанным идентификатором не найдено</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResult<EventResponse>), StatusCodes.Status500InternalServerError)]
    public ActionResult<ApiResult<EventResponse>> Delete(Guid id)
    {
        ApiResult<EventResponse> result = _eventService.Delete(id);

        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result) : StatusCode(StatusCodes.Status500InternalServerError, result);

        return Ok(result);
    }
}