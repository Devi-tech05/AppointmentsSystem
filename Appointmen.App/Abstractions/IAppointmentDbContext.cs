using Appointments.Domain;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Abstractions;

public interface IAppointmentDbContext
{
    DbSet<Appointment> Appointments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
