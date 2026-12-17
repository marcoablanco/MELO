# Navegación de Notelo

Esquema básico del nuevo alcance, pendiente de ampliar y revisar.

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
    EditarTorneo -->|Importar fichero al crear| EditarTorneo
    EditarTorneo -->|Guardar torneo| Torneo
    Torneo -->|Editar torneo| EditarTorneo
    Torneo -->|Exportar torneo| Torneo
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
    Jugadores -->|Seleccionar jugador para el torneo| EditarParticipacion
    Torneo -->|Abrir jugador del torneo| Participacion
    Participacion -->|Editar participación| EditarParticipacion
    EditarParticipacion -->|Guardar participación| Participacion

    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,BuscarTorneo,EditarTorneo,Torneo,Jugadores,EditarJugador,Jugador,EditarParticipacion,Participacion,Settings,Federaciones,EditarFederacion pantalla
```

## Pantallas

`AppShell` aloja tanto el splash como el Dashboard. Al iniciar muestra
`ExtendedSplash`, que inicializa la aplicación y navega al Dashboard.

1. **ExtendedSplash:** inicializa la aplicación y abre el Dashboard.
2. **Dashboard:** permite crear y buscar torneos y jugadores, abrir los torneos
   guardados y los jugadores favoritos, y acceder a los ajustes.
3. **SearchTournament:** permite buscar torneos guardados y abrir su detalle.
4. **EditTournament:** permite crear o editar un torneo mediante campos editables.
   Al crearlo, propone los jugadores favoritos para que el usuario elija cuáles
   añadir y permite rellenar los campos desde un fichero mediante el botón de
   importar.
5. **TournamentDetail:** muestra los datos de un torneo como etiquetas y su lista
   de jugadores; permite editarlo, buscar o crear un jugador para añadirlo y
   exportar el torneo.
6. **SearchPlayer:** pantalla compartida, accesible desde el Dashboard
   o desde un torneo. Permite buscar jugadores guardados o crear uno nuevo.
7. **EditPlayer:** permite crear o editar un jugador mediante campos editables.
8. **PlayerDetail:** muestra sus datos generales como etiquetas y permite editarlo,
   marcarlo o desmarcarlo como favorito y abrir los torneos asociados. No muestra
   el Elo de una participación concreta.
9. **ParticipationDetail:** muestra mediante etiquetas los datos generales
   del jugador, su Elo, su factor K, sus partidas y la variación calculada para
   ese torneo. Permite editar su participación.
10. **EditParticipation:** permite introducir o modificar los datos de la
    participación mediante campos editables. Al añadir al jugador, permite
    introducir su Elo antes de incorporarlo. El factor K de FADA se calcula
    según el tiempo de juego y puede modificarse.
11. **Settings:** reúne los ajustes generales y da acceso a la gestión de
    federaciones.
12. **SearchFederation:** permite consultar las federaciones, crear o editar
    una y eliminarla si no está en uso.
13. **EditFederation:** permite crear una federación o corregir su nombre.
