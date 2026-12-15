using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.DTOs.Request;

/// <summary>Пагинация</summary>
public sealed record PaginationFilter
{
    /// <summary>
    /// Страница, которую необходимо вернуть
    /// </summary>
    [FromQuery(Name = "page")]
    [Range(1, int.MaxValue, ErrorMessage = "Номер страницы должен быть больше нуля!")]
    public int Page { get; init; } = 1;

    /// <summary>
    /// Количество элементов на странице
    /// </summary>
    [FromQuery(Name = "pageSize")]
    [Range(1, 50, ErrorMessage = "Размер страницы должен быть от {1} до {2}!")]
    public int PageSize { get; init; } = 10;
}