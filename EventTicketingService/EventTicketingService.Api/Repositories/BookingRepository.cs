using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;

namespace EventTicketingService.Api.Repositories;

internal sealed class BookingRepository : IBookingRepository
{
    private readonly Lock _lock = new Lock();
    private readonly List<Booking> _bookings = [];

    public Booking? GetById(Guid bookingId)
    {
        lock (_lock)
            return _bookings.FirstOrDefault(item => item.Id == bookingId);
    }

    public bool Add(Booking booking)
    {
        bool result = false;

        lock (_lock)
        {
            Booking? existingBooking = _bookings.Find(item => item.Id == booking.Id);

            if (existingBooking == null)
            {
                _bookings.Add(booking);
                result = true;
            }
        }

        return result;
    }

}