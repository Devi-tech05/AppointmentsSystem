namespace Appointments.App.Dtos;

public record DoctorDto(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Specialty
);
