using Appointments.App.Abstractions;
using Appointments.Domain;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Appointments.Api.Persistence;

public class AppointmentContext : DbContext, IAppointmentDbContext
{
    public AppointmentContext(DbContextOptions<AppointmentContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        base.OnModelCreating(modelBuilder);
    }
}
