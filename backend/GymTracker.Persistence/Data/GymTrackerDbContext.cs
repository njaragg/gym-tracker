using System;
using System.Collections.Generic;
using GymTracker.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Persistence.Data;

public partial class GymTrackerDbContext : DbContext
{
    public GymTrackerDbContext(DbContextOptions<GymTrackerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DiasRutina> DiasRutinas { get; set; }

    public virtual DbSet<Ejercicio> Ejercicios { get; set; }

    public virtual DbSet<EjerciciosDiaRutina> EjerciciosDiaRutinas { get; set; }

    public virtual DbSet<Rutina> Rutinas { get; set; }

    public virtual DbSet<SeriesEntrenamiento> SeriesEntrenamientos { get; set; }

    public virtual DbSet<SesionesEntrenamiento> SesionesEntrenamientos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DiasRutina>(entity =>
        {
            entity.ToTable("DiasRutina");

            entity.HasIndex(e => new { e.RutinaId, e.NumeroDia }, "UQ_DiasRutina_RutinaId_NumeroDia").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(120);

            entity.HasOne(d => d.Rutina).WithMany(p => p.DiasRutinas).HasForeignKey(d => d.RutinaId);
        });

        modelBuilder.Entity<Ejercicio>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Ejercicios_Nombre").IsUnique();

            entity.Property(e => e.GrupoMuscular).HasMaxLength(60);
            entity.Property(e => e.Nombre).HasMaxLength(120);
        });

        modelBuilder.Entity<EjerciciosDiaRutina>(entity =>
        {
            entity.ToTable("EjerciciosDiaRutina");

            entity.HasIndex(e => e.EjercicioId, "IX_EjerciciosDiaRutina_EjercicioId");

            entity.HasIndex(e => new { e.DiaRutinaId, e.EjercicioId }, "UQ_EjerciciosDiaRutina_DiaRutinaId_EjercicioId").IsUnique();

            entity.HasIndex(e => new { e.DiaRutinaId, e.OrdenEjercicio }, "UQ_EjerciciosDiaRutina_DiaRutinaId_OrdenEjercicio").IsUnique();

            entity.HasOne(d => d.DiaRutina).WithMany(p => p.EjerciciosDiaRutinas).HasForeignKey(d => d.DiaRutinaId);

            entity.HasOne(d => d.Ejercicio).WithMany(p => p.EjerciciosDiaRutinas)
                .HasForeignKey(d => d.EjercicioId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Rutina>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Rutinas_Nombre").IsUnique();

            entity.Property(e => e.FechaCreacionUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Rutinas_FechaCreacionUtc");
            entity.Property(e => e.Nombre).HasMaxLength(120);
        });

        modelBuilder.Entity<SeriesEntrenamiento>(entity =>
        {
            entity.ToTable("SeriesEntrenamiento");

            entity.HasIndex(e => e.EjercicioId, "IX_SeriesEntrenamiento_EjercicioId");

            entity.HasIndex(e => new { e.SesionEntrenamientoId, e.EjercicioId, e.NumeroSerie }, "UQ_SeriesEntrenamiento_SesionEntrenamientoId_EjercicioId_NumeroSerie").IsUnique();

            entity.Property(e => e.PesoKg).HasColumnType("decimal(7, 3)");

            entity.HasOne(d => d.Ejercicio).WithMany(p => p.SeriesEntrenamientos)
                .HasForeignKey(d => d.EjercicioId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SesionEntrenamiento).WithMany(p => p.SeriesEntrenamientos).HasForeignKey(d => d.SesionEntrenamientoId);
        });

        modelBuilder.Entity<SesionesEntrenamiento>(entity =>
        {
            entity.ToTable("SesionesEntrenamiento");

            entity.HasIndex(e => new { e.DiaRutinaId, e.FechaFinalizacionUtc, e.Id }, "IX_SesionesEntrenamiento_DiaRutinaId_FechaFinalizacionUtc_Id").IsDescending(false, true, true);

            entity.Property(e => e.FechaFinalizacionUtc).HasPrecision(0);
            entity.Property(e => e.FechaInicioUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SesionesEntrenamiento_FechaInicioUtc");

            entity.HasOne(d => d.DiaRutina).WithMany(p => p.SesionesEntrenamientos)
                .HasForeignKey(d => d.DiaRutinaId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
