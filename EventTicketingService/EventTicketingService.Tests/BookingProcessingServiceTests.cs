using EventTicketingService.Api.BackgroundServices;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EventTicketingService.Tests;

public class BookingProcessingServiceTests
{
    private readonly Mock<IBookingRepository> _mockBookingRepository;

    public BookingProcessingServiceTests()
    {
        _mockBookingRepository = new Mock<IBookingRepository>();
    }

    [Fact]
    [Trait("Category", "BackgroundService")]
    public async Task ExecuteAsync()
    {
        // Arrange
        using BookingProcessingService processingService = new BookingProcessingService(
            _mockBookingRepository.Object,
            NullLogger<BookingProcessingService>.Instance);

        Event expectedEvent = new Event("Событие", DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2), "Описание");
        Booking? expectedBooking = new Booking(expectedEvent.Id);

        _mockBookingRepository.Setup(r => r.TryGetPending(out expectedBooking)).Returns(true);
        _mockBookingRepository.Setup(r => r.Update(It.IsAny<Booking>())).Returns(true);

        // Act
        await processingService.StartAsync(CancellationToken.None);
        await Task.Delay(TimeSpan.FromSeconds(3), CancellationToken.None);
        await processingService.StopAsync(CancellationToken.None);

        // Assert
        _mockBookingRepository.Verify(r => r.TryGetPending(out expectedBooking), Times.AtLeastOnce());

        _mockBookingRepository.Verify(
            r => r.Update(It.Is<Booking>(b => b.Id == expectedBooking.Id && b.Status == BookingStatus.Confirmed && b.ProcessedAt != null)),
            Times.AtLeastOnce());
    }
}