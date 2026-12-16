# Arquitectura y responsabilidades

## Inyección de dependencias

- Recibe `IServiceProvider` en el constructor y resuelve las dependencias con
  `GetRequiredService<T>()`, en lugar de añadir un parámetro por servicio.
- Conserva las dependencias resueltas en campos; no uses `GetService<T>()` para
  dependencias obligatorias.
- Para ejecutar código en el hilo de UI, usa `IMainThreadService`. La llamada
  estática a `Microsoft.Maui.ApplicationModel.MainThread` queda encapsulada
  únicamente en `MainThreadService`, para poder sustituirla en los tests.

## Presentación: `Notelo.App`

- Agrupa cada servicio compartido y su interfaz en una carpeta propia dentro
  de `Services`, con el namespace correspondiente, como `Services\Alerts` o
  `Services\Navigation`. Sus recursos van en una subcarpeta `Strings`.
- Las páginas heredan de `BaseContentPage<TViewModel>` y sus ViewModels de
  `BaseViewModel`. En XAML, usa `BaseContentPage` como raíz con
  `x:TypeArguments` para el ViewModel correspondiente; no repitas la clase base
  en el code-behind. `AppShell` sigue heredando directamente de `Shell`.
- **XAML**: composición y apariencia estática de la pantalla; no contiene
  bindings, triggers ni otros mecanismos de gestión dinámica de la interfaz.
- **Code-behind (`.xaml.cs`)**: gestión de la pantalla y de cómo se muestran
  los datos. La conexión con el ViewModel puede usar bindings de ReactiveUI en
  C# o asignaciones y suscripciones directas, según el caso.
- **ViewModel**: gestión de datos, validaciones y llamadas a servicios.
- Si una operación del flujo puede lanzar excepciones, contrólalas en el
  ViewModel que la ejecuta: registra el error técnico y notifica al usuario
  cuando afecte a la operación. No confíes solo en el registro automático de
  errores de los comandos.
- **Servicios de la feature**: lógica específica de la pantalla.
- El servicio de navegación expone operaciones concretas, como
  `GoToCreateProfileAsync()`, no métodos públicos de navegación genérica ni
  rutas recibidas desde los ViewModels.

## Lógica reutilizable: `Notelo.Logic`

La lógica multiplataforma, incluida la lógica de dominio y los cálculos, vive
en `Notelo.Logic`, reutilizable desde MAUI u otras salidas futuras como una API
web o una CLI. La lógica específica de presentación puede vivir en servicios
de la feature, pero no la lógica que también necesitaría otra salida.

Las interfaces y las implementaciones de repositorios son `internal`. Las
features acceden a los datos mediante servicios públicos de `Notelo.Logic`, que
llaman a los repositorios y no exponen entidades de base de datos.
- Las entidades de base de datos y su conversión quedan dentro de
  `Services\Database`. Los repositorios reciben y devuelven modelos de lógica,
  no entidades de base de datos.
