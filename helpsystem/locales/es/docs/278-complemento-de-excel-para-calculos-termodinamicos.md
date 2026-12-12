# Complemento de Excel para cálculos termodinámicos

#### Introducción

El complemento de Excel de DWSIM expone a Microsoft Excel algunas de las rutinas internas de cálculo de propiedades termodinámicas, entre ellas:

- Propiedades de compuestos individuales (por ejemplo, punto de ebullición, capacidad calorífica, viscosidad...)

- Propiedades de mezclas monofásicas (por ejemplo, entalpía, entropía, masa molar, conductividad térmica, viscosidad...)

- Calculadoras de flash presión-temperatura, presión-entalpía, presión-entropía, presión-fracción de vapor y temperatura-fracción de vapor, con el algoritmo que usted elija

- Otras funciones auxiliares

La funcionalidad de cálculo de propiedades y de equilibrio está ahora disponible en Excel como cualquier otra función de complemento.

#### Instalación

El complemento de Excel forma parte de DWSIM Simulator para escritorio de Windows - debe instalarlo primero.

Recuerde la ubicación donde se instaló DWSIM, porque usará esa ubicación para encontrar el archivo XLL del complemento.

Después de instalar DWSIM, abra Excel y vaya a Archivo \> Opciones \> Complementos \> Administrar (Complementos de Excel) \> Ir \> Examinar (*File \> Options \> Add-Ins \> Manage (Excel Add-Ins) \> Go \> Browse*). Más información: Agregar o quitar complementos en Excel

Busque **DWSIM.xll** en el directorio de instalación de DWSIM si usa la versión de 32 bits de Excel; de lo contrario, busque **DWSIM_64.xll** si usa la versión de 64 bits.

#### Uso

Las funciones que expone este complemento se agrupan en una categoría llamada DWSIM:




![](images/screens64/Excel03.png)



Las funciones de cálculo de propiedades y de equilibrio requieren parámetros que deben ser uno o más valores devueltos por **GetPropPackList**, **GetCompoundList**, **GetPropList**, **GetCompoundPropList** y **GetPhaseList**. Estas funciones se explican por sí mismas y devuelven los valores en una sola columna, por lo que probablemente tendrá que seleccionar algunas celdas de una sola columna y llamar a las funciones con Ctrl+Shift+Enter:




![](images/screens64/Excel04.png)



Por ejemplo, la función **PTFlash** requiere el nombre del paquete de propiedades que se usará, los nombres de los compuestos y las fracciones molares, la temperatura en K y la presión en Pa, y usted puede proporcionar opcionalmente nuevos parámetros de interacción que sustituirán a los que DWSIM usa internamente. Los resultados del cálculo se devuelven como una matriz de (n+2) x (4), donde n es el número de compuestos. La primera fila contiene los nombres de las fases (Vapor, Liquid, Liquid2 y Solid, en este orden), la segunda contiene las fracciones molares de las fases y las demás líneas contienen las fracciones molares de los compuestos en las fases correspondientes:




![](images/screens64/Excel05.png)



Para las funciones de cálculo de flash PH, PS, TVF y PVF, se devuelve una línea adicional que contiene la temperatura en K o la presión en Pa en la primera columna.

#### Sustitución de los parámetros de interacción

Puede sustituir directamente los parámetros de interacción que usan los paquetes de propiedades cuando llama a los cálculos desde Excel, si proporciona matrices de n x n con los valores, donde n es el número de compuestos. Esta función es opcional y solo debe usarse cuando sepa exactamente lo que está haciendo.

La siguiente tabla muestra los parámetros de interacción que el usuario puede definir para cada paquete de propiedades:




![](images/screens64/excel1.png)



