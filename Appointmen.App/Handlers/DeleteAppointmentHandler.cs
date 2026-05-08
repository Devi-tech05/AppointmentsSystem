using Appointments.App.Abstractions;
using Appointments.App.Commands;
using MediatR;

namespace Appointments.App.Handlers;

public class DeleteAppointmentHandler(
    IAppointmentDbContext context
) : IRequestHandler<DeleteAppointmentCommand, bool>
{
    public async Task<bool> Handle(
        DeleteAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FindAsync([command.AppointmentId], cancellationToken);

        if (appointment is null)
            return false;

        context.Appointments.Remove(appointment);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
