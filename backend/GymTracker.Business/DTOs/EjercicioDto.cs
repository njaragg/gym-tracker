namespace GymTracker.Business.DTOs;

/// <summary>Datos de un ejercicio devueltos por la API.</summary>
public sealed record EjercicioDto
{
    public EjercicioDto(int id, string nombre, string? grupoMuscular)
    {
        Id = id;
        Nombre = nombre;
        GrupoMuscular = grupoMuscular;
    }

    public int Id { get; }
    public string Nombre { get; }
    public string? GrupoMuscular { get; }
}
