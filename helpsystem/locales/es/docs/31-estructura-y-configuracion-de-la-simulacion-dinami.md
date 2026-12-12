# Estructura y configuración de la simulación dinámica

#### Configuración del modelo dinámico

Un modelo dinámico en DWSIM se puede configurar a partir de un diagrama de flujo resuelto en modo de estado estacionario. Además, cada corriente de materia de frontera debe tener una especificación de presión o de flujo. En modo dinámico, una operación unitaria Válvula conectada a estas corrientes determinará las relaciones entre presión y flujo para el resto del diagrama de flujo, a medida que los demás bloques de operaciones unitarias se resuelven en cada paso de tiempo (Figura [1](#fig:dyn1)). El Asistente de dinámica (*Dynamics Wizard*) (Sección [Asistente de dinámica](#sec:dynamics-wizard)) verifica estos requisitos y prepara el diagrama de flujo para el modo dinámico.



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Ejemplo de un diagrama de flujo válido para el modo dinámico. Ambas corrientes de frontera están conectadas a válvulas. La corriente de entrada tiene una especificación de flujo, mientras que la corriente de salida tiene una especificación de presión.](images/screens60/dyn1.png)

*Figura 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Ejemplo de un diagrama de flujo válido para el modo dinámico. Ambas corrientes de frontera están conectadas a válvulas. La corriente de entrada tiene una especificación de flujo, mientras que la corriente de salida tiene una especificación de presión.*



#### Asistente de dinámica {#sec:dynamics-wizard}

El **Asistente de dinámica** (*Dynamics Wizard*) prepara una simulación convergida en estado estacionario para el modo dinámico. Lee la simulación, encuentra lo que necesita el modelo dinámico, propone un cambio para cada hallazgo y aplica los cambios que usted deja marcados. Se abre desde Dinámica \> Asistente de dinámica (*Dynamics \> Dynamics Wizard*) y desde la tarjeta Nueva simulación dinámica (*New Dynamic Simulation*) de la pantalla de bienvenida, y la Interfaz clásica y la Interfaz multiplataforma muestran el mismo asistente. Resuelva la simulación en estado estacionario antes de abrirlo, porque el asistente toma los tamaños y los coeficientes de flujo sugeridos del punto de operación convergido.

Los pasos son los siguientes. Si un paso no tiene ningún hallazgo, el asistente lo oculta.

- **Verificación (*Check*):** El asistente resume los hallazgos y muestra los valores a partir de los cuales calcula sus sugerencias: el tiempo de residencia objetivo de un recipiente, la apertura de diseño de una válvula, el paso de integración y la duración de la ejecución (Figura [2](#fig:dynwiz-check)). Si cambia un valor, los pasos siguientes sugieren nuevos números, y **Analizar de nuevo** (*Scan Again*) vuelve a leer la simulación.

- **Separadores (*Separators*):** Cada recipiente y cada tanque reciben un tamaño, un nivel normal y los lazos que mantienen su presión y su nivel (Figura [3](#fig:dynwiz-separators)). El asistente dimensiona el espacio de gas de un recipiente según el límite de Souders-Brown y el espacio de líquido según el tiempo de residencia objetivo en el nivel normal. Si cambia la orientación, el diámetro, la longitud o el nivel, la tabla vuelve a calcular el tiempo de residencia y la carga de gas. El lazo de presión mueve la válvula de la salida de gas, y el lazo de nivel mueve la válvula de la salida de líquido. Si un recipiente tiene una tercera salida, para el líquido pesado, también recibe un lazo que mantiene el nivel de la interfaz.

- **Válvulas (*Valves*):** En modo dinámico, una válvula calcula su flujo a partir de las presiones a sus dos lados, por lo que cada válvula necesita una caída de presión, un coeficiente de flujo y una característica (Figura [4](#fig:dynwiz-valves)). Cuando la caída en estado estacionario es demasiado pequeña para darle a la válvula autoridad sobre el flujo, el asistente propone una caída de diseño. Para un líquido, la caída de diseño es el mayor valor entre 0.7 bar y el 25 % de la presión manométrica de entrada, y para un gas, es el mayor valor entre 0.5 bar y el 10 % de la presión de entrada, mientras la presión de salida se mantiene en la mitad de la presión de entrada o más. Luego el asistente dimensiona el coeficiente de flujo (Kv) para que la válvula deje pasar el flujo de estado estacionario en la apertura de diseño, cambia la válvula al modo Kv y activa su característica: lineal en una salida de líquido que mueve un lazo de nivel, e isoporcentual en las demás válvulas. Cuando una salida de un separador o de un tanque va directamente a un producto, el asistente inserta una válvula en ella. Si cambia una presión, la apertura o el Kv, la tabla vuelve a calcular el resto.

- **Corrientes (*Streams*):** En modo dinámico, cada corriente mantiene su presión o su flujo, y la red calcula el otro. Una alimentación mantiene su flujo, y la unidad a la que entra calcula su presión. Un producto mantiene su presión, y la unidad de la que sale calcula su flujo. La tabla enumera las alimentaciones, los productos y las corrientes intermedias que mantienen su flujo, con la especificación que cada una debe mantener.

- **Holdup, Hidráulica (*Hydraulics*), Control e Integrador (*Integrator*):** Estos pasos enumeran los demás hallazgos, uno por fila, con el ajuste y el valor que propone el asistente. El paso Holdup compara los volúmenes de reactores, calentadores, enfriadores, intercambiadores, máquinas y tambores de columnas con los flujos que manejan. El paso Hidráulica asigna una conductancia de flujo a los calentadores, intercambiadores, bombas y compresores. El paso Control enumera los problemas de los lazos de control que la simulación ya tiene, y el paso Integrador define el paso de integración, la duración y las variables que registra la ejecución.

- **Resumen (*Summary*):** El asistente enumera los cambios que va a aplicar. Si **Ejecutar una prueba corta después de aplicar los cambios** (*Run a short test after applying the changes*) está marcado, el asistente ejecuta algunos pasos de integración después de aplicarlos.



<a id="fig:dynwiz-check"></a>
![<span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>El paso Verificación (<em>Check</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_check.png)

*Figura 2: <span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>El paso Verificación (<em>Check</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).*





<a id="fig:dynwiz-separators"></a>
![<span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>El paso Separadores (<em>Separators</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_separators.png)

*Figura 3: <span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>El paso Separadores (<em>Separators</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).*





<a id="fig:dynwiz-valves"></a>
![<span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>El paso Válvulas (<em>Valves</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_valves.png)

*Figura 4: <span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>El paso Válvulas (<em>Valves</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).*



Cuando usted hace clic en **Finalizar** (*Finish*), el asistente aplica los cambios marcados en el orden de los pasos, vuelve a resolver la simulación en estado estacionario para que la ejecución dinámica parta del nuevo punto de operación, y ejecuta la prueba. Luego el paso **Resultado** (*Result*) enumera los cambios que se aplicaron, el resultado de la solución en estado estacionario y el resultado de la prueba (Figura [5](#fig:dynwiz-result)). Si un cambio falla o la prueba se detiene con un error, el paso lo indica.

Las válvulas que dimensiona el asistente tienen activada la opción **Modo dinámico: resolver caudales especificados con la ecuación completa de la válvula** (*Dynamic mode: solve flow specs with the full valve equation*), para que la ejecución dinámica alcance las mismas presiones que el estado estacionario (Sección [Válvula](33-propiedades-dinamicas-de-las-operaciones-unitarias.md#sec:valve-dynamics)).



<a id="fig:dynwiz-result"></a>
![<span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>El paso Resultado (<em>Result</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_result.png)

*Figura 5: <span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>El paso Resultado (<em>Result</em>) del Asistente de dinámica (<em>Dynamics Wizard</em>).*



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

