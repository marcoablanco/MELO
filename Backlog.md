# Backlog de Notelo

## Objetivo

Crear una aplicación personal para Android e iOS que permita introducir
torneos, jugadores y partidas y calcular la variación de Elo FIDE y nacional.
Los datos se guardan localmente, sin servidor propio, y las funciones
principales deben funcionar sin conexión.

El [esquema de navegación](Navegacion.md) describe la idea general de las
pantallas, no el estado de su implementación.

## Estado actual

1. La aplicación ya permite gestionar torneos y jugadores, y consultar el
   catálogo semilla de federaciones y participaciones guardadas localmente. El
   Dashboard da acceso a torneos, búsqueda y creación de jugadores, favoritos y
   ajustes.
2. El detalle del torneo muestra sus datos y participantes, permite editar o
   eliminar el torneo y añadir participantes guardados, favoritos o anónimos.
   Los favoritos se revisan y editan antes de incorporarlos; no se añaden
   automáticamente. Los Elo y variaciones muestran cuándo no se han introducido
   o calculado.
3. Las fichas de jugadores permiten buscar, crear, editar, eliminar, gestionar
   identificadores y favoritos, y consultar torneos asociados. Al borrar un
   jugador, sus participaciones, Elo y resultados se conservan como anónimos.
4. Se validan identificadores y Elo al añadir participantes o activar sistemas
   de valoración en un torneo existente. Se conservan los Elo al desactivar un
   sistema y no se inventan cálculos automáticos.
5. Las pantallas de participación permiten introducir, consultar, modificar,
   desvincular y volver a vincular participantes anónimos. Los emparejamientos,
   las rondas y la resolución asistida de duplicados siguen pendientes.
6. La app sirve para llevar un registro manual por torneo: permite guardar y
   consultar el Elo FIDE y, para FADA, el Elo nacional de cada participación,
   además de consultar en la ficha del jugador un historial cronológico de
   esos valores manuales por torneo y abrir los torneos asociados. No se pueden
   introducir rondas ni partidas y no se calculan variaciones automáticamente;
   la pantalla avisa de esta limitación. Se conservan los servicios anteriores
   de descarga y cálculo, pero no se conectan al flujo nuevo ni se consultan
   fuentes web automáticamente.
7. Las compilaciones Android Debug y Release pasan. Se añadieron workflows de
   GitHub Actions para ejecutar tests y generar artefactos Android Release
   firmados por canal. Los tests y la generación del artefacto preview han
   pasado en GitHub. Se ha configurado la publicación de releases estables y
   prereleases, pendiente de verificar en GitHub. La política de privacidad, la
   revisión de analíticas, las copias de seguridad y la preparación de la
   ficha/declaración de Google Play siguen pendientes. Tampoco se ha verificado
   una compilación de iOS, por lo que la app aún no está lista para publicar.

## Features

Las casillas recogen trabajo pendiente o parcialmente implementado. El orden
es una propuesta y algunas tareas dependen de otras features o de decisiones
todavía abiertas.

### 1. Torneos

**Interfaz**

- [x] Completar el detalle con los datos del torneo y sus participantes.
- [x] Permitir eliminar torneos, eliminando sus datos dependientes y conservando
  los jugadores del catálogo.
- [x] Proponer jugadores favoritos desde el detalle para que el usuario revise
  los datos antes de añadirlos; no incorporarlos automáticamente.
- [x] Mostrar en la lista el Elo y la variación FIDE/nacional; indicar cuando
  una variación todavía no está calculada.

**Lógica**

- [x] Al añadir un sistema de Elo, exigir a los jugadores no anónimos los
  identificadores necesarios y a todos los participantes el Elo correspondiente.
- [x] Al quitar un sistema de Elo, conservar los Elo de los participantes y
  borrar los cálculos de ese sistema; al volver a activarlo, permitir revisar y
  corregir los Elo conservados.
- [x] Al eliminar un torneo, eliminar sus participaciones, partidas y cálculos,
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

**Base de datos**

- [x] Mantener FIDE, FADA y FEGAXA como datos semilla intrínsecos de la app.
- [x] Consultar el catálogo semilla desde jugadores y torneos; el usuario no
  puede crear, renombrar ni eliminar federaciones.
- [ ] Incorporar nuevas federaciones mediante cambios del catálogo semilla de
  la app y su migración de base de datos.

El catálogo es parte de la aplicación, no una preferencia ni contenido
administrable por el usuario. Las federaciones se irán añadiendo mediante
actualizaciones de la app.

### 3. Jugadores

**Interfaz**

- [x] Permitir consultar, crear, editar, buscar y eliminar jugadores, y
  habilitar sus accesos en el Dashboard.
- [ ] Permitir gestionar sus identificadores y avisar de los duplicados para
  que el usuario revise los registros. Se impiden duplicados y se notifica el
  conflicto, pero aún no hay flujo para revisar y resolver registros.
- [x] Permitir marcar y desmarcar jugadores como favoritos y destacarlos
  en el Dashboard.

**Lógica**

- [x] Reutilizar los datos de jugadores guardados al introducir o buscar su
  identificador. Mantener separados los registros sin identificador o
  potencialmente contradictorios, sin fusionarlos automáticamente.
- [x] Permitir fichas sin identificadores. Impedir eliminar un identificador
  necesario para un torneo en el que participa el jugador.
- [x] Al eliminar un jugador del catálogo, conservar sus participaciones como
  anónimas, junto con sus partidas y datos.
- [x] Mostrar el nombre actual del jugador también en sus torneos anteriores.
- [x] Utilizar los favoritos como propuesta desde el detalle del torneo y
  permitir revisar la participación antes de añadirla.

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

- [x] Permitir añadir, consultar y editar participantes de un torneo,
  incluyendo club, Elo y factores K.
- [x] Permitir añadir participantes anónimos sin identificador y vincularlos
  posteriormente a jugadores guardados desde el detalle de la participación.
- [ ] Avisar si el jugador vinculado ya participa y permitir revisar y resolver
  la duplicidad sin fusionar participaciones automáticamente. La duplicidad se
  impide y se informa, pero aún no puede revisarse ni resolverse desde la app.
- [x] Permitir quitar un jugador del torneo sin eliminar su ficha del catálogo,
  convirtiendo la participación en anónima y conservando sus resultados.

**Lógica**

- [x] Exigir a los jugadores no anónimos el identificador de cada sistema
  aplicable: FIDE para FIDE y el de la federación nacional para su torneo.
  Aplicar la validación al añadir un jugador conocido.
- [x] Exigir Elo para cada sistema disponible, también a los anónimos. El valor
  `0` significa que el jugador aún no tiene Elo en ese sistema. La introducción
  de Elo nacional solo está disponible para FADA.
- [x] Al añadir un jugador conocido, proponer el Elo guardado en su última
  participación anterior por fecha de inicio, sin sumarle la variación
  estimada. No usar torneos posteriores; dejar vacío cualquier Elo ausente y
  permitir corregir la propuesta.
- [x] Proponer el K FIDE del jugador y actualizar el del jugador cuando se
  guarde otro valor en una participación, sin alterar torneos anteriores.
- [x] Usar el K FADA de la participación si está personalizado; en caso
  contrario, usar el K común del torneo cuando su federación sea FADA.
- [x] Al quitar un jugador del torneo, convertir su participación en anónima,
  sin sus identificadores y conservando sus partidas.

**Base de datos**

- [x] Completar el acceso a participaciones, conservando por separado el club,
  Elo y K de cada torneo.
- [x] Garantizar que cada participación pertenece a un torneo y tiene cero o un
  jugador vinculado, sin duplicar un jugador guardado en el mismo torneo.

El club se guarda como texto. Los Elo pueden permanecer opcionales en el
esquema para conservarlos al desactivar un sistema; su obligatoriedad se
valida según el torneo.

El Elo introducido aquí es un registro manual asociado a la participación en
ese torneo; no es un cálculo ni un historial agregado de progresión del jugador.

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
- [x] Mostrar en la ficha del jugador el historial cronológico de los Elo FIDE
  y FADA guardados manualmente en sus participaciones. No se calculan ni se
  agregan variaciones entre torneos.
- [ ] Ofrecer un resumen calculado de la progresión del Elo del jugador entre
  torneos, una vez que se implementen las reglas de cálculo.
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

- [x] Guardar por separado las variaciones FIDE y FADA de cada jugador en su
  resultado de ronda. Obtener el total de la participación sumando las
  variaciones disponibles, sin duplicarlo en la base de datos. Si no existen
  variaciones calculadas, el total permanece sin calcular.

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

### 9. Compilación y distribución de pruebas

- [x] Ejecutar tests y compilar en pushes a `main` y `develop` mediante
  workflows reutilizables separados.
- [x] Preparar artefactos Android Release firmados, identificables como
  `stable` o `preview`, manteniendo el mismo application ID y firma para
  permitir actualizaciones entre canales.
- [x] Mantener Firebase y las tiendas fuera del flujo de CI; una futura
  distribución deberá reutilizar los artefactos ya generados.
- [ ] Verificar en GitHub la publicación de una prerelease desde `develop` y
  una release estable desde `main`, cada una con su APK firmado.
- [ ] Configurar el secreto `APPLICATION_INSIGHTS_CONNECTION_STRING` en GitHub
  Actions y verificar el arranque de la APK publicada. La prerelease anterior
  falla al iniciar porque no incluye la configuración de analíticas.
- [ ] Verificar la clave persistente de firma y los secretos
  `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASSWORD`, `ANDROID_KEY_ALIAS`
  y `ANDROID_KEY_PASSWORD` en GitHub Actions. La compilación firmada terminó
  correctamente, pero queda pendiente verificar la firma y las actualizaciones.
- [ ] Ejecutar los workflows en GitHub y confirmar que las APK Release se
  instalan y actualizan entre `stable` y `preview`.

La compilación falla intencionadamente si no están configurados los secretos
de firma; no se debe generar una firma temporal que impida instalar
actualizaciones entre canales. La guía está en
`.github/workflows/README.md`.

## Decisiones pendientes

1. ¿Cuáles son las fórmulas y reglas vigentes de FIDE y FADA, incluidos los
   tipos de resultado, puntuaciones, excepciones y datos necesarios? ¿Qué
   ocurre cuando falta alguno de esos datos?
2. ¿Cómo se detectan y resuelven inconsistencias y posibles duplicados de
   jugadores, sin fusionarlos automáticamente?
3. ¿Cómo conservar históricamente las federaciones de pertenencia de un
   jugador? No se añadirá una tabla para ese histórico en el modelo inicial.
4. ¿Qué eventos y errores se enviarán definitivamente a Application Insights?
5. ¿Se añadirá la importación y exportación? En ese caso, ¿qué formato se
   utilizará: XML, CSV u otro?

## Funcionalidades por valorar

1. Importar y exportar torneos mediante archivos que el usuario pueda guardar
   o compartir. Antes de compartirlos, informar de los datos incluidos y de
   que eliminar un torneo no elimina los archivos exportados.
2. Aprovechar los datos almacenados para realizar cálculos conjuntos de varios
   torneos.
