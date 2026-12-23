using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;

namespace EventTicketingService.Api.Repositories;

internal sealed class BookingRepository : IBookingRepository
{
    private readonly Lock _lock = new Lock();
    private readonly List<Booking> _bookings = [];

    public Booking? GetById(Guid id)
    {
        lock (_lock)
            return _bookings.Find(item => item.Id == id);
    }

    public bool TryGetPending(out Booking? booking)
    {
        lock (_lock)
            booking = _bookings.FirstOrDefault(item => item.Status == BookingStatus.Pending);

        return booking != null;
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

    public bool Update(Booking booking)
    {
        bool result = false;

        lock (_lock)
        {
            int index = _bookings.FindIndex(item => item.Id == booking.Id);

            if (index != -1)
            {
                _bookings[index] = booking;
                result = true;
            }
        }

        return result;
    }
}