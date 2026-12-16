# Analíticas

- Usa `IAnalyticsService` de `Notelo.Logic` para registrar actividad con
  `TrackEvent` y errores técnicos con `TrackError`.
- El consentimiento controla la actividad del usuario, no los errores técnicos.
  Sin consentimiento, los eventos se registran con nivel `Debug`.
- No incluyas información que identifique al usuario, directa o indirectamente.
