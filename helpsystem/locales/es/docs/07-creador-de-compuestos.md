# Creador de compuestos

#### Introducción

La nueva utilidad Creador de compuestos (*Compound Creator*) reemplaza en una sola herramienta a las utilidades de creación de compuestos de usuario y de hipotéticos de DWSIM. Permite usar datos experimentales, así como información de la estructura UNIFAC, para calcular y/o estimar todas las propiedades constantes y dependientes de la temperatura de un compuesto que no está disponible en ninguna de las bases de datos predeterminadas (DWSIM y ChemSep).




![](images/screens64/Img_v43_030.png)



Para abrir la utilidad, puede usar la tarjeta Compuestos y datos (*Compounds and Data*) de la pantalla de bienvenida o ir a Archivo \> Nuevo \> Compound Creator Study (*File \> New \> Compound Creator Study*).

#### Introducción de datos: propiedades constantes

Introduzca un ID único para el compuesto. Puede ser cualquier número entero (sirve un entero aleatorio de 5 dígitos). Introduzca un nombre para el compuesto.

DWSIM facilita el cálculo de la mayoría de las propiedades si introduce información de la estructura UNIFAC. Con la información de la estructura UNIFAC, DWSIM calculará todas las propiedades que tengan marcada la casilla adyacente. Puede introducir sus propios valores en estos cuadros de texto, pero si la casilla está marcada y cambia la información de la estructura UNIFAC, DWSIM actualizará el valor con su propio cálculo.




![](images/screens64/Compcreator0005.png)






![](images/screens64/Compcreator0016.png)



Los cuadros de texto de propiedades con fondo azul no son esenciales, pero son necesarios si piensa usar el compuesto en una simulación con los modelos PC-SAFT, Chao-Seader y/o Grayson-Streed, por ejemplo.

#### Propiedades dependientes de la temperatura

De forma predeterminada, las propiedades dependientes de la temperatura se calculan con rutinas internas de DWSIM, pero si tiene datos tabulados disponibles, puede usarlos para que DWSIM genere coeficientes y los use en su lugar.

Por ejemplo, supongamos que tiene datos de densidad del líquido. Puede introducirlos en la tabla Densidad del líquido (*Liquid Density*) (solo asegúrese de que las unidades actuales sean las mismas que las suyas) y hacer clic en "Regresar" (*Regress*). Si algo sale mal durante la regresión, DWSIM se lo informará en el cuadro de texto que está debajo de los botones.




![](images/screens64/Compcreator0006.png)






![](images/screens64/Compcreator0007.png)



Para ver los datos de la regresión, haga clic en "View Regression". Debería ver sus puntos y una línea que representa la ecuación ajustada que DWSIM usará en sus simulaciones.




![](images/screens64/Compcreator0008.png)



#### Importación de datos de fuentes en línea

Puede importar datos de compuestos de algunas fuentes en línea, como la base de datos Cheméo. Vaya a Compuesto \> Importar datos de fuentes en línea (*Compound \> Import Data from Online Sources*) y explore las opciones disponibles.

Cuando termine de importar los datos de las fuentes en línea, se sobrescribirán los datos introducidos previamente en los cuadros de texto para las propiedades que haya seleccionado.




![](images/screens64/Img_v43_030.png)



#### Importación de datos de compuestos puros desde NIST ThermoML

DWSIM incluye una caché sin conexión de datos experimentales de compuestos puros extraídos del NIST ThermoML Archive. Esto le proporciona un compuesto completo (propiedades críticas, puntos normales de ebullición y de fusión, entalpía de fusión, y correlaciones de capacidad calorífica de gas ideal y de presión de vapor) sin necesitar una conexión a internet ni una cuenta de Cheméo.

El importador se abre desde dos lugares: el elemento **Índice local de ThermoData...** (*Local ThermoData Index...*) del menú **Agregar desde otras fuentes** (*Add From Other Sources*), en el paso Compuestos (*Compounds*) del asistente Nueva simulación (*New Simulation*), y **Configuración \> Configuración general \> Compuestos** (*Settings \> General Settings \> Compounds*) en una simulación ya cargada.

Escriba un nombre, un número CAS o un InChIKey en el cuadro de búsqueda y elija un compuesto de la lista de resultados. Después, el importador:

1.  Reúne todos los registros de ThermoML del compuesto seleccionado desde la caché local LiteDB, de todas las fuentes, y elige el mejor registro para cada propiedad (prefiere los ajustes proporcionados por la fuente, luego los que tienen más puntos de datos y, por último, la publicación más reciente).

2.  Para las propiedades que solo existen como conjuntos de puntos (T, valor), ajusta una ecuación DIPPR-101 para la presión de vapor cuando hay suficientes puntos disponibles.

3.  Si el registro no lleva una cadena SMILES (algo común en ThermoML), obtiene una de PubChem a partir del InChIKey, el número CAS o el nombre del compuesto.

4.  Fragmenta automáticamente la cadena SMILES en grupos de Joback, UNIFAC y Modified UNIFAC (Dortmund).

5.  Completa los huecos restantes mediante una cadena de estimadores: Joback para las propiedades críticas, los puntos de ebullición/fusión, las energías de formación, el calor de fusión y el Cp de gas ideal; Lee-Kesler para el factor acéntrico; Rackett para la densidad del líquido. Cuando la presión de vapor no se proporciona ni se ajusta, en tiempo de ejecución se recurre a la correlación de Pvp de Lee-Kesler integrada en DWSIM.

Los valores experimentales de ThermoML siempre tienen prioridad sobre los valores estimados. El campo **Comentarios** (*Comments*) del compuesto resultante se completa con un bloque de procedencia que indica, para cada propiedad, si el valor provino de una fuente (con la cita DOI) o de un ajuste local de curva, o qué estimador lo produjo. Esto le permite auditar el origen de cada número después de agregar el compuesto a su simulación.

El paquete sin conexión se descarga automáticamente desde un espejo público la primera vez que se usa el importador y se almacena en` %LOCALAPPDATA%/DWSIM/PureCompound` (o en el equivalente XDG en Linux/macOS). Las búsquedas posteriores solo consultan la base de datos local.

#### Creación del compuesto




![](images/screens64/Img_v43_031.png)



Si todo está bien, puede guardar los datos del compuesto en un archivo de base de datos XML. Vaya a Compuesto \> Exportar datos a base de datos XML (*Compound \> Export Data to XML Database*). La base de datos XML tiene la ventaja de manejar varios compuestos en un solo archivo.

También puede exportar el compuesto a un único archivo JSON. El formato de archivo JSON es muy fácil de editar si lo necesita:




![](images/screens64/Img_v43_032.png)



También puede guardar los datos del creador de compuestos en un archivo si cree que necesitará cambiarlos más adelante, o usarlos como punto de partida para otro compuesto (Archivo \> Guardar como (*File \> Save As*)):




![](images/screens64/Compcreator0016.png)



#### Adición del compuesto a una simulación

##### Carga de compuestos desde bases de datos XML

Para cargar el compuesto en una simulación, vaya a Configuración \> Configuración general \> User-Defined Datasets (*Settings \> General Settings \> User-Defined Datasets*) y haga clic en Agregar conjunto de datos de usuario (*Add User Dataset*). Seleccione el archivo de base de datos XML y haga clic en Abrir. Cree una nueva simulación y compruebe si el compuesto está en la lista (debería ser el último):




![](images/screens64/Img_v43_034.png)



##### Carga de compuestos desde archivos JSON

Puede cargar un compuesto desde un archivo JSON directamente con el menú Agregar desde otras fuentes (*Add From Other Sources*) del paso Compuestos (*Compounds*) del asistente Nueva simulación (*New Simulation*) y con el panel Configuración de la simulación (*Simulation Settings*).




![](images/screens64/Img_v43_001.png)



##### Observaciones

Cuando agrega el compuesto a la simulación, puede usar la utilidad de propiedades de compuestos puros para editar los datos, pero esos cambios solo se aplicarán a la simulación actual. Si necesita hacer cambios permanentes, tendrá que usar la utilidad Creador de compuestos (*Compound Creator*) para guardar el compuesto, o editar directamente el archivo XML o JSON y volver a cargarlo.

Si introduce datos tabulados de densidad del líquido para crear una curva experimental, recuerde activar la opción "Use Experimental Liquid Density Data" en la ventana de configuración del paquete de propiedades; de lo contrario, DWSIM usará la correlación de Rackett para estimar la densidad del líquido.




![](images/screens64/Compcreator0020.png)



