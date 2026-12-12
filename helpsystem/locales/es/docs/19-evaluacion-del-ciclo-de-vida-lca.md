# Evaluación del ciclo de vida (LCA)

#### Descripción general

La extensión **Evaluación del ciclo de vida** (*Life Cycle Assessment*) (LCA) realiza la evaluación del impacto ambiental de procesos químicos según el marco ISO 14040/14044 . Automatiza la construcción de un inventario del ciclo de vida (LCI) a partir del diagrama de flujo convergido de DWSIM, aplica el método de caracterización de punto medio CML 2001 baseline  y normaliza los resultados a una unidad funcional definida por el usuario.

#### Metodología del LCA {#sec:lca_method}

El marco de cuatro fases de ISO 14040 se implementa de la siguiente manera:

##### Fase 1: definición del objetivo y del alcance

Se configura en el panel izquierdo de la ventana del LCA:

- **Unidad funcional** (*Functional unit*): el usuario selecciona una corriente de producto y una cantidad (por defecto: 1 kg de la corriente de producto más grande).

- **Frontera del sistema** (*System boundary*): de la cuna a la puerta (incluye la producción aguas arriba de las materias primas) o de puerta a puerta (solo el proceso en el sitio).

- **Asignación** (*Allocation*): por masa, económica o por energía para sistemas multiproducto.

- **Matriz eléctrica** (*Electricity grid mix*): se puede seleccionar entre 20 perfiles de países/regiones.

##### Fase 2: inventario del ciclo de vida (LCI)

El inventario se construye automáticamente a partir del grafo del diagrama de flujo. Se identifican los siguientes tipos de flujo:









Las operaciones unitarias sin carga energética (válvulas, mezcladores, divisores, separadores de sólidos/de componentes, placas de orificio, mezclador de productos, etc.) se omiten automáticamente.

###### Asociación de compuestos

Cada compuesto de las corrientes de alimentación se asocia con la base de datos integrada de factores de emisión (aproximadamente 50 productos químicos de proceso comunes) usando el número CAS como clave principal y el nombre del compuesto como alternativa. Los factores de emisión representan los impactos de la cuna a la puerta por kilogramo de sustancia producida y provienen de ecoinvent 3.9  y GREET 2023 .

###### Emisiones de servicios auxiliares

Se proporcionan factores de emisión de electricidad para 20 matrices eléctricas de países/regiones, basados en datos de la IEA . Las emisiones de calentamiento suponen una caldera industrial a gas natural con una eficiencia térmica del 85 % ($0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$, incluidos los impactos aguas arriba). Las emisiones de enfriamiento se derivan del consumo de electricidad de las torres de enfriamiento de tiro mecánico ($\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$).

###### Operaciones de refinería {#sec:lca_refinery}

Las 11 operaciones unitarias shortcut de refinería del paquete *Refining Unit Operations* emiten o consumen servicios auxiliares que se registran automáticamente durante la construcción del inventario:

- **Consumidores de hidrógeno**: las unidades HDS e hidrocraqueador informan el consumo de hidrógeno mediante `Results.H2Consumption­KgPerS`. Este consumo se agrega como un elemento de inventario de tipo *Materia prima* con CAS 1333-74-0, lo que permite atribuir a estas unidades la carga ambiental de la cuna a la puerta de la producción industrial de H$_2$.

- **Reactores endotérmicos con hornos**: el reformador catalítico, la isomerización y el coquizador retardado informan la carga del horno de alimentación mediante `Results.HeaterDuty`. Esta carga se agrega como un elemento de inventario de tipo *Calentamiento* y usa el factor de emisión de la caldera de gas natural.

- **Emisiones directas del regenerador del FCC**: el craqueador catalítico fluido quema el coque en el catalizador regenerado. Las emisiones de CO$_2$ se calculan a partir de $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ (suponiendo que el coque tiene $\sim$<!-- -->85 % en peso de carbono) y las de SO$_2$, a partir de $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$. Ambas se marcan como elementos *DirectEmission*.

- **Gas de cola de la SRU Claus**: se supone que la fracción no recuperada del H$_2$S alimentado se envía a la antorcha, lo que produce SO$_2$. El SO$_2$ del gas de cola se calcula como $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$.

- **Enfriamiento de la alquilación y del hidrocraqueador**: la carga de la reacción exotérmica se trata como una demanda de servicio auxiliar de enfriamiento (factor de emisión de torre de enfriamiento de tiro mecánico).

- **Bomba de circulación de amina**: la demanda de electricidad se estima en $\sim$<!-- -->2 kW/(L/s) del flujo de amina informado por `Results.AmineCirculationLPerS`.

- **Horno de crudo de la CDU shortcut**: la carga del horno se aproxima como $\sim$<!-- -->300 kJ/kg de alimentación de crudo (una demanda de calor típica de la destilación atmosférica) y se trata como un elemento de servicio auxiliar de calentamiento.

- **Unidades pasivas**: el mezclador de productos no contribuye a la energía ni a las emisiones y se omite.

###### Sensibilidad del inventario a los PNA

Los elementos de inventario de hidrógeno, coque y hornos anteriores se calculan a partir de los resultados de los bloques de refinación y, por lo tanto, heredan cualquier modulación por PNA de los rendimientos subyacentes (véase la subsección *PNA-Aware Yield Modulation* del capítulo de operaciones unitarias de refinación). En particular, una alimentación rica en aromáticos al hidrocraqueador o al HDS aumenta `H2ConsumptionKgPerS` y, con él, la carga de H$_2$ como materia prima, en comparación con una alimentación parafínica con el mismo caudal; una alimentación rica en aromáticos al coquizador o al FCC aumenta el rendimiento de coque y las emisiones asociadas del regenerador o del manejo del coque. No se necesita ninguna configuración adicional: el inventario del LCA se reconstruye a partir de los `Results` actuales de cada bloque en cada ejecución.

###### Operaciones de bioprocesos {#sec:lca_bio}

Las seis operaciones unitarias de bioprocesos/biotecnología se detectan por el nombre de la clase (independientemente de `ObjectType`, porque heredan de clases base genéricas de reactor / operación unitaria) y se envían a un manejador de bioprocesos dedicado. Sus emisiones y demandas de servicios auxiliares se registran de la siguiente manera:

- **Biorreactor** (*BioReactor*): la carga térmica neta `Result_Q_duty_kW` (calculada a partir del balance de calor metabólico y del modo térmico) se agrega como un elemento de *Calentamiento* o de *Enfriamiento* según el signo. En la fermentación aerobia suele ser enfriamiento, porque la oxidación metabólica es exotérmica ($\sim$<!-- -->450 kJ/mol O$_2$). La electricidad de agitación/aireación se estima en $\sim$<!-- -->1 kW/m$^3$ de volumen útil (base de diseño estándar de biorreactores de tanque agitado).

- **Digestor anaerobio** (*Anaerobic Digester*): la carga de calentamiento para mantener la temperatura de operación mesofílica ($\sim$<!-- -->35 °C) o termofílica ($\sim$<!-- -->55 °C) se toma de `Result_Q_duty_kW`. La salida de CO$_2$ biogénico (`Result_CO2_kgs`) se marca como *DirectEmission* con CAS 124-38-9; el factor de caracterización biogénico es convencionalmente cero según ISO 14067, pero el flujo se incluye por transparencia. La electricidad de mezcla se estima en $\sim$<!-- -->0.2 kW/m$^3$.

- **Pretratamiento de biomasa**: la carga de calentamiento es proporcional al flujo másico de alimentación mediante una energía específica propia de cada tecnología (DiluteAcid 500 kJ/kg, SteamExplosion 1500 kJ/kg, Alkaline 300 kJ/kg, Organosolv 800 kJ/kg). El consumo de productos químicos se agrega como una entrada de *Materia prima* con su factor de emisión aguas arriba de la cuna a la puerta: 1 % en peso de H$_2$SO$_4$ para DiluteAcid (CAS 7664-93-9), 2 % en peso de NaOH para Alkaline (CAS 1310-73-2), o 5 % de 0.5 kg/kg de etanol de reposición para Organosolv (CAS 64-17-5).

- **Lisis celular** (*Cell Lysis*): la electricidad depende de la tecnología: el homogeneizador de alta presión usa $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg (lo que da $\sim$<!-- -->0.08 kWh/kg con 2 pasadas y 80 MPa); el molino de perlas, $\sim$<!-- -->0.1 kWh/kg; el ultrasonido usa `Ultrasound_PowerDensity_WmL` escalado directamente con el flujo; los modos químico / enzimático / osmótico tienen una energía directa despreciable.

- **Mejorador de biogás** (*Biogas Upgrader*): electricidad y calor que dependen de la tecnología (por kg de biogás crudo):

  - *WaterScrubbing*: 0.25 kWh$_e$/kg, sin calor.

  - *Amine*: 0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg (regenerador).

  - *PSA*: 0.30 kWh$_e$/kg.

  - *MembraneSeparation*: 0.20 kWh$_e$/kg.

  La fuga de CH$_4$ (a partir de `CH4LossFraction`) se agrega como *DirectEmission* con CAS 74-82-8 para registrar su impacto de GWP$_{100}$ = 28, que es el punto crítico de un LCA de mejoramiento de biogás.

- **Pirólisis rápida CFB** (*CFB Fast Pyrolysis*): el LCI se divide según el modo de suministro de arena (`SandMode`):

  - Modo *External*: la carga neta de pirólisis `Result_PyrolysisDuty_kW` la suministra una fuente de calor externa (caldera de gas natural o arena calentada por un servicio auxiliar de alta temperatura) y se agrega como un elemento de *Calentamiento*.

  - Modo *InternalCharCombustor*: el reactor es autotérmico: el char se quema in situ para regenerar la arena caliente. No se consume calor externo, pero la combustión genera una emisión directa de CO$_2$ biogénico estimada en $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$ (a partir de $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$, suponiendo $\sim$<!-- -->85 % de carbono en el char y conversión completa a CO$_2$). El CO$_2$ biogénico tiene un factor de caracterización de 0 según ISO 14067, pero se incluye por transparencia.

  Ambos modos comparten la electricidad del soplador del gas portador para la corriente de N$_2$ de fluidización ($\sim$<!-- -->0.05 kWh por kg de biomasa alimentada) y la electricidad de la elevación neumática de arena ($\sim$<!-- -->0.02 kWh por kg de arena circulada, con `Result_SandCirculation_kgps`). El reactor también está cubierto por la salvaguarda contra el doble conteo.

Para evitar el doble conteo, el detector de emisiones de las salidas de reactores del constructor del inventario omite cualquier objeto cuyo nombre de clase corresponda a una operación unitaria de bioprocesos; sus emisiones ya se registraron explícitamente arriba.

##### Fase 3: evaluación del impacto del ciclo de vida (LCIA)

La LCIA aplica el método de punto medio CML 2001 baseline . Para cada categoría de impacto $j$, el impacto total se calcula como:


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


donde $m_i$ es la masa anual de la sustancia $i$ (kg/año) y $\mathrm{CF}_{i,j}$ es el factor de caracterización de la sustancia $i$ en la categoría de impacto $j$.

Las siete categorías de impacto son:







| **Categoría** | **Abreviatura** | **Unidad** | **Sustancia de referencia** |
|:---|:---|:---|:---|
| Potencial de calentamiento global | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$ ($\mathrm{CF}=1$) |
| Potencial de acidificación | AP | kg SO$_2$-eq | SO$_2$ ($\mathrm{CF}=1$) |
| Potencial de eutrofización | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| Potencial de agotamiento de la capa de ozono | ODP | kg CFC-11-eq | CFC-11 ($\mathrm{CF}=1$) |
| Creación fotoquímica de ozono | POCP | kg C$_2$H$_4$-eq | Etileno ($\mathrm{CF}=1$) |
| Potencial de toxicidad humana | HTP | kg DCB-eq | 1,4-diclorobenceno |
| Agotamiento abiótico (combustibles fósiles) | ADP$_{\mathrm{fossil}}$ | MJ | Energía de los combustibles fósiles |



###### Potencial de calentamiento global

Los valores de GWP$_{100}$ siguen el IPCC AR5 : CO$_2 = 1$, CH$_4 = 28$, N$_2$O $= 265$, CFC-11 $= 4660$, CFC-12 $= 10200$, HCFC-22 $= 1760$, CO $= 1.57$.

###### Normalización a la unidad funcional

Los impactos anuales totales se normalizan a la unidad funcional:


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


donde $m_{\mathrm{FU}}$ es la masa de la unidad funcional (por ejemplo, 1 kg) y $m_{\mathrm{product,annual}}$ es la producción anual total.

##### Fase 4: interpretación

El formulario de toda la planta proporciona:

- **Análisis de contribución**: desglose por operación unitaria de todas las categorías de impacto (GWP, AP, EP, ADP), con las contribuciones porcentuales y la identificación de la categoría dominante.

- **Identificación de puntos críticos**: resaltado automático de los 3 principales contribuyentes de *cada* categoría de impacto.

- **Sensibilidad a la matriz eléctrica**: los usuarios pueden cambiar la región de la red eléctrica y volver a ejecutar el análisis para evaluar el efecto en los resultados.

- **Interpretación asistida por IA**: análisis experto de los resultados generado por un LLM, con recomendaciones de mejora.

#### Normalización y ponderación {#sec:lca_normweight}

Los impactos caracterizados se pueden normalizar y agregar en una puntuación única.

###### Normalización

Los impactos normalizados se calculan como:


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


donde $R_j$ es el valor de referencia mundial de CML 2001 para la categoría de impacto $j$ (total mundial, año 2000):







| **Categoría** | **Valor de referencia** | **Unidad**              |
|:--------------|:------------------------|:------------------------|
| GWP           | $4.22 \times 10^{13}$ | kgCO$_2$-eq/año       |
| AP            | $2.39 \times 10^{11}$ | kgSO$_2$-eq/año       |
| EP            | $1.58 \times 10^{11}$ | kgPO$_4$-eq/año       |
| ODP           | $2.27 \times 10^{8}$  | kgCFC-11-eq/año         |
| POCP          | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/año |
| HTP           | $2.58 \times 10^{12}$ | kgDCB-eq/año            |
| ADP           | $3.80 \times 10^{14}$ | MJ/año                  |



###### Ponderación

La puntuación única ponderada es:


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


donde $w_j$ es el peso asignado por el usuario (%) a la categoría $j$. Los pesos predeterminados son: GWP = 30, HTP = 20, AP/EP/ODP/POCP/ADP = 10 cada uno. Los pesos se pueden editar en la pestaña Normalización y ponderación (*Normalization and weighting*), se guardan con el estudio, y **Pesos predeterminados** (*Default weights*) los restaura.

#### Frontera del sistema {#sec:lca_boundary}

Hay dos opciones de frontera disponibles :

###### De la cuna a la puerta (*Cradle-to-gate*)

Incluye la carga ambiental de la producción de todas las materias primas (impactos aguas arriba de la base de datos de factores de emisión) más los impactos del proceso en el sitio (servicios auxiliares, emisiones directas).

###### De puerta a puerta (*Gate-to-gate*)

Incluye solo los impactos del proceso en el sitio. Los impactos aguas arriba de las materias primas se excluyen; los flujos de materias primas se siguen listando en el inventario para el balance de materia, pero tienen una carga ambiental nula.

#### Base de datos de factores de caracterización

La base de datos integrada de factores de caracterización contiene factores de punto medio CML 2001 baseline para 15 sustancias comunes de emisión directa (al compartimento aire). Las entradas principales incluyen:







| **Sustancia** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:--------------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$      |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$      |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O      |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$      |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$      |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$      |    —    |  1.88  |  0.35  |    —    |    —     |



#### Base de datos de matrices eléctricas

Los valores de intensidad de carbono (kg CO$_2$-eq/kWh) se proporcionan para 20 regiones, con base en datos de la IEA y de las redes nacionales :







| **Región**       | **kg CO$_2$/kWh** | **Región**  | **kg CO$_2$/kWh** |
|:-----------------|:-------------------:|:------------|:-------------------:|
| Promedio mundial |        0.475        | Francia     |        0.052        |
| Estados Unidos   |        0.386        | Reino Unido |        0.193        |
| Unión Europea    |        0.231        | Noruega     |        0.017        |
| China            |        0.555        | Suecia      |        0.013        |
| India            |        0.708        | Brasil      |        0.074        |



#### Interfaz de usuario {#sec:lca_ui}

El LCA de toda la planta se inicia desde el menú **Análisis** (*Flowsheet Analysis*) de la ventana del diagrama de flujo en la interfaz clásica, y desde el menú **Herramientas** (*Tools*) en la interfaz multiplataforma, en **Evaluación del ciclo de vida $\rightarrow$ Evaluación del ciclo de vida de toda la planta** (*Life Cycle Assessment*, *Plant-Wide Life Cycle Assessment*). La ventana sigue la disposición de la ventana del TEA (§[Interfaz de usuario](18-analisis-tecnoeconomico-tea.md#sec:tea_ui)):

- **Panel izquierdo**: **Cargar caso...** (*Load case...*) y **Guardar caso...** (*Save case...*) arriba; nombre y descripción del estudio, corriente de producto (o el producto principal, detectado), cantidad de la unidad funcional, frontera del sistema (de la cuna a la puerta o de puerta a puerta), método de asignación, región de la matriz eléctrica, horas de operación por año, tasa del impuesto al carbono y opciones de inclusión (emisiones aguas arriba, directas y de servicios auxiliares); **Ejecutar** (*Run*) y **Exportar CSV...** (*Export CSV...*) abajo, sobre una línea de estado que muestra la unidad funcional y la producción anual.

- **Panel derecho**: las siete categorías de impacto por unidad funcional y por año, y la puntuación única, arriba; debajo de un divisor, las pestañas que se enumeran a continuación.

<!-- -->

- **Inventario** (*Inventory*): todos los flujos de materia y energía que cruzan la frontera, con los caudales, las cantidades anuales, las operaciones unitarias de origen y si se asoció un factor de emisión, y un recuento de cada tipo de flujo.

- **Contribución** (*Contribution*): impactos por operación unitaria en las siete categorías, con la participación en la categoría seleccionada encima del gráfico y la categoría dominante. El gráfico muestra los doce mayores contribuyentes y agrupa el resto en una barra (Figura [1](#fig:lca_contribution)).

- **Puntos críticos** (*Hotspots*): los 3 principales contribuyentes por categoría de impacto.

- **Normalización y ponderación**: puntuaciones normalizadas con las referencias mundiales de CML 2001, con pesos editables por categoría y la puntuación única agregada (véase §[Normalización y ponderación](#sec:lca_normweight)). Si se edita un peso, la puntuación se actualiza de inmediato; **Pesos predeterminados** restaura los valores predeterminados.

- **Informe** (*Report*): toda la evaluación en un solo documento (resultados de impacto, análisis de contribución, puntos críticos por categoría, inventario completo del ciclo de vida y resultados de normalización/ponderación). **Copiar informe** (*Copy report*) lo copia al portapapeles en formato Markdown.



<a id="fig:lca_contribution"></a>
![La ventana Evaluación del ciclo de vida (<em>Life Cycle Assessment</em>) de la interfaz clásica: impactos por unidad funcional arriba y la pestaña Contribución (<em>Contribution</em>) abajo.](images/screens_tealca/lca_contribution.png)

*Figura 1: La ventana Evaluación del ciclo de vida (<em>Life Cycle Assessment</em>) de la interfaz clásica: impactos por unidad funcional arriba y la pestaña Contribución (<em>Contribution</em>) abajo.*





<a id="fig:lca_norm"></a>
![La pestaña Normalización y ponderación (<em>Normalization and weighting</em>).](images/screens_tealca/lca_normalization_and_weighting.png)

*Figura 2: La pestaña Normalización y ponderación (<em>Normalization and weighting</em>).*



##### Archivos de caso

El estudio (nombre, descripción, configuración y pesos) se almacena en el diagrama de flujo y se guarda con él; cuando la ventana se abre en un diagrama de flujo que contiene un estudio, la evaluación se ejecuta automáticamente. **Guardar caso...** (*Save case...*) y **Cargar caso...** (*Load case...*) escriben y leen el mismo estudio como un archivo `.dwlca`.

##### Análisis asistido por IA

El botón “Analizar con IA” (*Analyze with AI*) de la pestaña Informe envía el informe completo al asistente de IA de DWSIM, que ofrece análisis expertos sobre los principales puntos críticos ambientales, las oportunidades de mejora, la comparación con valores típicos, la evaluación de la calidad de los datos y recomendaciones priorizadas. La respuesta de la IA se transmite en tiempo real y se agrega al informe.

##### Exportación a CSV

El botón “Exportar CSV...” (*Export CSV...*) exporta el análisis completo a un archivo separado por punto y coma que contiene los resultados de impacto, el inventario del ciclo de vida, el desglose por operación unitaria y la tabla de normalización y ponderación.

##### Informe de la simulación

Cuando el diagrama de flujo tiene una evaluación del ciclo de vida guardada y la suscripción es Premium+, la ventana Informe (*Report*) del menú Resultados (*Results*) ofrece la sección **Evaluación del ciclo de vida** (*Life Cycle Assessment*). La sección escribe las categorías de impacto por unidad funcional y por año, la contribución de cada operación unitaria a una categoría que usted elija, con su gráfico, los puntos críticos, el inventario del ciclo de vida y la normalización y ponderación. Las opciones de la sección excluyen las partes que usted no desee. La sección vuelve a calcular la evaluación a partir del caso guardado y deja el diagrama de flujo como estaba.

##### Interfaz multiplataforma

La interfaz multiplataforma tiene la misma ventana, los mismos datos de entrada, las mismas pestañas y el mismo gráfico (Figura [3](#fig:lca_av)). Su pestaña Informe muestra el informe como texto Markdown.



<a id="fig:lca_av"></a>
![La ventana Evaluación del ciclo de vida (<em>Life Cycle Assessment</em>) de la interfaz multiplataforma.](images/screens_tealca/av_lca_contribution.png)

*Figura 3: La ventana Evaluación del ciclo de vida (<em>Life Cycle Assessment</em>) de la interfaz multiplataforma.*



#### Claves de ExtraProperties

Los resultados del LCA por equipo se almacenan en las `ExtraProperties` de cada operación unitaria con las siguientes claves:







| **Clave** | **Descripción** |
|:---|:---|
| `LCA_{Tag}_GWP_kgCO2eq` | Potencial de calentamiento global (kg CO$_2$-eq/año) |
| `LCA_{Tag}_AP_kgSO2eq` | Potencial de acidificación (kg SO$_2$-eq/año) |
| `LCA_{Tag}_EP_kgPO4eq` | Potencial de eutrofización (kg PO$_4$-eq/año) |
| `LCA_{Tag}_ODP_kgCFC11eq` | Potencial de agotamiento de la capa de ozono (kg CFC-11-eq/año) |
| `LCA_{Tag}_POCP_kgC2H4eq` | Creación fotoquímica de ozono (kg C$_2$H$_4$-eq/año) |
| `LCA_{Tag}_HTP_kgDCBeq` | Potencial de toxicidad humana (kg DCB-eq/año) |
| `LCA_{Tag}_ADP_MJ` | Agotamiento abiótico, fósil (MJ/año) |
| `LCA_{Tag}_DominantCategory` | Nombre de la categoría de impacto dominante |
| `LCA_{Tag}_MarkdownReport` | Informe de impacto por equipo (Markdown) |



###### Resultados de toda la planta

Cuando se ejecuta el análisis de toda la planta o la API, las siguientes claves se almacenan en las `ExtraProperties` *del diagrama de flujo*:









#### API de programación {#sec:lca_api}

La clase estática `LCAApi` proporciona una interfaz de programación para ejecutar una evaluación del ciclo de vida completa desde código.

##### Uso básico

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Configuración personalizada

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### Estructura del resultado

La clase `LCAApiResult` contiene:

- **Alcance**: `FunctionalUnit` (cadena de descripción), `AnnualProductionFU` (producción anual en unidades funcionales).

- **Impactos por FU**: `GWP`, `AP`, `EP`, `ODP`, `POCP`, `HTP`, `ADP`.

- **Impactos anuales**: `GWP_Annual`, `AP_Annual`, `EP_Annual`, `ODP_Annual`, `POCP_Annual`, `HTP_Annual`, `ADP_Annual`.

- **Desglose detallado**: `Impacts`, `Contributions`, `Hotspots` (nombres de los 3 principales contribuyentes).

- **Inventario**: `InventorySummary` (recuentos por tipo de flujo) y `Inventory` (lista completa de los elementos del inventario).

- **Informe**: `MarkdownReport`, el análisis completo en formato Markdown.

La API almacena automáticamente todos los resultados en las `ExtraProperties` del diagrama de flujo (véase la tabla anterior), lo que los hace accesibles para otras extensiones, scripts y el asistente de IA de DWSIM.

