using Appointments.App.Dtos;

namespace Appointments.App.Abstractions;

public interface IPatientsApiClient
{
    Task<PatientDto> GetPatientAsync(Guid patientId);
}
