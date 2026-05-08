using Appointments.App.Abstractions;
using Appointments.App.Dtos;
using Documents.Service.Protos;
using Grpc.Net.Client;

namespace Appointments.Api.Services;

public class DocumentsService : IDocumentService
{
    private readonly string _endpoint;

    public DocumentsService(IConfiguration configuration)
    {
        _endpoint = configuration["GrpcEndpoints:DocumentService"]!;
    }

    public async Task<DocumentListDto> GetAllForPatientAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress(_endpoint);
        var grpcClient = new DocumentService.DocumentServiceClient(channel);

        var documents = await grpcClient.GetAllAsync(
            new PatientId { Id = patientId.ToString() },
            cancellationToken: cancellationToken);

        var docs = documents.Documents
            .Select(d => new DocumentDto(d.Id, d.PatientId, d.Name))
            .ToList();

        return new DocumentListDto(docs);
    }
}
