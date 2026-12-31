using GymTracker.Persistence.Entities;

namespace GymTracker.Persistence.Queries;

public interface IEjercicioQueries
{
    Task<IReadOnlyList<Ejercicio>> ObtenerTodosAsync(CancellationToken cancellationToken);

    Task<Ejercicio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
}
