using AppointmentsApi.HealthcareDashboard.Services;
using HealthcareDashboard;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var apiEndpoints = builder.Configuration.GetSection("ApiEndpoints");

builder.Services.AddHttpClient<PatientServiceClient>(client =>
{
    var url = apiEndpoints["PatientsApi"]
        ?? throw new InvalidOperationException("Missing config: ApiEndpoints:PatientsApi");

    client.BaseAddress = new Uri(url);
});

await builder.Build().RunAsync();
