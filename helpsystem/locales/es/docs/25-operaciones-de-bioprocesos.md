# Operaciones de bioprocesos

Esta sección agrupa las operaciones unitarias orientadas a bioprocesos que se agregaron a DWSIM para dar soporte a flujos de trabajo de biorrefinería, fermentación y productos biológicos. En conjunto, permiten modelar de extremo a extremo tres trenes de proceso representativos: (i) etanol de segunda generación / combustible de aviación sostenible (Pretratamiento → Hidrólisis enzimática (*Enzymatic Hydrolysis*) → Fermentación → Centrífuga → UF/DF → Destilación); (ii) fabricación de proteínas recombinantes y enzimas (Fermentación → Centrífuga → Lisis → UF/DF → Cromatografía → Cristalización); y (iii) gas natural renovable (Digestor anaerobio (*Anaerobic Digester*) → Mejorador de biogás (*Biogas Upgrader*)). Las unidades reactivas comparten un modelo común de Balance térmico (*Thermal Balance*) (Isotérmico / Adiabático / Temperatura de salida definida) y publican la carga térmica neta en la corriente de energía Carga térmica (*Heat Duty*) conectada.

#### Pretratamiento de biomasa

###### Resumen {#resumen-13-.unnumbered}

El bloque de Pretratamiento (*Pretreatment*) convierte una suspensión lignocelulósica (celulosa + hemicelulosa + lignina) en una suspensión pretratada adecuada para una hidrólisis enzimática posterior o para la fermentación directa. Se pueden seleccionar cuatro tecnologías mediante el parámetro **Tecnología** (*Technology*): Ácido diluido (*Dilute Acid*), Explosión de vapor (*Steam Explosion*), Alcalino (*Alkaline*) y Organosolv. Cuando se selecciona una, se carga un conjunto típico de fracciones de conversión que el usuario puede modificar.

###### Reacciones y estequiometría {#reacciones-y-estequiometría-.unnumbered}

- **Celulosa → Glucosa** (hidrólisis): $(C_{6}H_{10}O_{5})_{n}+n\,H_{2}O\rightarrow n\,C_{6}H_{12}O_{6}$ , 1.111 g de glucosa por g de celulosa consumida.

- **Glucosa → HMF** (deshidratación): C $_{6}$ H $_{12}$ O $_{6}\rightarrow$ C $_{6}$ H $_{6}$ O $_{3}+3\,H_{2}O$ , un inhibidor furánico.

- **Hemicelulosa → Xilosa**: $(C_{5}H_{8}O_{4})_{n}+n\,H_{2}O\rightarrow n\,C_{5}H_{10}O_{5}$ , 1.136 g de xilosa por g de xilano.

- **Xilosa → Furfural**: C $_{5}$ H $_{10}$ O $_{5}\rightarrow$ C $_{5}$ H $_{4}$ O $_{2}+3\,H_{2}O$ .

- **Liberación de ácido acético**: proporcional a la hemicelulosa consumida, mediante el parámetro Acetic Acid Yield on Hemi (por defecto 0.12 g/g).

- **Solubilización de la lignina**: una fracción de la lignina definida por el usuario se convierte en un pseudocomponente Soluble Lignin.

###### Puertos {#puertos-2-.unnumbered}

- **Biomass Slurry (entrada)**: lignocelulosa suspendida en agua.

- **Pretreated Slurry (salida)**: azúcares, inhibidores, sólidos residuales y lignina soluble.

###### Parámetros de entrada {#parámetros-de-entrada-14-.unnumbered}

- **General**: Tecnología, Severity log R $_{0}$ , Tiempo de residencia (*Residence Time*), Solids Loading, Temperatura de salida (*Outlet Temperature*) opcional.

- **Compound Roles**: Celulosa, Hemicelulosa, Lignina, Glucosa, Xilosa, HMF, Furfural, Ácido acético (*Acetic Acid*), Agua, Soluble Lignin.

- **Conversion Fractions** (0–1): Celulosa → Glucosa, Glucosa → HMF, Hemicelulosa → Xilosa, Xilosa → Furfural, Solubilización de la lignina (*Lignin Solubilization*), Acetic Acid Yield on Hemi.

###### Resultados {#resultados-8-.unnumbered}

- Flujos másicos (kg/s) de celulosa y hemicelulosa consumidas, de lignina solubilizada, y de glucosa, xilosa, HMF, furfural y ácido acético producidos.

###### Notas prácticas {#notas-prácticas-.unnumbered}

- Las fracciones de conversión del pretratamiento dependen de la Tecnología seleccionada; los ajustes predefinidos Alcalino y Organosolv favorecen la remoción de lignina por sobre la liberación de azúcares, mientras que Ácido diluido maximiza la recuperación de xilosa (a costa de más furfural).

- Es deseable un bajo rendimiento de HMF/furfural porque estos inhibidores suprimen el crecimiento microbiano aguas abajo; se informan explícitamente para que el modelo del fermentador pueda tenerlos en cuenta (p. ej., mediante una expresión cinética UserScript en el Biorreactor).

#### Biorreactor

###### Resumen {#resumen-14-.unnumbered}

El Biorreactor (*Bioreactor*) modela un sistema de cultivo microbiano en el que la biomasa (células) crece sobre un sustrato limitante y, opcionalmente, produce uno o más productos metabólicos. A diferencia de los reactores químicos descritos anteriormente, el Biorreactor no depende de las reacciones definidas en el Administrador de reacciones (*Reactions Manager*) del diagrama de flujo. En cambio, usa expresiones cinéticas de la familia de Monod junto con roles de compuestos seleccionados por el usuario (biomasa, sustrato, producto, O $_{2}$ , CO $_{2}$ , fuente de N, agua) para calcular el crecimiento celular, el consumo de sustrato, la formación de productos y, en los cultivos aerobios, la captación de oxígeno y la producción de dióxido de carbono.

El Biorreactor admite tres modos de operación:

- **Continuo** (*Continuous*): quimiostato en estado estacionario con flujos constantes de alimentación y de salida del caldo.

- **Por lotes** (*Batch*): representa un reactor discontinuo por lotes como un estado estacionario promediado por ciclo para el diagrama de flujo circundante. Los balances microbianos se integran a partir de las concentraciones de sustrato/biomasa de entrada durante la *Duración del lote* (*Batch Duration*) $t_{b}$ especificada por el usuario; las concentraciones finales $S(t_{b}),\,X(t_{b}),\,P(t_{b})$ se escriben en la salida del caldo, y el flujo volumétrico equivalente que ve el diagrama de flujo es $Q_{eff}=V/t_{b}$ (una carga de volumen V procesada cada $t_{b}$ segundos). Los flujos másicos de la corriente de entrada se escalan por $Q_{eff}/Q_{in}$ para que la entrada promediada por ciclo coincida con $Q_{eff}$ ; se emite una advertencia cuando el $Q_{in}$ de la corriente aguas arriba difiere de $V/t_{b}$ en más de 5%.

- **Lote alimentado** (*Fed-Batch*): en este modelo simplificado, tiene la misma representación en estado estacionario promediado por ciclo que el modo Por lotes: el reactor recibe sustrato de forma continua, se llena hasta el volumen útil $V$ durante $t_{b}$ y se descarga al final. El flujo equivalente que ve el diagrama de flujo es nuevamente $Q_{eff}=V/t_{b}$ . Todavía no se ha implementado un tratamiento riguroso con variación de volumen (con concentraciones que se diluyen).

###### Modelos cinéticos {#modelos-cinéticos-.unnumbered}

La velocidad específica de crecimiento $\mu$ (1/h) se puede describir con una de las siguientes expresiones:

- **Monod**: $\mu=\mu_{max}\,S/(K_{s}+S)$ .

- **Contois**: $\mu=\mu_{max}\,S/(K_{s}\,X+S)$ , donde la constante de saturación aumenta en proporción a la concentración de biomasa; es útil para cultivos densos.

- **Moser**: $\mu=\mu_{max}\,S^{n}/(K_{s}+S^{n})$ , una generalización de Monod con exponente $n$ .

- **Haldane**: $\mu=\mu_{max}\,S/(K_{s}+S+S^{2}/K_{i})$ , que incluye la inhibición por sustrato mediante $K_{i}$ .

- **Script del usuario** (*User Script*): evalúa un script de IronPython en cada paso de integración; el script recibe los valores actuales de $X$ , $S$ , $P$ , $T$ , $p$ y debe devolver la velocidad específica de crecimiento $\mu$ (1/s). Esto permite usar modelos arbitrarios (Luedeking–Piret, Andrews, limitación por varios sustratos, etc.). Las siguientes variables de Python están disponibles dentro del ámbito del script:

- `S`: concentración de sustrato (g/L)

- `X`: concentración de biomasa (g/L)

- `Px`: concentración de producto (g/L)

- `T`: temperatura (K)

- `P`: presión (Pa)

- `mu_max`: velocidad específica de crecimiento máxima (1/s)

- `Ks`: constante de saturación (g/L)

- `Ki`: constante de inhibición (g/L)

- `reactor`: referencia al objeto Biorreactor

- `Flowsheet`: referencia al objeto del diagrama de flujo

El script debe asignar a la variable`mu` la velocidad específica de crecimiento calculada, en unidades de 1/s.

###### Balances de masa {#balances-de-masa-.unnumbered}

El modelo no estructurado integra el siguiente sistema de ODE:



\[
\begin{align*}
\frac{dX}{dt} & =\mu X-k_{d}X-\frac{F_{out}}{V}X\\
\frac{dS}{dt} & =-\frac{\mu X}{Y_{x/s}}-m_{s}X+\frac{F_{in}}{V}\bigl(S_{in}-S\bigr)\\
\frac{dP}{dt} & =Y_{p/s}\frac{\mu X}{Y_{x/s}}-\frac{F_{out}}{V}P
\end{align*}
\]


donde $X$ , $S$ y $P$ son las concentraciones de biomasa, sustrato y producto (g/L), $Y_{x/s}$ y $Y_{p/s}$ son coeficientes de rendimiento (g/g), $m_{s}$ es el coeficiente de mantenimiento (g/g/h), $k_{d}$ es la tasa de muerte endógena (1/h) y $V$ es el volumen útil (m $^{3}$ ).

###### Operación aerobia e intercambio de gases {#operación-aerobia-e-intercambio-de-gases-.unnumbered}

Cuando se habilita la opción **Aerobio** (*Aerobic*), el Biorreactor cierra automáticamente el balance elemental (C/H/O/N) de la estequiometría de crecimiento con las fórmulas de los compuestos asignados de biomasa, sustrato, oxígeno, dióxido de carbono, fuente de nitrógeno y agua. La reacción de crecimiento se escribe en la forma generalizada



\[
\mathrm{Substrate}+a\,\mathrm{O_{2}}+b\,\mathrm{NH_{3}}\;\longrightarrow\;Y_{x/s}\,\mathrm{Biomass}+Y_{p/s}\,\mathrm{Product}+c\,\mathrm{CO_{2}}+d\,\mathrm{H_{2}O}
\]


y los coeficientes $a$ , $b$ , $c$ , $d$ se obtienen de los cuatro balances elementales. A partir de ellos, el modelo informa:

- **Velocidad de captación de oxígeno (OUR)**, g O $_{2}$ /L/h

- **Velocidad de producción de dióxido de carbono (CER)**, g CO $_{2}$ /L/h

- **Cociente respiratorio** $RQ=CER/OUR$ (mol/mol)

El coeficiente volumétrico de transferencia de oxígeno $k_{L}a$ (1/h) se usa para verificar que la OUR especificada sea sostenible con la saturación de oxígeno disuelto supuesta; si no lo es, la velocidad de crecimiento se limita a la transferencia máxima de oxígeno.

###### Operación anaerobia {#operación-anaerobia-.unnumbered}

Cuando se deshabilita la opción **Aerobio**, el consumo de oxígeno se fuerza a cero y el balance elemental se resuelve en forma fermentativa: con $a=0$ , el balance de oxígeno se cierra mediante el coeficiente del agua $d$ , que puede volverse negativo cuando el sustrato está más oxidado de lo necesario para producir el conjunto supuesto de CO $_{2}$ , biomasa y producto (es decir, el agua se consume netamente, al estilo de Buswell). El balance de hidrógeno ya no se impone estrictamente, porque el hidrógeno sale del reactor implícitamente como productos reducidos que no se modelan (H $_{2}$ , ácidos grasos volátiles, alcoholes); para mantener el balance cerrado, el usuario debe configurar el compuesto **Producto** (*Product*) y el rendimiento **Y $_{p/s}$** de manera coherente con la fermentación prevista (p. ej., etanol con Y $_{p/s}\approx0.51$ g/g para la glucosa). En el modo anaerobio, el término de calor metabólico se fija en cero, porque la mayor parte de la entalpía de combustión se va con los productos reducidos.

###### Corrientes de salida {#corrientes-de-salida-.unnumbered}

El Biorreactor tiene dos salidas de materia:

- **Broth Outlet** (puerto 0, lateral): transporta la fase líquida principal: sustrato residual, biomasa, producto, agua y fuente de nitrógeno disuelta.

- **Offgas Outlet** (puerto 1, superior): transporta las especies volátiles: el CO $_{2}$ producido metabólicamente y, en el modo aerobio, el oxígeno que no se consumió. El puerto de gases de salida es opcional; si no hay ninguna corriente conectada, estos componentes permanecen en el diccionario del caldo, pero no se escriben aguas abajo.

###### Balance térmico {#balance-térmico-.unnumbered}

Las fermentaciones son exotérmicas: en los cultivos aerobios, la liberación de calor metabólico está estrechamente ligada a la velocidad de captación de oxígeno (OUR). El Biorreactor estima el calor metabólico con la correlación de Cooney-Wang-Mateles,



\[
\dot{Q}_{met}=\Delta H_{O_{2}}\cdot\dot{n}_{O_{2},\,consumed}\quad\mathrm{with}\quad\Delta H_{O_{2}}\approx460\;\mathrm{kJ/mol\,O_{2}}
\]


donde $\dot{n}_{O_{2}}$ es la velocidad molar de captación de oxígeno obtenida en el paso del balance elemental. El calor específico por mol de O $_{2}$ lo ingresa el usuario (por defecto 460 kJ/mol). En los cultivos anaerobios, el término de calor metabólico se fija en cero, porque la mayor parte de la entalpía de combustión sale del reactor con los productos reducidos (etanol, lactato, etc.).

Hay tres modos térmicos disponibles mediante el parámetro **Modo térmico** (*Thermal Mode*):

- **Isotérmico** (*Isothermal*): la temperatura del caldo se mantiene en la temperatura de entrada y la carga térmica neta requerida se informa como enfriamiento ( $\dot{Q}_{duty}$ negativo). Este es el modo por defecto y el modo de operación industrial más común.

- **Adiabático** (*Adiabatic*): no se aplica ninguna carga térmica externa; el calor metabólico eleva la temperatura de salida según $\Delta T=\dot{Q}_{met}/(\dot{m}\,c_{p})$ en la operación continua, o según $\Delta T=\dot{Q}_{met}\tau/(m_{holdup}\,c_{p})$ en los modos por lotes / lote alimentado.

- **Temperatura de salida definida** (*Defined Outlet Temperature*): el usuario fija la temperatura de salida y el Biorreactor calcula hacia atrás la carga térmica neta a partir del balance de entalpía $\dot{m}\,c_{p}(T_{out}-T_{in})=\dot{Q}_{met}+\dot{Q}_{duty}$ .

En todos los modos, el valor calculado de $\dot{Q}_{duty}$ (kW, positivo = calentamiento, negativo = enfriamiento) se publica en la corriente de energía **Carga térmica** (*Heat Duty*) conectada.

###### Compuestos y el Creador de compuestos de biomasa {#compuestos-y-el-creador-de-compuestos-de-biomasa-.unnumbered}

La biomasa se trata como un compuesto normal de DWSIM con una fórmula elemental definida por el usuario (normalmente C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , p. ej., CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ para una célula seca representativa). En las herramientas de la base de datos de compuestos se incluye un formulario auxiliar,*Creador de compuestos de biomasa* (*Biomass Compound Creator*): el usuario ingresa la fórmula, el peso molecular por C y algunos valores cinéticos por defecto, y la herramienta genera una definición de compuesto en JSON (que incluye una estimación del calor de formación al estilo de Heijnen). El compuesto generado mantiene una temperatura crítica de 8000 K, de modo que nunca se vaporiza, y toma su presión crítica del volumen molar a una densidad del líquido de 1100 kg/m $^{3}$ , lo que le da a una ecuación de estado cúbica (Peng-Robinson, SRK) un covolumen del tamaño de la molécula. Así, una suspensión que contiene estos compuestos permanece líquida con esos paquetes.

Con DWSIM se distribuye una pequeña base de datos de microorganismos comunes, que se pueden agregar a una simulación como cualquier compuesto normal:*Escherichia coli*, *Saccharomyces cerevisiae* (levadura de panadería), *Pichia pastoris* (Komagataella phaffii), *CHO* (células de mamífero), *Microalgae* fotosintéticas genéricas, *Activated Sludge* de cultivo mixto y un marcador genérico *Biomass* (CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ ).

###### Puertos {#puertos-3-.unnumbered}

El Biorreactor tiene dos corrientes de entrada y dos corrientes de salida:

- **Inlet (Feed)**: alimentación líquida (sustrato, inóculo, nutrientes, agua).

- **Sparger Gas Inlet (Optional)**: alimentación de gas (normalmente aire) para cultivos aerobios; suministra O $_{2}$ y arrastra el CO $_{2}$ .

- **Broth Outlet**: salida de líquido que contiene sustrato residual, biomasa y productos.

- **Offgas Outlet**: salida de gas que transporta CO $_{2}$ , O $_{2}$ sin reaccionar y vapor de agua.

- **Carga térmica** (corriente de energía): publica la carga térmica neta $\dot{Q}_{duty}$ (kW, positivo = calentamiento, negativo = enfriamiento) requerida para cumplir el modo térmico seleccionado.

###### Parámetros de entrada {#parámetros-de-entrada-15-.unnumbered}

El editor está organizado en cuatro pestañas: Conexiones (*Connections*), Parámetros (*Parameters*), Resultados (*Results*) y Anotaciones (*Annotations*). Los parámetros de entrada son:

- **General**: Paquete de propiedades (*Property Package*), Modo de operación (*Operating Mode*), Modelo cinético (*Kinetic Model*), opción Aerobio, Volumen útil (*Working Volume*), Duración del lote (*Batch Duration*).

- **Compound Roles**: compuestos de biomasa, sustrato, producto, oxígeno, CO $_{2}$ , fuente de N y agua.

- **Cinética** (*Kinetics*): $\mu_{max}$ (1/h), $K_{s}$ (g/L), $K_{i}$ (g/L, Haldane), exponente de Moser $n$ .

- **Stoichiometry / Yields**: $Y_{x/s}$ (g/g), $Y_{p/s}$ (g/g), mantenimiento $m_{s}$ (g/g/h), tasa de muerte $k_{d}$ (1/h).

- **Oxygen Transfer**: $k_{L}a$ (1/h).

- **Balance térmico** (*Thermal Balance*): Modo térmico (Isotérmico / Adiabático / DefinedOutletTemperature), Heat per mol O $_{2}$ (J/mol, valor por defecto de Cooney 460 000), Punto de consigna de la temperatura de salida (*Outlet Temperature Setpoint*) (K, se usa solo cuando Modo térmico = DefinedOutletTemperature).

- **User Kinetics Script**: script del diagrama de flujo que se evalúa cuando el Modelo cinético se configura como UserScript.

###### Resultados {#resultados-9-.unnumbered}

La pestaña Resultados informa, después del cálculo:

- Concentraciones de biomasa, sustrato y producto a la salida (g/L).

- Velocidad específica de crecimiento promedio $\mu$ (1/h).

- Velocidades de captación de oxígeno y de producción de CO $_{2}$ (g/L/h) y cociente respiratorio.

- Liberación de calor metabólico $\dot{Q}_{met}$ (kW) estimada con la correlación de Cooney.

- Carga térmica neta $\dot{Q}_{duty}$ (kW, positivo = calentamiento, negativo = enfriamiento) publicada en la corriente de energía Carga térmica.

- Temperatura de salida (K): es igual a la temperatura de entrada en el modo Isotérmico, se obtiene del balance de entalpía en el modo Adiabático, o es igual al punto de consigna del usuario en el modo Temperatura de salida definida.

###### Notas prácticas {#notas-prácticas-1-.unnumbered}

- Proporcione un conjunto coherente de roles de compuestos: como mínimo, se deben definir los compuestos de biomasa y de sustrato; los de oxígeno, CO $_{2}$ , fuente de N y agua solo se requieren cuando la opción **Aerobio** está habilitada.

- En los modos Por lotes y Lote alimentado, la Duración del lote $t_{b}$ define tanto el intervalo de integración como el período del ciclo de la representación equivalente en estado estacionario: el flujo volumétrico equivalente que se intercambia con el diagrama de flujo es $Q_{eff}=V/t_{b}$ . Para mantener cerrado el balance de masa del diagrama de flujo, configure el flujo volumétrico de la corriente aguas arriba de modo que $Q_{in}\approx V/t_{b}$ (de lo contrario, se emite una advertencia). Si se usan duraciones más cortas con tolerancias más estrictas, la precisión mejora cerca de la fase de crecimiento exponencial.

- Cuando use un modelo cinético UserScript, mantenga el script corto y sin efectos secundarios, porque se llama en cada paso de integración.

- Si el balance elemental no se puede cerrar (p. ej., porque falta un rol de compuesto requerido o su fórmula está incompleta), el Biorreactor recurre a un balance puramente cinético y no informa OUR, CER ni RQ.

###### Trayectorias dinámicas y gráficos {#trayectorias-dinámicas-y-gráficos-.unnumbered}

Cada cálculo del Biorreactor ahora registra la trayectoria interna completa del integrador de Euler explícito en un objeto transitorio`LastTrajectory`. En los modos de cinética de crecimiento (Monod, Contois, Moser, Haldane), las series almacenadas son X(t), S(t), P(t), la velocidad específica de crecimiento μ(t), las velocidades específicas de sustrato y de producto q $_{S}$ / q $_{P}$ , y los flujos metabólicos OUR, CER y RQ. En el modo de Hidrólisis enzimática (*Enzymatic Hydrolysis*), las series siguen en cambio las concentraciones de celulosa, hemicelulosa, glucosa y xilosa a lo largo del tiempo. Dos botones nuevos en la parte inferior de la pestaña Parámetros abren los resultados: **Results & Charts…** abre un cuadro de diálogo modal de OxyPlot con las pestañas Growth, Specific Rates, Metabolic Fluxes (o Hydrolysis), una pestaña Personalizado para elegir y graficar series, y una cuadrícula Tabla de datos (*Data Table*); su barra de herramientas exporta a CSV, a PNG (1600×900) el gráfico actual, y ofrece Copy-CSV-to-Clipboard. **Exportar series temporales…** (*Export Time Series…*) es un acceso directo a CSV con un solo clic. La trayectoria se limita a 2000 muestras con duplicación geométrica del intervalo y se marca como` XmlIgnore` /`JsonIgnore`, de modo que se vuelve a llenar en cada cálculo (Calculate) y nunca se guarda en el archivo del diagrama de flujo.

#### Reactor de pirólisis rápida CFB

###### Resumen {#resumen-15-.unnumbered}

El Reactor de pirólisis rápida de lecho fluidizado circulante (CFB) (*CFB Fast Pyrolysis Reactor*) modela un reactor de tubo ascendente diluido para la conversión termoquímica rápida de biomasa lignocelulósica seca en bioaceite, gas no condensable y carbonizado. La arena caliente en circulación (normalmente sílice u olivino) suministra el calor endotérmico de la pirólisis; la arena se devuelve a una temperatura fijada por el usuario (modo externo) o se recalienta mediante la combustión del carbonizado producido en un regenerador acoplado (modo de combustor de carbonizado interno). El bloque está pensado como un reemplazo directo de las cajas negras de equilibrio al estilo de Aspen/CHEMCAD, que no pueden resolver los perfiles axiales de temperatura, de tiempo de residencia ni de rendimientos.

###### Esquema cinético {#esquema-cinético-.unnumbered}

El reactor usa una versión reducida del esquema de pirólisis de lignocelulosa de varios pasos de Ranzi et al.. La celulosa, la hemicelulosa y la lignina primero se activan a un sólido intermedio (CELLA, HCEA, LIGA) y luego se descomponen por ramas paralelas en vapores primarios (pseudocomponente de bioaceite), gas no condensable y carbonizado, con un paso secundario de craqueo de vapores BIO_OIL $\rightarrow$ GAS que se vuelve significativo cuando los tiempos de residencia del vapor superan los 2 s. Cada paso elemental es de primer orden en la fracción másica del sólido o del vapor correspondiente y sigue una forma de Arrhenius $k=A\exp(-E_{a}/RT)$ . Los factores preexponenciales y las energías de activación por defecto reproducen el rango de rendimiento de bioaceite de 65–75 % en peso informado para pino y madera dura a 773–823 K y con tiempos de residencia del vapor inferiores a 2 s, y se degradan de forma gradual hacia el comportamiento clásico de tres pseudocomponentes de Shafizadeh cuando las velocidades de activación de las especies intermedias son grandes. Las propiedades del carbonizado usan las correlaciones de Debiagi et al..

###### Hidrodinámica y balance de energía {#hidrodinámica-y-balance-de-energía-.unnumbered}

El tubo ascendente se discretiza en*NumAxialCells* (por defecto 50) celdas PFR unidimensionales de longitud $\Delta z=H/N$ . Cada celda se resuelve con un subpaso RK2 para los balances de masa acoplados de las especies y con un balance de energía celda por celda entre los sólidos (biomasa + intermedios + carbonizado) y el gas portador junto con la arena. La retención de sólidos se toma como un valor de tubo ascendente diluido fijado por el usuario (por defecto 0.05, arena Geldart-A). La corriente de arena caliente entra a*SandInletTemperature_K* con una relación másica arena/biomasa*SandToBiomassRatio* (por defecto 15 kg/kg) y se enfría adiabáticamente (menos una fracción*HeatLossFraction*) a medida que suministra la demanda endotérmica de $\Delta H_{pyr}\approx250$ kJ/kg. La velocidad del gas en cada celda aumenta con el vapor acumulado generado aguas arriba, de modo que el tiempo de residencia efectivo del vapor informado a la salida se corrige por sí solo por el aumento de masa de la desvolatilización primaria.

###### Combustor de carbonizado interno opcional {#combustor-de-carbonizado-interno-opcional-.unnumbered}

Cuando*SandMode = InternalCharCombustor*, el reactor itera la relación arena/biomasa (a partir de la estimación inicial proporcionada por el usuario) hasta que la carga térmica del combustor de carbonizado coincide con la demanda endotérmica neta del tubo ascendente dentro de 0.5 %. El combustor se dimensiona estequiométricamente sobre el carbonizado producido (que se supone carbono puro), con un*CharCombustorExcessAir* fijado por el usuario (por defecto 20 %) y una pequeña fracción de pérdida de calor; la temperatura adiabática de los gases de combustión y el flujo másico de aire se informan en la pestaña Resultados (*Results*) y se exportan al conector de salida de gases de combustión cuando existe. En este modo, el conector de energía lleva una carga térmica nula (el sistema es autotérmico); el modo externo informa la carga térmica neta de pirólisis en el conector de energía, como en una configuración clásica de lecho calentado.

###### Trayectoria axial, gráficos y exportación {#trayectoria-axial-gráficos-y-exportación-.unnumbered}

Cada cálculo (Calculate) registra el perfil axial completo, la temperatura $T(z)$ , el tiempo de residencia acumulado del vapor $\tau(z)$ , las velocidades del sólido y del gas, la retención de sólidos y las fracciones másicas de 9 especies (CELL, CELLA, HCE, HCEA, LIG, LIGA, CHAR, BIO_OIL, GAS), en una propiedad transitoria`LastTrajectory` del tipo`CFBPyrolysisTrajectoryResult`. La pestaña Parámetros del editor tiene dos botones:*Results“ Charts…* abre un cuadro de diálogo de varias pestañas basado en OxyPlot (Temperatura, Especies, Hydrodynamics, Vapor Residence, Resumen, Personalizado, Tabla de datos) con exportación a PNG de 1600×900 y exportación a CSV del perfil completo junto con el resumen de salida;*Exportar series temporales…* (*Export Time Series…*) es un acceso directo a CSV con un solo clic. La trayectoria se marca como`XmlIgnore` /`JsonIgnore` y se vuelve a llenar en cada cálculo (no se guarda en el archivo del diagrama de flujo).

#### Digestor anaerobio

###### Resumen {#resumen-16-.unnumbered}

El Digestor anaerobio (*Anaerobic Digester*) convierte un único compuesto Organic Substrate seleccionado por el usuario en biogás (CH $_{4}$ + CO $_{2}$ ) y biomasa de lodo, con una estequiometría de tipo Buswell que depende de la fórmula elemental del sustrato y se escala con una eficiencia de remoción de DQO especificada por el usuario. El modelo es una representación de caja negra de nivel A (Tier-A), adecuada para balances de masa y energía a nivel de diagrama de flujo y para estimar el rendimiento de biogás.

###### Estequiometría y balance de DQO {#estequiometría-y-balance-de-dqo-.unnumbered}

Para un sustrato C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , la ecuación de Buswell da



\[
C_{a}H_{b}O_{c}N_{d}S_{e}+\bigl(a-\tfrac{b}{4}-\tfrac{c}{2}+\tfrac{3d}{4}+\tfrac{e}{2}\bigr)\,H_{2}O\;\longrightarrow\;\bigl(\tfrac{a}{2}-\tfrac{b}{8}+\tfrac{c}{4}+\tfrac{3d}{8}+\tfrac{e}{4}\bigr)\,CO_{2}+\bigl(\tfrac{a}{2}+\tfrac{b}{8}-\tfrac{c}{4}-\tfrac{3d}{8}-\tfrac{e}{4}\bigr)\,CH_{4}+d\,NH_{3}+e\,H_{2}S
\]


La DQO teórica del sustrato se calcula a partir de su fórmula y se usa para escalar el avance de la reacción: DQO removida real = DQO de la alimentación × **CODRemovalEfficiency**. Una fracción de la DQO removida se destina a la síntesis de biomasa mediante el parámetro **Biomass Yield on COD** (≈ 1.42 g DQO por g SSV); el resto impulsa la producción de biogás. El usuario puede sobrescribir la fracción molar de CH $_{4}$ en el biogás (de lo contrario, sigue la división de Buswell).

El azufre ligado en la fórmula del sustrato no necesita un tratamiento separado aquí: Buswell lo libera como H $_{2}$ S y el término $-e/4$ del coeficiente de CH $_{4}$ es el metano que cuesta. El sulfato, que no forma parte de la molécula, se trata con el balance de azufre que se describe más abajo.

###### Puertos {#puertos-4-.unnumbered}

- **Alimentación (entrada)**: aguas residuales orgánicas, lodo o suspensión de residuos agrícolas.

- **Effluent (salida)**: líquido estabilizado con DQO residual, NH $_{3}$ y biomasa (lodo).

- **Biogas (salida)**: mezcla de CH $_{4}$ / CO $_{2}$ , más H $_{2}$ S si la alimentación contiene azufre (consulte Balance de azufre (*Sulfur Balance*) más abajo), más cualquier gas disuelto que traiga la alimentación. Si Saturar el biogás con agua está activado, el biogás también lleva vapor de agua hasta su punto de rocío a la temperatura de salida.

- **Carga térmica (*Heat Duty*), corriente de energía**: carga térmica neta requerida para mantener el Modo térmico (*Thermal Mode*) seleccionado.

###### Parámetros de entrada {#parámetros-de-entrada-16-.unnumbered}

- **General**: Volumen útil (*Working Volume*), HRT.

- **Compound Roles**: Organic Substrate, metano, CO $_{2}$ , agua, NH $_{3}$ , biomasa (lodo), H $_{2}$ S. El último es opcional: si no se define, el balance de azufre igual se ejecuta e informa sus resultados, pero el H $_{2}$ S no se escribe en las corrientes de salida. ADM1-S agrega otro rol opcional, el portador de sulfato, que recibe el sulfato que los reductores no respiraron y lo saca con el efluente; sirve el ácido sulfúrico o cualquier sal de sulfato, porque el azufre se convierte mediante la fórmula elemental del propio compuesto.

- **Digester Parameters**: COD Removal Efficiency (0–1), Biomass Yield on COD (g SSV / g DQO), Methane Mole Fraction Override.

- **Balance térmico** (*Thermal Balance*): Modo térmico, Heat per g COD Removed (J/g, por defecto -500), Saturar el biogás con agua (desactivado por defecto). La digestión anaerobia es casi termoneutra: el calor liberado es el calor de combustión del sustrato menos el del metano formado, alrededor de -700 J/g DQO para los carbohidratos y cercano a cero, o ligeramente endotérmico, para los ácidos grasos, los lípidos y las proteínas; el rango de -200 a -800 J/g DQO cubre la mayoría de las alimentaciones. Cuando esta opción está activada, el agua pasa del efluente al biogás hasta que el gas alcanza su punto de rocío a la temperatura y la presión de salida; el punto de rocío se obtiene de un flash del biogás seco con exceso de agua en el paquete de propiedades del reactor. El calor de vaporización de esa agua se suma a la carga térmica o, en el modo adiabático, reduce la temperatura de salida. Actívela cuando las unidades aguas abajo (desulfuración, gasómetro, compresión) deban ver la carga real de agua del biogás; si está desactivada, el biogás sale seco, como en las versiones anteriores.

###### Balance de azufre {#balance-de-azufre-.unnumbered}

El ADM1 estándar (Batstone et al. 2002) deja la reducción de sulfato fuera de su alcance, así que ninguno de los cuatro modelos sigue el azufre por sí solo. DWSIM agrega encima un balance de azufre, disponible en los cuatro: usted declara el azufre que entra en el digestor, y el modelo lo mineraliza a sulfuro y lo reparte entre el biogás (como H $_{2}$ S) y el efluente. Esto es importante para el biogás porque el H $_{2}$ S es lo que dimensiona la etapa primaria de desulfuración antes de cualquier mejoramiento, y sustratos como el purín de cerdo contienen mucho.

El sulfato y el azufre orgánico se declaran por separado porque se comportan de manera diferente, y esa distinción es justamente el objetivo:

- **El azufre de sulfato** no tiene DQO propia. Para reducirlo a sulfuro se necesitan ocho electrones por azufre, 64 kg DQO por kmol S, o 2 g DQO por g S, que se toman del mismo conjunto que de otro modo habría producido metano. Espere una pérdida real de CH $_{4}$ .

- **El azufre orgánico** llega ya reducido dentro de la molécula del sustrato. Su mineralización no es un paso redox, así que produce H $_{2}$ S sin costo en metano.

- **Entradas**: Influent Sulfate Sulfur (mg S/L, como S y no como SO $_{4}$ ), Substrate Organic Sulfur (g S/kg de sustrato), Assumed pH for Sulfide Speciation, y el rol de compuesto H $_{2}$ S.

Deje Substrate Organic Sulfur en $-1$ para que se lea de la fórmula elemental del compuesto sustrato, lo que lo mantiene coherente con la DQO teórica; asígnele un valor solo para declarar el azufre que la fórmula omite. Solo el H $_{2}$ S no disociado es volátil, y su pK $_{a1}$ de aproximadamente 7 está justo en el rango de operación, así que la división gas/líquido depende fuertemente del pH: BlackBox y ADM1-Lite, que no tienen un pH mecanístico, usan el pH supuesto (Assumed pH), mientras que ADM1-Full y ADM1-S lo ignoran y usan su propio pH de balance de cargas.

El sulfuro ya disuelto en la alimentación se une al mismo conjunto en lugar de pasar sin cambios. En BlackBox, ADM1-Lite y ADM1-Full este balance es estequiométrico: la contabilidad de electrones es correcta, pero se supone que todo el sulfato alimentado se reduce y no hay una dinámica de poblaciones detrás. La competencia cinética entre las bacterias reductoras de sulfato y las metanógenas por el hidrógeno y el acetato es el objeto del cuarto modelo, ADM1-S, que se describe al final de esta sección.

###### Resultados {#resultados-10-.unnumbered}

- DQO de la alimentación (*Feed COD*), DQO removida, sustrato consumido, flujo molar de biogás, flujos másicos de CH $_{4}$ y CO $_{2}$ , fracción molar de CH $_{4}$ , rendimiento específico de CH $_{4}$ (Nm³/kg DQO), producción de lodo, calor metabólico, carga térmica neta, temperatura de salida.

- Azufre: H $_{2}$ S en el biogás (ppmv, base seca, el número que dimensiona la etapa de desulfuración), flujo másico de H $_{2}$ S y sulfuro disuelto en el efluente (kg S/m³).

###### Notas prácticas {#notas-prácticas-2-.unnumbered}

- La digestión anaerobia mesofílica típica opera a 35 °C con CODRemovalEfficiency 0.75–0.90 y BiomassYield_gVSS 0.04–0.10. La operación termofílica (55 °C) da una mayor remoción, pero requiere una Carga térmica significativa.

###### Modelo ADM1-Lite (ADM1 reducido) {#modelo-adm1-lite-adm1-reducido-.unnumbered}

Un segundo modo de fidelidad (**Digester Model = ADM1Lite**) reemplaza la estequiometría de caja negra de Buswell por una versión reducida del IWA Anaerobic Digestion Model No. 1. El modelo reducido sigue cuatro sustratos solubles agrupados (azúcares S $_{s}$ , ácidos grasos volátiles S $_{VFA}$ , acetato S $_{Ac}$ e hidrógeno S $_{H_{2}}$ ) y cuatro poblaciones microbianas (hidrolizadoras/acidogénicas X $_{hyd}$ , acetogénicas X $_{ace}$ , metanógenas acetoclásticas X $_{am}$ , metanógenas hidrogenotróficas X $_{hm}$ ). La cinética de Monod gobierna cada paso de consumo, con inhibición no competitiva por H $_{2}$ en la acetogénesis:



\[
\rho_{j}=k_{m,j}\,\frac{S_{j}}{K_{S,j}+S_{j}}\,X_{j}\,I_{H_{2}},\qquad I_{H_{2}}=\frac{1}{1+S_{H_{2}}/K_{I,H_{2}}}
\]


La biomasa crece con rendimientos Y $_{j}$ sobre cada sustrato y decae con cinética de primer orden (k $_{dec}$ ). El sistema se integra durante 10× HRT (continuo) o BatchDuration (por lotes) con un integrador de Euler explícito (20 000 pasos) hasta obtener una composición de salida casi estacionaria; luego, la generación de CH $_{4}$ y CO $_{2}$ se calcula a partir del balance de DQO (4 g DQO / g CH $_{4}$ ). Se expone una estimación aproximada del pH, basada en la concentración acumulada de AGV.

###### Entradas de ADM1-Lite {#entradas-de-adm1-lite-.unnumbered}

- **Estado inicial (8)**: S $_{s,0}$ , S $_{VFA,0}$ , S $_{Ac,0}$ , S $_{H_{2},0}$ , X $_{hyd,0}$ , X $_{ace,0}$ , X $_{am,0}$ , X $_{hm,0}$ (todos en g DQO / L o g SSV / L).

- **Cinética (15)**: k $_{hyd}$ , k $_{m,su}$ / K $_{S,su}$ / Y $_{su}$ , k $_{m,vfa}$ / K $_{S,vfa}$ / Y $_{ace}$ , K $_{I,H_{2}}$ , k $_{m,ac}$ / K $_{S,ac}$ / Y $_{am}$ , k $_{m,h_{2}}$ / K $_{S,h_{2}}$ / Y $_{hm}$ , k $_{dec}$ . Los valores por defecto siguen los valores de parámetros mesofílicos de Batstone.

###### Resultados de ADM1-Lite {#resultados-de-adm1-lite-.unnumbered}

- Valores finales de S $_{s}$ , S $_{VFA}$ , S $_{Ac}$ , S $_{H_{2}}$ , X $_{hyd}$ , X $_{ace}$ , X $_{am}$ , X $_{hm}$ ; estimación aproximada del pH. Los flujos másicos de biogás, el balance de DQO y la contabilidad térmica se comparten con la ruta BlackBox.

###### Modelo ADM1-Full (Batstone 2002 / BSM2) {#modelo-adm1-full-batstone-2002-bsm2-.unnumbered}

Un tercer modo de fidelidad (**Digester Model = ADM1Full**) activa el IWA Anaerobic Digestion Model No. 1 completo, tal como lo especifican Batstone et al. y como lo implementan Rosen & Jeppsson para el benchmark IWA BSM2. La ruta ADM1-Full integra 31 variables de estado dinámicas: 12 especies solubles (monosacáridos, aminoácidos, LCFA, valerato, butirato, propionato, acetato, H $_{2}$ disuelto, CH $_{4}$ disuelto, C inorgánico, N inorgánico, inertes solubles), 12 particulados (compuestos complejos, carbohidratos, proteínas, lípidos, siete poblaciones de biomasa, inertes particulados), 2 sustitutos de iones (S $_{cat}$ , S $_{an}$ ), 4 especies en fase gas (H $_{2}$ , CH $_{4}$ , CO $_{2}$ , H $_{2}$ S) y el sulfuro inorgánico disuelto. Las dos últimas son la extensión de azufre, que se reduce exactamente al ADM1 estándar cuando no se declara azufre; el vector de estado lleva cinco más (el sulfato disuelto y cuatro poblaciones reductoras de sulfato) que solo ADM1-S modifica. La integración abarca 19 procesos bioquímicos, envolventes de pH de Hill en los tres grupos acidogénico/acetoclástico/hidrogenotrófico, inhibición por NH $_{3}$ libre y por H $_{2}$ , y transferencia gas-líquido con constantes de Henry por especie. El carbono y el nitrógeno inorgánicos se cierran en los 19 procesos a partir del contenido de carbono y nitrógeno de cada componente, de modo que el CO $_{2}$ del biogás es el carbono que realmente liberan las reacciones y el amoníaco aumenta a medida que la lisis celular lo devuelve. En cada etapa de la ODE, un pH algebraico de balance de cargas se resuelve con Newton-Raphson (con bisección como respaldo), y las constantes ácido-base y de Henry se corrigen desde su referencia a 25 °C hasta la temperatura del reactor con van’t Hoff, de modo que, si se cambia la temperatura de operación, toda la química cambia con ella.

Ese pH de balance de cargas es sobre el que actúa la entrada Feed Alkalinity (eq/L). Representa los cationes minerales fuertes que transporta el líquido de alimentación (potasio, sodio, calcio, magnesio) más allá del amoníaco y del bicarbonato, no la alcalinidad total que informa una titulación. La alcalinidad titulada de un purín ya incluye el bicarbonato y el amoníaco, y el modelo genera ambos por sí mismo a partir del carbono y del nitrógeno del sustrato, así que, si se ingresa la cifra titulada, se cuentan dos veces y el pH sube demasiado (un sobrenadante de estiércol de 457 meq/L, ingresado tal cual, lleva el digestor a pH 12). Defina Feed Alkalinity por calibración: auméntela hasta que el pH que informa el digestor coincida con el pH medido en el sustrato o en el digestato, que en un digestor sano está cerca de 7. Para un sustrato rico en amoníaco como el purín de cerdo, el valor calibrado es una pequeña fracción de la alcalinidad titulada, porque la mayor parte de esa alcalinidad titulada es el amoníaco que el modelo ya contabiliza.

El sistema avanza con un integrador adaptativo RK45 embebido de Cash-Karp. El H $_{2}$ disuelto no se integra, sino que se resuelve a partir de su propio balance de masa en cada etapa (la forma DAE de Rosen & Jeppsson): está cerca de $2.5\times10^{-7}$ kg DQO/m³ frente a una constante de semisaturación de $7\times10^{-6}$ , lo que le da una constante de tiempo de una fracción de segundo en un modelo cuyo tiempo de retención es de semanas, y un método explícito tiene que resolver el modo más rápido que se le da. Si se integra directamente, el paso queda fijado en aproximadamente $2\times10^{-6}$ d y la ejecución nunca termina.

El resultado de la trayectoria indica si la ejecución convergió, el tiempo que realmente alcanzó, el número de pasos y, si se detuvo antes, el motivo. Si una ejecución no alcanza su horizonte, se genera un error en lugar de informar un transitorio a medio terminar como respuesta. El muestreo está desacoplado del paso adaptativo: los pasos aceptados se interpolan en una malla de muestras fija (por defecto 500 puntos, con un máximo de 2000) para los informes y los gráficos.

Validación: el modelo reproduce el estado estacionario en lazo abierto publicado para BSM2 (Rosen & Jeppsson 2006; 3400 m³ de líquido, 178.47 m³/d, 35 °C) con una diferencia de 0.25 % como máximo en todo el vector de estado: los ácidos grasos volátiles, las poblaciones de biomasa, el carbono y el nitrógeno inorgánicos, las concentraciones en fase gas, el pH y el amoníaco libre. También vuelve a converger a este estado estacionario desde un inicio perturbado. Una prueba de regresión automatizada alimenta el integrador con el afluente exacto del benchmark y compara el efluente completo con la tabla de estado estacionario publicada en cada compilación, de modo que la concordancia queda protegida frente a cambios futuros.

###### Qué debe suministrar la corriente de alimentación {#qué-debe-suministrar-la-corriente-de-alimentación-.unnumbered}

- Una sola corriente de materia (MaterialStream) conectada en Input 0, con T, P y flujo másico completamente especificados.

- Un flujo volumétrico de líquido distinto de cero (se toma de la fase líquida, con el flujo volumétrico global como respaldo). Este valor pasa a ser Q $_{in}$ para el balance de masa del CSTR.

- El compuesto Organic Substrate debe estar presente en la corriente con un flujo másico positivo y una DQO teórica calculable (es decir, con los átomos C/H/O/N definidos en sus ConstantProperties; también se lee S cuando está presente, y contribuye a la DQO). La DQO de la alimentación se obtiene como m $_{sub}\times\text{TheoreticalCOD}$ .

- Los compuestos de metano y CO $_{2}$ deben estar asignados (se usan para escribir la salida de biogás). Las asignaciones de agua y NH $_{3}$ son opcionales, pero se recomiendan para obtener una composición realista del efluente líquido; el compuesto de biomasa (lodo) es opcional y, cuando se define, recibe el flujo másico total de biomasa (ΣX $_{*}$ ) en la salida de líquido.

- Se deben conectar dos corrientes de materia (MaterialStreams) de producto a las salidas del digestor: Output 0 = efluente líquido (digestato), Output 1 = biogás. Opcionalmente, se puede conectar una Corriente de energía (*Energy Stream*) para recibir la carga térmica.

La opción de operación **UseInfluentFromFeedStream** (en el cuadro de diálogo Parámetros de ADM1 (*ADM1 Parameters*), pestaña Operating) selecciona cómo se construye el vector de afluente S $_{in}$ : cuando es **true**, toda la DQO de la alimentación se dirige a la posición de carbohidratos hidrolizables X $_{ch}$ (valor por defecto pragmático para cualquier sustrato orgánico), mientras que el C/N inorgánico, los cationes, los aniones y los inertes provienen de los valores por defecto del JSON. Cuando es **false**, el afluente detallado completo (Sin\_ $\ast$ , Xin\_ $\ast$ ) y el caudal Q $_{in}$ se toman del conjunto de parámetros y no de la corriente. Este es el modo que se usa en las ejecuciones al estilo BSM2, en las que el afluente es el del benchmark y no el del diagrama de flujo. En ambos casos, la temperatura de operación que gobierna la cinética y la química ácido-base proviene del Modo térmico del reactor: la temperatura de la alimentación en la operación Isotérmica o Adiabática, o la temperatura fija del reactor cuando el Modo térmico define una.

Tenga en cuenta que en este modo no hay una posición para el sulfato del afluente: el conjunto de parámetros contiene Sin_IS, que es sulfuro ya reducido, y el débito de DQO no se le aplica porque usted declara directamente el estado del afluente. Para modelar la reducción de sulfato y el metano que cuesta, use el modo de corriente de alimentación y la entrada Influent Sulfate Sulfur.

###### Cuadros de diálogo y resultados de ADM1-Full {#cuadros-de-diálogo-y-resultados-de-adm1-full-.unnumbered}

Cuando se selecciona **Digester Model = ADM1Full**, aparecen tres botones en la parte inferior de la pestaña Parámetros del formulario de edición:

- **Parámetros de ADM1…**: abre un cuadro de diálogo modal con siete pestañas (Estequiometría, Cinética, Inhibition & pH, Physicochemical, Initial Conditions, Operating, Numerics) que exponen cada uno de los ~100 parámetros. Tenga en cuenta que las constantes de Physicochemical se dan a 25 °C y el modelo las corrige a la temperatura de operación, así que editarlas significa editar la química a 25 °C. Acciones del pie: Restablecer al benchmark (*Reset to Benchmark*), Cargar JSON (*Load JSON*), Guardar JSON (*Save JSON*), OK, Cancelar. Los conjuntos de parámetros se guardan y se recuperan mediante una cadena JSON que se almacena en la operación unitaria y, por lo tanto, viajan con el archivo del diagrama de flujo.

- **ADM1 Results & Charts…**: abre un cuadro de diálogo modal con gráficos de series temporales de OxyPlot en pestañas para Biogas (Q $_{gas}$ , x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ ), VFAs & Acids, pH & Inorganic, Biomass, Substrates, Dissolved gases, además de una pestaña Personalizado (para elegir y graficar cualquier serie), una pestaña Tabla de datos (*Data Table*) con la trayectoria completa como cuadrícula, y una barra de herramientas con Exportar CSV (*Export CSV*), Exportar PNG (*Export PNG*) del gráfico actual y Copiar CSV (*Copy CSV*) al portapapeles.

- **Exportar series temporales…** (*Export Time Series…*): acceso directo que escribe la trayectoria completa de 29 estados (más el pH derivado y la composición del biogás) en un archivo CSV.

Los botones de resultados y de exportación están deshabilitados hasta que un cálculo exitoso haya generado una trayectoria.

- **Regresión de ADM1…** (*ADM1 Regression…*): abre un cuadro de diálogo modal de ajuste de parámetros. El usuario carga (o pega) un conjunto de datos CSV de observaciones medidas de series temporales, con cualquier combinación de pH, flujo de biogás Q_gas, fracciones de CH4/CO2/H2, estados individuales de ADM1 (p. ej., S_ac, S_pro, X_ac) o el Total_VFA derivado, y luego selecciona los parámetros de ADM1 que se ajustarán por su ruta de reflexión con puntos (p. ej.,`Kinetics.k_m_ac`,`Kinetics.K_S_ac`,`Inhibition.K_I_nh3`,`GasTransfer.k_La`) con límites inferior/superior y una casilla opcional de escala logarítmica. Un simplex de Nelder-Mead (DotNumerics) minimiza la suma ponderada, normalizada por rango, de los cuadrados de los residuos entre la trayectoria simulada (interpolada linealmente en los tiempos de medición) y las observaciones. La optimización se ejecuta en un proceso en segundo plano con un gráfico en vivo de la convergencia de la SSR en escala logarítmica y un registro por iteración. Cuando termina, la pestaña Resultados muestra una tabla Inicial / Ajustado / Ratio y permite al usuario superponer los puntos medidos sobre la curva simulada ajustada para cualquier observable. Aplicar (*Apply*) escribe los valores ajustados de vuelta en los`ADM1Params` del digestor (y en su instantánea JSON); Exportar informe (*Export Report*) escribe un CSV de varias secciones con el conjunto de datos, la tabla de parámetros, el RMSE por serie, el historial completo de iteraciones y la trayectoria ajustada.

###### Conjuntos de parámetros de ejemplo {#conjuntos-de-parámetros-de-ejemplo-.unnumbered}

Junto con el motor se instalan tres archivos JSON listos para cargar, en` Reactors\ADM1\Samples`, y se pueden cargar desde el cuadro de diálogo **Parámetros de ADM1…** mediante **Cargar JSON**:

- `ADM1_BSM2_Mesophilic.json`: el benchmark BSM2 de Rosen & Jeppsson a 35 °C (V $_{liq}$ = 3400 m $^{3}$ , V $_{gas}$ = 300 m $^{3}$ , Q $_{in}$ = 178.47 m $^{3}$ /d). Estado estacionario esperado: pH ≈ 7.47, Q $_{gas}$ ≈ 2955 Nm $^{3}$ /d, x $_{CH_{4}}$ ≈ 0.650.

- `ADM1_Thermophilic_55C.json`: la misma geometría del reactor, con operación termofílica a 55 °C. K $_{w}$ , pK $_{a}$ (CO $_{2}$ /NH $_{3}$ ), constantes de Henry y P $_{gas,H_{2}O}$ corregidos por temperatura; velocidades cinéticas ~1.75× las mesofílicas; K $_{I,NH_{3}}$ más bajo para mostrar los efectos de la inhibición por amoníaco sobre las acetoclásticas.

- `ADM1_SwineManure_Mesophilic.json`: digestor mesofílico de alta carga a escala de granja (V $_{liq}$ = 1000 m $^{3}$ , V $_{gas}$ = 100 m $^{3}$ , Q $_{in}$ = 50 m $^{3}$ /d, HRT ≈ 20 d) con un afluente rico en proteínas y en N para poner a prueba la inhibición por NH $_{3}$ de la población degradadora de acetato.

###### Resultados de ADM1-Full {#resultados-de-adm1-full-.unnumbered}

- Vector final de 29 estados (última fila de la trayectoria) más el pH derivado, la división entre NH $_{3}$ libre / NH $_{4}^{+}$ , las especies de AGV disociadas, HCO $_{3}^{-}$ y la composición del biogás (x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ , Q $_{gas}$ en Nm $^{3}$ /d).

- Series temporales completas disponibles en el cuadro de diálogo Results & Charts y como exportación CSV (~500 filas por defecto, configurable mediante el parámetro Operating.SimulationTime_d y el sampleInterval interno). El balance de DQO (DQO de la alimentación, DQO del efluente líquido, DQO del biogás) y la contabilidad térmica reutilizan el mismo mecanismo que las rutas BlackBox y ADM1-Lite.

###### Modelo ADM1-S (reducción cinética de sulfato) {#modelo-adm1-s-reducción-cinética-de-sulfato-.unnumbered}

Un cuarto modo de fidelidad (**Digester Model = ADM1Sulfate**) ejecuta el ADM1 completo de la sección anterior con la reducción de sulfato agregada como un proceso cinético, en lugar de la hipótesis estequiométrica que usan los otros tres modelos. Úselo cuando la alimentación contiene sulfato y no solo azufre orgánico: vinaza de melaza de caña y vinazas de destilería, efluentes de fábricas de papel y de curtiembres, purgas de lavadores de gases, o cualquier corriente en la que el sulfato y la metanogénesis compitan por los mismos electrones.

###### Poblaciones y reacciones {#poblaciones-y-reacciones-.unnumbered}

Cuatro poblaciones reductoras de sulfato se suman a los siete grupos de ADM1, y cada una vive de uno de los donadores de electrones que usan los grupos estándar:



\[
\begin{aligned}4\,H_{2}+SO_{4}^{2-} & \longrightarrow HS^{-}+4\,H_{2}O\\
CH_{3}COO^{-}+SO_{4}^{2-} & \longrightarrow2\,HCO_{3}^{-}+HS^{-}\\
4\,CH_{3}CH_{2}COO^{-}+3\,SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+4\,HCO_{3}^{-}+3\,HS^{-}\\
2\,CH_{3}(CH_{2})_{2}COO^{-}+SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+HS^{-}
\end{aligned}
\]


Las reductoras de propionato y de butirato son oxidantes incompletas: se detienen en el acetato y transfieren los electrones restantes, y por eso el sulfato puede aumentar la concentración de acetato en lugar de reducirla. Toda la estequiometría consiste en repartir la DQO de cada donador entre el sulfuro en que se convierte y el acetato que deja, y ambos repartos son exactos. De los 112 kg DQO por kmol de propionato, 64 salen como acetato y 48 van al sulfato; de los 160 por kmol de butirato, 128 salen como acetato y 32 van al sulfato. El hidrógeno y el acetato se oxidan por completo, a los 64 kg DQO por kmol S que acepta un sulfato.

###### Velocidades e inhibición {#velocidades-e-inhibición-.unnumbered}

Cada consumo es un doble Monod, sobre el donador de electrones y sobre el sulfato, bajo las mismas envolventes de pH y de nitrógeno inorgánico que tienen los grupos de ADM1 y bajo la inhibición por H $_{2}$ S propia de las reductoras. El término del sulfato es el que devuelve el sustrato a las metanógenas cuando se agota el sulfato, de modo que un digestor que empieza rico en sulfato y termina limitado por sulfato atraviesa ese cambio por sí solo.

Lo que envenena a las células es el H $_{2}$ S libre, no el sulfuro total: solo el ácido no disociado atraviesa la membrana. Por eso, el modelo aplica la inhibición sobre la fracción no disociada que deja el balance de cargas después de la especiación, lo que hace que todo el efecto varíe con el pH. Se aplica a las acetogénicas, a ambos grupos de metanógenas y a las propias reductoras, estas últimas con una constante unas tres veces mayor. Los valores por defecto son 0.003 kmol/m $^{3}$ para los grupos de ADM1, unos 96 mg S/L y el centro de la banda de IC $_{50}$ informada para las metanógenas acetoclásticas, y 0.009 kmol/m $^{3}$ para las reductoras.

###### Qué cambia respecto de los otros tres modelos {#qué-cambia-respecto-de-los-otros-tres-modelos-.unnumbered}

BlackBox, ADM1-Lite y ADM1-Full descuentan los electrones del sulfato de la DQO de la alimentación antes de que comience la corrida y consideran que todo el sulfato alimentado se reduce; cuando el descuento no cabe, lo limitan y emiten una advertencia. ADM1-S alimenta el sulfato como sulfato y deja que los reductores extraigan por sí mismos sus electrones de la reserva de donadores. De ello se siguen tres consecuencias: la pérdida de metano es la que produce la competencia y no una suposición, el sulfato que los reductores no alcanzaron a reducir llega al efluente y se informa, y un digestor limitado por sulfato se convierte en un estado que el modelo realmente puede alcanzar.

El sulfato de la alimentación llega con sus contracationes, de modo que el afluente es eléctricamente neutro y el aumento de la alcalinidad proviene de la propia reducción, en la que un sulfato divalente se convierte en un bisulfuro monovalente. Si se cargara solo el anión, se estaría alimentando ácido sulfúrico.

Si la población de un reductor de sulfato comienza exactamente en cero, permanece en cero, porque su crecimiento es proporcional a su propia biomasa. Por eso, cuando los cuatro grupos se dejan en cero en las condiciones iniciales, el digestor siembra cada uno de ellos con 0.01 kg COD/m $^{3}$ , y nunca sobrescribe un inóculo deliberado. La siembra no decide la respuesta: en estado estacionario, la población establecida queda fijada por la carga de sulfato, el rendimiento y la suma de las tasas de dilución y de decaimiento.

###### Parámetros y resultados de ADM1-S {#parámetros-y-resultados-de-adm1-s-.unnumbered}

- **Parámetros**: la pestaña Sulfate Reduction del cuadro de diálogo Parámetros de ADM1 (*ADM1 Parameters*) contiene las tasas máximas de consumo y las constantes de semisaturación de los donadores de los cuatro grupos, sus constantes de semisaturación de sulfato, sus rendimientos y tasas de decaimiento, las dos constantes de inhibición por H $_{2}$ S y el sulfato del afluente. Los valores cinéticos predeterminados son los valores mesófilos de Fedorovich et al.

- **Resultados**: además de las salidas de H $_{2}$ S que comparte con los otros modelos, ADM1-S informa el sulfato residual (Residual Sulfate), en kg S/m $^{3}$ , la reducción de sulfato (Sulfate Reduction), que es la fracción del sulfato del afluente que realmente se respira, y la biomasa SRB (SRB Biomass), en kg COD/m $^{3}$ .

- **Sulfato en el efluente**: el sulfato no reducido sale a través del compuesto con el rol de portador de sulfato. Si no se selecciona ninguno, el digestor advierte que el azufre sale del diagrama de flujo sin contabilizarse, lo que solo puede ocurrir con ADM1-S, ya que los otros tres modelos suponen una reducción completa.

#### Centrífuga

###### Resumen {#resumen-17-.unnumbered}

La Centrífuga (*Centrifuge*) es un separador sólido/líquido que se usa típicamente como primera etapa aguas abajo de un biorreactor (cosecha de células) o para la deshidratación de lodos aguas abajo de un digestor anaerobio. Hay tres preajustes de tecnología disponibles: Disk-Stack (clarificación continua), Decanter (deshidratación con alto contenido de sólidos) y Tubular (alta G, pequeña escala).

###### Modelo {#modelo-.unnumbered}

Cada compuesto se divide entre una salida pesada (Heavy, concentrado) y una salida ligera (Light, clarificado) mediante una fracción **RecoveryToHeavy** por compuesto $r_{i}\in[0,1]$ : $\dot{m}_{i,heavy}=r_{i}\,\dot{m}_{i,feed}$ . Los valores predeterminados de recuperación se sugieren a partir del peso molecular: MW \> 10 kDa → 0.95 (macromoléculas/células hacia la fase pesada); 1–10 kDa → 0.60 (coloides); menores → valor predeterminado del usuario (0.05 por defecto, es decir, los solutos permanecen en la fase ligera). El usuario puede sustituir explícitamente cada recuperación por compuesto. El factor sigma (Σ, área de sedimentación equivalente) y la velocidad del tambor se informan, pero no se usan en la división en sí; sirven como datos de entrada para el dimensionamiento y el escalamiento.

###### Puertos {#puertos-5-.unnumbered}

- **Alimentación (entrada)**: caldo celular o suspensión.

- **Pesada / Concentrado (salida)**: células, sólidos, torta.

- **Ligera / Clarificado (salida)**: sobrenadante / líquido centrifugado.

###### Parámetros de entrada {#parámetros-de-entrada-17-.unnumbered}

- Tecnología (*Technology*), Velocidad del tambor (*Bowl Speed*, rpm), Factor Sigma Σ (*Sigma Factor*, m²), Recuperación predeterminada hacia la fase pesada (*Default Recovery to Heavy*), tabla de recuperación por compuesto.

###### Resultados {#resultados-11-.unnumbered}

- Flujos másicos de la alimentación, de la fase pesada y de la fase ligera; recuperación de sólidos (fracción de los compuestos con MW \> 10 kDa capturada en la fase pesada).

#### Lisis celular / Homogeneizador de alta presión {#lisis-celular-homogeneizador-de-alta-presión}

###### Resumen {#resumen-18-.unnumbered}

La unidad Lisis celular (*Cell Lysis*) modela la liberación de productos intracelulares (proteínas recombinantes, PHB, pigmentos, ADN) por la ruptura mecánica, química o enzimática de las células. Se usa el modelo de liberación de primer orden de Hetherington para calcular la liberación en función del número de pasos y de la presión de operación:



\[
R=1-\exp\!\bigl(-k\,N\,P^{\alpha}\bigr)
\]


donde $N$ es el número de pasos y $P$ la presión de operación. El usuario puede ajustar la constante de velocidad $k$ y el exponente de presión $\alpha$ (los valores predeterminados corresponden a la homogeneización comercial de levaduras/E. coli a 60–100 MPa).

###### Reparto entre las corrientes {#reparto-entre-las-corrientes-.unnumbered}

Cada compuesto se distribuye entre una salida de lisado (Lysate, sobrenadante libre de células) y una salida de detritos (Debris, células enteras o parcialmente rotas + paredes celulares). Los valores predeterminados se sugieren según el MW: las macromoléculas (MW \> 5 kDa) siguen la curva de liberación de Hetherington; los solutos pequeños difunden libremente y van por completo al lisado; el compuesto marcado como **Biomass** se envía en su totalidad a la corriente de detritos. El usuario puede sustituir explícitamente cada fracción.

###### Puertos {#puertos-6-.unnumbered}

- **Caldo celular (entrada)**: suspensión de células que proviene de la centrífuga o del biorreactor.

- **Lisado (salida)**: fracción libre de células con el contenido intracelular liberado.

- **Detritos (salida)**: células enteras o parciales más el material no liberado.

###### Parámetros de entrada {#parámetros-de-entrada-18-.unnumbered}

- Tecnología (HighPressureHomogenizer / BeadMill / Chemical / Enzymatic / Osmotic / Ultrasound), Número de pasos (*Number of Passes*), Presión de operación (*Operating Pressure*), k y α de Hetherington, Compuesto de biomasa (*Biomass Compound*), Fracción de liberación predeterminada (*Default Release Fraction*), tabla de liberación por compuesto.

- **Específicos del ultrasonido** (cuando Tecnología = Ultrasound): Densidad de potencia acústica P $_{a}$ (*Acoustic Power Density*, W/mL), Tiempo de sonicación t (*Sonication Time*, s), constante de velocidad k $_{u}$ , exponente de potencia β.

###### Modo de ultrasonido {#modo-de-ultrasonido-.unnumbered}

Cuando Tecnología se establece en **Ultrasonido** (*Ultrasound*), la curva de liberación cambia de la correlación presión–pasos de Hetherington a una ley cinética de cavitación acústica, que depende del tiempo de sonicación y de la densidad de potencia acústica:



\[
R_{u}=1-\exp\!\bigl(-k_{u}\,P_{a}^{\beta}\,t\bigr)
\]


donde $P_{a}$ es la densidad de potencia acústica (W/mL), t el tiempo total de sonicación (s), y k $_{u}$ y β son parámetros empíricos de ajuste (los valores predeterminados 0.008 y 1.2 corresponden a la sonicación con sonda a escala de laboratorio de células microbianas moderadamente resistentes). Todo el resto de la lógica (el reparto entre las corrientes, la liberación predeterminada según el MW, los valores sustituidos por compuesto y el envío de la biomasa) es idéntico a los modos mecánicos, por lo que se aplican las mismas salidas Lisado/Detritos y la misma tabla de liberación.

###### Resultados {#resultados-12-.unnumbered}

- Flujos másicos de la alimentación, del lisado y de los detritos; liberación intrínseca R (%), con la etiqueta *Hetherington R* en los modos mecánicos y *Ultrasound R* en la sonicación; liberación global de macromoléculas (%).

#### Ultrafiltración / diafiltración de flujo tangencial (UF/DF) {#ultrafiltración-diafiltración-de-flujo-tangencial-ufdf}

###### Resumen {#resumen-19-.unnumbered}

La unidad UF/DF de flujo tangencial (*Crossflow UF/DF*) concentra una corriente líquida o intercambia su tampón mediante una membrana descrita por coeficientes de tamizado por compuesto $\sigma_{i}\in[0,1]$ (0 = totalmente retenido, 1 = libremente permeable). Se admiten dos modos de operación.

- **Concentración**: el volumen del retenido se reduce según un factor de concentración volumétrica VCF (volumen de alimentación / volumen de retenido) que fija el usuario. Para cada compuesto, $\dot{m}_{ret,i}/\dot{m}_{feed,i}=VCF^{-\sigma_{i}}$ .

- **Diafiltración a volumen constante**: se intercambian N diavolúmenes de tampón a volumen de retenido constante. $\dot{m}_{ret,i}/\dot{m}_{in,i}=\exp\!\bigl(-N\cdot(1-\sigma_{i})\bigr)$ .

###### Valores predeterminados de los coeficientes de tamizado {#valores-predeterminados-de-los-coeficientes-de-tamizado-.unnumbered}

Los valores sugeridos de σ dependen del peso molecular: MW \< 200 Da → σ = 1 (libremente permeable); 200–1000 Da → σ = 0.5 (MW intermedio); \> 1000 Da → σ = 0 (retenido). Cada valor se puede sustituir por compuesto.

###### Puertos {#puertos-7-.unnumbered}

- **Alimentación (entrada)**.

- **Tampón de diafiltración (entrada, opcional)**: solo tiene sentido en el modo DF; su composición se agrega a la reserva del retenido antes de aplicar la ley de tamizado.

- **Retenido (salida)**: producto concentrado.

- **Permeado (salida)**: líquido que atraviesa la membrana + solutos eliminados.

###### Parámetros de entrada {#parámetros-de-entrada-19-.unnumbered}

- Modo de operación (*Operating Mode*), VCF, diavolúmenes, σ predeterminado, flujo de permeado (kg/m²/s), Presión transmembrana (*Transmembrane Pressure*); tabla de σ por compuesto.

###### Resultados {#resultados-13-.unnumbered}

- Flujos másicos de alimentación, tampón, retenido y permeado; VCF efectivo; área de membrana requerida (calculada a partir del flujo de permeado).

###### Modos dinámicos de concentración y de diafiltración {#modos-dinámicos-de-concentración-y-de-diafiltración-.unnumbered}

Dos modos de operación adicionales, **ConcentrationDynamic** y **DiafiltrationDynamic**, integran el balance de masa por lotes en el dominio del tiempo con una disminución del flujo de permeado por filtración con formación de torta de Hermia, J(t) = J $_{0}$ / (1 + t/τ), donde el único parámetro de ensuciamiento,` FoulingHalfLife_s`, fija τ (déjelo en 0 para desactivar el ensuciamiento y obtener una integración con flujo constante). Un valor de` MembraneArea_m2` que fija el usuario cierra el balance dV/dt = −J·A/ρ; la masa de cada compuesto en el retenido sigue dm $_{i}$ /dt = −σ $_{i}$ ·J·A·c $_{i}$ , con lo que se recupera el límite analítico clásico VCF $^{1-\sigma_{i}}$ cuando t → ∞. En la diafiltración dinámica, V $_{ret}$ se mantiene constante mientras el tampón fresco reemplaza al permeado, hasta alcanzar el valor objetivo de` Diavolumes`. Cuando cualquiera de los dos modos dinámicos está activo, la pestaña Parámetros muestra los botones **Resultados & gráficos…** (*Results & Charts…*) y **Exportar series temporales…** (*Export Time Series…*), que abren un cuadro de diálogo de OxyPlot con pestañas para Flux & Volume, VCF & Diavolumes y las concentraciones por compuesto, una pestaña Personalizado (*Custom*) para elegir y graficar variables y una cuadrícula Tabla de datos (*Data Table*), además de la exportación a CSV / PNG. Los modos heredados **Concentration** y **DiafiltrationConstantVolume** se conservan sin cambios y producen las mismas corrientes de salida que en las versiones anteriores.

#### Cromatografía

###### Resumen {#resumen-20-.unnumbered}

La unidad Cromatografía (*Chromatography*) modela una columna de lecho empacado con adsorción de tipo Langmuir. Hay dos modos de operación y cinco preajustes de química disponibles.

- **Unión-elución** (*Bind-Elute*): las moléculas objetivo se unen a la resina durante la carga y se recuperan en el producto durante la elución.

- **Flujo directo** (*Flow-Through*): los contaminantes se unen; el producto atraviesa la columna sin ser retenido.

- **Preajustes de química**: IonExchange, Affinity, HIC (interacción hidrofóbica), SizeExclusion, MixedMode.

###### Modelo {#modelo-1-.unnumbered}

A cada compuesto se le asigna una fracción **RecoveryToProduct**. Los valores predeterminados basados en el MW se invierten según el modo de operación: en Unión-elución, las macromoléculas se unen y se eluyen hacia el producto; en Flujo directo, las macromoléculas se unen y permanecen en la columna mientras el producto la atraviesa. La **Capacidad dinámica de unión** (*Dynamic Binding Capacity*, g/L de resina), combinada con el volumen de la columna, da la masa total que se puede unir por ciclo. Se informa la relación de carga = masa de macromoléculas en la alimentación ÷ (DBC × CV), y la unidad indica **Saturated = YES** cuando esta relación supera 1.0, para advertir al usuario que se excedió la capacidad de la columna y que los cálculos de rendimiento serán optimistas.

###### Puertos {#puertos-8-.unnumbered}

- **Alimentación (entrada)**: corriente de carga.

- **Producto (salida)**: eluido (BindElute) o fracción no retenida (FlowThrough).

- **Residuo (salida)**: fracciones de flujo directo, de desorción y de regeneración, agrupadas.

###### Parámetros de entrada {#parámetros-de-entrada-20-.unnumbered}

- Modo de operación (*Operating Mode*), Química (*Chemistry*), Volumen de la columna (*Column Volume*), Capacidad dinámica de unión, Recuperación predeterminada hacia el producto (*Default Recovery to Product*), tabla de recuperación por compuesto.

###### Resultados {#resultados-14-.unnumbered}

- Flujos másicos de alimentación, producto y residuo; recuperación del objetivo (%), relación de carga, indicador de saturación.

###### Curva de ruptura de Thomas (modo dinámico) {#curva-de-ruptura-de-thomas-modo-dinámico-.unnumbered}

Un tercer modo de operación, **BindElute_Dynamic**, reemplaza la verificación de la relación de carga en equilibrio por una curva de ruptura analítica de Thomas para la etapa de carga:


\[
\frac{C}{C_{0}}=\frac{1}{1+\exp\left(\frac{k_{Th}}{Q}\left(q_{max}\,m_{resin}-C_{0}\,Q\,t\right)\right)}
\]


donde k $_{Th}$ es la constante de velocidad de Thomas (`ThomasRateConstant_Lgs`, L/(g·s)), q $_{max}$ reutiliza la entrada` DynamicBindingCapacity_gL`, m $_{resin}$ = V $_{col}$ ·ρ $_{resin}$ (con` ResinDensity_gL`), y Q y C $_{0}$ se derivan de la alimentación del compuesto objetivo (MW \> 5 kDa). Si` LoadingTime_s` = 0, se selecciona automáticamente una duración que alcanza ≈ 99 % de saturación. La rutina genera 500 muestras de t, de los volúmenes de lecho Q·t/V $_{col}$ , de C/C $_{0}$ , de q $_{loaded}$ (t) acumulado y de la fracción de ruptura. La pestaña Parámetros muestra los botones **Resultados & gráficos…** (*Results & Charts…*) y **Exportar series temporales…** (*Export Time Series…*), que abren un cuadro de diálogo de OxyPlot con una pestaña Breakthrough Curve (C/C $_{0}$ frente a los volúmenes de lecho), una pestaña Cumulative Load, las pestañas Personalizado (*Custom*) y Tabla de datos (*Data Table*), y la exportación a CSV / PNG. Los modos heredados **BindElute** y **FlowThrough** no cambian.

#### Cristalizador

###### Resumen {#resumen-21-.unnumbered}

El Cristalizador (*Crystallizer*) divide una corriente líquida entre una salida de cristales (Crystals) y una salida de licor madre (Mother Liquor), según la solubilidad de un soluto seleccionado en un solvente seleccionado. Hay tres modos de operación disponibles.

- **Cristalización por enfriamiento**: el usuario especifica la temperatura de salida (típicamente muy por debajo de la T de la alimentación).

- **Cristalización por evaporación**: se elimina una Fracción evaporada (*Evaporation Fraction*) del solvente, que fija el usuario, antes de aplicar la verificación de solubilidad.

- **Cristalización con antisolvente**: una segunda entrada (Antisolvente) se mezcla con la alimentación; la solubilidad efectiva se reduce según el factor de reducción de solubilidad (Solubility Reduction) que fija el usuario.

###### Solubilidad y rendimiento {#solubilidad-y-rendimiento-.unnumbered}

La solubilidad del soluto en el solvente a la temperatura $T$ (en K) sigue la forma modificada de Van’t Hoff/Apelblat



\[
C_{sat}(T)=A+B\,(T-298)+C\,(T-298)^{2}\quad[\mathrm{g\,solute/g\,solvent}]
\]


La masa cristalizada es $\max(0,\,\dot{m}_{solute,in}-C_{sat}\cdot\dot{m}_{solvent,eff})$ , donde $\dot{m}_{solvent,eff}$ refleja la evaporación, si corresponde. El tamaño medio de cristal se informa como dato de entrada para el dimensionamiento de los equipos aguas abajo, pero no se usa en el cálculo del rendimiento.

###### Solubilidad a partir del paquete de propiedades {#solubilidad-a-partir-del-paquete-de-propiedades-.unnumbered}

Cuando Solubility Source se establece en Paquete de propiedades (*Property Package*), no se usa la correlación anterior. La saturación proviene del equilibrio sólido-líquido del paquete de propiedades en el licor tal como está, con todos los compuestos de la alimentación y del antisolvente:



\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


donde $x_{1}$ y $\gamma_{1}$ son la fracción molar y el coeficiente de actividad del soluto en el licor saturado, $T_{f}$ su punto de fusión, $\Delta H_{fus}$ su entalpía de fusión y $\Delta C_{p}$ la diferencia entre las capacidades caloríficas del líquido y del sólido en el punto de fusión. El soluto necesita un punto de fusión y una entalpía de fusión.

En esta opción, los tres modos operan a la Temperatura de operación (*Operating Temperature*), el factor Antisolvent Solubility Reduction no se lee, y el Compuesto solvente (*Solvent Compound*) solo se necesita en el modo de evaporación. Solo cristaliza el soluto seleccionado; se muestra una advertencia cuando otro compuesto supera su propia solubilidad en el licor madre. La salida de cristales se escribe como una fase sólida, por lo que la Carga térmica (*Heat Duty*) incluye el calor de cristalización. La herramienta Solubilidad y cribado de solventes (*Solubility and Solvent Screening*) usa el mismo cálculo.

Cuando el soluto tiene una lista de formas sólidas (polimorfos), ingresada en el grupo de sólidos del editor de compuestos, el campo Forma cristalina (*Crystal Form*) selecciona la forma que cristaliza, que puede ser una forma metaestable. Si se deja vacío, se usan los datos de fusión del compuesto. Los resultados indican la forma que es estable a la temperatura de operación. La Carga térmica usa los datos de fusión del compuesto en ambos casos.

###### Puertos {#puertos-9-.unnumbered}

- **Alimentación (entrada)**: solución sobresaturada o saturable.

- **Antisolvente (entrada, opcional)**: solo se usa en el modo con antisolvente.

- **Cristales (salida)**: producto sólido cristalino.

- **Licor madre (salida)**: remanente saturado que contiene el soluto residual, el solvente y las impurezas.

###### Parámetros de entrada {#parámetros-de-entrada-21-.unnumbered}

- Modo, Solubility Source (Correlación o Paquete de propiedades), Forma cristalina, Compuesto soluto (*Solute Compound*), Compuesto solvente, Temperatura de operación, constantes de Apelblat A/B/C, Fracción evaporada, Antisolvent Solubility Reduction, Tamaño medio de cristal (*Mean Crystal Size*).

###### Resultados {#resultados-15-.unnumbered}

- C $_{sat}$ a la T de operación, soluto en la alimentación, masa cristalizada, masa de licor madre, rendimiento de cristalización (%), relación de sobresaturación de la alimentación, cristales en la suspensión (% en peso), Carga térmica y, cuando el paquete de propiedades es la fuente de solubilidad, la fracción molar y el coeficiente de actividad del soluto en la saturación y la temperatura de saturación del licor.

#### Mejorador de biogás

###### Resumen {#resumen-22-.unnumbered}

El Mejorador de biogás (*Biogas Upgrader*) procesa una corriente de biogás crudo (típicamente 50–65 % CH $_{4}$ , 35–50 % CO $_{2}$ , trazas de H $_{2}$ S y agua) para obtener gas natural renovable (RNG) con especificación de gasoducto. Se pueden seleccionar cuatro tecnologías de mejoramiento, y cada una de ellas precarga eficiencias de remoción típicas y pérdidas de CH $_{4}$ por deslizamiento: WaterScrubbing, absorción con aminas (Amine), adsorción por oscilación de presión (PSA) y MembraneSeparation.

###### Modelo {#modelo-2-.unnumbered}

Un modelo algebraico de dos etapas divide cada compuesto entre una salida de gas mejorado (RNG) y una salida de gas de cola:

- **Pulido de H $_{2}$ S**: lecho de ZnO o lavado cáustico; remoción predeterminada de 99 %.

- **Remoción masiva de CO $_{2}$** : eficiencia específica de cada tecnología; la pérdida de CH $_{4}$ asociada se envía al gas de cola.

- **Pulido de H $_{2}$ O**: etapa de secado opcional; remoción predeterminada de 98 %.

- Los inertes (N $_{2}$ , O $_{2}$ ) pasan por defecto a la corriente de gas mejorado.

###### Puertos {#puertos-10-.unnumbered}

- **Biogás (entrada)**: biogás crudo, típicamente proveniente del Digestor anaerobio (*Anaerobic Digester*).

- **Gas mejorado / RNG (salida)**: metano con especificación de gasoducto (típicamente \> 95 % CH $_{4}$ ).

- **Gas de cola (salida)**: CO $_{2}$ , H $_{2}$ S, agua y el CH $_{4}$ perdido.

###### Parámetros de entrada {#parámetros-de-entrada-22-.unnumbered}

- Tecnología, remoción de H $_{2}$ S, remoción de CO $_{2}$ , pérdida de CH $_{4}$ , remoción de H $_{2}$ O, pureza objetivo de CH $_{4}$ (solo informativa), roles de los compuestos para CH $_{4}$ , CO $_{2}$ , H $_{2}$ S, H $_{2}$ O, N $_{2}$ .

###### Resultados {#resultados-16-.unnumbered}

- Flujos másicos de alimentación, gas mejorado y gas de cola; fracción másica de CH $_{4}$ en el gas mejorado; recuperación de CH $_{4}$ (%).

###### Notas prácticas {#notas-prácticas-3-.unnumbered}

- La absorción con aminas ofrece la mayor remoción de CO $_{2}$ (\> 99 %) con un deslizamiento mínimo de CH $_{4}$ (\< 0.2 %), pero tiene el mayor costo de regeneración térmica. Los sistemas de PSA y de membranas son más simples y más baratos de operar, pero dejan pasar 2–3 % de CH $_{4}$ al gas de cola; este gas suele quemarse o recircularse a un oxidador aguas abajo.

#### Fermentador alcohólico {#sec:alcoholic_fermenter}

##### Descripción general {#descripción-general-12}

El **Fermentador alcohólico** (*Alcoholic Fermenter*) modela la fermentación del mosto de caña en una destilería brasileña por rendimientos, de la misma forma en que la propia planta la contabiliza. Invierte la sacarosa, consume una fracción fijada de los azúcares reductores totales (ART, *açúcares redutores totais*) y envía el azúcar consumido a etanol, glicerol, levadura, ácido acético y alcoholes superiores en proporciones fijadas, mientras que el resto del azúcar consumido se convierte en ácido láctico, que representa la contaminación bacteriana. El vino y el gas salen a la temperatura de fermentación, y el calor que las cubas deben perder para mantenerse a esa temperatura va a una corriente de energía.

El bloque forma parte de la edición Patreon, para los miembros Premium+, y la paleta de objetos lo lista en **Azúcar y etanol** (*Sugar and Ethanol*).

##### Puertos







| **Puerto** | **Tipo** | **Descripción** |
|:---|:---|:---|
| Must | Entrada de materia | El mosto de caña (jugo, melaza o una mezcla) |
| Nutrients or Yeast | Entrada de materia | Opcional: amoníaco, nutrientes o la levadura tratada que regresa |
| Wine | Salida de materia | El líquido fermentado |
| Gas (CO2) | Salida de materia | El dióxido de carbono con el etanol y el agua que arrastra |
| Calor retirado (*Heat Removed*) | Salida de energía | Opcional: la carga térmica de enfriamiento de las cubas |



##### Compuestos

El bloque identifica cada compuesto por su número CAS, y por su nombre cuando el número CAS no coincide: agua, sacarosa, glucosa, fructosa, etanol, dióxido de carbono, amoníaco, glicerol, ácido acético y ácido láctico. Un compuesto cuyo nombre contiene “yeast” (o cuyo número CAS empieza por BIO-YEAST) es la levadura, y los alcoholes superiores son un único compuesto que representa el aceite de fusel. Si usted deja el **Compuesto de alcohol superior** (*Higher Alcohol Compound*) en automático, el bloque toma el primero que encuentra entre alcohol isoamílico, 2-metil-1-butanol, isobutanol y 1-propanol.

La simulación debe contener agua, etanol, dióxido de carbono y glucosa o fructosa. Cada producto con una proporción mayor que cero también debe estar en la simulación, de modo que, si usted no desea un producto, fije su proporción en cero. El nitrógeno de la levadura (y de cualquier producto con nitrógeno) proviene del amoníaco. Si la simulación no contiene amoníaco y contiene los no azúcares orgánicos de la caña del paquete de azúcar, el bloque toma el nitrógeno de la levadura de los no azúcares, en masa.

##### Modelo

###### Inversión:

la fracción fijada de la sacarosa toma agua y se convierte en glucosa y fructosa:


\[
\mathrm{C_{12}H_{22}O_{11} + H_2O \rightarrow C_6H_{12}O_6\ (glucose) + C_6H_{12}O_6\ (fructose)}
\]


###### Consumo:

el bloque consume la fracción fijada de la glucosa y la fructosa, en proporción a sus caudales. El ART alimentado es la hexosa de la alimentación después de la inversión, en base hexosa (C$_6$H$_{12}$O$_6$).

###### Destino del azúcar consumido:

cada producto $p$ recibe su proporción $s_p$ de la hexosa consumida, y el ácido láctico toma lo que dejan las demás proporciones:


\[
s_{\mathrm{lactic}} = 1 - s_{\mathrm{ethanol}} - s_{\mathrm{glycerol}} - s_{\mathrm{yeast}} - s_{\mathrm{acetic}} - s_{\mathrm{higher\ alcohols}}
\]


Cada vía convierte la hexosa en su producto solo con dióxido de carbono y agua (y amoníaco para el nitrógeno), sin oxígeno, como ocurre en una fermentación anaeróbica. Los moles de producto por mol de hexosa conservan los electrones del azúcar:


\[
\gamma_p = 4C + H - 2O - 3N, \qquad
\nu_p = \frac{24}{\gamma_p}, \qquad
\nu_{\mathrm{CO_2}} = 6 - \nu_p C, \qquad
\nu_{\mathrm{H_2O}} = \frac{12 + 3\nu_p N - \nu_p H}{2}
\]


donde $C$, $H$, $O$ y $N$ son los átomos del producto y 24 es el grado de reducción de la hexosa. El etanol da la ecuación de Gay-Lussac, C$_6$H$_{12}$O$_6$ $\rightarrow$ 2 C$_2$H$_5$OH + 2 CO$_2$; el glicerol da 7 C$_6$H$_{12}$O$_6$ + 6 H$_2$O $\rightarrow$ 12 C$_3$H$_8$O$_3$ + 6 CO$_2$; el ácido acético toma 3 moles y el ácido láctico 2 moles por mol de hexosa, sin dióxido de carbono. La levadura sigue su fórmula de la base de datos de compuestos, con su nitrógeno proveniente del amoníaco o de los no azúcares.

###### Vino y gas:

el bloque realiza un flash de los productos a la temperatura de fermentación y a la presión de entrada menos la caída de presión. El vapor va a la salida de gas, de modo que el gas lleva el etanol y el agua que arrastra el dióxido de carbono, y el líquido va al vino.

###### Calor retirado:

el calor que sale de las cubas es la entalpía de la alimentación menos la entalpía del vino y del gas, menos el calor de reacción a 25 $^\circ$C:


\[
Q_{\mathrm{removed}} = H_{\mathrm{in}} - H_{\mathrm{wine}} - H_{\mathrm{gas}} - \sum_i (n_i^{\mathrm{out}} - n_i^{\mathrm{in}})\,\Delta H_{f,i}
\]


Las entalpías de formación de los azúcares en agua y de los productos líquidos provienen de las tablas NBS de propiedades termodinámicas químicas (Wagman et al., 1982), porque los valores de gas ideal de las bases de datos de compuestos provienen de estimaciones que no reproducen el calor de fermentación de los azúcares. El bloque lleva cada valor al estado de referencia del paquete de propiedades, de modo que el resultado concuerda con las entalpías de las corrientes.

###### Tamaño de las cubas:

después de cada cálculo, el bloque estima las cubas para las herramientas CAD y la estimación de costos: el vino permanece 8 horas en cubas llenas al 85 %, de hasta 1500 m$^3$ cada una y con una altura de 1.2 diámetros.

##### Entradas







| **Entrada** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Fermentation Temperature | 34 $^\circ$C | Temperatura del vino y del gas |
| Caída de presión (*Pressure Drop*) | 0 | A partir de la presión de entrada más baja |
| Sucrose Inversion | 100 % | Fracción de la sacarosa invertida |
| Consumption of the Total Reducing Sugars (ART) | 99.5 % | Fracción de la hexosa consumida |
| Ethanol (Fermentation Efficiency) | 90 % del ART | Proporción del ART consumido que va a etanol |
| Glycerol | 4 % del ART |  |
| Yeast Growth | 1.5 % del ART |  |
| Ácido acético (*Acetic Acid*) | 0.4 % del ART |  |
| Higher Alcohols | 0.3 % del ART |  |
| Compuesto de alcohol superior (*Higher Alcohol Compound*) | automático | El compuesto que representa el aceite de fusel |



Con los valores predeterminados, el 3.8 % del ART consumido se convierte en ácido láctico.

##### Resultados

**Ver resultados** (*View Results*) muestra el ART alimentado, el consumido y el que queda en el vino; la proporción que se convirtió en ácido láctico; el etanol producido, el etanol teórico del ART alimentado (0.511 kg por kg de ART) y el rendimiento de la fermentación, que es la relación entre ambos; el contenido de etanol del vino y la fracción del etanol que arrastra el gas; el dióxido de carbono y cada subproducto formado; el calor retirado, por kg de ART consumido y por kg de etanol producido; y el error del balance de masa. El gráfico Destination of the Consumed Sugars muestra las proporciones en escala logarítmica.

##### Limitaciones

- El bloque trabaja con rendimientos. No modela la cinética, la inhibición por etanol ni el crecimiento de la levadura en el tiempo, de modo que usted fija los rendimientos a partir de la planta o de la literatura.

- La levadura que regresa de las centrífugas entra por la segunda entrada y sale en el vino. El bloque no la separa.

