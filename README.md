# Notelo

**Nombre largo:** No Todo Es ELO

## 1. ¿De dónde viene el nombre de MELO?

El nombre **MELO** surge de unir la **M** de **Marco** con **ELO**, el sistema de puntuación utilizado en ajedrez.

Como evolución de esa idea, la app se llama **Notelo**, cuya denominación larga es **No Todo Es ELO**.

## Alcance y planificación

El [backlog](Backlog.md) recoge el alcance inicial, los pasos propuestos y las
decisiones pendientes de la aplicación.

## Estado actual

La aplicación usa MAUI y `AppShell`. `ExtendedSplash` aplica las migraciones
SQLite y abre el Dashboard si existe un perfil activo. Si no hay un perfil
activo, permite gestionar los perfiles o crear uno nuevo. Si la inicialización
falla, muestra un error y no continúa.

La solución contiene el proyecto MAUI `Melo.App`, la biblioteca reutilizable
`Melo.Logic` y el proyecto de pruebas `Melo.Logic.Tests`. [La navegación](Navegacion.md)
describe las pantallas y las transiciones actuales.

## Ejecutar las pruebas

Desde `src\Melap`:

```powershell
dotnet test .\Melo.Logic.Tests\Melo.Logic.Tests.csproj
```

Para generar una migración desde `src\Melap`:

```powershell
dotnet tool restore
dotnet ef migrations add NombreDeMigracion --project .\Melo.Logic\Melo.Logic.csproj --output-dir Services\Database\Migrations
```

La factoría de diseño permite generar migraciones sin arrancar MAUI; la base de
datos de la aplicación se guarda en `FileSystem.AppDataDirectory`.