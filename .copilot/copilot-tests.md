# Tests

- Los tests de `Notelo.Logic` viven en `Notelo.Logic.Tests`. Los tests de servicios
  y demás código de `Notelo.App` viven en un proyecto de tests separado para
  `Notelo.App`.
- Se usa `NullLogger<>` para satisfacer `ILogger<T>` en DI. No se necesitan paquetes
  de logging reales (`Microsoft.Extensions.Logging.Debug`, etc.).
- Clase base: `BaseService` con `ServiceCollection` + `NullLogger<>` + método virtual
  `ConfigureServices` para que cada test registre lo suyo.
