# Alcance y backlog de Notelo

Este documento es un punto de partida para acordar el alcance y priorizar el
trabajo. Las decisiones pendientes no se consideran requisitos aprobados.

El [esquema de navegación](Navegacion.md) recoge las pantallas y transiciones
actuales; deberá revisarse para adaptarlo al nuevo alcance.

## Plan de adaptación

1. Definir el modelo de jugadores, torneos, participaciones y partidas, y
   acordar sus relaciones, identificadores y datos necesarios.
2. Completar y conectar la base de datos del modelo acordado, conservando el
   Elo de cada participación por separado.
3. Adaptar el acceso a datos y los flujos manuales de creación, edición y
   búsqueda para que no dependan de las integraciones web.
4. Revisar las reglas de cálculo, los datos necesarios y la actualización de
   las variaciones cuando se editen los datos.
5. Concretar y validar las reglas aún pendientes antes de conectar los flujos.

Durante la adaptación de la base de datos, revisar qué servicios y features
dependen del modelo anterior. Si es necesario, desconectar temporalmente los
flujos afectados para poder trabajar en el nuevo modelo sin fingir que
funcionan; conservar el código útil y mantener la solución compilable. Después
habrá que revisar y adaptar sus servicios, ViewModels, pantallas y navegación
al nuevo alcance, y volver a conectar los flujos que correspondan.

La feature anterior de torneos y las pantallas de perfiles se han retirado.
Las nuevas pantallas son un esqueleto navegable: no buscan, crean, modifican
ni guardan datos; importar y exportar siguen pendientes. Queda por implementar
y conectar cada flujo al nuevo modelo.

Se han retirado los servicios, repositorios y migraciones del modelo anterior
de perfiles y torneos. La descarga y los cálculos se conservan; el cálculo ya
no guarda resultados en la base de datos.

El esquema nuevo tiene una migración inicial y utiliza `notelo.db`; no migra
ni elimina el antiguo `notelo.db`. Conserva la tabla de ajustes, pero una base
nueva vuelve a solicitar el consentimiento. Solo existe el repositorio de
ajustes; los demás se añadirán cuando hagan falta.

Ajustes está vacío temporalmente y no permite modificar el consentimiento de
analíticas. La solicitud inicial de consentimiento sigue activa.

### Modelo de datos en definición

1. Distinguir jugadores, torneos, participaciones y partidas.
2. Guardar cada partida entre dos jugadores como un único registro compartido
   por sus dos participaciones, incluidas las anónimas. Los cambios se
   reflejan para ambos jugadores.
3. Permitir guardar los rivales como jugadores cuando el usuario quiera.
   También se podrá seleccionar un rival anónimo e introducir su Elo sin
   tener que guardarlo en el catálogo de jugadores. Los anónimos aparecerán
   como participantes del torneo y podrán vincularse más adelante a un
   jugador para dejar de ser anónimos.
4. Guardar el nombre y los identificadores del jugador, cada uno asociado a
   la federación que lo emite. Permitir buscarlo por esos datos. No fusionar
   automáticamente registros sin identificador ni registros potencialmente
   contradictorios.
5. Guardar un factor K común para la federación nacional seleccionada en el
   torneo y permitir un valor específico por participación. Si la participación
   no tiene uno propio, utilizar el del torneo. Cada federación puede tener
   reglas y valores de K diferentes.
6. Al seleccionar un jugador guardado como rival, añadirlo al torneo como
   participante si todavía no lo está.
7. Si se vincula un participante anónimo a un jugador que ya participa en
   el torneo, avisar y dejar que el usuario revise y resuelva la duplicidad;
   no fusionar las participaciones automáticamente.
8. El Elo corresponde al jugador en cada torneo y no cambia automáticamente
   durante este. Se puede corregir: al hacerlo, conservar las partidas y sus
   resultados, invalidar los cálculos afectados, incluidos los de sus rivales,
   y recalcularlos automáticamente cuando haya datos suficientes.
9. Guardar las fechas y la ubicación como datos comunes del torneo, no de
   cada participación. La fecha de inicio será obligatoria.
10. Al añadir un jugador conocido a otro torneo, proponer el Elo inicial
    guardado en su última participación anterior, según la fecha de inicio
    del torneo, sin sumarle la variación estimada, y permitir que el usuario
    lo corrija. No utilizar participaciones de torneos posteriores; si falta
    un Elo en esa participación, dejarlo vacío.
11. Al modificar otros datos que afectan a los cálculos, como el resultado
    de una partida o el factor K, invalidar los cálculos afectados y
    recalcularlos automáticamente cuando haya datos suficientes, conservando
    las partidas y sus resultados.
12. Mantener el factor K FIDE independiente del de FADA y de los posibles
    sistemas futuros. El jugador guarda un K FIDE para proponerlo en nuevas
    participaciones, inicialmente 20. Si el usuario guarda otro K en una
    participación, sea mayor o menor, se actualiza el K del jugador con ese
    valor para proponerlo en futuras participaciones. Los cálculos usan el K
    guardado en cada participación, sin alterar los torneos anteriores.
13. Al eliminar un jugador del catálogo, conservar sus participaciones como
    anónimas, junto con sus partidas y datos.
14. Al eliminar un torneo, eliminar sus participaciones, partidas y cálculos,
    pero conservar los jugadores en el catálogo.
15. Al quitar un jugador de un torneo, conservar sus partidas y convertir su
    participación en anónima, sin eliminarlo del catálogo. La participación
    anónima no conserva los identificadores del jugador.
16. Permitir que un jugador tenga identificadores nacionales de varias
    federaciones, cada uno asociado a la federación que lo emite, con un
    máximo de uno por federación. Esta federación no tiene por qué coincidir
    con la del jugador. Conservar solo el identificador actual, sin guardar
    versiones anteriores.
17. Si un identificador de jugador ya existe, avisar y permitir revisar los
    registros sin fusionarlos automáticamente.
18. Mostrar el nombre actual del jugador también en sus torneos anteriores.
    Los identificadores por federación sirven para identificarlo y buscarlo,
    no para determinar los sistemas de Elo calculados en un torneo. Queda
    pendiente para más adelante cómo conservar históricamente sus
    federaciones de pertenencia, que pueden ser varias; no se añadirá una
    tabla para ese histórico en el modelo inicial.
19. Registrar también rondas sin partida, como descansos o incomparecencias,
    sin exigir un rival cuando no lo haya. Queda pendiente decidir cómo
    afectan a cada cálculo.
20. Un jugador no puede enfrentarse dos veces a la misma persona en el mismo
    torneo.
21. Cada partida corresponde a una ronda del torneo. Una participación solo
    puede tener un resultado en cada ronda, tenga partida o no.
22. Contemplar resultados distintos de victoria, tablas y derrota en partidas
    disputadas: registrar también los byes asignados por emparejamiento, los
    solicitados y las rondas sin puntos, así como las incomparecencias.
    Distinguir el motivo, los puntos obtenidos y si hubo partida disputada;
    los byes no requieren rival y una incomparecencia puede tenerlo. Las
    puntuaciones y sus efectos en el Elo dependen de las reglas aplicables y
    quedan pendientes de concretar.
23. Guardar las variaciones de Elo por partida y jugador, y obtener el total
    de la participación sumándolas al consultar, sin guardar un total
    duplicado. Si el rendimiento lo requiere, valorar una caché más adelante.
24. Calcular automáticamente las variaciones cuando estén disponibles todos
    los datos necesarios y el resultado sea aplicable.
25. El Elo es obligatorio para todos los participantes y sistemas aplicables
    al torneo; un valor de `0` indica que el jugador todavía no tiene Elo en
    ese sistema.
26. Permitir registrar un emparejamiento con el resultado pendiente.
27. Mientras haya resultados pendientes, mostrar la suma de las variaciones
    ya calculadas, sin esperar a que se resuelvan esos emparejamientos.
28. En una partida compartida, introducir un único resultado del que se
    derivan los resultados de ambos jugadores, evitando contradicciones.
29. Determinar si cada resultado computa para cada sistema de Elo según lo
    ocurrido y las reglas aplicables, y permitir al usuario establecer una
    excepción manual por sistema, tanto para incluirlo como para excluirlo.
    En partidas compartidas, la excepción se aplica por igual a ambos
    jugadores y se conserva al editar la partida hasta que el usuario la
    cambie o vuelva al modo automático. La representación de esa excepción
    y las reglas concretas quedan pendientes.
30. En una incomparecencia con rival, registrar quién no se presentó además
    del resultado en puntos; contemplar que falten ambos jugadores.
31. Al registrar un bye, proponer puntos según su tipo y permitir que el
    usuario los modifique. Las puntuaciones predeterminadas quedan pendientes
    de concretar según las reglas aplicables.
32. Permitir que el usuario añada federaciones que no aparezcan en la app.
    Al corregir el nombre de una federación, reflejarlo en todos los
    jugadores, participaciones e identificadores asociados. No permitir
    eliminar una federación mientras esté en uso y avisar si se intenta
    añadir otra con el mismo nombre.
33. Para jugar un torneo de una federación, el jugador debe tener el
    identificador correspondiente: FIDE para un torneo FIDE y FADA para
    uno FADA. Como excepción, se permiten rivales anónimos sin identificador.
    Se puede crear una ficha sin identificadores y completar los necesarios
    antes de añadir al jugador a un torneo. Si el torneo cuenta para FIDE y
    FADA, se exigen ambos identificadores a los jugadores no anónimos. La
    misma validación se aplica al vincular un anónimo a un jugador. No se
    permite eliminar un identificador mientras sea necesario para algún
    torneo en el que participa. Si se añade un sistema de Elo al torneo, no
    se permite guardar el cambio hasta que los jugadores no anónimos tengan
    los identificadores necesarios y todos los participantes, incluidos los
    anónimos, tengan el Elo correspondiente.
34. Al quitar un sistema de Elo de un torneo, conservar los Elo de los
    participantes, pero borrar los cálculos de ese sistema. Al volver a
    activarlo, proponer los Elo conservados y permitir corregirlos.
35. Mantener independientes los datos FIDE y nacionales. El torneo admite
    una federación nacional del catálogo y guarda su K asociado; puede ser
    válido también para FIDE. Las participaciones y los cálculos admiten
    inicialmente FADA; incorporar las reglas de otra federación requerirá
    adaptar esas partes, sin asumir que comparte las reglas de FADA.
36. Guardar los identificadores en una tabla que relacione al jugador con la
    federación emisora y el número. El catálogo incluye inicialmente FIDE,
    FADA y FEGAXA, además de las federaciones que se añadan más adelante.
37. Guardar las variaciones calculadas de cada jugador en su resultado de
    ronda, en campos separados para FIDE y FADA.
38. Guardar las excepciones manuales de cómputo en la partida compartida,
    con opciones independientes para FIDE y FADA.
39. Guardar opcionalmente el año de nacimiento y el género del jugador.
40. Guardar opcionalmente el club tanto en la ficha del jugador como en cada
    participación.

#### Propuesta de relaciones de la base de datos

El esquema inicial implementa estas entidades y relaciones. Las reglas de
negocio que requieren consultar varios registros se completarán al conectar
los servicios; todavía no son flujos funcionales.

```mermaid
flowchart LR
    Jugador["Jugador"] -->|"0..1:N"| Participacion["Participación"]
    Jugador -->|"1:N"| Identificador["Identificador de jugador"]
    Federacion["Federación"] -->|"1:N"| Identificador
    Federacion -->|"0..1:N"| Torneo
    Torneo["Torneo"] -->|"1:N"| Participacion
    Torneo -->|"1:N"| Ronda["Ronda"]
    Ronda -->|"1:N"| Resultado["Resultado de ronda"]
    Participacion -->|"1:N"| Resultado
    Ronda -->|"1:N"| Partida["Partida"]
    Partida -->|"0..1:2"| Resultado
```

Las etiquetas indican las cardinalidades en el orden origen:destino. Cada
participación tiene cero o un jugador: si es anónima, no tiene ninguno. Cada
resultado tiene cero o una partida: un bye no tiene partida; cada partida
tiene exactamente dos resultados.

1. Un **jugador** puede participar en varios torneos. Una participación está
   vinculada a un jugador o es anónima, pero siempre pertenece a un torneo.
2. Un **torneo** puede tener varios participantes. Un jugador guardado no
   debe tener dos participaciones en el mismo torneo.
3. Un **identificador** relaciona un jugador con la federación que lo emite.
   Un jugador puede tener varios, pero como máximo uno por federación. FIDE
   FADA y FEGAXA figuran inicialmente en el catálogo de federaciones, al que el
   usuario podrá añadir otras.
4. Una **ronda** pertenece a un torneo y tiene su número. Puede contener
   varias partidas y resultados de ronda.
5. Un **resultado de ronda** relaciona una participación con una ronda. En
   una partida compartida, su resultado se deriva del resultado único de la
   partida; en un bye, registra lo ocurrido y los puntos obtenidos sin
   necesitar partida ni rival. Una participación solo puede tener un
   resultado por ronda. Guarda por separado sus variaciones FIDE y FADA;
   los totales se obtienen sumando las variaciones disponibles.
6. Una **partida** representa un emparejamiento mediante un único registro
   compartido, vinculado a los resultados de dos participaciones distintas
   de la misma ronda y torneo. Puede reflejar una incomparecencia sin que se
   haya disputado la partida. Los resultados deben ser coherentes y dos
   participantes no pueden enfrentarse más de una vez en el mismo torneo.
   Contiene las excepciones manuales de cómputo para FIDE y FADA, que se
   aplican a ambos jugadores.

##### Campos propuestos por tabla

Son los campos principales acordados hasta ahora; los cálculos y sus reglas
podrían requerir otros datos.
Cada tabla tendrá una clave primaria `uint`; las referencias indican relaciones
con otras tablas.

| Tabla | Campos principales |
|---|---|
| **Jugador** | Id, nombre, año de nacimiento opcional, género opcional, club opcional y K FIDE para nuevas participaciones (inicialmente 20). |
| **Federación** | Id y nombre. |
| **Identificador de jugador** | Id, referencia al jugador, referencia a la federación emisora y número de identificación. |
| **Torneo** | Id, nombre, fecha de inicio, fecha de fin opcional, ubicación opcional, ritmo de juego, si es válido para FIDE, federación nacional opcional y factor K nacional común opcional. |
| **Participación** | Id, referencia al torneo, referencia opcional al jugador, club opcional, Elo FIDE y FADA y factores K FIDE y FADA personalizables. |
| **Ronda** | Id, referencia al torneo y número de ronda. |
| **Partida** | Id, referencia a la ronda, resultado compartido, datos de incomparecencia y excepciones de cómputo para FIDE y FADA. |
| **Resultado de ronda** | Id, referencias a la ronda y a la participación, referencia opcional a la partida, datos del bye y variaciones FIDE y FADA del jugador. |

El Elo es obligatorio para los sistemas aplicables al torneo y `0` significa
que el jugador no tiene Elo en ese sistema. El K FIDE del jugador se propone
al crear una participación; los cálculos usan el K de la participación. El K
FADA propio es opcional: si no se personaliza, se usa el del torneo cuando
la federación nacional del torneo es FADA. El
resultado de una partida puede estar pendiente; las variaciones se calculan
cuando proceda. El club se guarda como texto y los tipos de bye quedan por
concretar. En el esquema inicial, los Elo son opcionales
para conservarlos al desactivar un sistema; la obligatoriedad según el torneo
se validará al conectar los servicios.

La partida guarda un resultado explícito desde la perspectiva del primer
participante; los resultados de ronda indican si corresponden al primero o al
segundo. Las excepciones de cómputo son opcionales: `null` representa el
modo automático. Las comprobaciones de exactamente dos participantes por
partida, rivales repetidos y coherencia de resultados e incomparecencias
quedan pendientes en la lógica de aplicación.

Queda pendiente concretar los tipos de resultado, su puntuación y sus efectos
en cada cálculo.

##### Ejemplo: una partida y un bye

En la primera ronda de un torneo, Ana juega contra Luis y un tercer
participante recibe un bye:

| Registro | Relación | Resultado |
|---|---|---|
| Partida | Ronda 1 | Ana gana a Luis |
| Resultado de ronda | Ana, ronda 1 y la partida | Victoria, derivada de la partida |
| Resultado de ronda | Luis, ronda 1 y la misma partida | Derrota, derivada de la partida |
| Resultado de ronda | Tercer participante, ronda 1, sin partida | Bye y puntos concedidos |

Cada jugador, incluido el participante anónimo si lo hubiera, tiene una
participación en ese torneo. Sus variaciones de Elo se guardan por separado
en sus resultados de ronda cuando corresponda.

Los Elo y factores K FIDE y FADA se guardarán por participación. El torneo
guarda un K común vinculado a su federación nacional. Los cálculos de FEGAXA
y otras federaciones requieren definir e implementar sus propias reglas;
seleccionarlas no implica que esos cálculos estén disponibles.

Queda pendiente concretar las reglas de cálculo y la forma de conservar el
histórico de federaciones de pertenencia del jugador. Los ajustes generales
existentes no se muestran; no se propone eliminarlos.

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
7. Permitir seleccionar una federación nacional del catálogo, además de FIDE,
   o utilizar solo uno de ambos. El K nacional se asocia a la federación
   seleccionada. Calcular el factor K de FADA en función del tiempo de juego y
   permitir que el usuario lo modifique; las reglas de FEGAXA y otras
   federaciones quedan pendientes.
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
