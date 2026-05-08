using Appointments.Domain;
using MediatR;

namespace Appointments.App.Commands;

public record CreateAppointmentCommand(
    Guid PatientId,
    Guid DoctorId,
    TimeSlot Slot,
    Location Location,
    string Purpose
) : IRequest<Appointment>;
