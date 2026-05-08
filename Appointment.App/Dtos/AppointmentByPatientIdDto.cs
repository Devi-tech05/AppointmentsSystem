namespace Appointments.App.Dtos;

public class AppointmentByPatientIdDto
{
    public Guid AppointmentId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public AppointmentByPatientIdDto(Guid appointmentId, string doctorName, DateTime date)
    {
        AppointmentId = appointmentId;
        DoctorName = doctorName;
        Date = date;
    }
}
