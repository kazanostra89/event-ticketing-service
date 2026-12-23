using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.Controllers;

/// <summary>Контроллер для управления бронированием</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    /// <summary>
    /// Инициализирует новый экземпляр контроллера бронирования
    /// </summary>
    /// <param name="bookingService">Сервис для работы с бронированием</param>
    public BookingsController(IBookingService bookingService)
        => _bookingService = bookingService;

    /// <summary>
    /// Получить бронь по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор брони</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Бронь</returns>
    /// <response code="200">Бронь найдена</response>
    /// <response code="404">Бронь с указанным идентификатором не найдена</response>
    /// <response code="499">Запрос отменен</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status499ClientClosedRequest, "application/problem+json")]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        BookingResponse bookingResponse = await _bookingService.GetBookingByIdAsync(id, cancellationToken);
        return Ok(bookingResponse);
    }
}