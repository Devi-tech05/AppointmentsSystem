using MediatR;

namespace Appointments.App.Commands;

public record DeleteAppointmentCommand(Guid AppointmentId) : IRequest<bool>;
