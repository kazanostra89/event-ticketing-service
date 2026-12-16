using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Tests;

[Trait("Category", "Exceptions")]
public class EventTests
{
    [Fact]
    public void Constructor_EmptyTitle_ShouldThrowDomainValidationException()
    {
        // Arrange
        string paramName = nameof(Event.Title);
        string errorMessage = $"Наименование события обязательно для заполнения!";

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => new Event(
            String.Empty,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(2),
            "Описание"));

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    public void Constructor_EndAtBeforeStartAt_ShouldThrowDomainValidationException()
    {
        // Arrange
        string paramName = nameof(Event.EndAt);
        string errorMessage = "Дата окончания события должна быть позже даты начала!";
        DateTimeOffset startAt = DateTime.UtcNow.AddDays(2);
        DateTimeOffset endAt = DateTime.UtcNow.AddDays(1);

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => new Event(
            "Наименование",
            startAt,
            endAt,
            "Описание"));

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    public void WithUpdatedData_EndAtBeforeStartAt_ShouldThrowDomainValidationException()
    {
        // Arrange
        string paramName = nameof(Event.EndAt);
        string errorMessage = "Дата окончания события должна быть позже даты начала!";
        DateTimeOffset startAt = DateTime.UtcNow.AddDays(1);
        DateTimeOffset endAt = DateTime.UtcNow.AddDays(2);

        Event validEvent = new Event("Наименование", startAt, endAt, "Описание");

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => validEvent.WithUpdatedData(
            validEvent.Title,
            endAt,
            startAt,
            validEvent.Description));

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }
}