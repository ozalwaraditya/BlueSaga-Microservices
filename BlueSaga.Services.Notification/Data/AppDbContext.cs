using BlueSaga.Services.Notification.Model;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.Notification.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<EventPayload> EventPayload { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
