# Acciones de GitHub

`ci.yml` se ejecuta en cada push a `main` y `develop`. Llama al workflow
reutilizable de pruebas y, si estas pasan, genera una APK Android Release
firmada:

- `main` publica una release estable y el artefacto `notelo-android-stable`.
- `develop` publica una prerelease y el artefacto `notelo-android-preview`.

Cada ejecución crea una release con el APK firmado como archivo adjunto y una
etiqueta `v<versión de la aplicación>.<número de ejecución>`; por ejemplo,
`v1.0.1.42`. Las prereleases añaden `-preview`.
Los reintentos añaden `-retry.<intento>` para evitar etiquetas duplicadas.
Las prereleases no se marcan como la última release estable. Los artefactos de
Actions se conservan durante 90 días; las releases permanecen hasta que se
eliminen.

Ambas APK usan el mismo identificador de aplicación Android
(`com.notelo.app`) y el mismo almacén de claves de Release, para que quienes
prueban la app puedan cambiar de canal mediante actualizaciones. El nombre de
versión de Preview termina en `-preview`; el identificador de aplicación no
cambia. El código de versión aumenta con el número de ejecución de CI.

El workflow verifica la firma y solo sube el APK terminado en `-Signed.apk`.
No publica en Google Play o Firebase. Si más
adelante se configura Firebase, su workflow deberá descargar y distribuir uno
de estos artefactos existentes, sin volver a compilar la APK.

Antes de ejecutar la compilación, configura estos secretos de Actions del
repositorio con el mismo almacén de claves de Release persistente:

- `ANDROID_KEYSTORE_BASE64`: archivo del almacén de claves codificado en
  Base64.
- `ANDROID_KEYSTORE_PASSWORD`: contraseña del almacén de claves.
- `ANDROID_KEY_ALIAS`: alias de la clave de firma.
- `ANDROID_KEY_PASSWORD`: contraseña de la clave de firma.
- `APPLICATION_INSIGHTS_CONNECTION_STRING`: cadena de conexión de Application
  Insights que se incorporará a la aplicación durante la compilación.

No añadas el almacén de claves ni sus contraseñas al repositorio. La
compilación falla intencionadamente si no están disponibles los secretos de
firma; no debe generar un artefacto sin firmar ni firmado con una clave Debug.
La compilación también falla si falta la configuración de Application Insights.
La cadena se incluye en el APK y puede extraerse; no debe considerarse una
credencial privada.
