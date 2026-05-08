using Appointments.Domain;
using Appointments.App.Abstractions;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Appointments.Api.Persistence;

public class AppointmentContext : DbContext, IAppointmentDbContext
{
    public AppointmentContext(DbContextOptions<AppointmentContext> options)
        : base(options)
    {
    }

    public DbSet<AppointmentDto> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        base.OnModelCreating(modelBuilder);
    }
}
