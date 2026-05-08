using MediatR;

namespace Appointments.Domain.Events;

public class AppointmentUpdatedEvent : INotification
{
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public TimeSlot Slot { get; set; } = default!;
    public Location Location { get; set; } = default!;
    public string Purpose { get; set; } = string.Empty;
}
