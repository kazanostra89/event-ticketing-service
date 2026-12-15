using System.ComponentModel.DataAnnotations;

namespace EventTicketingService.Api.DTOs.Request;

/// <summary>Событие запроса</summary>
public record EventRequest : IValidatableObject
{
    /// <inheritdoc/>
    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndAt <= StartAt)
            yield return new ValidationResult("Дата окончания события должна быть позже даты начала!", [nameof(StartAt), nameof(EndAt)]);
    }


    /// <summary>Наименование</summary>
    [Required(ErrorMessage = "Наименование события обязательно для заполнения!")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Наименование события должно содержать от {2} до {1} символов!")]
    public string? Title { get; init; }

    /// <summary>Описание</summary>
    [StringLength(1500, ErrorMessage = "Описание не должно превышать {1} символов!")]
    public string? Description { get; init; }

    /// <summary>Дата начала</summary>
    [Required(ErrorMessage = "Дата начала события обязательна!")]
    public DateTimeOffset? StartAt { get; init; }

    /// <summary>Дата окончания</summary>
    [Required(ErrorMessage = "Дата окончания события обязательна!")]
    public DateTimeOffset? EndAt { get; init; }
}