namespace EventManager.Data.Entities;

public enum NotificationType
{
    EventPublished,
    RegistrationConfirmed,
    WaitlistPromotion,
    EventCancelled
}

public class Notification
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public int EventId { get; set; }

    // Navigation
    public Event Event { get; set; } = null!;
}
