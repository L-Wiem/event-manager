namespace EventManager.Data.Entities;

public enum EventStatus
{
    Draft,
    Published,
    Cancelled,
    Completed
}

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxAttendees { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;

    // Foreign keys
    public int OrganizerId { get; set; }
    public int VenueId { get; set; }

    // Navigation
    public User Organizer { get; set; } = null!;
    public Venue Venue { get; set; } = null!;
    public ICollection<Session> Sessions { get; set; } = [];
    public ICollection<Registration> Registrations { get; set; } = [];
    public ICollection<EventCategory> EventCategories { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
