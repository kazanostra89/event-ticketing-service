namespace EventTicketingService.Api.Models;

/// <summary>Статус брони</summary>
public enum BookingStatus
{
    /// <summary>Создана, ожидает обработки</summary>
    Pending = 0,

    /// <summary>Подтверждена</summary>
    Confirmed,

    /// <summary>Отклонена</summary>
    Rejected
}