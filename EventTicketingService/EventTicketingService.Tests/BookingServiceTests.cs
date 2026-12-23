using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories;
using EventTicketingService.Api.Repositories.Interfaces;
using EventTicketingService.Api.Services;
using EventTicketingService.Api.Services.Interfaces;
using Moq;

namespace EventTicketingService.Tests;

public class BookingServiceTests
{
    private readonly List<Event> _dataEvents;
    private readonly BookingService _bookingService;
    private readonly Mock<IBookingMapper> _mockBookingMapper;
    private readonly Mock<IEventRepository> _mockEventRepository;
    private readonly Mock<IBookingRepository> _mockBookingRepository;

    public BookingServiceTests()
    {
        _dataEvents = new List<Event>()
        {
            new Event(
                "Событие №1",
                new DateTimeOffset(2027, 6, 10, 12, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 6, 10, 22, 0, 0, TimeSpan.Zero),
                "Описание №1")
        };

        _mockBookingMapper = new Mock<IBookingMapper>();
        _mockEventRepository = new Mock<IEventRepository>();
        _mockBookingRepository = new Mock<IBookingRepository>();

        _bookingService = new BookingService(_mockBookingMapper.Object, _mockEventRepository.Object, _mockBookingRepository.Object);

        _mockBookingMapper
            .Setup(m => m.ToBookingResponse(It.IsAny<Booking>()))
            .Returns((Booking b) => new BookingResponse(b.Id, b.EventId, b.Status, b.CreatedAt, b.ProcessedAt));
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public async Task GetBookingByIdAsync_ExistingId_ReturnsBooking()
    {
        // Arrange
        Event expectedEvent = _dataEvents.First();
        Guid guidEvent = expectedEvent.Id;

        Booking expectedBooking = new Booking(guidEvent);
        Guid guidBooking = expectedBooking.Id;

        _mockBookingRepository.Setup(r => r.GetById(guidBooking)).Returns(expectedBooking);

        // Act
        BookingResponse response = await _bookingService.GetBookingByIdAsync(guidBooking, CancellationToken.None);

        // Assert
        _mockBookingRepository.Verify(r => r.GetById(guidBooking), Times.Once());
        _mockBookingMapper.Verify(m => m.ToBookingResponse(expectedBooking), Times.Once());

        Assert.Null(response.ProcessedAt);
        Assert.Equal(guidBooking, response.Id);
        Assert.Equal(guidEvent, response.EventId);
        Assert.Equal(expectedBooking.Status, response.Status);
        Assert.Equal(expectedBooking.CreatedAt, response.CreatedAt);
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public async Task CreateBookingAsync_ExistingEvent_CreatesAndReturnsBooking()
    {
        // Arrange
        Event expectedEvent = _dataEvents.First();
        Guid guidEvent = expectedEvent.Id;

        _mockEventRepository.Setup(r => r.GetById(guidEvent)).Returns(expectedEvent);
        _mockBookingRepository.Setup(r => r.Add(It.IsAny<Booking>())).Returns(true);

        // Act
        BookingResponse response = await _bookingService.CreateBookingAsync(guidEvent, CancellationToken.None);

        // Assert
        _mockEventRepository.Verify(r => r.GetById(guidEvent), Times.Once());
        _mockBookingRepository.Verify(r => r.Add(It.IsAny<Booking>()), Times.Once());
        _mockBookingMapper.Verify(m => m.ToBookingResponse(It.IsAny<Booking>()), Times.Once());

        Assert.Null(response.ProcessedAt);
        Assert.Equal(guidEvent, response.EventId);
        Assert.Equal(BookingStatus.Pending, response.Status);
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public async Task CreateBookingAsync_MultipleBookingsForSameEvent_CreatesWithUniqueIds()
    {
        // Arrange
        const int expectedCountBookings = 5;
        Event expectedEvent = _dataEvents.First();
        Guid guidEvent = expectedEvent.Id;

        _mockEventRepository.Setup(r => r.GetById(guidEvent)).Returns(expectedEvent);
        _mockBookingRepository.Setup(r => r.Add(It.IsAny<Booking>())).Returns(true);

        // Act
        List<BookingResponse> responses = new List<BookingResponse>();

        for (int i = 0; i < expectedCountBookings; i++)
            responses.Add(await _bookingService.CreateBookingAsync(guidEvent, CancellationToken.None));

        // Assert
        _mockEventRepository.Verify(r => r.GetById(guidEvent), Times.Exactly(expectedCountBookings));
        _mockBookingRepository.Verify(r => r.Add(It.IsAny<Booking>()), Times.Exactly(expectedCountBookings));
        _mockBookingMapper.Verify(m => m.ToBookingResponse(It.IsAny<Booking>()), Times.Exactly(expectedCountBookings));

        Assert.Equal(expectedCountBookings, responses.DistinctBy(item => item.Id).Count());
    }

    [Theory]
    [InlineData(BookingStatus.Rejected)]
    [InlineData(BookingStatus.Confirmed)]
    [Trait("Category", "CRUD")]
    public async Task GetBookingByIdAsync_AfterStatusChange_ReturnsUpdatedStatusAndProcessedAt(BookingStatus status)
    {
        // Arrange
        Event expectedEvent = _dataEvents.First();
        Guid guidEvent = expectedEvent.Id;

        Booking expectedBooking = new Booking(guidEvent).ChangeStatus(status);
        Guid guidBooking = expectedBooking.Id;

        _mockBookingRepository.Setup(r => r.GetById(guidBooking)).Returns(expectedBooking);

        // Act
        BookingResponse response = await _bookingService.GetBookingByIdAsync(guidBooking, CancellationToken.None);

        // Assert
        _mockBookingRepository.Verify(r => r.GetById(guidBooking), Times.Once());
        _mockBookingMapper.Verify(m => m.ToBookingResponse(expectedBooking), Times.Once());

        Assert.NotNull(response.ProcessedAt);
        Assert.Equal(status, response.Status);
        Assert.Equal(guidBooking, response.Id);
        Assert.Equal(guidEvent, response.EventId);
        Assert.Equal(expectedBooking.CreatedAt, response.CreatedAt);
        Assert.Equal(expectedBooking.ProcessedAt, response.ProcessedAt);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public async Task GetBookingByIdAsync_NonExistingId_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string errorMessage = $"Не найдена бронь по {nameof(id)}: {id}";

        _mockBookingRepository.Setup(r => r.GetById(id)).Returns((Booking?)null);

        // Act & Assert
        var exception = await Assert
            .ThrowsAsync<NotFoundException>(() => _bookingService.GetBookingByIdAsync(id, CancellationToken.None));

        _mockBookingRepository.Verify(r => r.GetById(id), Times.Once());

        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public async Task CreateBookingAsync_NonExistingEventId_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid eventId = Guid.NewGuid();
        string errorMessage = $"Не найдено событие по {nameof(eventId)}: {eventId}";

        _mockEventRepository.Setup(r => r.GetById(eventId)).Returns((Event?)null);

        // Act & Assert
        var exception = await Assert
            .ThrowsAsync<NotFoundException>(() => _bookingService.CreateBookingAsync(eventId, CancellationToken.None));

        _mockEventRepository.Verify(r => r.GetById(eventId), Times.Once());
        _mockBookingRepository.Verify(r => r.Add(It.IsAny<Booking>()), Times.Never());

        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public async Task CreateBookingAsync_DeletedEvent_ShouldThrowNotFoundException()
    {
        // Arrange
        Event expectedEvent = _dataEvents.First();
        Guid eventId = expectedEvent.Id;
        string errorMessage = $"Не найдено событие по {nameof(eventId)}: {eventId}";

        EventRepository eventRepository = new EventRepository();
        BookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new BookingService(_mockBookingMapper.Object, eventRepository, bookingRepository);

        eventRepository.Add(expectedEvent);
        eventRepository.Delete(eventId);

        // Act & Assert
        var exception = await Assert
            .ThrowsAsync<NotFoundException>(() => bookingService.CreateBookingAsync(eventId, CancellationToken.None));

        Assert.Equal(errorMessage, exception.Message);
        Assert.Null(eventRepository.GetById(eventId));
    }
}