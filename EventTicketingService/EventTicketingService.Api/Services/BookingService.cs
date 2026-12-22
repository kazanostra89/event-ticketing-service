using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Exceptions;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal sealed class BookingService : IBookingService
{
    private readonly IBookingMapper _mapper;
    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingMapper mapper, IEventRepository eventRepository, IBookingRepository bookingRepository)
    {
        _mapper = mapper;
        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
    }

    public Task<BookingResponse> GetBookingByIdAsync(Guid id, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        Booking existingBooking = _bookingRepository.GetById(id)
            ?? throw new NotFoundException($"Не найдена бронь по {nameof(id)}: {id}");

        BookingResponse response = _mapper.ToBookingResponse(existingBooking);

        return Task.FromResult(response);
    }

    public Task<BookingResponse> CreateBookingAsync(Guid eventId, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        Event? existingEvent = _eventRepository.GetById(eventId)
            ?? throw new NotFoundException($"Не найдено событие по {nameof(eventId)}: {eventId}");

        Booking booking = new Booking(eventId);

        if (!_bookingRepository.Add(booking))
            throw new InvalidOperationException("Бронь не была создана!");

        BookingResponse response = _mapper.ToBookingResponse(booking);

        return Task.FromResult(response);
    }
}