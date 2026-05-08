using Appointments.App.Abstractions;
using Appointments.App.Commands;
using Appointments.App.Messages;
using Appointments.Domain;
using Appointments.Domain.Events;
using MassTransit;
using MediatR;

namespace Appointments.App.Handlers;

public class CreateAppointmentHandler(
    IAppointmentDbContext context,
    IPublishEndpoint publishEndpoint,
    IPublisher publisher
) : IRequestHandler<CreateAppointmentCommand, Appointment>
{
    public async Task<Appointment> Handle(
        CreateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Slot.End <= command.Slot.Start)
            throw new ArgumentException("End time must be after start time.");

        if (string.IsNullOrWhiteSpace(command.Purpose))
            throw new ArgumentException("Purpose is required.");

        var appointment = new Appointment
        {
            AppointmentId = Guid.NewGuid(),
            PatientId     = command.PatientId,
            DoctorId      = command.DoctorId,
            Slot          = command.Slot,
            Location      = command.Location,
            Purpose       = command.Purpose
        };

        context.Appointments.Add(appointment);
        await context.SaveChangesAsync(cancellationToken);

        await publisher.Publish(new AppointmentCreatedEvent
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            AppointmentDate = appointment.Slot.Start,
            Slot = appointment.Slot,
            Location = appointment.Location,
            Purpose = appointment.Purpose
        }, cancellationToken);

        await publishEndpoint.Publish<AppointmentCreated>(new
        {
            appointment.AppointmentId,
            appointment.PatientId,
            appointment.DoctorId,
            AppointmentDate = appointment.Slot.Start,
            Timestamp       = DateTime.UtcNow,
            MessageId       = appointment.AppointmentId
        }, cancellationToken);

        return appointment;
    }
}
