public class Registration
{
    public int Id { get; set; }
    
    // Foreign Key for Event
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    // Foreign Key for User
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}