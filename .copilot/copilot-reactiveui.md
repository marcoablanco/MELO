# ReactiveUI

- Se usa **ReactiveUI 24.x** con primitivas propias (no `System.Reactive`).
- Declara las propiedades reactivas con `[Reactive]` y `partial`, usando
  `ReactiveUI.SourceGenerators`; declara también `partial` la clase que las
  contiene e inicialízalas en el constructor.
- `WhenActivated` recibe `MultipleDisposable`, **no** `CompositeDisposable`.
- No uses eventos ni manejadores de eventos cuando puedan sustituirse por
  suscripciones reactivas o comandos, en cualquier parte de la aplicación.
- Cuando una API exponga eventos, usa `Signal.FromEvent` o sus variantes para
  convertirlos en señales y gestionarlos mediante suscripciones reactivas.
- Usa `ReactiveCommand` para las acciones y enlázalo al control desde C# con
  `OneWayBind`; añade el enlace a `disposables`.
- En `OnActivated`, coloca las suscripciones `WhenAnyValue` después de los
  enlaces y distribuye las llamadas encadenadas en líneas con la indentación
  alineada.
- **No añadir** el paquete `System.Reactive` a ningún proyecto.
