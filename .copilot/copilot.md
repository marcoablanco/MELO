# Guía de desarrollo

## Principio fundamental

La mantenibilidad y la legibilidad del código son la máxima prioridad del
proyecto y su única regla inquebrantable. Las demás guías están al servicio
de ese principio.

Limita los cambios a lo solicitado y respeta las decisiones y el código existentes.
No sustituyas `CultureInfo.CurrentUICulture` por `CultureInfo.CurrentCulture`
ni cambies el comportamiento sin que se haya pedido.

Todo archivo nuevo debe estar visible desde `Notelap.sln`: inclúyelo en el
proyecto correspondiente o como elemento de solución, sin moverlo de la
ubicación que requiera su herramienta o plataforma.

Además de las reglas generales de este archivo, consulta las reglas específicas
de cada sección al trabajar en ella:

- [Entity Framework](copilot-ef.md): configuración de entidades y `ModelBuilder`.
- [Repositorio y Git](copilot-git.md): reglas de trabajo con el repositorio.
- [C#](copilot-csharp.md): orden de miembros, inicialización y nomenclatura.
- [XAML](copilot-xaml.md): formato y organización de controles.
- [Arquitectura](copilot-architecture.md): responsabilidades de presentación y lógica.
- [Idioma y recursos](copilot-idioma.md): código, documentación y localización.
- [ReactiveUI](copilot-reactiveui.md): propiedades reactivas, señales y comandos.
- [Analíticas](copilot-analytics.md): eventos, errores, consentimiento y privacidad.
- [Controles](copilot-controles.md): uso y organización de controles propios.
- [Tests](copilot-tests.md): ubicación y configuración de pruebas.
