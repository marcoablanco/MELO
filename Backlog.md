# Alcance y backlog de Melap

Este documento es un punto de partida para acordar el alcance y priorizar el
trabajo. Las decisiones pendientes no se consideran requisitos aprobados.

El [esquema de navegación](Navegacion.md) recoge las pantallas y transiciones
acordadas.

## Objetivo

Crear una aplicación de uso personal que calcule cuánto Elo FIDE y Elo nacional
gana o pierde un jugador en cada torneo. Los cálculos utilizarán datos de
páginas web de ajedrez; la primera fuente identificada es
[Chess-Results: búsqueda de jugadores](https://s3.chess-results.com/SpielerSuche.aspx?lan=2&SNode=S0).

Más adelante, la aplicación podrá aprovechar los datos almacenados para
realizar cálculos conjuntos de varios torneos.

## Alcance inicial acordado

- Crear perfiles locales de jugadores, incluido un perfil activo
  seleccionable que se abra por defecto al iniciar la app. Cada jugador
  consultado tendrá un perfil.
- Buscar jugadores en Chess-Results por distintos criterios, incluidos nombre,
  apellido, identificador FIDE e identificador nacional (ident).
- Mostrar las coincidencias y permitir seleccionar un jugador para consultar
  sus participaciones en torneos. Cada perfil tendrá su propia lista de
  participaciones y cálculos.
- En la lista de torneos, mostrar la variación de Elo FIDE y nacional de cada
  participación si el cálculo está disponible en caché; dejar vacío el campo
  correspondiente cuando aún no se haya calculado.
- Mantener separados los registros sin identificador FIDE, sin asumir que
  pertenecen a la misma persona.
- Tener en cuenta datos inconsistentes, como identificadores incorrectos o
  intercambiados y variaciones en los nombres. Mantener separados los registros
  contradictorios o potencialmente duplicados y permitir que el usuario los
  asocie manualmente.
- Vincular las asociaciones manuales al perfil correspondiente y guardarlas
  localmente para reutilizarlas en búsquedas y cálculos posteriores.
- Compartir los datos en caché de un torneo entre perfiles que participen en
  él, manteniendo separadas sus participaciones y cálculos.
- Al añadir un torneo a un perfil, comprobar si otros perfiles guardados
  también participan y proponer la asociación para que el usuario la confirme.
- Avisar cuando la fuente alcance su límite de resultados y la lista pueda estar
  incompleta.
- Calcular la variación de Elo FIDE y de Elo nacional por torneo.
- Permitir el cálculo también durante un torneo en curso, con los datos
  disponibles en ese momento.
- Contemplar distintas federaciones para el Elo nacional. La Federación
  Andaluza de Ajedrez (FADA) es el caso inicial; las fórmulas y su selección se
  decidirán al definir el servicio de cálculo.
- Guardar en caché los datos de torneos finalizados para evitar consultas
  innecesarias a la web, con posibilidad de actualización manual.
- Al abrir un torneo, consultar la web mientras quede alguna ronda pendiente,
  aunque ese día no se juegue ninguna ronda. Una vez finalizado, usar la caché
  y consultar de nuevo solo si el usuario fuerza la actualización.
- Determinar si el torneo ha finalizado a partir de las rondas previstas y
  pendientes que figuren en la página.
- La plataforma inicial es Android, pero el código de la aplicación se diseñará 
  para ser fácilmente adaptable a otras plataformas en el futuro.

## Decisiones pendientes

- ¿Cuáles son las fórmulas y reglas aplicables al Elo FIDE y a cada federación,
  incluida FADA, y qué datos y fuentes necesita cada cálculo?
- ¿Cómo se detectarán y mostrarán las posibles inconsistencias y
  participaciones de otros perfiles, y cómo podrá el usuario revisar o
  deshacer asociaciones manuales?
- ¿Cómo se selecciona la federación y qué ocurre si falta algún dato necesario?
- ¿Se deben guardar también las búsquedas de jugadores?
- ¿Qué información debe estar disponible sin conexión?

## Restricciones y consideraciones

- Chess-Results limita las consultas a un máximo de 2.000 registros; los
  resultados pueden estar incompletos.
- Los datos y las condiciones de uso de cada fuente deben revisarse antes de
  ampliar su uso o publicar la aplicación. Chess-Results restringe la copia y
  publicación de datos de torneos en otros sitios; véase su
  [aviso legal](https://chess-results.com/Impressum.aspx?lan=2).
- Los datos pueden contener errores o registros de prueba; aparecer en la fuente
  no garantiza que una participación sea auténtica.
