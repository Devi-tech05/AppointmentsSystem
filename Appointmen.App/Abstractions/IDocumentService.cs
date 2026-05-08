using Appointments.App.Dtos;

namespace Appointments.App.Abstractions;

public interface IDocumentService
{
    Task<DocumentListDto> GetAllForPatientAsync(Guid patientId, CancellationToken cancellationToken = default);
}
