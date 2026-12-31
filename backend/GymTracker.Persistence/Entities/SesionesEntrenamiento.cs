using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class SesionesEntrenamiento
{
    public int Id { get; set; }

    public int DiaRutinaId { get; set; }

    public DateTimeOffset FechaInicioUtc { get; set; }

    public DateTimeOffset? FechaFinalizacionUtc { get; set; }

    public virtual DiasRutina DiaRutina { get; set; } = null!;

    public virtual ICollection<SeriesEntrenamiento> SeriesEntrenamientos { get; set; } = new List<SeriesEntrenamiento>();
}
