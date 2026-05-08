namespace Appointments.App.Dtos;

public record DocumentDto(string Id, string PatientId, string Name);

public record DocumentListDto(IReadOnlyList<DocumentDto> Documents);
