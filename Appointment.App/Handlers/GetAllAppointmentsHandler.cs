using Appointments.App.Abstractions;
using Appointments.App.Queries;
using Appointments.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Handlers;

public class GetAllAppointmentsHandler(
    IAppointmentDbContext context
) : IRequestHandler<GetAllAppointmentsQuery, IEnumerable<Appointment>>
{
    public async Task<IEnumerable<Appointment>> Handle(
        GetAllAppointmentsQuery query,
        CancellationToken cancellationToken)
    {
        return await context.Appointments
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
