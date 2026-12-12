# Configuración general

Se puede acceder a la configuración de la aplicación mediante el elemento de menú **Editar \> Configuración general** (*Edit \> General Settings*) (Figura [1](#fig:generalconfig1)):



<a id="fig:generalconfig1"></a>
![<span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Sección Configuración general (<em>General Settings</em>).](images/screens58/cui_gensettings.png)

*Figura 1: <span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Sección Configuración general (<em>General Settings</em>).*



#### Solver

La pestaña de configuración Solver muestra un grupo de ajustes para controlar el comportamiento del solver de DWSIM. Consulte el artículo de la wiki[Solver Configuration](http://dwsim.inforside.com.br/wiki/index.php?title=Solver_Configuration)para obtener más detalles.

#### Diagrama de flujo

##### Cortar/copiar/pegar objetos del diagrama de flujo

- **Compuestos** (*Compounds*): controla cómo se manejan los compuestos durante las operaciones de cortar/copiar/pegar.

- **Paquetes de propiedades** (*Property Packages*): controla cómo se manejan los paquetes de propiedades durante las operaciones de cortar/copiar/pegar.

##### Deshacer/Rehacer

- **Recalcular el diagrama de flujo** (*Recalculate flowsheet*): define si el diagrama de flujo se debe recalcular después de las operaciones de deshacer/rehacer.

##### Editores de objetos

- **Habilitar varios editores** (*Enable multiple editors*): permite mostrar varios editores de objetos a la vez.

- **Cerrar los editores al deseleccionar** (*Close editors on deselecting*): cierra los editores cuando se deselecciona el objeto que se está editando.

- **Colocación inicial predeterminada** (*Default initial placement*): ubicación predeterminada en la que se muestran los editores de objetos.

#### Conjuntos de datos de usuario

En la pestaña de bases de datos tiene opciones para quitar, agregar y editar conjuntos de datos de compuestos y de parámetros de interacción definidos por el usuario.

#### Componentes del usuario

Agregue referencias a archivos JSON que contienen datos de compuestos puros, para que estén disponibles al iniciar en todos los diagramas de flujo existentes y nuevos:




![](images/screens88/Captura de tela 2024-07-09 141433.png)



#### Copia de seguridad

La pestaña Backup tiene opciones para controlar la frecuencia con la que se guarda el archivo de copia de seguridad. También puede configurar la opción para guardar un archivo existente con otro nombre en lugar de sobrescribirlo.

#### <span id="subsec:Other" label="subsec:Other"></span>Otros

##### Mensajes

- **Show tips**: muestra consejos contextuales en la ventana de información (registro) del diagrama de flujo.

- **Show ”What’s New”**: muestra una ventana con información sobre las novedades de la versión en ejecución.

##### Modo de depuración

- **Nivel de depuración** (*Debug level*): controla la cantidad de información que se escribe en la ventana de información (registro) del diagrama de flujo al resolver la simulación.

- **Redirect console output**: redirige la salida de la consola a la ventana de consola dentro de DWSIM.

##### Idioma de la interfaz

- **Idioma** (*Language*): define el idioma de la interfaz. Requiere reiniciar.

##### CAPE-OPEN

- **Remove solid phases...**: sirve para la compatibilidad con ChemSep. Si está habilitada, DWSIM ocultará la fase sólida de las corrientes de materia a las operaciones unitarias CAPE-OPEN.

##### Propiedades constantes de los compuestos

- **Ignore compound constant properties...**: si está habilitada, esta opción impide que DWSIM use los datos constantes de los compuestos de los archivos de simulación cargados, y hace que use los datos de las propias bases de datos de compuestos.

##### Configuración del puente DWSIM/Python

- **Python Binaries Path**: define la ruta donde se encuentran los binarios de GNU Octave. Esto solo es necesario si ejecuta DWSIM en Windows.

- **Python Process Timeout**: define el tiempo de espera de los procesos de Octave, en minutos.

