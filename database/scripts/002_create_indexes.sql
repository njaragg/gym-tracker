/*
Gym Tracker - Database First
Versión: 002
Descripción: Crea índices para consultar las rutinas
y el historial de entrenamiento.
Los nombres de los índices identifican la tabla y sus columnas.
*/

SET XACT_ABORT ON;

BEGIN TRY

    BEGIN TRANSACTION;

    -- EjerciciosDiaRutina
    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE name = N'IX_EjerciciosDiaRutina_EjercicioId'
          AND object_id = OBJECT_ID(N'dbo.EjerciciosDiaRutina')
    )
    BEGIN
        CREATE INDEX IX_EjerciciosDiaRutina_EjercicioId
            ON dbo.EjerciciosDiaRutina(EjercicioId);
    END;

    -- SesionesEntrenamiento
    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE name = N'IX_SesionesEntrenamiento_DiaRutinaId_FechaFinalizacionUtc_Id'
          AND object_id = OBJECT_ID(N'dbo.SesionesEntrenamiento')
    )
    BEGIN
        CREATE INDEX IX_SesionesEntrenamiento_DiaRutinaId_FechaFinalizacionUtc_Id
            ON dbo.SesionesEntrenamiento(
                DiaRutinaId,
                FechaFinalizacionUtc DESC,
                Id DESC
            );
    END;

    -- SeriesEntrenamiento
    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE name = N'IX_SeriesEntrenamiento_EjercicioId'
          AND object_id = OBJECT_ID(N'dbo.SeriesEntrenamiento')
    )
    BEGIN
        CREATE INDEX IX_SeriesEntrenamiento_EjercicioId
            ON dbo.SeriesEntrenamiento(EjercicioId);
    END;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH

    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO
