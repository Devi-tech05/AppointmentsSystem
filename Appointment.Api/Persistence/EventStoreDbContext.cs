using Appointment.App.Abstractions;
using Appointment.App.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Api.Persistence;

public class EventStoreDbContext(DbContextOptions<EventStoreDbContext> options)
    : DbContext(options), IEventStoreDbContext
{
    public DbSet<EventEntity> Events => Set<EventEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventEntity>().ToTable("appointment_events");

        modelBuilder.Entity<EventEntity>()
            .HasIndex(e => new { e.AggregateId, e.EventTimestamp });

        modelBuilder.Entity<EventEntity>()
            .HasIndex(e => new { e.AggregateId, e.Version })
            .IsUnique();
    }
}
