# Navegación de Notelo

Esquema general de las pantallas actuales y de las funciones aún pendientes.

El diagrama describe las pantallas y transiciones previstas, independientemente
de su estado de implementación.

En el diagrama se muestran las carpetas que agrupan pantallas. Participación
es una agrupación conceptual dentro de Torneos, no una carpeta adicional.

```mermaid
flowchart TD
    subgraph InicioFeature["ExtendedSplash"]
        Inicio["ExtendedSplash"]
    end
    subgraph MainFeature["Main"]
        Shell["AppShell"]
    end
    subgraph DashboardFeature["Dashboard"]
        Dashboard["Dashboard"]
    end
    subgraph TorneosFeature["Tournaments"]
        subgraph BuscarTorneoCarpeta["SearchTournament"]
            BuscarTorneo["SearchTournament"]
        end
        subgraph EditarTorneoCarpeta["EditTournament"]
            EditarTorneo["EditTournament"]
        end
        subgraph TorneoCarpeta["TournamentDetail"]
            Torneo["TournamentDetail"]
        end
        subgraph ParticipacionGrupo["Participación"]
            subgraph EditarParticipacionCarpeta["EditParticipation"]
                EditarParticipacion["EditParticipation"]
            end
            subgraph ParticipacionCarpeta["ParticipationDetail"]
                Participacion["ParticipationDetail"]
            end
        end
    end
    subgraph JugadoresFeature["Players"]
        subgraph JugadoresCarpeta["SearchPlayer"]
            Jugadores["SearchPlayer"]
        end
        subgraph EditarJugadorCarpeta["EditPlayer"]
            EditarJugador["EditPlayer"]
        end
        subgraph JugadorCarpeta["PlayerDetail"]
            Jugador["PlayerDetail"]
        end
    end
    subgraph SettingsFeature["Settings"]
        Settings["Settings"]
    end
    subgraph FederacionesFeature["Federations"]
        subgraph FederacionesCarpeta["SearchFederation"]
            Federaciones["SearchFederation"]
        end
        subgraph EditarFederacionCarpeta["EditFederation"]
            EditarFederacion["EditFederation"]
        end
    end

    Shell -->|Muestra al iniciar| Inicio
    Inicio -->|Inicialización completada| Dashboard
    Dashboard -->|Crear torneo| EditarTorneo
    Dashboard -->|Abrir torneo| Torneo
    Dashboard -->|Buscar torneo| BuscarTorneo
    BuscarTorneo -->|Abrir torneo| Torneo
    EditarTorneo -->|Importar fichero (pendiente)| EditarTorneo
    EditarTorneo -->|Guardar torneo| Torneo
    Torneo -->|Editar torneo| EditarTorneo
    Torneo -->|Exportar torneo (pendiente)| Torneo
    Dashboard -->|Buscar jugador| Jugadores
    Dashboard -->|Crear jugador| EditarJugador
    Dashboard -->|Abrir jugador favorito| Jugador
    Dashboard -->|Ajustes| Settings
    Settings -->|Gestionar federaciones| Federaciones
    Federaciones -->|Crear federación| EditarFederacion
    Federaciones -->|Editar federación| EditarFederacion
    Federaciones -->|Eliminar federación| Federaciones
    EditarFederacion -->|Guardar federación| Federaciones
    Jugadores -->|Abrir jugador desde Dashboard| Jugador
    Jugadores -->|Crear jugador| EditarJugador
    EditarJugador -->|Guardar jugador desde Dashboard| Jugador
    EditarJugador -->|Guardar jugador para el torneo| EditarParticipacion
    Jugador -->|Editar jugador| EditarJugador
    Jugador -->|Abrir torneo asociado| Torneo
    Torneo -->|Buscar o crear jugador| Jugadores
    Torneo -->|Revisar favorito y sus datos| EditarParticipacion
    Jugadores -->|Seleccionar jugador para el torneo| EditarParticipacion
    Torneo -->|Abrir jugador del torneo| Participacion
    Participacion -->|Editar participación| EditarParticipacion
    Participacion -->|Vincular jugador guardado| Jugadores
    Jugadores -->|Elegir jugador para vincular| EditarParticipacion
    EditarParticipacion -->|Guardar participación| Participacion

    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,BuscarTorneo,EditarTorneo,Torneo,Jugadores,EditarJugador,Jugador,EditarParticipacion,Participacion,Settings,Federaciones,EditarFederacion pantalla
```

## Pantallas

`AppShell` aloja tanto el splash como el Dashboard. Al iniciar muestra
`ExtendedSplash`, que inicializa la aplicación y navega al Dashboard.

1. **ExtendedSplash:** inicializa la aplicación y abre el Dashboard.
2. **Dashboard:** permite crear y buscar torneos y jugadores, abrir los torneos
   guardados y los jugadores favoritos, marcarlos o desmarcarlos como favoritos,
   y acceder a los ajustes.
3. **SearchTournament:** permite buscar torneos guardados y abrir su detalle.
4. **EditTournament:** permite crear o editar un torneo mediante campos
   editables. La importación de datos desde un fichero está pendiente.
5. **TournamentDetail:** muestra los datos de un torneo y sus participantes,
   incluidos Elo y variaciones cuando existen; permite editarlo, buscar o crear
   jugadores, añadir participantes anónimos y revisar favoritos antes de
   incorporarlos. La exportación del torneo está pendiente.
6. **SearchPlayer:** pantalla compartida, accesible desde el Dashboard
   o desde un torneo. Permite buscar jugadores guardados o crear uno nuevo.
   Desde una participación anónima, permite elegir un jugador guardado para
   vincularlo; la validación del torneo se aplica al guardar.
7. **EditPlayer:** permite crear o editar un jugador mediante campos editables.
8. **PlayerDetail:** muestra sus datos generales como etiquetas y permite editarlo,
   marcarlo o desmarcarlo como favorito y abrir los torneos asociados. No muestra
   el Elo de una participación concreta.
9. **ParticipationDetail:** muestra mediante etiquetas los datos del jugador o
   participante anónimo, su Elo, su factor K y las variaciones disponibles para
   ese torneo. Permite editar la participación, desvincular al jugador o
   vincular a un jugador guardado si es anónima. Las partidas todavía no están
   disponibles.
10. **EditParticipation:** permite introducir o modificar los datos de la
    participación mediante campos editables. Al añadir un jugador guardado,
    propone los datos disponibles de su participación anterior y permite
    corregirlos. Muestra un aviso de que los cálculos automáticos de Elo y los
    emparejamientos aún no están disponibles; la introducción de Elo nacional
    solo está disponible para FADA.
11. **Settings:** reúne los ajustes generales y da acceso a la gestión de
    federaciones.
12. **SearchFederation:** permite consultar las federaciones, crear o editar
    una y eliminarla si no está en uso.
13. **EditFederation:** permite crear una federación o corregir su nombre.
