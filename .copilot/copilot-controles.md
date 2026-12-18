# Controles

- Usa los controles propios existentes en lugar de sus equivalentes de MAUI,
  tanto en XAML como en C#. Para etiquetas, campos de entrada y botones, usa
  `LabelControl`, `EntryControl` y `ButtonControl`.
- `StyleType="Numeric"` en `EntryControl` activa el teclado numérico y valida
  que el texto no vacío sea un número según la cultura de la interfaz.
  Todos los `EntryControl` deben tener un `Hint` descriptivo y localizado;
  el valor genérico predeterminado es solo una protección por si se olvida.
  Para enteros no negativos añade
  `ValidationType="NonNegativeInteger"`; añade `Required` si es obligatorio.
  La validación admite valores hasta 2147483647. Para fechas usa
  `DatePickerControl`. Ambos exponen `IsValid` y las propiedades `Hint` y
  `ErrorText` de `SfTextInputLayout`.
- Para seleccionar un valor de una lista usa `PickerControl`, que expone
  `SelectedIndex`, `ItemsSource` y las mismas propiedades de validación.
- En el formulario de jugador, declara en XAML un campo por cada federación;
  al añadir una federación, añade también su campo. No los generes dinámicamente.
- Registra los controles validables del formulario con `SetValidationControls`
  en la página y usa `ValidateControls()` en el comando del ViewModel antes de
  guardar. Se validan todos los controles y se muestran sus errores, incluso si
  el usuario todavía no los ha modificado; configura las reglas en los controles
  en lugar de duplicarlas en el comando.
- No es necesario crear un control propio para cada control de MAUI. Los
  controles propios compartidos por toda la aplicación van en `Notelo.App.Controls`;
  los específicos de una feature van dentro de esa feature.
- Define siempre el contenido de cada elemento de una lista en una celda
  independiente; nunca declares su plantilla dentro de la propia lista.
  Reutiliza una celda existente cuando represente los mismos datos.
- En `OnPropertyChanged` de un control, si una propiedad requiere varias
  instrucciones, extrae su gestión a un método privado
  `NombrePropiedadPropertyChanged`, como en `ResumePlayerTournamentControl`.
- Para acciones con solo icono, usa `ButtonControl` con `StyleType="Icon"` y
  una `Description` localizada. Su tamaño estándar es de 48 × 48 unidades
  independientes de la densidad, con un icono de 18; usa columnas `Auto` para
  que el contenedor se ajuste al botón.
- Para acciones secundarias, como cancelar, usa `ButtonControl` con
  `StyleType="Secondary"`.
- Usa `StyleType="Accent"` para una acción destacada sobre un fondo oscuro.
  `LabelControl` ofrece `Secondary`, `BodyDark`, `HeadingDark` y
  `CaptionDark` para texto secundario o sobre fondos oscuros.
