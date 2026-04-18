namespace EventManager.Data.Entities;

public class Speaker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }

    // Navigation
    public ICollection<Session> Sessions { get; set; } = [];
}
