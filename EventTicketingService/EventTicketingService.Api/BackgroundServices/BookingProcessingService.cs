using EventTicketingService.Api.Models;
using EventTicketingService.Api.Repositories.Interfaces;

namespace EventTicketingService.Api.BackgroundServices;

internal sealed class BookingProcessingService : BackgroundService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<BookingProcessingService> _logger;

    public BookingProcessingService(IBookingRepository bookingRepository, ILogger<BookingProcessingService> logger)
    {
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_bookingRepository.TryGetPending(out Booking? booking))
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

                    Booking updatedBooking = booking!.ChangeStatus(BookingStatus.Confirmed);

                    if (!_bookingRepository.Update(updatedBooking))
                        _logger.LogWarning("Не найдена бронь по id: {BookingId}", updatedBooking.Id);
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обработке брони!");
            }
        }
    }
}