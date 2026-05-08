using Appointments.Domain;
using MediatR;

namespace Appointments.App.Commands;

public record UpdateAppointmentCommand(
    Guid AppointmentId,
    TimeSlot Slot,
    Location Location,
    string Purpose
) : IRequest<bool>;
