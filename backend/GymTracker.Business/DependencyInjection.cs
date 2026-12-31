using GymTracker.Business.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GymTracker.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        return services.AddScoped<IEjercicioService, EjercicioService>();
    }
}
