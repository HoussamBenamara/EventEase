using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private List<Event> events = new()
    {
        new Event { Id = 1, Name = "Tech Conference", Date = DateTime.Now.AddDays(10), Location = "Casablanca" },
        new Event { Id = 2, Name = "Business Summit", Date = DateTime.Now.AddDays(20), Location = "Rabat" },
        new Event { Id = 3, Name = "Startup Meetup", Date = DateTime.Now.AddDays(30), Location = "Marrakech" }
    };

    public List<Event> GetEvents()
    {
        return events;
    }

    public Event? GetEventById(int id)
    {
        return events.FirstOrDefault(e => e.Id == id);
    }
}