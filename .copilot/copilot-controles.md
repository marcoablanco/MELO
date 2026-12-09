# Controles

- Usa los controles propios existentes en lugar de sus equivalentes de MAUI,
  tanto en XAML como en C#. Para etiquetas, campos de entrada y botones, usa
  `LabelControl`, `EntryControl` y `ButtonControl`.
- No es necesario crear un control propio para cada control de MAUI. Los
  controles propios compartidos por toda la aplicación van en `Melo.App.Controls`;
  los específicos de una feature van dentro de esa feature.
- Para acciones con solo icono, usa `ButtonControl` con `StyleType="Icon"` y
  una `Description` localizada. Su tamaño estándar es de 48 × 48 unidades
  independientes de la densidad, con un icono de 18; usa columnas `Auto` para
  que el contenedor se ajuste al botón.
