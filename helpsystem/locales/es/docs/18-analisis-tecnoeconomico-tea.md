# Análisis tecnoeconómico (TEA)

#### Descripción general

La extensión **Análisis tecnoeconómico** (*Techno-Economic Analysis*) (TEA) proporciona una evaluación económica de toda la planta directamente en el entorno de simulación de DWSIM. La extensión estima los costos de capital (CAPEX) y los costos de operación (OPEX) de todas las operaciones unitarias de un diagrama de flujo y luego realiza un análisis de flujo de caja descontado (DCF) para calcular los indicadores clave de rentabilidad: valor presente neto (NPV), tasa interna de retorno (IRR), período de recuperación y retorno de la inversión (ROI).

El motor de costeo de equipos implementa la metodología basada en correlaciones de Towler & Sinnott  con el escalado por el Chemical Engineering Plant Cost Index (CEPCI) . La base de datos de correlaciones contiene más de 150 entradas que abarcan compresores, intercambiadores de calor, bombas, recipientes, columnas, reactores y filtros.

#### Correlaciones de costo de equipos {#sec:tea_correlations}

Cada operación unitaria se asocia con una correlación de costo publicada de la forma :


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


donde $C_{\mathrm{p}}^{0}$ es el costo de compra del equipo (en un año de referencia), $S$ es el parámetro de capacidad o de tamaño, y $a$, $b$, $n$ son constantes específicas de la correlación.

##### Extracción del parámetro de capacidad

El parámetro de capacidad $S$ se extrae automáticamente de las propiedades convergidas de la operación unitaria de DWSIM:









Para calentadores y enfriadores que no tienen un área disponible directamente, el área de transferencia de calor se estima a partir de la carga térmica:


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


con un coeficiente global de transferencia de calor predeterminado $U = 0.3$ kW/(m$^2$ K).

##### Corrección por índice de costos

Los costos de los equipos se actualizan desde el año base de la correlación hasta el año actual con el CEPCI :


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


El índice base predeterminado es $\mathrm{CEPCI}_{2010} = 550.8$. Se pueden aplicar factores de ubicación y factores de corrección por material de construcción de forma multiplicativa .

##### Sustitución del costo de equipos

Cada elemento de equipo admite un *Precio manual* (*Override Price*) opcional. Cuando se establece, el precio manual omite por completo el costo basado en la correlación:


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


Esto es útil cuando se dispone de cotizaciones de proveedores o de precios de catálogo para equipos específicos. Todos los cálculos posteriores (CAPEX, flujo de caja, NPV) usan el precio efectivo.

##### Equipos de múltiples elementos {#sec:tea_multiitem}

Algunas operaciones unitarias contienen varios equipos relevantes para el costo. En lugar de agruparlos en una sola entrada de costo, la extensión los descompone en filas separadas en la tabla de asociación de equipos (*Equipment Mapping*), cada una con su propio parámetro de dimensionamiento y su propia correlación.

###### Columnas de destilación y de absorción

Todos los tipos de columnas (destilación, absorción, absorbedor con reflujo, absorbedor con rehervidor, columna shortcut) se dividen en hasta tres elementos de equipo:







| **Elemento** | **Parámetro $S$** | **Unidad** | **Correlación**         |
|:-------------|:--------------------|:-----------|:------------------------|
| Carcasa      | Peso de la carcasa  | kg         | Separador               |
| Condensador  | Área estimada       | m$^2$    | Intercambiador de calor |
| Rehervidor   | Área estimada       | m$^2$    | Intercambiador de calor |



Las áreas del condensador y del rehervidor se estiman a partir de la carga térmica convergida con coeficientes globales de transferencia de calor típicos ($U \cdot \Delta T \approx 15$ kW/m$^2$ para condensadores, $\approx 10$ kW/m$^2$ para rehervidores). El usuario debe ajustar estos valores en la tabla de asociación de equipos con base en cálculos de diseño detallados. Los elementos con carga térmica nula o despreciable se omiten automáticamente.

###### Aeroenfriador

El aeroenfriador se divide en dos elementos:







| **Elemento** | **Parámetro $S$** | **Unidad** | **Correlación** |
|:-------------|:--------------------|:-----------|:----------------|
| Enfriador    | Carga térmica       | kW         | Aeroenfriador   |
| Ventilador   | Potencia eléctrica  | kW         | Compresor       |



En la tabla de asociación de equipos, las filas de equipos de múltiples elementos se etiquetan con un sufijo entre paréntesis, por ejemplo, “Columna de destilación – DC-001 (Shell)”, “Columna de destilación – DC-001 (Condenser)”.

##### Operaciones de refinería {#sec:tea_refinery}

Las 11 operaciones unitarias shortcut de refinería del paquete *Refining Unit Operations* se costean con las siguientes correlaciones y parámetros de tamaño:

###### Reactores catalíticos de lecho fijo

El hidrodesulfurador (HDS), el hidrocraqueador (HCR), el reformador catalítico, la isomerización y la alquilación se costean con la correlación *Reactor*, con el volumen del reactor estimado a partir de la velocidad espacial :


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


donde $\dot V_{\mathrm{feed}}$ es el flujo volumétrico de entrada (m$^3$/h) y LHSV es la velocidad espacial horaria del líquido (1/h), que se toma de la configuración de la unidad. Se usa un valor predeterminado de 1 m$^3$ si $\dot V_{\mathrm{feed}}$ o LHSV no están disponibles.

###### Reactores grandes escalados por caudal

El FCC y el coquizador retardado se costean con la correlación *Reactor* con el caudal másico de alimentación (kg/h) como parámetro de capacidad, de acuerdo con el escalado industrial para el dimensionamiento del riser y del tambor.

###### Tratador de aminas y CDU shortcut

Estas unidades de tipo columna se costean con la correlación *Separador* (*Separator*) con un peso estimado de la carcasa (kg). Para el absorbedor de aminas, el volumen de la columna se dimensiona a partir del flujo volumétrico de entrada suponiendo un tiempo de residencia de 2 minutos; el peso de la carcasa se calcula entonces como $\sim$<!-- -->2 % de acero en volumen ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$). Para la CDU shortcut, el peso de la carcasa se aproxima como $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$, lo que refleja datos típicos de escalado de CDU industriales.

###### Unidad de recuperación de azufre Claus

Se costea con la correlación *Reactor*, con la producción de azufre (tonelada/día) como parámetro de capacidad, de acuerdo con las cotizaciones de proveedores de SRU, que se correlacionan con el caudal de azufre elemental.

###### Mezclador de productos

Se costea con la correlación *Tanque* (*Tank*) (con *Separador* como alternativa) con el caudal másico total mezclado. El mezclador tiene la menor intensidad de capital de las operaciones de refinería, porque solo contiene tuberías, válvulas y un tanque de compensación.

##### Operaciones de bioprocesos {#sec:tea_bio}

Las cinco operaciones unitarias de bioprocesos/biotecnología (Biorreactor (*BioReactor*), Digestor anaerobio (*Anaerobic Digester*), Biomass Pretreatment, Lisis celular (*Cell Lysis*), Mejorador de biogás (*Biogas Upgrader*)) se detectan por el nombre de la clase y se envían a un manejador de costos de bioprocesos dedicado. Esto evita el switch de `ObjectType`, porque las operaciones de bioprocesos heredan de la clase genérica `Reactor` o `UnitOpBaseClass` sin tener un valor dedicado en el enum `ObjectType`.

###### Biorreactor

Se costea con la correlación *Reactor*, con el *volumen útil* (m$^3$) como parámetro de capacidad en todos los modos de operación (CSTR continuo, por lotes, por lotes alimentados). El modo de operación y el modelo cinético (Monod, Contois, Moser, Haldane, UserScript, EnzymaticHydrolysis) se registran en los comentarios del informe de costos, pero no cambian la correlación base. Ajuste el factor de material de construcción para la construcción en 316L o de grado farmacéutico cGMP.

###### Digestor anaerobio

Se costea con la correlación *Reactor*, con el volumen del recipiente (m$^3$). El tipo de modelo (BlackBox, ADM1Lite, ADM1Full) se registra en los comentarios. La intensidad de capital suele ser menor que la de un biorreactor aerobio, porque no se necesitan impulsor con difusor, suministro de oxígeno ni sistema de esterilización; los usuarios pueden aplicar un factor de corrección de 0.6–0.8 para los tanques de digestores agrícolas/de aguas residuales.

###### Pretratamiento de biomasa

Se costea con la correlación *Reactor*, con el volumen del reactor (m$^3$). La tecnología de pretratamiento (DiluteAcid, SteamExplosion, Alkaline, Organosolv) se registra en los comentarios. Los usuarios deben ajustar el factor de corrección del material para las aleaciones resistentes a ácidos (Hastelloy, inoxidable dúplex) que se usan en los pretratamientos químicos agresivos.

###### Lisis celular

Los modos mecánicos (HighPressureHomogenizer, BeadMill) se costean con la correlación *Compresor* (*Compressor*), con el caudal másico de alimentación (kg/h); los demás modos (Chemical, Enzymatic, Osmotic, Ultrasound) recurren a la correlación *Tanque*. Los usuarios pueden ajustar la correspondencia con la correlación mediante el factor de corrección.

###### Mejorador de biogás

Se costea con la correlación *Separador* (skid de absorción/separación), con el caudal másico de alimentación (kg/h). La tecnología elegida (WaterScrubbing, Amine, PSA, MembraneSeparation) se registra en los comentarios; los factores de material de construcción difieren entre los sistemas con solvente acuoso y los de membrana.

###### Pirólisis rápida CFB

El riser es un recipiente a presión cilíndrico vertical; el parámetro de capacidad es el volumen interno del riser, calculado a partir del diámetro y la altura que proporciona el usuario ($V_\mathrm{riser} = \pi (D/2)^2 H$), y se asocia con la correlación *Reactor*. Cuando el modo de suministro de arena es `InternalCharCombustor`, el volumen efectivo se multiplica por un factor de $1.3$ para cubrir el recipiente adicional del combustor de char, el ciclón y el downcomer; en el modo `External` no se aplica ningún escalado y solo se costea el riser (el calentador externo/lazo de arena se contabiliza como un servicio auxiliar de calentamiento en el OPEX en el LCI; véase §[Operaciones de bioprocesos](19-evaluacion-del-ciclo-de-vida-lca.md#sec:lca_bio)).

#### Dimensionamiento de recipientes {#sec:tea_vessel}

Para recipientes, separadores y columnas de destilación, la extensión dimensiona la carcasa con las reglas estándar de diseño de separadores bifásicos :

###### Recipiente vertical

La velocidad admisible del vapor es :


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


donde $K$ es la constante de Souders–Brown (por defecto, $K = 0.0305$ m/s para recipientes verticales). El diámetro mínimo del recipiente se obtiene a partir del flujo volumétrico de vapor:


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


El tiempo de retención del líquido ($t_h = 300$ s por defecto) define la altura del líquido:


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


La altura total del recipiente incluye márgenes para la separación del vapor y para la compensación.

###### Recipiente horizontal

El procedimiento sigue a Arnold  con una fracción de nivel de líquido del 50 % del diámetro.

###### Peso de la carcasa

El peso de la carcasa se estima a partir de las dimensiones del recipiente, el espesor de pared (según las reglas ASME para recipientes a presión) y la densidad del acero ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$):


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


donde $t$ es el espesor de pared y $L$ la longitud entre líneas de tangencia.

#### Estimación del costo de capital {#sec:tea_capex}

La inversión total de capital (TCI) se construye a partir del costo de compra de los equipos con el método factorial (de Lang) :

##### Capital directo







| **Elemento**              | **% predeterminado del costo de equipos** |
|:--------------------------|:-----------------------------------------:|
| Montaje de equipos        |                   45 %                    |
| Tuberías                  |                   70 %                    |
| Instrumentación & control |                   20 %                    |
| Instalaciones eléctricas  |                   12 %                    |
| Obra civil / estructuras  |                   10 %                    |
| Edificios & estructuras   |                   20 %                    |
| Aislamiento & pintura     |                    5 %                    |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### Capital indirecto







| **Elemento**               | **% predeterminado del capital directo** |
|:---------------------------|:----------------------------------------:|
| Diseño & ingeniería        |                   25 %                   |
| Honorarios del contratista |                   5 %                    |
| Contingencias              |                   10 %                   |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


donde $C_{\mathrm{WC}}$ es el capital de trabajo (por defecto, 15 % de la TCI).

Todos los porcentajes de los factores de CAPEX y los modos absoluto/porcentaje se pueden editar en la pestaña Costo de capital (*Capital cost*).

#### Estimación del costo de operación {#sec:tea_opex}

Los costos de operación anuales se dividen en las categorías de costos fijos, variables y misceláneos :

###### Costos fijos

Mano de obra, mantenimiento (por defecto, 6 % del CAPEX), seguros (1.5 %), gastos generales de la planta y cargos de capital (depreciación + intereses).

###### Costos variables

Costos de materias primas (a partir de los flujos másicos de las corrientes de alimentación y de los precios especificados por el usuario), costos de servicios auxiliares (electricidad, vapor, agua de enfriamiento, a partir de las cargas de las corrientes de energía) y disposición de residuos.

###### Costo de operación total



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### Análisis del flujo de caja {#sec:tea_cashflow}

La extensión realiza un análisis de flujo de caja descontado año por año a lo largo de la vida útil de la planta .

##### Valor presente neto

El flujo de caja neto anual en el año de operación $k$ es:


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


donde $R$ son los ingresos anuales, $D$ es la depreciación anual (lineal) y $t$ es la tasa del impuesto corporativo. Durante el período de construcción, los flujos de caja son fracciones negativas de la TCI.

El NPV es:


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


donde $r$ es la tasa de descuento y $N$ es la vida total del proyecto, incluida la construcción.

##### Tasa interna de retorno

La IRR es la tasa de descuento $r^{*}$ que hace $\mathrm{NPV} = 0$:


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### Período de recuperación

El período de recuperación es el menor año $k$ en el que el flujo de caja acumulado sin descontar se vuelve positivo:


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### Retorno de la inversión



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


donde $\overline{\mathrm{NCF}}$ es el flujo de caja neto anual promedio durante el período de operación.

#### Costo de producción

El costo de producción por unidad de producto es:


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


donde $m_{\mathrm{product}}$ es la masa de producción anual (kg/año) y $C_{\mathrm{capital\,charge}}$ incluye el CAPEX anualizado (factor de recuperación de capital $\times$ TCI).

#### Análisis del punto de equilibrio {#sec:tea_breakeven}

El análisis del punto de equilibrio determina tres umbrales críticos en los que NPV = 0:

1.  **Precio de venta de equilibrio**: precio mínimo del producto (\$/kg) para que el proyecto alcance el punto de equilibrio durante la vida útil de la planta.

2.  **Tasa de producción de equilibrio**: producción anual mínima (kg/año) al precio de venta actual.

3.  **CAPEX de equilibrio**: inversión total de capital (TCI) máxima que el proyecto puede soportar y aun así lograr NPV $\geq$ 0.

Cada umbral se encuentra por bisección sobre la función NPV con 100 iteraciones.

#### Análisis de sensibilidad {#sec:tea_sensitivity}

El análisis de sensibilidad de un factor a la vez varía cada uno de siete parámetros clave en el rango de sensibilidad (por defecto, $\pm 20\%$) a partir de su valor base y registra el NPV resultante. Los parámetros analizados son:

- Inversión total de capital (TCI)

- Ingresos anuales

- OPEX anual

- Tasa de descuento

- Tasa impositiva

- Vida útil de la planta (años)

- Horas de operación por año

Los resultados se ordenan en orden descendente de la variación del NPV ($|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$) y se dibujan como un gráfico de tornado, con la mayor variación arriba.

#### Análisis de incertidumbre de Monte Carlo {#sec:tea_montecarlo}

El análisis de Monte Carlo realiza un número determinado de iteraciones estocásticas del análisis DCF (por defecto, 1000). Cada iteración muestrea de forma independiente la TCI, los ingresos anuales y el OPEX anual a partir de distribuciones triangulares simétricas cuyos límites son la dispersión de Monte Carlo alrededor del valor del caso base (por defecto, $\pm 15\%$; el caso base es la moda). El número de muestras y la dispersión se establecen en el panel izquierdo de la ventana. Los resultados son:

- Media y desviación estándar del NPV

- Percentiles P10, P50 (mediana) y P90

- Probabilidad de NPV positivo (%)

- IRR media y período de recuperación medio

- Histograma de la distribución de frecuencias del NPV (20 intervalos)

#### Comparación de escenarios {#sec:tea_scenarios}

Los usuarios pueden guardar el resultado del análisis actual como un escenario con nombre. Los escenarios se muestran en una tabla de comparación con columnas para el costo de equipos, CAPEX, TCI, OPEX, ingresos, NPV, IRR, recuperación, ROI y costo de producción. Esto facilita la comparación rápida de alternativas de diseño, variaciones de parámetros o configuraciones de proceso.

#### Índice de ecoeficiencia {#sec:tea_ecoeff}

Cuando se han ejecutado tanto el TEA como el LCA, el índice de ecoeficiencia combina el desempeño económico (costo de producción por kg) con el impacto ambiental (GWP por kg):


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


Los valores más altos indican una mejor ecoeficiencia. Esta métrica se muestra en el resumen de resultados de la ventana de TEA y requiere que el LCA se haya ejecutado previamente.

#### Interfaz de usuario {#sec:tea_ui}

El TEA de toda la planta se inicia desde el menú **Análisis** (*Flowsheet Analysis*) de la ventana del diagrama de flujo en la interfaz clásica, y desde el menú **Herramientas** (*Tools*) en la interfaz multiplataforma, en **Análisis tecnoeconómico $\rightarrow$ Análisis tecnoeconómico de toda la planta** (*Techno-Economic Analysis*, *Plant-Wide Techno-Economic Analysis*). La ventana tiene la misma disposición en ambas interfaces y en las demás herramientas de estudio de DWSIM, como la herramienta de despresurización de recipientes (Figura [1](#fig:tea_window)):

- **Panel izquierdo**: los datos de entrada del estudio. **Cargar caso...** (*Load case...*) y **Guardar caso...** (*Save case...*) arriba; luego los datos del estudio (nombre, descripción, fecha base, índice de costos CEPCI o IPC y su valor actual, moneda y ubicación base), los parámetros económicos (tasa de descuento, tasa impositiva, vida útil de la planta, períodos de construcción y de depreciación, capital de trabajo, valor residual, horas de operación), el producto (precio de venta, producción anual, impuesto al carbono) y la configuración de los análisis de sensibilidad y de Monte Carlo; **Ejecutar** (*Run*), **Rehacer la asociación** (*Reset mapping*) y **Exportar CSV...** (*Export CSV...*) abajo, sobre una línea de estado.

- **Panel derecho**: el resumen de resultados arriba (inversión de capital, costo de capital y de equipos, costo operativo, ingresos, NPV, IRR, recuperación, ROI, costo de producción, los tres valores de equilibrio, la probabilidad de un NPV positivo y, después de un LCA, el GWP por kg y el índice de ecoeficiencia) y, debajo de un divisor, las pestañas que se enumeran a continuación.

**Ejecutar** asocia el diagrama de flujo y calcula todo. Después de la primera ejecución, si edita cualquier tabla del panel derecho, el cambio se aplica de inmediato: los costos de capital y de operación, el flujo de caja, los gráficos, el resumen y el informe se actualizan. **Ejecutar** conserva los precios, las sustituciones, las elecciones de materiales y de servicios auxiliares y los comentarios escritos en las pestañas de asociación, y vuelve a leer los caudales y los tamaños; **Rehacer la asociación** descarta esas ediciones y asocia el diagrama de flujo de nuevo a partir de las bases de datos de precios.



<a id="fig:tea_window"></a>
![La ventana Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) de la interfaz clásica, con el ejemplo de síntesis de metanol: datos de entrada a la izquierda, resumen de resultados y pestaña Equipo (<em>Equipment</em>) a la derecha.](images/screens_tealca/tea_equipment.png)

*Figura 1: La ventana Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) de la interfaz clásica, con el ejemplo de síntesis de metanol: datos de entrada a la izquierda, resumen de resultados y pestaña Equipo (<em>Equipment</em>) a la derecha.*



Las pestañas del panel derecho son:

- **Equipo** (*Equipment*): todas las operaciones unitarias con correlaciones asociadas. Cada fila muestra el tipo de equipo, la propiedad de dimensionamiento, un valor de dimensionamiento editable, las unidades, el precio base calculado, un factor de corrección editable, el precio corregido, un precio manual opcional (un precio fijo que omite la correlación) y el precio efectivo. **Activo** (*Active*) excluye una unidad de la estimación. Los equipos de múltiples elementos (columnas, aeroenfriadores) generan filas separadas para cada subelemento (véase §[Equipos de múltiples elementos](#sec:tea_multiitem)).

- **Materiales** (*Materials*): corrientes de alimentación y de producto con flujos másicos y costos anuales. Cada fila incluye el tipo de material (materia prima o producto), el material seleccionado de la base de datos de costos, el compuesto principal, el precio unitario por kilogramo y un factor de corrección editable. Si el usuario escribe un precio, este se toma como valor monetario actual, por lo que no se le aplica el índice de costos.

- **Utilidades** (*Utilities*): corrientes de energía (con precio por kJ) y corrientes de materia facturadas como servicios auxiliares (con precio por kg), con el tipo de servicio, el precio unitario, el costo anual y el factor de corrección. Las filas de materia están inactivas por defecto.

- **Costo de capital** (*Capital cost*) y **Costo operativo** (*Operating cost*): los elementos de costo de §[Estimación del costo de capital](#sec:tea_capex) y §[Estimación del costo de operación](#sec:tea_opex). Cada factor es un porcentaje o un valor absoluto (columna **Base** (*Basis*)); la columna **Porcentaje de** (*Percentage of*) indica su base, y los totales se actualizan con cada edición.

- **Flujo de caja** (*Cash flow*): tabla de flujo de caja descontado año por año y un gráfico del flujo de caja neto de cada año con el flujo de caja acumulado y el flujo de caja descontado acumulado (Figura [3](#fig:tea_cashflow)).

- **Sensibilidad** (*Sensitivity*): los resultados de §[Análisis de sensibilidad](#sec:tea_sensitivity) como tabla y como gráfico de tornado (Figura [4](#fig:tea_tornado)).

- **Monte Carlo**: las estadísticas de §[Análisis de incertidumbre de Monte Carlo](#sec:tea_montecarlo) y el histograma del NPV, con el NPV cero y la mediana marcados (Figura [5](#fig:tea_mc)).

- **Escenarios** (*Scenarios*): **Guardar los resultados actuales** (*Save current results*) guarda los resultados principales con un nombre, para comparar alternativas de diseño lado a lado (§[Comparación de escenarios](#sec:tea_scenarios)).

- **Informe** (*Report*): todo el análisis en un solo documento (indicadores, costos de equipos, materiales, servicios auxiliares, desglose de CAPEX/OPEX, tabla de flujo de caja, sensibilidad, resumen de Monte Carlo y escenarios), que se regenera después de cada cambio. **Copiar informe** (*Copy report*) lo copia al portapapeles en formato Markdown.



<a id="fig:tea_capital"></a>
![La pestaña Costo de capital (<em>Capital cost</em>): factores de costo, sus bases y los costos resultantes.](images/screens_tealca/tea_capital_cost.png)

*Figura 2: La pestaña Costo de capital (<em>Capital cost</em>): factores de costo, sus bases y los costos resultantes.*





<a id="fig:tea_cashflow"></a>
![La pestaña Flujo de caja (<em>Cash flow</em>).](images/screens_tealca/tea_cash_flow.png)

*Figura 3: La pestaña Flujo de caja (<em>Cash flow</em>).*





<a id="fig:tea_tornado"></a>
![El gráfico de tornado de la pestaña Sensibilidad (<em>Sensitivity</em>).](images/screens_tealca/tea_sensitivity.png)

*Figura 4: El gráfico de tornado de la pestaña Sensibilidad (<em>Sensitivity</em>).*





<a id="fig:tea_mc"></a>
![La distribución del NPV en la pestaña Monte Carlo.](images/screens_tealca/tea_monte_carlo.png)

*Figura 5: La distribución del NPV en la pestaña Monte Carlo.*



##### Archivos de caso

El estudio (configuración, parámetros económicos, factores de costo y cada edición en las pestañas de asociación) se almacena en el diagrama de flujo y se guarda con él. Cuando la ventana se abre en un diagrama de flujo que contiene un estudio, el análisis se ejecuta automáticamente. **Guardar caso...** (*Save case...*) y **Cargar caso...** (*Load case...*) escriben y leen el mismo estudio como un archivo `.dwtea`, que permite llevarlo de un diagrama de flujo a otro.

##### Análisis asistido por IA

El botón “Analizar con IA” (*Analyze with AI*) de la pestaña Informe envía el informe completo al asistente de IA de DWSIM, que ofrece análisis expertos sobre la viabilidad económica, los factores que determinan los costos, la sensibilidad, las oportunidades de optimización, la comparación con referencias y la evaluación de riesgos. La respuesta de la IA se transmite en tiempo real y se agrega al informe.

##### Exportación a CSV

El botón “Exportar CSV...” (*Export CSV...*) exporta el análisis completo a un archivo separado por punto y coma: resumen, costos de equipos (incluidos los precios manuales y efectivos), materias primas y productos, servicios auxiliares, elementos de costo de capital y de operación, tabla de flujo de caja, resultados de sensibilidad y de Monte Carlo.

##### Informe de la simulación

Cuando el diagrama de flujo tiene un estudio tecnoeconómico guardado y la suscripción es Premium+, la ventana Informe (*Report*) del menú Resultados (*Results*) ofrece la sección **Análisis tecnoeconómico** (*Techno-Economic Analysis*). La sección escribe los indicadores económicos, las tablas de equipos, materiales y servicios auxiliares, los costos de capital y de operación, el flujo de caja descontado con su gráfico, el análisis de sensibilidad y la distribución de Monte Carlo del valor presente neto. Las opciones de la sección excluyen las partes que usted no desee. La sección vuelve a calcular el estudio a partir del caso guardado y deja el diagrama de flujo como estaba.

##### Interfaz multiplataforma

La interfaz multiplataforma tiene la misma ventana, los mismos datos de entrada, las mismas pestañas y los mismos gráficos (Figura [6](#fig:tea_av)). Su pestaña Informe muestra el informe como texto Markdown.



<a id="fig:tea_av"></a>
![La ventana Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) de la interfaz multiplataforma.](images/screens_tealca/av_tea_capital_cost.png)

*Figura 6: La ventana Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) de la interfaz multiplataforma.*



#### Claves de ExtraProperties

Los resultados por equipo se almacenan en las `ExtraProperties` de cada operación unitaria con las siguientes claves (donde `{Tag}` es la etiqueta gráfica de la operación unitaria):







| **Clave**                  | **Descripción**                             |
|:---------------------------|:--------------------------------------------|
| `TEA_{Tag}_Price_USD`      | Costo de compra corregido por CEPCI (USD)   |
| `TEA_{Tag}_BasePrice_USD`  | Costo de compra en el año base (USD)        |
| `TEA_{Tag}_EquipmentType`  | Nombre de la correlación asociada           |
| `TEA_{Tag}_CapacityParam`  | Valor de capacidad extraído                 |
| `TEA_{Tag}_CapacityUnit`   | Unidad de capacidad (kW, m$^2$, kg, etc.) |
| `TEA_{Tag}_MarkdownReport` | Desglose de costos por equipo (Markdown)    |



###### Resultados de toda la planta

Cuando se ejecuta el análisis de toda la planta o la API, las siguientes claves se almacenan en las `ExtraProperties` *del diagrama de flujo*:









#### API de programación {#sec:tea_api}

La clase estática `TEAApi` proporciona una interfaz de programación para ejecutar un análisis tecnoeconómico completo desde código (por ejemplo, scripts de IronPython, flujos de trabajo de automatización o aplicaciones externas).

##### Uso básico

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Configuración personalizada

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### Estructura del resultado

La clase `TEAApiResult` contiene:

- **Indicadores clave**: `NPVUSD`, `IRR`, `PaybackPeriodYears`, `ROI`, `ProductionCostPerKg`, `ProductionCostPerTonne`.

- **Desglose del CAPEX**: `TotalEquipmentCostUSD`, `TotalDirectCapitalUSD`, `TotalIndirectCapitalUSD`, `TotalCapitalCostUSD`, `WorkingCapitalUSD`, `TotalCapitalInvestmentUSD`.

- **Desglose del OPEX**: `AnnualFixedCostsUSD`, `AnnualVariableCostsUSD`, `AnnualMiscCostsUSD`, `AnnualOperatingCostsUSD`, `AnnualRevenueUSD`.

- **Listas detalladas**: `Equipment`, `Materials`, `Utilities`, `CashFlow`.

- **Informe**: `MarkdownReport`, el análisis completo en formato Markdown.

La API almacena automáticamente todos los resultados en las `ExtraProperties` del diagrama de flujo (véase la tabla anterior), lo que los hace accesibles para otras extensiones, scripts y el asistente de IA de DWSIM.

