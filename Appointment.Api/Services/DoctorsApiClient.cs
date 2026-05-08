using Appointments.App.Abstractions;
using Appointments.App.Dtos;

namespace Appointments.Api.Services;

public class DoctorsApiClient : IDoctorsApiClient
{
    private readonly HttpClient _httpClient;

    public DoctorsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DoctorDto> GetDoctorAsync(Guid doctorId)
    {
        var response = await _httpClient.GetAsync($"/api/doctors/{doctorId}");
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<DoctorDto>())!;
    }
}
