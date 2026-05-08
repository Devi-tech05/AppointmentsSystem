using MediatR;

namespace Appointments.Domain.Events;

public class AppointmentCreatedEvent : INotification
{
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public TimeSlot Slot { get; set; } = default!;
    public Location Location { get; set; } = default!;
    public string Purpose { get; set; } = string.Empty;
}
