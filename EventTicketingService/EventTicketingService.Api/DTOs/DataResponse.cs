namespace EventTicketingService.Api.DTOs;

public record DataResponse<T> where T : class
{
    public required bool IsSuccess { get; init; }

    public string? ErrorMessage { get; init; }

    public T? Data { get; init; }
}