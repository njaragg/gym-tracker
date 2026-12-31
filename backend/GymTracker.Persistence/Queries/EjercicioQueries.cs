using GymTracker.Persistence.Data;
using GymTracker.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Persistence.Queries;

public sealed class EjercicioQueries : IEjercicioQueries
{
    private readonly GymTrackerDbContext _dbContext;

    public EjercicioQueries(GymTrackerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Ejercicio>> ObtenerTodosAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Ejercicios
            .AsNoTracking()
            .OrderBy(ejercicio => ejercicio.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ejercicio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Ejercicios
            .AsNoTracking()
            .SingleOrDefaultAsync(ejercicio => ejercicio.Id == id, cancellationToken);
    }
}
