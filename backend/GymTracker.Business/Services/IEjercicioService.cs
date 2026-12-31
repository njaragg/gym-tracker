using GymTracker.Business.DTOs;

namespace GymTracker.Business.Services;

public interface IEjercicioService
{
    Task<IReadOnlyList<EjercicioDto>> ObtenerTodosAsync(CancellationToken cancellationToken);

    Task<EjercicioDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
}
