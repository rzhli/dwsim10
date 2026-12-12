# Propiedades dinámicas de las operaciones unitarias

Además de los bloques dedicados a la simulación dinámica (indicadores, controladores), muchas operaciones unitarias estándar exponen propiedades dinámicas avanzadas cuando el diagrama de flujo se ejecuta en modo dinámico. Estas propiedades controlan fenómenos físicos como la masa térmica de la pared, el intercambio de calor con el ambiente, la inercia rotacional y el ensuciamiento. Esta sección describe las mejoras dinámicas disponibles para cada categoría de operación unitaria.

#### Tanque

El Tanque (*Tank*) ahora admite un balance de energía riguroso con pérdida de calor al ambiente y un modo de tanque cerrado con seguimiento de la presión del espacio de vapor. Están disponibles las siguientes propiedades dinámicas:

- **Closed Tank**: cuando está activado, el tanque se modela como un recipiente sellado. La presión se calcula a partir del flash volumen-temperatura del contenido acumulado, en lugar de fijarse en la presión atmosférica.

- **Temperatura ambiente** (*Ambient Temperature*) y **Ambient UA Product**: cuando UA \> 0, el intercambio de calor con el entorno se calcula como $Q_{amb}=UA\,(T_{amb}-T_{fluid})$ y se suma al balance de energía en cada paso de tiempo.

- **Presión de operación** (*Operating Pressure*): informa la presión interna actual (solo lectura en el modo de tanque abierto; calculada mediante flash en el modo de tanque cerrado).

#### Recipiente (separador)

El modelo dinámico del Recipiente (*Vessel*) se corrigió para que use la corriente de acumulación (en lugar de la corriente mezclada) en los cálculos de la fracción de líquido y del flujo másico, lo que garantiza un seguimiento coherente de las fases durante los transitorios. La EDO de la temperatura de la pared ahora incluye el paso de tiempo adecuado y la masa térmica de la pared en el denominador.

#### Calentador y enfriador

Tanto el Calentador (*Heater*) como el Enfriador (*Cooler*) comparten el mismo conjunto de mejoras dinámicas:

- **Wall Thermal Mass** (J/K): cuando se fija en un valor mayor que cero, la fuente de calor ya no transfiere energía directamente al fluido. En cambio, la fuente calienta la pared, y la pared intercambia calor con el fluido mediante un acoplamiento UA interno, lo que introduce un retardo térmico realista.

- **Temperatura de la pared** (*Wall Temperature*, K): la temperatura actual de la pared, que se actualiza en cada paso de tiempo mediante la EDO $\frac{dT_{wall}}{dt}=\frac{Q_{source}+Q_{amb}-Q_{fluid}}{M_{wall}\,c_{p,wall}}$ .

- **Temperatura ambiente** (*Ambient Temperature*) y **Ambient UA Product**: intercambio de calor con el ambiente, idéntico al del modelo Tanque.

#### Válvula {#sec:valve-dynamics}

La Válvula (*Valve*) ahora modela la dinámica del actuador y la detección de cavitación:

- **Actuator Time Constant** (s): reemplaza la cola de retardo discreto por un retardo de primer orden. La apertura real se mueve hacia el objetivo según $OP(t+\Delta t)=OP+\left(OP_{target}-OP\right)\left(1-e^{-\Delta t/\tau}\right)$ .

- **Opening Setpoint** (%): la apertura objetivo de la válvula para el retardo del actuador.

- **Liquid Pressure Recovery Factor** ( $F_{L}$ ): se usa para la detección de cavitación según la norma IEC 60534.

- **Cavitation Alarm**: se fija en True cuando la caída de presión supera $F_{L}^{2}(P_{1}-P_{v})$ .

Cuando la corriente que entra en una válvula o sale de ella mantiene su flujo en modo dinámico, la válvula calcula la presión en su otro lado. Si la opción **Modo dinámico: resolver caudales especificados con la ecuación completa de la válvula** (*Dynamic mode: solve flow specs with the full valve equation*) está activada, la válvula encuentra esa presión invirtiendo la misma ecuación que usa cuando se conocen ambas presiones, incluidos los límites de flujo crítico de la norma IEC 60534. Si la corriente de salida pide más flujo del que la válvula deja pasar cuando el flujo es crítico, la ejecución se detiene con un mensaje que indica el mayor flujo que puede pasar por la válvula. Si la opción está desactivada, la válvula usa las formas simplificadas de las versiones anteriores, que no consideran el flujo crítico. Las válvulas nuevas y las válvulas que dimensiona el Asistente de dinámica (*Dynamics Wizard*) tienen la opción activada. Cuando se abre un archivo guardado con una versión anterior, sus válvulas mantienen la opción desactivada, para que el archivo dé los mismos resultados que antes. La opción está en el editor de la válvula, y se habilita en los modos de cálculo Kv y Cv.

En estado estacionario, cuando una válvula en el modo Kv o Cv alcanza el límite de flujo crítico, la presión de salida que calcula es la presión a la que el flujo se vuelve crítico, y DWSIM muestra una advertencia, porque una presión menor aguas abajo deja pasar el mismo flujo.

#### Intercambiador de calor

El Intercambiador de calor (*Heat Exchanger*) dinámico agrega el crecimiento del ensuciamiento y la masa térmica de la pared:

- **Fouling Rate**: tasa lineal de crecimiento de la resistencia de ensuciamiento (m2.K/kW por segundo). La resistencia de ensuciamiento actual aumenta en cada paso: $R_{f}(t)=R_{f}(t-\Delta t)+\dot{R}_{f}\,\Delta t$ . El coeficiente global efectivo pasa a ser $U_{eff}=1/(1/U_{clean}+R_{f})$ .

- **Wall Thermal Mass** (J/K) y **Temperatura de la pared** (*Wall Temperature*, K): cuando la masa térmica de la pared es \> 0, la transferencia de calor se divide en dos resistencias (del fluido caliente a la pared y de la pared al fluido frío), y la temperatura de la pared evoluciona dinámicamente entre los dos fluidos.

#### Bomba, compresor y expansor

Estas tres operaciones unitarias de equipos rotativos, que antes se limitaban a delegar el cálculo al estado estacionario en el modo dinámico, ahora tienen modelos dinámicos completos con acumulación de materia, seguimiento de la presión e inercia rotacional:

- **Volumen** (*Volume*): volumen interno de la carcasa que se usa para la corriente de acumulación y para el flash presión-volumen.

- **Rotational Inertia** ( $J$ , kg.m2): momento de inercia del conjunto rotativo (motor/generador + impulsor/rotor). Cuando es \> 0, la velocidad cambia en rampa hacia el objetivo según $J\,d\omega/dt=\pm\tau_{motor}$ , en lugar de cambiar instantáneamente.

- **Current Speed** y **Target Speed** (RPM): velocidad de rotación actual y velocidad de rotación de consigna.

- **Motor Torque** / **Generator Torque** (N.m): par de accionamiento o de frenado disponible.

- **Surge Flow Fraction** y **Surge Alarm** (solo en el compresor): cuando el flujo volumétrico cae por debajo de la fracción especificada del flujo de diseño, la alarma de surge se fija en True.

#### Columna de destilación rigurosa

El modelo dinámico de la columna rigurosa incluye las siguientes capacidades nuevas:

- **Souders-Brown Coefficient** ( $C_{SB}$ , m/s): cuando es \> 0, activa las verificaciones de inundación y de lloriqueo en cada plato en cada paso de tiempo. Se detecta inundación cuando la velocidad del vapor supera $v_{flood}=C_{SB}\sqrt{(\rho_{L}-\rho_{V})/\rho_{V}}$ ; se detecta lloriqueo cuando cae por debajo del 10% de la velocidad de inundación.

- **Flooding Alarm** y **Weeping Alarm**: indicadores booleanos que se activan cuando alguna etapa supera el límite respectivo.

- **Apply Murphree Efficiency**: cuando está activado, la eficiencia de etapa de Murphree de cada plato se aplica al flujo de vapor en el modo dinámico, lo que reduce proporcionalmente la transferencia de masa efectiva.

- **Time Step Discretization**: número de subpasos internos por paso de integración, lo que permite una resolución más fina para la dinámica rígida de la columna.

#### Columna de destilación shortcut

La Columna shortcut (*Shortcut Column*) ahora admite el modo dinámico con volúmenes de acumulación separados para el condensador y el rehervidor. El cálculo de estado estacionario de Fenske-Underwood-Gilliland se usa para la inicialización; en los pasos de tiempo siguientes, se sigue de forma independiente el inventario del condensador y el del rehervidor, que intercambian vapor (hacia arriba) y líquido de reflujo (hacia abajo) en cada paso. Propiedades dinámicas disponibles:

- **Condenser Volume** y **Reboiler Volume** (m3): volúmenes de retención de líquido del tambor de reflujo y del fondo del rehervidor.

- **Condenser UA** y **Reboiler UA** (W/K): capacidad de transferencia de calor de cada intercambiador de calor.

#### Filtro

El Filtro (*Filter*) ahora admite el crecimiento dinámico de la torta y ciclos periódicos de retrolavado:

- **Cake Mass** (kg): masa de torta acumulada, que crece en cada paso como $\Delta m_{cake}=W_{solids}\,\eta\,\Delta t$ , donde $\eta$ es la eficiencia de separación.

- **Backwash Interval** y **Backwash Duration** (s): cuando el intervalo es \> 0, el filtro alterna entre filtración y retrolavado. Durante el retrolavado se elimina la torta y se detiene el flujo de filtrado.

El caudal de filtrado se calcula con la ley de Darcy a partir de la masa actual de la torta, la resistencia específica de la torta y la resistencia del medio filtrante.

#### Separador de componentes

El Separador de componentes (*Component Separator*) ahora admite el modo dinámico con retención interna. El material se acumula en un volumen especificado por la propiedad **Volumen** (*Volume*), y las fracciones de separación de los componentes se aplican al contenido acumulado en cada paso de tiempo.

#### Separador de sólidos

El Separador de sólidos (*Solids Separator*) ahora admite el modo dinámico con retención de sólidos y descarga por lotes:

- **Solids Holdup** (kg): masa de sólidos acumulada actual, que crece según la eficiencia de separación configurada.

- **Maximum Solids Holdup** (kg): cuando es \> 0, los sólidos se acumulan hasta alcanzar el máximo; entonces se dispara una descarga por lotes y la retención vuelve a cero. Cuando se fija en 0, la descarga es continua.

