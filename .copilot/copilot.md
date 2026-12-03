# Guía de desarrollo

Además de las reglas generales de este archivo, consulta las reglas específicas
de cada sección al trabajar en ella:

- [Entity Framework](copilot-ef.md): configuración de entidades y `ModelBuilder`.
- [Repositorio y Git](copilot-git.md): reglas de trabajo con el repositorio.
- [C#](copilot-csharp.md): orden de miembros, inicialización y nomenclatura.
- [XAML](copilot-xaml.md): formato y organización de controles.
- [Arquitectura](copilot-architecture.md): responsabilidades de presentación y lógica.

## Idioma

- Escribe todo el código y sus comentarios en inglés, incluidos los comentarios
  de documentación XML, como `summary`.
- Escribe la documentación del proyecto en español.
- Todos los textos visibles para el usuario deben estar en archivos `.resx`
  dentro de la feature o el servicio que los necesite. El idioma base de los
  recursos es el inglés. Los logs y errores internos que no se muestren al
  usuario no necesitan estar en `.resx`.

## ReactiveUI

- Se usa **ReactiveUI 24.x** con primitivas propias (no `System.Reactive`).
- `WhenActivated` recibe `MultipleDisposable`, **no** `CompositeDisposable`.
- **No añadir** el paquete `System.Reactive` a ningún proyecto.

## Controles

- Usa los controles propios existentes en lugar de sus equivalentes de MAUI,
  tanto en XAML como en C#. Para etiquetas, campos de entrada y botones, usa
  `LabelControl`, `EntryControl` y `ButtonControl`.
- No es necesario crear un control propio para cada control de MAUI. Los
  controles propios compartidos por toda la aplicación van en `Melo.App.Controls`;
  los específicos de una feature van dentro de esa feature.

## Tests

- Los tests de `Melo.Logic` viven en `Melo.Logic.Tests`. Los tests de servicios
  y demás código de `Melo.App` viven en un proyecto de tests separado para
  `Melo.App`.
- Se usa `NullLogger<>` para satisfacer `ILogger<T>` en DI. No se necesitan paquetes
  de logging reales (`Microsoft.Extensions.Logging.Debug`, etc.).
- Clase base: `BaseService` con `ServiceCollection` + `NullLogger<>` + método virtual
  `ConfigureServices` para que cada test registre lo suyo.
