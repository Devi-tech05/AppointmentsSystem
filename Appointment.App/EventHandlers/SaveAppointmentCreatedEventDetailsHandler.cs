using Appointments.App.Abstractions;
using Appointments.App.Dtos;
using Appointments.App.Persistence;
using Appointments.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Appointments.App.EventHandlers;

public class SaveAppointmentCreatedEventDetailsHandler(
    IEventStoreDbContext eventStoreDbContext,
    IPatientsApiClient patientsApiClient,
    IDoctorsApiClient doctorsApiClient,
    IDocumentService documentService
) : INotificationHandler<AppointmentCreatedEvent>
{
    public async Task Handle(
        AppointmentCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        var patientTask = patientsApiClient.GetPatientAsync(notification.PatientId);
        var doctorTask = doctorsApiClient.GetDoctorAsync(notification.DoctorId);

        await Task.WhenAll(patientTask, doctorTask);

        var patient = patientTask.Result;
        var doctor = doctorTask.Result;

        var documents = await documentService.GetAllForPatientAsync(notification.PatientId, cancellationToken);

        var appointmentDetails = new AppointmentDetailsDto(
            notification.AppointmentId,
            patient,
            doctor,
            notification.Slot.Start,
            notification.Slot.End,
            notification.Location.RoomNumber,
            notification.Location.Building,
            documents
        );

        var currentVersion = await eventStoreDbContext.Events
            .Where(e => e.AggregateId == notification.AppointmentId)
            .MaxAsync(e => (int?)e.Version, cancellationToken) ?? 0;

        var @event = new EventEntity
        {
            EventId = Guid.NewGuid(),
            AggregateId = notification.AppointmentId,
            EventType = nameof(AppointmentCreatedEvent),
            EventTimestamp = DateTime.UtcNow,
            Version = currentVersion + 1,
            Payload = JsonSerializer.Serialize(appointmentDetails)
        };

        eventStoreDbContext.Events.Add(@event);
        await eventStoreDbContext.SaveChangesAsync(cancellationToken);
    }
}
