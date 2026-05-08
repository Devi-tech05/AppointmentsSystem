using Appointments.Api.Consumers;
using Appointments.Api.Persistence;
using Appointments.Api.Services;
using Appointments.App.Abstractions;
using Appointments.App.Commands;
using MassTransit;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<EventStoreDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("EventStoreConnection")));

        builder.Services.AddScoped<IEventStoreDbContext>(provider =>
            provider.GetRequiredService<EventStoreDbContext>());

        builder.Services.AddDbContext<AppointmentContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IAppointmentDbContext>(provider =>
            provider.GetRequiredService<AppointmentContext>());

        builder.Services.AddHttpClient<IPatientsApiClient, PatientsApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiEndpoints:PatientsApi"]!);
        });

        builder.Services.AddHttpClient<IDoctorsApiClient, DoctorsApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiEndpoints:DoctorsApi"]!);
        });

        builder.Services.AddMassTransit(x =>
        {
            x.AddConsumer<AppointmentCreatedConsumer>();

            x.AddEntityFrameworkOutbox<AppointmentContext>(o =>
            {
                o.UseSqlite();
                o.UseBusOutbox();
                o.QueryDelay = TimeSpan.FromSeconds(1);
            });

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("localhost", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                cfg.ReceiveEndpoint("appointment_created_queue", e =>
                {
                    e.PrefetchCount = 1;
                    e.UseConcurrencyLimit(1);
                    e.ConfigureConsumer<AppointmentCreatedConsumer>(context);
                });
            });
        });

        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateAppointmentCommand).Assembly));

        builder.Services.AddTransient<IEmailService, EmailService>();
        builder.Services.AddTransient<IDocumentService, DocumentsService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
