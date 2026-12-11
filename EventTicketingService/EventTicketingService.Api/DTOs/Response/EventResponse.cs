namespace EventTicketingService.Api.DTOs.Response;

/// <summary>Событие ответа</summary>
/// <param name="Id">Идентификатор</param>
/// <param name="Title">Наименование</param>
/// <param name="Description">Описание</param>
/// <param name="StartAt">Дата начала</param>
/// <param name="EndAt">Дата окончания</param>
public sealed record EventResponse(Guid Id, string Title, string? Description, DateTimeOffset StartAt, DateTimeOffset EndAt);