using GymTracker.Business.DTOs;
using GymTracker.Persistence.Entities;
using GymTracker.Persistence.Queries;

namespace GymTracker.Business.Services;

public sealed class EjercicioService : IEjercicioService
{
    private readonly IEjercicioQueries _ejercicioQueries;

    public EjercicioService(IEjercicioQueries ejercicioQueries)
    {
        _ejercicioQueries = ejercicioQueries;
    }

    public async Task<IReadOnlyList<EjercicioDto>> ObtenerTodosAsync(CancellationToken cancellationToken)
    {
        var ejercicios = await _ejercicioQueries.ObtenerTodosAsync(cancellationToken);
        return ejercicios.Select(MapearDto).ToList();
    }

    public async Task<EjercicioDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var ejercicio = await _ejercicioQueries.ObtenerPorIdAsync(id, cancellationToken);
        return ejercicio is null ? null : MapearDto(ejercicio);
    }

    private static EjercicioDto MapearDto(Ejercicio ejercicio)
    {
        return new EjercicioDto(ejercicio.Id, ejercicio.Nombre, ejercicio.GrupoMuscular);
    }
}
