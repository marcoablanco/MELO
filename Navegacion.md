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
        subgraph RondasCarpeta["Rounds"]
            Rondas["Rounds"]
        end
        subgraph PartidasCarpeta["Games"]
            Partidas["Games"]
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
    Shell -->|"Muestra al iniciar"| Inicio
    Inicio -->|"Inicialización completada"| Dashboard
    Dashboard -->|"Crear torneo"| EditarTorneo
    Dashboard -->|"Abrir torneo"| Torneo
    Dashboard -->|"Buscar torneo"| BuscarTorneo
    BuscarTorneo -->|"Abrir torneo"| Torneo
    EditarTorneo -->|"Importar fichero (pendiente)"| EditarTorneo
    EditarTorneo -->|"Guardar nuevo torneo o volver tras editar"| Torneo
    Torneo -->|"Editar torneo"| EditarTorneo
    Torneo -->|"Gestionar rondas"| Rondas
    Rondas -->|"Volver"| Torneo
    Rondas -->|"Partidas de la ronda seleccionada"| Partidas
    Partidas -->|"Volver"| Rondas
    Partidas -->|"Buscar o crear rival"| Jugadores
    Partidas -->|"Añadir rival anónimo"| EditarParticipacion
    Partidas -->|"Buscar jugador para partida personal"| Jugadores
    Partidas -->|"Crear jugador para partida personal"| EditarJugador
    Jugadores -->|"Seleccionar participante existente para partida"| Partidas
    Jugadores -->|"Añadir jugador al torneo para partida"| EditarParticipacion
    EditarParticipacion -->|"Volver con la selección para partida"| Partidas
    Torneo -->|"Exportar torneo (pendiente)"| Torneo
    Dashboard -->|"Buscar jugador"| Jugadores
    Dashboard -->|"Crear jugador"| EditarJugador
    Dashboard -->|"Abrir jugador favorito"| Jugador
    Dashboard -->|"Ajustes"| Settings
    Jugadores -->|"Abrir jugador desde Dashboard"| Jugador
    Jugadores -->|"Crear jugador"| EditarJugador
    EditarJugador -->|"Guardar jugador desde Dashboard"| Jugador
    EditarJugador -->|"Guardar jugador para el torneo"| EditarParticipacion
    Jugador -->|"Editar jugador"| EditarJugador
    Jugador -->|"Abrir torneo asociado"| Torneo
    Torneo -->|"Buscar o crear jugador"| Jugadores
    Torneo -->|"Revisar favorito y sus datos"| EditarParticipacion
    Torneo -->|"Añadir participante anónimo"| EditarParticipacion
    Jugadores -->|"Seleccionar jugador para el torneo"| EditarParticipacion
    Torneo -->|"Abrir jugador del torneo"| Participacion
    Participacion -->|"Editar participación"| EditarParticipacion
    Participacion -->|"Añadir partida personal"| Partidas
    Participacion -->|"Registrar resultado sin rival"| Partidas
    Participacion -->|"Abrir resultado de una ronda"| Partidas
    Partidas -->|"Guardar, eliminar o cancelar resultado personal"| Participacion
    Participacion -->|"Vincular jugador guardado"| Jugadores
    Jugadores -->|"Elegir jugador para vincular"| EditarParticipacion
    EditarParticipacion -->|"Guardar nueva participación"| Participacion
    EditarParticipacion -->|"Volver tras editar o vincular"| Participacion
    EditarJugador -->|"Volver tras editar"| Jugador

    classDef pantalla fill:#1e3a8a,stroke:#60a5fa,color:#ffffff
    class Inicio,Dashboard,BuscarTorneo,EditarTorneo,Torneo,Rondas,Partidas,Jugadores,EditarJugador,Jugador,EditarParticipacion,Participacion,Settings pantalla
```

## Pantallas

`AppShell` aloja tanto el splash como el Dashboard. Al iniciar muestra
`ExtendedSplash`, que inicializa la aplicación y navega al Dashboard.
Tras crear un torneo, jugador o participación, el formulario se retira de la
pila antes de abrir el detalle. Al editar, guardar vuelve al detalle existente.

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
   incorporarlos. Da acceso a las rondas. La exportación del torneo está pendiente.
   Si el torneo no es válido para FIDE, los resúmenes de participantes y partidas
   omiten el Elo, el factor K y las estimaciones FIDE sin borrar los valores guardados.
6. **SearchPlayer:** pantalla compartida, accesible desde el Dashboard,
   un torneo o una partida personal. Permite buscar jugadores guardados o crear uno nuevo.
   Desde una participación anónima, permite elegir un jugador guardado para
   vincularlo; la validación del torneo se aplica al guardar. Desde una partida,
   devuelve la participación existente del jugador o abre su incorporación al
   torneo antes de devolverla.
7. **EditPlayer:** permite crear o editar un jugador mediante campos editables.
8. **PlayerDetail:** muestra sus datos generales como etiquetas y permite editarlo,
   marcarlo o desmarcarlo como favorito y abrir los torneos asociados. También
   muestra por fecha y torneo los Elo FIDE/FADA registrados manualmente en cada
   participación; no calcula ni agrega progresiones.
9. **ParticipationDetail:** muestra mediante etiquetas los datos del jugador o
   participante anónimo, su Elo, su factor K y las variaciones disponibles para
   ese torneo. Permite editar la participación, desvincular al jugador o
   vincular a un jugador guardado si es anónima. Muestra sus resultados por
   ronda y, en cada partida, la variación estimada de Elo del participante
   para los sistemas activos. Permite abrir los resultados, añadir una partida
   o registrar un resultado sin rival mediante acciones independientes.
10. **EditParticipation:** permite introducir o modificar los datos de la
    participación mediante campos editables. Al añadir un jugador guardado,
    propone los datos disponibles de su participación anterior y permite
    corregirlos. Desde la selección o creación de un jugador para una partida
    personal, guardar devuelve su participación al formulario de partida.
    La introducción de Elo nacional solo está disponible para FADA.
11. **Settings:** reúne los ajustes generales. Las federaciones forman parte
    del catálogo semilla de la app y no se modifican desde la interfaz.
12. **Rounds:** muestra las rondas de un torneo y permite crear, renumerar y
    eliminar una ronda previa confirmación. Al eliminarla se eliminan sus
    partidas, resultados y cálculos asociados. Permite abrir las partidas de
    la ronda seleccionada.
13. **Games:** permite crear, consultar, modificar y eliminar partidas entre
    participantes del torneo, con resultado pendiente, ausencias y excepciones
    de cómputo FIDE y FADA. Cada partida guarda un único resultado compartido.
    Permite abrir los formularios existentes para incorporar jugadores o
    participantes anónimos. También permite registrar y modificar resultados
    sin rival, con tipo, puntos propuestos editables, motivo y ausencia.
    Las propuestas deben contrastarse con las reglas del torneo.
    Desde una participación muestra el formulario personal correspondiente:
    al añadir una partida se introduce la ronda y se preselecciona el jugador
    en blancas; se pueden intercambiar los lados y buscar o crear jugadores
    desde ambos. También se puede elegir un rival anónimo sin nombre e introducir
    su Elo FIDE/FADA según las federaciones del torneo; los valores acompañan
    al lado al intercambiar colores y se recuperan al editar. Cada rival
    anónimo nuevo tiene su propia participación. La partida se considera
    disputada por defecto y las ausencias
    solo se muestran si no se disputó. El resultado sin rival se abre por
    separado. Al editar se conserva la ronda y, aunque no se muestran las
    excepciones FIDE/FADA en el formulario personal, se conservan al guardar.
