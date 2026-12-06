# Descripción general

Las herramientas de aguas residuales modelan plantas de tratamiento municipales e industriales: la caracterización del afluente, el proceso de lodos activados con eliminación de nitrógeno y fósforo, los clarificadores, la línea de lodos con el digestor anaerobio, los reactores UASB y su postratamiento, que usan la mayoría de las plantas de aguas residuales domésticas de Brasil, el pretratamiento fisicoquímico de los efluentes industriales y el pulido y la desinfección del efluente. Forman parte de la edición Patreon, para los miembros Premium, en las interfaces Clásica y Multiplataforma:

- sesenta y tres **compuestos de aguas residuales**: las fracciones de los modelos de la IWA, las especies de nitrógeno del modelo de N2O y los iones y sólidos de la fisicoquímica de toda la planta;

- la utilidad **Análisis de corrientes de aguas residuales** (*Wastewater Stream Analysis*);

- treinta operaciones unitarias: **Afluente de aguas residuales** (*Wastewater Influent*), **Biorreactor de lodos activados** (*Activated Sludge Bioreactor*), **Clarificador secundario** (*Secondary Clarifier*), **Clarificador primario** (*Primary Clarifier*), **Espesador de lodos** (*Sludge Thickener*), **Deshidratación de lodos** (*Sludge Dewatering*), **Digestor de lodos (ADM1)** (*Sludge Digester (ADM1)*), **Reactor UASB** (*UASB Reactor*), **Filtro percolador** (*Trickling Filter*), **Laguna de estabilización** (*Stabilization Pond*), **Separador agua-aceite API** (*API Oil-Water Separator*), **Flotación por aire disuelto** (*Dissolved Air Flotation*), **Dosificación química** (*Chemical Dosing*), **Neutralización de pH** (*pH Neutralization*), **Tanque de ecualización** (*Equalization Tank*), **Filtro terciario** (*Tertiary Filter*), **Contacto con cloro** (*Chlorine Contact*), **Desinfección UV** (*UV Disinfection*), **Reactor de biopelícula de lecho móvil** (*Moving Bed Biofilm Reactor*), **Reactor de biopelícula aireado por membrana** (*Membrane Aerated Biofilm Reactor*), **Reactor discontinuo secuencial** (*Sequencing Batch Reactor*), **Reactor de desamonificación** (*Deammonification Reactor*), **Reactor de precipitación química** (*Chemical Precipitation Reactor*), **Sensor de aguas residuales** (*Wastewater Sensor*), **Monitor de calidad del efluente** (*Effluent Quality Monitor*), **Gasómetro de biogás** (*Biogas Holder*), **Motor de cogeneración a biogás** (*Biogas CHP Engine*), **Caldera a biogás** (*Biogas Boiler*), **Antorcha de biogás** (*Biogas Flare*) y el **Diseñador de lodos activados** (*Activated Sludge Designer*);

- la utilidad **Incertidumbre y calibración** (*Uncertainty and Calibration*);

- las filas de aguas residuales del Análisis tecnoeconómico (*Techno-Economic Analysis*) y de la Evaluación del ciclo de vida (*Life Cycle Assessment*);

- diecisiete plantas de tratamiento en la Biblioteca de casos (*Case Library*) y cuatro procesos en el asistente de simulación.

Los bloques se encuentran en *Agua y electrolitos* (*Water and Electrolytes*) y *Bioprocesos* (*Bioprocess*) en la paleta. Todos los bloques también funcionan en el modo dinámico de DWSIM (Sección [§](214-modo-dinamico.md#sec:ww-dynamic)).

#### Compuestos y corrientes

Los compuestos de aguas residuales vienen en la carpeta de compuestos adicionales con la etiqueta *Wastewater*. Cada uno es una fracción de los modelos de lodos activados de la IWA (ASM1, ASM2d), de las interfaces del digestor de BSM2 o de la desinfección, y su masa sigue la base que informa un laboratorio, de modo que una corriente se lee directamente en mg/L:







| Fracciones | Base | Tipo |
|:---|:---|:---|
| Inertes solubles, sustrato fermentable, ácidos grasos volátiles | g COD | solutos |
| Inertes particulados, sustrato lentamente biodegradable, heterótrofos, autótrofos, organismos acumuladores de fósforo, PHA, productos de decaimiento | g COD | siempre sólidos |
| Amonio, nitrato, $\ce{N2}$ disuelto, N orgánico soluble y particulado | g N | solutos o sólido |
| Ortofosfato, polifosfato | g P | soluto, sólido |
| Alcalinidad | g $\ce{HCO3-}$ | soluto |
| Carbono inorgánico | g C | soluto |
| Oxígeno disuelto, metano disuelto | g $\ce{O2}$, g COD | solutos |
| Sulfato, sulfuro | g S | solutos |
| Hidróxido metálico y fosfato metálico (ASM2d), sólidos inorgánicos | masa física | siempre sólidos |
| Coliformes fecales | $10^{12}$ organismos por g | soluto |
| Nitrito, NO y $\ce{N2O}$ disueltos, hidroxilamina | g N | solutos |
| Bacterias oxidantes de amonio y de nitrito, bacterias anammox | g COD | siempre sólidas |
| Calcio, magnesio, potasio, sodio, cloruro, hierro, aluminio | g del elemento | solutos |
| Trece minerales, óxidos férricos hidratados, azufre elemental | g de mineral, g de Fe, g de S | siempre sólidos |



Los solutos tienen una presión de vapor prácticamente nula, por lo que permanecen en el agua. Los casos usan NRTL o la ley de Raoult para el agua y los gases: Peng-Robinson agregaría aproximadamente un 1.6 % al calor de una corriente a través de su entalpía de líquido. Los bloques leen la concentración de una fracción como su flujo másico dividido por el flujo volumétrico de la corriente, $C = \dot m/Q$.

#### Análisis de corrientes de aguas residuales

*Utilidades \> Herramientas de aguas residuales \> Análisis de corrientes de aguas residuales* (*Utilities \> Wastewater Tools \> Wastewater Stream Analysis*) da las magnitudes de una planta de tratamiento para cualquier corriente: COD y COD soluble, BOD$_5$ (con las fórmulas de BSM para el afluente y el efluente, o como fracción de la COD biodegradable), TKN, nitrógeno total, amonio y nitrato, fósforo total y fosfato, TSS y VSS, alcalinidad en mg $\ce{CaCO3}$/L, el pH del sistema carbonato y los coliformes fecales. Verifica la corriente frente a los artículos 16 y 21 de CONAMA 430/2011 y frente a los límites de efluente de BSM1.

