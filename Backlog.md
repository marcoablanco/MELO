# Backlog de Notelo

## Objetivo

Crear una aplicación personal para Android e iOS en la que un jugador registre
su actuación en un torneo y consulte una estimación de su variación de Elo
FIDE y nacional, sin tener que introducir el torneo completo. También puede
registrar a otros jugadores y sus partidas, incluso el torneo completo, para
consultar su desempeño. Lo habitual será que los datos del torneo estén
incompletos. Se guardan localmente, sin servidor propio, y las funciones
principales deben funcionar sin conexión.

El [esquema de navegación](Navegacion.md) describe la idea general de las
pantallas, no el estado de su implementación.

## Revisión funcional del código

La aplicación **no está terminada**: muestra y guarda estimaciones FIDE y FADA
de las partidas calculables, pero faltan casos reglamentarios y otras
funcionalidades y verificaciones.

Esta revisión contrasta el objetivo, este backlog y la navegación con el código
de `src\Notelap`, sin ejecutar la aplicación ni comprobar una publicación real.
Las casillas marcadas indican implementación existente, no una certificación de
todos sus recorridos. Las verificaciones en dispositivos y plataformas siguen
pendientes.

### Prioridades identificadas

- [ ] Orientar el flujo principal al jugador: añadir, consultar y corregir sus
  rondas desde su participación, introduciendo solo los datos disponibles de
  cada rival y resultado. No exigir el registro del resto de participantes ni
  de las partidas que el jugador no haya disputado, pero mantener la
  posibilidad de registrarlos y consultar el desempeño de otros jugadores.
  Ver sección 5.
- [ ] Completar los casos de cómputo de rondas y partidas. Las excepciones
  FIDE y FADA se aplican a ambos jugadores de una partida en las estimaciones;
  las propuestas de puntos sin rival deben contrastarse con el reglamento.
- [ ] Definir y validar las reglas necesarias y conectar los cálculos FIDE y
  FADA de la sección 6 a las partidas y resultados. Mostrar las variaciones
  estimadas sin presentarlas como oficiales.
- [x] Permitir preparar los datos exigidos para activar FIDE o FADA en un
  torneo existente. Para preparar FADA desde otra federación nacional, primero
  hay que desactivar esta última.
- [ ] Revisar el flujo de identificadores duplicados: hoy se puede confirmar y
  guardar un identificador usado por otro jugador, pero no se muestran los
  candidatos en ese diálogo ni hay una resolución asistida. Definir el
  comportamiento deseado antes de cambiarlo.
- [x] Actualizar los resultados de la búsqueda de jugadores al regresar tras
  crear o editar uno, conservando el filtro de federación.
- [ ] Revisar la usabilidad de la búsqueda y selección de jugadores y del
  detalle del torneo, incluidos nombres duplicados y listas vacías. La búsqueda
  ofrece actualmente nombres en un selector y el detalle del torneo reúne sus
  datos y acciones en una sola pantalla.
- [ ] Verificar de extremo a extremo crear, editar, cancelar y volver atrás en
  torneos, jugadores y participaciones, incluidas las búsquedas y vinculación
  de jugadores. Las pruebas de ViewModel no sustituyen la comprobación de la
  pila de navegación real.
- [ ] Comprobar el flujo de recuperación cuando falla la inicialización: el
  splash muestra un error, pero no ofrece reintentar en la misma instancia.
- [ ] Completar y verificar privacidad, copias, publicación y compatibilidad
  Android/iOS de las secciones 7 a 9. El código y una compilación anterior no
  confirman instalaciones, actualizaciones ni publicación actuales.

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
4. Los identificadores y Elo desconocidos pueden dejarse sin introducir. Se
   conservan los Elo al desactivar un sistema; las estimaciones se calculan a
   partir de las partidas con datos suficientes.
5. Las pantallas de participación permiten introducir, consultar, modificar,
   desvincular y volver a vincular participantes anónimos, además de abrir y
   registrar sus rondas. Los emparejamientos automáticos y la resolución
   asistida de duplicados siguen pendientes.
6. La app sirve para llevar un registro manual por torneo: permite guardar y
   consultar el Elo FIDE y, para FADA, el Elo nacional de cada participación,
   además de consultar en la ficha del jugador un historial cronológico de
   esos valores manuales por torneo y abrir los torneos asociados. Se pueden
   gestionar rondas y partidas y obtener estimaciones de variaciones. Se conservan los servicios anteriores
   de descarga y cálculo, pero no se conectan al flujo nuevo ni se consultan
   fuentes web automáticamente.
7. Se han realizado anteriormente compilaciones Android Debug y Release. Se
   añadieron workflows de GitHub Actions para ejecutar tests y generar
   artefactos Android Release firmados por canal. Los tests y la generación
   del artefacto preview han pasado en GitHub. Se ha configurado la publicación
   de releases estables y prereleases, pendiente de verificar en GitHub. La
   política de privacidad, la revisión de analíticas, las copias de seguridad
   y la preparación de la ficha/declaración de Google Play siguen pendientes.
   Tampoco se ha verificado una compilación de iOS, por lo que la app aún no
   está lista para publicar.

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

- [x] Permitir activar un sistema de Elo aunque falten identificadores o Elo
  de participantes; las partidas sin datos suficientes no se calculan.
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
  que el usuario revise los registros. Se advierte antes de guardar un
  identificador compartido y el usuario puede confirmarlo, pero aún no hay
  flujo para revisar y resolver los registros coincidentes.
- [x] Permitir marcar y desmarcar jugadores como favoritos y destacarlos
  en el Dashboard.

**Lógica**

- [x] Reutilizar los datos de jugadores guardados al introducir o buscar su
  identificador mediante la búsqueda y selección explícita del jugador.
  Mantener separados los registros sin identificador o potencialmente
  contradictorios, sin fusionarlos automáticamente.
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
  El formulario general exige nombre; el formulario personal admite también
  un rival sin nombre y con Elo opcional.
- [ ] Avisar si el jugador vinculado ya participa y permitir revisar y resolver
  la duplicidad sin fusionar participaciones automáticamente. La duplicidad se
  impide y se informa, pero aún no puede revisarse ni resolverse desde la app.
- [x] Permitir quitar un jugador del torneo sin eliminar su ficha del catálogo,
  convirtiendo la participación en anónima y conservando sus resultados.

**Lógica**

- [x] Permitir participantes vinculados o anónimos sin identificadores o Elo
  conocidos. El valor `0` significa que el jugador aún no tiene Elo en ese
  sistema, no que se desconozca. La introducción de Elo nacional solo está
  disponible para FADA.
- [x] Al añadir un jugador conocido, proponer el Elo guardado en su última
  participación anterior por fecha de inicio, sin sumarle la variación
  estimada. No usar torneos posteriores; dejar vacío cualquier Elo ausente y
  permitir corregir la propuesta.
- [x] Proponer el K FIDE del jugador y actualizar el del jugador cuando se
  guarde otro valor en una participación, sin alterar torneos anteriores.
- [x] Usar el K FADA de la participación si está personalizado; en caso
  contrario, usar el K común del torneo cuando su federación sea FADA.
  Si tampoco hay K común, la estimación usa el K correspondiente al ritmo.
  Los valores ya guardados se conservan como personalizados, ya que no es
  posible distinguir con seguridad los introducidos de los copiados antes.
- [x] Al quitar un jugador del torneo, convertir su participación en anónima,
  sin sus identificadores y conservando sus partidas.

**Base de datos**

- [x] Completar el acceso a participaciones, conservando por separado el club,
  Elo y K de cada torneo.
- [x] Garantizar que cada participación pertenece a un torneo y tiene cero o un
  jugador vinculado, sin duplicar un jugador guardado en el mismo torneo.

El club se guarda como texto. Los Elo son opcionales y pueden conservarse al
desactivar un sistema.

El Elo introducido aquí es un registro manual asociado a la participación en
ese torneo; no es un cálculo ni un historial agregado de progresión del jugador.

### 5. Rondas y partidas

Se pueden consultar, crear, renumerar y eliminar rondas desde el detalle del
torneo. Su eliminación requiere confirmación y borra sus datos dependientes.
Las partidas y resultados sin rival se pueden crear, editar y borrar; los
puntos de los byes se proponen y pueden modificarse. Se pueden abrir los formularios
existentes para incorporar jugadores al torneo desde la pantalla de partidas.
Las excepciones de cómputo se guardan en la partida y se conservan al editarla;
se aplican a ambos jugadores en las estimaciones. Desde la participación se
pueden consultar sus resultados y añadir una partida; su formulario solicita
la ronda junto con el resto de datos y selecciona automáticamente al jugador
en blancas. Permite intercambiar los jugadores y buscar o crear uno para
cualquiera de los lados. La partida se considera disputada por defecto y
solo se muestran las ausencias al indicar que no se disputó. Los resultados
sin rival se registran mediante una acción independiente desde la participación.
Al abrir un resultado existente se muestra su formulario correspondiente; el
número de ronda no se modifica desde él.

**Interfaz**

- [x] Añadir en el detalle de la participación un acceso visible para
  registrar una ronda del jugador y mostrar sus rondas y resultados.
- [x] Separar el registro de partidas y de resultados sin rival desde el
  detalle de la participación, y abrir el formulario adecuado al editarlos.
- [x] Permitir intercambiar blancas y negras y buscar o crear jugadores desde
  cualquiera de los dos lados de una partida personal. Al seleccionar o
  crear un jugador se incorpora o reutiliza su participación en el torneo y
  se devuelve la selección al formulario.
- [x] Permitir introducir directamente en la partida un rival anónimo solo
  con su Elo, sin exigir nombre, ficha de jugador ni otros datos. Distinguirlo
  de un resultado sin rival y permitir consultar y corregir el Elo introducido.
  Cada partida nueva crea su propia participación sin nombre; al editarla se
  impide modificarla si tiene otros resultados. El guardado es transaccional.
  La comprobación visual en dispositivo sigue pendiente.
- [ ] Verificar en dispositivo el recorrido personal completo, incluidos
  crear, buscar, cancelar y volver desde cada lado, y la edición de resultados
  sin rival y partidas ya guardadas.
- [x] Permitir introducir número de ronda, rival, Elo conocidos y resultado
  desde la perspectiva del jugador, sin registrar todas las participaciones
  del torneo. Facilitar la selección de un rival existente o la introducción
  de sus datos disponibles sin obligar a crear una ficha de jugador.
- [x] Permitir consultar, corregir y eliminar cada ronda o resultado propio,
  incluidos resultados pendientes, byes e incomparecencias; confirmar las
  eliminaciones y explicar su efecto sobre la estimación.
- [x] Mostrar tras cada cambio la estimación actualizada y distinguir las
  partidas pendientes o no calculables, sin presentarla como resultado oficial.
- [x] Permitir introducir y editar rondas y emparejamientos, incluso con el
  resultado pendiente. Permitir elegir un jugador guardado o un rival anónimo.
- [x] Mostrar las rondas de un torneo y permitir abrirlas desde su detalle.
  Definir también la edición y eliminación de rondas y partidas y cómo se
  conservan o invalidan sus resultados y cálculos. Las ediciones de partidas
  invalidan los cálculos de ambos jugadores; al eliminar se borran los datos
  dependientes, no los participantes.
- [x] Registrar rondas sin partida, incluidos descansos, byes y rondas sin
  puntos. Distinguir byes asignados por emparejamiento y solicitados, motivo,
  puntos y si hubo partida disputada.
- [x] Proponer puntos según el tipo de bye y permitir modificarlos: 1 para
  asignado, 0,5 para solicitado y 0 para descanso, ronda sin puntos o
  incomparecencia. Son propuestas, no reglas oficiales del torneo.
- [x] Registrar incomparecencias con o sin rival, indicando quién no se
  presentó y contemplando que falten ambos jugadores.
- [x] Permitir incluir o excluir manualmente una partida del cómputo FIDE y
  FADA por separado, o volver al modo automático.

**Lógica**

- [x] Adaptar las validaciones y el guardado al flujo personal: reutilizar una
  ronda ya existente cuando corresponda, evitar duplicar el resultado del
  jugador y no exigir identificadores ni datos del rival que no sean
  imprescindibles para registrar la ronda. Las rondas se reutilizan y los
  rivales pueden guardarse sin identificadores o Elo conocidos.
- [ ] Mantener coherentes los resultados compartidos cuando ambos jugadores
  estén registrados; al corregir o eliminar una partida, preservar los datos
  ajenos que correspondan e invalidar y recalcular las estimaciones afectadas.
- [x] Permitir consultar estimaciones de otros jugadores con las partidas
  disponibles, tanto si se ha registrado el torneo completo como si no.
- [ ] Calcular con los datos disponibles y las excepciones indicadas, sin
  inventar datos ausentes; conservar las rondas aunque no sean calculables.
- [x] Al elegir un rival guardado que aún no participa, incorporarlo al
  torneo. Impedir que dos jugadores se enfrenten más de una vez en el mismo
  torneo y que una participación tenga más de un resultado por ronda.
- [x] Derivar los resultados de ambos jugadores de un único resultado
  compartido. Validar participantes, resultados e incomparecencias coherentes.
- [x] Conservar las excepciones de cómputo compartidas al editar la partida,
  hasta que se cambien o se vuelva al modo automático.
- [x] Aplicar las excepciones de cómputo por igual a ambos jugadores en las
  estimaciones del punto 6.

**Base de datos**

- [x] Completar el acceso a rondas, partidas y resultados de ronda. Guardar
  cada partida una sola vez, vinculada a dos participaciones distintas de la
  misma ronda y torneo.
- [x] Guardar el resultado compartido desde la perspectiva del primer
  participante y la posición de cada participante.
- [x] Guardar en la partida las excepciones independientes para FIDE y FADA;
  `null` representa el modo automático.
- [ ] Revisar el modelo y las operaciones de persistencia para admitir el
  flujo personal y rivales con datos incompletos, conservando los datos ya
  guardados y evitando registros huérfanos o duplicados.

**Verificación**

- [ ] Cubrir el recorrido desde la participación: añadir rondas con rival
  nuevo o existente, resultado pendiente o definitivo y resultado sin rival;
  editar y eliminar, volver a la pantalla y comprobar la estimación.
- [ ] Verificar el registro opcional de otros jugadores y sus partidas y la
  consulta de sus estimaciones en torneos incompletos y completos.
- [ ] Probar concurrencia, errores de guardado y compatibilidad con los
  torneos y partidas existentes, además de verificar el recorrido en Android
  e iOS cuando estén disponibles.

Una ronda pertenece a un torneo; cada resultado de ronda pertenece a una
participación y a una ronda, y puede tener una partida asociada. Un bye no
necesita rival ni partida; una partida compartida tiene dos resultados de
ronda. Los efectos de estos resultados en Elo están pendientes de concretar.

### 6. Cálculos de Elo

**Bloqueo actual**

Los servicios de FIDE, FADA y FEGAXA se registran por separado. Las vistas de
participación calculan de nuevo estimaciones a partir de una instantánea de las
partidas actuales y las guardan por jugador y partida en la misma transacción.
FIDE usa la tabla oficial y la K indicada (20 por defecto); FADA usa la fórmula
logística aproximada y, a falta de una K indicada, la propuesta según el ritmo.
FEGAXA todavía no calcula.

En modo automático se exige que la partida figure como jugada, sin
incomparecencias, con resultado y datos suficientes. Para FIDE se usan los
umbrales de 60, 90 y 120 minutos en función del Elo de ambos jugadores; para
FADA se requieren al menos 3 minutos equivalentes. Las excepciones manuales
permiten incluir o excluir la partida para cada sistema, pero no suplen los
datos necesarios para calcular. Los totales son parciales: no incluyen
partidas pendientes o que no puedan calcularse.

La [normativa FADA de junio de 2025](https://fadajedrez.com/wp/wp-content/uploads/2025/06/Normativa-Elo-FADA-2025.pdf),
artículo 8, admite la fórmula logística como aproximación, limita a 400 puntos
la diferencia y establece los tramos de K implementados. También exige usar el
mayor de los Elo FADA y FIDE cuando existen ambos; el servicio ya lo tiene en
cuenta. Quedan por resolver el uso opcional de Elo FIDE cuando falta el FADA,
el Elo inicial y otros casos especiales que las estimaciones aún no cubren.

Para FIDE deben tenerse en cuenta las condiciones del torneo y los cambios
reglamentarios por fecha, incluida la
[resolución de 2026 sobre ritmos reducidos](https://handbook.fide.com/files/handbook/FC_6030_2026.pdf);
el ritmo por sí solo no basta para decidir todos los casos.

**Interfaz**

- [x] Mostrar los cálculos de cualquier jugador, también durante el torneo y
  mientras existan resultados pendientes, sumando lo ya calculado.
- [x] Mostrar en la ficha del jugador el historial cronológico de los Elo FIDE
  y FADA guardados manualmente en sus participaciones. No se calculan ni se
  agregan variaciones entre torneos.
- [ ] Ofrecer un resumen calculado de la progresión del Elo del jugador entre
  torneos, una vez que se implementen las reglas de cálculo.
- [x] Distinguir las estimaciones de los resultados oficiales.

**Lógica**

- [ ] Concretar y validar las reglas y datos necesarios para FIDE y FADA,
  incluidos resultados especiales, incomparecencias y casos sin Elo.
- [ ] Calcular automáticamente cuando haya datos suficientes y el resultado
  sea aplicable. Determinar por sistema si computa y aplicar por igual a ambos
  jugadores las excepciones compartidas guardadas en la partida.
- [ ] Al corregir Elo, resultados, K u otros datos que afecten al cálculo,
  conservar las partidas y resultados, invalidar los cálculos afectados,
  incluidos los de los rivales, y recalcular cuando sea posible. Las
  estimaciones visibles se recalculan y guardan al consultar las participaciones,
  con lectura y escritura en una transacción. Los casos reglamentarios sin
  implementar siguen pendientes.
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
- [ ] Compilar y probar iOS, incluida la persistencia local, la navegación y
  los requisitos de distribución y privacidad aplicables a esa plataforma.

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
- [ ] Verificar que `APPLICATION_INSIGHTS_CONNECTION_STRING` esté disponible
  en GitHub Actions y que arranque la APK publicada. Una prerelease anterior
  falló al iniciar por falta de configuración; no se ha verificado la nueva.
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
