# Acciones de GitHub

`ci.yml` se ejecuta en cada push a `main` y `develop`. Llama al workflow
reutilizable de pruebas y, si estas pasan, genera una APK Android Release
firmada:

- `main` publica el artefacto `notelo-android-stable`.
- `develop` publica el artefacto `notelo-android-preview`.

Ambas APK usan el mismo identificador de aplicación Android
(`com.notelo.app`) y el mismo almacén de claves de Release, para que quienes
prueban la app puedan cambiar de canal mediante actualizaciones. El nombre de
versión de Preview termina en `-preview`; el identificador de aplicación no
cambia. El código de versión aumenta con el número de ejecución de CI.

El workflow no genera APK Debug ni publica en Google Play o Firebase. Si más
adelante se configura Firebase, su workflow deberá descargar y distribuir uno
de estos artefactos existentes, sin volver a compilar la APK.

Antes de ejecutar la compilación, configura estos secretos de Actions del
repositorio con el mismo almacén de claves de Release persistente:

- `ANDROID_KEYSTORE_BASE64`: archivo del almacén de claves codificado en
  Base64.
- `ANDROID_KEYSTORE_PASSWORD`: contraseña del almacén de claves.
- `ANDROID_KEY_ALIAS`: alias de la clave de firma.
- `ANDROID_KEY_PASSWORD`: contraseña de la clave de firma.

No añadas el almacén de claves ni sus contraseñas al repositorio. La
compilación falla intencionadamente si no están disponibles los secretos de
firma; no debe generar un artefacto sin firmar ni firmado con una clave Debug.
