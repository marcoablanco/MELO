# Backlog de Notelo

## Objetivo

Crear una aplicación personal para Android e iOS que permita introducir
torneos, jugadores y partidas y calcular la variación de Elo FIDE y nacional.
Los datos se guardan localmente, sin servidor propio, y las funciones
principales deben funcionar sin conexión.

El [esquema de navegación](Navegacion.md) describe la idea general de las
pantallas, no el estado de su implementación.

## Estado actual

1. Existe el esquema inicial de SQLite para jugadores, federaciones,
   identificadores, torneos, participaciones, rondas, partidas y resultados.
   Las migraciones se aplican al iniciar.
2. El Dashboard muestra los torneos guardados y permite crearlos, buscarlos y
   abrirlos. Se pueden guardar y editar los datos del torneo; su detalle muestra
   el nombre y permite eliminar el torneo con sus datos dependientes, conservando
   los jugadores del catálogo. El editor propone el K de FADA según el ritmo de
   juego y permite modificarlo.
3. El catálogo de jugadores ya tiene modelos, persistencia, búsqueda por nombre
   o identificador, gestión de identificadores y favoritos; sus pantallas siguen
   siendo esqueletos. La gestión de federaciones ya permite consultar, crear,
   corregir nombres y eliminar federaciones no referenciadas.
4. Ajustes permite consultar y cambiar el consentimiento de analíticas y acceder
   a la gestión de federaciones. La política de privacidad y la revisión final de
   analíticas siguen pendientes.
5. Se conservan servicios anteriores de descarga y cálculo, pero los cálculos
   aún no están conectados al nuevo modelo. No se consultan fuentes web
   automáticamente.

## Features

Las casillas recogen trabajo pendiente o parcialmente implementado. El orden
es una propuesta y algunas tareas dependen de otras features o de decisiones
todavía abiertas.

### 1. Torneos

**Interfaz**

- [ ] Completar el detalle con los datos del torneo y sus participantes.
- [x] Permitir eliminar torneos, eliminando sus datos dependientes y conservando
  los jugadores del catálogo.
- [ ] Proponer los jugadores favoritos al crear un torneo para que el usuario
  decida cuáles añadir.
- [ ] Mostrar en la lista la variación FIDE y nacional de cada participación
  cuando esté disponible; dejar vacío lo aún no calculado.

**Lógica**

- [ ] Al añadir un sistema de Elo, exigir a los jugadores no anónimos los
  identificadores necesarios y a todos los participantes el Elo correspondiente.
- [ ] Al quitar un sistema de Elo, conservar los Elo de los participantes y
  borrar los cálculos de ese sistema; al volver a activarlo, proponer los Elo
  conservados y permitir corregirlos.
- [ ] Al eliminar un torneo, eliminar sus participaciones, partidas y cálculos,
  conservando los jugadores del catálogo.

**Base de datos**

- [x] Revisar el acceso y la eliminación de los datos asociados al torneo; la
  eliminación mediante el servicio y la conservación de jugadores están
  cubiertas por pruebas de integración.

El torneo guarda nombre, fecha de inicio obligatoria, fecha de fin y ubicación
opcionales, ritmo de juego, validez FIDE, federación nacional opcional y K
nacional común opcional. Puede contar para FIDE, para una federación nacional
o para ambos.

### 2. Federaciones

**Interfaz**

- [x] Permitir consultar y añadir federaciones, corregir sus nombres e intentar
  eliminarlas con avisos claros.

**Lógica**

- [x] Avisar de nombres duplicados y no permitir eliminar una federación en uso.
- [x] Reflejar las correcciones de nombre en jugadores, participaciones e
  identificadores asociados.

**Base de datos**

- [x] Completar el acceso al catálogo, que incluye inicialmente FIDE, FADA y
  FEGAXA, y permite añadir otras federaciones.

### 3. Jugadores

**Interfaz**

- [ ] Permitir consultar, crear, editar, buscar y eliminar jugadores, y
  habilitar sus accesos en el Dashboard.
- [ ] Permitir gestionar sus identificadores y avisar de los duplicados para
  que el usuario revise los registros.
- [ ] Permitir marcar y desmarcar varios jugadores como favoritos y destacarlos
  en el Dashboard.

**Lógica**

- [x] Reutilizar los datos de jugadores guardados al introducir o buscar su
  identificador. Mantener separados los registros sin identificador o
  potencialmente contradictorios, sin fusionarlos automáticamente.
- [ ] Permitir fichas sin identificadores. Impedir eliminar un identificador
  necesario para un torneo en el que participa el jugador.
- [ ] Al eliminar un jugador del catálogo, conservar sus participaciones como
  anónimas, junto con sus partidas y datos.
- [ ] Mostrar el nombre actual del jugador también en sus torneos anteriores.
- [ ] Utilizar los favoritos como propuesta al crear un torneo, sin añadirlos
  automáticamente.

**Base de datos**

- [x] Completar el acceso a jugadores e identificadores: nombre, año de
  nacimiento, género y club opcionales, y K FIDE para nuevas participaciones,
  inicialmente 20.
- [x] Guardar si cada jugador es favorito.
- [x] Asociar cada identificador a su federación emisora, con un máximo de uno
  por jugador y federación, conservando solo el valor actual.

Los identificadores sirven para buscar e identificar al jugador, no para
decidir qué sistemas de Elo se calculan. La federación emisora no tiene por
qué coincidir con una federación de pertenencia del jugador. El club se guarda
como texto.

### 4. Participaciones

**Interfaz**

- [ ] Permitir añadir, consultar y editar participantes de un torneo,
  incluyendo club, Elo y factores K.
- [ ] Permitir añadir participantes anónimos sin identificador y vincularlos
  posteriormente a jugadores guardados.
- [ ] Avisar si el jugador vinculado ya participa y permitir revisar y resolver
  la duplicidad sin fusionar participaciones automáticamente.
- [ ] Permitir quitar un jugador del torneo sin eliminar su ficha del catálogo.

**Lógica**

- [ ] Exigir a los jugadores no anónimos el identificador de cada sistema
  aplicable: FIDE para FIDE y el de la federación nacional para su torneo.
  Aplicar la misma validación al vincular un anónimo.
- [ ] Exigir Elo para cada sistema aplicable, también a los anónimos. El valor
  `0` significa que el jugador aún no tiene Elo en ese sistema.
- [ ] Al añadir un jugador conocido, proponer el Elo guardado en su última
  participación anterior por fecha de inicio, sin sumarle la variación
  estimada. No usar torneos posteriores; dejar vacío cualquier Elo ausente y
  permitir corregir la propuesta.
- [ ] Proponer el K FIDE del jugador y actualizar el del jugador cuando se
  guarde otro valor en una participación, sin alterar torneos anteriores.
- [ ] Usar el K FADA de la participación si está personalizado; en caso
  contrario, usar el K común del torneo cuando su federación sea FADA.
- [ ] Al quitar un jugador del torneo, convertir su participación en anónima,
  sin sus identificadores y conservando sus partidas.

**Base de datos**

- [ ] Completar el acceso a participaciones, conservando por separado el club,
  Elo y K de cada torneo.
- [ ] Garantizar que cada participación pertenece a un torneo y tiene cero o un
  jugador vinculado, sin duplicar un jugador guardado en el mismo torneo.

El club se guarda como texto. Los Elo pueden permanecer opcionales en el
esquema para conservarlos al desactivar un sistema; su obligatoriedad se
valida según el torneo.

### 5. Rondas y partidas

**Interfaz**

- [ ] Permitir introducir y editar rondas y emparejamientos, incluso con el
  resultado pendiente. Permitir elegir un jugador guardado o un rival anónimo.
- [ ] Registrar rondas sin partida, incluidos descansos, byes y rondas sin
  puntos. Distinguir byes asignados por emparejamiento y solicitados, motivo,
  puntos y si hubo partida disputada.
- [ ] Proponer puntos según el tipo de bye y permitir modificarlos.
- [ ] Registrar incomparecencias con o sin rival, indicando quién no se
  presentó y contemplando que falten ambos jugadores.
- [ ] Permitir incluir o excluir manualmente una partida del cómputo FIDE y
  FADA por separado, o volver al modo automático.

**Lógica**

- [ ] Al elegir un rival guardado que aún no participa, incorporarlo al
  torneo. Impedir que dos jugadores se enfrenten más de una vez en el mismo
  torneo y que una participación tenga más de un resultado por ronda.
- [ ] Derivar los resultados de ambos jugadores de un único resultado
  compartido. Validar participantes, resultados e incomparecencias coherentes.
- [ ] Aplicar las excepciones de cómputo por igual a ambos jugadores y
  conservarlas al editar hasta que se cambien o se vuelva al modo automático.

**Base de datos**

- [ ] Completar el acceso a rondas, partidas y resultados de ronda. Guardar
  cada partida una sola vez, vinculada a dos participaciones distintas de la
  misma ronda y torneo.
- [ ] Guardar el resultado compartido desde la perspectiva del primer
  participante y la posición de cada participante.
- [ ] Guardar en la partida las excepciones independientes para FIDE y FADA;
  `null` representa el modo automático.

Una ronda pertenece a un torneo; cada resultado de ronda pertenece a una
participación y a una ronda, y puede tener una partida asociada. Un bye no
necesita rival ni partida; una partida compartida tiene dos resultados de
ronda. Las puntuaciones predeterminadas y sus efectos en Elo están pendientes
de concretar.

### 6. Cálculos de Elo

**Bloqueo actual**

No se implementarán ni conectarán cálculos automáticos FIDE/FADA hasta
concretar y validar las fórmulas vigentes, los resultados especiales, las
puntuaciones y las excepciones. El backlog no define esas reglas y no se deben
inferir a partir de los servicios antiguos.

**Interfaz**

- [ ] Mostrar los cálculos de cualquier jugador, también durante el torneo y
  mientras existan resultados pendientes, sumando lo ya calculado.
- [ ] Distinguir las estimaciones de los resultados oficiales.

**Lógica**

- [ ] Concretar y validar las reglas y datos necesarios para FIDE y FADA,
  incluidos resultados especiales, incomparecencias y casos sin Elo.
- [ ] Calcular automáticamente cuando haya datos suficientes y el resultado
  sea aplicable. Determinar por sistema si computa y aplicar las excepciones.
- [ ] Al corregir Elo, resultados, K u otros datos que afecten al cálculo,
  conservar las partidas y resultados, invalidar los cálculos afectados,
  incluidos los de los rivales, y recalcular cuando sea posible.
- [ ] Mantener independientes los datos y cálculos FIDE y nacionales. FADA es
  la única federación nacional prevista inicialmente para cálculos; FEGAXA y
  otras requieren definir e implementar sus propias reglas.
- [ ] Revisar la vigencia de las fórmulas.

**Base de datos**

- [ ] Guardar por separado las variaciones FIDE y FADA de cada jugador en su
  resultado de ronda. Obtener el total de la participación sumando las
  variaciones disponibles, sin duplicarlo en la base de datos.

El Elo es propio de cada participación y no cambia automáticamente durante
el torneo. Se podrá valorar una caché de totales si fuera necesaria.

### 7. Ajustes y analíticas

**Interfaz**

- [x] Permitir modificar el consentimiento de analíticas desde Ajustes.
- [ ] Preparar una política de privacidad accesible desde la app y su ficha de
  Google Play, que explique el almacenamiento local, las analíticas remotas y
  la posible exportación.

**Lógica**

- [ ] Revisar los eventos y errores enviados a Application Insights, el
  consentimiento y las condiciones de privacidad. Las funciones principales
  deben seguir disponibles sin conexión; el envío requiere conexión.
- [ ] Mantener ocultas las funcionalidades de búsqueda, descarga y
  actualización basadas en scraping; no consultar fuentes web automáticamente
  en el alcance inicial.

**Base de datos**

- [x] Revisar que los cambios de consentimiento se guarden y se apliquen desde
  Ajustes.

### 8. Copias de seguridad y publicación

**Interfaz**

- [ ] Explicar qué datos se conservan o eliminan mediante las copias de
  seguridad de Android.

**Lógica y base de datos**

- [ ] Revisar qué datos locales incluyen las copias de seguridad de Android.

**Publicación**

- [ ] Completar la declaración de seguridad de datos de Google Play según las
  funcionalidades y dependencias finales.

Los datos de jugadores identificables, incluidos menores, pueden ser
personales. Los datos introducidos o importados pueden contener errores y
deben poder revisarse y modificarse.

## Decisiones pendientes

1. ¿Cuáles son las fórmulas y reglas vigentes de FIDE y FADA, incluidos los
   tipos de resultado, puntuaciones, excepciones y datos necesarios? ¿Qué
   ocurre cuando falta alguno de esos datos?
2. ¿Cómo se detectan y resuelven inconsistencias y posibles duplicados de
   jugadores, sin fusionarlos automáticamente?
3. ¿Cómo conservar históricamente las federaciones de pertenencia de un
   jugador? No se añadirá una tabla para ese histórico en el modelo inicial.
4. ¿Qué eventos y errores se enviarán definitivamente a Application Insights?
5. ¿Cómo se adaptarán la navegación y los diseños al nuevo alcance?
6. ¿Se añadirá la importación y exportación? En ese caso, ¿qué formato se
   utilizará: XML, CSV u otro?

## Funcionalidades por valorar

1. Importar y exportar torneos mediante archivos que el usuario pueda guardar
   o compartir. Antes de compartirlos, informar de los datos incluidos y de
   que eliminar un torneo no elimina los archivos exportados.
2. Aprovechar los datos almacenados para realizar cálculos conjuntos de varios
   torneos.
