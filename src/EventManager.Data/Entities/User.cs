namespace EventManager.Data.Entities;

public enum UserRole
{
    Attendee,
    Organizer,
    Admin
}

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Attendee;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Event> OrganizedEvents { get; set; } = [];
    public ICollection<Registration> Registrations { get; set; } = [];
}
