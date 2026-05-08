using Appointments.App.Dtos;
using MediatR;

namespace Appointments.App.Queries;

public record GetAppointmentsByPatientQuery(Guid PatientId)
    : IRequest<IEnumerable<AppointmentByPatientIdDto>>;
