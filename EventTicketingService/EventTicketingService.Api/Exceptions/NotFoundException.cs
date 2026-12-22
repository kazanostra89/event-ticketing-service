namespace EventTicketingService.Api.Exceptions;

/// <summary>Исключение, которое возникает при отсутствии запрашиваемого ресурса</summary>
public sealed class NotFoundException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр
    /// </summary>
    public NotFoundException() { }

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением об ошибке
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    public NotFoundException(string? message)
        : base(message) { }

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением и внутренним исключением
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="innerException">Внутреннее исключение</param>
    public NotFoundException(string? message, Exception? innerException)
        : base(message, innerException) { }
}