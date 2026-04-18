namespace EventManager.Data.Entities;

public class Session
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    // Foreign keys
    public int EventId { get; set; }
    public int SpeakerId { get; set; }

    // Navigation
    public Event Event { get; set; } = null!;
    public Speaker Speaker { get; set; } = null!;
}
