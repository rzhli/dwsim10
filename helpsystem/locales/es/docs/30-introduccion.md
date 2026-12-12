# Introducción

Los modelos dinámicos de procesos se diferencian de los modelos de estado estacionario por su capacidad de capturar el comportamiento dependiente del tiempo. La diferencia va más allá de simplemente agregar una dimensión temporal: los modelos dinámicos incorporan términos de acumulación de materia y de energía, la dinámica de los lazos de control y el inventario (holdup) de los equipos, lo que proporciona una representación más realista de la operación real de la planta.

Mientras que el análisis en estado estacionario se usa principalmente para el diseño de diagramas de flujo de procesos, normalmente para determinar los balances de masa y de energía y los tamaños aproximados de los equipos, o tal vez las propiedades de las corrientes, la capacidad de los modelos dinámicos de modelar el comportamiento transitorio abre todo un nuevo campo de aplicaciones. Las aplicaciones típicas de los modelos dinámicos son las siguientes:

- análisis del comportamiento transitorio, incluido el desempeño durante el arranque, la parada y los cambios de carga;

- análisis y diseño de esquemas de control regulatorio (es decir, PID);

- diseño de procedimientos de operación óptimos, por ejemplo para optimizar la transición entre grados de producto;

- diseño de procesos por lotes;

- diseño de procesos continuos intrínsecamente dinámicos;

- ajuste de datos de operaciones en estado no estacionario, por ejemplo de experimentos dinámicos, que contienen mucha más información que los experimentos en estado estacionario, o estimación de parámetros del proceso a partir de datos transitorios de la planta;

- análisis de seguridad;

- contabilidad de inventarios y reconciliación de datos de planta;

- reestimación de parámetros en línea o fuera de línea para determinar los parámetros clave de operación;

- sensores virtuales (soft sensing) en línea;

- capacitación de operadores.

La simulación dinámica es más exigente desde el punto de vista computacional y más compleja matemáticamente que el análisis en estado estacionario. Conceptualmente, se puede ver como una secuencia de evaluaciones casi estacionarias en pasos de tiempo discretos, en la que las variables de estado se actualizan en cada paso según los cambios acumulados de materia y de energía.

El modelo dinámico comparte los mismos paquetes de propiedades físicas que el modelo de estado estacionario y simula el comportamiento del sistema químico de manera similar. Por otro lado, el modelo dinámico usa un conjunto diferente de ecuaciones de conservación, que tienen en cuenta los cambios que ocurren a lo largo del tiempo.

Las ecuaciones de los balances de materia, de energía y de composición incluyen un término adicional de acumulación (volumen), que se deriva con respecto al tiempo. Se usa integración numérica para determinar el comportamiento del proceso en pasos de tiempo sucesivos. Cuanto menor es el paso, más se acerca la solución calculada a la solución analítica. Sin embargo, esta ganancia en rigor se compensa con el tiempo de cálculo adicional que se necesita para simular la misma cantidad de tiempo real transcurrido. Se logra un compromiso razonable si se usa el mayor tamaño de paso posible que mantenga un grado de precisión aceptable sin volverse inestable.

En DWSIM, el modelado dinámico está a cargo del **Administrador de dinámica** (*Dynamics Manager*). Los componentes del modelado dinámico incluyen **Eventos** (*Events*) y **Conjuntos de eventos** (*Event Sets*), **Matrices de causa y efecto** (*Cause-and-Effect Matrices*), **Integradores** (*Integrators*), **Variables monitoreadas** (*Monitored Variables*) y **Programas** (*Schedules*).

