using EventTicketingService.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.Middleware;

/// <summary>Глобальный обработчик исключений</summary>
public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _hostEnvironment;
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Инициализирует новый экземпляр глобального обработчика исключений
    /// </summary>
    /// <param name="next">Делегат следующего компонента в конвейере обработки запросов</param>
    /// <param name="hostEnvironment">Информация об окружении запуска приложения</param>
    /// <param name="problemDetailsService">Сервис формирования ответов об ошибках в формате ProblemDetails</param>
    /// <param name="logger">Логгер для записи информации об исключениях</param>
    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        IHostEnvironment hostEnvironment,
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _hostEnvironment = hostEnvironment;
        _problemDetailsService = problemDetailsService;
    }

    /// <summary>
    /// Обрабатывает входящий HTTP-запрос и перехватывает необработанные исключения
    /// </summary>
    /// <param name="httpContext">Контекст текущего HTTP-запроса</param>
    /// <returns>Задача асинхронной обработки запроса</returns>
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next.Invoke(httpContext);
        }
        catch (Exception ex)
        {
            (int statusCode, string title) = StatusCodeMapping(ex);

            bool isServerErrors = statusCode >= StatusCodes.Status500InternalServerError;

            if (isServerErrors)
            {
                _logger.LogError(
                ex,
                "Произошла непредвиденная ошибка при запросе. Method={Method}, Path={Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
            }
            else
            {
                _logger.LogWarning(
                ex,
                "Ошибка обработки запроса ({StatusCode}). Method={Method}, Path={Path}",
                statusCode,
                httpContext.Request.Method,
                httpContext.Request.Path);
            }

            if (httpContext.Response.HasStarted)
                return;

            HttpResponse response = httpContext.Response;

            response.Clear();
            response.StatusCode = statusCode;

            ProblemDetails problem = ex is DomainValidationException validationException
                ? new ValidationProblemDetails(new Dictionary<string, string[]>()
                {
                    [validationException.ParamName ?? "Domain"] = [validationException.Message]
                })
                : new ProblemDetails();

            problem.Title = title;
            problem.Status = statusCode;
            problem.Detail = isServerErrors
                ? (_hostEnvironment.IsDevelopment() ? ex.Message : null)
                : ex.Message;

            await _problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = ex
            });
        }
    }

    private static (int statusCode, string title) StatusCodeMapping(Exception ex)
        => ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Ресурс не найден!"),
            DomainValidationException => (StatusCodes.Status400BadRequest, "Ошибка валидации данных!"),
            OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "Клиент отменил запрос!"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера!")
        };
}