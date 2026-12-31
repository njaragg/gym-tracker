using GymTracker.Persistence.Data;
using GymTracker.Persistence.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GymTracker.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'GymTrackerDb' is not configured. Set it in appsettings or in the ConnectionStrings__GymTrackerDb environment variable."
            );
        }

        services.AddDbContext<GymTrackerDbContext>(options => options.UseSqlServer(connectionString));
        return services.AddScoped<IEjercicioQueries, EjercicioQueries>();
    }
}
