using System.Collections.Concurrent;
using Appointments.App.Abstractions;
using Appointments.App.Messages;
using MassTransit;

namespace Appointments.Api.Consumers;

public class AppointmentCreatedConsumer(
    IEmailService _emailService,
    IPatientsApiClient patientsApiClient,
    IDoctorsApiClient doctorsApiClient
) : IConsumer<AppointmentCreated>
{
    private static readonly ConcurrentDictionary<Guid, DateTime> LastProcessedTimestamps = new();
    private static readonly ConcurrentDictionary<Guid, bool> ProcessedMessageIds = new();

    public async Task Consume(ConsumeContext<AppointmentCreated> context)
    {
        var message = context.Message;

        if (ProcessedMessageIds.ContainsKey(message.MessageId))
        {
            Console.WriteLine($"Duplicate message detected: {message.MessageId}. Ignoring.");
            return;
        }

        var lastTimestamp = LastProcessedTimestamps.GetOrAdd(message.AppointmentId, DateTime.MinValue);

        if (message.Timestamp > lastTimestamp)
        {
            Console.WriteLine($"Retrieve Doctor details");
            var doctor = await doctorsApiClient.GetDoctorAsync(message.DoctorId);

            Console.WriteLine($"Retrieve patient details");
            Console.WriteLine($"Send Email to patient ");
            var patient = await patientsApiClient.GetPatientAsync(message.PatientId);

            var emailContent = $"Dear {patient.FirstName} {patient.LastName},\n\n" +
                              $"Your appointment with Dr. {doctor.FirstName} {doctor.LastName} is confirmed for {message.AppointmentDate}.\n\n" +
                              "Best regards,\nHealthCare Management System";

            await _emailService.SendEmailAsync(patient.Email, "Appointment Confirmation", emailContent);

            ProcessedMessageIds[message.MessageId] = true;
        }
    }
}
