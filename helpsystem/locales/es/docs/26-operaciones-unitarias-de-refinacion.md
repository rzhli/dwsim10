# Operaciones unitarias de refinación

Esta sección describe un conjunto de modelos simplificados (shortcut) de operaciones unitarias destinados al diseño conceptual, al cierre de balances de masa y energía y a la evaluación tecnoeconómica preliminar de refinerías de petróleo. Cada modelo es un cálculo explícito en estado estacionario que reproduce el comportamiento principal de rendimiento, conversión y reparto de contaminantes de su proceso de referencia sin requerir un ajuste detallado de parámetros cinéticos. Todos los modelos comparten un vector de contaminantes común (azufre, nitrógeno, azufre mercaptánico, Ni/V/Fe, CCR, asfaltenos, TAN) que se transporta a lo largo del diagrama de flujo mediante un reparto entre pseudocomponentes ponderado por masa.

#### Unidad de destilación de crudo simplificada (CDU)

##### Descripción general {#descripción-general-13}

La **CDU shortcut** (*Shortcut CDU*) modela una torre de destilación de crudo atmosférica (opcionalmente acoplada a una de vacío) como un conjunto de separaciones por puntos de corte TBP. El ensayo del crudo de alimentación se caracteriza mediante un conjunto de pseudocomponentes generados a partir de la curva TBP global según el método de Riazi y Daubert . No se realiza un cálculo plato a plato; la torre se trata como una secuencia idealizada de cortes nítidos con un solapamiento especificado por el usuario, expresado mediante una banda de incertidumbre del punto de corte.

##### Topología de las corrientes {#topología-de-las-corrientes-6}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Crude In | Entrada (materia) | Crudo precalentado (después del desalador) |
| LPG / OffGas | Salida (materia) | Livianos de cabeza de la torre |
| Naphtha | Salida (materia) | Corte combinado de nafta liviana + pesada |
| Kerosene | Salida (materia) | Extracción lateral de queroseno / jet |
| Diesel | Salida (materia) | Extracción lateral de diésel liviano + pesado (AGO) |
| AR / Bottoms | Salida (materia) | Residuo atmosférico |



##### Distribución por puntos de corte

Cada pseudocomponente $c$ de la alimentación se asigna al corte de producto cuya ventana TBP contiene su punto de ebullición normal $T_{b,c}$:


<a id="eq:cdu_cutweight"></a>

\[
w_{c \rightarrow k}
      = \tfrac{1}{2}\!\left[
          \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k-1}}{\sigma\sqrt{2}}\right)
        - \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k}}{\sigma\sqrt{2}}\right)
        \right]\tag{1}
\]


donde $T_{k-1}$ y $T_{k}$ son los puntos de corte TBP inferior y superior del producto $k$ y $\sigma$ (K) es la incertidumbre del punto de corte. Cuando $\sigma \rightarrow 0$, [1](#eq:cdu_cutweight) se reduce a una asignación de corte nítido.

El flujo másico de cada producto se obtiene sumando las fracciones de corte de todos los pseudocomponentes:


<a id="eq:cdu_mprod"></a>

\[
\dot m_k = \sum_{c} w_{c \rightarrow k}\, \dot m_c\tag{2}
\]


##### Reparto de contaminantes

Los contaminantes (S, N, Ni, V, Fe, CCR, asfaltenos) se distribuyen según curvas de concentración en función del punto de ebullición suministradas por el usuario o, alternativamente, con las correlaciones predeterminadas de Gary, Handwerk & Kaiser . Los metales y el CCR se concentran en el residuo según


<a id="eq:cdu_contam"></a>

\[
x_k^{\mathrm{cont}} = f_{\mathrm{cont}}(T_{b,k})\tag{3}
\]


con un paso de cierre del balance de masa que renormaliza la distribución para que la masa total de contaminantes en todos los productos coincida con la de la alimentación.

#### Reactor de hidrodesulfuración (HDS)

##### Descripción general {#descripción-general-14}

El modelo **HDS shortcut** (*Shortcut HDS*) representa un reactor de hidrotratamiento de lecho fijo que opera con alimentaciones de destilados medios. La conversión de azufre sigue una expresión cinética de ley de potencia de orden $n$ con dependencia explícita de la presión parcial de hidrógeno , evaluada a la velocidad espacial horaria del líquido (LHSV). La remoción de nitrógeno se calcula opcionalmente con una ley de Arrhenius independiente.

##### Topología de las corrientes {#topología-de-las-corrientes-7}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Feed In | Entrada (materia) | Alimentación de hidrocarburos |
| H$_2$ Make-up | Entrada (materia) | Alimentación de hidrógeno |
| Product Out | Salida (materia) | Hidrocarburo desulfurado |
| Sour Gas Out | Salida (materia) | H$_2$S + NH$_3$ + H$_2$ sin reaccionar |



##### Cinética

La velocidad de conversión de azufre pseudohomogénea es


<a id="eq:hds_rate"></a>

\[
r_{\mathrm{S}} = k(T)\, C_{\mathrm{S}}^{\,n}\, P_{\mathrm{H_2}}^{\,m}\tag{4}
\]


con


<a id="eq:hds_arrhenius"></a>

\[
k(T) = k_0\, \exp\!\left(-\frac{E_a}{R T}\right)\tag{5}
\]


donde $n$ es el orden de reacción respecto al azufre (típicamente 1.5–2), $m$ es el orden respecto a la presión parcial de hidrógeno, $k_0$ es el factor preexponencial, $E_a$ es la energía de activación aparente, $T$ es la temperatura del reactor y $C_{\mathrm{S}}$ es la concentración másica de azufre en la fase líquida.

Al integrar [4](#eq:hds_rate) sobre el tiempo de residencia en el reactor $\tau = 1/\mathrm{LHSV}$ para $n \ne 1$ se obtiene la conversión de azufre:


<a id="eq:hds_conversion"></a>

\[
X_{\mathrm{S}} = 1 - \left[\,1 + (n-1)\, k\, P_{\mathrm{H_2}}^m
          \, C_{\mathrm{S,0}}^{\,n-1}\, \tau\,\right]^{-1/(n-1)}\tag{6}
\]


El azufre mercaptánico se remueve en una fracción especificada por el usuario $X_{\mathrm{RSH}}$, y el azufre removido se agrega a la corriente de gas ácido como H$_2$S.

##### Balance de hidrógeno

El consumo químico de hidrógeno es proporcional a la masa de azufre y (opcionalmente) de nitrógeno removidos:


<a id="eq:hds_h2cons"></a>

\[
\dot n_{\mathrm{H_2}}^{\mathrm{chem}}
        = \alpha_{\mathrm{S}}\, \dot m_{\mathrm{S,rem}}
        + \alpha_{\mathrm{N}}\, \dot m_{\mathrm{N,rem}}\tag{7}
\]


con los coeficientes estequiométricos $\alpha_{\mathrm{S}}$ (mol H$_2$ / kg S) y $\alpha_{\mathrm{N}}$ (mol H$_2$ / kg N).

#### Unidad de craqueo catalítico fluidizado (FCC)

##### Descripción general {#descripción-general-15}

La **Unidad FCC simplificada** (*Shortcut FCC*) admite dos métodos de rendimiento: una *tabla de rendimientos* empírica ajustada según la calidad de la alimentación (CCR) y un modelo simplificado de tres lumps de *cinética de Weekman* . La unidad modela el par riser/regenerador agrupado como un único volumen de conversión que opera a una temperatura, una presión y una relación catalizador/aceite especificadas.

##### Topología de las corrientes {#topología-de-las-corrientes-8}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Feed In | Entrada (materia) | Alimentación de VGO / gasóleo |
| Dry Gas | Salida (materia) | Gas craqueado C$_2^-$ |
| LPG | Salida (materia) | Corte C$_3$–C$_4$ rico en olefinas |
| Gasoline | Salida (materia) | Gasolina de FCC (rango de nafta) |
| LCO | Salida (materia) | Aceite cíclico liviano |
| Slurry | Salida (materia) | Aceite cíclico pesado / slurry |
| Flue Gas | Salida (materia) | Efluente del regenerador (CO$_2$, O$_2$, N$_2$) |



##### Cinética de tres lumps de Weekman

La formulación clásica de tres lumps de Weekman & Nace sigue el gasóleo ($A$), la gasolina ($B$) y el coque+gas ($C$):


<a id="eq:fcc_lumps"></a>

\[
\begin{align}
    A \xrightarrow{k_1} B, \qquad
    A \xrightarrow{k_3} C, \qquad
    B \xrightarrow{k_2} C
    \tag{8}
\end{align}
\]


Si se supone un craqueo del gasóleo de segundo orden y un sobrecraqueo de la gasolina de primer orden, los balances de los lumps a lo largo del riser son


<a id="eq:fcc_odes"></a>

\[
\begin{align}
    \frac{\mathrm d A}{\mathrm d\tau} &= -(k_1 + k_3)\, A^2 \\
    \frac{\mathrm d B}{\mathrm d\tau} &= k_1\, A^2 - k_2\, B
    \tag{9}
\end{align}
\]


donde $\tau$ es el tiempo de residencia en el riser. Todas las constantes de velocidad se modulan con una función de desactivación del catalizador $\phi(t_c)$ que depende del tiempo en operación del catalizador $t_c$ . La conversión $X = 1 - A/A_0$ se obtiene por integración explícita.

##### Método de tabla de rendimientos

Cuando se selecciona el método *Slate*, los rendimientos de los productos $Y_i^0$ a un CCR de referencia se tabulan y se corrigen según el CCR de la alimentación con


<a id="eq:fcc_cokeccr"></a>

\[
Y_{\mathrm{coke}} = Y_{\mathrm{coke}}^0 + \beta_{\mathrm{CCR}}
                        \left(\mathrm{CCR}_{\mathrm{feed}}
                            - \mathrm{CCR}_{\mathrm{ref}}\right)\tag{10}
\]


y todos los demás rendimientos se reequilibran para cerrar el balance de masa.

##### Calor liberado en el regenerador

La carga térmica de combustión del coque en el regenerador es


<a id="eq:fcc_regenduty"></a>

\[
\dot Q_{\mathrm{regen}} = \dot m_{\mathrm{coke}}\,
                              \Delta H_{\mathrm{coke}}^{\mathrm{comb}}\tag{11}
\]


con $\Delta H_{\mathrm{coke}}^{\mathrm{comb}}$ un calor de combustión del coque editable por el usuario (valor predeterminado 32 500 kJ kg$^{-1}$).

#### Hidrocraqueador (HCR)

##### Descripción general {#descripción-general-16}

El **Hidrocraqueador simplificado** (*Shortcut HCR*) convierte VGO / residuo atmosférico en livianos, nafta, queroseno, diésel y aceite no convertido (UCO) según una conversión objetivo y una tabla de rendimientos que se ajusta a medida que la conversión se aleja del punto de referencia. El consumo de hidrógeno se deriva de la conversión y del calor de reacción.

##### Topología de las corrientes {#topología-de-las-corrientes-9}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Feed In | Entrada (materia) | Alimentación de VGO / DAO |
| H$_2$ Make-up | Entrada (materia) | Hidrógeno |
| Fracciones ligeras (*Light Ends*) | Salida (materia) | C$_1$–C$_4$ |
| Naphtha | Salida (materia) | C$_5$–C$_{11}$ |
| Kerosene | Salida (materia) | C$_{11}$–C$_{14}$ |
| Diesel | Salida (materia) | C$_{14}$–C$_{20}$ |
| UCO | Salida (materia) | Aceite no convertido |
| Sour Gas | Salida (materia) | H$_2$S + NH$_3$ + H$_2$ sin reaccionar |



##### Modelo de rendimientos

A la conversión objetivo $X$, el rendimiento de cada corte liviano es


<a id="eq:hcr_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
         \left( 1 + \gamma_i \left( X - X_{\mathrm{base}} \right) \right)\tag{12}
\]


donde $Y_i^{\mathrm{base}}$ es el rendimiento tabulado a la conversión de referencia $X_{\mathrm{base}}$ y $\gamma_i$ es la sensibilidad a la conversión. El rendimiento de UCO se obtiene por cierre del balance de masa. El azufre y el nitrógeno se remueven en fracciones especificadas por el usuario $X_{\mathrm{S}}$ y $X_{\mathrm{N}}$, y la masa removida se informa como H$_2$S y NH$_3$.

##### Calor de reacción

La exotermia neta del reactor es


<a id="eq:hcr_duty"></a>

\[
\dot Q_{\mathrm{rxn}} = - \dot m_{\mathrm{feed}}\, X\,
                              \Delta H_{\mathrm{conv}}\tag{13}
\]


con $\Delta H_{\mathrm{conv}}$ la entalpía liberada por kg de gasóleo convertido.

#### Coquizador retardado

##### Descripción general {#descripción-general-17}

El **Coquizador retardado simplificado** (*Shortcut Coker*) modela un tambor de coquización retardada a una temperatura de salida del horno y una presión del tambor especificadas. Los rendimientos de los productos se calculan con correlaciones empíricas basadas en el CCR al estilo de Gary, Handwerk & Kaiser, con un reparto explícito del gas seco a partir del gas total y del LGO a partir del gasóleo total.

##### Topología de las corrientes {#topología-de-las-corrientes-10}







| **Puerto** | **Sentido**       | **Descripción**            |
|:-----------|:------------------|:---------------------------|
| Feed In    | Entrada (materia) | Residuo de vacío           |
| Dry Gas    | Salida (materia)  | C$_2^-$                  |
| LPG        | Salida (materia)  | C$_3$–C$_4$            |
| Naphtha    | Salida (materia)  | Nafta de coquización       |
| LGO        | Salida (materia)  | Gasóleo liviano            |
| HGO        | Salida (materia)  | Gasóleo pesado             |
| Coke Out   | Salida (materia)  | Coque de petróleo (sólido) |



##### Correlaciones de rendimiento

El rendimiento de coque es una función lineal del residuo de carbono Conradson (CCR) de la alimentación:


<a id="eq:coker_cokeyield"></a>

\[
Y_{\mathrm{coke}} = f_{\mathrm{coke}}\,\mathrm{CCR}_{\mathrm{feed}}\tag{14}
\]


El gas total y la nafta total se expresan como


<a id="eq:coker_gasnph"></a>

\[
\begin{align}
    Y_{\mathrm{gas}} &= a_{\mathrm{gas}}
                     + b_{\mathrm{gas}}\,\mathrm{CCR}_{\mathrm{feed}} \\
    Y_{\mathrm{nph}} &= a_{\mathrm{nph}}
                     + b_{\mathrm{nph}}\,\mathrm{CCR}_{\mathrm{feed}}
    \tag{15}
\end{align}
\]


El gas total se divide en gas seco y GLP mediante la fracción $\phi_{\mathrm{dg}}$; el gasóleo total (obtenido por cierre del balance de masa) se divide en LGO y HGO mediante $\phi_{\mathrm{LGO}}$. Los metales (Ni, V, Fe) se concentran cuantitativamente en el coque. La carga térmica del horno es $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Reformador catalítico

##### Descripción general {#descripción-general-18}

El **Reformador catalítico shortcut** (*Shortcut Reformer*) modela un reformador catalítico de lecho fijo que opera con alimentación de nafta pesada. Los rendimientos de los productos (H$_2$, livianos, reformado) dependen de la severidad RON objetivo; los coeficientes de sensibilidad al RON permiten al usuario calibrar el modelo para una generación de catalizador específica (semirregenerativo, cíclico o CCR).

##### Topología de las corrientes {#topología-de-las-corrientes-11}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Feed In | Entrada (materia) | Nafta pesada hidrotratada |
| H$_2$ Rich | Salida (materia) | Gas de hidrógeno neto |
| Fracciones ligeras (*Light Ends*) | Salida (materia) | C$_1$–C$_4$ |
| Reformate | Salida (materia) | Producto aromático de alto octanaje |



##### Correlación entre rendimiento y severidad

Sean $R$ el RON objetivo del reformado y $R_{\mathrm{base}}$ la severidad de referencia. Los rendimientos de los productos son


<a id="eq:reformer_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R - R_{\mathrm{base}}),\qquad i \in \{\mathrm{H_2, LE, Reformate}\}\tag{16}
\]


donde $s_i$ es la sensibilidad al RON (típicamente $s_{\mathrm{H_2}}>0$, $s_{\mathrm{LE}}>0$, $s_{\mathrm{Reformate}}<0$). La carga térmica del horno es $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Tratador de aminas

##### Descripción general {#descripción-general-19}

El **Tratador de aminas simplificado** (*Shortcut Amine Treater*) separa H$_2$S y CO$_2$ de un gas ácido mediante un disolvente acuoso de alcanolamina. En lugar de resolver el equilibrio líquido–vapor del sistema reactivo H$_2$S/CO$_2$/amina, la unidad usa fracciones de remoción especificadas por el usuario, calibradas con simulaciones rigurosas de columnas o con datos de operación.

##### Topología de las corrientes {#topología-de-las-corrientes-12}







| **Puerto**  | **Sentido**       | **Descripción**                              |
|:------------|:------------------|:---------------------------------------------|
| Sour Gas In | Entrada (materia) | Gas que contiene H$_2$S/CO$_2$           |
| Sweet Gas   | Salida (materia)  | Gas tratado                                  |
| Acid Gas    | Salida (materia)  | Cabeza del regenerador (H$_2$S + CO$_2$) |



##### Remoción de componentes

Para cada componente del gas ácido $i \in \{\mathrm{H_2S, CO_2}\}$,


<a id="eq:amine_removal"></a>

\[
\begin{align}
    \dot n_{i}^{\mathrm{acid}} &= X_i^{\mathrm{rem}}\,
                                  \dot n_{i}^{\mathrm{feed}}\\
    \dot n_{i}^{\mathrm{sweet}} &= (1 - X_i^{\mathrm{rem}})\,
                                   \dot n_{i}^{\mathrm{feed}}
    \tag{17}
\end{align}
\]


Una pequeña fuga de hidrocarburos $\phi_{\mathrm{HC}}$ (fracción molar de los hidrocarburos del gas dulce) se coabsorbe y pasa a la corriente de gas ácido. El caudal de circulación de amina se calcula a partir de


<a id="eq:amine_circ"></a>

\[
\dot V_{\mathrm{amine}} = \lambda\, \dot n_{\mathrm{H_2S}}^{\mathrm{acid}}\tag{18}
\]


donde $\lambda$ es la circulación de amina especificada por el usuario (L de solución de amina por mol de H$_2$S absorbido, típicamente 25–50 para MDEA).

#### Unidad de recuperación de azufre Claus

##### Descripción general {#descripción-general-20}

La **SRU Claus simplificada** (*Shortcut Claus*) modela una SRU Claus modificada de dos o tres etapas como un reactor de conversión agrupado. La unidad recibe gas ácido (H$_2$S + CO$_2$, típicamente del regenerador de aminas) y convierte el H$_2$S en azufre elemental con una fracción de recuperación especificada que refleja las limitaciones globales de equilibrio + cinéticas de los reactores y condensadores Claus.

##### Topología de las corrientes {#topología-de-las-corrientes-13}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Acid Gas In | Entrada (materia) | Alimentación rica en H$_2$S |
| Sulfur Out | Salida (materia) | Azufre elemental (sustituto S$_n$) |
| Tail Gas Out | Salida (materia) | H$_2$S + SO$_2$ sin convertir + inertes |
| Calor residual (*Waste Heat*) | Salida (energía) | Carga térmica del generador de vapor |



##### Estequiometría de la reacción

La reacción Claus global es


<a id="eq:claus_overall"></a>

\[
3\,\mathrm{H_2S} + \tfrac{3}{2}\,\mathrm{O_2}
        \rightarrow \tfrac{3}{n}\,\mathrm{S}_n + 3\,\mathrm{H_2O}\tag{19}
\]


Los moles de H$_2$S que reaccionan son


<a id="eq:claus_hsrxn"></a>

\[
\dot n_{\mathrm{H_2S}}^{\mathrm{rxn}} = X_{\mathrm{rec}}\,
                                            \dot n_{\mathrm{H_2S}}^{\mathrm{feed}}\tag{20}
\]


donde $X_{\mathrm{rec}}$ es la fracción de recuperación de azufre (típicamente 0.95–0.99). El azufre producido se informa con un sustituto de azufre elemental seleccionado por el usuario (S$_1$ de forma predeterminada).

##### Calor residual

La reacción libera un calor ajustable por el usuario por mol de H$_2$S que reacciona $\Delta H_{\mathrm{rxn}}$ (220 kJ/mol de forma predeterminada):


<a id="eq:claus_whb"></a>

\[
\dot Q_{\mathrm{WHB}} = \dot n_{\mathrm{H_2S}}^{\mathrm{rxn}}\,
                             \Delta H_{\mathrm{rxn}}\tag{21}
\]


#### Mezclador de productos

##### Descripción general {#descripción-general-21}

El **Mezclador de productos** (*Product Blender*) reúne varias entradas de corrientes de materia en una única salida, sumando la masa, la energía, la composición y la carga de contaminantes. Se usa con mayor frecuencia aguas arriba de un tanque de almacenamiento o para formar una alimentación combinada fuera del sitio en cierres de diagramas de flujo de TEA/LCA.

##### Topología de las corrientes {#topología-de-las-corrientes-14}

El mezclador tiene un número variable de puertos de entrada ($n_{\mathrm{inlets}} \ge 2$) y una única salida.

##### Ecuaciones de mezcla

La masa y la entalpía de salida siguen la conservación simple:


<a id="eq:blender_mass"></a>

\[
\begin{align}
    \dot m_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot m_j \\
    \dot H_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot H_j
    \tag{22}
\end{align}
\]


La presión de salida es


<a id="eq:blender_pressure"></a>

\[
\begin{align}
    P_{\mathrm{out}} &= \min_{j}\, P_j
        \qquad\text{(mode \textit{Min}, conservative)} \\
    P_{\mathrm{out}} &= \frac{\sum_j \dot m_j\, P_j}{\sum_j \dot m_j}
        \qquad\text{(mode \textit{Average}, mass-weighted)}
    \tag{23}
\end{align}
\]


La temperatura de salida es el promedio de las temperaturas de entrada ponderado por el flujo másico. Las concentraciones de contaminantes de la mezcla se ponderan por masa:


<a id="eq:blender_contam"></a>

\[
x_{\mathrm{out}}^{\mathrm{cont}}
        = \frac{\displaystyle\sum_{j} \dot m_j\, x_j^{\mathrm{cont}}}
               {\displaystyle\sum_{j} \dot m_j}\tag{24}
\]


##### Mezcla de octanaje y RVP

Cuando se mezcla un pool de gasolina, el mezclador también puede estimar los números de octano y la presión de vapor Reid (RVP) del producto a partir de los valores de cada entrada, según las correlaciones de Gary y Handwerk (capítulo 12). Cada entrada $j$ lleva un número de octano research $r_j$, un número de octano motor $m_j$, una RVP y los contenidos de olefinas y aromáticos $O_j$, $A_j$ (% vol). Los valores se leen de las propiedades adicionales de la corriente de entrada (`RON`, `MON`, `RVP` en Pa, `OlefinsVolPct`, `AromaticsVolPct`) cuando existen, y de la configuración de cada puerto en caso contrario. Una entrada sin valor queda fuera de esa mezcla, y la parte del pool que representa se informa como no cubierta. Cuando no se indica el MON, se supone $m_j = r_j$. Cuando no se indica el contenido de aromáticos y la entrada lleva datos PNA, se usa la fracción másica de aromáticos de la alimentación.

Las fracciones de mezcla $f_j$ son los caudales volumétricos de entrada en las condiciones de la corriente (base *Volumen* (*Volume*), la predeterminada) o los caudales másicos de entrada (base *Másica* (*Mass*)); la base volumétrica recurre a la másica cuando no hay un caudal volumétrico disponible. Si las barras indican promedios ponderados por fracción, $\bar r = \sum_j f_j r_j$, $\bar m = \sum_j f_j m_j$, $\overline{rs} = \sum_j f_j r_j s_j$, etc., donde $s_j = r_j - m_j$ es la sensibilidad, los métodos de octanaje son:

- *Lineal* (*Linear*): $R = \bar r$, $M = \bar m$.

- *Ethyl* (método de interacción Ethyl RT-70):


<a id="eq:blender_ethyl"></a>

\[
\begin{align}
          R &= \bar r + a_1 \left(\bar r\,\bar s - \overline{rs}\right)
                      + a_2 \left(\bar O^2 - \overline{O^2}\right)
                      + a_3 \left(\bar A^2 - \overline{A^2}\right) \
          M &= \bar m + b_1 \left(\bar m\,\bar s - \overline{ms}\right)
                      + b_2 \left(\bar O^2 - \overline{O^2}\right)
                      + b_3 \left[\frac{\bar A^2 - \overline{A^2}}{100}\right]^2
          \tag{25}
  \end{align}
\]


  con $a_1 = 0.03324$, $a_2 = 0.00085$, $a_3 = 0$, $b_1 = 0.04285$, $b_2 = 0.00066$ y $b_3 = -0.00632$.

- *User Coefficients*: ecuación [25](#eq:blender_ethyl) con los seis coeficientes que introduce el usuario (de forma predeterminada, son el conjunto publicado).

El índice antidetonante $(R + M)/2$, la sensibilidad $R - M$ y los promedios lineales se informan junto con los valores de la mezcla.

Los métodos de RVP son *Lineal*, $\mathrm{RVP} = \sum_j f_j\,
\mathrm{RVP}_j$, y *Chevron Index*, que mezcla linealmente el índice de mezcla de Chevron $\mathrm{RVPBI} = \mathrm{RVP}^{1.25}$:


<a id="eq:blender_rvp"></a>

\[
\mathrm{RVP}_{\mathrm{blend}}
        = \left(\sum_j f_j\, \mathrm{RVP}_j^{1.25}\right)^{1/1.25}\tag{26}
\]


La ley de potencia es invariante a la escala, por lo que la unidad de presión no importa.

El RON, el MON, las olefinas, los aromáticos y la RVP de la mezcla se escriben en las propiedades adicionales de la corriente de salida con las mismas claves, de modo que un mezclador aguas abajo los toma automáticamente.

#### Unidad de isomerización

##### Descripción general {#descripción-general-22}

La **Unidad de isomerización shortcut** (*Shortcut Isomerization*) convierte la nafta liviana de destilación directa (C$_5$–C$_6$) en un isomerizado de alto octanaje mediante el reordenamiento de parafinas $n$ a isoparafinas sobre un catalizador de Pt/Al$_2$O$_3$-Cl o zeolítico. Los rendimientos se parametrizan en función del aumento de octanaje desde el RON de la alimentación hasta el RON del isomerizado.

##### Topología de las corrientes {#topología-de-las-corrientes-15}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Feed In | Entrada (materia) | Nafta liviana de destilación directa |
| Isomerate | Salida (materia) | Producto iC$_5$/iC$_6$ de alto octanaje |
| Fracciones ligeras (*Light Ends*) | Salida (materia) | Subproductos C$_1$–C$_4$ |



##### Modelo de rendimientos

Sean $R_{\mathrm{iso}}$ y $R_{\mathrm{feed}}$ el RON del isomerizado y de la alimentación. Los rendimientos son


<a id="eq:isom_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R_{\mathrm{iso}} - R_{\mathrm{feed}}),\qquad i \in
        \{\mathrm{Isomerate, LightEnds}\}\tag{27}
\]


La carga térmica del horno es $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$. El azufre y el nitrógeno de la alimentación se reparten entre los productos según fracciones especificadas por el usuario ($\mathrm{SFrac}_{\mathrm{iso}}$, $\mathrm{SFrac}_{\mathrm{LE}}$, $\mathrm{NFrac}_{\mathrm{iso}}$, $\mathrm{NFrac}_{\mathrm{LE}}$).

#### Unidad de alquilación

##### Descripción general {#descripción-general-23}

La **Unidad simplificada de alquilación** (*Shortcut Alkylation*) modela la alquilación catalizada por ácido del isobutano con olefinas livianas (propileno y butenos) para producir un alquilado de alto octanaje y bajo contenido de azufre. El modelo es un cálculo agrupado de rendimiento por conversión de olefinas a una temperatura del reactor, una presión, una relación molar iC$_4$/olefina y una conversión de olefinas especificadas.

##### Topología de las corrientes {#topología-de-las-corrientes-16}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Olefin Feed | Entrada (materia) | Corte de propileno / butileno |
| iC$_4$ Feed | Entrada (materia) | Isobutano (fresco + reciclo) |
| Alkylate | Salida (materia) | Alquilado de alto octanaje |
| Purge | Salida (materia) | Purga de nC$_4$ + pesados |
| Cooler Duty | Salida (energía) | Carga térmica de remoción de calor del reactor |



##### Rendimiento y carga térmica

Sean $\dot m_{\mathrm{ol}}$ el flujo másico de olefinas y $X_{\mathrm{ol}}$ la conversión de olefinas. La masa de alquilado es


<a id="eq:alk_mass"></a>

\[
\dot m_{\mathrm{alk}} = y_{\mathrm{alk}}\, X_{\mathrm{ol}}\,
                            \dot m_{\mathrm{ol}}\tag{28}
\]


donde $y_{\mathrm{alk}}$ (típicamente 1.7–2.2) es el rendimiento de alquilado por kg de olefina que reacciona. Las olefinas sin reaccionar más el nC$_4$ que pasa a la purga forman la corriente de purga. La exotermia del reactor es


<a id="eq:alk_duty"></a>

\[
\dot Q_{\mathrm{cool}} = -\, X_{\mathrm{ol}}\, \dot m_{\mathrm{ol}}\,
                              \Delta H_{\mathrm{alk}}\tag{29}
\]


con $\Delta H_{\mathrm{alk}}$ el calor liberado por kg de olefina que reacciona (típicamente 1350–1500 kJ kg$^{-1}$).

#### Vector de contaminantes compartido

Todos los bloques de refinación anteriores transportan y actualizan un **vector de contaminantes común** que acompaña a cada corriente de materia:







| **Propiedad**                  | **Símbolo**           | **Unidad**  |
|:-------------------------------|:----------------------|:------------|
| Azufre total                   | $x_{\mathrm{S}}$    | % en peso   |
| Nitrógeno total                | $x_{\mathrm{N}}$    | % en peso   |
| Azufre mercaptánico            | $x_{\mathrm{RSH}}$  | % en peso   |
| Níquel                         | $x_{\mathrm{Ni}}$   | ppm en masa |
| Vanadio                        | $x_{\mathrm{V}}$    | ppm en masa |
| Hierro                         | $x_{\mathrm{Fe}}$   | ppm en masa |
| Carbono Conradson              | $x_{\mathrm{CCR}}$  | % en peso   |
| Asfaltenos (insol. en C$_7$) | $x_{\mathrm{asph}}$ | % en peso   |
| Número de acidez total         | $\mathrm{TAN}$      | mg KOH/g    |



En cualquier operación unitaria, el vector de contaminantes de la corriente de salida se calcula mediante un reparto ponderado por masa con fracciones de división editables por el usuario o predeterminadas; los contaminantes removidos (p. ej., el azufre que se informa como H$_2$S) se convierten en el sustituto molecular correspondiente y se informan en la corriente de subproducto.

#### Modulación de rendimientos según PNA {#sec:refining_pna}

Además del vector de contaminantes, cada pseudocomponente puede llevar un triplete de composición parafinas / naftenos / aromáticos (PNA) $(x_{\mathrm{P}}, x_{\mathrm{N}}, x_{\mathrm{A}})$ estimado en el momento de la caracterización a partir de la curva TBP y de la SG global (véase la sección de caracterización de petróleo) o definido por el usuario. La composición PNA promedio de la alimentación se obtiene como una media ponderada por masa sobre los pseudocomponentes de la alimentación que tienen un triplete PNA definido:


<a id="eq:pna_agg"></a>

\[
\bar{x}_{i} \;=\;
        \frac{\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}}
              \dot m_{c}\, x_{i,c}}
             {\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}} \dot m_{c}},
        \qquad i \in \{\mathrm{P}, \mathrm{N}, \mathrm{A}\}\tag{30}
\]


donde $\mathcal{C}_{\mathrm{PF}}$ es el conjunto de pseudocomponentes de fracciones de petróleo para los cuales está definido al menos uno de $x_{\mathrm{P}},\,x_{\mathrm{N}},\,
x_{\mathrm{A}}$. Cuando $\mathcal{C}_{\mathrm{PF}} = \varnothing$, el mecanismo PNA está inactivo y se usan los rendimientos predeterminados (independientes de PNA). Los tripletes se renormalizan para que sumen uno antes de usarlos. Toda operación unitaria que considera PNA informa el triplete PNA de la alimentación (propiedades de salida `Feed xP`, `Feed xN`, `Feed xA`).

Cada unidad que considera PNA aplica una modulación multiplicativa de la forma


<a id="eq:pna_mod"></a>

\[
y'_{j} \;=\; y_{j}\,\bigl(1 + \alpha_{j}\,(\bar{x}_{i} - \bar{x}^{\mathrm{ref}}_{i})\bigr),
    \qquad
    \bar{x}^{\mathrm{ref}}_{i} \;\text{user-configurable}\tag{31}
\]


a un rendimiento o consumo base $y_{j}$ (y el conjunto de rendimientos modulados se renormaliza cuando $j$ recorre una tabla de productos completa). El coeficiente de sensibilidad $\alpha_{j}$ y la fracción PNA de referencia $\bar{x}^{\mathrm{ref}}_{i}$ son parámetros de configuración propios de cada unidad. El comportamiento dependiente de PNA de cada bloque se resume a continuación:







| **Unidad** | **Efecto de la PNA de la alimentación** |
|:---|:---|
| Reformador | Los rendimientos de H$_2$ y de livianos se escalan con $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$, de modo que las naftas ricas en parafinas se deshidrociclan a aromáticos y liberan H$_2$ y gas. |
| Isomerización | Los aromáticos son inertes en la isomerización de C$_5$/C$_6$; una fracción de aromáticos por encima de $\bar{x}^{\mathrm{ref}}_{\mathrm{A}}$ penaliza linealmente el rendimiento de isomerizado y aumenta la fuga de livianos. |
| FCC | La conversión objetivo en el riser se escala con $(1 + \alpha_{X}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ (los gasóleos ricos en parafinas se craquean con más facilidad); el rendimiento de coque se incrementa en $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ por encima de la base determinada por el CCR. |
| HCR | La conversión por paso se acelera con las parafinas mediante $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$; el consumo químico de H$_2$ por kg de alimentación se acelera con los aromáticos mediante $(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}})$ para tener en cuenta la saturación de anillos. |
| HDS | Un término de saturación de aromáticos suma $\dot m_{\mathrm{feed}}\,\bar{x}_{\mathrm{A}}\,f_{\mathrm{sat}}\,(\mathrm{H}_2/\mathrm{kg~Ar})$ a la demanda de hidrógeno calculada a partir de la cinética HDS/HDN de azufre/nitrógeno. |
| Coquizador | El rendimiento de coque aumenta en $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ por encima del valor anclado en el CCR; los rendimientos de gas y nafta aumentan en $(1 + \alpha_{\mathrm{gas}}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$. Los rendimientos se renormalizan para que $\sum_j y_j + y_{\mathrm{coke}} = 1$. |



La consideración de PNA se puede desactivar en cada unidad mediante el indicador `UseFeedPNA`; también está inactiva siempre que la alimentación no tenga datos PNA asociados, lo que hace que la correlación sea estrictamente aditiva respecto a las tablas de rendimientos base.

#### Supuestos y limitaciones comunes

1.  **Estado estacionario.** Todos los bloques se resuelven como modelos de conservación en estado estacionario; no se representan los efectos de inventario dinámico ni de arranque.

2.  **Volumen de conversión agrupado.** Los reactores se tratan como un único bloque agrupado; no se resuelven los perfiles de temperatura, presión ni composición dentro del reactor. La LHSV y el tiempo de residencia intervienen solo a través de su efecto integrado en la conversión global.

3.  **Base de pseudocomponentes.** Las corrientes de alimentación se caracterizan mediante el mecanismo estándar de pseudocomponentes de DWSIM; por lo tanto, la exactitud del modelo depende de la calidad del ensayo de la alimentación (curva TBP, azufre global, nitrógeno, CCR, metales).

4.  **Sin ELV detallado para sistemas reactivos.** Los sistemas reactivos (aminas, Claus) se modelan mediante fracciones de remoción / recuperación calibradas por el usuario, en lugar de un ELV reactivo riguroso. Esto es adecuado para el diseño conceptual, pero se debe verificar con simulaciones rigurosas de columnas/reactores antes de la ingeniería de detalle.

5.  **Las fracciones de división de contaminantes son datos del usuario.** Los coeficientes de reparto predeterminados son solo indicativos y se deben calibrar con datos de operación para cada refinería.

6.  **Cierre del balance de energía.** Las exotermias / endotermias de los reactores se devuelven como corrientes laterales (puertos de energía o resultados de carga térmica). El usuario es responsable de colocar las corrientes de servicios auxiliares correspondientes (horno, enfriador, generador de vapor) en el diagrama de flujo para cerrar el balance de calor global.

#### Procedimiento de solución numérica

Todas las operaciones unitarias de refinación siguen el mismo patrón de cálculo explícito:

1.  Resolver las corrientes de materia y de energía de entrada conectadas; leer la temperatura, la presión, la composición y el vector de contaminantes.

2.  Inicializar la lista de pseudocomponentes a partir de la colección `SelectedCompounds` de la alimentación.

3.  Evaluar las ecuaciones de conversión / rendimiento de la unidad en función de las condiciones de operación configuradas ([6](#eq:hds_conversion), [8](#eq:fcc_lumps), [12](#eq:hcr_yield), [16](#eq:reformer_yield), [20](#eq:claus_hsrxn), etc.).

4.  Repartir la masa de la alimentación entre las corrientes de salida; cerrar el balance de masa ajustando la corriente de residuo / UCO / purga.

5.  Actualizar el vector de contaminantes de cada salida aplicando las fracciones de división especificadas por el usuario y teniendo en cuenta los contaminantes convertidos en el reactor (S $\rightarrow$ H$_2$S, N $\rightarrow$ NH$_3$, S $\rightarrow$ S$_n$).

6.  Fijar la temperatura y la presión de la corriente de salida; cuando no se especifican de forma independiente, la temperatura de salida se calcula con un flash $(P, H)$ que refleja la exotermia del reactor.

7.  Escribir las cargas térmicas del balance de energía en cualquier salida de corriente de energía conectada (horno, enfriador, caldera de recuperación de calor).

8.  Recopilar los indicadores clave de desempeño de cada unidad (conversión, severidad, recuperación, CCR, RON) en el objeto de resultados para mostrarlos en el editor y para su uso posterior en TEA / LCA.

Ninguno de los modelos shortcut de refinación requiere iteraciones; todas las ecuaciones admiten una evaluación explícita en forma cerrada o en una sola pasada, dadas las condiciones de las corrientes de entrada y los parámetros de configuración.

#### Flujo de trabajo típico

1.  Construya el ensayo del crudo agregando pseudocomponentes a partir de una curva TBP (véase *Characterise Crude Assay* en el menú principal de herramientas) y defina las propiedades globales de contaminantes de la corriente de materia de alimentación.

2.  Coloque la *CDU shortcut* (*Shortcut CDU*) en el diagrama de flujo y conecte la alimentación de crudo; verifique que los cortes de producto cierren el balance de masa de la alimentación y la distribución de contaminantes.

3.  Construya la refinería aguas abajo encadenando las demás operaciones unitarias de refinación (HDS, FCC, HCR, coquizador, reformador, isomerización, alquilación) a los cortes de la CDU según corresponda.

4.  Conecte un *Tratador de aminas* (*Amine Treater*) a cada corriente de gas ácido que requiera remoción de H$_2$S, y envíe el gas ácido a la *SRU Claus* (*Claus SRU*).

5.  Use *Mezcladores de productos* (*Product Blenders*) para reunir corrientes en pools de gasolina, diésel y fueloil antes del almacenamiento.

6.  Revise la pestaña **Resultados** (*Results*) de cada unidad para ver los resúmenes de conversión, rendimiento, severidad y vector de contaminantes, y use las calidades resultantes de los pools en las extensiones TEA / LCA de DWSIM para la evaluación económica y ambiental.

