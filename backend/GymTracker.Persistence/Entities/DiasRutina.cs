using System;
using System.Collections.Generic;

namespace GymTracker.Persistence.Entities;

public partial class DiasRutina
{
    public int Id { get; set; }

    public int RutinaId { get; set; }

    public byte NumeroDia { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<EjerciciosDiaRutina> EjerciciosDiaRutinas { get; set; } = new List<EjerciciosDiaRutina>();

    public virtual Rutina Rutina { get; set; } = null!;

    public virtual ICollection<SesionesEntrenamiento> SesionesEntrenamientos { get; set; } = new List<SesionesEntrenamiento>();
}
