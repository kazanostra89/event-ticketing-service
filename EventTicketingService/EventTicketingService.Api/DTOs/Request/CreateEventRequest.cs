using System.ComponentModel.DataAnnotations;

namespace EventTicketingService.Api.DTOs.Request;

/// <summary>Запрос создания события</summary>
public record CreateEventRequest : EventRequest
{
    /// <inheritdoc/>
    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (ValidationResult validationResult in base.Validate(validationContext))
            yield return validationResult;

        if (StartAt <= DateTimeOffset.UtcNow)
            yield return new ValidationResult("Дата начала события не может быть в прошлом!", [nameof(StartAt)]);
    }
}