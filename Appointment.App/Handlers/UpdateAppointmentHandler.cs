using Appointments.App.Abstractions;
using Appointments.App.Commands;
using Appointments.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Handlers;

public class UpdateAppointmentHandler(
    IAppointmentDbContext context,
    IPublisher publisher
) : IRequestHandler<UpdateAppointmentCommand, bool>
{
    public async Task<bool> Handle(
        UpdateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == command.AppointmentId, cancellationToken);

        if (appointment is null) return false;

        appointment.Reschedule(command.Slot);
        appointment.ChangePurpose(command.Purpose);
        appointment.Location = command.Location;

        try
        {
            await context.SaveChangesAsync(cancellationToken);

            await publisher.Publish(new AppointmentUpdatedEvent
            {
                AppointmentId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                Slot = appointment.Slot,
                Location = appointment.Location,
                Purpose = appointment.Purpose
            }, cancellationToken);

            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}
