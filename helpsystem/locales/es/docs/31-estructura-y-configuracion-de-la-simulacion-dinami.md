# Estructura y configuración de la simulación dinámica

#### Configuración del modelo dinámico

Un modelo dinámico en DWSIM se puede configurar a partir de un diagrama de flujo resuelto en modo de estado estacionario. Además, cada corriente de materia (*Material Stream*) de frontera debe tener una especificación de presión o de flujo. En el modo dinámico, una operación unitaria (*Unit Operation*) Válvula (*Valve*) conectada a estas corrientes determina las relaciones presión-flujo para el resto del diagrama de flujo, a medida que los demás bloques de operaciones unitarias se resuelven en cada paso de tiempo (Figura [1](#fig:dyn1)).



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Ejemplo de un diagrama de flujo válido para el modo dinámico. Ambas corrientes de frontera están conectadas a válvulas. La corriente de entrada tiene una especificación de flujo, mientras que la corriente de salida tiene una especificación de presión.](images/screens60/dyn1.png)

*Figura 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Ejemplo de un diagrama de flujo válido para el modo dinámico. Ambas corrientes de frontera están conectadas a válvulas. La corriente de entrada tiene una especificación de flujo, mientras que la corriente de salida tiene una especificación de presión.*



#### Conjuntos de eventos

Los eventos dinámicos son cambios de propiedades que ocurren en un paso de tiempo definido. Un grupo de eventos dinámicos se denomina Conjunto de eventos (*Event Set*).

Los eventos de cambio de propiedad pueden pasar desde el estado anterior de forma ’repentina’ (cambio en escalón), lineal, log-lineal, log-lineal inversa o aleatoria entre los dos estados (el estado de referencia y el estado definido por el propio evento).

#### Matrices de causa y efecto

Las Matrices de causa y efecto (*Cause-and-Effect Matrices*) consisten en un conjunto de cambios de propiedades que ocurren después de que se activa una alarma durante la simulación dinámica. Cada activación de una alarma dispara un cambio de propiedad que define el usuario.

#### Integradores

Los Integradores (*Integrators*) son los componentes responsables de ejecutar el diagrama de flujo de forma secuencial en una simulación dinámica. Se pueden configurar para ejecutarse durante una duración especificada en intervalos fijos, y disparan los solvers de los balances de masa y de energía según la preferencia del usuario.

##### Variables monitoreadas

Cada integrador puede tener un conjunto de Variables monitoreadas (*Monitored Variables*), es decir, un conjunto de propiedades de objetos cuyos valores se almacenan después de cada paso de integración. Los valores de las variables monitoreadas se pueden exportar para visualizarlos más tarde en la Hoja de cálculo (*Spreadsheet*).

#### Programas

El Programa (*Schedule*) es un conjunto de definiciones que, en conjunto, se puede considerar como un *estudio de caso* en el contexto de una simulación dinámica. Para poder ejecutarse, un programa debe tener definidos los siguientes elementos:

- Integrador asociado (*Associated Integrator*), obligatorio

- Conjunto de eventos (*Event Set*), opcional

- Matriz de causa y efecto (*Cause-and-Effect Matrix*), opcional

- Estado inicial del diagrama de flujo (*Initial Flowsheet State*), opcional

Un programa se puede ejecutar desde la ventana **Controles del integrador** (*Integrator Controls*). Después de ejecutar un programa, los resultados (los valores de las variables monitoreadas en cada paso) se pueden copiar a una nueva hoja de cálculo.

