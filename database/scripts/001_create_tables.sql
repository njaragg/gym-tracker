/*
Gym Tracker - Database First
Versión: 001
Descripción: Crea las seis tablas iniciales del entrenamiento.
Convención: tablas en plural, PascalCase sin tildes, Id como clave
primaria, claves foráneas con el nombre de la entidad seguido de Id.
Ejecutar sobre el esquema inicial vacío; no es una migración
de versiones anteriores.
*/

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY

    BEGIN TRANSACTION;

    -- Ejercicios
    IF OBJECT_ID(N'dbo.Ejercicios', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Ejercicios
        (
            Id INT IDENTITY(1,1) NOT NULL,
            Nombre NVARCHAR(120) NOT NULL,
            GrupoMuscular NVARCHAR(60) NULL,

            CONSTRAINT PK_Ejercicios PRIMARY KEY (Id),
            CONSTRAINT UQ_Ejercicios_Nombre UNIQUE (Nombre)
        );
    END;

    -- Rutinas
    IF OBJECT_ID(N'dbo.Rutinas', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Rutinas
        (
            Id INT IDENTITY(1,1) NOT NULL,
            Nombre NVARCHAR(120) NOT NULL,

            FechaCreacionUtc DATETIMEOFFSET(0) NOT NULL
                CONSTRAINT DF_Rutinas_FechaCreacionUtc
                DEFAULT (SYSUTCDATETIME()),

            CONSTRAINT PK_Rutinas PRIMARY KEY (Id),
            CONSTRAINT UQ_Rutinas_Nombre UNIQUE (Nombre)
        );
    END;

    -- DiasRutina
    IF OBJECT_ID(N'dbo.DiasRutina', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.DiasRutina
        (
            Id INT IDENTITY(1,1) NOT NULL,
            RutinaId INT NOT NULL,
            NumeroDia TINYINT NOT NULL,
            Nombre NVARCHAR(120) NOT NULL,

            CONSTRAINT PK_DiasRutina PRIMARY KEY (Id),

            CONSTRAINT FK_DiasRutina_Rutinas_RutinaId
                FOREIGN KEY (RutinaId)
                REFERENCES dbo.Rutinas(Id)
                ON DELETE CASCADE,

            CONSTRAINT CK_DiasRutina_NumeroDia
                CHECK (NumeroDia BETWEEN 1 AND 7),

            CONSTRAINT UQ_DiasRutina_RutinaId_NumeroDia
                UNIQUE (RutinaId, NumeroDia)
        );
    END;

    -- EjerciciosDiaRutina
    IF OBJECT_ID(N'dbo.EjerciciosDiaRutina', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.EjerciciosDiaRutina
        (
            Id INT IDENTITY(1,1) NOT NULL,
            DiaRutinaId INT NOT NULL,
            EjercicioId INT NOT NULL,
            OrdenEjercicio TINYINT NOT NULL,
            CantidadSeriesPlanificadas TINYINT NOT NULL,

            CONSTRAINT PK_EjerciciosDiaRutina PRIMARY KEY (Id),

            CONSTRAINT FK_EjerciciosDiaRutina_DiasRutina_DiaRutinaId
                FOREIGN KEY (DiaRutinaId)
                REFERENCES dbo.DiasRutina(Id)
                ON DELETE CASCADE,

            CONSTRAINT FK_EjerciciosDiaRutina_Ejercicios_EjercicioId
                FOREIGN KEY (EjercicioId)
                REFERENCES dbo.Ejercicios(Id)
                ON DELETE NO ACTION,

            CONSTRAINT CK_EjerciciosDiaRutina_OrdenEjercicio
                CHECK (OrdenEjercicio > 0),

            CONSTRAINT CK_EjerciciosDiaRutina_CantidadSeriesPlanificadas
                CHECK (CantidadSeriesPlanificadas BETWEEN 1 AND 10),

            CONSTRAINT UQ_EjerciciosDiaRutina_DiaRutinaId_OrdenEjercicio
                UNIQUE (DiaRutinaId, OrdenEjercicio),

            CONSTRAINT UQ_EjerciciosDiaRutina_DiaRutinaId_EjercicioId
                UNIQUE (DiaRutinaId, EjercicioId)
        );
    END;

    -- SesionesEntrenamiento
    IF OBJECT_ID(N'dbo.SesionesEntrenamiento', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SesionesEntrenamiento
        (
            Id INT IDENTITY(1,1) NOT NULL,
            DiaRutinaId INT NOT NULL,

            FechaInicioUtc DATETIMEOFFSET(0) NOT NULL
                CONSTRAINT DF_SesionesEntrenamiento_FechaInicioUtc
                DEFAULT (SYSUTCDATETIME()),

            FechaFinalizacionUtc DATETIMEOFFSET(0) NULL,

            CONSTRAINT PK_SesionesEntrenamiento PRIMARY KEY (Id),

            CONSTRAINT FK_SesionesEntrenamiento_DiasRutina_DiaRutinaId
                FOREIGN KEY (DiaRutinaId)
                REFERENCES dbo.DiasRutina(Id)
                ON DELETE NO ACTION,

            CONSTRAINT CK_SesionesEntrenamiento_FechaFinalizacionUtc
                CHECK (
                    FechaFinalizacionUtc IS NULL
                    OR FechaFinalizacionUtc >= FechaInicioUtc
                )
        );
    END;

    -- SeriesEntrenamiento
    IF OBJECT_ID(N'dbo.SeriesEntrenamiento', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SeriesEntrenamiento
        (
            Id INT IDENTITY(1,1) NOT NULL,
            SesionEntrenamientoId INT NOT NULL,
            EjercicioId INT NOT NULL,
            NumeroSerie TINYINT NOT NULL,
            PesoKg DECIMAL(7,3) NOT NULL,
            Repeticiones SMALLINT NOT NULL,

            CONSTRAINT PK_SeriesEntrenamiento PRIMARY KEY (Id),

            CONSTRAINT FK_SeriesEntrenamiento_SesionesEntrenamiento_SesionEntrenamientoId
                FOREIGN KEY (SesionEntrenamientoId)
                REFERENCES dbo.SesionesEntrenamiento(Id)
                ON DELETE CASCADE,

            CONSTRAINT FK_SeriesEntrenamiento_Ejercicios_EjercicioId
                FOREIGN KEY (EjercicioId)
                REFERENCES dbo.Ejercicios(Id)
                ON DELETE NO ACTION,

            CONSTRAINT CK_SeriesEntrenamiento_NumeroSerie
                CHECK (NumeroSerie > 0),

            CONSTRAINT CK_SeriesEntrenamiento_PesoKg
                CHECK (PesoKg >= 0),

            CONSTRAINT CK_SeriesEntrenamiento_Repeticiones
                CHECK (Repeticiones BETWEEN 1 AND 100),

            CONSTRAINT UQ_SeriesEntrenamiento_SesionEntrenamientoId_EjercicioId_NumeroSerie
                UNIQUE (SesionEntrenamientoId, EjercicioId, NumeroSerie)
        );
    END;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH

    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO
