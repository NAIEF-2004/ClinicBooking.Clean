using ClinicBooking.Application.Interfaces.Services;
using ClinicBooking.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAppointmentsService, AppointmentsService>();
        services.AddScoped<IDoctorsService, DoctorsService>();
        services.AddScoped<IPatientsService, PatientsService>();
        return services;
    }
}

