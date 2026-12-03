# Arquitectura y responsabilidades

## Inyección de dependencias

- Recibe `IServiceProvider` en el constructor y resuelve las dependencias con
  `GetRequiredService<T>()`, en lugar de añadir un parámetro por servicio.
- Conserva las dependencias resueltas en campos; no uses `GetService<T>()` para
  dependencias obligatorias.

## Presentación: `Melo.App`

- **XAML**: composición y apariencia estática de la pantalla; no contiene
  bindings, triggers ni otros mecanismos de gestión dinámica de la interfaz.
- **Code-behind (`.xaml.cs`)**: gestión de la pantalla y de cómo se muestran
  los datos. La conexión con el ViewModel puede usar bindings de ReactiveUI en
  C# o asignaciones y suscripciones directas, según el caso.
- **ViewModel**: gestión de datos, validaciones y llamadas a servicios.
- **Servicios de la feature**: lógica específica de la pantalla.

## Lógica reutilizable: `Melo.Logic`

La lógica multiplataforma, incluida la lógica de dominio y los cálculos, vive
en `Melo.Logic`, reutilizable desde MAUI u otras salidas futuras como una API
web o una CLI. La lógica específica de presentación puede vivir en servicios
de la feature, pero no la lógica que también necesitaría otra salida.
