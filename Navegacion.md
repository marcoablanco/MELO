# Navegación de Notelo

Esquema básico del nuevo alcance, pendiente de ampliar y revisar.

Las pantallas actuales son un esqueleto para recorrer estas rutas: sus botones
no guardan ni consultan datos y todavía no implementan importación ni
exportación. Ajustes está vacío temporalmente.

```mermaid
flowchart TD
    subgraph InicioFeature["Feature: ExtendedSplash"]
        Inicio["ExtendedSplash"]
    end
    subgraph MainFeature["Feature: Main"]
        Shell["AppShell"]
        Dashboard["Dashboard"]
    end
    subgraph TorneosFeature["Feature: Tournaments"]
        BuscarTorneo["SearchTournament"]
        EditarTorneo["EditTournament"]
        Torneo["TournamentDetail"]
        EditarParticipacion["EditParticipation"]
        Participacion["ParticipationDetail"]
    end
    subgraph JugadoresFeature["Feature: Players"]
        Jugadores["SearchPlayer"]
        EditarJugador["EditPlayer"]
        Jugador["PlayerDetail"]
    end
    subgraph SettingsFeature["Feature: Settings"]
        Settings["Settings"]
    end

    Inicio --> Shell
    Shell --> Dashboard
    Dashboard -->|Crear torneo| EditarTorneo
    Dashboard -->|Abrir torneo| Torneo
    Dashboard -->|Buscar torneo| BuscarTorneo
    BuscarTorneo -->|Abrir torneo| Torneo
    EditarTorneo -->|Importar fichero al crear| EditarTorneo
    EditarTorneo -->|Guardar torneo| Torneo
    Torneo -->|Editar torneo| EditarTorneo
    Torneo -->|Exportar torneo| Torneo
    Dashboard -->|Buscar jugador| Jugadores
    Dashboard -->|Crear jugador| EditarJugador
    Dashboard -->|Ajustes| Settings
    Jugadores -->|Abrir jugador desde Dashboard| Jugador
    Jugadores -->|Crear jugador| EditarJugador
    EditarJugador -->|Guardar jugador desde Dashboard| Jugador
    EditarJugador -->|Guardar jugador para el torneo| EditarParticipacion
    Jugador -->|Editar jugador| EditarJugador
    Jugador -->|Abrir torneo asociado| Torneo
    Torneo -->|Buscar o crear jugador| Jugadores
    Jugadores -->|Seleccionar jugador para el torneo| EditarParticipacion
    Torneo -->|Abrir jugador del torneo| Participacion
    Participacion -->|Editar participación| EditarParticipacion
    EditarParticipacion -->|Guardar participación| Participacion

    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,BuscarTorneo,EditarTorneo,Torneo,Jugadores,EditarJugador,Jugador,EditarParticipacion,Participacion,Settings pantalla
```

## Pantallas

1. **ExtendedSplash:** inicializa la aplicación y abre el Dashboard mediante
   `AppShell`.
2. **Dashboard:** muestra acciones independientes para crear y buscar torneos
   y jugadores, y debajo una lista de torneos.
3. **SearchTournament:** permite buscar torneos guardados y abrir su detalle.
4. **EditTournament:** permite crear o editar un torneo mediante campos editables.
   Al crearlo, permite rellenarlos desde un fichero mediante el botón de importar.
5. **TournamentDetail:** muestra los datos de un torneo como etiquetas y su lista
   de jugadores; permite editarlo, buscar o crear un jugador para añadirlo y
   exportar el torneo.
6. **SearchPlayer:** pantalla compartida, accesible desde el Dashboard
   o desde un torneo. Permite buscar jugadores guardados o crear uno nuevo.
7. **EditPlayer:** permite crear o editar un jugador mediante campos editables.
8. **PlayerDetail:** muestra sus datos generales como etiquetas y permite editarlo
   o abrir los torneos asociados. No muestra el Elo de una participación concreta.
9. **ParticipationDetail:** muestra mediante etiquetas los datos generales
   del jugador, su Elo, su factor K, sus partidas y la variación calculada para
   ese torneo. Permite editar su participación.
10. **EditParticipation:** permite introducir o modificar los datos de la
    participación mediante campos editables. Al añadir al jugador, permite
    introducir su Elo antes de incorporarlo. El factor K de FADA se calcula
    según el tiempo de juego y puede modificarse.
11. **Settings:** reúne los ajustes generales de la aplicación.
