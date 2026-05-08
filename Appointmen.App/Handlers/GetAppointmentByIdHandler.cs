using Appointments.App.Abstractions;
using Appointments.App.Dtos;
using Appointments.App.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Appointments.App.Handlers;

public class GetAppointmentByIdHandler(
    IEventStoreDbContext eventStoreDbContext
) : IRequestHandler<GetAppointmentByIdQuery, AppointmentDetailsDto?>
{
    public async Task<AppointmentDetailsDto?> Handle(
        GetAppointmentByIdQuery query,
        CancellationToken cancellationToken)
    {
        var latestEvent = await eventStoreDbContext.Events
            .Where(e => e.AggregateId == query.AppointmentId)
            .OrderByDescending(e => e.Version)
            .FirstOrDefaultAsync(cancellationToken);

        if (latestEvent is null)
            return null;

        return JsonSerializer.Deserialize<AppointmentDetailsDto>(latestEvent.Payload);
    }
}
