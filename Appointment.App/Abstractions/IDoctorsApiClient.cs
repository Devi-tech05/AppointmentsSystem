using Appointments.App.Dtos;

namespace Appointments.App.Abstractions;

public interface IDoctorsApiClient
{
    Task<DoctorDto> GetDoctorAsync(Guid doctorId);
}
