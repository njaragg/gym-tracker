/*
Gym Tracker - Database First
Versión: 003
Descripción: Obtiene la última sesión de entrenamiento completada
para un día de la rutina.
*/

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerUltimaSesionPorDiaRutina
    @DiaRutinaId INT
AS
BEGIN

    SET NOCOUNT ON;

    DECLARE @SesionEntrenamientoId INT;

    -- Obtener la última sesión completada
    SELECT TOP (1)
        @SesionEntrenamientoId = se.Id
    FROM dbo.SesionesEntrenamiento AS se
    WHERE se.DiaRutinaId = @DiaRutinaId
      AND se.FechaFinalizacionUtc IS NOT NULL
    ORDER BY
        se.FechaFinalizacionUtc DESC,
        se.Id DESC;

    -- Obtener los ejercicios y series de la sesión
    SELECT
        se.Id AS SesionEntrenamientoId,
        se.DiaRutinaId,
        se.FechaInicioUtc,
        se.FechaFinalizacionUtc,
        ser.Id AS SerieEntrenamientoId,
        ser.EjercicioId,
        e.Nombre AS NombreEjercicio,
        ser.NumeroSerie,
        ser.PesoKg,
        ser.Repeticiones
    FROM dbo.SesionesEntrenamiento AS se
    LEFT JOIN dbo.SeriesEntrenamiento AS ser
        ON ser.SesionEntrenamientoId = se.Id
    LEFT JOIN dbo.Ejercicios AS e
        ON e.Id = ser.EjercicioId
    WHERE se.Id = @SesionEntrenamientoId
    ORDER BY
        e.Nombre,
        ser.NumeroSerie,
        ser.Id;

END;
GO
