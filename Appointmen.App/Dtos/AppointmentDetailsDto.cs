namespace Appointments.App.Dtos;

public record AppointmentDetailsDto(
    Guid AppointmentId,
    PatientDto Patient,
    DoctorDto Doctor,
    DateTime StartTime,
    DateTime EndTime,
    string RoomNumber,
    string Building,
    DocumentListDto Documents
);
