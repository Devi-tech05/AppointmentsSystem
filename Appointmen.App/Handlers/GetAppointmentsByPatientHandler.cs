using Appointments.App.Abstractions;
using Appointments.App.Dtos;
using Appointments.App.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Appointments.App.Handlers;

public class GetAppointmentsByPatientHandler(
    IAppointmentDbContext context,
    IDoctorsApiClient doctorsApiClient
) : IRequestHandler<GetAppointmentsByPatientQuery, IEnumerable<AppointmentByPatientIdDto>>
{
    public async Task<IEnumerable<AppointmentByPatientIdDto>> Handle(
        GetAppointmentsByPatientQuery query,
        CancellationToken cancellationToken)
    {
        var appointments = await context.Appointments
            .AsNoTracking()
            .Where(a => a.PatientId == query.PatientId)
            .Select(a => new
            {
                a.AppointmentId,
                a.DoctorId,
                a.Slot.Start
            })
            .ToListAsync(cancellationToken);

        if (!appointments.Any())
            return Enumerable.Empty<AppointmentByPatientIdDto>();

        var doctorTasks = appointments.Select(async a =>
        {
            var doctor = await doctorsApiClient.GetDoctorAsync(a.DoctorId);
            return new AppointmentByPatientIdDto(
                a.AppointmentId,
                doctor.LastName,
                a.Start
            );
        });

        return await Task.WhenAll(doctorTasks);
    }
}
