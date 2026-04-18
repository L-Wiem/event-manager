namespace EventManager.Data.Entities;

public class EventCategory
{
    public int EventId { get; set; }
    public int CategoryId { get; set; }

    // Navigation
    public Event Event { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
