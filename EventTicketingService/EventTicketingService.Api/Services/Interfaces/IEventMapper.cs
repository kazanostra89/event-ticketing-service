using System.Security.Cryptography;
using EventTicketingService.Api.DTOs;
using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.Services.Interfaces;

public interface IEventMapper
{
    Event ToEvent(EventRequest requestEvent);
    EventResponse ToResponseEvent(Event eventItem);
    void UpdateEventByEventRequest(Event eventItem, EventRequest eventRequest);
}