using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class EjerciciosDiaRutina
{
    public int Id { get; set; }

    public int DiaRutinaId { get; set; }

    public int EjercicioId { get; set; }

    public byte OrdenEjercicio { get; set; }

    public byte CantidadSeriesPlanificadas { get; set; }

    public virtual DiasRutina DiaRutina { get; set; } = null!;

    public virtual Ejercicio Ejercicio { get; set; } = null!;
}
