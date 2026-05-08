using Appointments.Domain;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Abstractions;

public interface IAppointmentDbContext
{
    DbSet<AppointmentDto> Appointments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
