namespace EventTicketingService.Api.Exceptions;

/// <summary>Исключение, которое возникает при нарушении правил доменной валидации</summary>
public sealed class DomainValidationException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр
    /// </summary>
    public DomainValidationException() { }

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением об ошибке
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    public DomainValidationException(string? message)
        : base(message) { }

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением об ошибке и наименованием параметра, вызвавшего текущее исключение
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="paramName">Имя параметра, вызвавшего текущее исключение</param>
    public DomainValidationException(string? message, string? paramName)
        : base(message)
        => ParamName = paramName;

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением, наименованием параметра, вызвавшего текущее исключение и внутренним исключением
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="innerException">Внутреннее исключение</param>
    public DomainValidationException(string? message, Exception? innerException)
        : base(message, innerException) { }

    /// <summary>
    /// Инициализирует новый экземпляр с указанным сообщением, наименованием параметра, вызвавшего текущее исключение и внутренним исключением
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="paramName">Имя параметра, вызвавшего текущее исключение</param>
    /// <param name="innerException">Внутреннее исключение</param>
    public DomainValidationException(string? message, string? paramName, Exception? innerException)
        : base(message, innerException)
        => ParamName = paramName;


    /// <summary>
    /// Возвращает имя параметра, ставшего причиной этого исключения
    /// </summary>
    public string? ParamName { get; }
}