# MELO

## 1. ¿De dónde viene el nombre de MELO?

El nombre **MELO** surge de unir la **M** de **Marco** con **ELO**, el sistema de puntuación utilizado en ajedrez.

Como evolución de esa idea, la app se llama **Melap**: **MELO** + **ap** (de **app**).

## Alcance y planificación

El [backlog](Backlog.md) recoge el alcance inicial, los pasos propuestos y las
decisiones pendientes de la aplicación.

## Base de datos de Melap

La aplicación aplica las migraciones de SQLite al arrancar, antes de mostrar
la pantalla de perfiles. Si la migración falla, muestra un error y no continúa.

Para generar una migración desde `src\Melap`:

```powershell
dotnet tool restore
dotnet ef migrations add NombreDeMigracion --project .\Melo.Logic\Melo.Logic.csproj --output-dir Services\Database\Migrations
```

La factoría de diseño permite generar migraciones sin arrancar MAUI; la base de
datos de la aplicación se guarda en `FileSystem.AppDataDirectory`.