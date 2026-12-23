using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Tests;

[Trait("Category", "Exceptions")]
public class BookingTests
{
    [Fact]
    public void Constructor_EmptyEventId_ShouldThrowDomainValidationException()
    {
        // Arrange
        Guid expectedGuid = Guid.Empty;
        string paramName = nameof(Booking.EventId);
        string errorMessage = "Идентификатор события не может быть пустым!";

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => new Booking(expectedGuid));

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }
}