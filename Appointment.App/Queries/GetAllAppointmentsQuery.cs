using Appointments.Domain;
using MediatR;

namespace Appointments.App.Queries;

public record GetAllAppointmentsQuery() : IRequest<IEnumerable<Appointment>>;
