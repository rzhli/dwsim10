# Gemelo digital

Un gemelo digital es un modelo dinámico que se ejecuta junto a la planta que describe. El Gemelo digital (*Digital Twin*) de DWSIM (DWSIM Patreon, nivel 3, en la interfaz Clásica y en la multiplataforma) conecta un diagrama de flujo dinámico a una planta en funcionamiento mediante OPC UA. El modelo lee lo que lee la planta, al ritmo del reloj de la planta, y calcula lo que la planta debería estar haciendo. Cuando los dos coinciden, el modelo le informa de cosas que la planta no puede medir; cuando se separan, la diferencia le indica que algo cambió en el equipo. La ventana se abre desde **Gemelo digital \> Conexión con la planta y tags** (*Digital Twin \> Plant Connection and Tags*) en la ventana del diagrama de flujo.

El gemelo necesita un diagrama de flujo que se resuelva en modo dinámico, con un integrador y un cronograma. Todo lo que el gemelo sabe (la conexión, el mapa de tags, los parámetros, la configuración del pronóstico, de la reconciliación y de la optimización, las reglas de escritura en la planta y la configuración del servicio) se guarda en el archivo del diagrama de flujo. Las contraseñas se guardan aparte, en el almacén protegido del usuario, de modo que si un colega abre el archivo, obtiene el gemelo sin las contraseñas. El sitio de tutoriales tiene un curso de ocho páginas sobre el gemelo, con el ejemplo del enfriador posterior (aftercooler) y una planta virtual.

La ventana tiene el panel **Datos de la planta** (*Plant data*) a la izquierda, con **Aplicar** (*Apply*), **Revertir** (*Revert*), **Exportar...** (*Export...*) e **Importar...** (*Import...*) en su parte inferior, y las pestañas a la derecha. El botón de flecha a la izquierda de los encabezados de las pestañas oculta el panel, para que las pestañas ocupen toda la ventana, y el mismo botón vuelve a mostrar el panel.

#### La conexión con la planta y el mapa de tags

**La planta virtual:** **Planta virtual...** (*Virtual plant...*) inicia un segundo DWSIM con una copia de la simulación guardada. La copia se ejecuta como una sesión de OTS (*Operator Training*), sirve sus tags mediante OPC UA en la misma computadora y abre su Estación del instructor (*Instructor Station*), donde usted puede cambiar puntos de consigna e inyectar fallas, como ruido, deriva y congelamiento de sensores, válvulas atascadas y una pérdida oculta de carga térmica en un calentador o un enfriador. El gemelo confía en el certificado de ese servidor, asigna los tags y se conecta, de modo que se puede probar todo el gemelo sin una planta.

**La conexión:** con una planta real, el panel **Datos de la planta** (*Plant data*) recibe la URL del servidor, la seguridad (la más segura que ofrezca el servidor, o None solo en redes de prueba cerradas), un nombre de usuario y una contraseña si el servidor los pide, los intervalos de publicación y de muestreo, y el tiempo después del cual un tag que no envía datos se considera obsoleto. El gemelo se suscribe a los tags, guarda la marca de tiempo y la calidad de cada valor, y se reconecta por sí solo. La primera vez que encuentra un servidor, el gemelo se detiene y muestra **Confiar en el certificado del servidor...** (*Trust server certificate...*) con el sujeto, la huella digital y la fecha de vencimiento del certificado; una persona verifica la huella digital con el propietario del servidor antes de aceptarlo. El gemelo nunca confía en un certificado por sí solo, excepto en el de la planta virtual que él mismo inició.

**El mapa de tags:** **Examinar tags de la planta...** (*Browse plant tags...*) abre el espacio de direcciones del servidor, y **Asignar automáticamente** (*Map automatically*) hace coincidir los nombres de los tags de la planta con los objetos y puntos del modelo mediante patrones de nombre como `{tag}.{point}`. Cada tag tiene un rol. Una entrada impulsa el modelo: una alimentación, un punto de consigna, la salida de un controlador o la apertura de una válvula. Una medición también la calcula el modelo, de modo que se comparan los dos valores. Una salida la calcula el modelo y se publica: un sensor virtual o un punto de consigna recomendado. Cada tag tiene además sus unidades de planta, una escala y un desplazamiento, un filtro de primer orden, un límite de picos (si una muestra salta demasiado lejos del último valor bueno, se rechaza), un tiempo después del cual un valor que no cambia se marca como congelado, un valor de seguridad opcional, el ruido de medición (sigma) y una constante de tiempo para la corrección del estado. La tabla siempre muestra las unidades de planta, y muestra las columnas desde la escala hasta el tiempo de corrección solo cuando la casilla **Columnas avanzadas** (*Advanced columns*), sobre la tabla, está marcada.

**Calidad de los datos:** cada tag está en estado Good, Held (la última muestra llegó con un estado malo), Spike, Frozen, Stale o Failsafe. El modelo mantiene el último valor bueno de un tag que no está en estado bueno. El gemelo deja los tags congelados y obsoletos fuera de los residuos, y ajusta sus parámetros solo con datos buenos.




![El mapa de tags del ejemplo del enfriador posterior después de la asignación automática frente a la planta virtual.](images/screens_twin/tags.png)

*El mapa de tags del ejemplo del enfriador posterior después de la asignación automática frente a la planta virtual.*



#### Seguimiento de la planta

**Comenzar a seguir** (*Start following*) ejecuta el modelo como una sesión de OTS (*Operator Training*) cuyo reloj está anclado al reloj de pared: cuando un paso tarda más de lo debido, el paso siguiente comienza de inmediato, y cuando el modelo no puede ponerse al día, la línea de estado indica cuánto retraso lleva. Antes de cada paso, el gemelo escribe las entradas de la planta en el modelo. Con **Los controladores asumen la salida de la planta** (*Controllers take the plant’s output*), cada controlador cuya salida está asignada funciona en manual mientras el gemelo sigue a la planta, y toma su salida del controlador de la planta, de modo que el modelo ve las mismas aperturas de válvulas y cargas térmicas que la planta. Con **Los recipientes parten de los niveles de la planta** (*Vessels start at the plant’s levels*), el primer paso reconstruye el contenido de cada recipiente cuyo nivel difiere del de la planta en más de un 5 %. **Velocidad del modelo** (*Model speed*) se mantiene en 1 para una planta real.

Después de cada paso, el gemelo calcula el residuo de cada tag medido (el valor de la planta menos el valor del modelo), en unidades, como porcentaje del valor de la planta y en sigmas, y su RMS. La pestaña **Valores en vivo** (*Live values*) los lista con la calidad y la marca de tiempo de cada tag. Si un residuo es grande desde el principio, suele provenir del mapa de tags (una entrada que falta, una unidad equivocada); si un residuo crece lentamente, significa que la planta cambió; si un solo tag da un salto, la causa suele ser el instrumento.




![La pestaña Valores en vivo (<em>Live values</em>) mientras el gemelo sigue a la planta virtual: los residuos se mantienen por debajo del 0.1 %.](images/screens_twin/live.png)

*La pestaña Valores en vivo (<em>Live values</em>) mientras el gemelo sigue a la planta virtual: los residuos se mantienen por debajo del 0.1 %.*



En la ventana de DWSIM 3D, cada objeto con tags medidos muestra una etiqueta con sus valores de planta y de modelo y el residuo, y un halo del color de su peor tag: verde por debajo del 2 %, ámbar a partir del 2 %, rojo a partir del 5 %, y gris cuando los datos no son buenos. Si hace clic en un objeto, se abre la tendencia de sus tags, con la planta, el modelo y el último pronóstico. Los visores de nivel de los recipientes, las barras de apertura de las válvulas, los rotores de las bombas y el brillo de los quemadores de los hornos siguen a la planta, y la tecla H oculta y muestra todo esto.




![El gemelo en la ventana de DWSIM 3D: valores de planta y de modelo sobre los equipos.](images/screens_twin/following_3d.png)

*El gemelo en la ventana de DWSIM 3D: valores de planta y de modelo sobre los equipos.*



#### Estado de los equipos y sensores virtuales

**Corrección del estado:** si el contenido de un recipiente se aparta del de la planta, permanece desviado para siempre, porque el modelo no conoce el nivel de la planta. Para cada tag medido con un tiempo de corrección mayor que cero, el gemelo lleva el estado del modelo hacia la medición antes de cada paso: el nivel de un recipiente corrige su masa de líquido, su presión corrige la masa de su vapor, y su temperatura corrige la energía del contenido mediante un flash a la temperatura medida. La asignación automática pone 30 s en el nivel, la presión y la temperatura de cada recipiente.

**Parámetros seguidos:** un parámetro seguido es un número que el gemelo ajusta lentamente para que el residuo de un tag medido tienda a cero. Una ganancia de entrada multiplica una entrada antes de que llegue al modelo (la carga térmica de un calentador o de un enfriador, la apertura de una válvula); una propiedad se escribe en un objeto del modelo (el UA de un intercambiador, el Kv de una válvula, la eficiencia de una bomba). Cada parámetro tiene una dirección, un valor nominal, un rango, una constante de tiempo y el tiempo durante el cual la planta debe estar estable antes de que el parámetro se mueva. El gemelo lo mueve solo mientras la planta está estable y los datos son buenos, y reduce su ritmo a la mitad cada vez que el residuo cambia de signo, para que se estabilice. El valor como porcentaje del nominal es el estado de salud del equipo.

En el ejemplo del enfriador posterior, un parámetro multiplica la salida de TIC-101 (la carga térmica del enfriador) y lo impulsa la temperatura de salida de E-101. Cuando se quita el 30 % de la carga térmica del enfriador en la planta virtual, el controlador de la planta pide más carga y mantiene la salida en su punto de consigna, de modo que los instrumentos de la planta indican valores normales. El modelo, que entrega toda la carga mayor, funciona más frío, y el gemelo reduce la efectividad hasta que se estabiliza en 0.70, lo que se muestra como un 70 % del nominal en rojo sobre el enfriador en la ventana 3D.




![La efectividad de la carga térmica de E-101 se estabilizó en el 70 % del nominal después de una pérdida oculta del 30 % de la carga en la planta virtual.](images/screens_twin/params.png)

*La efectividad de la carga térmica de E-101 se estabilizó en el 70 % del nominal después de una pérdida oculta del 30 % de la carga en la planta virtual.*






![El gemelo mientras aprende la pérdida de carga térmica: los tags del enfriador y su efectividad en rojo.](images/screens_twin/health_3d.png)

*El gemelo mientras aprende la pérdida de carga térmica: los tags del enfriador y su efectividad en rojo.*



**Sensores virtuales:** un tag con el rol de salida es un valor que el modelo calcula y que la planta no mide, como el gas que va a la antorcha. El gemelo lo muestra en la pestaña Valores en vivo, lo marca como valor del modelo en la ventana 3D y lo publica en su propio servidor OPC UA.

#### Historial y reproducción

Mientras está conectado, el gemelo registra la planta: el valor bruto y la calidad de cada tag de la planta. Mientras sigue a la planta, también registra los valores de planta y de modelo de cada tag asignado y el valor de cada parámetro, después de cada paso. El registro se guarda en un archivo CSV comprimido por hora, con un índice, en una carpeta dentro de los datos de aplicación locales del usuario o en una carpeta que usted elija, y se eliminan los archivos más antiguos que el período de retención que usted define. La pestaña **Historial** (*History*) grafica cualquier período, con la planta y el modelo de cada tag en una banda propia, y lo exporta a un archivo CSV.




![La pestaña Historial (<em>History</em>): la carga térmica del enfriador sube en escalón, y la temperatura de salida del modelo baja y se recupera a medida que la efectividad se estabiliza en 0.70.](images/screens_twin/history.png)

*La pestaña Historial (<em>History</em>): la carga térmica del enfriador sube en escalón, y la temperatura de salida del modelo baja y se recupera a medida que la efectividad se estabiliza en 0.70.*



El gemelo también puede ejecutarse sobre un período registrado como si la planta estuviera en vivo, a partir de un archivo CSV (una columna de tiempo y una columna por tag), de su propio historiador o del historial del servidor OPC UA (Historical Access), con una velocidad de reproducción que multiplica la velocidad del modelo. Una reproducción nunca se registra. Cuando se registró una hora de la planta virtual a cinco veces el tiempo real y se reprodujo a diez veces, el resultado quedó dentro del 0.4 % RMS de la ejecución en vivo, tanto desde el historiador como desde el servidor.

#### Pronóstico y escenarios hipotéticos

Entre dos pasos, el gemelo guarda el estado del modelo y lo entrega a un segundo DWSIM sin ventanas, que vuelve a poner los controladores en los modos de los controladores de la planta y avanza hasta el horizonte tan rápido como puede. Media hora de la planta de ejemplo tarda alrededor de un minuto. La pestaña **Pronóstico** (*Forecast*) ejecuta un pronóstico cada pocos minutos (cada 5 minutos, con 30 minutos de anticipación, de forma predeterminada) o a pedido, y un escenario hipotético (what-if) ejecuta el mismo pronóstico con cambios en las entradas en momentos dados. El proceso de trabajo aplica los límites de alarma de la planta, y la línea de estado lista las alarmas que predice con los minutos de anticipación. Después de un escalón en un punto de consigna, el pronóstico a 30 minutos quedó entre 5 y 20 veces más cerca de lo que hizo la planta virtual que si se mantenían los valores actuales. Una ganancia de entrada seguida en la salida de un controlador no se traslada al pronóstico, porque el controlador del pronóstico mueve esa salida por sí mismo; una propiedad seguida sí se traslada.




![Un escenario hipotético: el punto de consigna de salida del enfriador posterior pasa de 45 a 42 °C dentro de un minuto, y el gemelo no predice ninguna alarma.](images/screens_twin/forecast.png)

*Un escenario hipotético: el punto de consigna de salida del enfriador posterior pasa de 45 a 42 °C dentro de un minuto, y el gemelo no predice ninguna alarma.*



#### Escritura en la planta

El gemelo escribe solo los tags que figuran en sus reglas. Cada regla tiene un mínimo y un máximo (si un valor está fuera de ellos, se rechaza), una velocidad máxima de cambio (el gemelo lleva el valor en rampa según el reloj de la planta) y una banda muerta. Una recomendación se escribe en la pestaña **Escritura en la planta** (*Write-back*) como un tag y un valor, seguidos de **Recomendar** (*Recommend*); también se toma del último escenario hipotético con **Recomendar el último escenario hipotético** (*Recommend the last what-if*), o la deja el asistente de IA. En el modo de asesoramiento, que es el predeterminado, una persona selecciona cada recomendación y la aplica con **Aplicar** (*Apply*) o la rechaza con **Rechazar** (*Turn down*). El modo armado las aplica cuando corresponde, dentro de las reglas; para armarlo se necesita una contraseña, de la cual el diagrama de flujo guarda solo un hash con sal, y el estado armado nunca se guarda. **Dejar de escribir** (*Stop writing*) desarma el gemelo, termina todas las rampas y rechaza lo que está en espera. Antes de cada escritura, el gemelo verifica que está conectado a una fuente en vivo, que sigue a la planta, que su residuo RMS y su proporción de datos buenos están dentro de los límites que usted define, y que la calidad del tag es buena.

Un tag de latido (heartbeat) le indica a la lógica de la planta que el gemelo está activo: el gemelo escribe un contador en él cada pocos segundos, y el watchdog de la planta reacciona cuando el contador se detiene. El servidor OPC UA de una sesión de OTS (*Operator Training*), y por lo tanto la planta virtual, tiene una carpeta Watchdog para esto. Cada escritura, rechazo, retención, armado y desarmado se registra en la lista Escrituras (*Writes*), en el registro y en el diario de la sesión. El gemelo también puede publicar sus valores en un servidor OPC UA propio, en el espacio de nombres `urn:dwsim:twin`: el valor de planta y de modelo, el residuo, la calidad y el pronóstico de cada tag, su estado de salud, sus parámetros y el estado de la escritura en la planta, para que los lea un DCS o un historiador.




![La pestaña Escritura en la planta (<em>Write-back</em>): 47 °C aplicados con una rampa de 6 °C/min, y 60 °C rechazados por la regla.](images/screens_twin/writeback.png)

*La pestaña Escritura en la planta (<em>Write-back</em>): 47 °C aplicados con una rampa de 6 °C/min, y 60 °C rechazados por la regla.*



#### Reconciliación de datos

Los residuos comparan cada medición con el modelo de a un tag por vez, de modo que si un residuo crece, no indica si cambió la planta o el instrumento. La reconciliación de datos considera todas las mediciones juntas. Cuando la planta está estable, el gemelo promedia sus entradas y sus tags medidos sobre la ventana de estado estacionario y entrega los promedios a un segundo DWSIM sin ventanas, donde el modelo se ejecuta en estado estacionario. Luego, la reconciliación ajusta algunos valores del modelo para que el modelo concuerde con las mediciones promediadas, cada una ponderada por su sigma: los parámetros seguidos, las presiones de las alimentaciones cuando la casilla **Ajustar las presiones de las alimentaciones** (*Adjust the feed pressures*) está marcada, y las propiedades de objetos listadas en **Entradas adicionales por ajustar** (*Extra inputs to adjust*), cada una dentro de su rango. Cuando un tag no tiene una sigma en el mapa de tags, el gemelo usa su dispersión sobre la ventana, con al menos 0.2 °C para una temperatura y el 1 % del valor para cualquier otra magnitud. En la planta de ejemplo, una reconciliación tarda de 5 a 10 segundos, y el modelo que sigue a la planta continúa ejecutándose mientras ella trabaja.

El gemelo verifica todo el tiempo si la planta está estable, sobre una ventana de los últimos 10 minutos de tiempo de proceso (el reloj de la planta multiplicado por la velocidad del modelo). Cada tag medido debe mantenerse dentro de una dispersión y no debe derivar: si un tag tiene una sigma, se le exigen 8 sigmas de dispersión y 3 sigmas de deriva, y si no la tiene, se le exigen el 2 % y el 1 % de su media. Además, el nivel de un recipiente no debe mover más masa que el 1 % del líquido que fluye por el recipiente durante la ventana. El resultado es la segunda línea del estado de la conexión, por ejemplo `Plant steady since 03:45 (31 tags over 10 min)`. Estos límites se guardan con la configuración del gemelo, en la sección `SteadyState` del archivo que escribe **Exportar...** (*Export...*) y que lee **Importar...** (*Import...*).

La pestaña **Reconciliación** (*Reconciliation*) ejecuta la reconciliación cada pocos minutos mientras la planta está estable (**Reconciliar cada** (*Reconcile every*), 30 minutos de forma predeterminada) o a pedido (**Reconciliar ahora** (*Reconcile now*)), con el solver elegido en **Método** (*Method*). **Tags medidos** (*Measured tags*) lista cada medición con su media, su sigma, el valor reconciliado, el ajuste y el residuo normalizado, que es el ajuste dividido por su propia desviación estándar. **Estimaciones** (*Estimates*) lista lo que ajustó la reconciliación, con su valor inicial, la estimación y su sigma. La suma de los cuadrados de los ajustes normalizados se compara con el límite de chi cuadrado al nivel de confianza que usted define (95 % de forma predeterminada) para la redundancia de las mediciones. Cuando la suma está por debajo del límite, la prueba global se aprueba, y las mediciones concuerdan con el modelo dentro de sus sigmas. Cuando está por encima, al menos una medición está equivocada o el modelo no describe una parte del proceso, y el gemelo marca como sospechoso el tag con el mayor residuo normalizado, en esta pestaña y en la pestaña **Valores en vivo** (*Live values*). La reconciliación no cambia el modelo que sigue a la planta: **Usar las estimaciones en el espejo** (*Use the estimates in the mirror*) copia sus estimaciones de los parámetros seguidos en el gemelo, dentro de sus rangos.

En la planta virtual, un sesgo de sensor hizo que TT-101, el transmisor del controlador de temperatura del enfriador posterior, leyera 3 °C de más. Como TIC-101 mantenía TT-101 en su punto de consigna de 45 °C, el gas salía del enfriador posterior a 42 °C mientras las pantallas de la planta mostraban 45 °C. La reconciliación no aprobó su prueba global, con una suma de 176.57 frente a un límite de 18.31 para 10 grados de libertad, y señaló a TT-101 como sospechoso, con un residuo normalizado de 13.2 y una temperatura reconciliada de 42.56 °C. Cuando se eliminó el sesgo, la prueba se aprobó con 1.59.




![La pestaña Reconciliación (<em>Reconciliation</em>) con un transmisor que lee 3 °C de más: la prueba global no se aprueba y TT-101 es el sospechoso.](images/screens_twin/reconciliation.png)

*La pestaña Reconciliación (<em>Reconciliation</em>) con un transmisor que lee 3 °C de más: la prueba global no se aprueba y TT-101 es el sospechoso.*



#### Optimización en tiempo real

Inmediatamente después de una reconciliación que aprueba la prueba global, el segundo DWSIM parte del estado estacionario reconciliado y mueve los tags de decisión al mejor valor del objetivo dentro de las restricciones. La pestaña **Optimización** (*Optimization*) configura esto. **Optimizar después de cada reconciliación** (*Optimize after each reconciliation*) lo activa, y **Objetivo** (*Objective*) elige si se minimiza o se maximiza. Cada término del objetivo tiene un destino, un nombre, las unidades en que se lee su valor y un peso. Un destino es un tag del mapa, un punto de la planta como `E-101.Duty`, o el id de una propiedad de un objeto como `E-101.PROP_CL_3`. Si no hay una **Expresión del objetivo** (*Objective expression*), el objetivo es la suma ponderada de los términos; si la hay, los términos entran en la expresión por su nombre, en el lenguaje de expresiones del bloque Spec. Cada restricción mantiene un destino entre un mínimo y un máximo, y **Mantener los transmisores dentro de sus límites de alarma** (*Keep the transmitters within their alarm limits*) agrega como restricciones los límites de alarma baja y alta de cada transmisor.

Un tag de decisión es un tag con una regla en la pestaña **Escritura en la planta** (*Write-back*), y el mínimo y el máximo de la regla son el rango que el optimizador puede usar. Para el punto de consigna de un controlador, el optimizador mueve lo que el controlador mantiene en el modelo (la carga térmica del enfriador, en el caso del punto de consigna de temperatura del enfriador posterior), y una restricción mantiene la variable controlada dentro del rango de la regla. Para cualquier otra entrada, como la apertura de una válvula, el optimizador mueve la propia entrada. **Tags de decisión en el óptimo** (*Decision tags at the optimum*) da el valor recomendado de cada tag de decisión, y **Objetivo y restricciones** (*Objective and constraints*) da cada término y cada restricción en el punto reconciliado y en el óptimo, y marca como en su límite las restricciones que detienen el óptimo.

Cuando el óptimo mejora el objetivo al menos en el porcentaje que usted define (0.5 % de forma predeterminada), el gemelo lo coloca en la pestaña Escritura en la planta como recomendaciones de `optimization of HH:mm`, con una nota que indica la ganancia; **Recomendar el óptimo** (*Recommend the optimum*) hace lo mismo de forma manual. Un óptimo más reciente reemplaza las recomendaciones del anterior que todavía están en espera. Las recomendaciones siguen el proceso de escritura en la planta como cualquier otra: en el modo de asesoramiento, una persona aplica cada una, y el gemelo lleva la planta hasta ella en rampa dentro de la regla. **Optimizar ahora** (*Optimize now*) ejecuta una reconciliación y, a continuación, la optimización. El gemelo también registra el óptimo en el historiador, en columnas que comienzan con `opt:`, y si el gemelo se ejecuta como servicio, lo escribe en su archivo de estado.

En la planta de ejemplo, el objetivo era minimizar la carga térmica del enfriador posterior, con la temperatura del tambor igual o inferior a 48 °C y el punto de consigna de temperatura del enfriador posterior como tag de decisión, dentro de una regla de 40 a 55 °C. El optimizador elevó el punto de consigna de 45 a 48.89 °C, y la carga térmica bajó de 475.32 a 451.35 kW, un 5.04 % menos, en tres iteraciones y alrededor de 3 segundos. La temperatura del tambor, en 48 °C, fue la restricción que detuvo el punto de consigna. Cuando se aplicó un óptimo de este tipo a la planta virtual, la carga térmica de la planta se estabilizó en 443.67 kW, frente a los 444.77 kW que había predicho el optimizador.




![La pestaña Optimización (<em>Optimization</em>): el punto de consigna del enfriador posterior pasa de 45 a 48.89 °C, y el límite de temperatura del tambor lo detiene.](images/screens_twin/optimization.png)

*La pestaña Optimización (<em>Optimization</em>): el punto de consigna del enfriador posterior pasa de 45 a 48.89 °C, y el límite de temperatura del tambor lo detiene.*



#### Ejecución como servicio

La pestaña **Servicio** (*Service*) guarda un lanzador (un archivo .cmd en Windows, un archivo .sh en Linux y macOS) que ejecuta la simulación guardada como un gemelo sin ventanas, bajo un supervisor que lo vuelve a iniciar cada vez que se detiene, después de una espera que aumenta si el gemelo sigue fallando. El servicio se conecta, sigue a la planta, registra, pronostica y escribe según lo indica la configuración de la simulación. Su carpeta contiene un registro rotativo, el registro del supervisor, un archivo status.json que el servicio actualiza cada cinco segundos, y el archivo de detención: cuando aparece allí un archivo llamado stop, el servicio se detiene.

El servicio puede servir pantallas 3D de solo lectura para la sala de control y una estación de campo, cada una en su propio puerto y con su propia contraseña. La pestaña agrupa su configuración en tres cuadros: **Ejecución del servicio** (*Running the service*) (si el servicio se conecta y sigue a la planta en cuanto se inicia, la carpeta de registros, el tamaño y la cantidad de archivos de registro, y la espera antes de un reinicio), **Pantallas de la sala de control** (*Screens of the control room*) y **Estación de campo** (*Field station*). Cada uno de los dos últimos tiene su propio botón **Contraseña...** (*Password...*), y el texto junto al botón indica si hay una contraseña definida. Una pantalla es la ventana de DWSIM 3D en otra computadora, iniciada con `DWSIM3D.exe -- --view`: muestra la planta que sigue el gemelo, con sus etiquetas, halos y tendencias, y en ella se puede observar, seleccionar, abrir tendencias y volar por la planta, pero no se puede cambiar nada. El enlace con las pantallas y con la estación de campo se puede cifrar con TLS, con un certificado que DWSIM genera por sí mismo; si una pantalla se inicia con `--tls-cert=link.crt`, también verifica ese certificado. Un DWSIM en un escritorio puede servir pantallas sin el servicio, desde la fila Pantallas (*Screens*) del panel Configuración (*Settings*) de la ventana 3D.




![La pestaña Servicio (<em>Service</em>).](images/screens_twin/service.png)

*La pestaña Servicio (<em>Service</em>).*



#### El gemelo en la ventana 3D

DWSIM 3D (**CAD \> Diseñador/Visor 3D** (*CAD Tools \> 3D Designer/Viewer*)) muestra la planta que sigue el gemelo. Además de los indicadores en vivo, las etiquetas con los valores de planta y de modelo y los halos, la ventana muestra lo que concluye el gemelo, envía al operador de campo adonde se necesita una lectura, se desplaza a lo largo del reloj de la planta y mantiene a la vista el mantenimiento y las alarmas. Un aviso de una línea en la parte superior de la ventana indica la fuente, el reloj de la planta y cuánto se aparta el modelo de la planta. La flecha en su extremo derecho abre las líneas que dicen lo que está haciendo el gemelo, con la reconciliación y el óptimo, y se pone roja cuando la reconciliación sospecha de un transmisor.

**Diagnóstico:** Cuando la reconciliación no aprueba su prueba global, el aviso lo indica en rojo y nombra el tag sospechoso, y la etiqueta y el halo del sospechoso se ponen rojos en la planta. **Ir a** lleva la vista al instrumento. Cuando la reconciliación se aprueba y la optimización encuentra mejores puntos de consigna, el aviso indica la ganancia y la etiqueta de cada tag de decisión muestra hacia dónde iría (por ejemplo `TIC-101.SP 45.0 to 48.9 C at the optimum`). La etiqueta de una restricción que frena el óptimo indica que está **en el límite** (*at its limit*).

**Rondas de campo:** Cuando la reconciliación sospecha de un transmisor, el gemelo propone una ronda: el portapapeles de la barra inferior se pone naranja, y su panel indica qué indicador local leer, en el mismo punto que el sospechoso, y por qué. **Mostrar** (*Show me*) lleva la vista al indicador, donde hay una baliza, y un camino punteado lleva hasta él desde el operador de campo. Cuando el operador presiona **Voy** (*I’m going*), el gemelo marca la ronda como tomada; el operador camina hasta el indicador, lee el dial, escribe el valor y presiona **Enviar** (*Send*). Si la planta está estable, el gemelo reconcilia de inmediato, y la lectura entra en la reconciliación como una medición más con la sigma de un indicador local. Luego, el panel da el veredicto: en la planta de ejemplo, con TT-101 leyendo 3 °C de más, la lectura local de 42.6 °C concuerda con el valor reconciliado de 42.56 °C, y el gemelo indica que TT-101 lee 2.4 °C de más y que se debe recalibrar o reemplazar. La lista **Lecturas de campo** (*Field readings*) bajo los tags medidos de la pestaña Reconciliación, en ambas interfaces, muestra cada lectura, quién la tomó y la reconciliación que la usó. La reconciliación usa una lectura durante 30 minutos después de tomada; este tiempo y las sigmas están en la sección `Field` del archivo de configuración del gemelo.




![La ronda del gemelo en la ventana 3D, con el veredicto sobre TT-101.](images/screens_twin/twin3d_round.png)

*La ronda del gemelo en la ventana 3D, con el veredicto sobre TT-101.*



**Barra de tiempo:** La barra de tiempo, junto a la barra inferior, desplaza la vista a lo largo del reloj de la planta. A la izquierda del momento actual, las etiquetas muestran los valores que tenían la planta y el modelo en ese momento, a partir de la memoria del espejo o del historiador, y el aviso indica qué momento se muestra. A la derecha, las etiquetas muestran el último pronóstico como un fantasma: cada valor que se moverá más del 1 % se dibuja en morado con su valor futuro y el actual. **What-if** muestra el final del último escenario hipotético de la misma manera, y **Óptimo** (*Optimum*) muestra el óptimo de la última optimización, con las restricciones que lo limitan. **Actual** (*Now*) vuelve a la planta en vivo.




![El pronóstico como fantasma: la temperatura del tambor dentro de 20 minutos.](images/screens_twin/twin3d_time_ahead.png)

*El pronóstico como fantasma: la temperatura del tambor dentro de 20 minutos.*



**Notas de mantenimiento:** Para cada parámetro seguido, el gemelo traza una recta a través de su estado de salud (porcentaje del nominal) durante los últimos días del historiador, y calcula cuándo la recta cruza el límite de limpieza, que es el 70 % del nominal de forma predeterminada. Cuando el límite está cerca, el equipo recibe una orden de trabajo que cuelga sobre él en la planta, con la velocidad, la fecha y una pequeña curva de su estado de salud. **Notas de mantenimiento** (*Maintenance notes*) en el aviso (**Órdenes de trabajo** (*Work orders*) cuando las hay) lista todos los parámetros con las órdenes de trabajo primero, y si hace clic en uno, la vista vuela hasta el equipo. Cuando el historiador todavía no tiene suficiente historial, la nota lo indica. El equipo de mantenimiento de la ventana 3D toma una orden de trabajo del gemelo antes de los trabajos aleatorios.




![Una orden de trabajo del gemelo sobre el enfriador posterior.](images/screens_twin/twin3d_maint.png)

*Una orden de trabajo del gemelo sobre el enfriador posterior.*



**Alarmas:** Cuando llega una alarma muy alta o muy baja, el aviso parpadea, la alarma más reciente de ese tipo permanece en el aviso y, con la casilla **Seguir alarmas HH/LL** (*Follow HH/LL alarms*) marcada, la vista vuela hasta el instrumento y lo selecciona. La opción está activada de forma predeterminada en las pantallas de solo lectura de la sala de control y desactivada en la ventana del diagrama de flujo. Las alarmas que ya estaban activas cuando se abrió la ventana no mueven la vista.

**Antorcha en vivo:** Cuando el diagrama de flujo tiene una red de tuberías con una Punta del flare (*Flare Tip*), el gemelo dibuja la llama de la punta que más quema tal como la dejó la última resolución de la red, con su radiación, y la vuelve a dibujar cuando la liberación de calor cambia más del 10 %, como máximo cada 30 segundos. Por debajo de 0.5 MW, la punta quema solo el gas de purga y la ventana no dibuja una llama. El aviso indica la liberación de calor y el blanco más expuesto con su radiación.




![La antorcha en vivo de la red de antorcha de ejemplo.](images/screens_twin/twin3d_flare.png)

*La antorcha en vivo de la red de antorcha de ejemplo.*



Una pantalla de la sala de control puede comenzar en un equipo determinado con `DWSIM3D.exe -- --view --focus=E-101`: la vista encuadra ese objeto en cuanto llega la escena, lo que resulta adecuado para una pantalla junto al equipo o para un enlace desde una orden de trabajo.

#### Ejercicios a partir del historial de la planta

Mientras el modelo sigue a la planta, el gemelo guarda una copia del modelo cada 15 minutos de tiempo de planta, en la carpeta `snapshots` del historiador, durante 7 días. **Ejercicio de capacitación...** (*Training exercise...*) en la pestaña Historial convierte el período mostrado en un ejercicio de OTS (*Operator Training*): toma la copia inmediatamente anterior al período, vuelve a poner los controladores en los modos que tenían en la planta y agrega un escenario que parte de ese estado. El escenario reproduce las entradas de la planta (alimentaciones, válvulas y los demás tags de entrada) y los parámetros seguidos tal como se registraron, de modo que la falla oculta se desarrolla en el ejercicio como lo hizo en la planta, y las alarmas del período se convierten en objetivos que se deben evitar. Los puntos de consigna, los modos y las salidas de los controladores quedan a cargo del alumno: los cambios que hicieron los operadores en la planta pasan, en cambio, a la respuesta esperada del escenario, y la descripción, que lee el instructor, nombra la falla oculta. Un segundo DWSIM sin ventanas genera el archivo, como en el pronóstico.

Cuando el período comienza antes de la primera copia, el ejercicio comienza en la primera copia. La configuración de las copias está en la sección `Training` del archivo de configuración del gemelo (**Exportar...** (*Export...*) e **Importar...** (*Import...*) en la primera pestaña): `SnapshotMinutes`, `RetentionDays` y `Enabled`.

En la planta de ejemplo, la carga térmica del enfriador posterior bajó al 68 % del nominal en la planta virtual. El gemelo generó un ejercicio de 19 minutos que parte de una copia tomada 2 minutos antes de la falla y, como la planta no entró en ninguna alarma en ese período, el escenario no tiene objetivos que evitar. Cuando el ejercicio se ejecutó sin que nadie tocara los controladores, sus temperaturas quedaron dentro del 3.2 % (RMS) del registro de la planta, y los caudales, niveles y presiones dentro del 2.5 %.

#### El asistente de IA y el gemelo

El asistente de IA lee el gemelo mientras se ejecuta. Lista los mayores residuos y la calidad de los datos, explica el estado de salud de los equipos, lee el historial, ejecuta pronósticos y escenarios hipotéticos, reconcilia los datos de la planta y nombra el instrumento que se debe revisar cuando la prueba global no se aprueba, lee el último óptimo, lee los valores en un momento del pasado o del pronóstico, lista las notas de mantenimiento y genera un ejercicio de capacitación a partir de un tramo del historial. Cuando las reglas de escritura en la planta permiten un tag, deja una recomendación con su motivo para que una persona la aplique, o coloca el óptimo en la pestaña Escritura en la planta. Nunca confía en un certificado de servidor, nunca arma la escritura en la planta y nunca aplica una escritura.

