# Notelo: No Todo Es ELO

Notelo es una aplicación de ajedrez orientada a calcular la variación de Elo
de los jugadores en sus torneos.

## Alcance

El objetivo es permitir la introducción manual de torneos, jugadores y partidas
para calcular la variación de Elo FIDE y nacional. Los datos se guardarán
localmente y las funciones principales funcionarán sin conexión.

El nuevo alcance está en desarrollo: la aplicación actual todavía no implementa
todos los flujos previstos. El [backlog](Backlog.md) recoge las funcionalidades
acordadas y las decisiones pendientes; el [esquema de navegación](Navegacion.md)
describe las pantallas y transiciones propuestas.

## Proyecto

La solución se encuentra en `src\Melap` y contiene:

1. `Melo.App`: aplicación .NET MAUI para Android e iOS.
2. `Melo.Logic`: lógica de aplicación y acceso a datos con SQLite.
3. `Melo.Logic.Tests`: pruebas de la lógica.

La aplicación actual aplica las migraciones de SQLite al iniciar y utiliza
perfiles para acceder al Dashboard. Este flujo deberá adaptarse al nuevo alcance.
La base de datos se guarda en `FileSystem.AppDataDirectory`.

## Desarrollo

Para ejecutar las pruebas desde `src\Melap`:

```powershell
dotnet test .\Melo.Logic.Tests\Melo.Logic.Tests.csproj
```

Para generar una migración de Entity Framework desde el mismo directorio:

```powershell
dotnet tool restore
dotnet ef migrations add NombreDeMigracion --project .\Melo.Logic\Melo.Logic.csproj --output-dir Services\Database\Migrations
```

La factoría de diseño permite generar migraciones sin arrancar la aplicación MAUI.
