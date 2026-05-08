using Appointments.App.Dtos;
using MediatR;

namespace Appointments.App.Queries;

public record GetAppointmentByIdQuery(Guid AppointmentId) : IRequest<AppointmentDetailsDto?>;
