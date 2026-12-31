using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class Ejercicio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? GrupoMuscular { get; set; }

    public virtual ICollection<EjerciciosDiaRutina> EjerciciosDiaRutinas { get; set; } = new List<EjerciciosDiaRutina>();

    public virtual ICollection<SeriesEntrenamiento> SeriesEntrenamientos { get; set; } = new List<SeriesEntrenamiento>();
}
