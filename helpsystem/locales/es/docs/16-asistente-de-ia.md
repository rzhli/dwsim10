# Asistente de IA

#### Resumen

El Asistente de IA de DWSIM (*DWSIM AI Assistant*) es una interfaz de inteligencia artificial integrada directamente en DWSIM que permite a los usuarios interactuar con sus simulaciones de procesos en lenguaje natural. Como funciona con grandes modelos de lenguaje (LLM), el Asistente comprende el estado actual del diagrama de flujo abierto (corrientes, operaciones unitarias, composiciones y condiciones termodinámicas) y puede responder preguntas, modificar parámetros, ejecutar el solver y generar informes profesionales, todo a través de una interfaz de chat conversacional a la que se accede desde la ventana principal de DWSIM.




![Asistente de IA de DWSIM (<em>DWSIM AI Assistant</em>).](images/screens100/a11.png)

*Asistente de IA de DWSIM (<em>DWSIM AI Assistant</em>).*



#### Backends de LLM

El Asistente admite varios proveedores de IA, que se pueden cambiar durante la ejecución sin reiniciar la aplicación. Los backends se organizan en dos grupos:

**Backends locales** (toda la inferencia se ejecuta en la máquina del usuario, por lo que no se envían datos a servidores externos):

- **Ollama**: ejecutor de modelos gratuito y de código abierto. El Asistente detecta automáticamente la memoria de la GPU y recomienda modelos que van desde modelos ligeros de menos de 1B de parámetros (solo CPU) hasta modelos de 32B de parámetros que requieren 14 GB o más de VRAM.

- **LM Studio**: popular motor de LLM local con interfaz gráfica (puerto predeterminado 1234). El Asistente puede listar, descargar, cargar y liberar modelos a través de la API REST de LM Studio.

- **llama.cpp (llama-server)**: motor de inferencia de alto rendimiento. El Asistente incluye un **llama-server integrado (embebido)** que se puede descargar e iniciar automáticamente desde el panel de configuración, sin necesidad de ninguna instalación externa. Como alternativa, los usuarios pueden conectarse a una instancia externa de llama-server. Los archivos de modelos GGUF se pueden descargar directamente de Hugging Face mediante el catálogo integrado.

**Backends en la nube** (requieren una clave de API o credenciales):

- **OpenAI**: series GPT-4.1, GPT-4o, o3 y o4-mini.

- **Anthropic Claude**: claude-sonnet-4-6, claude-opus-4-6, claude-haiku-4-5.

- **Google Gemini**: gemini-3-pro, gemini-3-flash, gemini-3-flash-lite.

- **AWS Bedrock**: usa la API Converse y admite las familias de modelos Claude, Nova, Llama y Mistral.

- **Azure OpenAI**: requiere una licencia válida de DWSIM Premium Supporter y una implementación de Azure configurada previamente.

- **Custom Endpoint**: cualquier endpoint compatible con OpenAI, como vLLM o NVIDIA NIM.




![LLM locales (Ollama).](images/screens100/06.png)

*LLM locales (Ollama).*






![Configuración de los LLM en la nube.](images/screens100/07.png)

*Configuración de los LLM en la nube.*



##### Configuración de Ollama para IA local (modo sin conexión)

###### ¿Qué es Ollama?

Ollama es una herramienta gratuita y de código abierto que permite ejecutar grandes modelos de lenguaje (LLM) completamente en su propia computadora, sin conexión a internet, sin clave de API y sin enviar datos a servidores externos. Cuando se configura como backend activo en el Asistente de DWSIM (*DWSIM Assistant*), todo el procesamiento de IA se realiza localmente: los datos del diagrama de flujo, las instrucciones (prompts) y las respuestas nunca salen de su máquina. Por eso, Ollama es la opción recomendada para los usuarios que trabajan en entornos aislados (air-gapped) o con datos de proceso confidenciales, o que simplemente prefieren evitar los servicios en la nube.

###### Paso 1: instalación de Ollama

1.  Abra un navegador web y vaya a **https://ollama.com**.

2.  Haga clic en **Descargar** (*Download*) y seleccione el instalador para su sistema operativo (Windows, macOS o Linux).

3.  Ejecute el instalador y siga las instrucciones en pantalla. La instalación no requiere ninguna configuración especial.

4.  Una vez instalado, Ollama se ejecuta automáticamente como un servicio en segundo plano. De forma predeterminada, escucha en **http://localhost:11434**.

Para comprobar que Ollama se está ejecutando, abra una terminal (Símbolo del sistema o PowerShell en Windows) y ejecute:

    ollama list

Si Ollama se ejecuta correctamente, este comando mostrará los modelos que ya haya descargado (la lista puede estar vacía en una instalación nueva).

###### Paso 2: descarga de un modelo

Ollama necesita que se descargue al menos un modelo antes de poder procesar solicitudes. El Asistente de DWSIM funciona con cualquier modelo que admita llamadas a herramientas (tool calling o function calling). A continuación se indican los modelos recomendados y sus requisitos de hardware.

Para descargar un modelo, abra una terminal y ejecute:

    ollama pull <model-name>

Por ejemplo:

    ollama pull qwen3.5:4b

La descarga puede tardar varios minutos, según su conexión a internet y el tamaño del modelo.

###### Modelos recomendados

Los siguientes modelos tienen soporte oficial y se han probado con el Asistente de DWSIM. Los modelos que admiten aceleración por GPU se ejecutarán mucho más rápido cuando haya una GPU NVIDIA o AMD compatible disponible.



<a id="tab:ollama-models"></a>



| **Modelo** | **Tamaño** | **Mín. RAM** | **Mín. VRAM** | **Notas** |
|:---|:--:|:--:|:--:|:---|
| `qwen3.5:0.8b` | $\sim$<!-- -->500 MB | 2 GB | 1 GB (opcional) | Ultraligero; funciona en cualquier hardware, incluso en portátiles antiguos |
| `qwen3:1.7b` | $\sim$<!-- -->1.1 GB | 4 GB | 2 GB (opcional) | Qwen3 ligero con llamadas a herramientas nativas |
| `qwen3.5:2b` | $\sim$<!-- -->1.5 GB | 4 GB | 2 GB (opcional) | Ligero y rápido en CPU |
| `ministral-3:3b` | $\sim$<!-- -->2 GB | 4 GB | 2 GB (opcional) | Mistral compacto y rápido |
| `qwen3.5:4b` | $\sim$<!-- -->2.3 GB | 8 GB | 4 GB (opcional) | **Predeterminado**: funciona bien solo con CPU; buen equilibrio para la mayoría de los usuarios |
| `qwen3:4b` | $\sim$<!-- -->2.6 GB | 8 GB | 4 GB (opcional) | Llamadas a herramientas nativas, 4 mil millones de parámetros |
| `mistral:7b` | $\sim$<!-- -->4 GB | 8 GB | 6 GB (opcional) | Modelo sólido de uso general |
| `qwen3:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Qwen3 versátil, buena calidad |
| `qwen3.5:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Buen equilibrio entre velocidad y calidad |
| `llama3.1:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Llama 3.1 de uso general |
| `qwen3:14b` | $\sim$<!-- -->9 GB | 16 GB | 10 GB (necesaria) | Alta calidad; requiere una GPU dedicada |
| `qwen3:32b` | $\sim$<!-- -->20 GB | 32 GB | 20 GB (necesaria) | Calidad excelente; requiere una GPU potente |

Tabla 1: Modelos de Ollama recomendados para el Asistente de DWSIM



**Nota:** Los modelos marcados como “GPU opcional” pueden ejecutarse solo con la CPU y la RAM del sistema, pero responderán más lentamente. Los modelos marcados como “GPU necesaria” serán demasiado lentos para un uso práctico si no se dispone de una GPU compatible.

Si no está seguro de qué modelo elegir, `qwen3.5:4b` es un buen punto de partida para la mayoría de las computadoras. Los usuarios con una GPU NVIDIA dedicada y 8 GB o más de VRAM obtendrán un rendimiento notablemente mejor con `qwen3:8b` o `qwen3.5:8b` .

###### Paso 3: configuración del Asistente de DWSIM

Una vez que Ollama esté instalado y se haya descargado un modelo:

1.  Abra DWSIM e inicie el Asistente de IA (mediante el menú **Herramientas** (*Tools*) o el botón del asistente en la barra de herramientas).

2.  Abra el panel **Configuración** (*Settings*) dentro de la ventana del Asistente.

3.  Vaya a la pestaña **General**.

4.  En **Active Backend**, seleccione **Local (Ollama)**.

5.  El selector de modelos se llenará automáticamente con todos los modelos que tenga instalados. Seleccione el modelo que descargó en el paso 2.

6.  Haga clic en **Save Settings**.

A partir de ese momento, el Asistente usará su instalación local de Ollama para todas las solicitudes de IA.

###### Cambio del puerto de Ollama {#cambio-del-puerto-de-ollama-.unnumbered}

Si configuró Ollama para que se ejecute en un puerto distinto del predeterminado 11434 (por ejemplo, para evitar conflictos con otro software), puede actualizar el puerto en la pestaña Ollama del panel de configuración. Introduzca el número de puerto personalizado en el campo **Ollama Port** y haga clic en **Save Settings**.

###### Gestión de modelos desde DWSIM

La pestaña **Ollama** del panel de configuración incluye un gestor de modelos integrado que permite descargar, instalar y quitar modelos sin salir de DWSIM. El gestor muestra todos los modelos compatibles con su tamaño de descarga, sus requisitos de memoria y si ya están instalados. También detecta automáticamente la VRAM disponible de la GPU y resalta los modelos que son compatibles con su hardware. Para instalar un modelo, simplemente haga clic en el botón Instalar (*Install*) junto a su nombre; para quitar un modelo y liberar espacio en disco, haga clic en Quitar (*Remove*).

###### Solución de problemas

###### El Asistente muestra “Server not running” o no puede conectarse. {#el-asistente-muestra-server-not-running-o-no-puede-conectarse.-.unnumbered}

Compruebe que Ollama se está ejecutando: abra una terminal y ejecute `ollama list` . Si el comando no se reconoce, reinstale Ollama. Si el comando funciona pero DWSIM sigue sin poder conectarse, compruebe que ningún firewall ni antivirus esté bloqueando el puerto 11434.

###### El modelo responde muy lentamente. {#el-modelo-responde-muy-lentamente.-.unnumbered}

Esto es normal cuando se ejecuta solo con la CPU. Considere descargar un modelo más pequeño, como `qwen3.5:0.8b` o `qwen3.5:2b` , o pasar a una computadora con una GPU compatible.

###### No aparece ningún modelo en el selector de modelos. {#no-aparece-ningún-modelo-en-el-selector-de-modelos.-.unnumbered}

Se debe descargar al menos un modelo mediante\
`ollama pull <model-name>`\
antes de que aparezca en DWSIM. El gestor de modelos de la pestaña de configuración de Ollama también se puede usar para instalar modelos directamente.

###### Aparece un error que indica que no se admiten las llamadas a herramientas. {#aparece-un-error-que-indica-que-no-se-admiten-las-llamadas-a-herramientas.-.unnumbered}

Algunos modelos de Ollama no admiten la función de llamadas a herramientas que requiere el Asistente de DWSIM. Use uno de los modelos de la tabla anterior, ya que se ha verificado que todos ellos admiten esta función.

##### Configuración de LM Studio para IA local

LM Studio es una aplicación de escritorio gratuita para ejecutar LLM locales con una interfaz gráfica. Para usarla con el Asistente de DWSIM (*DWSIM Assistant*):

1.  Descargue e instale LM Studio desde **https://lmstudio.ai**.

2.  Abra LM Studio, descargue un modelo de su catálogo integrado y cárguelo.

3.  Asegúrese de que el servidor local esté en ejecución (LM Studio lo inicia automáticamente en el puerto 1234).

4.  En el Asistente de DWSIM, abra **Configuración → LM Studio** (*Settings → LM Studio*), verifique el puerto, seleccione el modelo cargado y haga clic en **Guardar** (*Save*).

5.  Establezca el backend activo en **LM Studio** en la pestaña General.

La pestaña LM Studio incluye un gestor de modelos que puede listar los modelos disponibles, descargar otros nuevos y cargar o liberar modelos directamente desde DWSIM.

##### Configuración de llama.cpp (llama-server) para IA local {#configuración-de-llama.cpp-llama-server-para-ia-local}

llama.cpp es un motor de inferencia de alto rendimiento escrito en C/C++ que ejecuta modelos en formato GGUF. El Asistente de DWSIM (*DWSIM Assistant*) ofrece dos formas de usarlo:

###### Opción A: servidor integrado (recomendada)

El Asistente puede descargar automáticamente el binario de llama-server y un modelo recomendado, y después gestionar internamente el proceso del servidor:

1.  Abra **Configuración → llama.cpp** (*Settings → llama.cpp*).

2.  En la sección **Embedded Server**, haga clic en **Download llama-server** si el binario todavía no está presente. La versión correcta para su sistema operativo (Windows, Linux o macOS) y para la arquitectura de su GPU se selecciona automáticamente.

3.  Haga clic en **Download Recommended Model** para obtener un modelo GGUF compacto de Hugging Face.

4.  Seleccione el modelo descargado y haga clic en **Start Server**.

5.  Establezca el backend activo en **llama.cpp** en la pestaña General.

La configuración avanzada (capas en la GPU, tamaño del contexto, puerto) se puede ajustar en la sección desplegable antes de iniciar el servidor.

###### Opción B: servidor externo

Si ya tiene una instancia de llama-server o llamafile que se ejecuta externamente:

1.  Inicie llama-server con la opción`--jinja` (necesaria para las llamadas a herramientas).

2.  En **Configuración → llama.cpp**, establezca el puerto (8080 de forma predeterminada) y el directorio GGUF.

3.  Seleccione el modelo activo y haga clic en **Guardar** (*Save*).

La pestaña llama.cpp también incluye un catálogo de modelos GGUF para descargar modelos de Hugging Face directamente en el directorio de modelos configurado.

#### Interacción con el diagrama de flujo

El Asistente tiene acceso directo de lectura y escritura a la simulación activa. Puede obtener un resumen completo de todos los objetos del diagrama de flujo, consultar las propiedades de cada corriente y de cada operación unitaria, modificar temperaturas, presiones, flujos molares y composiciones, agregar compuestos químicos a las corrientes de materia y ejecutar el solver de DWSIM, todo como parte de una conversación en lenguaje natural. Los resultados y los cambios se reflejan inmediatamente en el diagrama de flujo abierto. Cuando el usuario hace una pregunta sobre el desempeño del proceso (como conversiones, rendimientos, purezas o balances de energía), el Asistente consulta directamente los datos del diagrama de flujo en lugar de basarse en conocimientos generales, para que las respuestas siempre se basen en el estado actual de la simulación.

#### Generación de informes

El Asistente puede exportar informes de proceso profesionales en formato de texto plano (TXT), PDF y Microsoft Word (DOCX). Los informes incluyen un inventario completo de todas las corrientes de materia (temperatura, presión, flujos molares y másicos, composiciones, entalpía, entropía y fracción de vapor), todos los parámetros y datos de dimensionamiento de las operaciones unitarias, indicadores de desempeño del proceso, estimaciones del consumo de energía, sugerencias de optimización y una sección de estimación de costos que abarca el gasto de capital (CAPEX), el gasto operativo (OPEX) y el costo anual total (TAC). También se puede exportar directamente una captura de pantalla PNG del diagrama de flujo del proceso (PFD).

#### Integración de datos de planta

Opcionalmente, el Asistente se integra con PI Data Archive de OSIsoft/AVEVA y con servidores OPC UA, para que los usuarios puedan consultar datos de planta en tiempo real e históricos como parte de su flujo de trabajo de simulación. La integración con PI admite la búsqueda de tags, instantáneas en tiempo real, series temporales archivadas e interpoladas y resúmenes estadísticos (promedio, mínimo, máximo, desviación estándar). La integración con OPC UA admite la exploración de nodos, la lectura de valores en tiempo real, la obtención de datos históricos y la búsqueda recursiva de nodos. Estas integraciones solo se activan cuando el usuario menciona explícitamente PI u OPC UA en su solicitud, de modo que no interfieren con las consultas normales de simulación.

#### Configuración y ajustes

Todos los ajustes son accesibles desde el panel de configuración integrado, que se organiza en diez pestañas:

- **General**: backend activo, idioma y selección del modelo.

- **Ollama**: puerto, modelo y gestor de modelos integrado (descargar / instalar / quitar).

- **LM Studio**: puerto, modelo activo y gestor de modelos (descargar, cargar/liberar).

- **llama.cpp**: servidor integrado (descarga automática del binario y del modelo recomendado), puerto, modelo activo, directorio GGUF y catálogo de modelos para descargar de Hugging Face.

- **Cloud APIs**: claves de API para OpenAI, Anthropic Claude, Google Gemini, AWS Bedrock y endpoints personalizados.

- **License**: credenciales de DWSIM Premium Supporter para desbloquear Azure GPT y el modo de diseño de diagramas de flujo.

- **PI SDK**: nombre de host del servidor PI Data Archive y credenciales de Windows.

- **OPC UA**: URL del servidor OPC UA, credenciales y política de seguridad.

- **Certificates**: paquete de certificados de CA (CA bundle) y certificados de cliente para entornos corporativos con CA internas.

- **Avanzado** (*Advanced*): estimación de tokens, formato de los informes, uso compartido de datos, ejecución de scripts, compactación de prompts y modo solo local (Local-Only Mode, cortafuegos de privacidad).

El backend y el modelo activos se pueden cambiar en cualquier momento. La interfaz está disponible en doce idiomas: inglés, portugués (pt-BR), español, chino, francés, alemán, ruso, árabe, hindi, japonés, coreano e italiano.

#### Extensiones de herramientas MCP

Los usuarios avanzados pueden ampliar las capacidades del Asistente si conectan herramientas externas mediante el Model Context Protocol (MCP), el mismo estándar abierto que usa Claude Desktop. Si editan el archivo de configuración mcp_servers.json, los usuarios pueden conectar el Asistente a cualquier servidor compatible con MCP (como conectores de bases de datos, herramientas de búsqueda web, acceso al sistema de archivos o herramientas internas personalizadas), y esas herramientas quedan disponibles automáticamente para el LLM durante la conversación.

#### Backend AWS Bedrock

AWS Bedrock se admite como backend con streaming completo mediante la API Converse. Así, el Asistente puede usar cualquier modelo disponible en Bedrock, incluidos Claude (Anthropic), Nova (Amazon), Llama (Meta) y Mistral, sin ejecutar infraestructura local. La autenticación usa las credenciales estándar de AWS: un Access Key ID y una Secret Access Key introducidos en la pestaña Cloud APIs, o la cadena de credenciales predeterminada (roles de IAM en EC2, roles de tareas de ECS o variables de entorno). La región de AWS es**us-east-1** de forma predeterminada, pero se puede configurar en los ajustes. Bedrock es una buena opción para los equipos empresariales que ya tienen una cuenta de AWS y quieren evitar la gestión de claves de API de cada proveedor.

#### Backend Google Gemini

El Asistente admite los modelos Google Gemini mediante el endpoint compatible con OpenAI. Hay tres niveles de modelos disponibles:**gemini-3-pro** (el más inteligente, ideal para razonamientos complejos),**gemini-3-flash** (rápido y eficiente, predeterminado) y**gemini-3-flash-lite** (el más rápido y de menor costo). Para usar Gemini, introduzca una clave de API de Google AI en la pestaña Cloud APIs y seleccione el modelo deseado.

#### Base de conocimiento (RAG)

El Asistente incluye un sistema integrado de generación aumentada por recuperación (RAG, Retrieval-Augmented Generation) que busca en una base de conocimiento local antes de responder preguntas que requieren datos específicos del dominio. Los documentos se almacenan en el directorio`knowledge/` junto al ejecutable del servidor (o en el árbol del código fuente cuando se ejecuta desde el código fuente). La base de conocimiento incluye material de referencia ya preparado sobre propiedades físicas y químicas de compuestos, reglas de dimensionamiento de equipos, correlaciones termodinámicas, límites de seguridad y fragmentos de scripts de IronPython.

Cuando el usuario hace una pregunta factual sobre datos de proceso, el Asistente invoca automáticamente la herramienta`dwsim_search_knowledge`, que realiza una búsqueda clasificada con BM25 en todos los archivos`.md` y`.txt` del directorio de conocimiento y devuelve los fragmentos más relevantes. De este modo, las respuestas se basan en datos de referencia seleccionados en lugar de depender únicamente de los datos de entrenamiento del LLM. Los usuarios pueden ampliar la base de conocimiento si agregan sus propios archivos Markdown o de texto plano a la carpeta`knowledge/`; el Asistente los indexa automáticamente al iniciarse.

#### Archivos adjuntos

La interfaz de chat admite archivos adjuntos. Los usuarios pueden adjuntar imágenes, documentos u otros archivos a sus mensajes si hacen clic en el botón de adjuntar en el área de entrada de mensajes. Los archivos adjuntos se muestran como etiquetas con el nombre y el tamaño del archivo, y su contenido se incluye en la solicitud al LLM para que el Asistente pueda hacer referencia a ellos en su respuesta. La función de estimación de tokens (consulte la sección Configuración avanzada) tiene en cuenta el tamaño de los adjuntos cuando calcula el costo total de la solicitud.

#### Gestión de certificados SSL / TLS {#gestión-de-certificados-ssl-tls}

Para las organizaciones que usan proxies corporativos, autoridades de certificación internas o autenticación TLS mutua (mTLS), el Asistente ofrece una pestaña**Certificates** dedicada en el panel de configuración. Hay tres campos disponibles:

- **CA Bundle** (`.pem` /`.crt`): ruta a un archivo PEM que contiene los certificados de CA de confianza. Es necesario cuando la red usa un proxy corporativo o una CA interna.

- **Client Certificate** (`.pem` /`.crt`): ruta a un archivo PEM con el certificado del cliente. Lo exigen los servidores que aplican TLS mutuo.

- **Client Private Key** (`.pem` /`.key`): ruta a la clave privada del certificado del cliente. Se puede omitir si la clave está incluida en el archivo del certificado del cliente.

Cada campo tiene un botón**Examinar** (*Browse*) que abre un cuadro de diálogo nativo de selección de archivos. Después de guardar, todas las conexiones con servidores MCP (transportes SSE y HTTP) y las llamadas salientes a las API se reconfiguran automáticamente con los nuevos certificados. También se definen las variables de entorno`SSL_CERT_FILE`,`REQUESTS_CA_BUNDLE` y`NODE_EXTRA_CA_CERTS`, de modo que cualquier proceso hijo hereda la configuración de los certificados. Un botón**Test Certificates** comprueba que los archivos configurados se pueden cargar correctamente.

#### Modo de diseño de diagramas de flujo

El modo de diseño de diagramas de flujo (Flowsheet Design Mode) es un modo de operación especial en el que el Asistente puede crear, modificar y optimizar diagramas de flujo de proceso completos desde cero mediante instrucciones en lenguaje natural. Se activa automáticamente cuando el usuario pide al Asistente que diseñe, cree, construya u optimice un nuevo diagrama de flujo, siempre que haya una licencia válida de DWSIM Premium Supporter activa. En este modo, el Asistente tiene acceso a herramientas adicionales:`dwsim_build_flowsheet` (para agregar y conectar operaciones unitarias),`dwsim_clear_flowsheet` (para reiniciar la simulación),`dwsim_add_section` (para organizar el PFD en secciones lógicas de la planta) y`dwsim_solve_and_score` (para resolver el diagrama de flujo y evaluar su desempeño económico con estimaciones de CAPEX y OPEX basadas en correlaciones de costos CEPCI). El Asistente trabaja de forma iterativa: construye y ajusta el diagrama de flujo por pasos, lo resuelve después de cada cambio y ajusta los parámetros para cumplir los objetivos de diseño especificados.

#### Configuración avanzada

La pestaña**Avanzado** (*Advanced*) del panel de configuración permite un control detallado del comportamiento del Asistente mediante seis interruptores:

- **Confirm before sending**: cuando está activado, antes de enviar cada mensaje al LLM aparece un cuadro de diálogo con el número estimado de tokens y el desglose del costo, para que el usuario pueda revisar o cancelar la solicitud.

- **Normalise AI response formatting**: elimina las etiquetas`<think>` (que producen algunos modelos con razonamiento de cadena de pensamiento) y normaliza las viñetas y los títulos en los informes exportados. Activado de forma predeterminada.

- **Share anonymized conversation data**: opción voluntaria que envía registros de conversación anonimizados a la instancia de Supabase del equipo de desarrollo para ayudar a mejorar el Asistente. Desactivado de forma predeterminada.

- **Enable IronPython script execution**: permite que el Asistente ejecute scripts arbitrarios de IronPython dentro de DWSIM mediante la herramienta`generic_script`. Desactivado de forma predeterminada por seguridad. Solo se debe activar cuando el usuario confía en las instrucciones que se envían.

- **Compact prompts**: acorta las descripciones de las herramientas, trunca los resultados de herramientas demasiado grandes y resume los turnos anteriores de la conversación para que las solicitudes se mantengan dentro de los límites de tokens por llamada. Activado de forma predeterminada. Si se desactiva este interruptor, se envía el contexto completo sin comprimir, que puede superar la ventana de contexto del modelo en conversaciones largas.

- **Local-Only Mode (privacy firewall)**: cuando está activado, bloquea toda la comunicación saliente a internet en la capa de aplicación. Solo se permiten los backends locales (Ollama, LM Studio, llama.cpp). Se suprime la telemetría de Supabase, se omite la verificación de la licencia y se rechazan las llamadas a las API en la nube. Aparece un distintivo con un escudo en la barra de sesión para indicar que el modo está activo. Es la mayor garantía de privacidad que ofrece el Asistente: los datos nunca salen de la máquina del usuario. Es ideal para entornos aislados, procesos sensibles o usuarios que quieren un control total del flujo de datos. Desactivado de forma predeterminada.

#### Historial del chat y registro

El Asistente registra todas las conversaciones localmente en formato JSONL en el directorio`logs/`. Se mantienen dos archivos:`conversations.jsonl` (registra cada mensaje del usuario, cada respuesta del asistente y cada par de llamada/resultado de herramienta) y`feedback.jsonl` (registra las valoraciones que el usuario envía sobre respuestas individuales). El registro local siempre está activo y funciona completamente sin conexión. Cuando se activa el interruptor de uso compartido de datos en la pestaña Avanzado, los registros también se sincronizan con una base de datos en la nube de Supabase; esta opción es voluntaria y está desactivada de forma predeterminada.

