using EventTicketingService.Api.DTOs.Request;
using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;
using EventTicketingService.Api.Services;
using EventTicketingService.Api.Services.Interfaces;
using Moq;

namespace EventTicketingService.Tests;

public class EventServiceTests
{
    private readonly List<Event> _dataEvents;
    private readonly EventService _eventService;
    private readonly Mock<IEventMapper> _mockEventMapper;
    private readonly Mock<IEventRepository> _mockRepository;
    private readonly PaginationFilter _paginationFilterDefault;

    public EventServiceTests()
    {
        #region DataEvents
        _dataEvents = new List<Event>()
        {
            new Event(
                "Событие №1",
                new DateTimeOffset(2027, 6, 10, 12, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 6, 10, 22, 0, 0, TimeSpan.Zero),
                "Описание №1"),

            new Event(
                "Событие №2",
                new DateTimeOffset(2027, 6, 15, 19, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 6, 15, 21, 30, 0, TimeSpan.Zero),
                "Описание №2"),

            new Event(
                "Событие №3",
                new DateTimeOffset(2027, 7, 1, 18, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 7, 1, 21, 0, 0, TimeSpan.Zero),
                "Описание №3"),

            new Event(
                "Событие №4",
                new DateTimeOffset(2027, 7, 10, 10, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 7, 20, 18, 0, 0, TimeSpan.Zero),
                "Описание #4"),

            new Event(
                "Событие №5",
                new DateTimeOffset(2027, 8, 5, 9, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2027, 8, 6, 18, 0, 0, TimeSpan.Zero),
                "Описание №5")
        };
        #endregion

        _mockEventMapper = new Mock<IEventMapper>();
        _mockRepository = new Mock<IEventRepository>();
        _paginationFilterDefault = new PaginationFilter();
        _eventService = new EventService(_mockEventMapper.Object, _mockRepository.Object);

        _mockRepository.Setup(r => r.GetAll()).Returns(_dataEvents);

        _mockEventMapper
            .Setup(m => m.ToEventResponse(It.IsAny<Event>()))
            .Returns((Event e) => new EventResponse(e.Id, e.Title, e.Description, e.StartAt, e.EndAt));
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public void GetAll_WithoutFilters_ReturnsAllEvents()
    {
        // Arrange
        EventFilter? eventFilterWithout = null;

        int expectedCountEvents = _dataEvents.Count;
        Guid[] expectedGuids = _dataEvents.OrderBy(item => item.Id).Select(item => item.Id).ToArray();

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventFilterWithout, _paginationFilterDefault);
        Guid[] resultGuids = paginatedResult.Events.Select(item => item.Id).ToArray();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(It.IsAny<Event>()), Times.Exactly(expectedCountEvents));

        Assert.Equal(expectedGuids, resultGuids);
        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
    }

    [Fact]
    [Trait("Category", "Filtering")]
    public void GetAll_TitleFilters_ReturnsFilteredEvents()
    {
        // Arrange
        int expectedCountEvents = 1;
        Event expectedEvent = _dataEvents[0];
        EventFilter? eventTitleFilter = new EventFilter() { Title = expectedEvent.Title.ToLower() };

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventTitleFilter, _paginationFilterDefault);

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(expectedEvent), Times.Once());

        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
        Assert.Single(paginatedResult.Events, e => e.Id == expectedEvent.Id);
    }

    [Fact]
    [Trait("Category", "Filtering")]
    public void GetAll_WithFromFilter_ReturnsEventsStartingAfterOrAtFrom()
    {
        // Arrange
        Event[] expectedEvents = [.. _dataEvents[2..]]; // Беру три последних события по датам
        int expectedCountEvents = expectedEvents.Length;
        DateTimeOffset? expectedStartAt = expectedEvents.First().StartAt;
        Guid[] expectedGuids = expectedEvents.OrderBy(item => item.Id).Select(item => item.Id).ToArray();

        EventFilter? eventFromDateFilter = new EventFilter() { From = expectedStartAt };

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventFromDateFilter, _paginationFilterDefault);
        Guid[] resultGuids = paginatedResult.Events.Select(item => item.Id).ToArray();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());

        foreach (Event currentEvent in expectedEvents)
            _mockEventMapper.Verify(m => m.ToEventResponse(currentEvent), Times.Once());

        _mockEventMapper.VerifyNoOtherCalls();

        Assert.Equal(expectedGuids, resultGuids);
        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
        Assert.All(paginatedResult.Events, e => Assert.True(e.StartAt >= expectedStartAt));
    }

    [Fact]
    [Trait("Category", "Filtering")]
    public void GetAll_WithToFilter_ReturnsEventsEndingBeforeOrAtTo()
    {
        // Arrange
        Event[] expectedEvents = [.. _dataEvents[..2]]; // Беру первые два события по датам
        int expectedCountEvents = expectedEvents.Length;
        DateTimeOffset? expectedEndAt = expectedEvents.Last().EndAt;
        Guid[] expectedGuids = expectedEvents.OrderBy(item => item.Id).Select(item => item.Id).ToArray();

        EventFilter? eventToDateFilter = new EventFilter() { To = expectedEndAt };

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventToDateFilter, _paginationFilterDefault);
        Guid[] resultGuids = paginatedResult.Events.Select(item => item.Id).ToArray();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());

        foreach (Event currentEvent in expectedEvents)
            _mockEventMapper.Verify(m => m.ToEventResponse(currentEvent), Times.Once());

        _mockEventMapper.VerifyNoOtherCalls();

        Assert.Equal(expectedGuids, resultGuids);
        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
        Assert.All(paginatedResult.Events, e => Assert.True(e.EndAt <= expectedEndAt));
    }

    [Fact]
    [Trait("Category", "Filtering")]
    public void GetAll_WithDateRangeFilter_ReturnsEventsWithinRange()
    {
        // Arrange
        Event[] expectedEvents = [.. _dataEvents[1..^1]]; // Пропускаю первое и последнее событие
        int expectedCountEvents = expectedEvents.Length;
        DateTimeOffset? expectedStartAt = expectedEvents.First().StartAt;
        DateTimeOffset? expectedEndAt = expectedEvents.Last().EndAt;
        Guid[] expectedGuids = expectedEvents.OrderBy(item => item.Id).Select(item => item.Id).ToArray();

        EventFilter? eventDateRangeFilter = new EventFilter() { From = expectedStartAt, To = expectedEndAt };

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventDateRangeFilter, _paginationFilterDefault);
        Guid[] resultGuids = paginatedResult.Events.Select(item => item.Id).ToArray();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());

        foreach (Event currentEvent in expectedEvents)
            _mockEventMapper.Verify(m => m.ToEventResponse(currentEvent), Times.Once());

        _mockEventMapper.VerifyNoOtherCalls();

        Assert.Equal(expectedGuids, resultGuids);
        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
        Assert.All(paginatedResult.Events, e => Assert.True(e.StartAt >= expectedStartAt && e.EndAt <= expectedEndAt));
    }

    [Fact]
    [Trait("Category", "Filtering")]
    public void GetAll_WithCombinedFilters_ReturnsMatchingEvents()
    {
        // Arrange
        Event[] expectedEvents = [.. _dataEvents[1..^1]]; // Пропускаю первое и последнее событие
        int expectedCountEvents = 1;
        Event expectedEvent = _dataEvents[2];
        DateTimeOffset? expectedStartAt = expectedEvents.First().StartAt;
        DateTimeOffset? expectedEndAt = expectedEvents.Last().EndAt;

        EventFilter? eventDateRangeFilter = new EventFilter()
        {
            Title = expectedEvent.Title.ToLower(),
            From = expectedStartAt,
            To = expectedEndAt
        };

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventDateRangeFilter, _paginationFilterDefault);

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(expectedEvent), Times.Once());

        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedCountEvents, paginatedResult.TotalEvents);
        Assert.Equal(_paginationFilterDefault.Page, paginatedResult.Page);
        Assert.Single(paginatedResult.Events, e => e.Id == expectedEvent.Id);
    }

    [Fact]
    [Trait("Category", "Pagination")]
    public void GetAll_WithPagination_ReturnsPagedEvents()
    {
        // Arrange
        int expectedPageSize, expectedCountEvents, expectedTotalEvents, expectedPage;
        expectedPageSize = expectedCountEvents = 1;
        expectedPage = expectedTotalEvents = _dataEvents.Count;

        Event expectedEvent = _dataEvents.OrderBy(item => item.Id).Last();
        EventFilter? eventFilterWithout = null;
        PaginationFilter paginationFilter = new PaginationFilter() { Page = expectedPage, PageSize = expectedPageSize};

        // Act
        PaginatedResult paginatedResult = _eventService.GetAll(eventFilterWithout, paginationFilter);

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(expectedEvent), Times.Once());

        Assert.Equal(expectedPage, paginatedResult.Page);
        Assert.Equal(expectedCountEvents, paginatedResult.Count);
        Assert.Equal(expectedTotalEvents, paginatedResult.TotalEvents);
        Assert.Single(paginatedResult.Events, e => e.Id == expectedEvent.Id);
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public void GetById_ExistingId_ReturnsEvent()
    {
        // Arrange
        Event expectedEvent = _dataEvents.First();
        Guid expectedGuid = expectedEvent.Id;

        _mockRepository.Setup(r => r.GetById(expectedGuid)).Returns(expectedEvent);

        // Act
        EventResponse eventResponse = _eventService.GetById(expectedGuid);

        // Assert
        _mockRepository.Verify(r => r.GetById(expectedGuid), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(expectedEvent), Times.Once());

        Assert.Equal(expectedGuid, eventResponse.Id);
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public void Delete_ExistingId_DeletesEvent()
    {
        // Arrange
        Guid expectedGuid = _dataEvents.First().Id;

        _mockRepository.Setup(r => r.Delete(expectedGuid)).Returns(true);

        // Act
        _eventService.Delete(expectedGuid);

        // Assert
        _mockRepository.Verify(r => r.Delete(expectedGuid), Times.Once());
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public void Create_ValidRequest_CreatesAndReturnsEvent()
    {
        // Arrange
        Event createdEvent = _dataEvents.First();

        CreateEventRequest createEventRequest = new CreateEventRequest()
        {
            Title = createdEvent.Title,
            Description = createdEvent.Description,
            StartAt = createdEvent.StartAt,
            EndAt = createdEvent.EndAt
        };

        _mockEventMapper.Setup(m => m.ToEvent(createEventRequest)).Returns(createdEvent);

        _mockRepository.Setup(r => r.Add(createdEvent)).Returns(true);

        // Act
        EventResponse eventResponse = _eventService.Create(createEventRequest);

        // Assert
        _mockRepository.Verify(r => r.Add(createdEvent), Times.Once());
        _mockEventMapper.Verify(m => m.ToEvent(createEventRequest), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(createdEvent), Times.Once());

        Assert.Equal(createdEvent.Id, eventResponse.Id);
    }

    [Fact]
    [Trait("Category", "CRUD")]
    public void Update_ExistingEvent_UpdatesAndReturnsEvent()
    {
        // Arrange
        Event existingEvent = _dataEvents.First();
        Guid expectedGuid = existingEvent.Id;

        EventRequest eventRequest = new EventRequest()
        {
            Title = existingEvent.Title,
            StartAt = existingEvent.StartAt,
            EndAt = existingEvent.EndAt
        };

        Event updatedEvent = existingEvent.WithUpdatedData(
            eventRequest.Title!,
            eventRequest.StartAt!.Value,
            eventRequest.EndAt!.Value,
            eventRequest.Description);

        _mockRepository.Setup(r => r.GetById(expectedGuid)).Returns(existingEvent);
        _mockEventMapper.Setup(m => m.ToUpdatedEvent(existingEvent, eventRequest)).Returns(updatedEvent);
        _mockRepository.Setup(r => r.Update(updatedEvent)).Returns(true);

        // Act
        EventResponse eventResponse = _eventService.Update(expectedGuid, eventRequest);

        // Assert
        _mockRepository.Verify(r => r.GetById(expectedGuid), Times.Once());
        _mockEventMapper.Verify(m => m.ToUpdatedEvent(existingEvent, eventRequest), Times.Once());
        _mockRepository.Verify(r => r.Update(updatedEvent), Times.Once());
        _mockEventMapper.Verify(m => m.ToEventResponse(updatedEvent), Times.Once());

        Assert.Equal(updatedEvent.Id, eventResponse.Id);
        Assert.Equal(updatedEvent.Title, eventResponse.Title);
        Assert.Equal(updatedEvent.Description, eventResponse.Description);
        Assert.Equal(updatedEvent.StartAt, eventResponse.StartAt);
        Assert.Equal(updatedEvent.EndAt, eventResponse.EndAt);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void GetById_NonExistingId_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string errorMessage = $"Не найдено событие по {nameof(id)}: {id}";

        _mockRepository.Setup(r => r.GetById(id)).Returns((Event?)null);

        // Act & Assert
        var exception = Assert.Throws<NotFoundException>(() => _eventService.GetById(id));

        _mockRepository.Verify(r => r.GetById(id), Times.Once());

        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void Update_NonExistingId_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string errorMessage = $"Не найдено событие по {nameof(id)}: {id}";

        Event existingEvent = _dataEvents.First();

        EventRequest eventRequest = new EventRequest()
        {
            Title = existingEvent.Title,
            StartAt = existingEvent.StartAt,
            EndAt = existingEvent.EndAt
        };

        _mockRepository.Setup(r => r.GetById(id)).Returns((Event?)null);

        // Act & Assert
        NotFoundException exception = Assert.Throws<NotFoundException>(() => _eventService.Update(id, eventRequest));

        _mockRepository.Verify(r => r.GetById(id), Times.Once());

        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void Update_WhenRepositoryReturnsFalse_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string errorMessage = $"Не найдено событие по {nameof(id)}: {id}";

        Event existingEvent = _dataEvents.First();

        EventRequest eventRequest = new EventRequest()
        {
            Title = existingEvent.Title,
            StartAt = existingEvent.StartAt,
            EndAt = existingEvent.EndAt
        };

        Event updatedEvent = existingEvent.WithUpdatedData(
            eventRequest.Title!,
            eventRequest.StartAt!.Value,
            eventRequest.EndAt!.Value,
            eventRequest.Description);

        _mockRepository.Setup(r => r.GetById(id)).Returns(existingEvent);
        _mockEventMapper.Setup(m => m.ToUpdatedEvent(existingEvent, eventRequest)).Returns(updatedEvent);
        _mockRepository.Setup(r => r.Update(updatedEvent)).Returns(false);

        // Act & Assert
        NotFoundException exception = Assert.Throws<NotFoundException>(() => _eventService.Update(id, eventRequest));

        _mockRepository.Verify(r => r.GetById(id), Times.Once());
        _mockEventMapper.Verify(m => m.ToUpdatedEvent(existingEvent, eventRequest), Times.Once());
        _mockRepository.Verify(r => r.Update(updatedEvent), Times.Once());

        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void Create_InvalidData_ShouldThrowDomainValidationException()
    {
        // Arrange
        Event createdEvent = _dataEvents.First();
        string paramName = nameof(Event.Title);
        string errorMessage = "Наименование события обязательно для заполнения!";

        CreateEventRequest createEventRequest = new CreateEventRequest()
        {
            Title = String.Empty,
            Description = createdEvent.Description,
            StartAt = createdEvent.StartAt,
            EndAt = createdEvent.EndAt
        };

        _mockEventMapper
            .Setup(m => m.ToEvent(createEventRequest))
            .Throws(new DomainValidationException(errorMessage, paramName));

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => _eventService.Create(createEventRequest));

        _mockEventMapper.Verify(m => m.ToEvent(createEventRequest), Times.Once());
        _mockRepository.Verify(r => r.Add(It.IsAny<Event>()), Times.Never());

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void Update_EndAtBeforeStartAt_ShouldThrowDomainValidationException()
    {
        // Arrange
        Event existingEvent = _dataEvents.First();
        Guid id = existingEvent.Id;
        string paramName = nameof(Event.EndAt);
        string errorMessage = "Дата окончания события должна быть позже даты начала!";

        EventRequest eventRequest = new EventRequest()
        {
            Title = existingEvent.Title,
            StartAt = existingEvent.EndAt,
            EndAt = existingEvent.StartAt,
            Description = existingEvent.Description
        };

        _mockRepository.Setup(r => r.GetById(id)).Returns(existingEvent);

        _mockEventMapper
            .Setup(m => m.ToUpdatedEvent(existingEvent, eventRequest))
            .Throws(new DomainValidationException(errorMessage, paramName));

        // Act & Assert
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => _eventService.Update(id, eventRequest));

        _mockRepository.Verify(r => r.GetById(id), Times.Once());
        _mockEventMapper.Verify(m => m.ToUpdatedEvent(existingEvent, eventRequest), Times.Once());
        _mockRepository.Verify(r => r.Update(It.IsAny<Event>()), Times.Never());

        Assert.Equal(paramName, exception.ParamName);
        Assert.Equal(errorMessage, exception.Message);
    }

    [Fact]
    [Trait("Category", "Exceptions")]
    public void Delete_NonExistingId_ShouldThrowNotFoundException()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string errorMessage = $"Не найдено событие по {nameof(id)}: {id}";

        _mockRepository.Setup(r => r.Delete(id)).Returns(false);

        // Act & Assert
        var exception = Assert.Throws<NotFoundException>(() => _eventService.Delete(id));

        _mockRepository.Verify(r => r.Delete(id), Times.Once());

        Assert.Equal(errorMessage, exception.Message);
    }
}