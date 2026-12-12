# Alcance y backlog de Notelo

Este documento es un punto de partida para acordar el alcance y priorizar el
trabajo. Las decisiones pendientes no se consideran requisitos aprobados.

El [esquema de navegación](Navegacion.md) recoge las pantallas y transiciones
actuales; deberá revisarse para adaptarlo al nuevo alcance.

## Objetivo

Crear una aplicación de uso personal que calcule cuánto Elo FIDE y Elo nacional
gana o pierde un jugador en cada torneo, a partir de datos introducidos
manualmente. Las funciones principales funcionarán sin conexión y los datos se
guardarán localmente, sin servidor propio.

Más adelante, la aplicación podrá aprovechar los datos almacenados para
realizar cálculos conjuntos de varios torneos.

## Alcance inicial acordado

1. Permitir que el usuario consulte los cálculos de cualquier jugador de un
   torneo.
2. Introducir y editar manualmente los torneos y los datos necesarios para los
   cálculos, incluidas las partidas y los datos de los rivales.
3. En la lista de torneos, mostrar la variación de Elo FIDE y nacional de cada
   participación si el cálculo está disponible; dejar vacío el campo
   correspondiente cuando aún no se haya calculado.
4. Al introducir el identificador de un jugador guardado localmente, recuperar
   sus datos para reutilizarlos. Mantener separados los registros sin
   identificador, sin asumir que pertenecen a la misma persona, y no fusionar
   automáticamente registros contradictorios o potencialmente duplicados.
5. Guardar el Elo FIDE y el Elo nacional por jugador y torneo, ya que pueden
   cambiar entre torneos. Cada participación conserva su propio Elo y sus
   cálculos; recuperar un jugador no debe sobrescribir el Elo de otros torneos.
6. Calcular la variación de Elo FIDE y de Elo nacional por torneo. Permitir
   también el cálculo durante un torneo en curso, con los datos disponibles.
7. Permitir torneos válidos para Elo FADA y FIDE o solo para Elo FADA. Cada
   torneo determinará qué cálculos corresponden. Contemplar la incorporación
   de otras federaciones en el futuro; sus reglas y selección están pendientes.
   Calcular el factor K de FADA en función del tiempo de juego y permitir que
   el usuario lo modifique.
8. Permitir editar y eliminar datos de jugadores y torneos locales. Revisar las
   copias de seguridad de Android y explicar qué datos se conservan o se eliminan.
9. Ocultar las funcionalidades de búsqueda, descarga, actualización y demás
   integraciones basadas en scraping. No consultar fuentes web automáticamente
   en el nuevo alcance.
10. Preparar una política de privacidad accesible desde la aplicación y su
    ficha de Google Play, que explique el almacenamiento local, la posible
    exportación y las analíticas remotas que se incorporen.
11. Incorporar analíticas con un servicio remoto, como Azure Application
    Insights o Firebase. Las funciones principales seguirán funcionando sin
    conexión; el envío de analíticas requerirá conexión. Revisar los datos
    enviados, el consentimiento y las condiciones de privacidad aplicables.
12. Las plataformas iniciales son Android y iOS.

## Funcionalidades por valorar

1. Exportar e importar torneos mediante archivos XML o CSV, que el usuario pueda
   guardar o compartir por su cuenta. Informar de los datos incluidos antes de
   compartirlos y de que borrar un torneo no elimina los archivos exportados.
2. Aprovechar los datos almacenados para realizar cálculos conjuntos de varios
   torneos.

## Decisiones pendientes

1. ¿Cuáles son las fórmulas y reglas aplicables al Elo FIDE y a cada federación,
   incluida FADA, y qué datos necesita cada cálculo?
2. ¿Cómo se detectarán y resolverán las posibles inconsistencias y los
   registros potencialmente duplicados de jugadores?
3. ¿Qué ocurre si falta algún dato necesario para un cálculo?
4. ¿Cómo se gestionará la edición y el borrado de jugadores que participan en
   varios torneos?
5. ¿Se añadirá la importación y exportación y, en tal caso, se utilizará XML,
   CSV u otro formato?
6. ¿Qué proveedor de analíticas se utilizará y qué eventos y errores se
   registrarán o enviarán?
7. ¿Cómo se completará la declaración de seguridad de datos de Google Play según
   las funcionalidades, copias de seguridad y dependencias finales?
8. ¿Cómo se adaptarán la navegación y los diseños al nuevo alcance?

## Restricciones y consideraciones

1. Los nombres, identificadores, puntuaciones y resultados de jugadores
   identificables pueden ser datos personales, incluidos los de menores.
2. Los datos introducidos o importados pueden contener errores. El usuario debe
   poder revisarlos y modificarlos.
3. Revisar las reglas de cálculo vigentes y distinguir las estimaciones de los
   resultados oficiales.
