using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class Rutina
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTimeOffset FechaCreacionUtc { get; set; }

    public virtual ICollection<DiasRutina> DiasRutinas { get; set; } = new List<DiasRutina>();
}
