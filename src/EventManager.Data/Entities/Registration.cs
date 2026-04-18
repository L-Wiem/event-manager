namespace EventManager.Data.Entities;

public enum RegistrationStatus
{
    Pending,
    Confirmed,
    Cancelled,
    WaitListed
}

public class Registration
{
    public int Id { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;

    // Foreign keys
    public int UserId { get; set; }
    public int EventId { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Event Event { get; set; } = null!;
}
