using EventTicketingService.Api.DTOs.Response;
using EventTicketingService.Api.Models;
using EventTicketingService.Api.Services.Interfaces;

namespace EventTicketingService.Api.Services;

internal sealed class BookingMapper : IBookingMapper
{
    public BookingResponse ToBookingResponse(Booking booking)
        => new BookingResponse(booking.Id, booking.EventId, booking.Status, booking.CreatedAt, booking.ProcessedAt);
}