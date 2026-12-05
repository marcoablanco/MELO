# Navegación de Melap

Este esquema recoge la navegación acordada de la aplicación.

```mermaid
flowchart TD
    subgraph Profiles["Feature: Profiles"]
        Perfil["Profile"]
        Detalle["ProfileDetail"]
        Seleccion["SelectActiveProfile"]
        Asociacion["SelectProfileForPlayer"]
    end
    subgraph Tournaments["Feature: Tournaments"]
        Busqueda["TournamentSearch"]
        Torneo["TournamentDetail"]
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
    Dashboard -->|Abrir URL de torneo| Torneo
    Dashboard -->|Abrir URL de jugador en torneo| Participacion
    Dashboard -->|Gestionar perfiles| Perfil
    Dashboard -->|Ajustes de la aplicación| Ajustes
    Busqueda -->|Abrir torneo| Torneo
    Busqueda -->|Abrir participación del jugador| Participacion
    Torneo -->|Abrir participación del jugador| Participacion
    Torneo -->|Asociar jugador a un perfil| Asociacion
    Asociacion -->|Crear perfil| Detalle
    Asociacion -->|Perfil asociado| Torneo
    Detalle -->|Perfil creado para asociar jugador| Asociacion
    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,Seleccion,Perfil,Detalle,Busqueda,Torneo,Participacion,Ajustes,Asociacion pantalla
```

Los recuadros azules representan pantallas y los recuadros exteriores las
agrupan por feature. Las flechas indican las acciones y condiciones de navegación.

## Pantallas

- **ExtendedSplash**: inicializa la base de datos y abre Dashboard si hay un
  perfil activo. En caso contrario, abre Profile.
- **Perfil** (`ProfilePage`): gestionará si hay que crear o seleccionar un
  perfil.
- **Detalle de perfil** (`ProfileDetailPage`): permite crear o editar un
  perfil. Tras crearlo desde Profile, abre Dashboard; si se creó para asociar
  un jugador, vuelve a la selección de perfil.
- **Seleccionar perfil activo** (`SelectActiveProfilePage`): muestra los
  perfiles existentes y permite guardar uno como activo. Tras guardarlo,
  navega al Dashboard.
- **Dashboard**: pantalla principal de la aplicación.
- **Ajustes** (`SettingsPage`): reúne las opciones generales de la aplicación.
- **Búsqueda de torneos** (`TournamentSearchPage`): permite introducir los
  criterios y consultar Chess-Results al confirmar la búsqueda. Desde los
  resultados se puede abrir el torneo o la participación del jugador.
- **Detalle del torneo** (`TournamentDetailPage`): permite consultar el torneo,
  actualizar sus datos y acceder a la participación de un jugador. En la lista
  de jugadores, un botón abre la selección del perfil al que asociarlo.
- **Seleccionar perfil para un jugador** (`SelectProfileForPlayerPage`): permite
  elegir un perfil existente para asociarlo al jugador o crear uno nuevo. Tras
  asociarlo, vuelve al detalle del torneo.
- **Detalle del jugador en el torneo** (`PlayerTournamentDetailPage`): muestra
  la participación y calcula la variación de Elo a partir de sus resultados.

## Dashboard

- Muestra el perfil activo y hasta cinco de sus participaciones guardadas,
  ordenadas por la fecha de actualización de los datos. Permite abrir cada
  participación sin realizar llamadas a la web desde el Dashboard.
- Ofrece accesos a la gestión de perfiles, los ajustes de la aplicación y la
  pantalla de búsqueda de torneos. El Dashboard no ejecuta la búsqueda.
- Permite introducir una URL de Chess-Results: consulta sus datos y abre el
  detalle del torneo o del jugador en el torneo. Esta consulta no guarda ni
  asocia automáticamente la participación a un perfil.
- La actualización manual se realiza desde el detalle de cada torneo, no
  desde el Dashboard.

La navegación principal se realiza mediante accesos desde Dashboard y el
botón atrás, sin menú lateral ni barra de pestañas. El splash no muestra la
barra de navegación.
