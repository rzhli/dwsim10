# Corrientes

#### Corriente de materia

La corriente de materia (*Material Stream*) representa un flujo de materia que entra, sale o pasa entre operaciones unitarias en el diagrama de flujo. Su estado termodinámico se determina mediante un cálculo flash cuyo tipo se selecciona entre las siguientes opciones:

- Temperatura y presión

- Presión y entalpía

- Presión y entropía

- Presión y fracción de vapor

- Temperatura y fracción de vapor

La especificación de flash seleccionada determina qué dos variables de estado intensivas se deben proporcionar; DWSIM calcula las demás propiedades termodinámicas a partir de ellas:

- Temperatura: temperatura de la corriente

- Presión: presión absoluta de la corriente

- Entalpía: entalpía específica de la corriente

- Entropía: entropía específica de la corriente

- Fracción molar (fase vapor) (*Molar Fraction (Vapor Phase)*): fracción molar de la fase vapor en la corriente

###### Composición

La composición de la corriente se puede especificar en cualquiera de las siguientes bases: fracción molar, fracción másica, flujo molar, flujo másico, fracción volumétrica de líquido estándar, molalidad o molaridad. La composición y las variables de estado de una corriente de materia solo se pueden editar cuando la corriente no tiene una conexión aguas arriba, es decir, cuando actúa como alimentación del diagrama de flujo y no como salida de una operación unitaria. Cuando una corriente recibe sus propiedades de una operación unitaria aguas arriba, pasa a ser de solo lectura: ese bloque aguas arriba calcula todas sus propiedades.

Cuando la composición se especifica como fracciones molares o másicas, los valores deben sumar uno. DWSIM normaliza los valores introducidos solo después de que el usuario pulsa el botón “Apply / Commit Changes”.

Las opciones de entrada de molaridad y molalidad están pensadas para simulaciones con electrolitos. Para la molaridad, las cantidades de soluto se introducen en moles y el volumen de disolvente en litros; para la molalidad, las cantidades de soluto se introducen en moles y la masa de disolvente en kilogramos.

###### Flujo

Se debe proporcionar al menos una especificación de flujo (másico, molar o volumétrico). Los otros dos se calculan a partir de la ecuación de estado una vez que se conocen la temperatura y la presión. Cuando la composición se da como flujos molares o másicos individuales de los componentes, el flujo total de la corriente se calcula como su suma. Cuando la composición se da como fracciones, se debe especificar por separado un flujo total en la corriente.

##### Método de cálculo

Una vez que se especifican las variables de estado, la composición y el flujo necesarios, la corriente de materia se resuelve en la siguiente secuencia:

1.  Un cálculo de equilibrio de fases (flash) determina el número de fases y la distribución de cada componente entre ellas.

2.  Las propiedades termodinámicas y de transporte de cada fase (densidad, entalpía, viscosidad, etc.) se evalúan individualmente con el paquete de propiedades seleccionado.

3.  Las propiedades globales de la mezcla se calculan como promedios de las propiedades de cada fase, ponderados por la fracción de cada fase.

De forma predeterminada se realiza un flash temperatura–presión (TP), pero se puede seleccionar otra especificación (p. ej., presión–entalpía) en la configuración de la simulación. Cuando la corriente está en modo de solo lectura (es decir, es la salida de una operación unitaria aguas arriba), los parámetros que proporciona esa operación determinan el tipo de flash; en la mayoría de los casos también es un flash TP.

###### Cómo forzar la fase de equilibrio

Puede forzar la fase de equilibrio si establece la propiedad **Forzar fase** (*Force Phase*) en el valor deseado (*Definición global* (*Global Definition*), *Vapor*, *Líquido* (*Liquid*) o *Sólido* (*Solid*). *Definición global* está seleccionada de forma predeterminada y lee el valor de la configuración del diagrama de flujo. El valor predeterminado de la propiedad para todo el diagrama de flujo es *No forzar* (*Do Not Force*).

Cuando esta propiedad se establece en uno de los nombres de fase (*Vapor*, *Líquido* o *Sólido*), se omite el cálculo de equilibrio y todos los compuestos se colocan en la fase seleccionada con la misma composición que la mezcla.

##### Parámetros de salida

Se calculan los siguientes elementos:

- Distribución de los componentes entre las fases. Las composiciones se pueden mostrar como fracciones molares o másicas mediante la lista desplegable Base de la composición (*Composition Basis*).

- Propiedades de las fases: entalpía específica, entropía específica, peso molecular, densidad, flujo volumétrico a T y P, fracción molar y másica de la fase, factor de compresibilidad, capacidad calorífica a presión constante (Cp), Cp/Cv, conductividad térmica, tensión superficial (solo fase líquida), viscosidad cinemática, viscosidad dinámica.

- Propiedades de la mezcla: entalpía específica, entropía específica, peso molecular, densidad, conductividad térmica.

Si la opción del algoritmo de flash “Calculate bubble and dew points at stream conditions” está activada, estos puntos también se muestran en la sección de propiedades “Mezcla” (*Mixture*).

#### Corriente de energía

La corriente de energía (*Energy Stream*) representa una tasa de transferencia de energía (potencia) que entra o sale de los límites de la simulación. Transporta cargas térmicas, trabajo de eje o energía eléctrica que consumen o producen las operaciones unitarias. Como DWSIM resuelve balances en estado estacionario, la corriente de energía se especifica como potencia (energía por unidad de tiempo) y no como una cantidad total de energía.

El usuario especifica directamente el valor de la potencia (p. ej., para imponer una carga térmica fija en un calentador), o bien la operación unitaria conectada lo calcula como resultado de su balance de energía.

###### Parámetros de entrada

Energía: energía por unidad de tiempo (potencia) que representa la corriente;

###### Parámetros de salida

Este objeto no tiene parámetros de salida.

