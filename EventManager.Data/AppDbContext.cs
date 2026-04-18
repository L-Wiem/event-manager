using Microsoft.EntityFrameworkCore;
using EventManager.Data.Entities; // Adjust this to match your folder name

namespace EventManager.Data;

public class AppDbContext : DbContext
{
    // The constructor allows us to pass the Connection String from Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // These are your 3 mandatory tables
    public DbSet<Event> Events { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Registration> Registrations { get; set; }
}
