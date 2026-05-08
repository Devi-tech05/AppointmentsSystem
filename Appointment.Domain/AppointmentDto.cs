using Microsoft.EntityFrameworkCore;

namespace Appointments.Domain;

[Owned]
public record TimeSlot(DateTime Start, DateTime End);

[Owned]
public record Location(string RoomNumber, string Building);

public class AppointmentDto
{
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public required TimeSlot Slot { get; set; }
    public required Location Location { get; set; }
    public required string Purpose { get; set; }

    public void Reschedule(TimeSlot newSlot)
    {
        Slot = newSlot;
    }

    public void ChangePurpose(string newPurpose)
    {
        Purpose = newPurpose;
    }
}
