using Appointments.App.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Abstractions;

public interface IEventStoreDbContext
{
    DbSet<EventEntity> Events { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
