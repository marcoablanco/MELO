# Navegación de Melap

Este esquema recoge la navegación acordada de la aplicación.

```mermaid
flowchart TD
    subgraph Profiles["Feature: Profiles"]
        Perfil["Profile"]
        Detalle["ProfileDetail"]
        Seleccion["SelectActiveProfile"]
        AsociarJugador["SelectProfileForPlayer"]
    end
    subgraph Tournaments["Feature: Tournaments"]
        Busqueda["TournamentSearch"]
        DetalleTorneo["TournamentDetail"]
        Participacion["PlayerTournamentDetail"]
    end
    subgraph DashboardFeature["Feature: Dashboard"]
        Dashboard["Dashboard"]
    end
    subgraph SettingsFeature["Feature: Settings"]
        Ajustes["Settings"]
    end
    Inicio["ExtendedSplash"] -->|Migraciones aplicadas: existe un perfil activo| Dashboard
    Inicio -->|Migraciones aplicadas: no hay perfil activo| Perfil
    Inicio -->|Error de inicialización: mostrar aviso| Inicio
    Perfil -->|Hay perfiles sin perfil activo| Seleccion
    Perfil -->|Crear o editar perfil| Detalle
    Detalle -->|Perfil creado desde Profile| Dashboard
    Seleccion -->|Seleccionar perfil y guardarlo| Dashboard
    Seleccion -->|Error al cargar o seleccionar: mostrar aviso| Seleccion
    Dashboard -->|Buscar torneos| Busqueda
    Dashboard -->|Abrir URL de jugador en torneo| Participacion
    Dashboard -->|Gestionar perfiles| Perfil
    Dashboard -->|Ajustes de la aplicación| Ajustes
    Busqueda -->|Abrir participación del jugador| Participacion
    DetalleTorneo -->|Abrir participación del jugador| Participacion
    DetalleTorneo -->|Asociar la participación a un perfil| AsociarJugador
    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,Seleccion,Perfil,Detalle,Busqueda,DetalleTorneo,Participacion,AsociarJugador,Ajustes pantalla
```

Los recuadros azules representan pantallas y los recuadros exteriores las
agrupan por feature. Las flechas indican las acciones y condiciones de navegación.

## Pantallas

- **ExtendedSplash**: inicializa la base de datos y abre Dashboard si hay un
  perfil activo. En caso contrario, abre Profile.
- **Perfil** (`ProfilePage`): permite gestionar los perfiles existentes,
  crear uno nuevo, seleccionar el perfil activo y editar el activo.
- **Detalle de perfil** (`ProfileDetailPage`): permite crear o editar un
  perfil. Tras crearlo desde Profile, abre Dashboard.
- **Seleccionar perfil activo** (`SelectActiveProfilePage`): muestra los
  perfiles existentes y permite guardar uno como activo. Tras guardarlo,
  navega al Dashboard.
- **Dashboard**: pantalla principal de la aplicación.
- **Ajustes** (`SettingsPage`): reúne las opciones generales de la aplicación.
- **Búsqueda de torneos** (`TournamentSearchPage`): busca participaciones
  guardadas por apellidos y nombre, sin conexión. Muestra las asociadas y
  permite incluir también las no asociadas; cada resultado abre su detalle.
- **Detalle del torneo** (`TournamentDetailPage`): permite abrir la participación
  del jugador y asociarla a un perfil.
- **Detalle del jugador en el torneo** (`PlayerTournamentDetailPage`): muestra
  la participación guardada y sus partidas. Permite actualizar los datos desde
  Chess-Results cuando la participación pertenece al perfil activo.
- **Seleccionar perfil para el jugador** (`SelectProfileForPlayerPage`): permite
  escoger el perfil al que asociar una participación.

## Dashboard

- Muestra el perfil activo y hasta cinco de sus participaciones guardadas,
  ordenadas por la fecha de actualización de los datos. Permite abrir cada
  participación sin realizar llamadas a la web desde el Dashboard.
- Ofrece accesos a la gestión de perfiles, los ajustes de la aplicación y la
  pantalla de búsqueda de torneos. El Dashboard no ejecuta la búsqueda.
- Permite introducir una URL de jugador en Chess-Results: descarga y guarda
  la participación asociada al perfil activo y abre su detalle. Una URL de
  torneo sin jugador se rechaza.
- La actualización manual se realiza desde el detalle de la participación, no
  desde el Dashboard. Abrir el detalle y buscar no realizan llamadas a la web.

La navegación principal se realiza mediante accesos desde Dashboard y el
botón atrás, sin menú lateral ni barra de pestañas. El splash no muestra la
barra de navegación.
