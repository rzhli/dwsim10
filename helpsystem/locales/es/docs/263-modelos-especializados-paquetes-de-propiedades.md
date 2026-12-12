# Modelos especializados / paquetes de propiedades

#### Tablas de vapor IAPWS-IF97

El agua se usa como medio de enfriamiento o como fluido de transferencia de calor, y cumple un papel importante en el acondicionamiento de aire. Para la conservación o para alcanzar las propiedades deseadas, hay que eliminar el agua de las sustancias (secado). En otros casos, hay que agregar agua (humidificación). Además, muchas reacciones químicas tienen lugar en soluciones acuosas. Por eso, a lo largo de los años se ha dedicado mucho trabajo a la investigación y la medición de las propiedades del agua. Las propiedades termodinámicas, de transporte y de otro tipo del agua se conocen mejor que las de cualquier otra sustancia. Se necesitan datos exactos especialmente para el diseño de equipos en centrales térmicas de vapor (calderas, turbinas, condensadores). En este campo también es importante que todas las partes involucradas, por ejemplo, las empresas que presentan ofertas de equipos para una nueva central térmica de vapor, basen sus cálculos en los mismos valores de las propiedades, porque pequeñas diferencias en ellos pueden producir diferencias apreciables.

En la década de 1960 se desarrolló una norma para las propiedades termodinámicas del agua en un amplio intervalo de temperatura y presión, la 1967 IFC Formulation for Industrial Use (IFC-67). Desde 1967, IFC-67 se ha usado para los cálculos "oficiales", como los cálculos de garantía de desempeño de los ciclos de potencia.

En 1997, IFC-67 fue reemplazada por una nueva formulación, la IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam, o **IAPWS-IF97** para abreviar. IAPWS-IF97 se desarrolló en un proyecto de investigación internacional coordinado por la International Association for the Properties of Water and Steam (IAPWS). La formulación se describe en un artículo de W. Wagner et al., "The IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam," ASME J. Eng. Gas Turbines and Power, Vol. 122 (2000), pp. 150-182, y en varios libros de tablas de vapor, entre ellos ASME Steam Tables y Properties of Water and Steam de W. Wagner, Springer 1998.

La IAPWS-IF97 divide la superficie termodinámica en cinco regiones:

- Región 1, para el estado líquido de presiones bajas a altas,

- Región 2, para el estado de vapor y de gas ideal,

- Región 3, para el estado termodinámico alrededor del punto crítico,

- Región 4, para la curva de saturación (equilibrio vapor-líquido),

- Región 5, para altas temperaturas, por encima de 1073.15 K (800 °C), y presiones de hasta 10 MPa (100 bar).

Para las regiones 1, 2, 3 y 5, los autores de IAPWS-IF97 desarrollaron ecuaciones fundamentales de muy alta exactitud. Las regiones 1, 2 y 5 se cubren con ecuaciones fundamentales para la energía libre de Gibbs g(T,p), y la región 3 con una ecuación fundamental para la energía libre de Helmholtz f(T,v). A partir de estas ecuaciones fundamentales se pueden calcular todas las propiedades termodinámicas con las relaciones termodinámicas adecuadas. Para la región 4 se desarrolló una ecuación de la presión de saturación.

En las aplicaciones de ingeniería química interesan principalmente las regiones 1, 2 y 4 y, en cierta medida, también la región 3. El intervalo de validez de estas regiones, las ecuaciones para calcular las propiedades termodinámicas y las referencias se resumen en el Anexo 1. Las ecuaciones de la región 5, de alta temperatura, se deben consultar en las referencias. Para las regiones 1 y 2, las propiedades termodinámicas se dan en función de la temperatura y la presión, y para la región 3 en función de la temperatura y la densidad. Para otras variables independientes suele requerirse un cálculo iterativo. IAPWS-IF97 proporciona las llamadas ecuaciones inversas, que permiten calcular directamente las propiedades en función de otros conjuntos de variables (vea las referencias).

La exactitud de las ecuaciones y la consistencia a lo largo de los límites entre regiones son más que suficientes para las aplicaciones de ingeniería.

Puede encontrar más información sobre la formulación de las Tablas de vapor IAPWS-IF97 (*IAPWS-IF97 Steam Tables*) en <http://www.thermo.ruhr-uni-bochum.de/en/prof-w-wagner/software/iapws-if97.html?id=172>.

#### Agua de mar IAPWS-08

El paquete de propiedades Agua de mar IAPWS-08 (*IAPWS-08 Seawater*) se basa en la biblioteca **Seawater-Ice-Air (SIA)**. La biblioteca Seawater-Ice-Air (SIA) contiene las subrutinas **TEOS-10** para evaluar una amplia gama de propiedades termodinámicas del agua pura (con IAPWS-95), del agua de mar (con IAPWS-08 para la parte salina), del hielo Ih (con IAPWS-06) y del aire húmedo (con Feistel et al. (2010a), IAPWS (2010)).

**TEOS-10** se basa en una formulación de la función de Gibbs de la que se pueden derivar, de manera termodinámicamente consistente, todas las propiedades termodinámicas del agua de mar (densidad, entalpía, entropía, velocidad del sonido, etc.). La Comisión Oceanográfica Intergubernamental adoptó TEOS-10 en su 25.ª Asamblea, en junio de 2009, para reemplazar a EOS-80 como la descripción oficial de las propiedades del agua de mar y del hielo en las ciencias marinas.

Un cambio importante con respecto a la práctica anterior es que TEOS-10 usa la salinidad absoluta SA (fracción másica de sal en el agua de mar) en lugar de la salinidad práctica SP (que es esencialmente una medida de la conductividad del agua de mar) para describir el contenido de sal del agua de mar. Las salinidades oceánicas tienen ahora unidades de g/kg.

La salinidad absoluta (g/kg) es una unidad de concentración del SI. Las propiedades termodinámicas del agua de mar, como la densidad y la entalpía, se expresan ahora correctamente en función de la salinidad absoluta, y no en función de la conductividad del agua de mar. Como la composición del agua de mar varía en el espacio, la salinidad absoluta no es simplemente proporcional a la salinidad práctica; TEOS-10 contiene procedimientos para corregir estos efectos.

Puede encontrar más información sobre la biblioteca SIA en <http://www.teos-10.org/software.htm>.

#### Black-Oil

Cuando los fluidos fluyen desde un yacimiento de petróleo hasta la superficie, la presión y la temperatura disminuyen. Esto afecta al equilibrio gas/líquido y a las propiedades de las fases gaseosa y líquida. El modelo black-oil permite estimarlos a partir de un mínimo de datos de entrada.

El modelo black-oil emplea 2 pseudocomponentes:

1.  El petróleo, que normalmente se define como el petróleo producido, en condiciones de tanque de almacenamiento.

2.  El gas, que entonces se define como el gas producido en condiciones estándar atmosféricas.

La hipótesis básica del modelo es que el gas puede disolverse en la fase líquida de hidrocarburos, pero el petróleo no se disuelve en la fase gaseosa. Esto implica que se supone que la composición de la fase gaseosa es la misma a todas las presiones y temperaturas.

La hipótesis del modelo black-oil es razonable para mezclas de componentes pesados y livianos, como muchos petróleos de yacimiento. La hipótesis empeora para mezclas que contienen mucha cantidad de componentes intermedios (propano, butano), y es directamente engañosa para las mezclas de componentes livianos e intermedios que se encuentran típicamente en los yacimientos de condensado.

En DWSIM, un conjunto de modelos calcula las propiedades de un fluido black-oil para que se pueda usar en una simulación de procesos. Los fluidos black-oil se definen en DWSIM mediante un conjunto mínimo de propiedades:

- Gravedad específica del petróleo (SGo) en condiciones estándar

- Gravedad específica del gas (SGg) en condiciones estándar

- Relación gas-petróleo (GOR) en condiciones estándar

- Sedimentos básicos y agua (BSW) (%)

Los fluidos black-oil se definen y se crean con la herramienta **Creador de compuestos** (*Compound Creator*). Si se agregan varios fluidos black-oil a una simulación, se calcula un solo fluido (a partir de las propiedades black-oil promediadas), que se usa para calcular las condiciones de equilibrio y las propiedades de las fases de las corrientes.

El paquete de propiedades Black-Oil es un paquete simplificado para cálculos rápidos de procesos con los fluidos black-oil descritos arriba. Todas las propiedades que requieren las operaciones unitarias se calculan a partir del conjunto de cuatro propiedades básicas (SGo, SGg, GOR y BSW), de modo que los resultados de los cálculos no se pueden considerar precisos en ningún sentido. Pueden presentar errores de varios órdenes de magnitud cuando se comparan con datos reales.

Para simulaciones más exactas de fluidos de petróleo, use las herramientas de caracterización de petróleo disponibles en DWSIM junto con un modelo de ecuación de estado como Peng-Robinson o Soave-Redlich-Kwong.

#### CoolProp

CoolProp es una biblioteca de C++ que implementa ecuaciones de estado de fluidos puros y pseudopuros y propiedades de transporte para 114 componentes.

Actualmente, la biblioteca CoolProp proporciona datos termofísicos para 114 fluidos de trabajo puros y pseudopuros. Las fuentes bibliográficas de las propiedades termodinámicas y de transporte de cada fluido se resumen en una tabla de la información complementaria (Supporting Information) disponible en la referencia anterior.

Para el paquete de propiedades CoolProp, DWSIM implementa reglas de mezcla simples basadas en promedios por fracción másica para calcular la entalpía, la entropía, las capacidades caloríficas y la densidad de la mezcla (y, en consecuencia, el factor de compresibilidad). Para los cálculos de equilibrio, DWSIM requiere los valores de los coeficientes de fugacidad a la temperatura y la presión del sistema. En el paquete de propiedades CoolProp, las fases vapor y líquida se consideran ideales.

Puede encontrar más información sobre CoolProp en <http://www.coolprop.org>.

#### NRTL de electrolitos (eNRTL) {#sec:enrtl}

##### Descripción general {#descripción-general-48}

El modelo NRTL de electrolitos (eNRTL, *Electrolyte Non-Random Two-Liquid*) calcula coeficientes de actividad para soluciones acuosas de electrolitos dividiendo la energía de Gibbs de exceso en dos contribuciones aditivas :


<a id="eq:enrtl_split"></a>

\[
\ln\gamma_{i} = \ln\gamma_{i}^{\mathrm{LR}} + \ln\gamma_{i}^{\mathrm{SR}}\tag{1}
\]


donde el término de largo alcance (LR) representa las interacciones electrostáticas ion–ion mediante la ecuación de Pitzer–Debye–Hückel, y el término de corto alcance (SR) captura los efectos de composición local mediante el marco NRTL.

##### Término de largo alcance: Pitzer–Debye–Hückel

La fuerza iónica en base de fracción molar es


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i} z_{i}^{2}
\]


donde $x_{i}$ es la fracción molar y $z_{i}$ el número de carga de la especie $i$.

Para un *ion* $i$, la contribución de largo alcance es 


<a id="eq:pdh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{PDH}} = -A_{\varphi}\, z_{i}^{2}
    \left[
      \frac{\sqrt{I_{x}}}{1+\rho\sqrt{I_{x}}}
      + \frac{2}{\rho}\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]\tag{2}
\]


donde $\rho = 14.9$ Å es el parámetro de distancia de máxima aproximación (valor predeterminado).

Para un *solvente* $s$:


\[
\ln\gamma_{s}^{\mathrm{PDH}} =
    \frac{2\,A_{\varphi}\,M_{s}}{\rho^{3}}
    \left[
      1 + \rho\sqrt{I_{x}}
      - \frac{1}{1+\rho\sqrt{I_{x}}}
      - 2\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]
\]


con $M_{s} = 0.018015$ kg/mol para el agua.

El parámetro de Debye–Hückel $A_{\varphi}$ (mol$^{1/2}$ kg$^{-1/2}$) depende de la temperatura y de las propiedades del solvente:


\[
A_{\varphi} = \frac{1}{3}
    \left(\frac{2\pi N_{\mathrm{A}}\rho_{s}}{1000}\right)^{\!1/2}
    \left(\frac{e^{2}}{\varepsilon\, k_{\mathrm{B}}\, T}\right)^{\!3/2}
\]


donde $N_{\mathrm{A}}$ es el número de Avogadro, $\rho_{s}$ la densidad másica del solvente (kg/m$^{3}$), $e$ la carga elemental, $\varepsilon$ la constante dieléctrica, y $k_{\mathrm{B}}$ la constante de Boltzmann.

##### Término de corto alcance: NRTL de composición local

La contribución de corto alcance sigue la teoría de dos líquidos de Renon & Prausnitz , extendida a electrolitos por Chen & Evans . Se hacen dos supuestos clave: (1) electroneutralidad local alrededor de cada especie central, y (2) repulsión entre iones del mismo signo (los iones con carga idéntica no son vecinos inmediatos).

El elemento de la matriz $G$ de NRTL es


\[
G_{ij} = \exp\!\left(-\alpha\,\tau_{ij}\right)
\]


donde $\alpha = 0.2$ (valor predeterminado para los pares molécula–ion) es el parámetro de no aleatoriedad y $\tau_{ij}$ es el parámetro de energía de interacción binaria.

###### Parámetros agua–electrolito

Para una sola sal $\ce{C_{\nu+}A_{\nu-}}$ disuelta en agua, se requieren dos parámetros $\tau$ asimétricos: $\tau_{w,ca}$ (agua alrededor del par catión–anión) y $\tau_{ca,w}$ (par iónico alrededor del agua). La dependencia de la temperatura se expresa mediante la forma de Gibbs–Helmholtz de tres parámetros de Hossain, Bhattacharia y Chen :


<a id="eq:tau_T"></a>

\[
\tau_{ij}(T) = \Delta g_{ij}
                + \Delta h_{ij}\!\left(\frac{1}{T} - \frac{1}{T_\mathrm{ref}}\right)
                + \Delta c_{p,ij}\!\left(\frac{T_\mathrm{ref}-T}{T} + \ln\frac{T}{T_\mathrm{ref}}\right)\tag{3}
\]


con $T_\mathrm{ref} = 298.15$ K. $\tau_{ij}$, $\Delta g_{ij}$ y $\Delta c_{p,ij}$ son adimensionales; $\Delta h_{ij}$ tiene unidades de K. En $T = T_\mathrm{ref}$, la expresión se reduce a $\tau_{ij} = \Delta g_{ij}$, por lo que los coeficientes $\Delta g$ son numéricamente idénticos a los valores $\tau_{w,ca}$ y $\tau_{ca,w}$ a la temperatura de referencia.

###### Coeficiente de actividad de un solvente



\[
\ln\gamma_{m}^{\mathrm{SR}}
  = \sum_{c,a} \left(x_{c} + x_{a}\right)
    \left(
      \frac{x_{m}\,G_{m,c}\,\delta\tau_{m,c}}{D_{c}}
      +\frac{x_{m}\,G_{m,a}\,\delta\tau_{m,a}}{D_{a}}
    \right)
\]


donde $\delta\tau_{m,c} = \tau_{m,c} - \sum_{j} x_{j} G_{j,c}\tau_{j,c} / D_{c}$, $D_{c} = x_{m} G_{m,c} + x_{a} G_{a,c}$, y de forma análoga para el anión.

###### Coeficiente de actividad de un catión



\[
\ln\gamma_{c}^{\mathrm{SR}}
  = \sum_{m,a} \frac{G_{m,c}}{D}
    \left(\tau_{m,c} - \frac{\sum_{j} x_{j} G_{j,c}\tau_{j,c}}{D}\right),
  \qquad
  D = \sum_{m} x_{m} G_{m,c} + \sum_{a'} x_{a'} G_{a',c}
\]


La expresión para un anión es simétrica, con los papeles de cationes y aniones intercambiados.

##### Coeficiente de actividad iónico medio

El coeficiente de actividad iónico medio de la sal $\mathrm{C}_{\nu_{+}}\mathrm{A}_{\nu_{-}}$ es


\[
\ln\gamma_{\pm} =
    \frac{\nu_{+}\ln\gamma_{c} + \nu_{-}\ln\gamma_{a}}{\nu_{+} + \nu_{-}}
\]


##### Parámetros

| Símbolo | Descripción | Valor predeterminado |
|:---|:---|:---|
| $\alpha$ | Parámetro de no aleatoriedad (molécula–ion) | 0.2 |
| $\varepsilon$ | Constante dieléctrica del solvente | 78.54 |
| $\rho_{s}$ | Densidad másica del solvente (kg/m$^{3}$) | 997.0 |
| $\rho$ | Parámetro de máxima aproximación de Pitzer–DH (Å) | 14.9 |
| $\tau_{w,ca}$ | Parámetro de energía agua–electrolito | ajustado |
| $\tau_{ca,w}$ | Parámetro de energía electrolito–agua | ajustado |
| $\Delta g_{ij}$ | Coeficiente de energía de Gibbs de $\tau_{ij}(T)$ | ajustado |
| $\Delta h_{ij}$ | Coeficiente entálpico de $\tau_{ij}(T)$ (K) | ajustado |
| $\Delta c_{p,ij}$ | Coeficiente de capacidad calorífica de $\tau_{ij}(T)$ | ajustado |
| $T_\mathrm{ref}$ | Temperatura de referencia para $\tau_{ij}(T)$ | 298.15 K |

Parámetros del modelo eNRTL

##### Rango de validez y validación {#sec:enrtl_validity}

| Propiedad | Rango recomendado |
|:---|:---|
| Temperatura | 273–473 K (0–200 $^{\circ}$C) para el conjunto de parámetros base |
| Fuerza iónica | 0–6 mol/kg para las sales ajustadas; hasta la saturación cuando está validado |
| Presión | 1–500 bar (sin parámetros explícitos de presión; usa vapor de gas ideal) |
| Solvente | Solo agua (la extensión a solventes mixtos no está implementada) |
| Equilibrios ácido–base | Se tratan mediante reacciones de equilibrio definidas en el diagrama de flujo |

Envolvente de operación recomendada de eNRTL

###### Base de datos de parámetros

La implementación de eNRTL de DWSIM incluye el archivo JSON de parámetros `enrtl_parameters.json`, que contiene **137 pares agua–electrolito $\tau$**: 45 del ajuste original de Chen & Evans  (NaCl, KCl, LiCl, HCl, NaBr, KBr, NaI, NaOH, KOH, NaNO$_3$, KNO$_3$, NH$_4$Cl, Na$_2$SO$_4$, K$_2$SO$_4$, CaCl$_2$, MgCl$_2$, BaCl$_2$, MgSO$_4$, CaSO$_4$, H$_2$SO$_4$, más 25 pares adicionales 1–1, 1–2, 2–1 y 3–1) y 92 entradas ajustadas automáticamente, derivadas de los parámetros de Pitzer de sal única de Kim & Frederick  (haluros de metales de transición, percloratos, nitratos, sulfatos y algunas sales oxoaniónicas 1–1). La dependencia de la temperatura se codifica con la forma de tres parámetros de la Ec. [3](#eq:tau_T) cuando hay datos calorimétricos medidos disponibles; en caso contrario, los coeficientes $\Delta h$ y $\Delta c_{p}$ toman el valor cero por defecto.

###### Campos de aplicación

- **Química del agua de enfriamiento y del agua de proceso:** soluciones diluidas de electrolitos mixtos para el análisis de pH, conductividad y precursores de corrosión.

- **Manejo de salmueras y procesos geotérmicos:** corrientes concentradas de cloruros y sulfatos de Na/K/Ca/Mg hasta el límite de validez de $\sim$<!-- -->6 mol/kg.

- **Tratamiento de gases ácidos con electrolitos fuertes:** sistemas de aguas ácidas y de amoníaco–carbonato en los que se agregan reacciones de disociación al conjunto de reacciones del diagrama de flujo.

- **Cristalización de sales:** diagramas de flujo de cristalización fraccionada acoplados con el solver de equilibrio, que exponen reacciones de precipitación $\Delta G^{\circ}$.

###### Validación frente a $\gamma_{\pm}$ experimental

Para las sales del conjunto `water_electrolyte_pairs`, la implementación reproduce las correlaciones publicadas de Chen–Evans dentro de la precisión numérica. Para el subconjunto de Kim–Frederick ajustado automáticamente, los residuos frente a los datos isopiésticos / de FEM de Robinson & Stokes  en los que se basa son típicamente $\chi^{2} < 10^{-2}$ entre $m = 0.05\,m_{\max}$ y $0.95\,m_{\max}$ (donde $m_{\max}$ es la molalidad de saturación documentada de cada sal), y las desviaciones de peor caso se limitan a la cola de $m$ alto de los sistemas con fuerte asociación iónica (en particular FeCl$_3$, ZnBr$_2$, ZnI$_2$).

###### Respaldo de Pitzer para pares sin parámetros

Cuando una sal que aparece en tiempo de ejecución no tiene una entrada $\tau$ en `enrtl_parameters.json`, pero hay un conjunto de parámetros de Pitzer de sal única disponible en el archivo complementario `pitzer_parameters.json` (véase la Sección [Base de datos de parámetros de Pitzer de sal única (`pitzer_parameters.json`)](#sec:pitzer_database)), el paquete de propiedades emite una advertencia en el registro del diagrama de flujo que identifica el par e informa los valores de Pitzer $\beta^{0}$, $\beta^{1}$, $C^{\varphi}$ disponibles. Por lo demás, el par desconocido contribuye con $\tau = 0$ al término de corto alcance (contribución residual ideal; entonces solo está activo el término de largo alcance de Pitzer–Debye–Hückel).

#### UNIQUAC extendido {#sec:exuniquac}

##### Descripción general {#descripción-general-49}

El modelo UNIQUAC extendido (*Extended UNIQUAC*) de Thomsen et al.  calcula coeficientes de actividad para el agua y las especies iónicas en soluciones acuosas de electrolitos. Agrega un término electrostático de Debye–Hückel extendido a la expresión UNIQUAC estándar :


<a id="eq:uniquac_split"></a>

\[
\ln\gamma_{i} =
    \ln\gamma_{i}^{\mathrm{comb}}
    + \ln\gamma_{i}^{\mathrm{res}}
    + \ln\gamma_{i}^{\mathrm{DH}}\tag{4}
\]


##### Término combinatorio

El término combinatorio (entrópico) tiene la forma UNIQUAC estándar:


\[
\ln\gamma_{i}^{\mathrm{comb}}
  = \ln\frac{\Phi_{i}}{x_{i}}
    + 1 - \frac{\Phi_{i}}{x_{i}}
    - \frac{Z}{2}\,q_{i}
      \left[\ln\frac{\Theta_{i}}{\Phi_{i}} + 1 - \frac{\Theta_{i}}{\Phi_{i}}\right]
\]


donde $Z = 10$ es el número de coordinación de la red,


\[
\Phi_{i} = \frac{r_{i}\,x_{i}}{\displaystyle\sum_{j} r_{j}\,x_{j}},
  \qquad
  \Theta_{i} = \frac{q_{i}\,x_{i}}{\displaystyle\sum_{j} q_{j}\,x_{j}}
\]


y $r_{i}$, $q_{i}$ son los parámetros UNIQUAC de volumen y de área superficial, respectivamente.

###### Corrección de dilución infinita para iones

Los iones usan la convención de referencia asimétrica (McInnes). El término combinatorio a dilución infinita se evalúa en $x_{\mathrm{w}} = 1$:


\[
\ln\gamma_{i}^{\mathrm{comb},\infty}
  = \ln\frac{r_{i}}{r_{\mathrm{w}}}
    + 1 - \frac{r_{i}}{r_{\mathrm{w}}}
    - \frac{Z}{2}\,q_{i}
      \left[
        \ln\frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
        + 1 - \frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
      \right]
\]


##### Término residual

El término residual (entálpico) es


\[
\ln\gamma_{i}^{\mathrm{res}} = q_{i}
    \left[
      1 - \ln\!\left(\sum_{j}\Theta_{j}\,\psi_{ji}\right)
        - \sum_{j}\frac{\Theta_{j}\,\psi_{ij}}{\sum_{k}\Theta_{k}\,\psi_{kj}}
    \right]
\]


donde el parámetro de interacción de segmentos de UNIQUAC es


\[
\psi_{ji}(T) = \exp\!\left(-\frac{u_{ji}(T) - u_{ii}(T)}{T}\right)
\]


con una dependencia lineal de la temperatura de las energías de interacción:


<a id="eq:uT"></a>

\[
u_{ij}(T) = u_{ij}^{0} + u_{ij}^{T}\,(T - 298.15)\tag{5}
\]


La misma corrección de dilución infinita se aplica a los iones: $\ln\gamma_{i}^{\mathrm{res},*} =
 \ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}$.

##### Término electrostático de Debye–Hückel

Según la formulación de Debye–Hückel extendida de Sander et al. , la contribución electrostática es:

Para un *ion* $i$:


<a id="eq:dh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{DH}}
  = -\frac{A(T)\,z_{i}^{2}\,\sqrt{I_{x}}}{1 + b\sqrt{I_{x}}}\tag{6}
\]


Para el *agua*:


<a id="eq:dh_water"></a>

\[
\ln\gamma_{\mathrm{w}}^{\mathrm{DH}}
  = \frac{2\,A(T)\,M_{\mathrm{w}}}{b^{3}}
    \left[
      1 + b\sqrt{I_{x}}
      - \frac{1}{1+b\sqrt{I_{x}}}
      - 2\ln\!\left(1+b\sqrt{I_{x}}\right)
    \right]\tag{7}
\]


donde $b = 1.5$ (kg/mol)$^{1/2}$ y $M_{\mathrm{w}} = 0.018015$ kg/mol.

El parámetro de Debye–Hückel $A(T)$ se obtiene del ajuste polinomial válido de 240 K a 540 K :


<a id="eq:A_T"></a>

\[
A(T) = 1.131 + 1.335\times10^{-3}(T-273.15) + 1.164\times10^{-5}(T-273.15)^{2}\tag{8}
\]


La fuerza iónica en fracción molar es


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i}\,z_{i}^{2}
\]


##### Convención de referencia para iones

Para las especies iónicas, el coeficiente de actividad total usa la normalización asimétrica (de dilución infinita):


\[
\ln\gamma_{i}^{*} =
    \bigl(\ln\gamma_{i}^{\mathrm{comb}} - \ln\gamma_{i}^{\mathrm{comb},\infty}\bigr)
    + \bigl(\ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}\bigr)
    + \ln\gamma_{i}^{\mathrm{DH}}
\]


El agua usa la convención simétrica (de Raoult): $\ln\gamma_{\mathrm{w}} =
 \ln\gamma_{\mathrm{w}}^{\mathrm{comb}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{res}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{DH}}$.

##### Parámetros

| Símbolo | Descripción | Valor predeterminado / fuente |
|:---|:---|:---|
| $Z$ | Número de coordinación | 10 |
| $r_{i}$ | Parámetro de volumen de UNIQUAC | Thomsen (1997) |
| $q_{i}$ | Parámetro de área superficial de UNIQUAC | Thomsen (1997) |
| $u_{ij}^{0}$ | Energía de interacción base (K) | ajustado |
| $u_{ij}^{T}$ | Coeficiente de temperatura de $u_{ij}$ | ajustado |
| $b$ | Parámetro $b$ de Debye–Hückel (kg/mol)$^{1/2}$ | 1.5 |
| $A_{0},A_{1},A_{2}$ | Coeficientes polinomiales de $A(T)$ | Ec. [8](#eq:A_T) |

Parámetros del modelo UNIQUAC extendido

##### Rango de validez y validación {#sec:exuniquac_validity}

| Propiedad | Rango recomendado |
|:---|:---|
| Temperatura | 273–473 K (0–200 $^{\circ}$C) para el conjunto base de Thomsen 1997 |
|  | hasta 523 K (250 $^{\circ}$C) para los sistemas cubiertos por García 2005–2006 |
| Fuerza iónica | 0–6 mol/kg para el conjunto base de 12 iones |
|  | 0–3 mol/kg para metales de transición (cuando se agregan a partir de Hashemi 2017) |
| Presión | 1–1000 bar ($K_{sp}$ dependiente de la presión según García 2006, Tabla 5) |
| Solventes | agua + metanol + etanol + 1-/2-propanol + 1-/2-butanol |
|  | \+ i-/t-butanol + MEA + MDEA |

Envolvente de operación recomendada de UNIQUAC extendido

###### Alcance de la base de datos de parámetros

El archivo JSON de parámetros que se distribuye, `ExtendedUNIQUAC_Parameters.json`, contiene:

- **31 especies con valores $r,q$ completos:** el conjunto base de 12 iones de Thomsen 1997 (H$_2$O, H$^{+}$, Na$^{+}$, K$^{+}$, NH$_4^{+}$, Cl$^{-}$, SO$_4^{2-}$, HSO$_4^{-}$, NO$_3^{-}$, OH$^{-}$, CO$_3^{2-}$, HCO$_3^{-}$, S$_2$O$_8^{2-}$); la extensión de alcalinotérreos Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Mg$^{2+}$ (García 2005, 2006); Cs$^{+}$ (Pereda 2000); los siete alcoholes metanol, etanol, 1-/2-propanol y 1-/2-/i-/t-butanol (Thomsen 2004B ); CO$_2$(aq) y H$_2$NCOO$^{-}$ (Faramarzi 2009 ); y las cinco especies de alcanolaminas MEA, MEAH$^{+}$, carbamato de MEA, MDEA y MDEAH$^{+}$.

- **$\sim$<!-- -->120 parámetros de interacción binaria** ($u_{ij}^{0},
          u_{ij}^{T}$): términos catión–anión, catión–neutro, anión–neutro, ion–solvente y de autointeracción, que cubren las combinaciones de especies realmente ajustadas en las publicaciones de origen.

- **Parámetros de dependencia de la presión** ($\alpha$, $\beta$ en $\ln K_{sp}(P)/K_{sp}(P_{0}) = \alpha\,(P{-}P_{0}) +
          \beta\,(P{-}P_{0})^{2}$) para BaSO$_4$, SrSO$_4$, CaSO$_4$, CaSO$_4{\cdot}2$H$_2$O, NaCl y CaCO$_3$, de García 2006, Tabla 5.

- **Datos termodinámicos de estado estándar** ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}(T)$) para cada especie, coherentes con las tablas NBS originales de Wagman .

###### Campos de aplicación

- **Predicción de incrustaciones geotérmicas:** índices de saturación de CaSO$_4$, BaSO$_4$, SrSO$_4$, CaCO$_3$ y MgCO$_3$ en aguas producidas a las condiciones $T,P$ de campo (García 2005, 2006).

- **Cristalización industrial:** cristalización fraccionada de Na$_2$SO$_4{\cdot}10$H$_2$O, K$_2$SO$_4$, NaHCO$_3$ y otros hidratos de Thomsen 1997 con un equilibrio sólido–líquido–vapor riguroso.

- **Procesos de sales con solventes mixtos:** sistemas metanol-, etanol- y butanol-agua-sal para la cristalización por desplazamiento de solvente (Iliuta 2000 , Thomsen 2004B ).

- **Captura de CO$_2$ poscombustión:** modelado de absorbedores y regeneradores con MEA y MDEA acuosas, con especiación explícita del carbamato de MEA (Faramarzi 2009 ).

- **Tratamiento de gases ácidos con mezclas de aminas:** mezclas MEA–MDEA para la remoción selectiva de H$_2$S/CO$_2$.

###### Validación cruzada frente a las fuentes primarias

El conjunto de parámetros distribuido se ha verificado línea por línea frente a las publicaciones originales: los valores $r,q$ del conjunto base de 12 iones coinciden literalmente con la Tabla 1 de la tesis de Thomsen 1997 (p. ej. $r_{\mathrm{Na^{+}}} = 1.4034$, $q_{\mathrm{Cl^{-}}} = 10.197$); los valores $u_{ij}^{0}$ reproducen las Tablas 2 y 3 de la tesis con todos los decimales que se muestran (p. ej. $u^{0}(\mathrm{H_2O,Na^{+}}) = 733.286$, $u^{0}(\mathrm{Na^{+},Cl^{-}}) = 1443.23$); las extensiones de alcoholes y alcanolaminas coinciden con Thomsen 2004B y Faramarzi 2009 dentro del redondeo.

###### Advertencia sobre la convención: metales de transición

Para Fe$^{2+/3+}$, Cu$^{2+}$, Zn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Mn$^{2+}$, Cd$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$ y cationes de metales pesados similares, el JSON **no** contiene parámetros en la convención de Thomsen (los únicos ajustes de UNIQUAC extendido publicados para estas especies están en Hashemi 2017 , que usa una convención de H$^{+}$ no estándar, incompatible con el resto del conjunto de parámetros). En tiempo de ejecución, los valores $u_{ij}$ que faltan toman el valor cero, por lo que los metales de transición contribuyen solo mediante el término de largo alcance de Pitzer–Debye–Hückel y el respaldo combinatorio $r{=}q{=}1$. Para estos iones, use en su lugar el modelo eNRTL, en el que están disponibles los valores $\tau$ derivados de Pitzer.

#### Agua ácida (modelo de Edwards) {#sec:sourwater}

##### Descripción general {#descripción-general-50}

El modelo Agua ácida (*Sour Water*) se basa en el marco de equilibrio líquido–vapor basado en fugacidades de Edwards, Maurer, Newman y Prausnitz . Está orientado a sistemas acuosos que contienen $\ce{H2S}$, $\ce{NH3}$, $\ce{CO2}$ y $\ce{HCN}$ disueltos en agua. Los coeficientes de actividad de las especies moleculares disueltas se calculan mediante una expresión simplificada de Margules–Pitzer. El paquete encuentra los cinco compuestos por su nombre (`Water`, `Hydrogen sulfide`, `Ammonia`, `Carbon dioxide`, `Hydrogen cyanide`); una corriente puede contener cualquier subconjunto de ellos, en cualquier orden, junto con otros compuestos.

##### Equilibrio líquido–vapor

La relación de equilibrio líquido–vapor para cada especie molecular volátil es


<a id="eq:sw_vle"></a>

\[
p_{i} = H_{i}(T)\,c_{i}\,\gamma_{i}\tag{9}
\]


donde $H_{i}(T)$ es la constante de Henry (Pa$\cdot$m$^{3}$/mol), $c_{i}$ (mol/m$^{3}$) la concentración de la forma molecular (no disociada) de la especie, y $\gamma_{i}$ el coeficiente de actividad. La concentración total se obtiene de las fracciones molares del líquido como $55\,500\,x_{i}/x_{w}$ mol/m$^{3}$ (solución diluida), y la forma molecular es la fracción $\alpha_{0}$ de ella que da el modelo de especiación descrito más abajo. El agua sigue su presión de vapor.

##### Coeficientes de actividad

Según Edwards et al. , el coeficiente de actividad de cada especie molecular disuelta depende de la fuerza iónica a través de una expresión de Pitzer simplificada:


<a id="eq:beta_I"></a>

\[
\ln\gamma_{i} = \beta_{i}\,I\tag{10}
\]


donde $I$ (mol/kg) es la fuerza iónica y $\beta_{i}$ es un parámetro empírico de interacción molécula–ion. Los valores de Edwards et al.  se presentan en la Tabla [1](#tab:beta).



<a id="tab:beta"></a>



| Especie      | $\beta_{i}$ |
|:-------------|:-------------:|
| $\ce{H2S}$ |  $-0.324$   |
| $\ce{NH3}$ |  $-0.190$   |
| $\ce{CO2}$ |  $-0.292$   |
| $\ce{HCN}$ |  $-0.160$   |

Tabla 1: Parámetros de interacción molécula–ion $\beta_{i}$ (kg/mol)



##### Fuerza iónica

La fuerza iónica en la fase líquida es


<a id="eq:ionic_strength"></a>

\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}\tag{11}
\]


donde la suma abarca todas las especies iónicas. Para el sistema de agua ácida ($\ce{HS-}$, $\ce{S^{2-}}$, $\ce{NH4+}$, $\ce{HCO3-}$, $\ce{CO3^{2-}}$, $\ce{CN-}$, $\ce{H+}$, $\ce{OH-}$):


\[
I = \tfrac{1}{2}\!\left(
      c_{\ce{HS-}}
    + 4\,c_{\ce{S^{2-}}}
    + c_{\ce{NH4+}}
    + c_{\ce{HCO3-}}
    + 4\,c_{\ce{CO3^{2-}}}
    + c_{\ce{CN-}}
    + c_{\ce{H+}}
    + c_{\ce{OH-}}
  \right)
\]


##### Modelo de especiación

Las concentraciones iónicas se calculan a partir de las concentraciones totales de gas disuelto y del pH de la solución mediante fracciones de disociación. Con $h = 10^{-\mathrm{pH}}$ mol/L:

###### Sistema $\ce{H2S}$:



\[
\alpha_{0}^{\ce{H2S}} = \frac{1}{D_{\ce{H2S}}},
  \quad
  \alpha_{1}^{\ce{H2S}} = \frac{K_{a1}/h}{D_{\ce{H2S}}},
  \quad
  \alpha_{2}^{\ce{H2S}} = \frac{K_{a1}\,K_{a2}/h^{2}}{D_{\ce{H2S}}}
\]


con $D_{\ce{H2S}} = 1 + K_{a1}/h + K_{a1}\,K_{a2}/h^{2}$. Se aplican expresiones análogas a los sistemas $\ce{CO2}$ y $\ce{HCN}$.

###### Sistema $\ce{NH3}$:



\[
\alpha_{\ce{NH3}} = \frac{1}{1 + h/K_{a}^{\ce{NH4+}}},
  \qquad
  \alpha_{\ce{NH4+}} = \frac{h/K_{a}^{\ce{NH4+}}}{1 + h/K_{a}^{\ce{NH4+}}}
\]


##### Dependencia de la temperatura de las constantes de equilibrio

Todas las constantes de equilibrio se corrigen por temperatura mediante la ecuación de van’t Hoff:


\[
K(T) = K_{25}\exp\!\left[
    -\frac{\Delta H_{\mathrm{rxn}}}{R}
    \left(\frac{1}{T} - \frac{1}{298.15}\right)
  \right]
\]


La Tabla [2](#tab:sw_keq) presenta las constantes de referencia, de Edwards et al. , y las entalpías de reacción con sus fuentes.



<a id="tab:sw_keq"></a>



| Reacción | $K_{25}$ | $\Delta H_{\mathrm{rxn}}$ (J/mol) | Fuente de $\Delta H_{\mathrm{rxn}}$ |
|:---|:---|:---|:---|
| $\ce{H2S <=> H+ + HS-}$ | $1.02\times10^{-7}$ | $+22{,}100$ |  |
| $\ce{HS- <=> H+ + S^{2-}}$ | $1.30\times10^{-14}$ | $+50{,}600$ |  |
| $\ce{NH3 + H2O <=> NH4+ + OH-}$ | $1.80\times10^{-5}$ | $+3{,}860$ |  |
| $\ce{CO2 + H2O <=> H+ + HCO3-}$ | $4.30\times10^{-7}$ | $+9{,}150$ |  |
| $\ce{HCO3- <=> H+ + CO3^{2-}}$ | $4.70\times10^{-11}$ | $+14{,}900$ |  |
| $\ce{HCN <=> H+ + CN-}$ | $6.20\times10^{-10}$ | $+43{,}500$ |  |
| $\ce{H2O <=> H+ + OH-}$ | $1.01\times10^{-14}$ | $+55{,}800$ |  |

Tabla 2: Constantes de equilibrio y entalpías de reacción a 25 °C



La entalpía de $\ce{NH3}$ es $\Delta H(K_{w}) - \Delta H(\ce{NH4+ <=> NH3 + H+})
= 55.81 - 51.95$ kJ/mol: $K_{b}$ crece en un factor de aproximadamente 1.2 entre 25 y 100 °C.

Las constantes de Henry siguen $H_{i}(T) = H_{i,25}\exp\!\left[-C_{H,i}\left(1/T - 1/298.15\right)\right]$, con los valores de la Tabla [3](#tab:sw_henry). La $H_{25}$ de $\ce{H2S}$ y de $\ce{CO2}$ proviene de sus solubilidades a 25 °C y 1 atm (0.10 y 0.034 mol/L).



<a id="tab:sw_henry"></a>



| Especie | $H_{25}$ (Pa$\cdot$m$^{3}$/mol) | $C_{H}$ (K) | Fuente |
|:---|:---|:---|:---|
| $\ce{H2S}$ | $1013$ | 2100 | solubilidad; $C_{H}$ |
| $\ce{NH3}$ | $1.76$ | 4100 | ; $C_{H}$ |
| $\ce{CO2}$ | $2980$ | 2400 | solubilidad; $C_{H}$ |
| $\ce{HCN}$ | $8.4$ | 5000 | ; $C_{H}$ |

Tabla 3: Constantes de Henry a 25 °C para el modelo de agua ácida



##### Cálculos de flash

Los valores $K$ dependen de la composición del líquido a través de la especiación, por lo que las rutinas de flash del paquete tienen en cuenta esa dependencia:

- **Flash PT:** sustitución sucesiva sobre los valores $K$ con la ecuación de Rachford–Rice. Las pruebas de fase única usan el líquido con el que cada fase estaría en equilibrio: la propia alimentación en el punto de burbuja y el líquido incipiente $z/K$ en el punto de rocío.

- **Puntos de burbuja y de rocío:** raíces de $\sum_{i} z_{i}K_{i}(\boldsymbol{z}) = 1$ y $\sum_{i} z_{i}/K_{i}(\boldsymbol{x}_{\mathrm{dew}}) = 1$, donde el líquido incipiente $\boldsymbol{x}_{\mathrm{dew}}$ se encuentra por sustitución sucesiva. Ambas sumas son monótonas en $T$ y en $\ln P$; cada raíz se acota a partir de la estimación inicial y se obtiene por bisección.

- **Flashes PV y TV:** para una fracción de vapor entre 0 y 1, la temperatura (o la presión) se obtiene por bisección entre los puntos de burbuja y de rocío sobre la fracción de vapor de flashes PT.

Para una alimentación de despojador con 0.6 mol/kg de $\ce{NH3}$ y 0.45 mol/kg de $\ce{H2S}$, la presión de burbuja a 40 °C es 0.22 bar y la temperatura de burbuja a 1 atm es 72 °C.

#### Convención de fugacidad de la fase vapor {#sec:vapor_fugacity_mode}

Todos los paquetes de propiedades de electrolitos heredan el ajuste `VaporPhaseFugacityCalculationMode` de la clase base `PropertyPackage` del núcleo de DWSIM. Hay dos modos disponibles:

| Modo | $\varphi_{i}^{V}(T,P,\boldsymbol{y})$ | Rango de presión recomendado |
|:---|:---|:---|
| `Ideal` (predeterminado) | $1$ para las especies que no son iones, $10^{10}$ para iones/sales | $\lesssim 10$ bar |
| `PengRobinson` | evaluado mediante la EOS `ThermoPlugs.PR` | hasta $\sim$<!-- -->200 bar |

Opciones del coeficiente de fugacidad de la fase vapor

##### Comportamiento del modo según el paquete

| Paquete de propiedades | Comportamiento de la fugacidad del vapor |
|:---|:---|
| NRTL de electrolitos (*Electrolyte NRTL*) | Alterna entre Ideal y PR mediante el auxiliar |
| UNIQUAC extendido (*Extended UNIQUAC*) | Alterna entre Ideal y PR mediante el auxiliar |
| Agua ácida (*Sour Water*) (Edwards) | Alterna entre Ideal y PR mediante el auxiliar |
| H$_2$O–HCl (Pitzer) | Alterna entre Ideal y PR mediante el auxiliar |
|  | \+ corrección de Poynting sobre $p_{\mathrm{HCl}}$ independientemente del modo |
| Glicol (TEG/MEG/DEG) | Hereda el despacho `ActivityCoefficientPropertyPackage` de la clase base (PR por defecto) |
| Captura de CO$_2$ | EOS de Peng–Robinson (siempre gas real) |
| Almacenamiento de CO$_2$ | EOS de Peng–Robinson con $k_{ij}(\ce{CO2}\text{--}\ce{H2O}) = 0.193$ (siempre gas real) |

Cómo respeta cada PP de electrolitos el modo de fugacidad del vapor

###### Cuándo cambiar de modo

El modo `Ideal` predeterminado es adecuado para la gran mayoría de las aplicaciones con electrolitos, en las que la fase vapor contiene vapor de agua y trazas de gases ácidos disueltos ($\ce{CO2}$, $\ce{H2S}$, $\ce{HCl}$, $\ce{NH3}$) a una presión total cercana a la atmosférica. Se recomienda cambiar a `PengRobinson` cuando:

- La presión total supera $\sim$<!-- -->30 bar (tratamiento de gas ácido, química de cabeza de pozo geotérmico, inyección en aguas profundas).

- El vapor contiene una fracción molar considerable de CO$_2$, N$_2$, metano u otros gases cuya desviación de la idealidad no es despreciable.

- La validación cruzada con mediciones del proceso a alta presión muestra que la suposición de gas ideal subestima el reparto de los gases ácidos hacia la fase gas en más de $\sim$<!-- -->5 %.

El ajuste se muestra en la pestaña estándar de configuración del PP (el editor multiplataforma usa `EditPP.PopulateCrossPlatformEditor`); se guarda en el XML del diagrama de flujo mediante el método heredado `SaveData`, bajo el elemento `<VaporPhaseFugacityCalculationMode>`.

###### Nota de implementación

El auxiliar compartido `DWSIM.Extensions.PropertyPackages.Electrolytes.PropertyPackages.VaporFugacityHelper.Calculate` encapsula el despacho: cuando el modo es `Ideal`, devuelve $\varphi = 1$; cuando el modo es `PengRobinson`, crea una instancia de `DWSIM.Thermodynamics.PropertyPackages.ThermoPlugs.PR` y llama a su rutina `CalcLnFug` con los arreglos $T_{c}$, $P_{c}$, $\omega$ y $k_{ij}$ del paquete de propiedades. Los iones y las sales siempre reciben un valor centinela $10^{10}$ independientemente del modo, lo que basta para excluirlos de la fase vapor en cualquier algoritmo de flash estándar.

#### Entalpía y capacidad calorífica de exceso {#sec:gE_deriv}

Los tres modelos de coeficientes de actividad (eNRTL, UNIQUAC extendido (*Extended UNIQUAC*) y el modelo de Edwards) implementan una interfaz común y proporcionan propiedades de exceso derivadas mediante diferenciación numérica.

La entalpía molar de exceso se obtiene de la ecuación de Gibbs–Helmholtz:


\[
H^{\mathrm{E}} = -RT^{2} \sum_{i} x_{i}\,\frac{\partial\ln\gamma_{i}}{\partial T}
  \approx -RT^{2} \sum_{i} x_{i}\,
    \frac{\gamma_{i}(T+\varepsilon) - \gamma_{i}(T)}{\varepsilon}
\]


y la capacidad calorífica molar de exceso, mediante una segunda diferenciación numérica:


\[
C_{p}^{\mathrm{E}} = \frac{\partial H^{\mathrm{E}}}{\partial T}
  \approx \frac{H^{\mathrm{E}}(T+\varepsilon) - H^{\mathrm{E}}(T)}{\varepsilon}
\]


con $\varepsilon = 0.001$ K en ambos casos.

#### Propiedades de transporte de la fase acuosa {#sec:transport}

Los iones disueltos modifican las propiedades de transporte del solvente acuoso. Las siguientes correlaciones aditivas por ion se aplican como factores de corrección multiplicativos a la viscosidad y a la conductividad térmica del solvente sin iones: las reglas de mezcla subyacentes (`AUX_LIQVISCm` y `AUX_CONDTL`) evaluadas sobre los compuestos que no son iones ni sales (el agua y los solutos moleculares), con sus fracciones renormalizadas. Un líquido sin iones conserva los valores de las reglas de mezcla.

##### Viscosidad: ecuación de Jones–Dole {#sec:jones_dole}

La ecuación de Jones–Dole , con la extensión de Kaminsky , relaciona la viscosidad de una solución de electrolitos con el valor del solvente puro $\eta_{0}$:


<a id="eq:jones_dole"></a>

\[
\frac{\eta}{\eta_{0}}
  = 1
    + A\sqrt{I}
    + \sum_{i} B_{i}(T)\,c_{i}
    + D\,c^{2}\tag{12}
\]


donde $I$ (mol/L) es la fuerza iónica, $c_{i}$ (mol/L) la concentración molar del ion $i$, $c = \tfrac{1}{2}\sum_{i} c_{i}$ la concentración del electrolito (la concentración de sal de un electrolito 1:1), $A$ el coeficiente electrostático de Falkenhagen, $B_{i}$ el *coeficiente B* de Jones–Dole específico del ion, y $D$ el coeficiente cuadrático empírico de Kaminsky. Para NaCl 1 mol/kg a 25 °C, el paquete da 0.979 mPa$\cdot$s, frente a 0.974 mPa$\cdot$s medidos.

###### Coeficiente de Falkenhagen

Se usa una expresión aproximada dependiente de la temperatura: $A \approx 0.005\sqrt{298.15/T}$. Para electrolitos 1:1 típicos a 25 °C, el término $A\sqrt{I}$ contribuye con menos del 0.5% y solo es significativo a concentraciones muy bajas .

###### Coeficiente de Kaminsky

Se usa un promedio global $D = 0.007$ L$^{2}$/mol$^{2}$ para todos los electrolitos. Este término cuadrático se vuelve relevante por encima de $\sim\!1$ mol/L de electrolito.

###### Coeficientes B

El coeficiente $B$ de Jones–Dole es específico de cada ion e indica si el ion es un *formador de estructura* ($B > 0$, aumenta la viscosidad) o un *disruptor de estructura* ($B < 0$, disminuye la viscosidad) con respecto a la red de puentes de hidrógeno del agua. $B$ tiene una dependencia lineal suave de la temperatura :


\[
B_{i}(T) = B_{i}^{25} + \frac{dB_{i}}{dT}\,(T - 298.15)
\]


La Tabla [4](#tab:jones_dole_B) presenta valores representativos de Marcus  y de Jenkins & Marcus .



<a id="tab:jones_dole_B"></a>



| Catión           | $B^{25}$ | Anión             | $B^{25}$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      |  $0.068$ | $\ce{Cl-}$      | $-0.007$ |
| $\ce{Li+}$     |  $0.150$ | $\ce{OH-}$      |  $0.112$ |
| $\ce{Na+}$     |  $0.086$ | $\ce{F-}$       |  $0.107$ |
| $\ce{K+}$      | $-0.007$ | $\ce{Br-}$      | $-0.032$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       | $-0.068$ |
| $\ce{Ca^{2+}}$ |  $0.285$ | $\ce{HCO3-}$    |  $0.032$ |
| $\ce{Mg^{2+}}$ |  $0.385$ | $\ce{CO3^{2-}}$ |  $0.294$ |
| $\ce{Ba^{2+}}$ |  $0.220$ | $\ce{SO4^{2-}}$ |  $0.208$ |
| $\ce{Fe^{2+}}$ |  $0.428$ | $\ce{HS-}$      |  $0.030$ |
| $\ce{Al^{3+}}$ |  $0.744$ | $\ce{NO3-}$     | $-0.046$ |
| $\ce{Fe^{3+}}$ |  $0.690$ | $\ce{CN-}$      |  $0.030$ |

Tabla 4: Coeficientes $B$ de Jones–Dole a 25 °C (L/mol)



###### Implementación

Para los paquetes de propiedades eNRTL y UNIQUAC extendido (*Extended UNIQUAC*), que llevan especies iónicas explícitas en la corriente de materia, el factor de corrección se calcula directamente a partir de la composición de la fase. Para el paquete Agua ácida (*Sour Water*), que incorpora la especiación en valores $K$ modificados, las concentraciones iónicas se obtienen primero de su modelo de especiación (Sección [Agua ácida (modelo de Edwards)](#sec:sourwater)) y luego se introducen en la Ec. [12](#eq:jones_dole).

La corrección se limita al rango $[0.5,\;5.0]$ para evitar la extrapolación más allá del rango de concentraciones válido de la correlación.

##### Conductividad térmica: ecuación de Riedel {#sec:riedel}

La ecuación de Riedel  proporciona una corrección análoga, aditiva por ion, para la conductividad térmica de las soluciones acuosas de electrolitos:


<a id="eq:riedel"></a>

\[
\frac{\lambda}{\lambda_{0}}
  = 1 - \sum_{i} \alpha_{i}\,c_{i}\tag{13}
\]


donde $\lambda_{0}$ es la conductividad térmica del solvente sin iones y $\alpha_{i}$ (L/mol) es el coeficiente de disminución de la conductividad térmica específico del ion. Para NaCl 1 mol/kg a 25 °C, el paquete da 0.604 W/(m$\cdot$K).

La mayoría de los iones *disminuyen* la conductividad térmica ($\alpha > 0$) porque alteran la red de puentes de hidrógeno que hace del agua un conductor térmico inusualmente eficiente. Las excepciones notables son $\ce{H+}$ y $\ce{OH-}$ ($\alpha < 0$), que *aumentan* $\lambda$ mediante el mecanismo de salto de protones de Grotthuss .

La Tabla [5](#tab:riedel_alpha) presenta valores representativos de $\alpha$ recopilados de Horvath .



<a id="tab:riedel_alpha"></a>



| Catión           | $\alpha$ | Anión             | $\alpha$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      | $-0.030$ | $\ce{Cl-}$      | $0.0053$ |
| $\ce{Li+}$     |  $0.023$ | $\ce{OH-}$      | $-0.016$ |
| $\ce{Na+}$     | $0.0044$ | $\ce{F-}$       | $-0.002$ |
| $\ce{K+}$      | $-0.010$ | $\ce{Br-}$      |  $0.019$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       |  $0.035$ |
| $\ce{Ca^{2+}}$ | $0.0045$ | $\ce{HCO3-}$    |  $0.010$ |
| $\ce{Mg^{2+}}$ |  $0.003$ | $\ce{CO3^{2-}}$ |  $0.005$ |
| $\ce{Ba^{2+}}$ |  $0.013$ | $\ce{SO4^{2-}}$ | $-0.003$ |
| $\ce{Fe^{2+}}$ |  $0.009$ | $\ce{HS-}$      |  $0.008$ |
| $\ce{Al^{3+}}$ |  $0.012$ | $\ce{NO3-}$     |  $0.011$ |

Tabla 5: Coeficientes $\alpha$ de Riedel a 25 °C (L/mol)



La implementación sigue la misma estrategia de dos caminos que la corrección de la viscosidad. El resultado se limita a $[0.5,\;1.5]$ (un rango más estrecho que para la viscosidad, porque el efecto sobre la conductividad térmica suele ser de menor magnitud).

#### pH y fuerza iónica de la fase acuosa {#sec:ph_ionic}

Todos los paquetes de propiedades de electrolitos calculan y guardan las siguientes propiedades de la fase acuosa en la corriente de materia después de cada cálculo de flash:

##### pH

Para los paquetes eNRTL y UNIQUAC extendido (*Extended UNIQUAC*), el pH se obtiene del resultado de especiación del solver de equilibrio, que tiene en cuenta todas las reacciones de disociación y asociación y las correcciones por coeficientes de actividad:


\[
\mathrm{pH} = -\log_{10}[\ce{H+}]
\]


El ion hidrógeno es el compuesto `Hydron` ($\ce{H+}$) o `Hydronium` ($\ce{H3O+}$).

Para el paquete Agua ácida (*Sour Water*), el pH se calcula con el `PHSolver` del modelo de Edwards, que resuelve el balance de cargas acoplado del sistema $\ce{H2S}$–$\ce{NH3}$–$\ce{CO2}$–$\ce{HCN}$–$\ce{H2O}$ (Sección [Agua ácida (modelo de Edwards)](#sec:sourwater)).

Para el paquete Captura de CO$_2$ con una amina, el pH proviene de la especiación del modelo de aminas (Sección [Captura de carbono (eNRTL)](#sec:ccus_capture)); para el paquete Almacenamiento de CO$_2$, proviene de su especiación de carbonatos (Sección [Almacenamiento de CO$_2$ (Duan–Sun)](#sec:ccus_storage)).

Cuando todavía no se ha resuelto el equilibrio (p. ej. durante la inicialización), se estima un pH aproximado de respaldo a partir de la composición con la calculadora auxiliar de electrolitos.

##### Coeficiente osmótico y punto de congelación

El coeficiente osmótico y el punto de congelación se obtienen de la actividad del agua del propio modelo del paquete, $a_{w} = x_{w}\gamma_{w}$, donde $\gamma_{w}$ se obtiene del coeficiente de fugacidad del agua en el líquido. El descenso del punto de congelación es


\[
\Delta T_{f} = -\frac{R\,T_{f}^{2}}{\Delta H_{\mathrm{fus}}}\,\ln a_{w},
  \qquad T_{f}' = T_{f} - \Delta T_{f}
\]


Para NaCl 1 mol/kg, el paquete NRTL de electrolitos (*Electrolyte NRTL*) da un coeficiente osmótico de 0.933 (0.936 en Robinson y Stokes ) y un punto de congelación de $-3.48$ °C.

##### Fuerza iónica

La fuerza iónica de la fase acuosa se calcula como


\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}
\]


Para los paquetes eNRTL y UNIQUAC extendido (*Extended UNIQUAC*), la suma abarca todas las especies iónicas que devuelve el solver de equilibrio. Para el paquete Agua ácida (*Sour Water*), las concentraciones iónicas se obtienen de su modelo de especiación, que da una fuerza iónica coherente con el pH calculado.

#### H$_2$O–HCl (Pitzer) {#sec:hcl_pitzer}

##### Descripción general {#descripción-general-51}

El paquete de propiedades H$_2$O–HCl implementa el modelo binario de interacción iónica de Pitzer con el ajuste de parámetros a alta temperatura de Ruaya & Seward , validado experimentalmente hasta 350 $^{\circ}$C y 3 mol/kg de HCl. El HCl se trata como un electrolito fuerte 1–1 totalmente disociado ($\ce{HCl(aq) -> H+ + Cl-}$); el modelo devuelve los coeficientes de actividad iónicos medios y de cada ion, la actividad del agua, el coeficiente osmótico, el pH de la solución, la presión parcial de HCl, y el calor integral de solución y la capacidad calorífica molar aparente del HCl.

Además, el paquete proporciona:

- **Seguimiento de las fases de hidratos cristalinos** para HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O y HCl$\cdot$<!-- -->3H$_2$O a temperaturas bajo cero.

- **Corrección de Poynting** para la presión parcial de HCl a alta presión del sistema.

- **Reglas de mezcla de Harvie–Møller–Weare 1984**  para el HCl en salmueras con electrolitos espectadores (HCl + NaCl, KCl, Na$_2$SO$_4$).

##### Coeficiente de actividad de Pitzer

Para un electrolito 1–1 con fuerza iónica $I = m_{\mathrm{HCl}}$ en la escala de molalidad:


\[
\ln\gamma_{\pm} = f^{\gamma}(I,T) + m\,B^{\gamma}(I,T) + m^{2}\,C^{\gamma}(T)
\]


con el núcleo de Pitzer–Debye–Hückel


\[
f^{\gamma}(I,T) = -A_{\varphi}(T)\!\left[\frac{\sqrt{I}}{1+b\sqrt{I}}
                    + \frac{2}{b}\ln\!\left(1+b\sqrt{I}\right)\right]
\]


donde $b = 1.2$ kg$^{1/2}$/mol$^{1/2}$ es la constante universal de Pitzer y $A_{\varphi}(T)$ es la pendiente de Debye–Hückel (ajuste de la Tabla B.1 de Pitzer 1991 que reproduce $A_{\varphi}(298.15) = 0.39150$).

El segundo coeficiente virial sigue la forma canónica de la Ec. 32 de Pitzer :


\[
B^{\gamma}(I,T) = 2\beta^{0}(T)
    + \frac{2\beta^{1}(T)}{\alpha_{1}^{2}I}
      \left[1 - \left(1 + \alpha_{1}\sqrt{I} - \tfrac{1}{2}\alpha_{1}^{2}I\right)e^{-\alpha_{1}\sqrt{I}}\right]
\]


con $\alpha_{1} = 2.0$. El tercer coeficiente virial es $C^{\gamma}(T) = \tfrac{3}{2}C^{\varphi}(T)$.

###### Dependencia de la temperatura de Ruaya–Seward 1987

Los parámetros de Pitzer dependientes de la temperatura $\beta^{0}(T)$ y $\beta^{1}(T)$ siguen la Ec. 20 de Ruaya & Seward (parámetros anclados en $T_{\mathrm{ref}} =
298.15$ K):


\[
P(T) = q_{1} + q_{2}\left(\frac{1}{T} - \frac{1}{T_{\mathrm{ref}}}\right)
       + q_{3}\ln\!\left(\frac{T}{T_{\mathrm{ref}}}\right)
       + q_{4}\,(T - T_{\mathrm{ref}})
       + q_{5}\,(T^{2} - T_{\mathrm{ref}}^{2})
\]


con los coeficientes $q$ de la Tabla 2 de Ruaya & Seward (reproducidos en la Tabla [6](#tab:hcl_pitzer_params)). $C^{\varphi}$ se fija intencionalmente en cero en este ajuste; para los sistemas que requieren precisión en el tercer coeficiente virial con $m > 3$ y $T < 100~^{\circ}$C, el valor de Pitzer & Mayorga 1973 , $C^{\varphi}(298) = 8.0\times10^{-4}$, es la referencia estándar.



<a id="tab:hcl_pitzer_params"></a>



| Parámetro | $q_{1}$ | $q_{2}$ | $q_{3}$ | $q_{4}$ | $q_{5}$ |
|:---|---:|---:|---:|---:|---:|
| $\beta^{0}$ | 0.17416 | $-773.62$ | $-4.5174$ | $8.1556\!\times\!10^{-3}$ | $-2.8525\!\times\!10^{-6}$ |
| $\beta^{1}$ | 0.28799 | $-374.50$ | $-4.1319$ | $1.0855\!\times\!10^{-2}$ | $-9.2990\!\times\!10^{-7}$ |

Tabla 6: Coeficientes de los parámetros de Pitzer del HCl de Ruaya & Seward (1987)



##### Reglas de mezcla HMW para salmueras con espectadores

Cuando la corriente contiene electrolitos adicionales (NaCl, KCl, Na$_2$SO$_4$, …), el $\gamma_{\pm}$ binario se corrige mediante los términos de mezcla de Harvie–Møller–Weare 1984 :


\[
\begin{align}
  \Delta\ln\gamma_{\mathrm{H^{+}}} &= \sum_{M} m_{M}\!\left[2\,\theta_{\mathrm{H,M}}
                                     + \sum_{X} m_{X}\,\psi_{\mathrm{H,M,X}}\right]  \\
                                  &\quad + \sum_{X<X'} m_{X}m_{X'}\,\psi_{X,X',\mathrm{H}} \\
  \Delta\ln\gamma_{\mathrm{Cl^{-}}} &= \sum_{X} m_{X}\!\left[2\,\theta_{\mathrm{Cl,X}}
                                      + \sum_{M} m_{M}\,\psi_{M,\mathrm{Cl},X}\right]  \\
                                  &\quad + \sum_{M<M'} m_{M}m_{M'}\,\psi_{M,M',\mathrm{Cl}} \\
  \Delta\ln\gamma_{\pm}(\mathrm{HCl}) &= \tfrac{1}{2}\!\left(\Delta\ln\gamma_{\mathrm{H^{+}}} + \Delta\ln\gamma_{\mathrm{Cl^{-}}}\right)
\end{align}
\]


La implementación de DWSIM incluye valores de $\theta$ y $\psi$ seleccionados de la literatura primaria; los pares que no están en la base de datos toman por defecto $\theta = \psi = 0$, y la implementación se degrada de forma controlada a la predicción de Pitzer binaria con apantallamiento a la fuerza iónica total.



<a id="tab:hmw_db"></a>



| Tipo | Par / triplete | Valor | Fuente |
|:---|:---|:---|---:|
| $\theta$ (catión–catión) | H$^{+}$ $|$ Na$^{+}$ | $+0.03416$ | Pierrot 1997  |
| $\theta$ (catión–catión) | H$^{+}$ $|$ K$^{+}$ | $+0.005$ | Pitzer 1991  |
| $\theta$ (anión–anión) | HSO$_4^{-}$ $|$ SO$_4^{2-}$ | $+0.07$ | Clegg 1994  |
| $\psi$ (c–c–a) | H$^{+}$ $|$ Na$^{+}$ $|$ Cl$^{-}$ | $+0.0002$ | Pierrot 1997 |
| $\psi$ (c–c–a) | H$^{+}$ $|$ K$^{+}$ $|$ Cl$^{-}$ | $-0.011$ | Pitzer 1991 |
| $\psi$ (c–a–a) | H$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.006$ | Harvie 1984  |
| $\psi$ (c–a–a) | Na$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.009$ | Møller 1988  |

Tabla 7: Parámetros de mezcla HMW en el paquete de propiedades H$_2$O–HCl



##### Equilibrio de fases de los hidratos cristalinos

Se hace el seguimiento de tres hidratos HCl$\cdot n$H$_2$O cuando las opciones correspondientes están activadas en el editor del paquete de propiedades (valor predeterminado: *desactivado* (*off*), ya que la mayoría de las corrientes industriales operan por encima de 0 $^{\circ}$C):

| Hidrato | Peritéctico ($^{\circ}$C) | $m_{\mathrm{sat}}$ en el peritéctico (mol/kg) | Estable por debajo de |
|:---|---:|---:|---:|
| HCl$\cdot$H$_2$O | $-15.4$ | $\sim$<!-- -->18.0 | 258 K |
| HCl$\cdot$<!-- -->2H$_2$O | $-17.7$ | $\sim$<!-- -->19.2 | 255 K |
| HCl$\cdot$<!-- -->3H$_2$O | $-24.4$ | $\sim$<!-- -->19.5 | 249 K |

Hidratos HCl$\cdot n$H$_2$O (Linke & Seidell 1965 )

El producto de solubilidad se calibra con el diagrama de fases experimental en el peritéctico y se extrapola con van’t Hoff usando valores de $\Delta H_{\mathrm{diss}}$ de la literatura:


\[
\ln K_{sp}(T) = \ln K_{sp}(T_{\mathrm{anchor}})
    - \frac{\Delta H_{\mathrm{diss}}}{R}\!\left(\frac{1}{T} - \frac{1}{T_{\mathrm{anchor}}}\right)
\]


con $K_{sp} = (\gamma_{\pm}m)^{2}\,a_{w}^{n}$. El flash del paquete es un flash líquido–vapor: los hidratos no forman una fase sólida en él, y su saturación se informa mediante la relación de saturación $(\gamma_{\pm}m)^{2}a_{w}^{n}/K_{sp}(T)$. Por encima del peritéctico, $K_{sp} \to \infty$ y el hidrato nunca está saturado.

##### Presión parcial de HCl

La presión parcial de HCl sobre la solución es $p_{\mathrm{HCl}} = K_{H}(T)\,m^{2}\gamma_{\pm}^{2}$, donde $K_{H}$ es la inversa de la constante de equilibrio de $\ce{HCl(g) <=> H+(aq) + Cl-(aq)}$ en la escala molal. Se integra desde 298.15 K con una capacidad calorífica de reacción constante:


\[
\ln\frac{1}{K_{H}} = \frac{\Delta_{r}G^{\circ}}{RT_{0}}
    + \frac{\Delta_{r}H^{\circ}}{R}\left(\frac{1}{T} - \frac{1}{T_{0}}\right)
    - \frac{\Delta_{r}C_{p}^{\circ}}{R}\left(\ln\frac{T}{T_{0}} + \frac{T_{0}}{T} - 1\right)
\]


con $\Delta_{r}G^{\circ} = -35.929$ kJ/mol, $\Delta_{r}H^{\circ} =
-74.852$ kJ/mol y $\Delta_{r}C_{p}^{\circ} = -165.52$ J/(mol$\cdot$K) de las tablas NBS  ($K_{H}$ en bar$\cdot$kg$^{2}$/mol$^{2}$, multiplicada por $10^{5}$ para Pa). $K_{H}(298.15~\mathrm{K}) =
0.0508$ Pa$\cdot$kg$^{2}$/mol$^{2}$. La capacidad calorífica se toma como constante, lo que no está verificado por encima de unos 110 °C.

##### Corrección de Poynting

A presiones del sistema superiores a la de saturación del agua, la presión parcial de HCl incluye un término de Poynting:


\[
p_{\mathrm{HCl}}(T,P) = K_{H}(T)\,m^{2}\,\gamma_{\pm}^{2}
    \cdot \exp\!\left[\frac{\bar{V}_{\mathrm{HCl}}(P-P_{\mathrm{sat}})}{RT}\right]
\]


con el volumen molar parcial $\bar{V}_{\mathrm{HCl}} = 17.8\times10^{-6}$ m$^{3}$/mol (Söhnel & Novotný 1985 ). La corrección es despreciable a 1 atm ($<0.01\,\%$), alcanza $\sim$<!-- -->7 % a 100 bar y $\sim$<!-- -->2$\times$ a 1000 bar.

##### Densidad del líquido

En la densidad del líquido, el HCl toma su volumen molar aparente en agua, mientras que el resto del líquido conserva el volumen del modelo de electrolitos:


\[
\phi_{V} = 17.8164 + 0.021512\,\Delta T - 4.9124\times10^{-4}\,\Delta T^{2}
    + \left(0.8850 + 0.005858\,\Delta T\right)\sqrt{m} - 0.00842\,m
\]


en cm$^{3}$/mol, con $\Delta T = T - 298.15$ K. La correlación es un ajuste por mínimos cuadrados a las densidades de la Tabla 2-57 de Perry  (1 a 30 % en peso, 0 a 100 °C, 112 puntos, dentro del 0.28 %).

##### Entalpía del líquido

El HCl disuelto toma su entalpía molar aparente sobre la referencia de gas ideal del vapor, de modo que el calor de absorción resulta del balance de entalpía:


\[
H_{\mathrm{HCl}}^{\mathrm{app}}(m,T) = \Delta_{\mathrm{sol}}H^{\infty}
    + \phi_{L}(m) + \phi_{C_p}(m)\,(T - 298.15~\mathrm{K})
\]


con $\Delta_{\mathrm{sol}}H^{\infty} = \Delta_{f}H^{\circ}(\ce{Cl-},\mathrm{aq})
- \Delta_{f}H^{\circ}(\ce{HCl},\mathrm{g}) = -74.852$ kJ/mol, la entalpía molar aparente relativa $\phi_{L}$ de las tablas NBS  ($\Delta_{f}H$ del HCl en $n$ $\ce{H2O}$, $n$ = 1 a 50 000) y la capacidad calorífica molar aparente $\phi_{C_p}$ de Parker  a 25 °C, ambas interpoladas en $\sqrt{m}$. El agua y los demás compuestos conservan la entalpía del modelo de electrolitos; la capacidad calorífica del líquido suma $n_{\mathrm{HCl}}\,\phi_{C_p}(m)$. Por encima de 55.5 mol/kg (un HCl por cada agua), el término pasa linealmente al HCl líquido puro.



<a id="tab:hcl_enthalpy"></a>



| Caso | Modelo | Referencia |
|:---|---:|---:|
| Calor integral de solución, 5.55 mol/kg, 25 °C (kJ/mol) | $-69.011$ | $-69.011$ (NBS) |
| Calor integral de solución, 15 mol/kg, 25 °C (kJ/mol) | $-59.48$ | $-59.46$ (Parker) |
| HCl(g) + agua hasta 1 mol/kg desde 25 °C, salida (°C) | 43.07 | 42.96 |
| HCl(g) + agua hasta 3 mol/kg desde 25 °C, salida (°C) | 79.12 | 79.65 |
| Dilución de 15 a 4 mol/kg a 25 °C, salida (°C) | 36.46 | 36.40 |
| $C_{p}$ del líquido, 5.55 mol/kg, 25 °C (kJ/(kg$\cdot$K)) | 3.163 | 3.153 |

Tabla 8: H$_2$O–HCl (Pitzer): calor de solución y mezcla adiabática a 1 atm



Las temperaturas de referencia de los mezcladores son cálculos manuales a partir de las tablas NBS y de Parker.

##### Cálculos de flash

Las presiones parciales del agua y del HCl dependen solo de la molalidad de HCl del líquido, por lo que los valores $K$ cambian bruscamente con la composición del líquido ($K_{\mathrm{HCl}}$ va de 0.57 a 0.98 entre $x_{\mathrm{HCl}} = 0.100$ y 0.111 en el azeótropo). Por eso, el paquete tiene un flash propio:

- **Flash PT:** la incógnita es la fracción de HCl $s$ del agua más el HCl en el líquido. Esta fracción fija la molalidad y, por lo tanto, las fracciones del vapor $y_{w}(s)$ y $y_{\mathrm{HCl}}(s)$; los balances de agua y de HCl dan la fracción de vapor en forma cerrada, y cada uno de los demás compuestos se reparte según su propio valor $K$. El residuo $\sum y - 1$ se acota desde la alimentación hacia el lado opuesto del azeótropo en el que se encuentra y se resuelve por el método de Brent.

- **Puntos de burbuja y de rocío:** raíces de los logaritmos de $\sum z_{i}K_{i}(\boldsymbol{z})$ y de la suma de rocío, en $T$ o en $\ln P$; el líquido de rocío es aquel cuyo vapor tiene la relación HCl/agua de la alimentación.

- **Flashes PV, TV, PH y PS:** la especificación elige la región (subenfriada, bifásica o sobrecalentada), y la temperatura o la presión se resuelve dentro de ella.

- Las corrientes sin agua o sin HCl usan el flash predeterminado.

La Tabla [9](#tab:hcl_txy) da los puntos de burbuja y de rocío a 1 atm. Las líneas de reparto de los flashes PT caen sobre estas curvas con una diferencia menor que $5\times10^{-10}$ K.



<a id="tab:hcl_txy"></a>



| % en peso de HCl | $T_{\mathrm{bubble}}$ modelo (°C) | $T_{\mathrm{dew}}$ modelo (°C) | $T_{\mathrm{bubble}}$ Perry (°C) |
|---:|---:|---:|---:|
| 6 | 101.87 | 106.62 | 101.65 |
| 10 | 103.69 | 107.31 | 103.12 |
| 14 | 105.91 | 107.64 | 104.98 |
| 18 | 107.67 | 107.75 | 107.50 |
| 20 | 107.51 | 107.74 | 108.19 |
| 22 | 105.72 | 107.71 | 108.10 |
| 26 | 94.13 | 107.54 | 103.34 |
| 30 | 71.73 | 107.28 | 90.33 |

Tabla 9: H$_2$O–HCl (Pitzer): puntos de burbuja y de rocío a 1 atm frente a las Tablas 2-9 y 2-10 de Perry



Un absorbedor que recibe 10 mol/s de HCl gaseoso en 1 kg/s de agua a 25 °C y 1 atm hierve a 103.95 °C con una fracción de vapor de 0.109, y su entalpía de salida es igual a la de las alimentaciones; para enfriarlo de nuevo a 25 °C se requieren 646.07 kW (646.1 kW según las tablas NBS).

##### Rango de validez y validación {#rango-de-validez-y-validación}

| Propiedad | Rango recomendado |
|:---|:---|
| Temperatura | 273–623 K (0–350 $^{\circ}$C) para el sistema binario HCl–H$_2$O |
|  | 273–373 K (0–100 $^{\circ}$C) cuando $m > 3$ mol/kg |
| Molalidad | 0–6 mol/kg (bien validado) |
|  | 6–16 mol/kg (validado a $\pm 5$ % por extrapolación; se emite una advertencia por encima de 16) |
| Presión | 1–1000 bar con corrección de Poynting |
| Espectadores | NaCl, KCl, Na$_2$SO$_4$ ($\theta/\psi$ de HMW disponibles); los demás iones se degradan de forma controlada |
| Hidratos | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O a $T <$ su peritéctico respectivo |

Envolvente de operación recomendada de H$_2$O–HCl (Pitzer)

###### Validación frente a Robinson & Stokes 1959 a 25 $^{\circ}$C {#validación-frente-a-robinson-stokes-1959-a-25-circc}

| $m$ (mol/kg) | $\gamma_{\pm}$ (modelo) | $\gamma_{\pm}$ (R&S ) | Desviación |
|---:|---:|---:|---:|
| 0.1 | 0.794 | 0.796 | $-0.3\,\%$ |
| 0.5 | 0.755 | 0.757 | $-0.3\,\%$ |
| 1.0 | 0.804 | 0.809 | $-0.6\,\%$ |
| 3.0 | 1.280 | 1.316 | $-2.7\,\%$ |
| 6.0 | 3.040 | 3.22 | $-5.6\,\%$ |
| 10.0 | 10.65 | 10.4 | $+2.4\,\%$ |

Coeficiente de actividad iónico medio del HCl, modelo frente a experimento

###### Validación frente a las tablas de Perry

La Tabla [10](#tab:hcl_perry) compara la presión parcial de HCl a 25 °C (Tabla 2-10 de Perry) y la densidad a 20 °C (Tabla 2-57) . A 1 atm, el azeótropo de punto de ebullición máximo resulta en 18.9 % en peso de HCl y 107.75 °C, frente a 20.22 % en peso y 108.58 °C medidos.



<a id="tab:hcl_perry"></a>



| % en peso de HCl | $m$ (mol/kg) | $p_{\mathrm{HCl}}$ modelo (Pa) | $p_{\mathrm{HCl}}$ Perry (Pa) | $\rho$ modelo (kg/m$^{3}$) | $\rho$ Perry (kg/m$^{3}$) |
|---:|---:|---:|---:|---:|---:|
| 4 | 1.14 | 0.045 | 0.059 | 1017.5 | 1018.1 |
| 10 | 3.05 | 0.79 | 0.89 | 1047.4 | 1047.4 |
| 18 | 6.02 | 17.2 | 19.7 | 1087.6 | 1087.8 |
| 24 | 8.66 | 184 | 199 | 1118.0 | 1118.7 |
| 30 | 11.75 | 2472 | 2013 | 1148.6 | 1149.3 |

Tabla 10: H$_2$O–HCl (Pitzer): presión parcial de HCl a 25 °C y densidad a 20 °C, modelo frente a Perry



###### Limitaciones

- La presión parcial de HCl está aproximadamente un 22 % por debajo de los valores tabulados con 6 % en peso o menos, y un 23 % por encima de ellos con 30 % en peso.

- Por encima de aproximadamente 22 % en peso, los puntos de burbuja quedan por debajo de los medidos (26 % en peso: 94.1 frente a 103.3 °C a 1 atm; Tabla [9](#tab:hcl_txy)).

- $\phi_{C_p}$ se mantiene en su valor a 25 °C; los calores de solución lejos de 25 °C, y en particular por encima de unos 110 °C, son extrapolaciones.

- Por encima de 16 mol/kg, la molalidad se limita, y todo líquido más concentrado se comporta como un ácido al 36.8 % en peso.

- Una sal espectadora reduce la actividad del agua solo a través de la fuerza iónica. Si hay sal en el ácido, la fracción de vapor salta cerca del punto en el que el agua líquida termina de evaporarse (20 % en peso de HCl con 1 mol/kg de NaCl a 1 atm: de 0.234 a 0.969 en 0.006 K); una especificación dentro de ese salto se detiene con un error.

- Si una alimentación tiene un gas permanente disuelto, no tiene punto de burbuja, y sus especificaciones de punto de burbuja usan el flash predeterminado.

###### Campos de aplicación

- **Corrosión en las cabezas de refinería:** presión parcial de HCl y pH del condensado en las cabezas de destilación de crudo, donde la condensación de cloruros en el punto de rocío provoca la corrosión de los equipos.

- **Absorbedores / despojadores de HCl gaseoso:** diseño basado en el equilibrio líquido–vapor de columnas de recuperación de HCl a partir de corrientes de gases ácidos.

- **Almacenamiento criogénico de HCl:** equilibrio de fases de los hidratos para el análisis de seguridad de procesos a temperaturas bajo cero.

- **Concentración de ácido clorhídrico:** destilación azeotrópica y concentración por cambio de presión del HCl acuoso.

- **Acidificación de salmuera de cloro-álcali:** química de electrolitos mixtos HCl + NaCl + Na$_2$SO$_4$ mediante las reglas de mezcla HMW.

#### Base de datos de compuestos de electrolitos (`electrolyte.xml`) {#sec:electrolyte_db}

Los paquetes de propiedades de electrolitos de DWSIM comparten una única base de datos XML de compuestos, ubicada en `Assets/Databases/electrolyte.xml`, que contiene 214 entradas clasificadas por los cuatro indicadores booleanos `<Ion>`, `<Salt>`, `<HydratedSalt>` y el entero `<HydrationNumber>`. Cada compuesto lleva los datos termodinámicos estándar ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}$, punto de fusión $T_{f}$, entalpía de fusión $\Delta H_{\mathrm{fus}}$, densidad del sólido $\rho_{S}$), además de la descomposición estequiométrica en iones positivos y negativos.

##### Categorías de compuestos

| Categoría | Cantidad | Ejemplos |
|:---|---:|:---|
| Cationes | 38 | Na$^{+}$, K$^{+}$, NH$_4^{+}$, Ca$^{2+}$, Fe$^{3+}$, Al$^{3+}$, Cu$^{2+}$, Pb$^{2+}$ |
| Aniones | 41 | Cl$^{-}$, SO$_4^{2-}$, HCO$_3^{-}$, PO$_4^{3-}$, F$^{-}$, CN$^{-}$, MnO$_4^{-}$ |
| Sales anhidras | 87 | NaCl, K$_2$SO$_4$, FeCl$_3$, ZnSO$_4$, BaSO$_4$, CaCO$_3$, AgNO$_3$ |
| Sales hidratadas | 45 | Na$_2$SO$_4{\cdot}10$H$_2$O, MgCl$_2{\cdot}6$H$_2$O, K$_2$CO$_3{\cdot}1.5$H$_2$O |
| Hidratos cristalinos de HCl | 3 | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O |

Categorías en `electrolyte.xml`

###### Extensiones recientes (ciclo de versiones de 2026)

La base de datos se amplió con $\sim$<!-- -->110 especies iónicas nuevas para permitir el análisis de hidrometalurgia y un análisis más amplio de corrosión e incrustaciones:

- **Cationes:** Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Fe$^{2+}$, Fe$^{3+}$, Cu$^{+}$, Cu$^{2+}$, Zn$^{2+}$, Mn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Cd$^{2+}$, Hg$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$, Rb$^{+}$.

- **Aniones:** F$^{-}$, PO$_4^{3-}$, HPO$_4^{2-}$, H$_2$PO$_4^{-}$, CN$^{-}$, SCN$^{-}$, ClO$_3^{-}$, BrO$_3^{-}$, IO$_3^{-}$, NO$_2^{-}$, SO$_3^{2-}$, HSO$_3^{-}$, S$_2$O$_3^{2-}$, MnO$_4^{-}$, CrO$_4^{2-}$, Cr$_2$O$_7^{2-}$, CH$_3$COO$^{-}$ (acetato), HCOO$^{-}$ (formiato), C$_2$O$_4^{2-}$ (oxalato).

- **Sales:** $\sim$<!-- -->75 combinaciones nuevas (cloruros, sulfatos, nitratos, percloratos, fluoruros, fosfatos, cianuros, acetatos y cromatos de Ca/Ba/Sr/Fe/Cu/Zn/Mn/Al/Ni/Pb/Ag), además de las entradas de relleno Na$_2$CO$_3$, NaHCO$_3$, K$_2$CO$_3$ y la serie completa del rubidio.

##### Esquema XML

    <compound>
      <Name>Hydrogen Chloride Monohydrate</Name>
      <Formula>HCl.H2O</Formula>
      <MW>54.479</MW>
      <Ion>False</Ion>
      <Salt>True</Salt>
      <HydratedSalt>True</HydratedSalt>
      <PositiveIon>H+</PositiveIon>
      <NegativeIon>Cl-</NegativeIon>
      <HydrationNumber>1</HydrationNumber>
      <PositiveIonStoichCoeff>1</PositiveIonStoichCoeff>
      <NegativeIonStoichCoeff>1</NegativeIonStoichCoeff>
      <StoichSum>2</StoichSum>
      <Charge>0</Charge>
      <DelGF_kJ_mol>-403.30</DelGF_kJ_mol>
      <DelHf_kJ_mol>-481.60</DelHf_kJ_mol>
      <Cp_J_mol_K>97.0</Cp_J_mol_K>
      <Tf_C>-15.4</Tf_C>
      <Hfus_at_Tf_kJ_mol>14.6</Hfus_at_Tf_kJ_mol>
      <DenS_T_C>-25</DenS_T_C>
      <DenS_g_mL>1.49</DenS_g_mL>
    </compound>

#### Base de datos de parámetros de Pitzer de sal única (`pitzer_parameters.json`) {#sec:pitzer_database}

Junto con `enrtl_parameters.json` se distribuye un archivo JSON complementario con **107 conjuntos de parámetros de Pitzer de electrolito único** de las Tablas I–VI de Kim & Frederick , válidos a 25 $^{\circ}$C. Esta base de datos cumple dos propósitos:

1.  **Cálculo directo de $\gamma_{\pm}$** para cualquier composición acuosa de sal única mediante las ecuaciones de Pitzer estándar (forma de Pitzer & Mayorga 1973  y de Harvie & Weare 1980 ).

2.  **Fuente de parámetros $\tau$ de eNRTL ajustados por lotes** mediante la herramienta de línea de comandos `PitzerToENRTLBatch` incluida, que genera $\gamma_{\pm}(m)$ a partir de Pitzer en varios puntos de molalidad y ejecuta el minimizador de Nelder–Mead `FittingCoreENRTL` existente para producir un par $(\tau_{w,ca}, \tau_{ca,w})$ al estilo de Chen–Evans (107 $\to$ 92 ajustes exitosos incorporados a la base de datos de eNRTL).

##### Cobertura

| Tipo de carga | Cantidad | Sales destacadas |
|:---|---:|:---|
| 1–1 | 23 | NaSCN, KSCN, NaH$_2$PO$_4$, KCH$_3$COO, AgNO$_3$, RbCl, LiNO$_2$ |
| 2–1 | 53 | MgBr$_2$, CaBr$_2$, SrCl$_2$, BaCl$_2$, FeCl$_2$, MnCl$_2$, NiCl$_2$, CoCl$_2$, |
|  |  | CuCl$_2$, ZnCl$_2$, CdCl$_2$, PbCl$_2$, UO$_2$Cl$_2$, Mg(NO$_3$)$_2$, etc. |
| 1–2 | 12 | Na$_2$CO$_3$, Na$_2$SO$_3$, K$_2$CrO$_4$, Cs$_2$SO$_4$, (NH$_4$)$_2$HPO$_4$ |
| 2–2 | 11 | ZnSO$_4$, CdSO$_4$, NiSO$_4$, MnSO$_4$, CuSO$_4$, MgSO$_4$, BeSO$_4$ |
| 3–1 | 8 | AlCl$_3$, ScCl$_3$, CrCl$_3$, FeCl$_3$, Na$_3$PO$_4$, K$_3$PO$_4$, Cr(NO$_3$)$_3$ |

Familias de sales en `pitzer_parameters.json`

##### Esquema JSON

    {
      "salts_2_1": [
        {
          "id": "ZnCl2",
          "cation": "Zn2+",
          "anion": "Cl-",
          "beta0": 0.08887,
          "beta1": 2.94869,
          "Cphi": 0.00095,
          "m_max": 10.0,
          "table": "III"
        }, ...
      ]
    }

Para los electrolitos 2–2 se incluye un cuarto coeficiente $\beta^{2}$ con $\alpha_{1} = 1.4$ y $\alpha_{2} = 12.0$, según Pitzer & Mayorga 1974.

#### Captura de carbono (eNRTL) {#sec:ccus_capture}

##### Descripción general {#descripción-general-52}

El paquete de propiedades Captura de CO$_2$ describe solventes acuosos de aminas cargados con $\ce{CO2}$, como los que se encuentran en los absorbedores y regeneradores de las unidades de captura poscombustión y de tratamiento de gas. Cubre cinco solventes: monoetanolamina (MEA), dietanolamina (DEA), metildietanolamina (MDEA), piperazina (PZ) y la mezcla de MDEA con piperazina.

El flash trabaja con los compuestos aparentes de la corriente de materia: agua, la amina, $\ce{CO2}$ y cualquier otro gas. Cada vez que el flash necesita las fugacidades de un líquido, el paquete divide ese líquido en sus especies verdaderas (las moléculas y los iones en equilibrio químico) y calcula sus coeficientes de actividad con un modelo NRTL de electrolitos generalizado. En el equilibrio químico, el potencial químico de un compuesto aparente es igual al de su forma molecular, por lo que la fugacidad del $\ce{CO2}$ aparente es la fugacidad del $\ce{CO2(aq)}$ en el líquido especiado, y lo mismo vale para el agua y la amina. Las composiciones de las corrientes permanecen en base aparente, y el equilibrio de fases incorpora la química. Todos los parámetros están compilados en el paquete, que no lee archivos de datos.

##### Especies verdaderas

La Tabla [11](#tab:cap_species) presenta las especies verdaderas de cada solvente. La MDEA es una amina terciaria y no forma carbamato. La piperazina es una diamina: además del carbamato, forma el carbamato protonado $\mathrm{H^{+}PZCOO^{-}}$, un zwitterión que el modelo trata como un soluto molecular, y el dicarbamato $\mathrm{PZ(COO^{-})_2}$. El ion diprotonado $\mathrm{PZH_2^{2+}}$ se deja fuera, como en los modelos de Hilliard  y Frailie ; por debajo de 0.5 mol de $\ce{CO2}$ por mol de alcalinidad, su cantidad es despreciable. La mezcla MDEA + PZ lleva las especies y las reacciones de ambas aminas en un solo líquido, con un balance de masa para cada amina.



<a id="tab:cap_species"></a>



| Solvente | Especies verdaderas |
|:---|:---|
| MEA | $\mathrm{H_2O}$, MEA, $\mathrm{CO_2(aq)}$, $\mathrm{MEAH^{+}}$, $\mathrm{MEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| DEA | $\mathrm{H_2O}$, DEA, $\mathrm{CO_2(aq)}$, $\mathrm{DEAH^{+}}$, $\mathrm{DEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA | $\mathrm{H_2O}$, MDEA, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| PZ | $\mathrm{H_2O}$, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA + PZ | $\mathrm{H_2O}$, MDEA, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |

Tabla 11: Especies verdaderas del paquete Captura de CO$_2$



##### Equilibrios químicos

El líquido contiene las siguientes reacciones, donde Am representa la amina:


<a id="rxn:cap_r1"></a><a id="rxn:cap_r2"></a><a id="rxn:cap_r3"></a><a id="rxn:cap_r4"></a><a id="rxn:cap_r5"></a><a id="rxn:cap_r6"></a><a id="rxn:cap_r7"></a>

\[
\begin{alignat}
{2}
  \mathrm{H_2O}                     &\;\rightleftharpoons\; \mathrm{OH^{-} + H^{+}}
    &&\qquad \tag{14} \\
  \mathrm{CO_2(aq) + H_2O}          &\;\rightleftharpoons\; \mathrm{HCO_3^{-} + H^{+}}
    &&\qquad \tag{15} \\
  \mathrm{HCO_3^{-}}                &\;\rightleftharpoons\; \mathrm{CO_3^{2-} + H^{+}}
    &&\qquad \tag{16} \\
  \mathrm{AmH^{+}}                  &\;\rightleftharpoons\; \mathrm{Am + H^{+}}
    &&\qquad \text{(each amine)} \tag{17} \\
  \mathrm{AmCOO^{-} + H_2O}         &\;\rightleftharpoons\; \mathrm{Am + HCO_3^{-}}
    &&\qquad \text{(MEA, DEA, PZ)} \tag{18} \\
  \mathrm{H^{+}PZCOO^{-}}           &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + H^{+}}
    &&\qquad \text{(PZ)} \tag{19} \\
  \mathrm{PZ(COO^{-})_2 + H_2O}     &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + HCO_3^{-}}
    &&\qquad \text{(PZ)} \tag{20}
\end{alignat}
\]


Las constantes de equilibrio son constantes termodinámicas en la escala de fracción molar:


<a id="eq:cap_keq"></a>

\[
\ln K_{x,r}(T) = \sum_{i} \nu_{i,r}\,\ln\!\left(x_{i}\,\gamma_{i}\right)\tag{21}
\]


donde $\nu_{i,r}$ es el coeficiente estequiométrico de la especie verdadera $i$ en la reacción $r$. El agua y la amina se refieren al líquido puro; $\ce{CO2(aq)}$, $\mathrm{H^{+}PZCOO^{-}}$ y los iones se refieren a la dilución infinita en agua ($\gamma_{i}^{*} \to 1$ cuando $x_{\ce{H2O}} \to 1$).

La mayoría de las constantes publicadas están en la escala de molalidad, con todos los solutos a dilución infinita. El paquete las convierte con


<a id="eq:cap_kx_km"></a>

\[
\ln K_{x} = \ln K_{m} + \Delta\nu_{s}\,\ln M_{w}\tag{22}
\]


donde $\Delta\nu_{s}$ es el número de especies de soluto formadas menos el número de las consumidas (sin contar el agua) y $M_{w} = 0.018015$ kg/mol. Para las constantes de protonación de las aminas, reacción [17](#rxn:cap_r4), la amina se lleva luego a su referencia de líquido puro:


<a id="eq:cap_k4"></a>

\[
\ln K_{x,4} = \ln K_{m,4} + \ln M_{w} + \ln\gamma_{\mathrm{Am}}^{\infty}\tag{23}
\]


donde $\gamma_{\mathrm{Am}}^{\infty}$ es el coeficiente de actividad a dilución infinita de la amina en agua según el par NRTL agua–amina del propio modelo, de modo que la constante y los parámetros binarios se mantienen coherentes. La Tabla [12](#tab:cap_constants) presenta las constantes y sus fuentes.

Las tres constantes de carbamato de la piperazina provienen de las mediciones de RMN de $^{1}$H de Ermatchkov, Pérez-Salado Kamps y Maurer  (283 a 333 K), tal como las tabula Cullinane  en la escala de fracción molar, con todos los solutos a dilución infinita en agua. Se dan a 313.15 K con una dependencia de la temperatura de van ’t Hoff:


<a id="eq:cap_vanthoff"></a>

\[
\ln K(T) = \ln K(313.15\,\mathrm{K})
    - \frac{\Delta H}{R}\left(\frac{1}{T} - \frac{1}{313.15\,\mathrm{K}}\right)\tag{24}
\]


Los valores a 313.15 K son los de la fuente. Las entalpías de reacción se desplazaron ligeramente en el ajuste de los parámetros de pares a las presiones parciales de $\ce{CO2}$ y a los calores hasta 150 °C, porque los datos de RMN llegan solo hasta 333 K. Las reacciones [18](#rxn:cap_r5) y [20](#rxn:cap_r7) para la PZ se obtienen combinando estas constantes con la reacción [15](#rxn:cap_r2), y la PZ se lleva a su referencia de líquido puro con $\ln\gamma_{\mathrm{PZ}}^{\infty}$, como en la Ec. [23](#eq:cap_k4).



<a id="tab:cap_constants"></a>



| Reacción | Correlación | Fuente |
|:---|:---|:---|
| [14](#rxn:cap_r1) | $\ln K_{m} = 140.932 - 13445.9/T - 22.4773\ln T$ | Edwards et al.  |
| [15](#rxn:cap_r2) | $\ln K_{m} = 235.482 - 12092.1/T - 36.7816\ln T$ | Edwards et al.  |
| [16](#rxn:cap_r3) | $\ln K_{m} = 220.067 - 12431.7/T - 35.4819\ln T$ | Edwards et al.  |
| [17](#rxn:cap_r4), MEA | $\mathrm{p}K_{m} = 2677.91/T + 0.3869 + 0.0004277\,T$ | Bates y Pinching , Ec. 10 |
| [17](#rxn:cap_r4), DEA | $\ln K_{m} = -26.5 - 4035/T + 3.44\ln T$ | Posey , Tabla 5.8 |
| [17](#rxn:cap_r4), MDEA | $\ln K_{m} = -59.55 - 1709/T + 8.01\ln T$ | Posey , Tabla 5.8 |
| [17](#rxn:cap_r4), PZ | $\mathrm{p}K_{m} = 9.86$ a 20 °C, entalpía de disociación de 42.87 kJ/mol a 25 °C, $\Delta C_{p} = 75$ J/(mol K) | Hetzer, Robinson y Bates , según el resumen de Cullinane , Tabla 5.9 |
| [18](#rxn:cap_r5), MEA | $\ln K_{x} = 2.8898 - 3635.09/T$ | Austgen , Tabla 4.1 (25 a 120 °C) |
| [18](#rxn:cap_r5), DEA | $\ln K_{x} = 4.5146 - 3417.34/T$ | Austgen , Tabla 4.1 (25 a 120 °C) |
| $\mathrm{PZ + CO_2(aq)} \rightleftharpoons \mathrm{PZCOO^{-} + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 9.24\times10^{-6}$; $\Delta H = -26.64$ kJ/mol (fuente: $-25.3$) | Ermatchkov et al. , a través de Cullinane , Tabla 5.12 |
| [19](#rxn:cap_r6) | $K_{x}(313.15\,\mathrm{K}) = 1.13\times10^{-11}$; $\Delta H = +33.72$ kJ/mol (fuente: $+29.0$) | ídem |
| $\mathrm{PZCOO^{-} + CO_2(aq)} \rightleftharpoons \mathrm{PZ(COO^{-})_2 + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 8.86\times10^{-7}$; $\Delta H = -7.12$ kJ/mol (fuente: $-6.2$) | ídem |

Tabla 12: Constantes de equilibrio del paquete Captura de CO$_2$ ($T$ en K). $K_{m}$: escala de molalidad, convertida con las Ecs. [22](#eq:cap_kx_km) y [23](#eq:cap_k4); $K_{x}$: escala de fracción molar.



##### Coeficientes de actividad

Los coeficientes de actividad de las especies verdaderas provienen del modelo NRTL de electrolitos en la forma generalizada de Chen y Song , escrita para un solvente mixto. La energía de Gibbs de exceso es la suma de un término de largo alcance y uno de corto alcance:


<a id="eq:cap_gex"></a>

\[
\frac{G^{\mathrm{ex}}}{RT} = \frac{G^{\mathrm{ex,PDH}}}{RT} + \frac{G^{\mathrm{ex,lc}}}{RT}\tag{25}
\]


###### Término de largo alcance

El término de Pitzer–Debye–Hückel es el del paquete eNRTL (Sección [NRTL de electrolitos (eNRTL)](#sec:enrtl)), con el agua como solvente:


<a id="eq:cap_pdh"></a>

\[
\frac{G^{\mathrm{ex,PDH}}}{RT} = -\Big(\sum_{k} n_{k}\Big)
    \left(\frac{1}{M_{w}}\right)^{1/2}
    \frac{4A_{\varphi}I_{x}}{\rho}\,\ln\!\left(1 + \rho I_{x}^{1/2}\right),
  \qquad
  I_{x} = \frac{1}{2}\sum_{i} x_{i} z_{i}^{2}\tag{26}
\]


con el parámetro de máxima aproximación $\rho = 14.9$ y el parámetro de Debye–Hückel $A_{\varphi}$ calculado a partir de la constante dieléctrica y la densidad del agua a la temperatura del sistema. No se incluye el término de Born para el cambio de permitividad entre el agua y el solvente mixto.

###### Término de corto alcance

El término de composición local tiene una celda para cada especie molecular $m$ (agua, la amina, $\ce{CO2(aq)}$ y, para la PZ, $\mathrm{H^{+}PZCOO^{-}}$) y una para cada ion. Con $X_{j} = x_{j}C_{j}$ ($C_{j} = |z_{j}|$ para los iones y 1 para las moléculas), las celdas moleculares contribuyen con


<a id="eq:cap_lc_mol"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{\mathrm{mol}}}{RT} = \sum_{m} n_{m}\,
    \frac{\sum_{j} X_{j}G_{jm}\tau_{jm}}{\sum_{j} X_{j}G_{jm}}\tag{27}
\]


donde $j$ recorre todas las especies. Para un par molécula–molécula, $G_{jm} = \exp(-\alpha\tau_{jm})$. Para un ion alrededor de una molécula, los parámetros son promedios sobre los pares iónicos: $G_{cm} = \sum_{a} Y_{a}G_{ca,m}$ y $\tau_{cm} = -\ln(G_{cm})/\alpha$, donde $Y_{a}$ es la fracción de carga del anión $a$ entre los aniones (y lo mismo para los aniones con las fracciones de cationes). Las celdas de cationes y de aniones siguen a Chen y Song ; para un catión $c$,


<a id="eq:cap_lc_cat"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{c}}{RT} = z_{c}n_{c}\sum_{a'} Y_{a'}\,
    \frac{\sum_{m} X_{m}G_{m c,a'c}\tau_{m c,a'c}}
         {\sum_{m} X_{m}G_{m c,a'c} + \sum_{a} X_{a}},
  \qquad
  \tau_{m c,a'c} = \tau_{cm} - \tau_{ca',m} + \tau_{m,ca'}\tag{28}
\]


y las celdas de aniones se escriben de la misma forma. El factor de no aleatoriedad es $\alpha = 0.2$ para cada par. Los iones, $\ce{CO2(aq)}$ y $\mathrm{H^{+}PZCOO^{-}}$ se refieren a la dilución infinita en agua restando de $G^{\mathrm{ex}}$ la parte lineal en sus cantidades a dilución infinita en agua pura. Los coeficientes de actividad son las derivadas $\ln\gamma_{i} = \partial(G^{\mathrm{ex}}/RT)/\partial n_{i}$, calculadas de forma exacta en una sola pasada sobre las cantidades verdaderas, por lo que cumplen la ecuación de Gibbs–Duhem.

Cada parámetro de par tiene la forma


<a id="eq:cap_tau"></a>

\[
\tau = a + b\left(\frac{1}{T} - \frac{1}{298.15\,\mathrm{K}}\right)\tag{29}
\]


excepto el par agua–PZ, que usa $\tau = a + d\,T$ tal como lo publicó Hilliard . La Tabla [13](#tab:cap_tau) presenta los parámetros y los datos con los que se ajustó cada conjunto. Los pares agua–amina de MEA y MDEA se ajustaron al equilibrio líquido–vapor de amina + agua; los pares agua–DEA y agua–PZ son valores publicados que se usan tal como están. Los parámetros molécula–par iónico se ajustaron conjuntamente a las presiones parciales de $\ce{CO2}$ y a los calores de absorción calorimétricos. Cada par que no figura en la tabla toma los valores predeterminados de Chen y Evans : $\tau_{m,ca} = 8$ y $\tau_{ca,m} = -4$ para los pares molécula–ion, y cero para los pares molécula–molécula (incluidos agua–$\ce{CO2}$ y amina–$\ce{CO2}$).



<a id="tab:cap_tau"></a>



<table>
<caption>Tabla 13: Parámetros del modelo NRTL de electrolitos (<em>Electrolyte NRTL</em>) del paquete Captura de CO<span class="math inline">\(_2\)</span>, <span class="math inline">\(\tau = a + b\,(1/T - 1/298.15\,\mathrm{K})\)</span>. “Agua, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)” es el <span class="math inline">\(\tau_{m,ca}\)</span> del agua alrededor del par iónico; el orden inverso es <span class="math inline">\(\tau_{ca,m}\)</span>.</caption>
<thead>
<tr>
<th style="text-align: left;">Par</th>
<th style="text-align: right;"><span class="math inline">\(a\)</span></th>
<th style="text-align: right;"><span class="math inline">\(b\)</span> (K)</th>
<th style="text-align: left;">Ajustado a</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Par</td>
<td style="text-align: right;"><span class="math inline">\(a\)</span></td>
<td style="text-align: right;"><span class="math inline">\(b\)</span> (K)</td>
<td style="text-align: left;">Ajustado a</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">agua, MEA (agua alrededor de MEA)</td>
<td style="text-align: right;"><span class="math inline">\(0.8270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1616.5\)</span></td>
<td style="text-align: left;">presión total de MEA + agua, 283–363 K <span class="citation" data-cites="Belabbaci2009"></span>; presión total y MEA en el vapor, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span></td>
</tr>
<tr>
<td style="text-align: left;">MEA, agua</td>
<td style="text-align: right;"><span class="math inline">\(-1.6974\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1422.8\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.6390\)</span></td>
<td style="text-align: right;"><span class="math inline">\(4330.6\)</span></td>
<td style="text-align: left;">presiones parciales de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Jou1995 Wagner2013"></span>; calores integrales de solución <span class="citation" data-cites="Arcis2011"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-4.3474\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1619.4\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.6966\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-3457.6\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-3.2317\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1691.2\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">agua, DEA (agua alrededor de DEA)</td>
<td style="text-align: right;"><span class="math inline">\(4.7593\)</span></td>
<td style="text-align: right;"><span class="math inline">\(175.1\)</span></td>
<td style="text-align: left;">tomado de Posey <span class="citation" data-cites="Posey1996"></span>, Tabla 3.8 (<span class="math inline">\(\tau = 4.172 + 175.1/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">DEA, agua</td>
<td style="text-align: right;"><span class="math inline">\(-3.4116\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-546.4\)</span></td>
<td style="text-align: left;">tomado de Posey <span class="citation" data-cites="Posey1996"></span>, Tabla 3.8 (<span class="math inline">\(\tau = -1.579 - 546.4/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">agua, (DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(11.5183\)</span></td>
<td style="text-align: right;"><span class="math inline">\(554.4\)</span></td>
<td style="text-align: left;">presiones parciales de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Ghalib2016 Suleman2016"></span>; calores integrales de solución <span class="citation" data-cites="Arcis2012"></span></td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-5.4626\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-458.2\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.2991\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-4494.8\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-4.0348\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1674.2\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">agua, MDEA (agua alrededor de MDEA)</td>
<td style="text-align: right;"><span class="math inline">\(-2.8375\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-2679.1\)</span></td>
<td style="text-align: left;">presión total, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span>; temperatura de burbuja y MDEA en el vapor, 5 a 40 kPa <span class="citation" data-cites="Soames2018"></span></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, agua</td>
<td style="text-align: right;"><span class="math inline">\(2.5972\)</span></td>
<td style="text-align: right;"><span class="math inline">\(2415.3\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3416\)</span></td>
<td style="text-align: right;"><span class="math inline">\(3958.8\)</span></td>
<td style="text-align: left;">presiones parciales de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dey2018 Najafloo2015 Xiao2018 Shokouhi2015"></span>; calores integrales de solución <span class="citation" data-cites="Arcis2008 Arcis2009"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-4.0854\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1532.9\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">MDEA, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(14.6616\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), MDEA</td>
<td style="text-align: right;"><span class="math inline">\(3.9382\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">agua, PZ (agua alrededor de PZ)</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-7.68 + 0.0107\,T\)</span></td>
<td style="text-align: left;">tomado de Hilliard <span class="citation" data-cites="Hilliard2008"></span>, Tabla 9.3-4</td>
</tr>
<tr>
<td style="text-align: left;">PZ, agua</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-6.42 + 0.0249\,T\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.7270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">presiones parciales de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dugas2011 Ermatchkov2006 Xu2011"></span>; calores diferenciales de absorción medidos por Kim (2007) y tabulados por Hilliard <span class="citation" data-cites="Hilliard2008"></span>; ajustados junto con los tres desplazamientos de entalpía de los carbamatos</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-3.8619\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3952\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-5.0428\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, PZ (MDEA alrededor de PZ)</td>
<td style="text-align: right;"><span class="math inline">\(-0.0629\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">presiones parciales de <span class="math inline">\(\ce{CO2}\)</span> sobre 7 m MDEA/2 m PZ y 5 m MDEA/5 m PZ <span class="citation" data-cites="ChenX2011"></span>; presiones parciales de PZ y de MDEA sobre las mismas mezclas <span class="citation" data-cites="Nguyen2013"></span></td>
</tr>
<tr>
<td style="text-align: left;">PZ, MDEA</td>
<td style="text-align: right;"><span class="math inline">\(-5.7042\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(7.0549\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-4.6114\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">agua, (MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(10.3464\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), agua</td>
<td style="text-align: right;"><span class="math inline">\(-5.3367\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">ídem</td>
</tr>
</tbody>
</table>



###### Notas sobre los pares binarios

El par agua–PZ de Hilliard reproduce las presiones parciales de PZ sobre PZ sin carga medidas por Hilliard  (0.9 a 5 mol/kg, 33 a 63 °C) dentro del 24 % y las de Nguyen  dentro del 12 y el 21 %, aunque ninguna de ellas se usó en el ajuste. No se disponía de datos abiertos de equilibrio líquido–vapor de DEA + agua en el rango del modelo: Austgen  y Posey  ajustaron sus pares agua–DEA principalmente a presiones totales no publicadas. El par de Posey reproduce las entalpías de exceso de DEA + agua medidas por Li et al.  con un 5.2 % en promedio y da un mejor ajuste de $\ce{CO2}$ que el par de Austgen, por lo que el paquete lo usa.

##### Equilibrio de fases y flash

Las fugacidades en el líquido de los compuestos aparentes son las de sus especies moleculares en el líquido especiado:


<a id="eq:cap_fw"></a><a id="eq:cap_fa"></a><a id="eq:cap_fc"></a>

\[
\begin{align}
  f_{\ce{H2O}}^{L} &= x_{\ce{H2O}}\,\gamma_{\ce{H2O}}\,P_{\ce{H2O}}^{\mathrm{sat}}(T)
    \tag{30} \\
  f_{\mathrm{Am}}^{L} &= x_{\mathrm{Am}}\,\gamma_{\mathrm{Am}}\,P_{\mathrm{Am}}^{\mathrm{sat}}(T)
    \tag{31} \\
  f_{\ce{CO2}}^{L} &= x_{\ce{CO2(aq)}}\,\gamma_{\ce{CO2(aq)}}^{*}\,H_{\ce{CO2}}(T)\,
    \exp\!\left[\frac{\bar{v}_{\ce{CO2}}^{\infty}\,(P - P_{\ce{H2O}}^{\mathrm{sat}})}{RT}\right]
    \tag{32}
\end{align}
\]


donde $x_{i}$ y $\gamma_{i}$ son la fracción molar verdadera y el coeficiente de actividad. $P^{\mathrm{sat}}$ es la presión de vapor del líquido puro; para las aminas es la presión de vapor del líquido también por debajo del punto de fusión (la piperazina funde a 106 °C, la DEA a 28 °C). La constante de Henry del $\ce{CO2}$ en agua es la de Carroll, Slupsky y Mather ,


<a id="eq:cap_henry"></a>

\[
\ln\frac{H_{\ce{CO2}}}{\mathrm{MPa}} = -6.8346 + \frac{1.2817\times10^{4}}{T}
    - \frac{3.7668\times10^{6}}{T^{2}} + \frac{2.997\times10^{8}}{T^{3}}\tag{33}
\]


y $\bar{v}_{\ce{CO2}}^{\infty} = 34$ cm$^{3}$/mol es el volumen molar parcial del $\ce{CO2}$ a dilución infinita en agua. El coeficiente de fugacidad que usa el flash es $\varphi_{i}^{L} = f_{i}^{L}/(x_{i}^{\mathrm{app}}P)$, donde $x_{i}^{\mathrm{app}}$ es la fracción molar aparente. La fase vapor sigue la ecuación de estado de Peng–Robinson .

La especiación resuelve las ecuaciones de equilibrio [21](#eq:cap_keq) junto con los balances de cada amina, de carbono y de oxígeno y la electroneutralidad, por el método de Newton sobre los logaritmos de las cantidades verdaderas (8 a 13 incógnitas), con las derivadas de los coeficientes de actividad en el jacobiano y una búsqueda lineal. Cada especiación parte de la más cercana de las recientes. Los gases distintos del $\ce{CO2}$ ($\ce{N2}$, $\ce{O2}$, $\ce{H2S}$, etc.) no participan en ninguna reacción: se disuelven físicamente (ley de Henry para el $\ce{H2S}$ y los gases supercríticos) y solo diluyen las especies verdaderas. Por eso, el paquete no describe el tratamiento de $\ce{H2S}$.

El flash PT resuelve $\ln K_{i} = \ln\varphi_{i}^{L}(\boldsymbol{x})
- \ln\varphi_{i}^{V}(\boldsymbol{y})$ con el método de Newton sobre $\ln K$ después de unos pocos pasos de sustitución amortiguados. Cerca de una carga de 0.5 mol/mol, la presión parcial de $\ce{CO2}$ se multiplica por diez en unas pocas centésimas de carga, y la sustitución sucesiva simple oscila allí. La ecuación de Rachford–Rice se resuelve como un flash negativo, de modo que los flashes PV y TV localizan el punto de burbuja o de rocío acotando sobre una fracción de vapor continua. Los flashes PH y PS llaman al flash PT; para MDEA + PZ acotan la temperatura directamente, porque la pronunciada curva de ebullición de la mezcla cerca de su punto de burbuja podría detener el algoritmo PH estándar en una temperatura incorrecta. Si en un líquido de prueba el $\ce{CO2}$ es más de la mitad de agua + amina + $\ce{CO2}$, ese líquido queda fuera del modelo y toma las fugacidades moleculares descritas más abajo para las corrientes sin amina.

##### Entalpía y entropía

La entalpía molar parcial de un compuesto con respecto a su gas ideal se deduce de la dependencia de la temperatura de su fugacidad en el líquido:


<a id="eq:cap_hbar"></a>

\[
\bar{H}_{i} - H_{i}^{\mathrm{ig}} = -RT^{2}
    \left(\frac{\partial\ln f_{i}^{L}}{\partial T}\right)_{P,\boldsymbol{x}^{\mathrm{app}}}\tag{34}
\]


Para el $\ce{CO2}$, que se mantiene en su referencia de gas ideal, este término contiene el calor de solución física, las entalpías de las reacciones (a través de las pendientes con la temperatura de sus constantes) y la entalpía de exceso del modelo NRTL de electrolitos, de modo que el calor de absorción resulta del balance de entalpía de cualquier operación unitaria. El agua y la amina conservan el calor de vaporización del paquete para la parte $\partial\ln P^{\mathrm{sat}}/\partial T$ y suman $-RT^{2}\,\partial\ln(x\gamma)/\partial T$ de sus especies verdaderas. Las derivadas son diferencias centrales sobre especiaciones a $T \pm 0.01$ K. La entropía es coherente con la entalpía a través de $G^{R} = RT\sum_{i} x_{i}^{\mathrm{app}}\ln(f_{i}/f_{i}^{\mathrm{ref}})$, con las mismas fugacidades de referencia.

Un líquido sin amina toma la entalpía de los paquetes de electrolitos (gas ideal menos el calor de vaporización), más la entalpía de exceso de la salmuera cuando esa opción está activada (Sección [Almacenamiento de CO$_2$ (Duan–Sun)](#sec:ccus_storage)). La entalpía y la entropía del vapor son los valores de gas ideal más el residual de la raíz de vapor de Peng–Robinson, con los mismos $k_{ij}$ que las fugacidades del vapor: para el $\ce{CO2}$ a 40 °C y 30 bar, la entalpía residual es $-28.9$ kJ/kg (CoolProp: $-28.1$), y un compresor de $\ce{CO2}$ de 1.5 a 30 bar con 75 % de eficiencia consume 1425.4 kW (CoolProp: 1423.8 kW).

##### Densidad del líquido

La densidad del líquido proviene de un volumen molar sobre las fracciones molares aparentes:


<a id="eq:cap_density"></a>

\[
V = x_{W}V_{W}(T) + x_{A}V_{A}(T) + x_{W}x_{A}(k_{0} + k_{1}\theta)
      + x_{C}(k_{2} + k_{3}\theta),
  \qquad \theta = T - 298.15\,\mathrm{K},
  \qquad \rho = M/V\tag{35}
\]


donde W, A y C representan el agua, la amina y el $\ce{CO2}$, $V_{A} = A_{0} + A_{1}\theta$ y $V_{W}$ es un ajuste cuadrático a la densidad IAPWS-95 del agua a 0.1 MPa . El volumen molar aparente del $\ce{CO2}$ es cercano a cero (unos 0.4 cm$^{3}$/mol para la MEA): el carbamato y el bicarbonato que forma casi no ocupan espacio, y por eso un solvente cargado es más denso que uno pobre. Los parámetros se ajustaron a Amundsen, Øi y Eimer  para la MEA, a Han et al.  para la DEA y la MDEA, y a Freeman y Rochelle  junto con Samanta y Bandyopadhyay  para la PZ. Para la piperazina, $V_{A}$ y $k_{0}$ son constantes ajustadas de la solución acuosa y no representan el volumen de la piperazina líquida. La mezcla MDEA + PZ toma los términos de cada amina, el término de $\ce{CO2}$ ponderado por las fracciones molares de las aminas, y un término cruzado $x_{\mathrm{MDEA}}x_{\mathrm{PZ}}k_{MP}$ ajustado a mezclas pobres . Cualquier otro compuesto disuelto suma su propio volumen molar de líquido.

##### pH y fuerza iónica

El pH y la fuerza iónica de un líquido provienen de su especiación. El pH está en la escala de molalidad,


<a id="eq:cap_ph"></a>

\[
\mathrm{pH} = -\log_{10}\!\left(\frac{x_{\ce{H+}}\,\gamma_{\ce{H+}}^{*}}{M_{w}}\right)\tag{36}
\]


con el coeficiente de actividad del modelo convertido de la escala de fracción molar a la de molalidad.

##### Alcance y limitaciones

El paquete detecta la amina por su número CAS y, después, por su nombre (sin tener en cuenta mayúsculas, espacios ni puntuación). Según la lista de compuestos, toma uno de tres caminos:

- Agua con MEA, DEA, MDEA, PZ, o MDEA con PZ (sin iones ni sales): el modelo NRTL de electrolitos con equilibrio químico descrito más arriba.

- Agua y gases sin amina: un flash molecular, con la presión de vapor para el agua, la ley de Henry para $\ce{CO2}$ y $\ce{H2S}$ (también por debajo de su temperatura crítica cuando hay agua) y Peng–Robinson para el vapor.

- Agua con iones o sales y sin amina: la especiación de electrolitos del paquete de electrolitos base.

El paquete rechaza, con un mensaje en el flash, la AMP y toda mezcla de aminas distinta de MDEA + PZ, así como cualquier amina junto con iones o sales (sales termoestables, $\ce{Na+}$, $\ce{Cl-}$, etc.). El modelo no tiene parámetros para otros iones, y la especiación iónica del paquete base no incluye una química de aminas coherente con él.

Las principales limitaciones son:

- **Rangos de ajuste.** MEA: 15 y 30 % en masa (2.8 a 7.3 mol/kg), 313 a 393 K. DEA: 2 y 4 M, 303 a 353 K. MDEA: 298 a 363 K, con los calores a 322.5 y 372.9 K; por encima de 100 °C, la solubilidad se basa en la constante de protonación de Posey (datos hasta 150 °C) y en los calores. PZ: 1 a 12 mol/kg, 313 a 423 K. MDEA + PZ: los parámetros cruzados se basan en dos composiciones (7 m/2 m y 5 m/5 m) de 40 a 100 °C; por encima de 100 °C, la mezcla 7/2 resulta aproximadamente un factor de 2 por debajo de Xu . Presiones parciales de $\ce{CO2}$ de hasta 1.2 MPa (MEA hasta 500 kPa). Por encima de 120 °C, las constantes de carbamato de MEA y DEA de Austgen se extrapolan.

- **Piperazina sólida.** No se modela el hexahidrato sólido de PZ (ni, en soluciones muy ricas, el hidrato de $\mathrm{H^{+}PZCOO^{-}}$). Freeman  encuentra que la PZ de 8 a 10 mol/kg es insoluble por debajo de unos 0.22 a 0.25 mol de $\ce{CO2}$ por mol de alcalinidad a 21 °C y por debajo de unos 0.05 a 40 °C. En esas regiones, un flash devuelve un líquido que en realidad precipitaría.

- **Calor de absorción de la PZ a 120 °C.** Los calores diferenciales a 393 K de Kim (2007) están de 25 a 35 kJ/mol por encima del modelo, mientras que sus calores a 313 y 353 K y la pendiente con la temperatura de los datos de solubilidad sitúan el calor cerca de 70 a 82 kJ/mol. El calor del modelo para PZ 8 mol/kg a 0.5 mol/mol es 80, 73, 67 y 63 kJ/mol a 40, 80, 120 y 150 °C.

- **Cinética de la MDEA.** El flash es un flash de equilibrio. No se modela la reacción lenta del $\ce{CO2}$ con la MDEA en un absorbedor real; debe proporcionarla un modelo de columna basado en velocidades.

- **Par agua–DEA.** El par proviene de Posey, que lo ajustó a presiones totales no publicadas; la única verificación abierta es la entalpía de exceso de DEA + agua. Las presiones totales de Shin y Kim  a 393 K implican un coeficiente de actividad del agua de 2.5 con $x_{\ce{H2O}} = 0.23$, donde los dos pares agua–DEA publicados dan de 0.48 a 0.5, y por eso no se usaron.

- **Calores de la MEA.** El calor diferencial a 313 K resulta hasta 13 kJ/mol más exotérmico que la calorimetría de Mondal et al.  entre 0.2 y 0.45 mol/mol, mientras que los calores integrales de Arcis et al. a 322.5 K, que sigue el ajuste, están entre $-88$ y $-97$ kJ/mol.

- **Volatilidad de las aminas.** No se disponía de mediciones de la volatilidad de la MEA sobre soluciones cargadas; la MEA en el vapor se deduce de los parámetros agua–MEA y de la especiación (unos 1.9 Pa sobre MEA al 30 % en masa a 0.4 mol/mol y 40 °C). La MDEA en el vapor sobre mezclas ricas en MDEA resulta aproximadamente un 50 % por encima de los datos de Soames et al. (Tabla [16](#tab:capture_amine_volatility)).

- **Velocidad.** La especiación de la PZ, con once especies verdaderas, tarda aproximadamente el doble que la de la MEA; la de la mezcla MDEA + PZ, con trece, aproximadamente el triple que la de la MDEA sola.

##### Validación

Las Tablas [14](#tab:capture_co2_solubility) a [17](#tab:capture_density) comparan el paquete con datos experimentales. Se generaron con el script `validate.py` de la carpeta de ajuste del código fuente del paquete (`Capture/Fitting`), que llama al paquete distribuido en cada punto de datos: fugacidades del líquido, entalpías y densidades a la composición aparente de cada punto, sin flash. La misma carpeta contiene los archivos de datos (uno por fuente, con la cita, el DOI y el uso de cada fila), los scripts de ajuste y los resultados punto por punto.

La columna *Uso* indica cómo entró cada conjunto de datos en el paquete: *ajuste* significa que los parámetros se regresaron a ese conjunto, y *verificación* significa que solo se comparó. La presión parcial de $\ce{CO2}$ medida se convierte en fugacidad con el segundo coeficiente virial del $\ce{CO2}$ y se compara con la fugacidad del $\ce{CO2}$ del líquido; para los conjuntos de datos que informan la presión total, la presión parcial de $\ce{CO2}$ es la presión total menos la presión parcial del agua según la ley de Raoult. La columna de carga da la diferencia media entre la carga medida y la carga a la que el paquete alcanza la presión parcial medida. El calor integral de solución es la entalpía del líquido cargado menos la del líquido pobre y la del gas $\ce{CO2}$ a $T$ y $P$, por mol de $\ce{CO2}$; el calor diferencial es lo mismo sobre un paso de carga de 0.02 mol/mol.

Se dejaron fuera algunos puntos: los datos de Wagner et al. por encima de 500 kPa de $\ce{CO2}$, los demás datos de $\ce{CO2}$ por encima de 1.2 MPa, los datos de PZ y de MDEA + PZ por encima de 150 °C, y los calores de Arcis et al. más allá del límite de solubilidad de cada serie (incluidas las series de MEA cerca de 5 MPa a 372.9 K).

Varios conjuntos de datos no concuerdan con los demás, y el ajuste sigue a la mayoría:

- MDEA: los conjuntos de Dey et al., Zoghi et al. y Harris et al. se alejan un factor de 2 a 8 de los demás a la misma concentración y temperatura. A 313 K y unos 0.47 mol/mol, Dey et al. dan 8 kPa en MDEA al 30 % en masa, mientras que Leontiadis et al. dan 20 kPa en MDEA al 23.4 % en masa.

- PZ: los conjuntos de Bougie e Iliuta, Dash et al. y Suleman et al. difieren de los datos de la Universidad de Texas y de Maurer en uno a tres órdenes de magnitud en la presión parcial de $\ce{CO2}$ a la misma carga (para PZ 4.35 mol/kg a 0.77 mol/mol y 308 K, 1048 kPa frente a unos 3 kPa del modelo, que allí sigue a Dugas y Rochelle).

- DEA: Ghalib et al. y Suleman et al. no concuerdan entre sí entre 0.5 y 0.8 mol/mol a 313 K; el modelo queda hasta un 70 % por encima del primero y hasta un 30 % por debajo del segundo. Los puntos de Han y Wee, leídos como gramos de $\ce{CO2}$ por kg de solvente, quedan de 0.1 a 0.15 mol/mol por debajo del modelo cuando la DEA supera el 20 % en masa.

- MEA: cerca de 0.5 mol/mol, Jou et al. y Wagner et al. difieren en un factor de aproximadamente 2 a 313 K; el modelo queda entre ellos.

Los nombres cortos de las tablas remiten a las siguientes fuentes. Solubilidad de $\ce{CO2}$: Jou 1995 , Tong 2012 , Wagner 2013 , Dugas 2011 , Li 2015 , Bernhardsen 2019 , Ghalib 2016 , Suleman 2016 , Dash 2011 (DEA) , Han 2017 , Dey 2018 , Najafloo 2015 , Xiao 2018 , Shokouhi 2015 , Leontiadis 2019 , Zoghi 2012 , Shirazizadeh 2019 , Harris 2009 , Sairi 2015 , Arcis 2008, 2009 , Ermatchkov 2006 , Xu 2011 , Hilliard 2008 , Bougie 2011 , Dash 2011 (PZ) , Chen 2011 . Calores: Arcis 2008 a 2012 , Mondal 2017 , Ojala 2014  y Kim 2007, tabulado por Hilliard . Amina y agua: Belabbaci 2009 , Kim 2008 , Soames 2018 , Barreau 2007 , Li 2015 , Shin 2023 , Hilliard 2008 , Nguyen 2013 . Densidad: Amundsen 2009 , Han 2012 , Jayarathna 2012 , Freeman 2011 , Samanta 2006 , Muhammad 2009 , Derks 2005 , Derks 2008 , Speyer 2010 , Paul 2006 , Böttger 2009 , Kessler 2019 , Frailie 2014 .



<a id="tab:capture_co2_solubility"></a>



| Sistema | Fuente | Condiciones | Uso | $n$ | $p_{\mathrm{CO_2}}$ AAD (%) | Sesgo (%) | $|\ln|$ | AAD de la carga (mol/mol) |
|:---|:---|:---|:--:|---:|---:|---:|---:|---:|
| MEA | Jou 1995 | mol/kg, 313-393 K | ajuste | $17$ | $41$ | $+34$ | $0.31$ | $0.013$ |
| MEA | Tong 2012 | mol/kg, 313-393 K | verificación | $17$ | $35$ | $+7$ | $0.30$ | $0.019$ |
| MEA | Wagner 2013 | -7.3 mol/kg, 313-393 K | ajuste | $59$ | $14$ | $-8$ | $0.15$ | $0.008$ |
| MEA | Dugas 2011 | -13.0 mol/kg, 313-373 K | verificación | $50$ | $18$ | $+3$ | $0.19$ | $0.009$ |
| MEA | Li 2015 | mol/kg, 313-393 K | verificación | $31$ | $18$ | $-12$ | $0.21$ | $0.013$ |
| MEA | Bernhardsen 2019 | mol/kg, 313-393 K | verificación | $50$ | $20$ | $+3$ | $0.18$ | $0.009$ |
| DEA | Ghalib 2016 | mol/kg, 313-353 K | ajuste | $15$ | $29$ | $+8$ | $0.29$ | $0.025$ |
| DEA | Suleman 2016 | -6.4 mol/kg, 303-343 K | ajuste | $18$ | $15$ | $-4$ | $0.15$ | $0.016$ |
| DEA | Dash 2011 | mol/kg, 323 K | verificación | $11$ | $12$ | $-7$ | $0.13$ | $0.011$ |
| DEA | Han 2017 | -9.7 mol/kg, 298 K | verificación | $5$ | $65$ | $-64$ | $1.69$ | $0.111$ |
| MDEA | Dey 2018 | mol/kg, 313 K | ajuste | $9$ | $97$ | $+97$ | $0.67$ | $0.102$ |
| MDEA | Najafloo 2015 | -5.4 mol/kg, 313-358 K | ajuste | $29$ | $12$ | $-7$ | $0.13$ | $0.019$ |
| MDEA | Najafloo 2015, presión total | mol/kg, 298-348 K | verificación | $25$ | $15$ | $-13$ | $0.18$ | $0.019$ |
| MDEA | Xiao 2018 | mol/kg, 298-313 K | ajuste | $20$ | $20$ | $-19$ | $0.24$ | $0.044$ |
| MDEA | Shokouhi 2015 | mol/kg, 303-363 K | ajuste | $23$ | $12$ | $-2$ | $0.14$ | $0.017$ |
| MDEA | Leontiadis 2019 | -2.6 mol/kg, 298-333 K | verificación | $69$ | $14$ | $-13$ | $0.15$ | $0.019$ |
| MDEA | Suleman 2016 | -7.1 mol/kg, 303-343 K | verificación | $18$ | $40$ | $-6$ | $0.44$ | $0.065$ |
| MDEA | Zoghi 2012 | -8.1 mol/kg, 313-343 K | verificación | $17$ | $71$ | $-71$ | $1.40$ | $0.230$ |
| MDEA | Shirazizadeh 2019 | mol/kg, 313 K | verificación | $5$ | $6$ | $-5$ | $0.07$ | $0.008$ |
| MDEA | Harris 2009 | mol/kg, 313 K | verificación | $3$ | $83$ | $-83$ | $1.99$ | $0.285$ |
| MDEA | Sairi 2015 | mol/kg, 303 K | verificación | $3$ | $18$ | $-11$ | $0.20$ | $0.038$ |
| MDEA | Arcis 2008, 2009, límites de solubilidad | -3.6 mol/kg, 322-373 K | verificación | $8$ | $17$ | $+7$ | $0.16$ | $0.026$ |
| PZ | Dugas 2011 | -12.0 mol/kg, 313-373 K | ajuste | $43$ | $32$ | $+26$ | $0.26$ | $0.028$ |
| PZ | Ermatchkov 2006 | -4.4 mol/kg, 313-393 K | ajuste | $52$ | $16$ | $-9$ | $0.20$ | $0.015$ |
| PZ | Xu 2011 | -9.9 mol/kg, 354-423 K | ajuste | $123$ | $28$ | $+6$ | $0.27$ | $0.034$ |
| PZ | Hilliard 2008 | -5.2 mol/kg, 313-333 K | verificación | $62$ | $28$ | $+20$ | $0.25$ | $0.024$ |
| PZ | Bougie 2011 | -2.0 mol/kg, 287-313 K | verificación | $56$ | $61$ | $-38$ | $1.59$ | $0.125$ |
| PZ | Suleman 2016 | -6.0 mol/kg, 303-343 K | verificación | $15$ | $60$ | $-18$ | $0.78$ | $0.056$ |
| PZ | Dash 2011 | -7.2 mol/kg, 298-328 K | verificación | $293$ | $55$ | $-52$ | $1.42$ | $0.113$ |
| MDEA + PZ | Chen 2011 | m MDEA/2 m PZ, 313-373 K | ajuste | $13$ | $19$ | $-16$ | $0.24$ | $0.011$ |
| MDEA + PZ | Chen 2011 | m MDEA/5 m PZ, 313-373 K | ajuste | $13$ | $20$ | $+17$ | $0.18$ | $0.017$ |
| MDEA + PZ | Xu 2011 | m MDEA/2 m PZ, 373-423 K | verificación | $14$ | $51$ | $-51$ | $0.74$ | $0.111$ |
| MDEA + PZ | Xu 2011 | m MDEA/5 m PZ, 373-423 K | verificación | $10$ | $23$ | $-23$ | $0.28$ | $0.055$ |

Tabla 14: Presión parcial de CO$_2$ sobre aminas acuosas cargadas con CO$_2$: el paquete Captura de CO$_2$ frente a datos experimentales. pCO$_2$: 100 (calc/exp - 1) a la carga medida; $|\ln|$: media de $|\ln(\mathrm{calc}/\mathrm{exp})|$; carga: media de \|calc - exp\| de la carga a la que el paquete alcanza la pCO$_2$ medida. Cargas en mol de CO$_2$ por mol de amina (MDEA + PZ: por mol de MDEA + PZ).



ajuste: los parámetros del paquete se regresaron a estos datos; verificación: solo se compararon. La pCO$_2$ de los conjuntos de presión total es la presión total menos la presión parcial del agua (Raoult).



<a id="tab:capture_heat"></a>



| Sistema | Fuente | Calor | Condiciones | Uso | $n$ | AAD (kJ/mol) | Sesgo (kJ/mol) | Máx. (kJ/mol) |
|:---|:---|:---|:---|:--:|---:|---:|---:|---:|
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 322.5 K | ajuste | $46$ | $3.2$ | $+0.5$ | $11.2$ |
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 372.9 K | ajuste | $90$ | $3.9$ | $-1.3$ | $13.0$ |
| MEA | Mondal 2017 | diferencial | 7.0 mol/kg, 313.1 K | verificación | $10$ | $7.9$ | $-7.3$ | $12.4$ |
| MEA | Ojala 2014 | integral | 1.8-4.1 mol/kg, 298.0 K | verificación | $8$ | $2.1$ | $+2.0$ | $3.7$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 322.5 K | ajuste | $75$ | $3.3$ | $-0.1$ | $8.4$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 372.9 K | ajuste | $52$ | $4.3$ | $-1.2$ | $11.2$ |
| MDEA | Arcis 2008 | integral | 1.5-3.6 mol/kg, 322.5 K | ajuste | $61$ | $3.2$ | $+2.8$ | $6.5$ |
| MDEA | Arcis 2009 | integral | 1.5-3.6 mol/kg, 372.9 K | ajuste | $70$ | $3.8$ | $-3.6$ | $13.4$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 313.1 K | ajuste | $17$ | $6.0$ | $-5.1$ | $9.5$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 353.1 K | ajuste | $16$ | $7.1$ | $+6.7$ | $13.2$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 393.1 K | verificación | $14$ | $32.8$ | $+32.8$ | $45.8$ |

Tabla 15: Calor de absorción de CO$_2$ en aminas acuosas: el paquete Captura de CO$_2$ (entalpía del líquido cargado menos la del líquido pobre y la del gas CO$_2$) frente a datos calorimétricos, calc - exp en kJ/mol de CO$_2$.



Calor integral: desde carga cero hasta la carga medida; calor diferencial: entalpía molar parcial de absorción a la carga medida.



<a id="tab:capture_amine_volatility"></a>



| Sistema | Magnitud | Fuente | Condiciones | Uso | $n$ | AAD | Sesgo | Máx. | Unidad |
|:---|:---|:---|:---|:---|:--:|---:|---:|---:|:---|
| MEA + agua | presión total | Belabbaci 2009 | -363 K | ajuste | $72$ | $2.7$ | $-0.3$ | $6.4$ | % |
| MEA + agua | presión total | Kim 2008 | -373 K | ajuste | $86$ | $1.2$ | $-0.5$ | $5.3$ | % |
| MEA + agua | fracción de MEA en el vapor | Kim 2008 | -373 K | ajuste | $56$ | $13.7$ | $+1.4$ | $59.6$ | % |
| MDEA + agua | presión total | Kim 2008 | -373 K | ajuste | $58$ | $0.7$ | $+0.1$ | $3.0$ | % |
| MDEA + agua | temperatura de burbuja | Soames 2018 | -40 kPa | ajuste | $33$ | $0.8$ | $+0.2$ | $2.7$ | K |
| MDEA + agua | fracción de MDEA en el vapor | Soames 2018 | -40 kPa | ajuste | $25$ | $46.9$ | $+46.9$ | $105.1$ | % |
| MDEA + agua | temperatura de burbuja | Barreau 2007 | -90 kPa | verificación | $9$ | $1.6$ | $-0.3$ | $4.2$ | K |
| DEA + agua | entalpía de exceso | Li 2015 | K | verificación | $8$ | $5.2$ | $-4.5$ | $7.2$ | % |
| DEA + agua | presión total | Shin 2023 | K | no usado | $18$ | $35.4$ | $-35.4$ | $80.9$ | % |
| PZ | presión parcial de PZ | Hilliard 2008 | -5.0 mol/kg, 306-337 K | verificación | $46$ | $23.8$ | $-22.5$ | $47.6$ | % |
| PZ | presión parcial de PZ | Nguyen 2013 | mol/kg, 313-343 K | verificación | $7$ | $12.2$ | $+2.3$ | $24.6$ | % |
| PZ | presión parcial de PZ | Nguyen 2013, actividad | -10.0 mol/kg, 333 K | verificación | $4$ | $21.4$ | $-8.0$ | $34.4$ | % |
| MDEA + PZ | presión parcial de MDEA | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajuste | $28$ | $23.0$ | $+21.0$ | $55.5$ | % |
| MDEA + PZ | presión parcial de PZ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajuste | $28$ | $43.1$ | $-43.1$ | $57.9$ | % |
| MDEA + PZ | presión parcial de CO$_2$ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | verificación | $14$ | $10.4$ | $+3.9$ | $24.1$ | % |

Tabla 16: Equilibrio líquido-vapor de amina y agua: el paquete Captura de CO$_2$ frente a datos experimentales (amina + agua sin CO$_2$, y las presiones parciales de la amina sobre solventes sin carga y cargados).



DEA y PZ: los pares agua-amina se toman tal como se publicaron (Posey 1996; Hilliard 2008). Shin 2023 se informa, pero no se usa (véase el README de los datos de ajuste).



<a id="tab:capture_density"></a>



| Sistema | Fuente | Condiciones | Uso | $n$ | AAD (kg/m$^3$) | Sesgo (kg/m$^3$) | Máx. (kg/m$^3$) |
|:---|:---|:---|:---|:--:|---:|---:|---:|
| MEA | Amundsen 2009 | pobre y cargada, 298-353 K | ajuste | $103$ | $2.6$ | $+0.1$ | $7.2$ |
| DEA | Han 2012 | pobre y cargada, 298-393 K | ajuste | $278$ | $1.2$ | $-0.2$ | $4.6$ |
| DEA | Jayarathna 2012 | pobre y cargada, 293-423 K | verificación | $304$ | $3.8$ | $+3.8$ | $10.8$ |
| MDEA | Han 2012 | pobre y cargada, 298-393 K | ajuste | $271$ | $2.0$ | $-0.4$ | $8.2$ |
| MDEA | Jayarathna 2012 | pobre y cargada, 293-423 K | verificación | $247$ | $2.8$ | $+2.1$ | $11.5$ |
| PZ | Freeman 2011 | pobre y cargada, 293-333 K | ajuste | $147$ | $3.7$ | $+0.1$ | $17.4$ |
| PZ | Samanta 2006 | pobre, 298-333 K | ajuste | $32$ | $0.9$ | $-0.9$ | $2.5$ |
| PZ | Muhammad 2009 | pobre, 298-338 K | verificación | $27$ | $0.7$ | $-0.4$ | $1.0$ |
| PZ | Derks 2005 | pobre, 293-323 K | verificación | $19$ | $0.4$ | $-0.1$ | $0.7$ |
| PZ | Speyer 2010 | pobre, 293 K | verificación | $6$ | $0.2$ | $+0.2$ | $0.6$ |
| MDEA + PZ | Paul 2006 | pobre, 288-333 K | ajuste | $40$ | $1.7$ | $-1.4$ | $3.3$ |
| MDEA + PZ | Muhammad 2009 | pobre, 298-338 K | ajuste | $54$ | $2.4$ | $+1.7$ | $9.7$ |
| MDEA + PZ | Derks 2008 | pobre, 293-323 K | ajuste | $78$ | $1.4$ | $-1.4$ | $2.9$ |
| MDEA + PZ | Böttger 2009 | pobre, 289-303 K | ajuste | $24$ | $1.0$ | $-1.0$ | $2.1$ |
| MDEA + PZ | Kessler 2019 | pobre, 293-353 K | ajuste | $7$ | $3.9$ | $-3.9$ | $4.6$ |
| MDEA + PZ | Speyer 2010 | pobre, 293 K | ajuste | $37$ | $1.1$ | $-0.5$ | $3.1$ |
| MDEA + PZ | Frailie 2014 | pobre y cargada, 293-333 K | verificación | $16$ | $2.0$ | $-1.9$ | $4.9$ |

Tabla 17: Densidad de aminas acuosas, pobres y cargadas con CO$_2$: el paquete Captura de CO$_2$ frente a datos experimentales, calc - exp en kg/m$^3$.



MDEA + PZ: los parámetros de cada amina más un término MDEA-PZ ajustado a las mezclas pobres.

###### Campos de aplicación

- **Captura de CO$_2$ poscombustión:** diseño de absorbedores y regeneradores con MEA, PZ o MDEA + PZ, incluida la carga térmica del rehervidor a través del calor de absorción.

- **Remoción de CO$_2$ del gas natural y del gas de síntesis:** solventes de MDEA y de MDEA + PZ (solo equilibrio; el $\ce{H2S}$ no forma parte de la química).

- **Comparación de solventes:** capacidad de $\ce{CO2}$, curvas de presión parcial y calor de regeneración de los cinco solventes.

#### Transporte de CO$_2$ (Span-Wagner / PR) {#sec:ccus_transport}

##### Descripción general {#descripción-general-53}

El paquete de propiedades Transporte de CO$_2$ proporciona propiedades termodinámicas y de transporte de alta precisión para corrientes ricas en CO$_2$ en aplicaciones de tuberías y de transporte marítimo. Se usan dos regímenes de ecuación de estado según la pureza de la corriente:

- **CO$_2$ puro** ($x_{\ce{CO2}} > 0.9999$): ecuación de estado multiparamétrica de Span–Wagner , una formulación de la energía libre de Helmholtz de 42 términos que es el estándar de referencia de IUPAC/NIST para el CO$_2$.

- **CO$_2$ con impurezas** ($x_{\ce{CO2}} \leq 0.9999$): ecuación de estado de Peng–Robinson  con parámetros de interacción binaria específicos para el transporte ($k_{ij}$).

##### Ecuación de estado de Span–Wagner

La energía libre de Helmholtz adimensional se expresa como


<a id="eq:sw_helmholtz"></a>

\[
\frac{a(\rho,T)}{RT} = \alpha(\delta,\tau) = \alpha^{0}(\delta,\tau) + \alpha^{r}(\delta,\tau)\tag{37}
\]


donde $\delta = \rho/\rho_{c}$ y $\tau = T_{c}/T$ son la densidad reducida y la inversa de la temperatura reducida, con los parámetros críticos $T_{c} = 304.1282$ K, $P_{c} = 73.773$ bar, $\rho_{c} = 467.6$ kg/m$^{3}$.

La parte residual $\alpha^{r}$ contiene 42 términos : 7 polinómicos, 27 exponenciales, 5 gaussianos en forma de campana y 3 no analíticos:


<a id="eq:sw_residual"></a>

\[
\begin{multline}
  \alpha^{r}(\delta,\tau) =
    \sum_{i=1}^{7} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}
    + \sum_{i=8}^{34} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\delta^{c_{i}}} \\
    + \sum_{i=35}^{39} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\alpha_{i}(\delta-\varepsilon_{i})^{2} - \beta_{i}(\tau-\gamma_{i})^{2}}
    + \sum_{i=40}^{42} n_{i}\,\Delta^{b_{i}}\,\delta\,\psi
  \tag{38}
\end{multline}
\]


con $\Delta = \theta^{2} + B_{i}[(\delta-1)^{2}]^{a_{i}}$, $\theta = (1-\tau) + A_{i}[(\delta-1)^{2}]^{1/(2\beta_{i})}$ y $\psi = e^{-C_{i}(\delta-1)^{2} - D_{i}(\tau-1)^{2}}$. Todas las propiedades termodinámicas (presión, entalpía, entropía, capacidad calorífica, velocidad del sonido, coeficiente de fugacidad) se obtienen como derivadas analíticas de $\alpha(\delta,\tau)$. La densidad se determina por resolución iterativa de $P = \rho RT(1 + \delta\,\partial\alpha^{r}/\partial\delta)$.

El paquete obtiene la densidad, la entalpía, la entropía, la fugacidad, las capacidades caloríficas y la velocidad del sonido de Span–Wagner ($\ce{CO2}$ puro) o de Peng–Robinson con los $k_{ij}$ de transporte (mezclas, con $C_{p}$ y $C_{v}$ exactos de la ecuación de estado). Para el $\ce{CO2}$ puro, las capacidades caloríficas y la velocidad del sonido coinciden con la implementación de referencia (CoolProp) con un 0.00 % de diferencia en 12 puntos de las regiones de gas, líquido, fase densa y cercana al punto crítico; a 25 °C y 110 bar, la corriente muestra $C_{p} = 2.694$ kJ/(kg$\cdot$K), $C_{v} = 0.937$ kJ/(kg$\cdot$K) y $w = 456.4$ m/s, los valores del NIST. Para 95 % de $\ce{CO2}$ con 5 % de $\ce{N2}$, la $C_{p}$ de Peng–Robinson queda dentro de un 1 a 9 %, la $C_{v}$ queda de un 5 a un 10 % por debajo, y la velocidad del sonido queda dentro de un 4 % de un modelo de mezcla multiparamétrico.

##### Propiedades de transporte

###### Viscosidad

La correlación de Fenghour–Vesovic–Wakeham  descompone la viscosidad en contribuciones de gas diluido, de densidad inicial y residual:


<a id="eq:co2_visc"></a>

\[
\eta(\rho,T) = \eta_{0}(T) + \Delta\eta_{\mathrm{excess}}(\rho,T)\tag{39}
\]


Es válida para 200–1500 K y 0–300 MPa, con una incertidumbre $< 5$% en la mayor parte del rango.

###### Conductividad térmica

La correlación  de Vesovic et al. sigue una descomposición análoga:


<a id="eq:co2_cond"></a>

\[
\lambda(\rho,T) = \lambda_{0}(T) + \Delta\lambda_{\mathrm{excess}}(\rho,T) + \Delta\lambda_{\mathrm{crit}}(\rho,T)\tag{40}
\]


donde $\Delta\lambda_{\mathrm{crit}}$ es el aumento crítico. El paquete omite este término, por lo que cerca del punto crítico, donde es significativo, la conductividad calculada es baja. La viscosidad también se calcula sin un aumento crítico.

##### Modo de mezcla: Peng–Robinson con $k_{ij}$ de transporte

Para corrientes de CO$_2$ con impurezas, se usa la EOS de Peng–Robinson  con parámetros de interacción binaria tomados de la literatura para las impurezas habituales de las tuberías; el editor del paquete muestra la fuente de cada par. La Tabla [18](#tab:transport_kij) presenta los valores de $k_{ij}$ incluidos.



<a id="tab:transport_kij"></a>



| Par                       |  $k_{ij}$ |
|:--------------------------|------------:|
| $\ce{CO2}$–$\ce{N2}$  |  $0.0070$ |
| $\ce{CO2}$–$\ce{O2}$  |  $0.1140$ |
| $\ce{CO2}$–$\ce{Ar}$  |  $0.1150$ |
| $\ce{CO2}$–$\ce{H2S}$ |  $0.0974$ |
| $\ce{CO2}$–$\ce{H2O}$ |  $0.1896$ |
| $\ce{CO2}$–$\ce{SO2}$ |  $0.0440$ |
| $\ce{CO2}$–$\ce{CH4}$ |  $0.0919$ |
| $\ce{CO2}$–$\ce{H2}$  |  $0.0920$ |
| $\ce{CO2}$–$\ce{CO}$  |  $0.0490$ |
| $\ce{CO2}$–$\ce{NO2}$ |  $0.0500$ |
| $\ce{N2}$–$\ce{O2}$   | $-0.0119$ |
| $\ce{N2}$–$\ce{Ar}$   | $-0.0060$ |
| $\ce{N2}$–$\ce{H2}$   | $-0.0200$ |

Tabla 18: Parámetros de interacción binaria del paquete Transporte de CO$_2$



##### Rango de validez y validación {#rango-de-validez-y-validación-1}

| Propiedad | Rango recomendado |
|:---|:---|
| Temperatura | 216–1100 K (rango de validez de Span–Wagner) |
| Presión | 0–800 MPa (Span–Wagner) |
| Pureza del CO$_2$ | $> 90$ % molar para aplicaciones de tuberías |
| Impurezas | N$_2$, O$_2$, Ar, H$_2$S, H$_2$O, SO$_2$, CH$_4$, H$_2$, CO, NO$_2$ |

Envolvente de operación recomendada del PP Transporte de CO$_2$

###### Validación frente a NIST

La densidad del CO$_2$ puro calculada con Span–Wagner coincide con los datos de referencia del NIST WebBook con una diferencia de $< 0.01$% en todo el rango de fluido. Puntos de prueba específicos: 228.8 kg/m$^{3}$ a 350 K / 100 bar (supercrítico, desviación de $+0.003$%); 938.2 kg/m$^{3}$ a 280 K / 100 bar (líquido, desviación de $+0.001$%).

###### Campos de aplicación

- **Diseño de tuberías de CO$_2$:** cálculo de la envolvente de fases, propiedades de transporte en fase densa, detección de dos fases para el análisis de seguridad.

- **Trenes de compresión de CO$_2$:** cálculos de compresores isentrópicos y politrópicos con funciones de desviación de gas real.

- **Transporte marítimo:** propiedades del CO$_2$ licuado a baja temperatura y presión media.

- **Evaluación del impacto de las impurezas:** efecto del N$_2$, el O$_2$ y el H$_2$S sobre el comportamiento de fases y las propiedades de transporte.

#### Almacenamiento de CO$_2$ (Duan–Sun) {#sec:ccus_storage}

##### Descripción general {#descripción-general-54}

El paquete de propiedades Almacenamiento de CO$_2$ describe el $\ce{CO2}$ con agua y salmueras de cloruros en las condiciones del almacenamiento geológico: la inyección en acuíferos salinos, la recuperación mejorada de petróleo con CO$_2$ y la química de la salmuera que conduce al atrapamiento mineral. Los compuestos aparentes son el agua, el $\ce{CO2}$, otros gases y los iones o sales de la salmuera. Los iones y las sales no son volátiles y permanecen en el líquido.

El equilibrio de fases combina cuatro partes:

- el $\ce{CO2}$ en la fase acuosa, según el modelo de Duan y Sun , referido a una fase de $\ce{CO2}$ saturada de agua calculada con Peng–Robinson;

- el agua, según IAPWS-IF97 , con la corrección de Poynting y la ley de Raoult sobre las partículas disueltas;

- la fase rica en $\ce{CO2}$, según la ecuación de estado de Peng–Robinson , con un $k_{ij}$ $\ce{CO2}$–agua ajustado al contenido de agua del modelo de Spycher, Pruess y Ennis-King ;

- el $\ce{H2S}$ y los gases supercríticos, según la ley de Henry.

El flash es el algoritmo líquido–vapor estándar de DWSIM para un paquete molecular, ejecutado con estos coeficientes de fugacidad. Si un resultado PT tiene menos de $10^{-5}$ de vapor y su alimentación está por debajo de su punto de burbuja, se devuelve como todo líquido. Todos los parámetros están compilados en el paquete, que no lee archivos de datos.

##### CO$_2$ en la fase acuosa

Duan y Sun  escriben la solubilidad del $\ce{CO2}$ en una salmuera como


<a id="eq:duansun"></a>

\[
\ln m_{\ce{CO2}} = \ln\!\left(y_{\ce{CO2}}\,\varphi_{\ce{CO2}}\,P\right)
    - \frac{\mu_{\ce{CO2}}^{l(0)}}{RT} - \ln\gamma_{\ce{CO2}}\tag{41}
\]


donde $m_{\ce{CO2}}$ es la molalidad del $\ce{CO2}$ disuelto (mol/kg de $\ce{H2O}$), $P$ está en bar, $\mu^{l(0)}/RT$ es el potencial químico estándar del $\ce{CO2}$ disuelto (una función de 11 términos de $T$ y $P$ ajustada por Duan y Sun a datos de solubilidad), y $\gamma_{\ce{CO2}}$ es el coeficiente de actividad del $\ce{CO2}$ disuelto en la escala de molalidad, según su Ec. 9:


<a id="eq:duansun_gamma"></a>

\[
\ln\gamma_{\ce{CO2}} = 2\lambda\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + 2m_{\ce{Ca^{2+}}} + 2m_{\ce{Mg^{2+}}}\right)
    + \zeta\,m_{\ce{Cl-}}\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + m_{\ce{Ca^{2+}}} + m_{\ce{Mg^{2+}}}\right)
    - 0.07\,m_{\ce{SO4^{2-}}}\tag{42}
\]


donde $\lambda$ y $\zeta$ son los parámetros de interacción $\ce{CO2}$–$\ce{Na+}$ y $\ce{CO2}$–$\ce{Na+}$–$\ce{Cl-}$, funciones de $T$ y $P$ de la misma forma. Los iones fuera de estas clases se clasifican por carga: un catión monovalente cuenta como $\ce{Na+}$, un catión divalente como $\ce{Ca^{2+}}$, un catión de carga $z > 2$ como $z$ $\ce{Na+}$, un anión divalente como $\ce{SO4^{2-}}$ y cualquier otro anión como $|z|$ $\ce{Cl-}$.

Duan y Sun ajustaron $\mu^{l(0)}/RT$ tomando la fase de $\ce{CO2}$ como $\ce{CO2}$ puro diluido por agua a su presión de vapor, $y_{\ce{CO2}} =
(P - P_{w}^{\mathrm{sat}})/P$, y con el coeficiente de fugacidad del $\ce{CO2}$ puro según la ecuación de estado de Duan, Møller y Weare . El contenido real de agua de una fase de $\ce{CO2}$ en condiciones de yacimiento es varias veces $P_{w}^{\mathrm{sat}}/P$, y Peng–Robinson le da al $\ce{CO2}$ un coeficiente de fugacidad propio. Por eso, el paquete escribe la fugacidad del $\ce{CO2}$ en el líquido como


<a id="eq:storage_fco2"></a>

\[
f_{\ce{CO2}}^{L} = m_{\ce{CO2}}\,\gamma_{\ce{CO2}}\,
    \exp\!\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}\right) C(T,P),
  \qquad
  C(T,P) = \frac{f_{\ce{CO2}}^{\mathrm{PR}}(T,P)}
               {(P - P_{w}^{\mathrm{sat}})\,\varphi_{\ce{CO2}}^{\mathrm{Duan}}(T,P)}\tag{43}
\]


donde $f_{\ce{CO2}}^{\mathrm{PR}}$ es la fugacidad del $\ce{CO2}$ en una fase de $\ce{CO2}$ saturada de agua, calculada con la propia fase de Peng–Robinson del paquete sobre agua pura. Bajo una fase de $\ce{CO2}$, el flash devuelve entonces la solubilidad de Duan–Sun (dentro del 0.25 % en agua pura), y $C$ tiende a uno en el límite de gas ideal. El coeficiente de fugacidad que usa el flash es $\varphi_{\ce{CO2}}^{L} = f_{\ce{CO2}}^{L}/(x_{\ce{CO2}}P)$, donde $x_{\ce{CO2}}$ es la fracción molar aparente. Un líquido que no contiene agua ($\ce{CO2}$ denso) toma la fugacidad del $\ce{CO2}$ puro de la ecuación de estado de Span–Wagner .

##### Agua

La fugacidad del agua en el líquido es


<a id="eq:storage_fw"></a>

\[
f_{\ce{H2O}}^{L} = a_{w}\,P_{w}^{\mathrm{sat}}\,\varphi_{w}^{\mathrm{sat}}
    \exp\!\left[\frac{V_{w}\,(P - P_{w}^{\mathrm{sat}})}{RT}\right],
  \qquad
  a_{w} = \frac{1}{1 + M_{w}\sum_{i} m_{i}}\tag{44}
\]


con $P_{w}^{\mathrm{sat}}$ y el volumen del líquido $V_{w}$ de IAPWS-IF97 , $\varphi_{w}^{\mathrm{sat}}$ de la ecuación de estado del vapor en la saturación, y la suma sobre cada partícula disuelta (los iones de una sal se cuentan por separado, además del $\ce{CO2}$ disuelto y los demás solutos). El coeficiente de fugacidad es $\varphi_{\ce{H2O}}^{L} =
f_{\ce{H2O}}^{L}/(x_{\ce{H2O}}P)$, de modo que la dilución del agua por los solutos se cuenta una sola vez. La ley de Raoult no incluye un coeficiente osmótico: la presión de vapor del agua sobre NaCl 3.6 mol/kg resulta un 2.2 % alta (Tabla [24](#tab:storage_brine_vapour_pressure)).

##### Fase rica en CO$_2$

El vapor, o la fase densa rica en $\ce{CO2}$, sigue Peng–Robinson sobre los compuestos moleculares. El parámetro binario $\ce{CO2}$–agua $k_{ij} = 0.193$ se ajustó al contenido de agua de la fase de $\ce{CO2}$ dado por Spycher, Pruess y Ennis-King  de 288 a 373 K y de 75 a 500 bar (desviación media del 2.6 %); con $k_{ij} = 0$, el contenido de agua era de tres a cuatro veces demasiado alto por debajo de 310 K. Se toma la raíz con la menor energía de Gibbs, excepto para una fase rica en agua, que se mantiene en la raíz de vapor: por debajo de la temperatura crítica del $\ce{CO2}$ y por encima de su presión de vapor, la fase rica en $\ce{CO2}$ es un líquido, y su raíz de vapor sería un estado metaestable con una fugacidad aproximadamente un 50 % demasiado alta. La entalpía y la entropía residuales de esta fase provienen de las mismas fugacidades de Peng–Robinson.

##### Densidad del líquido

La densidad de un líquido acuoso se calcula por kilogramo de agua:


<a id="eq:storage_density"></a>

\[
V = \frac{1}{\rho_{w}(T,P)} + \sum_{s} m_{s}\,V_{\varphi,s}(T,P,m^{*})
      + m_{\ce{CO2}}\,V_{\varphi,\ce{CO2}}(T,P),
  \qquad
  \rho = \frac{1 + \sum_{s} m_{s}M_{s} + m_{\ce{CO2}}M_{\ce{CO2}}}{V}\tag{45}
\]


donde $\rho_{w}$ es la densidad del agua según IAPWS-IF97. La salmuera se toma como los cloruros de sus cationes (regla de Young), y cada volumen molar aparente $V_{\varphi,s}$ se evalúa a la fuerza iónica de toda la salmuera. Los volúmenes molares aparentes de NaCl, KCl, $\ce{CaCl2}$ y $\ce{MgCl2}$ son polinomios de 13 términos en $T$, $P$ y $\sqrt{m}$ ajustados a las densidades de Al Ghafri, Maitland y Trusler  (283 a 473 K, hasta 68 MPa y 6 mol/kg). El volumen molar aparente del $\ce{CO2}$ disuelto se ajustó a McBride-Wright, Maitland y Trusler  (274 a 449 K, hasta 70 MPa). Los demás iones se asignan por carga: un catión monovalente distinto de $\ce{Na+}$ y $\ce{K+}$ cuenta como $\ce{Na+}$, uno divalente como $\ce{Ca^{2+}}$ y uno trivalente como tres $\ce{Na+}$; un anión distinto de $\ce{Cl-}$ se toma como los cloruros de su carga con su propia masa. Dentro de $V_{\varphi}$, la temperatura, la presión y la molalidad se limitan a los rangos ajustados. Los demás solutos moleculares suman su propio volumen molar de líquido.

##### Entalpía y calor de solución

El $\ce{CO2}$ disuelto se sitúa sobre su referencia de gas ideal, más su entalpía molar parcial de solución, obtenida de la pendiente con la temperatura del potencial químico de Duan–Sun:


<a id="eq:storage_hsol"></a>

\[
\bar{H}_{\ce{CO2}} - H_{\ce{CO2}}^{\mathrm{ig}} = -RT^{2}
    \left[\frac{\partial}{\partial T}\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}
      + \ln\gamma_{\ce{CO2}}\right)\right]_{P,m}\tag{46}
\]


El resto del líquido toma la entalpía de los paquetes de electrolitos (gas ideal menos el calor de vaporización). La entalpía de exceso de la salmuera es una opción, desactivada por defecto: cuando está activada, $H^{E} = -RT^{2}\sum_{i}x_{i}\,\partial\ln\gamma_{i}/\partial T$ a partir del modelo NRTL de electrolitos sobre las especies verdaderas (el agua, los iones de las sales y los gases disueltos), y cada par catión–anión usa los parámetros del NaCl, cuyos términos de entalpía se ajustaron a la entalpía molar aparente relativa de las soluciones de NaCl de Pitzer, Peiper y Busey  (rms de 119 J/mol a 25 °C, 151 a 60 °C y 169 a 100 °C). Solo el NaCl está validado, y el KCl queda dentro de 260 J/mol de los datos de Parker  hasta 2.5 mol/kg. Con la opción activada, la capacidad calorífica de la salmuera se aleja de la medida (NaCl 5 mol/kg a 20 °C: 3.550 frente a 3.345 kJ/(kg$\cdot$K), y 3.197 con la opción desactivada), y por eso permanece desactivada. El vapor es el gas ideal más la entalpía residual de sus fugacidades de Peng–Robinson. Un líquido sin agua ($\ce{CO2}$ denso que un flash etiqueta como líquido) toma la entalpía de la ecuación de estado del vapor, de modo que su etiqueta no cambia su entalpía.

##### pH y especiación de carbonatos

El pH y la fuerza iónica de un líquido provienen de una especiación de carbonatos con su carbono disuelto total. La primera y la segunda constantes de disociación del ácido carbónico y el producto iónico del agua son las de Edwards et al. ; el balance de cargas con los iones fuertes de la salmuera fija $m_{\ce{H+}}$. Los iones toman coeficientes de actividad de Davies ,


<a id="eq:storage_davies"></a>

\[
\log_{10}\gamma_{i} = -A\,z_{i}^{2}\left(\frac{\sqrt{I}}{1 + \sqrt{I}}
    - 0.3\,I\right),
  \qquad A = 0.51,\tag{47}
\]


el $\ce{CO2}$ disuelto toma el coeficiente de Duan–Sun de la Ec. [42](#eq:duansun_gamma), y la actividad del agua es la de la Ec. [44](#eq:storage_fw). El pH es $-\log_{10}(\gamma_{\ce{H+}}
m_{\ce{H+}})$. La ecuación de Davies pierde precisión por encima de una fuerza iónica de unos 0.5 mol/kg, por lo que el pH de las salmueras concentradas es orientativo.

##### Atrapamiento mineral

El paquete informa el índice de saturación de los minerales carbonatados en la salmuera,


<a id="eq:storage_si"></a>

\[
\mathrm{SI} = \log_{10}\frac{\mathrm{IAP}}{K_{sp}(T)}\tag{48}
\]


donde IAP es el producto de actividad iónica de la especiación (coeficientes de Davies). $\mathrm{SI} > 0$ significa que la salmuera está sobresaturada y que el mineral puede precipitar; $\mathrm{SI} < 0$ significa que puede disolverse. Los productos de solubilidad se escriben en base $\ce{CO3^{2-}}$:


\[
\begin{alignat}
{2}
  $\ce{CaCO3}$             &\;$\ce{<=>}$\; $\ce{Ca^{2+} + CO3^{2-}}$
    &&\qquad \text{calcite~[Plummer1982]} \\
  $\ce{MgCO3}$             &\;$\ce{<=>}$\; $\ce{Mg^{2+} + CO3^{2-}}$
    &&\qquad \text{magnesite~[Benezeth2011]} \\
  $\ce{FeCO3}$             &\;$\ce{<=>}$\; $\ce{Fe^{2+} + CO3^{2-}}$
    &&\qquad \text{siderite~[Benezeth2009]} \\
  $\ce{CaMg(CO3)2}$        &\;$\ce{<=>}$\; $\ce{Ca^{2+} + Mg^{2+} + 2 CO3^{2-}}$
    &&\qquad \text{dolomite~[Benezeth2018]} \\
  $\ce{NaAlCO3(OH)2}$      &\;$\ce{<=>}$\; $\ce{Na+ + Al^{3+} + CO3^{2-} + 2 OH-}$
    &&\qquad \text{dawsonite~[ParkhurstAppelo2013]}
\end{alignat}
\]


con $\log_{10}K_{sp} = a + bT + c/T + d\log_{10}T + eT^{2} + f/T^{2}$. La calcita sigue a Plummer y Busenberg  (0 a 90 °C); la magnesita, la siderita y la dolomita siguen las mediciones de Benezeth et al. (50 a 200, 25 a 250 y 50 a 253 °C); y la dawsonita sigue la base de datos `llnl.dat` de PHREEQC , llevada a esta base con la segunda constante de disociación del ácido carbónico de Plummer y Busenberg y el producto iónico del agua de `llnl.dat`. Fuera de estos rangos, las correlaciones se extrapolan. El paquete no incluye especies de aluminio, por lo que la dawsonita tiene un producto de solubilidad, pero no un índice de saturación. La Tabla [25](#tab:storage_ksp) compara las correlaciones con `llnl.dat`.

##### Rango de validez y limitaciones



<a id="tab:storage_envelope"></a>



| Propiedad | Rango recomendado |
|:---|:---|
| Temperatura | 273–533 K (Duan–Sun); densidades ajustadas a 283–473 K |
| Presión | hasta 2000 bar (Duan–Sun); densidades ajustadas hasta 700 bar |
| Salinidad | NaCl hasta unos 6 mol/kg; para KCl, $\ce{CaCl2}$ y $\ce{MgCl2}$, véanse las limitaciones |
| Contenido de CO$_2$ | desde trazas hasta la saturación |
| Minerales | calcita, magnesita, siderita, dolomita (dawsonita: solo $K_{sp}$) |

Tabla 19: Envolvente de operación recomendada del PP Almacenamiento de CO$_2$



- Duan y Sun cuentan el $\ce{K+}$ como $\ce{Na+}$ y el $\ce{Mg^{2+}}$ como $\ce{Ca^{2+}}$ (Ec. [42](#eq:duansun_gamma)). En salmueras de KCl, $\ce{CaCl2}$ y $\ce{MgCl2}$, el efecto salino del modelo sobre el $\ce{CO2}$ es mayor que el medido, sobre todo a alta molalidad y baja temperatura: en promedio, la solubilidad queda un 18 % por debajo en KCl, un 11 % en $\ce{CaCl2}$ y un 10 % en $\ce{MgCl2}$ (Tabla [20](#tab:storage_co2_solubility)), y hasta un 24 % con 6 mol/kg de $\ce{CaCl2}$ y un 15 % con 5 mol/kg de $\ce{MgCl2}$.

- El flash no forma una fase de sal sólida. A 473 K y 1 bar, una salmuera puede secarse por completo, y el paquete no precipita la sal.

- El contenido de agua de la fase de $\ce{CO2}$ sigue a Spycher y Pruess y a los puntos de rocío de Kim et al. ; los datos Raman de Wang et al.  están muy por encima de ambos (Tabla [23](#tab:storage_water_in_co2)).

- El pH y los índices de saturación usan coeficientes de actividad de Davies y son orientativos por encima de una fuerza iónica de unos 0.5 mol/kg.

##### Validación

Las Tablas [20](#tab:storage_co2_solubility) a [25](#tab:storage_ksp) comparan el paquete con datos experimentales. Se generaron con el script `validate.py` de la carpeta de ajuste del código fuente del paquete (`Storage/Fitting`), que ejecuta unos 3000 flashes del paquete distribuido, uno o más por punto de datos; la misma carpeta contiene los archivos de datos con sus citas y DOI, los scripts de ajuste y los resultados punto por punto. En la columna *Uso*, *ajuste* significa que los parámetros se regresaron al conjunto de datos, y *verificación* significa que solo se comparó. No se ajustó ningún parámetro a los datos de solubilidad de $\ce{CO2}$: los parámetros de Duan–Sun son los publicados. Los conjuntos de datos de Song et al., Hebach et al., Kim et al. y Nasirzadeh et al. no se usaron en ningún ajuste.

El conjunto de NaCl de Mohammadian et al. está lejos de los demás conjuntos de NaCl (un 24 % por encima del modelo en promedio y hasta un 240 % en puntos aislados, frente a un 1.5 a 5 % para los demás) y se deja fuera del total de NaCl. También se dejan fuera los puntos de McBride-Wright et al. a 100 MPa (el ajuste llega hasta 70 MPa), los puntos de Kamps et al. sin $\ce{CO2}$, los conjuntos de KI y de $\ce{AlCl3}$ de Al Ghafri et al., y el conjunto 5 de Song et al., que repite los puntos sin $\ce{CO2}$ de los conjuntos 1 a 4 y se usa una vez como verificación de la salmuera.

Los nombres cortos de las tablas remiten a las siguientes fuentes. Solubilidad de $\ce{CO2}$: Messabeb 2016 , Koschel 2006 , Qin 2008 , Lucile 2012 , Tong 2013 , Messabeb 2017 , Wang 2019 , Mohammadian 2015 , Carvalho 2015 , Guo 2016 , Kamps 2007 . Densidad: Al Ghafri 2012 , Song 2013 , McBride-Wright 2015 , Hebach 2004 . Calor de solución: Koschel 2006 . Agua en la fase de $\ce{CO2}$: Kim 2012 , Wang 2018 . Presión de vapor de la salmuera: Nasirzadeh 2004 .



<a id="tab:storage_co2_solubility"></a>



| Sistema | Fuente | Uso | $n$ | AAD (%) | Sesgo (%) | Máx. (%) |
|:---|:---|:---|---:|---:|---:|---:|
| Agua | Messabeb 2016 | verificación | $4$ | $1.6$ | $-1.6$ | $2.8$ |
| Agua | Koschel 2006 | verificación | $8$ | $2.5$ | $+1.1$ | $5.4$ |
| Agua | Qin 2008 | verificación | $7$ | $4.1$ | $-4.1$ | $8.4$ |
| Agua | Lucile 2012 | verificación | $30$ | $3.0$ | $-0.8$ | $8.4$ |
| Agua | Tong 2013 | verificación | $5$ | $0.1$ | $0.0$ | $0.2$ |
| Agua | Messabeb 2017 | verificación | $8$ | $2.5$ | $-2.5$ | $3.8$ |
| Agua | Wang 2019 | verificación | $198$ | $1.6$ | $-0.7$ | $5.4$ |
| Agua | Mohammadian 2015 | verificación | $20$ | $1.0$ | $+0.7$ | $4.1$ |
| Agua | Carvalho 2015 | verificación | $66$ | $6.3$ | $-2.5$ | $30.8$ |
| Agua | Todos los conjuntos | verificación | $346$ | $2.6$ | $-1.0$ | $30.8$ |
| NaCl | Messabeb 2016 | verificación | $36$ | $3.7$ | $-3.2$ | $10.2$ |
| NaCl | Koschel 2006 | verificación | $14$ | $5.1$ | $-0.9$ | $13.7$ |
| NaCl | Wang 2019 | verificación | $306$ | $1.5$ | $-0.4$ | $7.7$ |
| NaCl | Mohammadian 2015 (fuera del total) | verificación | $49$ | $24.2$ | $+24.2$ | $237.8$ |
| NaCl | Carvalho 2015 | verificación | $44$ | $5.2$ | $-3.3$ | $13.8$ |
| NaCl | Guo 2016 | verificación | $180$ | $3.3$ | $-1.4$ | $11.0$ |
| NaCl | Todos los conjuntos | verificación | $580$ | $2.6$ | $-1.1$ | $13.8$ |
| KCl | Kamps 2007 | verificación | $98$ | $17.6$ | $-17.6$ | $35.6$ |
| CaCl$_2$ | Tong 2013 | verificación | $36$ | $8.3$ | $-7.9$ | $24.8$ |
| CaCl$_2$ | Messabeb 2017 | verificación | $36$ | $14.0$ | $-13.9$ | $39.7$ |
| CaCl$_2$ | Todos los conjuntos | verificación | $72$ | $11.1$ | $-10.9$ | $39.7$ |
| MgCl$_2$ | Tong 2013 | verificación | $39$ | $10.2$ | $-9.3$ | $33.5$ |

Tabla 20: Solubilidad del CO$_2$ en agua y en salmueras de cloruros: flash del paquete Almacenamiento de CO$_2$ frente a datos experimentales (desviación 100 (calc/exp - 1)). No se ajustó ningún parámetro del paquete a estos datos.



Mohammadian 2015 (NaCl) está lejos de los demás conjuntos de NaCl y se deja fuera del total de NaCl. Duan y Sun cuentan K+ como Na+ y Mg2+ como Ca2+ (su Ec. 9): en salmueras de KCl, CaCl$_2$ y MgCl$_2$, el efecto salino del modelo sobre el CO$_2$ es mayor que el medido, sobre todo a alta molalidad y baja temperatura.



<a id="tab:storage_density"></a>



| Líquido | Fuente | Uso | $n$ | AAD (kg/m$^3$) | Sesgo (kg/m$^3$) | Máx. (kg/m$^3$) |
|:---|:---|:---|---:|---:|---:|---:|
| Salmuera de NaCl | Al Ghafri 2012 | ajuste | $189$ | $0.39$ | $-0.01$ | $2.10$ |
| Salmuera de KCl | Al Ghafri 2012 | ajuste | $189$ | $0.37$ | $0.00$ | $1.84$ |
| Salmuera de CaCl$_2$ | Al Ghafri 2012 | ajuste | $197$ | $0.63$ | $-0.02$ | $3.10$ |
| Salmuera de MgCl$_2$ | Al Ghafri 2012 | ajuste | $204$ | $0.65$ | $0.00$ | $3.30$ |
| Salmuera de NaCl+KCl | Al Ghafri 2012 | verificación | $260$ | $0.45$ | $-0.33$ | $2.44$ |
| Salmuera de NaCl | Song 2013 | verificación | $100$ | $1.36$ | $-0.39$ | $3.83$ |
| CO$_2$ + agua | McBride-Wright 2015 | ajuste | $74$ | $0.21$ | $-0.04$ | $0.66$ |
| CO$_2$ + salmuera de NaCl | Song 2013 | verificación | $300$ | $1.59$ | $-1.46$ | $4.61$ |
| Agua saturada de CO$_2$ | Hebach 2004 | verificación | $205$ | $1.01$ | $-0.63$ | $2.14$ |

Tabla 21: Densidad del líquido de salmueras y de soluciones de CO$_2$: paquete Almacenamiento de CO$_2$ frente a datos experimentales (desviación calc - exp).





<a id="tab:storage_heat_of_solution"></a>



| Solvente | $T$ | Uso | $n$ | AAD (kJ/mol) | Sesgo (kJ/mol) | Máx. (kJ/mol) |
|:---|:---|:---|---:|---:|---:|---:|
| Agua | 323.1 K | verificación | $5$ | $0.33$ | $+0.05$ | $0.54$ |
| NaCl 1 mol/kg | 323.1 K | verificación | $4$ | $0.41$ | $+0.41$ | $1.23$ |
| NaCl 3 mol/kg | 323.1 K | verificación | $4$ | $0.12$ | $-0.10$ | $0.22$ |
| Agua | 373.1 K | verificación | $3$ | $0.30$ | $+0.30$ | $0.49$ |
| NaCl 1 mol/kg | 373.1 K | verificación | $3$ | $0.40$ | $+0.40$ | $0.57$ |
| NaCl 3 mol/kg | 373.1 K | verificación | $3$ | $0.23$ | $+0.23$ | $0.33$ |
| Todos |  | verificación | $22$ | $0.30$ | $+0.20$ | $1.23$ |

Tabla 22: Calor de solución del CO$_2$ en agua y en salmuera de NaCl a dilución infinita: paquete Almacenamiento de CO$_2$ (mezclador y calentador de vuelta a la temperatura de la alimentación) frente a Koschel et al. (2006), tomado como el promedio de $H_{mix}/x$(CO$_2$) de los tres puntos más diluidos de cada isoterma e isobara (desviación calc - exp).





<a id="tab:storage_water_in_co2"></a>



| Fuente    | Uso          |  $n$ |  AAD (%) | Sesgo (%) | Máx. (%) |
|:----------|:-------------|-------:|---------:|----------:|---------:|
| Kim 2012  | verificación | $25$ |  $7.3$ |  $-7.3$ | $12.1$ |
| Wang 2018 | verificación | $45$ | $34.1$ | $-34.1$ | $48.0$ |

Tabla 23: Contenido de agua de la fase rica en CO$_2$ sobre agua: flash del paquete Almacenamiento de CO$_2$ frente a datos experimentales (desviación 100 (calc/exp - 1)). El kij CO$_2$-agua de 0.193 se ajustó a la correlación de Spycher, Pruess y Ennis-King (2003), no a estos datos.



Kim 2012: temperaturas de rocío a 8.1, 10.1 y 20.1 MPa, de 283 a 312 K. Wang 2018: Raman in situ, de 313 a 473 K y de 10 a 50 MPa.



<a id="tab:storage_brine_vapour_pressure"></a>



| Salmuera           | Uso          |  $n$ | AAD (%) | Sesgo (%) | Máx. (%) |
|:-------------------|:-------------|-------:|--------:|----------:|---------:|
| NaCl 1.0684 mol/kg | verificación | $14$ | $0.1$ |   $0.0$ |  $0.4$ |
| NaCl 2.195 mol/kg  | verificación | $14$ | $0.4$ |  $+0.4$ |  $0.6$ |
| NaCl 3.5714 mol/kg | verificación | $14$ | $2.2$ |  $+2.2$ |  $2.6$ |
| Todas              | verificación | $42$ | $0.9$ |  $+0.9$ |  $2.6$ |

Tabla 24: Presión de vapor del agua sobre salmuera de NaCl, de 298 a 363 K: presión de burbuja de la salmuera con el paquete Almacenamiento de CO$_2$ frente a Nasirzadeh et al. (2004) (desviación 100 (calc/exp - 1)).



El paquete aplica la ley de Raoult a los iones disueltos (sin coeficiente osmótico).



<a id="tab:storage_ksp"></a>



| Mineral | Fuente | Rango ($^\circ$C) | 0 $^\circ$C | 25 $^\circ$C | 50 $^\circ$C | 100 $^\circ$C | 150 $^\circ$C |
|:---|:---|:---|---:|---:|---:|---:|---:|
| Calcita | Plummer y Busenberg 1982 | 0 a 90 | $-8.38$ | $-8.48$ | $-8.66$ | ($-9.27$) | ($-10.16$) |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-8.37$ | $-8.53$ | $-8.73$ | $-9.28$ | $-10.06$ |
| Magnesita | Benezeth et al. 2011 | 50 a 200 | ($-7.40$) | ($-7.80$) | $-8.26$ | $-9.35$ | $-10.57$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-7.62$ | $-8.08$ | $-8.53$ | $-9.46$ | $-10.51$ |
| Siderita | Benezeth et al. 2009 | 25 a 250 | ($-10.73$) | $-10.90$ | $-11.18$ | $-11.93$ | $-12.81$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-10.30$ | $-10.57$ | $-10.86$ | $-11.55$ | $-12.43$ |
| Dolomita | Benezeth et al. 2018 | 50 a 253 | ($-16.77$) | ($-17.19$) | $-17.82$ | $-19.52$ | $-21.63$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-17.78$ | $-18.23$ | $-18.74$ | $-20.01$ | $-21.66$ |
| Dawsonita | llnl.dat, K2 de Plummer y Busenberg | 0 a 200 | $-34.91$ | $-34.02$ | $-33.42$ | $-32.91$ | $-33.10$ |
|  | llnl.dat (PHREEQC) | 0 a 200 | $-34.89$ | $-34.04$ | $-33.44$ | $-32.83$ | $-32.89$ |

Tabla 25: Productos de solubilidad de los minerales carbonatados, $\log_{10} K_{sp}$ en base CO$_3^{2-}$ (MineralTrapping.cs), con la base de datos LLNL de PHREEQC llevada a la misma base para la comparación. Los valores entre paréntesis están fuera del rango de temperatura de la fuente.



La primera fila de cada mineral corresponde al paquete. Los valores de llnl.dat se llevan a la base CO$_3^{2-}$ con K2 y Kw de llnl.dat; la dawsonita del paquete toma K2 de Plummer y Busenberg (1982). Dolomita frente a las 14 constantes medidas de Benezeth et al. (2018), Tabla 6: desviación media de 0.35, sesgo de -0.02 y desviación máxima de 1.03 unidades logarítmicas.

###### Campos de aplicación

- **Inyección en acuíferos salinos:** solubilidad del $\ce{CO2}$, densidad de la salmuera y contenido de agua de la fase de $\ce{CO2}$ a las condiciones de $T$, $P$ y salinidad del yacimiento.

- **EOR con CO$_2$ y pozos de inyección:** comportamiento de fases $\ce{CO2}$–salmuera y calor de solución en el balance de energía.

- **Almacenamiento a largo plazo:** índices de saturación de los minerales carbonatados como evaluación preliminar del atrapamiento mineral (solo equilibrio; sin cinética de precipitación).

- **Integridad de pozos:** pH y química de carbonatos de la salmuera cerca del pozo.

#### PC-SAFT para polímeros {#sec:pcsaft_polymers}

##### Descripción general {#descripción-general-55}

La ecuación de estado Perturbed-Chain SAFT  escribe la energía de Helmholtz residual de una mezcla como la suma de una referencia de cadena rígida, una contribución de dispersión y, para las especies que forman puentes de hidrógeno, un término de asociación :


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
    + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


donde cada molécula es una cadena de $m$ esferas tangentes de diámetro $\sigma$ y energía de dispersión $\varepsilon/k$. DWSIM extiende el modelo a los polímeros escalando el número de segmentos con la masa molar, agregando salvaguardas numéricas que mantienen estable la solución con los números de segmentos muy grandes de una macromolécula, inicializando el flash líquido–líquido para que una solución de polímero se separe en fases sin una estimación manual, y proporcionando propiedades de transporte para las fases que contienen polímeros. El tratamiento de los polímeros sigue a Tumakaka et al.  y el trabajo sobre parámetros de Tihic et al.  y de Kontogeorgis y Folas .

##### Número de segmentos y parámetros de componentes puros

Un polímero de masa molar media en número $M_n$ es una cadena cuyo número de segmentos crece linealmente con la masa molar. DWSIM almacena una relación específica por masa molar $(m/M)$ por unidad repetitiva y calcula


<a id="eq:pcsaft_msegment"></a>

\[
m = \left(\frac{m}{M}\right) M_n\tag{50}
\]


de modo que una sola fila de parámetros sirve para cualquier longitud de cadena; las moléculas pequeñas conservan su $m$ absoluto tabulado. Cada polímero solo necesita tres parámetros de componente puro: la relación $(m/M)$, el tamaño de segmento $\sigma$ y la energía $\varepsilon/k$, todos referidos a la unidad repetitiva. La Tabla [26](#tab:pcsaft_polymers) lista los polímeros incorporados. Las constantes críticas del pseudocomponente inyectado solo sirven de punto de partida para las estimaciones iniciales; la fugacidad de PC-SAFT usa exclusivamente $(m/M)$, $\sigma$ y $\varepsilon/k$.



<a id="tab:pcsaft_polymers"></a>



| Polímero | $m/M$ (mol/g) | $\sigma$ (Å) | $\varepsilon/k$ (K) | Asociación |
|:---|:--:|:--:|:--:|:---|
| Polietileno (HDPE) | 0.0263 | 4.0217 | 252.0 | ninguna |
| Polietileno (LDPE) | 0.0263 | 4.0217 | 249.5 | ninguna |
| Polipropileno | 0.02305 | 4.1000 | 217.0 | ninguna |
| Polibuteno | 0.0140 | 4.2000 | 230.0 | ninguna |
| Poliisobuteno | 0.02350 | 4.1000 | 265.5 | ninguna |
| Poliestireno | 0.0190 | 4.1071 | 267.0 | ninguna |
| Poli(acetato de vinilo) | 0.03211 | 3.3972 | 204.65 | ninguna |
| Polidimetilsiloxano | 0.0324 | 3.5310 | 204.9 | ninguna |
| Poli(metacrilato de n-butilo) | 0.0241 | 3.8840 | 264.7 | ninguna |
| Polibutadieno | 0.0245 | 4.0970 | 288.84 | ninguna |
| Poli($\alpha$-metilestireno) | 0.0204 | 4.2040 | 354.05 | ninguna |
| Poli(metacrilato de metilo) | 0.0270 | 3.5530 | 264.60 | ninguna |
| Poli(acrilato de metilo) | 0.0292 | 3.5110 | 268.3 | ninguna |
| Poli(etilenglicol) | 0.0192 | 4.0890 | 322.2 | 4C/ether |

Tabla 26: Parámetros PC-SAFT de los polímeros incorporados (por unidad repetitiva)



Para la mayoría de los polímeros, $\sigma$ y $\varepsilon/k$ se toman como los valores asintóticos de masa molar alta, lo que es preciso en el rango macromolecular. Para los glicoles, $\sigma$ y $\varepsilon/k$ dependen realmente de la masa molar, por lo que el rango de los oligómeros requiere parámetros específicos por masa molar en lugar de la única fila incluida.

##### Asociación con multiplicidad de sitios

Para un polímero con enlaces de hidrógeno, el término de asociación usa el modelo de sitios de Chapman y Huang–Radosz . La fuerza de asociación entre el sitio $A$ de la molécula $i$ y el sitio $B$ de la molécula $j$ es


<a id="eq:pcsaft_delta"></a>

\[
\Delta^{A_i B_j} = d_{ij}^{3}\, g_{ij}^{\mathrm{hs}}\, \kappa^{A_i B_j}
    \left[ \exp\!\left(\frac{\varepsilon^{A_i B_j}}{kT}\right) - 1 \right]\tag{51}
\]


donde $\kappa$ y $\varepsilon$ son el volumen y la energía de asociación, y $g_{ij}^{\mathrm{hs}}$ es la función de distribución radial de esferas duras. Las asociaciones cruzadas entre especies distintas usan las reglas de combinación estándar, $\varepsilon^{A_i B_j} = \tfrac{1}{2}(\varepsilon^{A_i}+\varepsilon^{B_j})$ y una media geométrica de $\kappa$ escalada por los tamaños de los segmentos.

La fracción $X^{A_i}$ de sitios del tipo $A$ de la molécula $i$ que *no* están enlazados se obtiene del balance de acción de masas


<a id="eq:pcsaft_xa"></a>

\[
X^{A_i} = \left[ 1 + \sum_{j} \rho\, x_j \sum_{B_j}
    n_{B_j}\, X^{B_j}\, \Delta^{A_i B_j} \right]^{-1}\tag{52}
\]


donde $\rho$ es la densidad numérica, $x_j$ la fracción molar y $n_{B_j}$ la *multiplicidad* del tipo de sitio $B$, es decir, cuántos sitios idénticos de ese tipo tiene cada molécula. La contribución de asociación a la energía de Helmholtz es entonces


<a id="eq:pcsaft_aassoc"></a>

\[
\tilde{a}^{\mathrm{assoc}} = \sum_i x_i \sum_{A_i} n_{A_i}
    \left[ \ln X^{A_i} - \frac{X^{A_i}}{2} + \frac{1}{2} \right] .\tag{53}
\]


La multiplicidad $n$ permite que un solo tipo de sitio donador y un solo tipo de sitio aceptor representen muchos sitios idénticos, y eso es lo que hace tratable una cadena asociante larga: sin ella, una molécula con cientos de sitios de enlace necesitaría un sistema de fracciones de sitio igual de grande. Se admiten tres esquemas: *2B* (un donador y un aceptor), *4C* (dos donadores y dos aceptores) y *4C/ether*, el modelo del poli(etilenglicol) de Kontogeorgis y Folas . En el esquema 4C/ether, los dos grupos hidroxilo terminales aportan dos sitios donadores y dos aceptores, y cada oxígeno de éter a lo largo de la cadena principal añade un sitio aceptor, con un número que crece con la masa molar según


<a id="eq:peg_ether"></a>

\[
N_{\mathrm{ether}} = 0.022\, M_n - 1.409 .\tag{54}
\]


Por lo tanto, el poli(etilenglicol) se representa con dos sitios donadores y $2 + N_{\mathrm{ether}}$ sitios aceptores, todos con el mismo volumen de asociación $\kappa = 0.0235$ y la misma energía $\varepsilon/k = 2080$ K.

##### Tratamiento numérico con números de segmentos altos

Tres salvaguardas mantienen estable el cálculo cuando $m$ es grande.

###### Fugacidad logarítmica

El coeficiente de fugacidad de una macromolécula se anula por subdesbordamiento en doble precisión, porque $\ln\varphi_i$ es del orden del número de segmentos y puede alcanzar en magnitud desde varios cientos hasta algunos miles. Por eso DWSIM trabaja con el *logaritmo* del coeficiente de fugacidad en todo el cálculo, y la relación de reparto entre fases se obtiene como


<a id="eq:pcsaft_kvalue"></a>

\[
K_i = \exp\!\left( \ln\varphi_i^{\,L} - \ln\varphi_i^{\,V} \right)\tag{55}
\]


en lugar de como un cociente $\varphi_i^{L}/\varphi_i^{V}$ de dos números que se redondean ambos a cero.

###### Raíz de densidad acotada

La densidad reducida (fracción de empaquetamiento $\eta$) se halla acotando los cambios de signo de $P - P_{\mathrm{calc}}(\eta)$ en el intervalo físico $(0,\,0.7405)$ y seleccionando la raíz del líquido (la de mayor $\eta$) o la del vapor (la de menor $\eta$). Así se evitan las raíces espurias de baja densidad y la singularidad de empaquetamiento compacto en las que puede caer un minimizador de objetivo cuadrático en una fase rica en polímero.

###### Resolución acotada de las fracciones de sitio

Las fracciones de sitio de la Ecuación [52](#eq:pcsaft_xa) se resuelven por sustitución sucesiva amortiguada, que por construcción mantiene cada fracción en $(0,1]$. Un minimizador sin restricciones puede devolver una fracción negativa y convertir los términos $\ln X^{A_i}$ en un valor no numérico, sobre todo en una cadena asociante con un número de segmentos alto.

##### Equilibrio líquido–líquido

Una solución de polímero se separa en dos fases a una dilución extrema en base molar (la fracción molar del polímero en el límite de fases puede ser del orden de $10^{-5}$), a la que la búsqueda de estabilidad habitual a partir de estimaciones de componentes puros no llega. DWSIM inicializa la separación a partir de la *espinodal* de la ecuación de estado: el límite de estabilidad intrínseca se localiza a partir de la derivada analítica respecto a la composición del coeficiente de fugacidad logarítmico, y las dos estimaciones de líquido se colocan justo fuera de esa ventana. Luego la separación se converge descendiendo directamente por la energía de Gibbs bifásica, lo que se aleja de la solución trivial (monofásica) en la que colapsaría un paso simple de sustitución sucesiva o de Newton sobre los residuos. La identidad de las fases se juzga en base *másica*, ya que los dos líquidos de un sistema de polímero son casi indistinguibles por la fracción molar pero están bien separados por la fracción másica. Con esta inicialización, la brecha de miscibilidad se alcanza automáticamente tanto con el flash dedicado Simple LLE como con el flash general Nested Loops (VLLE) que usa una corriente de materia, y no hace falta estimar las fases a mano.

##### Propiedades de las fases que contienen polímero

La densidad de una fase polimérica proviene de la ecuación de estado, $\rho = PM/(ZRT)$, con la compresibilidad $Z$ de PC-SAFT, y no de una correlación para masas molares bajas. Las propiedades de transporte usan los datos que el usuario proporciona para cada compuesto cuando existen. Cuando un polímero no tiene datos, se usa una estimación específica de cada polímero en lugar de una correlación de estados correspondientes, ya que esta última se basa en las constantes críticas del polímero, que son solo valores provisionales: la conductividad térmica del líquido se obtiene de una curva reducida de Van Krevelen anclada en el valor a 298 K, y la tensión superficial, de un valor de referencia a 293 K con una pendiente lineal con la temperatura. Las propiedades de transporte de la mezcla se combinan en base de fracción másica, de forma logarítmica (Arrhenius) para la viscosidad, cuyos valores abarcan varios órdenes de magnitud, y de forma lineal para la conductividad térmica y la tensión superficial. Un promedio por fracción molar haría que la fracción molar ínfima del polímero borrara la contribución del polímero.

##### Polidispersidad

Un polímero real es una mezcla de longitudes de cadena, no una sola masa molar. La herramienta Caracterización de polímeros (*Polymer Characterization*), en el menú Herramientas (*Tools*), discretiza una distribución de masas molares en un número pequeño de pseudocomponentes de la misma química y distinta masa molar, de modo que una muestra polidispersa se puede modelar directamente. Se ofrecen dos distribuciones, Schulz-Zimm (una distribución Gamma) y log-normal; en ambas se introducen la masa molar media en número $M_n$ y el índice de polidispersidad $M_w/M_n$. Las masas molares y las fracciones molares de los cortes se eligen de modo que las masas molares medias en número y en peso de los cortes sean iguales a los objetivos. Los cortes comparten los parámetros del polímero base y solo difieren en la masa molar (y por tanto en el número de segmentos), y el flash líquido–líquido los reparte entre una fase diluida y una concentrada, de modo que fracciona las longitudes de cadena entre las dos.

##### Copolímeros

PC-SAFT también modela copolímeros aleatorios y alternados, según Gross, Spuhl, Tumakaka y Sadowski . Un copolímero se trata al nivel de los *segmentos* de sus unidades repetitivas: los términos de cadena dura y de dispersión se suman sobre los tipos de segmento y no sobre moléculas enteras, de modo que un copolímero de unidades repetitivas R y S reutiliza los parámetros de componente puro de los dos homopolímeros. Se define por las dos unidades repetitivas, la composición del copolímero (la fracción másica de cada unidad repetitiva) y la masa molar media en número; el número de segmentos de cada tipo se obtiene de $m_{iR} = w_{iR}\,M\,(m/M)_R$, y la fracción de enlaces entre segmentos iguales y distintos queda fijada por la composición. Las interacciones segmento–segmento entre segmentos distintos usan las mismas reglas de combinación que los homopolímeros, con los parámetros de interacción binaria segmento–segmento, incluida una corrección interna de la unidad repetitiva, que se leen de la tabla de parámetros de interacción por los números CAS de los segmentos (por ejemplo, la corrección etileno–propileno $k_{ij} = -0.009$ del poli(etileno-co-propileno)). Un copolímero se construye con la herramienta Caracterización de polímeros (*Polymer Characterization*) eligiendo las dos unidades repetitivas, la fracción másica y la secuencia, y luego participa en los equilibrios vapor–líquido y líquido–líquido como cualquier otro compuesto.

##### Validación

###### Soluciones de polímeros no asociantes (líquido–líquido)

La Tabla [27](#tab:pcsaft_polymer_val) compara el modelo con datos de punto de nube de la literatura. Las presiones de nube de polipropileno/$n$-pentano y de polietileno de alta densidad/etileno reproducen las mediciones de Tumakaka et al.  con diferencias de unos pocos bar y de unas pocas decenas de bar, respectivamente, y la temperatura crítica superior de solución del poli(metacrilato de metilo)/1-clorobutano coincide con la cúpula de Kontogeorgis y Folas  con una diferencia de unos dos kelvin.



<a id="tab:pcsaft_polymer_val"></a>



| Sistema | Magnitud | Experimento | Modelo |
|:---|:---|:---|:---|
| PP/$n$-pentane ($M_w$ 50.4 kg/mol) | $P$ de nube, 5 % en peso, 177/187/197 °C | 47/59/73 bar | 48/62/72 bar |
| HDPE/ethylene ($M_w$ 118 kg/mol) | $P$ de nube, 5 % en peso, 140/150/170 °C | 1850/1780/1650 bar | 1850/1750/1650 bar |
| PMMA/1-chlorobutane ($M_w$ 36.5 kg/mol) | UCST ($k_{ij} = -0.0032$) | $\approx 281$ K | $\approx 283$ K |

Tabla 27: Validación del ELL de polímeros con PC-SAFT



###### Sistemas asociantes (asociación cruzada)

El término de asociación gobierna toda mezcla en la que dos componentes forman enlaces de hidrógeno, incluidas las soluciones acuosas de polímeros, y se valida por separado. Los sitios distintos se asocian de forma cruzada solo entre un donador y un aceptor, y el potencial químico de asociación se deriva de la energía de Helmholtz de asociación siempre que dos o más compuestos se asocian, de modo que el modelo cumple la relación de Gibbs-Duhem. La Tabla [28](#tab:pcsaft_assoc_val) compara los puntos de burbuja del agua con metanol y etanol, calculados con los $k_{ij}$ agua–alcohol incluidos en la tabla de parámetros (metanol $-0.06$, etanol $-0.035$, 1-propanol $-0.04$), con datos isobáricos de Yang et al.  y Kamihama et al. . Las temperaturas de burbuja coinciden con diferencias de hasta 0.7 K, y las composiciones del vapor, con diferencias de hasta 0.03 en fracción molar. Con estos $k_{ij}$, los tres alcoholes permanecen miscibles con el agua en todo el intervalo de composiciones a 298 K, como ocurre en la realidad. El agua de dos sitios de la tabla de parámetros no puede reproducir a la vez el equilibrio vapor-líquido y los coeficientes de actividad a dilución infinita de los alcoholes en agua; los $k_{ij}$ siguen los datos vapor-líquido. La misma asociación cruzada da al poli(etilenglicol) en agua el *signo* correcto de la desviación de la ley de Raoult: la actividad del agua queda por debajo del valor ideal a cualquier composición y masa molar, y esa desviación negativa es la que hace que el polímero sea soluble en agua.



<a id="tab:pcsaft_assoc_val"></a>



| Sistema | $x_w$ | $T$ exp. (K) | $T$ modelo (K) | $y_w$ exp. | $y_w$ modelo |
|:---|---:|---:|---:|---:|---:|
| metanol + agua, 37.5 kPa | 0.181 | 316.24 | 316.48 | 0.078 | 0.071 |
|  | 0.550 | 322.68 | 322.63 | 0.231 | 0.218 |
|  | 0.926 | 337.78 | 337.72 | 0.596 | 0.623 |
| etanol + agua, 101.3 kPa | 0.099 | 351.26 | 350.56 | 0.100 | 0.083 |
|  | 0.430 | 352.39 | 352.75 | 0.312 | 0.312 |
|  | 0.910 | 359.70 | 360.01 | 0.559 | 0.589 |

Tabla 28: Validación de la asociación cruzada con PC-SAFT: puntos de burbuja de agua + alcohol (fracción molar de agua en el líquido $x_w$, fracción molar de agua en el vapor $y_w$)



###### Copolímeros

El modelo de copolímeros a nivel de segmentos reproduce los dos límites de homopolímero e interpola entre ellos. Una solución de poli(etileno-co-propileno) en $n$-pentano se separa en una fase rica en polímero cuya composición queda entre las de las soluciones de polietileno y de polipropileno a la misma temperatura y presión, con el parámetro interno etileno–propileno incluido y los parámetros homopolímero–disolvente.

##### Rango de validez y limitaciones

El modelo de polímeros es preciso para sistemas polímero–disolvente no asociantes y con interacciones débiles, en los que un solo parámetro de interacción binaria pequeño $k_{ij}$ describe la mezcla, y para el equilibrio vapor–líquido de esos sistemas. Conviene tener en cuenta algunas limitaciones. Los sistemas acuosos con enlaces de hidrógeno fuertes solo se reproducen de forma semicuantitativa. La asociación cruzada está incluida y da el signo correcto de la desviación de la idealidad, pero la regla de combinación de media aritmética fija la energía de asociación cruzada en el promedio de las dos energías de autoasociación, que es más débil que la autoasociación del agua; por eso la rama vapor–líquido rica en agua del poli(etilenglicol) en agua medida por Herskowitz y Gottlieb  todavía necesita un $k_{ij}$ ajustado para lograr una concordancia cuantitativa, el comportamiento líquido–líquido experimental de lazo cerrado no se reproduce, y el equilibrio vapor–líquido agua–alcohol necesita los pequeños $k_{ij}$ incluidos para los alcoholes comunes. Los oligómeros requieren valores de $\sigma$ y $\varepsilon/k$ específicos por masa molar en lugar de los valores asintóticos incluidos. Un polímero polidisperso se introduce como varios pseudocomponentes, que la herramienta Caracterización de polímeros (*Polymer Characterization*) genera a partir de una distribución Schulz-Zimm o log-normal, y el tratamiento de copolímeros se limita a dos unidades repetitivas.

#### Líquidos iónicos (PC-SAFT) {#sec:ionic_liquids}

##### Descripción general {#descripción-general-56}

El paquete de propiedades Líquidos iónicos (PC-SAFT) (*Ionic Liquids (PC-SAFT)*), de DWSIM Patreon, describe los líquidos iónicos que se usan como disolventes físicos para $\ce{CO2}$, $\ce{H2S}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ y agua: la eliminación de $\ce{CO2}$ del gas natural, el gas de síntesis o el biogás, en la que el gas se disuelve en el líquido sin reaccionar y se libera de nuevo al bajar la presión o con un calentamiento moderado . Es el paquete PC-SAFT de la Sección [PC-SAFT para polímeros](#sec:pcsaft_polymers) con dos tablas de parámetros propias y una regla de viscosidad para las fases que contienen un líquido iónico. La ecuación de estado, el flash y las propiedades calóricas son los del paquete PC-SAFT.

Cada líquido iónico es un único compuesto neutro, el par iónico, con dos sitios de asociación (esquema 2B: un donador y un aceptor). El paquete incluye 29 líquidos iónicos:

- tetrafluoroboratos de imidazolio \[emim\], \[bmim\], \[hmim\] y \[omim\]\[BF$_4$\];

- hexafluorofosfatos \[bmim\], \[hmim\] y \[omim\]\[PF$_6$\];

- bis(trifluorometilsulfonil)imidas \[emim\], \[bmim\], \[hmim\], \[omim\] y \[dmim\]\[Tf$_2$N\], \[bmpyrr\]\[Tf$_2$N\], \[N4111\]\[Tf$_2$N\] y \[P66614\]\[Tf$_2$N\];

- trifluorometanosulfonatos \[emim\], \[bmim\] y \[hmim\]\[OTf\];

- acetatos \[emim\] y \[bmim\]\[Ac\];

- dicianamidas, tiocianatos y tricianometanuros de \[emim\] y \[bmim\] (\[DCA\], \[SCN\], \[TCM\]);

- , \[bmim\]\[MeSO$_4$\] y \[P66614\]\[Cl\].

Los compuestos se instalan con el paquete (un archivo de compuesto para cada uno, en la carpeta `addcomps`) y aparecen en la lista de compuestos como cualquier otro. El paquete también proporciona parámetros PC-SAFT para $\ce{H2}$, que la tabla PC-SAFT general no tiene.

Los acetatos absorben $\ce{CO2}$ y $\ce{H2S}$ químicamente, y el paquete no representa esa reacción: sus pares con $\ce{CO2}$ y $\ce{H2S}$ no tienen ningún parámetro ajustado, y las solubilidades predichas de estos dos gases en los acetatos quedan muy por debajo de las medidas. Los acetatos se pueden usar con los demás solutos.

##### Parámetros de los compuestos puros

El número de segmentos $m$, el diámetro de segmento $\sigma$ y la energía de dispersión $\varepsilon/k$ de cada líquido iónico se ajustaron a las densidades del líquido de la base de datos NIST ILThermo  en función de la temperatura y la presión (hasta 400 puntos por líquido iónico, 250–480 K y hasta 300 MPa) y, con un peso pequeño, a las entalpías de vaporización. La energía y el volumen de asociación son los mismos para todos los líquidos iónicos, $\varepsilon^{AB}/k = 3134$ K y $\kappa^{AB} = 0.026$, las medianas de los parámetros ajustados por Bülow et al. para doce líquidos iónicos \[C$_2$mim\] .

Para las familias de imidazolio (\[BF$_4$\], \[PF$_6$\], \[Tf$_2$N\], \[OTf\], \[Ac\], \[DCA\], \[SCN\], \[TCM\]) el ajuste es conjunto: $m$, $m\sigma^3$ y $m\varepsilon/k$ son lineales en la masa molar con las pendientes por grupo $\ce{CH2}$ de los $n$-alcanos de Gross y Sadowski , y solo se regresan las tres ordenadas en el origen de cada familia. Así, los parámetros varían de forma suave a lo largo de una serie homóloga. Los demás líquidos iónicos se ajustaron uno por uno; \[emim\]\[EtSO$_4$\] y \[bmim\]\[MeSO$_4$\] se mantuvieron en $\varepsilon/k \le 400$ K, porque una energía de dispersión mayor da a la ecuación de estado una segunda raíz espuria de líquido denso. La Tabla (tab.) lista los parámetros y las desviaciones de densidad.

El hidrógeno es un único segmento ($m = 1$) con $\sigma = 2.8183$ Å y $\varepsilon/k = 20.168$ K, ajustados a las densidades del hidrógeno normal del NIST Chemistry WebBook (ecuación de estado de Leachman et al. ), 250–450 K y 1–30 MPa.

###### Archivos de compuestos

Las correlaciones con la temperatura de los archivos de compuestos (densidad del líquido, viscosidad en la forma de Vogel-Fulcher-Tammann, capacidad calorífica, conductividad térmica y tensión superficial) se ajustaron a los datos de ILThermo a 0.1 MPa. En este paquete, la densidad del líquido proviene de la ecuación de estado; la correlación de densidad sirve para otros paquetes de propiedades. Las constantes críticas, el factor acéntrico, el punto normal de ebullición y la presión de vapor de los archivos son los del fluido modelo de PC-SAFT: los líquidos iónicos se descomponen mucho antes de hervir, y estos valores solo alimentan las estimaciones iniciales del flash. La presión de vapor del modelo es mayor que la medida (en unos dos órdenes de magnitud para \[emim\]\[Tf$_2$N\] a 400 K ) y sigue siendo despreciable en un proceso: el disolvente no sale con los gases. La capacidad calorífica de gas ideal es la capacidad calorífica del líquido medida menos la capacidad calorífica residual de PC-SAFT, de modo que el paquete reproduce la capacidad calorífica del líquido (Tabla (tab.)).

###### Viscosidad del líquido

Una fase líquida que contiene un líquido iónico toma una mezcla logarítmica de las viscosidades de los compuestos ponderada por la fracción másica. Una mezcla por fracción molar haría que un pequeño porcentaje de gas disuelto, ligero y abundante en base molar, redujera la viscosidad del disolvente mucho más de lo medido. Las fases sin líquido iónico usan la regla del paquete PC-SAFT.

##### Parámetros de interacción binaria

El parámetro de interacción binaria puede depender de la temperatura,


<a id="eq:il_kij"></a>

\[
k_{ij}(T) = k_{ij} + k_{ij,T}\,(T - 298.15~\mathrm{K})\tag{56}
\]


y se ajustó para cada par de un líquido iónico con $\ce{CO2}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$, $\ce{H2S}$ y agua a las solubilidades de gases de ILThermo (fracción molar en el líquido a $T$ y $P$), a las constantes de Henry y a los datos vapor-líquido del agua. La pendiente $k_{ij,T}$ se ajustó cuando un par tenía datos en al menos 30 K y 15 puntos; en caso contrario, $k_{ij}$ es constante. Alrededor de una cuarta parte de los conjuntos de datos de cada par (un punto de cada cuatro para un par con un solo conjunto) se reservaron fuera del ajuste y solo se usaron para verificarlo. Los conjuntos que discrepaban del resto en más de un factor de 1.6 tras un primer ajuste se descartaron; para $\ce{H2}$ solo se usaron presiones de 10 bar o más, porque las constantes de Henry a baja presión de distintos laboratorios difieren en un factor de dos. El agua se asocia con el líquido iónico mediante la regla de asociación cruzada donador-aceptor del paquete PC-SAFT .

Un par de $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ o $\ce{H2S}$ sin datos toma la mediana de los pares ajustados del mismo gas (el parámetro genérico). Los pares de $\ce{CO2}$ y de agua sin datos se dejan en $k_{ij} = 0$. La Tabla (tab.) resume los pares; el parámetro de cada par, con sus desviaciones, está en la carpeta de ajuste del código fuente del paquete.

##### Validación

Las Tablas (tab.) a [29](#tab:il_co2_heat) comparan el paquete con datos experimentales. Se generaron con el script `validate.py` de la carpeta de ajuste del código fuente del paquete (`Fitting`), que llama al paquete incluido para cada punto de datos. La misma carpeta contiene los archivos de datos (conjuntos de NIST ILThermo con su cita, su DOI y el uso de cada fila), los scripts de ajuste, que reproducen los parámetros incluidos, y los resultados punto por punto.

###### Líquidos puros

En el conjunto de los líquidos iónicos, la densidad del líquido está dentro del 0.47 % de los datos a los que se ajustaron los parámetros y dentro del 0.52 % de los datos reservados; la desviación mediana es del 4.3 % para la viscosidad, del 1.1 % para la capacidad calorífica, del 1.7 % para la conductividad térmica y del 1.5 % para la tensión superficial. Las mayores desviaciones de viscosidad, \[P66614\]\[Cl\] (21 %) y los acetatos, siguen la dispersión entre laboratorios y el contenido de agua de las muestras. Un conjunto de capacidad calorífica de \[bmim\]\[MeSO$_4$\] queda alrededor de un 45 % por debajo de los demás, y la correlación de ese compuesto lo sigue en parte (desviación del 10.7 %).

###### Gases y agua

La desviación mediana de la solubilidad del $\ce{CO2}$ es del 9.5 % en los datos ajustados y del 16 % en los datos reservados; parte de la diferencia es la discrepancia entre laboratorios. $\ce{H2S}$ y $\ce{H2}$ se reproducen con diferencias de pocos por ciento, y $\ce{CH4}$ y $\ce{N2}$, con diferencias de entre 6 y 14 % aproximadamente. Para el agua, la desviación mediana de la presión parcial es del 9.0 % en los datos ajustados y del 12.9 % en los reservados. La desviación agrupada del agua en los datos reservados (47.6 %) proviene de tres conjuntos que discrepan de los ajustados (\[bmim\]\[BF$_4$\] hasta 448 K, \[emim\]\[Ac\] y \[emim\]\[EtSO$_4$\]).

El calor de absorción del $\ce{CO2}$ se obtiene de la dependencia con la temperatura de la constante de Henry del paquete (Tabla [29](#tab:il_co2_heat)) y coincide con los datos con diferencias de 1 a 2 kJ/mol para la mayoría de los líquidos iónicos. \[omim\]\[Tf$_2$N\] es la excepción: su $k_{ij,T}$ se ajustó solo a la solubilidad y da una dependencia con la temperatura demasiado débil.



<a id="tab:il_co2_heat"></a>



| Líquido iónico | Paquete | Datos: conjuntos | Datos: intervalo | Datos: mediana |
|:---|---:|---:|---:|---:|
| \[emim\]\[BF$_4$\] | -11.2 | 1 | -13.3 | -13.3 |
| \[bmim\]\[BF$_4$\] | -14.5 | 4 | -14.9 a -9.7 | -14.1 |
| \[omim\]\[BF$_4$\] | -10.2 | 2 | -13.8 a -10.9 | -12.4 |
| \[bmim\]\[PF$_6$\] | -13.9 | 6 | -15.5 a -13.3 | -14.2 |
| \[emim\]\[Tf$_2$N\] | -13.9 | 5 | -16.7 a -13.1 | -14.1 |
| \[bmim\]\[Tf$_2$N\] | -13.0 | 4 | -14.5 a -11.3 | -12.5 |
| \[hmim\]\[Tf$_2$N\] | -12.2 | 1 | -12.0 | -12.0 |
| \[omim\]\[Tf$_2$N\] | -5.5 | 1 | -12.0 | -12.0 |
| \[emim\]\[EtSO$_4$\] | -13.6 | 1 | -13.0 | -13.0 |

Tabla 29: Calor de absorción del CO$_2$ (kJ/mol) a partir de la dependencia con la temperatura de la constante de Henry: el paquete (293.15-323.15 K) frente a los conjuntos de constantes de Henry de NIST ILThermo del mismo líquido iónico (intervalo entre los conjuntos).



##### Alcance y limitaciones

- Solo absorción física. La absorción química de $\ce{CO2}$ y $\ce{H2S}$ por los acetatos, y por otros aniones básicos, no se representa.

- Por debajo de la temperatura crítica del $\ce{CO2}$ y por encima de su presión de vapor, la fase rica en $\ce{CO2}$ es un líquido denso, y el flash vapor-líquido la informa como vapor; la composición de la fase rica en líquido iónico no se ve afectada. Por encima de unos 190 bar, el modelo puede dar una sola fase, su propia región crítica de mezcla.

- El equilibrio líquido-líquido del agua con los líquidos iónicos hidrófobos no está ajustado. Cerca de una fracción molar de agua de 0.4 a alta temperatura, el modelo puede predecir dos fases líquidas donde los datos muestran una.

- Los parámetros genéricos de los pares sin datos son estimaciones. Un par de $\ce{CO2}$ o de agua sin datos tiene $k_{ij} = 0$.

- La energía y el volumen de asociación son genéricos, por lo que los resultados para el agua dependen del $k_{ij}$ ajustado; fuera del intervalo de los datos del agua, las desviaciones crecen.

- Los líquidos iónicos se descomponen muy por encima de las temperaturas de un proceso de absorción física, pero su estabilidad a largo plazo está entre 100 y 150 K por debajo del inicio de la descomposición medido por termogravimetría . Mantenga la regeneración por debajo de unos 150 °C.

##### Adición de un líquido iónico

Un líquido iónico que el paquete no incluye se puede añadir a una simulación. Sus parámetros se introducen en el editor del paquete y se guardan con el diagrama de flujo; las tablas de parámetros del propio paquete no se modifican.

1.  **Cree el archivo del compuesto:** lo más sencillo es partir de una copia de uno de los archivos de compuestos del paquete (carpeta `addcomps` de la instalación de DWSIM, archivos `IL_*.json`). Cambie el nombre y asigne al compuesto un número CAS propio: el paquete busca cada parámetro por número CAS, por lo que el número no debe repetir uno que ya esté en uso. Mantenga la etiqueta `Ionic liquid`, que da a las fases líquidas la regla de viscosidad por fracción másica. Introduzca la masa molar y, cuando haya datos, las correlaciones (densidad del líquido, viscosidad, capacidad calorífica, conductividad térmica, tensión superficial, capacidad calorífica de gas ideal). El Creador de compuestos (*Compound Creator*) de la interfaz clásica también puede exportar un compuesto nuevo a un archivo de este tipo. El paquete no lee los campos PC-SAFT del archivo del compuesto.

2.  **Incorpórelo a la simulación:** en la configuración de la simulación, use la opción para importar un compuesto desde un archivo JSON (interfaces clásica y multiplataforma). Otra posibilidad es colocar el archivo en la carpeta `addcomps` de la instalación, o (interfaz clásica) añadirlo a la lista de archivos de compuestos en las opciones generales, y reiniciar DWSIM; el compuesto aparece entonces en la lista de compuestos.

3.  **Introduzca los parámetros PC-SAFT:** abra el editor del paquete Líquidos iónicos (PC-SAFT). El nuevo compuesto tiene una fila propia con ceros. Introduzca $m$, $\sigma$ (Å) y $\varepsilon/k$ (K), y el volumen y la energía de asociación; los valores de los líquidos iónicos incluidos, $\kappa^{AB} = 0.026$ y $\varepsilon^{AB}/k = 3134$ K, son una elección coherente. Si un compuesto se deja con parámetros nulos, el cálculo se detiene con un mensaje sobre los parámetros PC-SAFT que faltan.

4.  **Introduzca los parámetros binarios:** en el mismo editor, introduzca $k_{ij}$ para cada par del nuevo líquido iónico con los demás compuestos, y $k_{ij,T}$ (1/K) cuando el parámetro dependa de la temperatura (Ec. [56](#eq:il_kij)). Los pares que se dejan en blanco tienen $k_{ij} = 0$. Si no hay datos, los parámetros genéricos del paquete son un punto de partida razonable: $k_{ij} = -0.0615$ y $k_{ij,T} = 8.90\times10^{-4}$ K$^{-1}$ con $\ce{CH4}$, $-0.0275$ y 0 con $\ce{N2}$, $-0.380$ y $1.21\times10^{-3}$ K$^{-1}$ con $\ce{H2}$, $-0.0151$ y $5.67\times10^{-5}$ K$^{-1}$ con $\ce{H2S}$. Para el $\ce{CO2}$ y el agua, los valores ajustados varían demasiado de un líquido iónico a otro para dar un valor genérico; tome los del líquido iónico incluido más parecido.

5.  **Guarde el diagrama de flujo:** los parámetros se guardan en el archivo de la simulación. Para reutilizarlos, mantenga un diagrama de flujo de plantilla con el compuesto y sus parámetros.

Si $m$, $\sigma$ y $\varepsilon/k$ se ajustan a densidades del líquido en función de la temperatura y la presión, como para los compuestos incluidos, se obtienen los mejores resultados; para ello se pueden usar los scripts de ajuste de la carpeta `Fitting` del código fuente del paquete. Con la asociación fijada en los valores anteriores, los tres parámetros de un líquido iónico de una familia incluida también se pueden interpolar a partir de los miembros de la familia en la Tabla (tab.), que varían linealmente con la masa molar.

#### Asfaltenos (PC-SAFT) {#sec:asphaltenes_pcsaft}

##### Descripción general {#descripción-general-57}

El paquete de propiedades Asfaltenos (PC-SAFT) (*Asphaltenes (PC-SAFT)*), de DWSIM Patreon, predice cuándo y cuánto asfalteno sale de un petróleo crudo como fase separada cuando cambian su presión, su temperatura o su composición: la depleción de un petróleo vivo por encima de su punto de burbuja, la inyección de $\ce{CO2}$, $\ce{N2}$ o de un gas hidrocarburo, y la dilución de un petróleo muerto con un disolvente parafínico. Sigue el enfoque de Chapman y colaboradores . El petróleo se describe con la ecuación de estado PC-SAFT de la Sección [PC-SAFT para polímeros](#sec:pcsaft_polymers) sin el término de asociación. El asfalteno es un único pseudocomponente de moléculas preagregadas, de 1700 g/mol por defecto, y su precipitación es una separación líquido–líquido del petróleo en el petróleo restante y una fase densa rica en asfalteno. En esta descripción, la precipitación es reversible: la fase rica en asfalteno se forma por debajo de la presión de inicio superior, crece hasta el punto de burbuja y se disuelve de nuevo a medida que el gas sale del petróleo, hasta la presión de inicio inferior.

El paquete es el paquete PC-SAFT con tres añadidos: una caracterización del petróleo a partir de su análisis SARA, una tabla de parámetros de interacción binaria para los pseudocomponentes y un flash que añade la fase rica en asfalteno al resultado del flash PC-SAFT. La fase rica en asfalteno se informa en la fase sólida de la corriente, de modo que la cantidad precipitada se lee como el flujo de sólidos de la corriente y un filtro o un separador de sólidos puede retirarla del diagrama de flujo.

##### Caracterización del petróleo

El fluido vivo se introduce como sus gases ligeros (compuestos de la base de datos como $\ce{N2}$, $\ce{CO2}$, $\ce{H2S}$, metano, etano y propano), un agrupamiento opcional del gas pesado C$_4$–C$_6$ con su masa molar, y el petróleo de tanque con su masa molar $M_{\mathrm{oil}}$, su densidad a 15 °C y su análisis SARA (saturados, aromáticos, resinas y asfaltenos, en porcentaje en masa). También se pueden recombinar un gas de separador y un petróleo de tanque con una relación gas–petróleo. El petróleo de tanque se convierte en tres pseudocomponentes según Panuganti et al. : saturados (S), aromáticos + resinas (AR) y asfaltenos (A).

###### Masas molares

El asfalteno toma la masa molar $M_A$ que fija el usuario (1700 g/mol por defecto). Las masas molares de los saturados y de los aromáticos + resinas se obtienen de la masa molar del petróleo y de una relación fijada $r = M_{AR}/M_S$ (1.4 por defecto):


<a id="eq:asph_mw"></a>

\[
\frac{1}{M_{\mathrm{oil}}} = \frac{w_S}{M_S} + \frac{w_{AR}}{r\,M_S} + \frac{w_A}{M_A}\tag{57}
\]


donde $w$ son las fracciones másicas del análisis SARA.

###### Parámetros PC-SAFT

Los saturados y el gas pesado toman las correlaciones de los $n$-alcanos, con $M$ en g/mol, $\sigma$ en Å y $\varepsilon/k$ en K:


<a id="eq:asph_sat"></a>

\[
m = 0.0257\,M + 0.8444, \qquad
  \sigma = 4.047 - 4.8013\,\frac{\ln M}{M}, \qquad
  \ln\frac{\varepsilon}{k} = 5.5769 - \frac{9.523}{M}\tag{58}
\]


Los aromáticos + resinas y el asfalteno combinan una correlación de derivados del benceno (BD) y una de aromáticos polinucleares (PNA) mediante una aromaticidad $\gamma$, cada parámetro como $(1-\gamma)\,\theta_{BD} + \gamma\,\theta_{PNA}$:


<a id="eq:asph_bd"></a><a id="eq:asph_pna"></a>

\[
\begin{align}
  m_{BD} &= 0.0223\,M + 0.751, & \sigma_{BD} &= 4.1377 - \frac{38.1483}{M}, &
  (\varepsilon/k)_{BD} &= 0.00436\,M + 283.93 \tag{59}\\
  m_{PNA} &= 0.0101\,M + 1.7296, & \sigma_{PNA} &= 4.6169 - \frac{93.98}{M}, &
  (\varepsilon/k)_{PNA} &= 508 - \frac{234100}{M^{1.5}} \tag{60}
\end{align}
\]


La aromaticidad de los aromáticos + resinas se ajusta, por bisección entre 0 y 1, hasta que los tres pseudocomponentes dan la densidad medida del petróleo de tanque a 15 °C y 1 atm; si no hay una densidad medida, toma el valor introducido (0.35 por defecto). La aromaticidad del asfalteno (0.5 por defecto) es el parámetro que sitúa las presiones de inicio, y está pensada para ajustarse a un inicio medido (Sección [Herramientas](#sec:asph_tools)). Los valores de $m$, $\sigma$ y $\varepsilon/k$ del asfalteno también se pueden introducir directamente.

###### Otras constantes

Para las demás propiedades del paquete, los pseudocomponentes necesitan constantes críticas, un punto normal de ebullición y una capacidad calorífica de gas ideal. Estos valores provienen de las correlaciones para petróleo del creador de compuestos (constantes críticas de Riazi–Daubert, factor acéntrico de Lee–Kesler) con una densidad relativa calculada a partir de la densidad PC-SAFT de cada pseudocomponente. El punto de ebullición invierte la correlación de masa molar de Riazi–Daubert y se limita a 1100 K para el asfalteno, que queda muy fuera del intervalo de esa correlación. Los parámetros PC-SAFT y la clase SARA se almacenan en el propio compuesto, de modo que un diagrama de flujo guardado los conserva.

##### Parámetros de interacción binaria

Los $k_{ij}$ por defecto son los de Panuganti et al. , tal como los tabula Arya , Tabla [30](#tab:asph_kij). El paquete busca un par primero por los números CAS de los dos compuestos y después por la clase SARA de cada pseudocomponente, de modo que los parámetros se aplican a cualquier petróleo caracterizado con el paquete. Los compuestos de la base de datos desde los butanos hasta los hexanos toman la fila del gas pesado frente a los pseudocomponentes; el $n$-heptano, que se usa como precipitante de titulación, tiene pares propios con el asfalteno y con los aromáticos + resinas, y en lo demás sigue a los saturados. Los pares gas–gas de la tabla sustituyen a los del paquete PC-SAFT, de modo que el lado del gas es aquel con el que se desarrolló el método. Cualquier par se puede cambiar en el editor del paquete.



<a id="tab:asph_kij"></a>



|                      | Gas pesado | Saturados | Aromáticos + resinas | Asfaltenos |
|:---------------------|-----------:|----------:|---------------------:|-----------:|
| $\ce{N2}$          |      0.075 |      0.14 |                0.158 |       0.16 |
| $\ce{CO2}$         |       0.12 |      0.13 |                 0.10 |      0.191 |
| $\ce{H2S}$         |       0.07 |      0.09 |                0.015 |      0.015 |
| Metano               |       0.03 |      0.03 |                0.029 |       0.07 |
| Etano                |       0.02 |     0.012 |                0.025 |       0.06 |
| Propano              |      0.015 |      0.01 |                 0.01 |       0.01 |
| Gas pesado           |            |     0.005 |                0.012 |       0.01 |
| Saturados            |            |           |                0.007 | $-0.004$ |
| Aromáticos + resinas |            |           |                      |          0 |
| $n$-Heptano        |            |           |                 0.01 |       0.01 |

Tabla 30: Parámetros de interacción binaria $k_{ij}$ por defecto del paquete Asfaltenos (PC-SAFT) .



##### Cálculos de flash

Cada flash se ejecuta en tres pasos.

1.  El flash PC-SAFT del paquete calcula las fases vapor y líquida (y un líquido rico en agua cuando lo hay). El petróleo es el líquido que contiene la mayor parte del asfalteno.

2.  Una prueba de estabilidad  sobre el petróleo decide si se forma una fase rica en asfalteno. La prueba parte de dos fases de prueba ricas en asfalteno (fracciones molares de asfalteno de 0.3 y 0.05) y minimiza la distancia al plano tangente modificada


<a id="eq:asph_tm"></a>

\[
tm^{*}(\mathbf{W}) = 1 + \sum_i W_i \left( \ln W_i + \ln\hat\varphi_i(\mathbf{W}) - d_i - 1 \right),
              \qquad d_i = \ln x_i + \ln\hat\varphi_i(\mathbf{x})\tag{61}
\]


    por sustitución sucesiva, acelerada cada cinco pasos por el método general del valor propio dominante . El petróleo es inestable cuando $tm^{*} < -10^{-6}$ en una fase de prueba más rica en asfalteno que el petróleo (más del doble de su fracción molar de asfalteno); si una fase de prueba vuelve cerca de la composición del petróleo, se descarta, de modo que el ruido de la solución de densidad nunca separa un petróleo estable.

3.  Un petróleo inestable se separa en el petróleo y la fase rica en asfalteno por sustitución sucesiva sobre una ecuación de Rachford–Rice líquido–líquido, y el cálculo termina con el método de Newton sobre los números de moles de la fase rica en asfalteno. Por debajo del punto de burbuja, el vapor, el petróleo y la fase rica en asfalteno se resuelven juntos, con una ecuación de Rachford–Rice de dos incógnitas y luego el método de Newton, ya que retirar el asfalteno del petróleo cambia la fracción de vapor y viceversa. Si hay un líquido rico en agua, el precipitado se retira del petróleo y el resto del fluido se vuelve a someter a flash.

Los flashes presión–entalpía y presión–entropía iteran sobre la temperatura con este flash presión–temperatura, partiendo del resultado del flash PC-SAFT; los flashes con volumen especificado añaden la fase rica en asfalteno a la temperatura y la presión que encuentran.

###### Propiedades de la fase rica en asfalteno

La fase rica en asfalteno es un líquido del modelo. Su densidad proviene de la ecuación de estado, y su entalpía y su entropía son las de un líquido de la misma composición, sin calor de fusión. Para el fluido A de la Tabla [31](#tab:asph_envelope), esta fase contiene alrededor de un 52 % en peso de asfalteno, y el resto es principalmente aromáticos + resinas.

##### Herramientas {#sec:asph_tools}

Tres utilidades del menú Utilidades (*Utilities*), en las interfaces clásica y multiplataforma, trabajan con el paquete:

- **Caracterización de asfaltenos** (*Asphaltene Characterization*): toma los datos de entrada de la caracterización del petróleo descrita arriba, muestra los pseudocomponentes y sus parámetros, y añade al diagrama de flujo los compuestos, el paquete (cuando el diagrama de flujo no tiene ninguno) y una corriente con el fluido vivo. Los datos de entrada se pueden guardar en un archivo de caso (`.dwasph`) y cargar en otro diagrama de flujo.

- **Envolvente de asfaltenos** (*Asphaltene Envelope*): para una corriente que usa el paquete, calcula la línea de puntos de burbuja y las presiones de inicio superior e inferior en función de la temperatura, opcionalmente para varias proporciones de un gas inyectado tomado de otra corriente; la cantidad precipitada a lo largo de una isoterma; y el inicio de una titulación del petróleo muerto con un precipitante ($n$-heptano, $n$-pentano), en mL de precipitante por gramo de petróleo. Ambos inicios se buscan desde el punto de burbuja, el superior hacia arriba (hasta 1500 bar) con la prueba de estabilidad y el inferior hacia abajo con el flash, por pasos hasta que el petróleo vuelve a ser estable, y se refinan por bisección.

- **Ajuste de asfaltenos** (*Asphaltene Tuning*): ajusta la aromaticidad del asfalteno o su energía de dispersión $\varepsilon/k$ a presiones de inicio medidas (superior o inferior, a una o varias temperaturas, con o sin gas inyectado). Un solo punto se ajusta por bisección a partir de un intervalo alrededor del valor actual; varios puntos se ajustan mediante una búsqueda de sección áurea sobre la suma de los cuadrados de las desviaciones. Si un inicio superior medido queda por debajo del punto de burbuja del modelo, no se puede alcanzar; la herramienta lo ajusta en el punto de burbuja y lo indica, ya que suele señalar una composición del gas o una caracterización que no reproduce la presión de saturación del fluido. El valor ajustado se puede escribir en el compuesto asfalteno y en el paquete.

La configuración del último estudio de envolvente y los inicios del último ajuste se guardan con el diagrama de flujo, en el paquete, y se recuperan cuando las herramientas se vuelven a abrir. Los puntos de la envolvente, las presiones de la isoterma y la titulación se calculan en paralelo.

Los mismos cálculos están disponibles desde scripts (`WithAsphalteneOil`, `AsphalteneEnvelope` y `TuneAsphaltene` del diagrama de flujo de FluentAPI). El informe de aseguramiento de flujo de la Red de tuberías (*Pipe Network*) calcula la cantidad precipitada a lo largo de una tubería cuyo fluido usa el paquete, en lugar del cribado de de Boer. El diagrama de flujo de ejemplo *Asphaltene Precipitation in a Choke* lleva el fluido A de 300 a 200 bar a 400 K, donde precipita el 28 % de su asfalteno, y luego a 170 bar, por debajo del inicio inferior, donde el asfalteno se disuelve de nuevo.

##### Validación

El paquete se verificó frente a una implementación independiente del mismo modelo sobre la ecuación de estado PC-SAFT de ThermoPack , para el fluido A de Jamaluddin  con los parámetros de Panuganti et al. tal como los da Arya . Los scripts y los datos de referencia están en la carpeta de ajuste del código fuente del paquete (`Fitting`). La Tabla [31](#tab:asph_envelope) compara la envolvente, y la Tabla [32](#tab:asph_amount), la cantidad precipitada a lo largo de la isoterma de 400 K. Las dos implementaciones coinciden dentro del 0.05 % en las presiones y dentro de 0.01 punto porcentual en las cantidades. Con un 10 mol% de $\ce{N2}$ inyectado, el inicio superior a 419 K es de 431.3 bar en ambas. Si la $\varepsilon/k$ del asfalteno se ajusta al inicio medido a 361 K (373 bar) con la herramienta de ajuste, se obtienen 413.4 K, frente a los 413.2 K publicados por Panuganti et al. para el mismo fluido. La titulación con $n$-heptano del petróleo muerto a 25 °C da un inicio a 0.61 mL/g; no se dispone de un valor medido para este petróleo.



<a id="tab:asph_envelope"></a>



<table>
<caption>Tabla 31: Fluido A: presiones de inicio inferior (LOP), de punto de burbuja (<span class="math inline">\(P_b\)</span>) y de inicio superior (UOP) en bar, referencia ThermoPack y DWSIM, con los inicios superiores medidos <span class="citation" data-cites="Jamaluddin2002Asph"></span>.</caption>
<thead>
<tr>
<th style="text-align: right;"></th>
<th colspan="2" style="text-align: center;">LOP</th>
<th colspan="2" style="text-align: center;"><span class="math inline">\(P_b\)</span></th>
<th colspan="3" style="text-align: center;">UOP</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;"><span>2-3</span>(lr)<span>4-5</span>(lr)<span>6-8</span> <span class="math inline">\(T\)</span> (K)</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">medido</td>
</tr>
<tr>
<td style="text-align: right;">383</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">274.3</td>
<td style="text-align: right;">274.2</td>
<td style="text-align: right;">280</td>
</tr>
<tr>
<td style="text-align: right;">400</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">251</td>
</tr>
</tbody>
</table>





<a id="tab:asph_amount"></a>



| $P$ (bar) | ThermoPack |  DWSIM |
|------------:|-----------:|-------:|
|         300 |          0 |      0 |
|         240 |      5.572 |  5.573 |
|         220 |     17.506 | 17.506 |
|         200 |     28.495 | 28.495 |
|         190 |     21.358 | 21.357 |
|         180 |      6.844 |  6.844 |
|         170 |          0 |      0 |

Tabla 32: Fluido A a 400 K: asfalteno precipitado, en porcentaje del asfalteno de la alimentación.



Frente a las mediciones, los parámetros publicados reproducen los inicios superiores de 361 a 400 K dentro del 2 % (366.1, 274.3 y 248.8 bar frente a 373, 280 y 251 bar) y quedan un 8 % por debajo a 422 K (240.2 frente a 262 bar). El punto de burbuja a 397 K queda un 6 % por debajo de los 209.9 bar medidos en ambas implementaciones; depende de los $k_{ij}$ del gas del método, que se ajustaron a inicios. Los inicios superiores con 5 a 20 mol% de $\ce{N2}$ quedan entre un 13 y un 19 % por debajo. Estas desviaciones se deben a la caracterización. El uso previsto del paquete es un ajuste del asfalteno a un inicio medido y, cuando se conoce el punto de burbuja, una verificación de los parámetros del gas frente a él.

###### Inyección de gas

El fluido 1 de Arya , un petróleo ligero estudiado por AlHammadi et al. , se midió con 0 a 30 mol% de un gas hidrocarburo inyectado (72 mol% de metano, 4 mol% de $\ce{CO2}$). Los parámetros de Arya para este petróleo se ajustaron a los inicios con 5 mol% de gas, de modo que los demás niveles son predicciones. DWSIM y ThermoPack coinciden dentro del 0.03 % en los diez puntos de burbuja y los ocho inicios de la Tabla [33](#tab:asph_fluid1), y ninguno de los dos encuentra un inicio a 0 mol% y 347 o 394 K, donde el petróleo en su punto de burbuja es estable. Esos dos inicios medidos quedan por debajo del punto de burbuja del modelo. Las predicciones con más gas quedan altas a 347 K y cerca de los datos a 394 K.



<a id="tab:asph_fluid1"></a>



<table>
<caption>Tabla 33: Fluido 1 con gas inyectado: presiones de inicio superior en bar, medidas <span class="citation" data-cites="AlHammadi2015Asph Arya2017Asph"></span> y calculadas (DWSIM, iguales a ThermoPack dentro del 0.03 %), con los parámetros de Arya y con el petróleo caracterizado a partir de su análisis SARA y ajustado a los inicios con 5 mol%.</caption>
<thead>
<tr>
<th style="text-align: right;">Gas (mol%)</th>
<th style="text-align: right;"><span class="math inline">\(T\)</span> (K)</th>
<th style="text-align: right;">medido</th>
<th style="text-align: right;">Parámetros de Arya</th>
<th style="text-align: right;">SARA, ajustado</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">126</td>
<td style="text-align: right;">ninguno<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">152</td>
<td style="text-align: right;">ninguno<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">193</td>
<td style="text-align: right;">193.2</td>
<td style="text-align: right;">193.9<span class="math inline">\(^b\)</span></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">168</td>
<td style="text-align: right;">169.9</td>
<td style="text-align: right;">ninguno<span class="math inline">\(^c\)</span></td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">296</td>
<td style="text-align: right;">362.2</td>
<td style="text-align: right;">362.5</td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">257</td>
<td style="text-align: right;">271.4</td>
<td style="text-align: right;">270.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">630</td>
<td style="text-align: right;">835.5</td>
<td style="text-align: right;">811.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">481</td>
<td style="text-align: right;">471.9</td>
<td style="text-align: right;">472.6</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^a\)</span> el petróleo es estable en su punto de burbuja (132.7 y 147.1 bar).</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^b\)</span> punto ajustado.</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^c\)</span> el inicio medido queda por debajo del punto de burbuja de esta caracterización (178 bar).</td>
</tr>
</tbody>
</table>



###### Caracterización a partir del análisis SARA y ajuste

El uso previsto del paquete parte solo del análisis SARA. Para el fluido A, la caracterización del paquete, con la aromaticidad del asfalteno ajustada al inicio a 361 K (aromaticidad 0.64), predice los inicios a 383, 400 y 422 K en 286.5, 262.6 y 254.9 bar (medidos: 280, 251 y 262 bar, dentro del 5 %) y los inicios con 5, 10 y 20 mol% de $\ce{N2}$ a 419 K en 344.2, 446.4 y 703.8 bar (medidos: 379, 532 y 804 bar, entre un 9 y un 16 % por debajo, frente a un 13 a 19 % con los parámetros publicados). Para el fluido 1, la caracterización a partir del análisis SARA (66.26, 25.59, 5.35 y 2.8 % en peso, petróleo de tanque de 193 g/mol y 823 kg/m$^3$) da un punto de burbuja de 177.7 bar a 394 K con 5 mol% de gas, por encima del inicio medido de 168 bar; el ajuste señala ese punto, sigue el de 347 K (aromaticidad 0.35), y las predicciones con 15 y 30 mol% de gas coinciden con las de los parámetros de Arya dentro del 3 % (Tabla [33](#tab:asph_fluid1)). Los casos de validación x30 a x34 del conjunto de validación de DWSIM ejecutan todas estas comparaciones.

##### Alcance y limitaciones

- Solo equilibrio termodinámico. La velocidad de agregación, la deposición del precipitado en una pared y el efecto de los inhibidores o dispersantes no se representan. La cantidad informada es la que puede precipitar en el equilibrio.

- El asfalteno es un pseudocomponente de masa molar fija. Las presiones de inicio se describen bien una vez ajustadas; las cantidades precipitadas son menos seguras, ya que dependen de la masa molar del asfalteno y de su polidispersidad.

- Sin término de asociación. La interacción entre resinas y asfaltenos se representa mediante la energía de dispersión y los $k_{ij}$, como en el método de Panuganti et al.

- Las correlaciones y los $k_{ij}$ por defecto se desarrollaron con petróleos ligeros y medios. Para otro petróleo, ajuste el asfalteno a un inicio medido; si no lo hay, las presiones de inicio son estimaciones.

- El precipitado es un líquido del modelo, informado en la fase sólida. Su entalpía no incluye un calor de fusión, y sus propiedades de transporte son las de un líquido de su composición.

- Una titulación con un precipitante distinto del $n$-heptano usa los parámetros de los saturados para sus pares; ajústelos en el editor del paquete cuando haya datos de titulación.

#### Ecuación de estado de Patel–Teja {#sec:pt}

##### Descripción general {#descripción-general-58}

La ecuación de estado de Patel–Teja (PT)  es una EOS cúbica de tres parámetros que generaliza las formas de Peng–Robinson y Soave–Redlich–Kwong al introducir un parámetro adicional de traslación de volumen $c$:


<a id="eq:pt_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v(v+b) + c(v-b)}\tag{62}
\]


Este grado de libertad adicional mejora sustancialmente las predicciones de densidad del líquido para fluidos polares y no polares sin sacrificar la precisión del equilibrio vapor–líquido .

##### Dependencia de la temperatura del parámetro atractivo

El parámetro atractivo dependiente de la temperatura es


<a id="eq:pt_alpha"></a>

\[
a(T) = a(T_{\mathrm{c}})\,\alpha(T),
  \qquad
  \alpha(T) = \left[1 + F\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}\tag{63}
\]


donde el parámetro específico de la sustancia $F$ se correlaciona con el factor acéntrico $\omega$:


<a id="eq:pt_F"></a>

\[
F = 0.452413 + 1.30982\,\omega - 0.295937\,\omega^{2}\tag{64}
\]


##### Restricciones en el punto crítico

Las tres constantes $a(T_{\mathrm{c}})$, $b$ y $c$ se obtienen de las condiciones $(\partial P/\partial v)_{T_{\mathrm{c}}} = 0$ y $(\partial^{2} P/\partial v^{2})_{T_{\mathrm{c}}} = 0$, lo que da


<a id="eq:pt_abc"></a>

\[
a(T_{\mathrm{c}}) = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}},
  \quad
  c = \Omega_{c}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}\tag{65}
\]


Los parámetros adimensionales $\Omega_{b}$ y $\Omega_{a}$ cumplen:


<a id="eq:pt_omega"></a>

\[
\Omega_{b}^{3} - (2 - 3\zeta_{\mathrm{c}})\Omega_{b}^{2}
  + 3\zeta_{\mathrm{c}}^{2}\Omega_{b} - \zeta_{\mathrm{c}}^{3} = 0,
  \quad
  \Omega_{c} = 1 - 3\zeta_{\mathrm{c}},
  \quad
  \Omega_{a} = 3\zeta_{\mathrm{c}}^{2} + 3(1-2\zeta_{\mathrm{c}})\Omega_{b}
             + \Omega_{b}^{2} + \Omega_{c}\tag{66}
\]


donde $\zeta_{\mathrm{c}} = P_{\mathrm{c}} v_{\mathrm{c}} / (RT_{\mathrm{c}})$ es el factor de compresibilidad crítico. Si $\zeta_{\mathrm{c}}$ no se conoce, se estima con la correlación generalizada de Patel–Teja:


\[
\zeta_{\mathrm{c}} = 0.329032 - 0.076799\,\omega + 0.0211947\,\omega^{2}
\]


##### Reglas de mezcla

Para mezclas se aplican las reglas de mezcla de un fluido de van der Waals:


\[
a = \sum_{i}\sum_{j} x_{i}\,x_{j}\,a_{ij},
  \quad a_{ij} = \sqrt{a_{i}\,a_{j}}\,(1 - k_{ij})
\]




\[
b = \sum_{i} x_{i}\,b_{i},
  \quad
  c = \sum_{i} x_{i}\,c_{i}
\]


donde $k_{ij}$ es el parámetro de interacción binaria.

##### Parámetros

| Símbolo | Descripción | Origen |
|:---|:---|:---|
| $T_{\mathrm{c}},\,P_{\mathrm{c}}$ | Temperatura y presión críticas | Base de datos |
| $\omega$ | Factor acéntrico | Base de datos |
| $\zeta_{\mathrm{c}}$ | Factor de compresibilidad crítico | Base de datos o Ec. (4) |
| $k_{ij}$ | Parámetro de interacción binaria | Ajustado o 0 |

Parámetros de la EOS de Patel–Teja

#### Ecuación de estado de Schmidt–Wenzel {#sec:sw}

##### Descripción general {#descripción-general-59}

La EOS de Schmidt–Wenzel (SW)  es una ecuación cúbica de tres parámetros que incorpora el factor acéntrico $\omega$ directamente en el término de volumen repulsivo/atractivo, lo que da una única forma de EOS dependiente del factor acéntrico:


<a id="eq:sw_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v^{2} + (1 + 3\omega)\,b\,v - 3\omega\,b^{2}}\tag{67}
\]


Cuando $\omega = 1/3$, el denominador se reduce a $v(v+2b)$ y se recupera la forma de Peng–Robinson; para $\omega = 0$ se recupera el denominador de van der Waals .

##### Dependencia de la temperatura y parámetros críticos

La función $\alpha$ toma la forma de Soave:


\[
a(T) = a_{c}\,\alpha(T),
  \quad
  \alpha(T) = \left[1 + m\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}
\]


con


\[
m = 0.465 + 1.347\,\omega - 0.528\,\omega^{2}
\]


Las constantes críticas son:


\[
a_{c} = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}
\]


donde $\Omega_{a}$ y $\Omega_{b}$ son raíces de las condiciones de criticidad que dependen de $\omega$ .

##### Reglas de mezcla

Se usan las mismas reglas de mezcla de un fluido de van der Waals que en las Ec. [65](#eq:pt_abc)–[66](#eq:pt_omega), con $\omega$ evaluado en el factor acéntrico promedio de la mezcla $\bar\omega = \sum_{i}x_{i}\omega_{i}$.

#### Ecuación de estado Cubic-Plus-Association (CPA) {#sec:cpa}

##### Descripción general {#descripción-general-60}

La EOS Cubic-Plus-Association (CPA), propuesta por Kontogeorgis et al. , combina una EOS cúbica estándar con el término de asociación de la teoría de perturbaciones de primer orden de Wertheim . Hay dos variantes disponibles según la ecuación cúbica subyacente:

- **SRK-CPA**: cúbica de Soave–Redlich–Kwong 

- **PR-CPA**: cúbica de Peng–Robinson 

La expresión de la presión es


<a id="eq:cpa_pressure"></a>

\[
P = P_{\mathrm{cubic}}(T,v) + P_{\mathrm{assoc}}(T,v,\mathbf{x})\tag{68}
\]


donde $P_{\mathrm{cubic}}$ es la ecuación SRK o PR y $P_{\mathrm{assoc}}$ es la contribución de asociación.

##### Contribuciones cúbicas

Para SRK-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{SRK}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)}
\]


Para PR-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{PR}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)+b(v-b)}
\]


El parámetro atractivo dependiente de la temperatura usa la función $\alpha$ de Soave con los parámetros específicos de la sustancia $a_{0}$ y $b_{1}$ (que sustituyen a los valores estándar derivados del punto crítico para los compuestos asociantes) .

##### Contribución de asociación

La energía de Helmholtz residual debida a la asociación es :


<a id="eq:cpa_assoc"></a>

\[
\frac{A^{\mathrm{assoc}}}{NkT}
  = \sum_{i} x_{i} \sum_{A_{i}}
    \left[\ln X^{A_{i}} - \frac{X^{A_{i}}}{2} + \frac{1}{2}\right]\tag{69}
\]


donde $X^{A_{i}}$ es la fracción de monómero en el sitio de asociación $A$ de la especie $i$ (fracción de moléculas $i$ *no* enlazadas en el sitio $A$), que se obtiene resolviendo la ecuación de acción de masas:


<a id="eq:cpa_XA"></a>

\[
X^{A_{i}} = \frac{1}{1 + \rho\displaystyle\sum_{j}x_{j}
                        \sum_{B_{j}} X^{B_{j}}\,\Delta^{A_{i}B_{j}}}\tag{70}
\]


##### Fuerza de asociación

La fuerza de asociación entre los sitios $A_{i}$ y $B_{j}$ es


<a id="eq:cpa_delta"></a>

\[
\Delta^{A_{i}B_{j}}
  = g^{\mathrm{hs}}(\bar{\sigma})\,b_{ij}\,\beta^{A_{i}B_{j}}
    \left[\exp\!\left(\frac{\varepsilon^{A_{i}B_{j}}}{kT}\right) - 1\right]\tag{71}
\]


donde $g^{\mathrm{hs}}$ es la función de distribución radial en contacto para esferas duras (expresión simplificada de Carnahan–Starling ), $\varepsilon^{AB}$ es la energía de asociación y $\beta^{AB}$ es el parámetro de volumen de asociación.

##### Esquemas de asociación

Los esquemas de asociación más comunes y sus tipos de sitio se listan en la Tabla [34](#tab:cpa_schemes).



<a id="tab:cpa_schemes"></a>



| Esquema | Sitios positivos | Sitios negativos |
|:--------|:-----------------|:-----------------|
| 2B      | 1 (donador de H) | 1 (aceptor de H) |
| 3B      | 1                | 2                |
| 4C      | 2                | 2                |
| 1A      | 1                | 0 (inerte)       |

Tabla 34: Esquemas de asociación estándar usados en CPA



##### Parámetros de componente puro

Cada compuesto asociante requiere cinco parámetros CPA: $a_{0}$ (J$\cdot$m$^{3}$/mol$^{2}$), $b$ (m$^{3}$/mol), $b_{1}$ (coeficiente de temperatura de $\alpha$), $\varepsilon^{AB}/k$ (K) y $\beta^{AB}$ (adimensional), ajustados a datos de presión de saturación y de densidad del líquido.

#### Teoría estadística de fluidos asociantes de cadena perturbada (PC-SAFT) {#sec:pcsaft}

##### Descripción general {#descripción-general-61}

La EOS PC-SAFT (Perturbed-Chain SAFT) de Gross & Sadowski  modela las moléculas como cadenas de segmentos de esferas duras con interacciones dispersivas (de van der Waals) y asociativas. La energía de Helmholtz residual total por mol es


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}} + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


La variante implementada en ThermoPack es PCP-SAFT , que añade una contribución polar para moléculas dipolares/cuadrupolares: $\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
+ \tilde{a}^{\mathrm{assoc}} + \tilde{a}^{\mathrm{polar}}$.

##### Término de cadena dura

La contribución de cadena dura es :


\[
\tilde{a}^{\mathrm{hc}} =
    \bar{m}\,\tilde{a}^{\mathrm{hs}} - \sum_{i} x_{i}(m_{i}-1)\ln g_{ii}^{\mathrm{hs}}
\]


donde $\bar{m} = \sum_{i} x_{i}\,m_{i}$ es el número medio de segmentos, $\tilde{a}^{\mathrm{hs}}$ es la energía de Helmholtz de esferas duras de Carnahan–Starling, y $g_{ii}^{\mathrm{hs}}$ es la función de distribución radial de esferas duras en contacto. La fracción de empaquetamiento se define en función del diámetro de segmento dependiente de la temperatura $d_{i}(T)$:


\[
\eta = \frac{\pi}{6}\,\rho\sum_{i}x_{i}\,m_{i}\,d_{i}^{3}(T),
  \quad
  d_{i}(T) = \sigma_{i}\!\left[1 - 0.12\exp\!\left(-\frac{3\varepsilon_{i}}{kT}\right)\right]
\]


##### Término de dispersión

La expansión de perturbaciones de segundo orden de Barker–Henderson da :


\[
\tilde{a}^{\mathrm{disp}} =
    -2\pi\rho\,I_{1}(\eta,\bar{m})\,\overline{m^{2}\varepsilon\sigma^{3}}
    - \pi\rho\,\bar{m}\,C_{1}\,I_{2}(\eta,\bar{m})\,\overline{m^{2}\varepsilon^{2}\sigma^{3}}
\]


donde $I_{1}$ y $I_{2}$ son series de potencias en $\eta$ con coeficientes que dependen de $\bar{m}$, $C_{1}$ es un factor de compresibilidad, y las integrales de mezcla son:


\[
\overline{m^{2}\varepsilon^{n}\sigma^{3}} =
    \sum_{i}\sum_{j} x_{i}\,x_{j}\,m_{i}\,m_{j}
      \!\left(\frac{\varepsilon_{ij}}{kT}\right)^{\!n} \sigma_{ij}^{3}
\]


con las reglas de combinación de Lorentz–Berthelot $\sigma_{ij} = (\sigma_{i}+\sigma_{j})/2$ y $\varepsilon_{ij} = \sqrt{\varepsilon_{i}\varepsilon_{j}}(1-k_{ij})$.

##### Término de asociación

El término de asociación sigue las Ec. [69](#eq:cpa_assoc)–[71](#eq:cpa_delta) con la función de distribución radial de cadena dura $g^{\mathrm{hc}}$ en lugar de $g^{\mathrm{hs}}$, y usa reglas de combinación de tipo SAFT para los pares con asociación cruzada .

##### Parámetros de componente puro

Cada molécula no asociante requiere tres parámetros de componente puro: $m$ (número de segmentos), $\sigma$ (diámetro de segmento, Å) y $\varepsilon/k$ (energía de dispersión, K). Las moléculas asociantes requieren además $\varepsilon^{AB}/k$ (K) y $\kappa^{AB}$ (volumen de asociación, adimensional).

#### SAFT de cadena perturbada simplificada (SPC-SAFT) {#sec:spcsaft}

##### Descripción general {#descripción-general-62}

SPC-SAFT  conserva los términos de cadena y de asociación de PC-SAFT, pero sustituye la dispersión completa por perturbaciones de segundo orden por una expresión simplificada de primer orden basada en una aproximación de campo medio. La energía de Helmholtz residual es


\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp,simplified}} + \tilde{a}^{\mathrm{assoc}}
\]


##### Término de dispersión simplificado

El término de dispersión simplificado usa la integral de campo medio $J(\eta,\bar{m})$ con un conjunto de parámetros reducido :


\[
\tilde{a}^{\mathrm{disp,simplified}}
  = -2\pi\rho\,\bar{m}^{2}\,\varepsilon_{m}\sigma_{m}^{3}\,J(\eta)
\]


Esta formulación reduce el coste computacional y conserva la precisión en cálculos de ELV de nivel industrial con conjuntos de parámetros más pequeños que los de PC-SAFT completo. Los parámetros de componente puro ($m$, $\sigma$, $\varepsilon/k$ y, opcionalmente, los parámetros de asociación) se pueden transferir directamente desde PC-SAFT .

#### Ecuación de estado SAFT-VR Mie {#sec:saftvrmie}

##### Descripción general {#descripción-general-63}

La EOS SAFT-VR Mie de Lafitte et al.  usa el potencial de pares de Mie generalizado en lugar de los potenciales de esfera dura/pozo cuadrado de las variantes SAFT anteriores. Esto da un grado de libertad adicional para modelar la “suavidad” del núcleo repulsivo y el alcance del pozo atractivo.

##### Potencial de Mie

El potencial de interacción segmento–segmento es


<a id="eq:mie_potential"></a>

\[
u(r) = C\,\varepsilon
  \left[
    \left(\frac{\sigma}{r}\right)^{\!\lambda_{r}}
    - \left(\frac{\sigma}{r}\right)^{\!\lambda_{a}}
  \right],
  \quad
  C = \frac{\lambda_{r}}{\lambda_{r}-\lambda_{a}}
      \left(\frac{\lambda_{r}}{\lambda_{a}}\right)^{\!\lambda_{a}/(\lambda_{r}-\lambda_{a})}\tag{72}
\]


donde $\lambda_{r}$ y $\lambda_{a}$ son los exponentes repulsivo y atractivo, respectivamente. El potencial de Lennard-Jones 12-6 se recupera para $\lambda_{r}=12$, $\lambda_{a}=6$.

##### Energía de Helmholtz residual

La energía de Helmholtz residual total por mol es


<a id="eq:saftvrmie_ares"></a>

\[
\tilde{a}^{\mathrm{res}}
  = \tilde{a}^{\mathrm{mono}} + \tilde{a}^{\mathrm{chain}} + \tilde{a}^{\mathrm{assoc}}\tag{73}
\]


El término de monómero se evalúa con una expansión de perturbaciones de Barker–Henderson de tercer orden aplicada a fluidos de referencia de Mie :


\[
\tilde{a}^{\mathrm{mono}} = \tilde{a}^{\mathrm{hs}} + \tilde{a}_{1} + \tilde{a}_{2} + \tilde{a}_{3}
\]


El término de perturbación de primer orden:


\[
\tilde{a}_{1} = 2\pi\rho\sum_{i}\sum_{j}x_{i}x_{j}m_{i}m_{j}
    \int_{0}^{\infty} u_{ij}(r)\,g_{ij}^{\mathrm{hs}}(r)\,r^{2}\,\mathrm{d}r
\]


Los términos de orden superior $\tilde{a}_{2}$ y $\tilde{a}_{3}$ recogen las fluctuaciones de la densidad local y se evalúan analíticamente mediante el teorema del valor medio y la aproximación de compresibilidad local .

El término de cadena:


\[
\tilde{a}^{\mathrm{chain}} = -\sum_{i} x_{i}(m_{i}-1)\ln\,y_{ii}^{\mathrm{Mie}}(\sigma_{ii})
\]


donde $y_{ii}^{\mathrm{Mie}}$ es la función de correlación de cavidad.

##### Parámetros de componente puro

| Símbolo                | Descripción                             | Unidad |
|:-----------------------|:----------------------------------------|:-------|
| $m$                  | Número de segmentos por cadena          | –      |
| $\sigma$             | Diámetro de segmento                    | Å      |
| $\varepsilon/k$      | Energía de dispersión del segmento      | K      |
| $\lambda_{r}$        | Exponente de Mie repulsivo              | –      |
| $\lambda_{a}$        | Exponente de Mie atractivo (a menudo 6) | –      |
| $\varepsilon^{AB}/k$ | Energía de asociación (si es asociante) | K      |
| $\kappa^{AB}$        | Volumen de asociación (si es asociante) | –      |

Parámetros de componente puro de SAFT-VR Mie

#### Ecuación de estado SAFT-VRQ Mie {#sec:saftvrqmie}

##### Descripción general {#descripción-general-64}

SAFT-VRQ Mie  extiende SAFT-VR Mie a los efectos cuánticos relevantes para moléculas ligeras como $\ce{H2}$, $\ce{D2}$, $\ce{He}$ y $\ce{Ne}$. Las correcciones cuánticas se incorporan mediante el enfoque de perturbación de Feynman–Hibbs (FH) .

##### Potencial de pares con corrección cuántica

El potencial de pares efectivo a primer orden en la longitud de onda térmica de de Broglie es :


<a id="eq:fh1"></a>

\[
u^{\mathrm{FH1}}(r) = u^{\mathrm{Mie}}(r)
    + \frac{\hbar^{2}}{24\mu\,kT}\nabla^{2}u^{\mathrm{Mie}}(r)\tag{74}
\]


donde $\mu = m_{1}m_{2}/(m_{1}+m_{2})$ es la masa reducida, y el laplaciano del potencial de Mie es:


\[
\nabla^{2}u^{\mathrm{Mie}}(r) = C\,\varepsilon\,\sigma^{2}
    \left[
      \frac{\lambda_{r}(\lambda_{r}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{r}+2}
      - \frac{\lambda_{a}(\lambda_{a}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{a}+2}
    \right]
\]


Hay disponible una corrección de segundo orden $u^{\mathrm{FH2}}$ para las especies más ligeras ($\ce{H2}$, $\ce{He}$) . El potencial corregido se usa luego en lugar de $u^{\mathrm{Mie}}$ en todas las integrales de perturbación de SAFT-VR Mie.

##### Parámetro cuántico adimensional

La intensidad de la corrección cuántica se caracteriza mediante el parámetro de de Broglie:


\[
Q^{2} = \frac{\hbar^{2}}{m\,\varepsilon\,\sigma^{2}\,k}
\]


Un $Q$ mayor (masa menor, pozo de potencial menor) indica efectos cuánticos más fuertes. Para el $\ce{H2}$ a 298 K, la corrección del segundo coeficiente del virial supera el 20% .

#### Ecuación de Benedict–Webb–Rubin modificada (MBWR) {#sec:mbwr}

##### Descripción general {#descripción-general-65}

La ecuación de Benedict–Webb–Rubin modificada (MBWR) es una EOS multiparamétrica de alta precisión expresada como una serie de potencias en la densidad molar $\rho$. En la biblioteca ThermoPack hay dos variantes disponibles:

- **MBWR19** : forma de 19 términos, muy usada para fluidos criogénicos (N$_2$, O$_2$, Ar, CH$_4$, etc.)

- **MBWR32** : extensión de 32 términos que ofrece mayor precisión en amplios intervalos de temperatura y presión

##### Forma MBWR19

La presión es :


<a id="eq:mbwr19"></a>

\[
P = \rho RT + \sum_{n=2}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=1}^{5} a_{n+9}(T)\,\rho^{2n-1}\tag{75}
\]


donde $\gamma = 1/\rho_{\mathrm{c}}^{2}$ y los coeficientes dependientes de la temperatura tienen la forma general:


\[
a_{n}(T) = \sum_{k=1}^{K_{n}}
    \frac{c_{nk}}{T^{k-1}}
\]


con constantes empíricas $c_{nk}$ ajustadas a datos PVT, de saturación y calóricos.

##### Forma MBWR32

La ecuación MBWR32 de Younglove–Ely  usa 32 términos:


<a id="eq:mbwr32"></a>

\[
P = \sum_{n=1}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=10}^{15} a_{n}(T)\,\rho^{2n-21}\tag{76}
\]


Los coeficientes $a_{n}$ son funciones polinómicas de $1/T$ con hasta cinco términos cada una, lo que da 32 parámetros dependientes de la temperatura en total. Tanto la forma MBWR19 como la MBWR32 dan densidades, entalpías, entropías y límites de fase con una precisión casi experimental para componentes puros.

##### Propiedades derivadas

Todas las propiedades termodinámicas se derivan analíticamente de las Ec. [75](#eq:mbwr19)–[76](#eq:mbwr32) mediante identidades termodinámicas estándar. La energía de Helmholtz residual se obtiene por integración:


\[
\frac{A^{\mathrm{res}}}{RT}
  = \int_{\infty}^{\rho} \frac{P/(\rho RT) - 1}{\rho}\,\mathrm{d}\rho
\]


#### Ecuación de estado multiparamétrica de NIST (NIST-MEOS) {#sec:nistmeos}

##### Descripción general {#descripción-general-66}

Las ecuaciones de estado multiparamétricas de NIST, desarrolladas principalmente por Span, Lemmon, Wagner y colaboradores , representan el estado del arte en precisión termodinámica para fluidos puros. Se formulan como funciones explícitas de la energía de Helmholtz reducida $\alpha(\delta,\tau)$:


<a id="eq:meos_alpha"></a>

\[
\frac{A(\rho,T)}{RT} = \alpha(\delta,\tau)
    = \alpha^{\mathrm{o}}(\delta,\tau) + \alpha^{\mathrm{r}}(\delta,\tau)\tag{77}
\]


donde $\delta = \rho/\rho_{\mathrm{c}}$ y $\tau = T_{\mathrm{c}}/T$ son la densidad reducida y la temperatura inversa reducida.

##### Parte de gas ideal

La contribución de gas ideal a la energía de Helmholtz es :


<a id="eq:meos_ideal"></a>

\[
\alpha^{\mathrm{o}}(\delta,\tau)
  = \ln\delta + a_{1} + a_{2}\tau + a_{3}\ln\tau
  + \sum_{k=4}^{K} a_{k}\ln\!\left[1 - \exp(-\vartheta_{k}\tau)\right]\tag{78}
\]


Los términos logarítmicos representan osciladores cuánticos (de Einstein) que corresponden a los modos vibracionales de la molécula.

##### Parte residual

La energía de Helmholtz residual es un funcional de varios términos de la forma:


<a id="eq:meos_residual"></a>

\[
\alpha^{\mathrm{r}}(\delta,\tau)
  = \sum_{k=1}^{K_{1}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
  + \sum_{k=K_{1}+1}^{K_{2}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp(-\delta^{c_{k}})
  + \sum_{k=K_{2}+1}^{K_{3}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp\!\left[-\eta_{k}(\delta-\varepsilon_{k})^{2}-\beta_{k}(\tau-\gamma_{k})^{2}\right]\tag{79}
\]


El tercer grupo de términos gaussianos (términos “bank”) se usa para representar la región cercana al punto crítico .

##### Propiedades termodinámicas a partir de las derivadas de Helmholtz

Todas las propiedades de equilibrio se obtienen de las derivadas parciales de $\alpha$. Una selección de las relaciones principales es:


\[
Z = \frac{Pv}{RT} = 1 + \delta\,\alpha^{\mathrm{r}}_{\delta}
\]




\[
\frac{H - H^{\mathrm{ig}}}{RT}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    + \delta\,\alpha^{\mathrm{r}}_{\delta} + 1
    - \frac{H^{\mathrm{ig}}}{RT}
  \quad\text{(simplified form)}
\]




\[
\frac{S - S^{\mathrm{ig}}}{R}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    - \alpha^{\mathrm{o}} - \alpha^{\mathrm{r}}
  \quad\text{(simplified form)}
\]


donde los subíndices indican derivadas parciales: $\alpha^{\mathrm{r}}_{\delta} = (\partial\alpha^{\mathrm{r}}/\partial\delta)_{\tau}$, etc.

##### Precisión y cobertura de componentes

Las ecuaciones NIST-MEOS están disponibles para más de 200 fluidos en la base de datos de ThermoPack, entre ellos refrigerantes, hidrocarburos, fluidos criogénicos y gases comunes. Para fluidos de referencia como el agua (IAPWS-IF97 ), el dióxido de carbono  y el nitrógeno , las ecuaciones son válidas en todo el dominio del fluido, desde el punto triple hasta varias veces la temperatura crítica, con incertidumbres en la densidad normalmente inferiores al 0.1% y en la velocidad del sonido inferiores al 0.02%.

#### Motor ThermoPack y características computacionales comunes {#sec:thermopack_backend}

Todos los paquetes de propiedades de esta sección usan la biblioteca de código abierto ThermoPack  como motor de cálculo, al que DWSIM accede mediante la capa de interoperabilidad Python .NET. Las características comunes son:

- **Fugacidad y equilibrio de fases:** los coeficientes de fugacidad $\ln\hat\phi_{i}$ se obtienen analíticamente de la respectiva derivada de la energía de Helmholtz o de la forma explícita en la presión.

- **Propiedades calóricas:** las desviaciones de entalpía y entropía respecto a la referencia de gas ideal se calculan analíticamente con identidades termodinámicas estándar.

- **Corrección de Poynting:** los volúmenes molares parciales de las fases condensadas se usan para aplicar una corrección de presión de Poynting a las fugacidades del líquido.

- **Capacidades caloríficas:** $C_{p}$ y $C_{v}$ se evalúan mediante derivadas residuales analíticas complementadas con polinomios de gas ideal o correlaciones de la NASA.

- **Propiedades de transporte:** la viscosidad, la conductividad térmica y la tensión superficial se obtienen con la correlación de Lee–Kesler y otras correlaciones incorporadas dentro del marco estándar de propiedades de transporte de DWSIM.

