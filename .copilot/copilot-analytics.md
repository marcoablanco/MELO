# Analíticas

- Usa `IAnalyticsService` de `Melo.Logic` para registrar actividad con
  `TrackEvent` y errores técnicos con `TrackError`.
- El consentimiento controla la actividad del usuario, no los errores técnicos.
  Sin consentimiento, los eventos se registran con nivel `Debug`.
- No incluyas en `properties` información que identifique al usuario, directa o
  indirectamente, como nombres, correos o identificadores personales. Revisa
  también las URL y excepciones antes de enviarlas: el servicio no elimina
  automáticamente los datos identificativos.
