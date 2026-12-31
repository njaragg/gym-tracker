# Gym Tracker

Aplicación web de seguimiento de entrenamientos, orientada al registro de rutinas, ejercicios, series, repeticiones y progresión de cargas.

El proyecto busca aplicar buenas prácticas de desarrollo Full Stack y profundizar en .NET, SQL Server y servicios cloud de Microsoft Azure.

## Funcionalidades del MVP

- Gestión de rutinas y días de entrenamiento.
- Registro de ejercicios, series, peso y repeticiones.
- Consulta del rendimiento de sesiones anteriores.
- Cronómetro de descanso entre series de 2:30 minutos.
- Notificación al finalizar el descanso.
- Interfaz responsiva para dispositivos móviles.

## Stack tecnológico

| Componente | Tecnología |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Base de datos | Azure SQL Database Serverless |
| ORM | Entity Framework Core (Database First) |
| Documentación de API | OpenAPI y Scalar |
| Frontend | React, Next.js y TypeScript (planificado) |
| Cloud | Microsoft Azure |
| Control de versiones | Git y GitHub |

## Servicios de Azure

- Azure SQL Database.
- Microsoft Entra ID.
- Azure App Service (planificado).
- Azure Blob Storage (planificado).
- Azure Functions — Blob Trigger (planificado).

## Instalación y ejecución local

### 1. Instalar .NET 10 SDK

En Windows, ejecutar desde PowerShell:

```powershell
winget install --id Microsoft.DotNet.SDK.10 --exact
```

Reiniciar la terminal y verificar la instalación:

```bash
dotnet --version
```

Para Linux y macOS, consultar la [descarga oficial de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

### 2. Clonar el repositorio

```bash
git clone https://github.com/njaragg/gym-tracker.git
cd gym-tracker
```

### 3. Restaurar dependencias y compilar

```bash
dotnet restore
dotnet build
```

### 4. Ejecutar el backend

```bash
dotnet run --project backend/GymTracker.Api
```

La terminal mostrará la URL local donde se encuentra ejecutándose la API.

### 5. Documentación de la API

La API utiliza OpenAPI para generar su documentación y Scalar como interfaz interactiva para visualizar y probar los endpoints.

Con el backend en ejecución, acceder a:

- [Scalar API Reference](http://localhost:5099/scalar/v1)
- [Especificación OpenAPI (JSON)](http://localhost:5099/openapi/v1.json)

Ambas herramientas están habilitadas únicamente en el ambiente de desarrollo.

La API usa la cadena de conexión `ConnectionStrings:GymTrackerDb`. En desarrollo, puedes guardarla en `backend/GymTracker.Api/appsettings.Local.json` (ignorado por Git y excluido de la publicación) o usar la variable de entorno `ConnectionStrings__GymTrackerDb`. Conserva el método de autenticación configurado para Azure SQL con Microsoft Entra.

## Arquitectura de tres capas

| Proyecto | Responsabilidad | Referencias |
|---|---|---|
| GymTracker.Api | Controladores HTTP, configuración de Azure SQL, OpenAPI/Scalar e inyección de dependencias | Business y Persistence |
| GymTracker.Business | Servicios, sus interfaces, DTOs, validaciones y mapeo de entidades a DTOs | Persistence |
| GymTracker.Persistence | Entidades y DbContext de Database First; interfaces e implementación de consultas EF Core | Ningún proyecto de la solución |

Los tres proyectos usan .NET 10. Para consultar ejercicios, el controlador llama al servicio, el servicio llama a las queries y Persistence ejecuta la consulta en Azure SQL. Las queries devuelven resultados materializados; Business los convierte a DTOs antes de que Api los serialice.

### Scaffolding de EF Core (solo cuando se necesite)

Los modelos ya están generados; no necesitas regenerarlos para compilar o ejecutar. La base de datos es la fuente del modelo.

Desde la raíz del repositorio, en PowerShell:

```powershell
dotnet tool restore
Push-Location backend/GymTracker.Api
try {
    dotnet ef dbcontext scaffold 'Name=ConnectionStrings:GymTrackerDb' Microsoft.EntityFrameworkCore.SqlServer `
        --project ../GymTracker.Persistence --startup-project . `
        --context GymTrackerDbContext --context-dir Data --output-dir Entities `
        --context-namespace GymTracker.Persistence.Data --namespace GymTracker.Persistence.Entities `
        --no-onconfiguring
}
finally {
    Pop-Location
}
```

El proyecto de inicio lee la configuración y Persistence recibe los archivos generados. `--no-onconfiguring` evita incorporar la conexión al contexto. El comando no sobrescribe archivos existentes; agrega `--force` solo si quieres regenerarlos y revisar el diff.

## Estructura del proyecto

```text
gym-tracker/
├── backend/
│   ├── GymTracker.Api/
│   │   ├── Controllers/
│   │   ├── Properties/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── GymTracker.Business/
│   │   ├── DTOs/
│   │   └── Services/
│   └── GymTracker.Persistence/
│       ├── Data/
│       ├── Entities/
│       └── Queries/
├── database/
│   └── scripts/
│       ├── 001_create_tables.sql
│       ├── 002_create_indexes.sql
│       └── 003_create_procedure.sql
├── GymTracker.slnx
├── .gitignore
└── README.md
```

## Seguridad

- Autenticación de Azure SQL mediante Microsoft Entra ID.
- Acceso restringido mediante reglas de firewall.
- Configuración sensible fuera del repositorio.
- Uso de Managed Identity para la conexión entre App Service y Azure SQL (planificado).

## Estado del proyecto

- [x] Creación del repositorio.
- [x] Inicialización del backend .NET 10.
- [x] Aprovisionamiento de Azure SQL Database.
- [x] Configuración de autenticación y conectividad.
- [x] Documentación interactiva con OpenAPI y Scalar.
- [x] Validación de ejecución local del backend.
- [ ] Diseño e implementación del modelo relacional.
- [ ] Integración con Entity Framework Core.
- [ ] Implementación de API REST.
- [ ] Pruebas automatizadas.
- [ ] Despliegue del backend en Azure.
- [ ] Desarrollo del frontend.
- [ ] Integración con Blob Storage y Azure Functions.
- [ ] Automatización de despliegues mediante CI/CD.

## Mejoras futuras

- Cronómetro configurable.
- Gestión de usuarios.
- Imágenes de ejercicios y procesamiento automático.
- Estadísticas y visualización del progreso.
- Personalización de rutinas.
- Integración con servicios desarrollados en Python.

---


## Modelo entidad-relación (ERD)

La base de datos utiliza un modelo relacional que separa las rutinas
planificadas del historial de entrenamientos realizados.

```mermaid
erDiagram
    Routines ||..o{ RoutineDays : contains
    RoutineDays ||..o{ RoutineExercises : includes
    Exercises ||..o{ RoutineExercises : assigned_to
    RoutineDays ||..o{ WorkoutSessions : generates
    WorkoutSessions ||..o{ WorkoutSets : contains
    Exercises ||..o{ WorkoutSets : performed_in

    Exercises {
        int Id PK
        nvarchar(120) Name UK
        nvarchar(60) MuscleGroup
    }

    Routines {
        int Id PK
        nvarchar(120) Name UK
        datetimeoffset CreatedAtUtc
    }

    RoutineDays {
        int Id PK
        int RoutineId FK
        tinyint DayNumber
        nvarchar(120) Name
    }

    RoutineExercises {
        int Id PK
        int RoutineDayId FK
        int ExerciseId FK
        tinyint ExerciseOrder
        tinyint PlannedSets
    }

    WorkoutSessions {
        int Id PK
        int RoutineDayId FK
        datetimeoffset StartedAtUtc
        datetimeoffset CompletedAtUtc
    }

    WorkoutSets {
        int Id PK
        int WorkoutSessionId FK
        int ExerciseId FK
        tinyint SetNumber
        decimal WeightKg "DECIMAL(7,3)"
        smallint Repetitions
    }
}
```

### Consideraciones del modelo

- Separación entre rutinas planificadas y entrenamientos realizados.
- Relaciones uno a muchos.
- Integridad referencial mediante claves foráneas.
- Restricciones de unicidad y validación de datos.
- Historial de cargas y repeticiones por ejercicio.
- Índices para optimizar consultas de entrenamiento.



Proyecto personal en desarrollo activo.



