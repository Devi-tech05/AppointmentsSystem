using Appointment.App.Abstractions;
using Appointment.App.Dtos;

namespace Appointment.Api.Services;

public class PatientsApiClient : IPatientsApiClient
{
    private readonly HttpClient _httpClient;

    public PatientsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PatientDto> GetPatientAsync(Guid patientId)
    {
        var response = await _httpClient.GetAsync($"/api/patients/{patientId}");
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PatientDto>())!;
    }
}
