# Controles

- Usa los controles propios existentes en lugar de sus equivalentes de MAUI,
  tanto en XAML como en C#. Para etiquetas, campos de entrada y botones, usa
  `LabelControl`, `EntryControl` y `ButtonControl`.
- No es necesario crear un control propio para cada control de MAUI. Los
  controles propios compartidos por toda la aplicación van en `Melo.App.Controls`;
  los específicos de una feature van dentro de esa feature.
