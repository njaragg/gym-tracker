using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class SeriesEntrenamiento
{
    public int Id { get; set; }

    public int SesionEntrenamientoId { get; set; }

    public int EjercicioId { get; set; }

    public byte NumeroSerie { get; set; }

    public decimal PesoKg { get; set; }

    public short Repeticiones { get; set; }

    public virtual Ejercicio Ejercicio { get; set; } = null!;

    public virtual SesionesEntrenamiento SesionEntrenamiento { get; set; } = null!;
}
