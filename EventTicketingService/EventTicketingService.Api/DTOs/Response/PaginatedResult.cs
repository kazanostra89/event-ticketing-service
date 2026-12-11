namespace EventTicketingService.Api.DTOs.Response;

/// <summary>
/// Результат пагинации
/// </summary>
/// <param name="TotalEvents">Общее количество событий</param>
/// <param name="Events">События</param>
/// <param name="Page">Номер страницы</param>
/// <param name="Count">Количество элементов на странице</param>
public sealed record PaginatedResult(int TotalEvents, EventResponse[] Events, int Page, int Count);