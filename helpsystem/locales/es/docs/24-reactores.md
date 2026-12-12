# Reactores

Los modelos de reactores de DWSIM resuelven sistemas de reacciones químicas acoplados con balances de materia y energía. Hay seis tipos de reactores disponibles, y cada uno es adecuado para distintas clases de reacciones y necesidades de modelado:

- Reactor continuo de tanque agitado (CSTR)

- Reactor de flujo pistón (PFR)

- Reactor de minimización de Gibbs

- Reactor de equilibrio (*Equilibrium Reactor*)

- Reactor de conversión (*Conversion Reactor*)

- Biorreactor

Para ejecutar la simulación de un reactor, el usuario debe definir las reacciones químicas que tendrán lugar en el reactor. Esto se hace en el **Administrador de reacciones** (*Reactions Manager*), al que se accede desde el panel **Configuración de la simulación** (*Simulation Settings*) en la interfaz clásica o desde **Herramientas \> Administrador de reacciones** (*Tools \> Reaction Manager*) en la interfaz multiplataforma, que es también la pestaña **Reacciones** (*Reactions*) de la ventana Configuración de la simulación.

Las reacciones pueden ser de tipo equilibrio, conversión, cinética o Catalítica heterogénea (*Heterogeneous Catalytic*). Una o más reacciones se agrupan en un Conjunto de reacciones (*Reaction Set*), que luego se asigna a un bloque de reactor. Un reactor resuelve solo las reacciones contenidas en el conjunto de reacciones que tiene asignado.

Las reacciones de equilibrio se caracterizan por una constante de equilibrio $K$ . La constante de equilibrio se puede obtener de la energía de Gibbs estándar de reacción, de una expresión definida por el usuario (p. ej., un polinomio en la temperatura) o como un valor numérico fijo. Las reacciones de equilibrio se usan en los reactores de equilibrio y de Gibbs.

Las reacciones de conversión se definen por la conversión fraccional de un reactivo base designado. La conversión puede ser un valor fijo o una función de la temperatura del sistema. Las reacciones de conversión se usan exclusivamente en el reactor de conversión.

Las reacciones cinéticas se definen mediante expresiones de velocidad (normalmente de tipo ley de potencias o de Arrhenius). Los reactores CSTR y PFR admiten estas reacciones.

En DWSIM, las reacciones catalíticas heterogéneas deben seguir el mecanismo de Langmuir–Hinshelwood, en el que los compuestos reaccionan sobre la superficie de un catalizador sólido. En este modelo, las velocidades de reacción son función de la cantidad de catalizador (es decir, mol/kg cat.s). Los reactores PFR y CSTR admiten estas reacciones.

#### Reactores cinéticos

DWSIM ofrece dos modelos de reactores cinéticos para simular sistemas regidos por expresiones de velocidad de reacción: el reactor continuo de tanque agitado (CSTR) y el reactor de flujo pistón (PFR). Ambos admiten reacciones cinéticas y catalíticas heterogéneas y pueden operar en varios modos térmicos.

##### Resumen

###### Tipos de reacción admitidos {#tipos-de-reacción-admitidos-.unnumbered}

Tanto el CSTR como el PFR admiten los siguientes tipos de reacción:

- Reacciones cinéticas: se definen por constantes de velocidad directa e inversa y por dependencias de la concentración según la ley de potencias.

- Reacciones catalíticas heterogéneas: se definen por una expresión de velocidad de Langmuir–Hinshelwood (en forma de numerador/denominador) con velocidades proporcionales a la masa de catalizador.

- Cinética basada en scripts: scripts de IronPython definidos por el usuario que devuelven la velocidad de reacción a partir de las concentraciones y la temperatura.

Estos dos modelos de reactor no admiten reacciones de equilibrio ni de conversión; esas reacciones las resuelven las operaciones unitarias de reactor de equilibrio, de Gibbs y de conversión.

###### Expresiones de velocidad de reacción {#expresiones-de-velocidad-de-reacción-.unnumbered}

###### Reacciones cinéticas {#reacciones-cinéticas-.unnumbered}

Para una reacción cinética con componente base B, la velocidad volumétrica neta de reacción es



\[
r=k_{f}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{f,i}}-k_{r}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{r,i}}
\]


donde $C_{i}$ es la concentración molar del componente $i$ en la fase de reacción (mol/m³), $alpha_{i}$ es un factor de conversión de unidades (consulte Base de concentración y factores de conversión), $n_{f,i}$ y $n_{r,i}$ son los órdenes cinéticos directo e inverso, y $k_{f}$ , $k_{r}$ son las constantes de velocidad directa e inversa.







Forma de Arrhenius Cuando se selecciona la opción de Arrhenius, la constante de velocidad se calcula como





\[
k=A\exp\!\left(-\frac{E_{a}}{R\,T}\right)
\]


donde $A$ es el factor preexponencial, $E_{a}$ la energía de activación (J/mol), $R$ = 8.314 J/(mol·K) la constante universal de los gases, y $T$ la temperatura de reacción (K).







Expresión del usuario Como alternativa, $k_{f}$ o $k_{r}$ se pueden dar como una expresión analítica arbitraria de la temperatura $T$ , que se compila y se evalúa en tiempo de ejecución.

Límites de temperatura Si $T<T_{min}$ o $T>T_{max}$ (límites especificados por el usuario), ambas constantes de velocidad se fijan en cero, lo que desactiva la reacción fuera del rango válido.



###### Reacciones catalíticas heterogéneas {#reacciones-catalíticas-heterogéneas-.unnumbered}

Para las reacciones que siguen el mecanismo de Langmuir–Hinshelwood, la velocidad se expresa como



\[
r=\frac{f_{\text{num}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}{f_{\text{den}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}
\]


donde $R_{j}$ y $P_{j}$ denotan las concentraciones del j-ésimo reactivo y del j-ésimo producto, respectivamente, y $T$ es la temperatura. Tanto el numerador como el denominador son expresiones analíticas proporcionadas por el usuario. Las variables $R_{1}$ , $R_{2}$ , ... y $P_{1}$ , $P_{2}$ , ... se asignan en el orden en que los componentes aparecen en la definición de la reacción.

###### Velocidades de producción de los componentes {#velocidades-de-producción-de-los-componentes-.unnumbered}

Una vez que la velocidad de reacción base r se determina y se convierte a unidades SI, la velocidad molar de producción (o de consumo) de cada componente i que participa en la reacción j es



\[
R_{i,j}=\begin{cases}
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;V_{r} & \text{(kinetic reaction)}\\[10pt]
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;W_{\text{cat}} & \text{(heterogeneous catalytic)}
\end{cases}
\]


donde $\nu_{i}$ es el coeficiente estequiométrico del componente $i$ (negativo para los reactivos, positivo para los productos), $\nu_{B}$ es el coeficiente estequiométrico del componente base, $V_{r}$ es el volumen de la fase de reacción (m³), y $W_{cat}$ es la masa de catalizador (kg).

###### Calor de reacción {#calor-de-reacción-.unnumbered}

El calor liberado o absorbido por cada reacción se calcula como



\[
\dot{Q}_{\text{rxn},j}=\Delta H_{\text{rxn},j}\;\dot{\xi}_{j}\times10^{-3}
\]


donde $\Delta H_{rxn,j}$ es el calor de reacción proporcionado por el usuario (kJ/kmol) y $\xi_{j}$ es el avance molar de la reacción j (mol/s). El factor $10^{-3}$ convierte de base kmol a base mol.

###### Base de concentración y factores de conversión {#base-de-concentración-y-factores-de-conversión-.unnumbered}

Internamente, las concentraciones siempre se almacenan como concentraciones molares (mol/m³). Sin embargo, el usuario puede definir las expresiones de velocidad de reacción en otra base. El factor de conversión $\alpha_{i}$ aplicado al componente $i$ transforma la concentración molar interna a la base seleccionada por el usuario según la siguiente tabla.



<a id="tab:convfactors"></a>



| **Base** | **Vapor** | **Líquido** | **Mezcla** |
|:---|:---|:---|:---|
| Concentración molar | $1$ | $1$ | $1$ |
| Fracción molar | $\dfrac{ZRT}{P}$ | $\dfrac{\bar{M}}{1000\,\rho}$ | $\dfrac{\bar{M}}{1000\,\rho}$ |
| Concentración másica | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ |
| Fracción másica | $\dfrac{ZRT}{P}\,\dfrac{1000}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ |
| Actividad | — | $\dfrac{\gamma_i \bar{M}}{1000\,\rho}$ | — |
| Fugacidad | $\gamma_i Z R T$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ |
| Presión parcial | $ZRT$ | — | — |

Tabla 1: Factores de conversión de concentración $\alpha_i$ para las distintas bases de reacción. $Z$: factor de compresibilidad; $\bar{M}$: peso molecular medio de la fase (kg kmol$^{-1}$); $\rho$: densidad de la fase (kg m$^{-3}$); $\gamma_i$: coeficiente de actividad/fugacidad del componente $i$; $P$: presión (Pa).



###### Fases de reacción y volumen de reacción {#fases-de-reacción-y-volumen-de-reacción-.unnumbered}

A cada reacción se le asigna una fase de reacción, que determina el volumen en el que tiene lugar la reacción y el origen de las concentraciones de los componentes.



<a id="tab:rxn_phases"></a>



| **Fase** | **Volumen de reacción $V_r$** | **Origen de la concentración** |
|:---|:---|:---|
| Líquido | $\dfrac{Q_L}{Q_L + Q_S}\,V$ $\dfrac{Q_L}{Q}\,V$ | Molaridad de la fase líquida |
| Vapor | $V_h$ $\dfrac{Q_V}{Q}\,V$ | Molaridad de la fase vapor |
| Mezcla | $V + V_h$ | $C_i = \dot{n}_i / Q$ |
| Sólido | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = \dot{n}_{i,S} / Q_S$ |
| Vapor–Sólido | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = (\dot{n}_{i,V} + \dot{n}_{i,S}) / (Q_V + Q_S)$ |
| Líquido–Sólido | $V$ | $C_i = (\dot{n}_{i,L} + \dot{n}_{i,S}) / (Q_L + Q_S)$ |

Tabla 2: Volumen de reacción $V_r$ y origen de la concentración para cada fase de reacción. $V$: volumen de líquido del reactor; $V_h$: volumen del espacio de cabeza; $Q_L, Q_V, Q_S, Q$: caudales volumétricos de líquido, vapor, sólido y de la mezcla total.



En el modo de una sola salida, el volumen de reacción es la parte fraccional del volumen total del reactor $V$ (con el flujo total $Q$ como denominador). En el modo de dos salidas, el volumen de líquido $V$ se reparte entre el líquido y el sólido según sus fracciones de flujo, y la reacción en fase vapor tiene lugar en el espacio de cabeza $V_{h}$ .

##### Reactor continuo de tanque agitado (CSTR)

El CSTR modela un reactor idealmente mezclado, en el que la composición y la temperatura dentro del recipiente son uniformes e iguales a las condiciones de salida. En DWSIM, la solución en estado estacionario se obtiene con un algoritmo pseudotransitorio que integra el balance molar no estacionario hacia adelante en el tiempo hasta que se alcanza el estado estacionario.

###### Parámetros de entrada {#parámetros-de-entrada-12-.unnumbered}



<a id="tab:cstr_params"></a>



<table>
<caption>Tabla 3: Parámetros de entrada del CSTR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parámetro</strong></th>
<th style="text-align: left;"><strong>Símbolo</strong></th>
<th style="text-align: left;"><strong>Unidad</strong></th>
<th style="text-align: left;"><strong>Descripción</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volumen del reactor</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volumen de reacción activo de líquido/sólido</td>
</tr>
<tr>
<td style="text-align: left;">Espacio de cabeza</td>
<td style="text-align: left;"><span class="math inline">\(V_h\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volumen de la fase vapor (por encima del nivel de líquido)</td>
</tr>
<tr>
<td style="text-align: left;">Cantidad de catalizador</td>
<td style="text-align: left;"><span class="math inline">\(W_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg</td>
<td style="text-align: left;">Masa de catalizador para reacciones catalíticas heterogéneas</td>
</tr>
<tr>
<td style="text-align: left;">Caída de presión</td>
<td style="text-align: left;"><span class="math inline">\(\Delta P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">Caída de presión especificada a través del reactor</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de salida</td>
<td style="text-align: left;"><span class="math inline">\(T_{\text{out}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de salida especificada (solo en el modo de temperatura de salida)</td>
</tr>
<tr>
<td style="text-align: left;">Tolerancia de convergencia</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Criterio de convergencia de la composición (por defecto <span class="math inline">\(10^{-5}\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Máx. iteraciones</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Número máximo de iteraciones de convergencia (por defecto 1000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Solo en el modo Intercambio de calor (<em>Heat Exchange</em>) (consulte la Sección <a href="#eq:cstr_hx" data-reference-type="ref" data-reference="eq:cstr_hx">[eq:cstr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">HTC global (<em>Overall HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente global de transferencia de calor (por defecto 500)</td>
</tr>
<tr>
<td style="text-align: left;">Área de intercambio de calor</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Área de intercambio de calor especificada por el usuario</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de entrada del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de entrada del refrigerante</td>
</tr>
<tr>
<td style="text-align: left;">Caudal másico del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Caudal másico del refrigerante (modos con <span class="math inline">\(T_c\)</span> variable)</td>
</tr>
<tr>
<td style="text-align: left;">Calor específico del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Calor específico del refrigerante (por defecto 4180, agua)</td>
</tr>
<tr>
<td style="text-align: left;">Sentido de flujo del refrigerante</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura constante, cocorriente o contracorriente</td>
</tr>
<tr>
<td style="text-align: left;">Modo de cálculo del área</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automático a partir de la geometría (<span class="math inline">\(A=4V/D\)</span>) o especificado por el usuario</td>
</tr>
<tr>
<td style="text-align: left;">Usar corriente de servicio</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lee las propiedades del refrigerante de la corriente de materia de servicio conectada</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Resistencia térmica de la pared (opcional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Usar propiedades de la pared</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Habilita el cálculo de la resistencia de la pared para <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material de la pared</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Steel, Acero al carbono (<em>Carbon Steel</em>), Hierro fundido (<em>Cast Iron</em>), Acero inoxidable (<em>Stainless Steel</em>), PVC o Copper</td>
</tr>
<tr>
<td style="text-align: left;">Espesor de la pared</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Espesor de la pared del reactor (por defecto 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">HTC interno (<em>Internal HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferencia de calor del lado del proceso (usuario o automático)</td>
</tr>
<tr>
<td style="text-align: left;">HTC externo (<em>External HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferencia de calor del lado del refrigerante (usuario o automático)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Cálculo automático del HTC (opcional, requiere las propiedades de la pared)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diámetro del impulsor</td>
<td style="text-align: left;"><span class="math inline">\(d_{imp}\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diámetro del impulsor para el <span class="math inline">\(h_i\)</span> del recipiente agitado (por defecto 0.05)</td>
</tr>
<tr>
<td style="text-align: left;">Velocidad del impulsor</td>
<td style="text-align: left;"><span class="math inline">\(N\)</span></td>
<td style="text-align: left;">RPM</td>
<td style="text-align: left;">Velocidad de rotación del impulsor (por defecto 100)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de impulsor</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Selección del tipo de impulsor (Flat Blade, Rushton, Pitched Blade, Propeller, Anchor, Helical Ribbon); determina automáticamente la constante de Nusselt <span class="math inline">\(C\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Diámetro de la camisa</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diámetro externo de la camisa anular (por defecto 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Densidad del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Densidad del refrigerante (por defecto 998, o de la corriente de servicio)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosidad del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosidad dinámica del refrigerante (por defecto 0.001, o de la corriente de servicio)</td>
</tr>
<tr>
<td style="text-align: left;">Cond. térmica del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Conductividad térmica del refrigerante (por defecto 0.6, o de la corriente de servicio)</td>
</tr>
</tbody>
</table>



###### Ecuaciones de gobierno {#ecuaciones-de-gobierno-.unnumbered}

En estado estacionario, el balance molar de cada componente i en el reactor es



<a id="eq:cstr_balance"></a>

\[
\dot{n}_{i,\text{out}}=\dot{n}_{i,\text{in}}+\sum_{j}R_{i,j}\tag{1}
\]


donde $n_{i,in}$ y $n_{i,out}$ son los flujos molares de entrada y de salida y $R_{i,j}$ es la velocidad de producción del componente $i$ en la reacción $j$ , dada por la expresión de velocidad de la reacción sobre el volumen de reacción.

###### Tiempo de residencia {#tiempo-de-residencia-.unnumbered}

Los tiempos de residencia del líquido y del vapor se definen como



<a id="eq:cstr_restime"></a>

\[
\tau_{L}=\frac{V}{Q_{L}+Q_{S}},\qquad\tau_{V}=\frac{V_{h}}{Q_{V}}\tag{2}
\]


En el modo de una sola salida (sin una salida de vapor separada), $tau_{L}=tau_{V}=V/Q$ .

###### Modos de operación y balance de energía {#modos-de-operación-y-balance-de-energía-.unnumbered}

###### Modo isotérmico {#modo-isotérmico-.unnumbered}

La temperatura del reactor se mantiene constante en la temperatura de entrada $T_{0}$ . La carga térmica requerida es



<a id="eq:cstr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{3}
\]


donde <span class="roman">$\Delta H_{f,i}^{\circ}$</span> es la entalpía estándar de formación a 25 °C (kJ/kmol), $M_{i}$ la masa molar (kg/kmol), y <span class="roman">$\mathring{H}$</span> denota el flujo de entalpía (kW).

###### Modo adiabático {#modo-adiabático-.unnumbered}

No se intercambia calor con el entorno (Q = 0). La temperatura de salida se determina con un flash entalpía–presión. En cada iteración del lazo de convergencia, la entalpía del producto se calcula a partir de



<a id="eq:cstr_adiabatic"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}\tag{4}
\]


donde $\dot{Q}_{\text{rxn}}=\sum_{j}\dot{Q}_{\text{rxn},j}$ es el calor total liberado por las reacciones. Luego se realiza un flash presión–entalpía para obtener la nueva temperatura.

###### Modo de temperatura de salida {#modo-de-temperatura-de-salida-.unnumbered}

El usuario especifica la temperatura de salida $T_{out}$ . La carga térmica se calcula con la Ec.  [3](#eq:cstr_iso) , con la entalpía de salida evaluada a $T_{out}$ .

###### Modo de intercambio de calor {#modo-de-intercambio-de-calor-.unnumbered}

En este modo, el reactor intercambia calor con un fluido de servicio (camisa o intercambiador de calor externo). La tasa de transferencia de calor se calcula con la ley de enfriamiento de Newton:



<a id="eq:cstr_hx"></a>

\[
\dot{Q}=U\,A\,(T_{c}-T)\tag{5}
\]


donde $U$ es el coeficiente global de transferencia de calor (W/m $^{2}$ /K), $A$ es el área de intercambio de calor (m $^{2}$ ), $T_{c}$ es la temperatura efectiva del refrigerante, y $T$ es la temperatura del reactor (igual a la temperatura de salida, porque el CSTR está bien mezclado). La entalpía del producto en cada iteración pasa a ser



<a id="eq:cstr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}+\frac{\dot{Q}}{1000}\tag{6}
\]


Se admiten tres configuraciones de flujo del refrigerante:

- **Temperatura constante** (*Constant Temperature*): la temperatura del refrigerante se fija en $T_{c,in}$ (p. ej., un servicio en ebullición/condensación o un caudal de refrigerante muy grande).

- **Cocorriente** (*Co-current*) o **Contracorriente** (*Counter-current*): la temperatura del refrigerante cambia a medida que absorbe o libera calor. Como el CSTR está perfectamente mezclado (temperatura uniforme del lado del proceso), las configuraciones en cocorriente y en contracorriente dan el mismo resultado. La temperatura efectiva del refrigerante es la media aritmética:



<a id="eq:cstr_Tc_eff"></a>

\[
T_{c,\text{eff}}=\frac{T_{c,\text{in}}+T_{c,\text{out}}}{2},\qquad T_{c,\text{out}}=T_{c,\text{in}}+\frac{\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{7}
\]


donde $\dot{m}_{c}$ es el caudal másico del refrigerante (kg/s) y $c_{p,c}$ es el calor específico del refrigerante (J/kg/K). La temperatura de salida del refrigerante $T_{c,out}$ se calcula iterativamente junto con la temperatura del reactor.

Las propiedades del refrigerante se pueden especificar como parámetros simples (temperatura de entrada, caudal másico, calor específico) o leer de una corriente de materia de servicio conectada. Cuando se usa una corriente de servicio, las propiedades de fase de la corriente determinan $c_{p,c}$ y $\dot{m}_{c}$ , y la corriente de servicio de salida se actualiza con la temperatura de salida del refrigerante calculada.

Cuando el modo de cálculo del área se configura como**Auto from Geometry**, el área de intercambio de calor se calcula a partir de la superficie lateral del recipiente cilíndrico:



<a id="eq:cstr_hx_area"></a>

\[
A=\pi\,D\,H=\frac{4\,V}{D}\tag{8}
\]


donde $D$ es el diámetro del reactor y $V$ es el volumen del reactor. Como alternativa, el usuario puede especificar el área directamente.

###### Resistencia térmica de la pared {#resistencia-térmica-de-la-pared-.unnumbered}

Cuando se habilita **Usar propiedades de la pared** (*Use Wall Properties*), el coeficiente global de transferencia de calor $U$ se calcula a partir de las resistencias individuales de la película interna, de la pared del reactor y de la película externa:



<a id="eq:cstr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{9}
\]


donde $h_{i}$ es el coeficiente de transferencia de calor del lado del proceso (interno), $h_{o}$ es el coeficiente de transferencia de calor del lado del refrigerante (externo), $\delta_{w}$ es el espesor de la pared, y $k_{w}$ es la conductividad térmica de la pared. La conductividad térmica de la pared depende de la temperatura y se determina a partir del material de pared seleccionado (con las mismas correlaciones que la operación unitaria Tubería). Los materiales admitidos son Steel, Acero al carbono, Hierro fundido, Acero inoxidable, PVC y Cobre comercial (*Commercial Copper*).

###### Cálculo automático del HTC {#cálculo-automático-del-htc-.unnumbered}

Cuando las propiedades de la pared están habilitadas, DWSIM puede calcular opcionalmente los coeficientes de transferencia de calor interno y externo a partir de las propiedades del fluido de proceso y del refrigerante.

**HTC interno (lado del proceso)**. Se usa una correlación de Nusselt para recipientes agitados:



<a id="eq:cstr_stirred_htc"></a>

\[
\text{Nu}=C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{10}
\]


donde el número de Reynolds del impulsor es $\text{Re}_{imp}=\rho\,N\,d_{imp}^{2}/\mu$ , $N$ es la velocidad del impulsor (rev/s), $d_{imp}$ es el diámetro del impulsor, $C$ es la constante de Nusselt que depende del impulsor (se determina automáticamente a partir del tipo de impulsor seleccionado), y $\rho$ , $\mu$ , $k$ , $D$ son la densidad, la viscosidad y la conductividad térmica del fluido de proceso y el diámetro del reactor, respectivamente.

**HTC externo (lado del refrigerante)**. Se usa una correlación de Dittus–Boelter para camisa anular:



<a id="eq:cstr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{11}
\]


donde $D_{h}=D_{j}-D_{o}$ es el diámetro hidráulico de la camisa anular, $D_{j}$ es el diámetro de la camisa, $D_{o}=D+2\delta_{w}$ es el diámetro externo de la pared, y el número de Reynolds se calcula a partir del caudal, la densidad y la viscosidad del refrigerante en la sección transversal anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Las propiedades del refrigerante (densidad, viscosidad, conductividad térmica, calor específico) se pueden especificar manualmente o leer de una corriente de servicio conectada.

###### Algoritmo de solución {#algoritmo-de-solución-1-.unnumbered}

Como la composición de salida depende de las velocidades de reacción, que a su vez dependen de la composición de salida (por la hipótesis de mezcla perfecta), el balance en estado estacionario (Ec.  [1](#eq:cstr_balance) ) se resuelve iterativamente con un enfoque pseudotransitorio. El algoritmo sigue el inventario molar $N_{i}$ (mol) de cada componente dentro del reactor y avanza en pasos de tiempo discretos hasta que la composición alcanza el estado estacionario.







Paso 1: Inicialización El inventario del reactor se inicializa a partir de la corriente de entrada y del tiempo de residencia:





<a id="eq:cstr_init"></a>

\[
N_{i}^{(0)}=\dot{n}_{i,\text{in}}\;\tau\tag{12}
\]


El paso de tiempo inicial es $\Delta t=0.2\,\tau_{L}$ , con un valor de respaldo de 1 s cuando $\tau_{L}=0$ .







Paso 2: Balance molar En cada iteración $k$ , las velocidades de reacción $R_{i}$ se evalúan con la composición y la temperatura actuales. El residuo del balance molar (mol/s) es





<a id="eq:cstr_residual"></a>

\[
b_{i}=\dot{n}_{i,\text{in}}+R_{i}-\dot{n}_{i,\text{out}}\tag{13}
\]








Paso 3: Paso de tiempo adaptativo. El paso de tiempo se restablece a $\Delta t=0.2\,\tau_{L}$ al comienzo de cada iteración y luego se limita para que ningún componente se consuma en más del 80%:





<a id="eq:cstr_dt_limit"></a>

\[
\Delta t\leq\min_{i}\left\{ \frac{0.8\,N_{i}^{(k)}}{|b_{i}|}\;\bigg|\;b_{i}<0,\;N_{i}^{(k)}>0\right\}\tag{14}
\]


Como el paso de tiempo se restablece en cada iteración (en lugar de solo reducirse), se permiten pasos grandes cuando las reacciones son lentas y pasos pequeños cuando son rápidas.







Paso 4: Actualización del inventario El inventario se actualiza y se limita a valores no negativos:





<a id="eq:cstr_update"></a>

\[
N_{i}^{(k+1)}=\max\!\left(0,\;N_{i}^{(k)}+b_{i}\,\Delta t\right)\tag{15}
\]


Las fracciones molares actualizadas $y_{i}=N_{i}^{(k+1)}/\sum N_{j}^{(k+1)}$ se convierten en fracciones másicas, y los flujos molares de salida se vuelven a calcular.







Paso 5: Amortiguamiento de oscilaciones Si el error de composición $E^{(k)}$ aumenta en comparación con la iteración anterior $E^{(k-1)}$ , la solución se amortigua mezclándola con la composición anterior:





<a id="eq:cstr_damping"></a>

\[
y_{i}^{(k+1)}\leftarrow(1-\lambda)\,y_{i}^{(k+1)}+\lambda\,y_{i}^{(k)},\qquad\lambda=\max\!\left(0.3,\;0.5^{n_{\text{osc}}}\right)\tag{16}
\]


donde $n_{osc}$ es el número de iteraciones oscilantes consecutivas. Así se evita que el algoritmo rebote indefinidamente entre dos estados.







Paso 6: Cálculo flash Se actualizan las propiedades de las corrientes. En los modos isotérmico y de temperatura de salida, se realiza un flash temperatura–presión. En los modos adiabático y de intercambio de calor, un flash presión–entalpía determina la nueva temperatura. Para reducir el tiempo de cálculo, en los modos no adiabáticos se omiten los cálculos flash en algunas iteraciones cuando la solución está lejos de la convergencia (el flash siempre se realiza en los modos adiabático y de intercambio de calor, porque la temperatura es una variable acoplada).

Paso 7: Verificación de convergencia El error de composición es





<a id="eq:cstr_comperr"></a>

\[
E^{(k)}=\sum_{i}\left|y_{i}^{(k+1)}-y_{i}^{(k)}\right|\tag{17}
\]


El lazo termina cuando $E^{(k)}<\epsilon$ . En los modos adiabático y de intercambio de calor, se aplica una verificación adicional sobre el cambio relativo de temperatura:



<a id="eq:cstr_temperr"></a>

\[
\frac{\left|T^{(k+1)}-T^{(k)}\right|}{T^{(k)}}<\varepsilon\tag{18}
\]


En los modos adiabático y de intercambio de calor, ambas condiciones deben cumplirse simultáneamente para que el algoritmo converja.

###### Conversiones de los componentes {#conversiones-de-los-componentes-.unnumbered}

Después de la convergencia, la conversión de cada componente se calcula como



<a id="eq:cstr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}},\qquad\dot{n}_{i,\text{in}}>0\tag{19}
\]


###### Modos de salida {#modos-de-salida-.unnumbered}

- Una sola salida: todas las fases salen por una sola corriente; la composición de salida es igual a la composición global de la mezcla en el reactor.

- Dos salidas: el vapor sale por la salida 2; el líquido y el sólido salen por la salida 1. Las reacciones en fase vapor ocurren en el volumen del espacio de cabeza V_h; las reacciones de líquido/sólido ocurren en el volumen del reactor V.

###### Modo dinámico {#modo-dinámico-5-.unnumbered}

Cuando se ejecuta en modo dinámico, el CSTR realiza una sola iteración por paso de integración (el paso de tiempo lo fija el integrador del diagrama de flujo). La corriente de acumulación sigue el contenido del reactor a lo largo del tiempo, y la temperatura y la presión se actualizan mediante cálculos flash en cada paso.

##### Reactor de flujo pistón (PFR)

El PFR modela un reactor tubular en el que el fluido circula por el tubo sin mezcla axial. La composición y la temperatura varían a lo largo del reactor. Las ecuaciones de gobierno son un sistema de ecuaciones diferenciales ordinarias (ODE) que se integran sobre el volumen del reactor.

###### Parámetros de entrada {#parámetros-de-entrada-13-.unnumbered}



<a id="tab:pfr_params"></a>



<table>
<caption>Tabla 4: Parámetros de entrada del PFR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parámetro</strong></th>
<th style="text-align: left;"><strong>Símbolo</strong></th>
<th style="text-align: left;"><strong>Unidad</strong></th>
<th style="text-align: left;"><strong>Descripción</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volumen del reactor</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volumen activo total de todos los tubos</td>
</tr>
<tr>
<td style="text-align: left;">Longitud</td>
<td style="text-align: left;"><span class="math inline">\(L\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Longitud del tubo</td>
</tr>
<tr>
<td style="text-align: left;">Diámetro</td>
<td style="text-align: left;"><span class="math inline">\(D\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diámetro interno del tubo</td>
</tr>
<tr>
<td style="text-align: left;">Número de tubos</td>
<td style="text-align: left;"><span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Número de tubos en paralelo</td>
</tr>
<tr>
<td style="text-align: left;">Paso de volumen</td>
<td style="text-align: left;"><span class="math inline">\(\delta V\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Paso de volumen fraccional para la integración (por defecto 0.01)</td>
</tr>
<tr>
<td style="text-align: left;">Carga de catalizador</td>
<td style="text-align: left;"><span class="math inline">\(w_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Masa de catalizador por unidad de volumen del reactor</td>
</tr>
<tr>
<td style="text-align: left;">Fracción de vacío del catalizador</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon_b\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fracción de vacío del lecho</td>
</tr>
<tr>
<td style="text-align: left;">Diámetro de partícula del catalizador</td>
<td style="text-align: left;"><span class="math inline">\(d_p\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diámetro de las partículas de catalizador (para la caída de presión)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Solo en el modo Intercambio de calor (<em>Heat Exchange</em>) (consulte la Sección <a href="#eq:pfr_hx" data-reference-type="ref" data-reference="eq:pfr_hx">[eq:pfr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">HTC global (<em>Overall HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente global de transferencia de calor (por defecto 500)</td>
</tr>
<tr>
<td style="text-align: left;">Área de intercambio de calor</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Área de intercambio de calor especificada por el usuario (o automática a partir de la geometría)</td>
</tr>
<tr>
<td style="text-align: left;">Modo de cálculo del área</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automático a partir de la geometría de los tubos o especificado por el usuario</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de entrada del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de entrada del refrigerante</td>
</tr>
<tr>
<td style="text-align: left;">Caudal másico del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Caudal másico del refrigerante (modos con <span class="math inline">\(T_c\)</span> variable)</td>
</tr>
<tr>
<td style="text-align: left;">Calor específico del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Calor específico del refrigerante (por defecto 4180, agua)</td>
</tr>
<tr>
<td style="text-align: left;">Sentido de flujo del refrigerante</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura constante, cocorriente o contracorriente</td>
</tr>
<tr>
<td style="text-align: left;">Usar corriente de servicio</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lee las propiedades del refrigerante de la corriente de materia de servicio conectada</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Resistencia térmica de la pared (opcional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Usar propiedades de la pared</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Habilita el cálculo de la resistencia de la pared para <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material de la pared</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Steel, Acero al carbono (<em>Carbon Steel</em>), Hierro fundido (<em>Cast Iron</em>), Acero inoxidable (<em>Stainless Steel</em>), PVC o Copper</td>
</tr>
<tr>
<td style="text-align: left;">Espesor de la pared</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Espesor de la pared del tubo (por defecto 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">HTC interno (<em>Internal HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferencia de calor del lado del proceso (usuario o automático)</td>
</tr>
<tr>
<td style="text-align: left;">HTC externo (<em>External HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferencia de calor del lado del refrigerante (usuario o automático)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Cálculo automático del HTC (opcional, requiere las propiedades de la pared)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diámetro de la camisa</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diámetro externo de la camisa anular (por defecto 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Densidad del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Densidad del refrigerante (por defecto 998, o de la corriente de servicio)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosidad del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosidad dinámica del refrigerante (por defecto 0.001, o de la corriente de servicio)</td>
</tr>
<tr>
<td style="text-align: left;">Cond. térmica del refrigerante</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Conductividad térmica del refrigerante (por defecto 0.6, o de la corriente de servicio)</td>
</tr>
</tbody>
</table>



La geometría del reactor cumple



<a id="eq:pfr_geometry"></a>

\[
V=N_{t}\cdot\frac{\pi D^{2}}{4}\cdot L\tag{20}
\]


y $L$ o $D$ se pueden calcular a partir de las otras dos magnitudes.

###### Ecuaciones de gobierno {#ecuaciones-de-gobierno-1-.unnumbered}

El flujo molar de cada componente i varía a lo largo del volumen del reactor según



<a id="eq:pfr_ode"></a>

\[
\frac{d\dot{n}_{i}}{dV}=-R_{i}\tag{21}
\]


donde $R_{i}$ es la velocidad neta de consumo del componente $i$ (mol/(m³·s)), evaluada a partir de las expresiones de velocidad de reacción. El sistema se integra desde $V=0$ (entrada) hasta $V=V_{total}$ (salida).

###### Tiempo de residencia {#tiempo-de-residencia-1-.unnumbered}



<a id="eq:pfr_restime"></a>

\[
\tau=\frac{V}{Q}\tag{22}
\]


donde $Q$ es el flujo volumétrico total a la entrada.

###### Modos de operación y balance de energía {#modos-de-operación-y-balance-de-energía-1-.unnumbered}

###### Modo isotérmico {#modo-isotérmico-1-.unnumbered}

La temperatura es constante a lo largo del reactor: $T(V)=T_{0}$ . La carga térmica requerida para mantener esta condición es



<a id="eq:pfr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{23}
\]


###### Modo adiabático {#modo-adiabático-1-.unnumbered}

No se intercambia calor ( $Q=0$ ). En cada paso de volumen, la temperatura se actualiza a partir del balance de entalpía:



<a id="eq:pfr_adiabatic"></a>

\[
H_{\text{out}}(V+\Delta V)=H_{\text{in}}(V)-\Delta H_{\text{rxn}}(V)\tag{24}
\]


Un flash presión–entalpía en cada paso da la nueva temperatura T(V + Delta V).

###### Modo no isotérmico y no adiabático {#modo-no-isotérmico-y-no-adiabático-.unnumbered}

Una corriente de energía externa aporta una carga térmica $Q_{ext}$ . En cada paso de volumen, el incremento de entalpía incluye el calor externo en proporción a la fracción de volumen:



<a id="eq:pfr_noniso"></a>

\[
H_{\text{out}}=H_{\text{in}}-\Delta H_{\text{rxn}}+\dot{Q}_{\text{ext}}\cdot\delta V\tag{25}
\]


###### Modo de temperatura de salida {#modo-de-temperatura-de-salida-1-.unnumbered}

La temperatura se interpola linealmente desde $T_{0}$ en la entrada hasta $T_{out}$ en la salida:



<a id="eq:pfr_outletT"></a>

\[
T(V)=T_{0}+(T_{\text{out}}-T_{0})\cdot\frac{V}{V_{\text{total}}}\tag{26}
\]


La carga térmica requerida se calcula después de la integración a partir del balance global de entalpía.

###### Modo de intercambio de calor {#modo-de-intercambio-de-calor-1-.unnumbered}

En este modo, el reactor intercambia calor con un fluido de servicio que circula por una camisa o por el lado de la carcasa. En cada paso de volumen $\delta V$ , la tasa local de transferencia de calor es



<a id="eq:pfr_hx"></a>

\[
\delta\dot{Q}=U\,\delta A\,(T_{c}-T)\tag{27}
\]


donde $U$ es el coeficiente global de transferencia de calor (W/m $^{2}$ /K), $T_{c}$ es la temperatura local del refrigerante, y $T$ es la temperatura local del reactor. El área local de intercambio de calor $\delta A$ se puede calcular automáticamente a partir de la geometría de los tubos:



<a id="eq:pfr_dA"></a>

\[
\delta A=\pi\,D\,L\,\delta V\,N_{t}\tag{28}
\]


o como una fracción del área total especificada por el usuario: $\delta A=A_{\text{user}}\cdot\delta V$ . El balance de entalpía en cada paso de volumen pasa a ser



<a id="eq:pfr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\Delta H_{\text{rxn}}+\frac{\delta\dot{Q}}{1000}\tag{29}
\]


Se admiten tres configuraciones de flujo del refrigerante:

- **Temperatura constante** (*Constant Temperature*): la temperatura del refrigerante $T_{c}$ es fija a lo largo de todo el reactor.

- **Cocorriente** (*Co-current*): el refrigerante circula en el mismo sentido que el fluido de proceso. La temperatura del refrigerante se actualiza en cada paso de volumen:



<a id="eq:pfr_cocurrent"></a>

\[
T_{c}(V+\delta V)=T_{c}(V)-\frac{\delta\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{30}
\]


- **Contracorriente** (*Counter-current*): el refrigerante circula en sentido opuesto. Esto requiere un método de disparo iterativo: se supone la temperatura de salida del refrigerante (en el extremo de entrada del reactor), se integra el reactor hacia adelante siguiendo las temperaturas del proceso y del refrigerante, y se compara la temperatura de entrada del refrigerante en la salida del reactor con el valor especificado. La suposición se actualiza con relajación hasta la convergencia (tolerancia de 0.1 K, factor de relajación de 0.5, hasta 50 iteraciones).

Las propiedades del refrigerante se pueden especificar como parámetros simples (temperatura de entrada, caudal másico, calor específico) o leer de una corriente de materia de servicio conectada. Cuando se conecta una corriente de servicio, sus propiedades de fase se usan para $c_{p,c}$ y $\dot{m}_{c}$ , y la corriente de servicio de salida se actualiza con las condiciones de salida del refrigerante calculadas.

###### Resistencia térmica de la pared {#resistencia-térmica-de-la-pared-1-.unnumbered}

Cuando se habilita **Usar propiedades de la pared** (*Use Wall Properties*), el coeficiente global de transferencia de calor $U$ se calcula a partir de las resistencias individuales en cada paso de volumen:



<a id="eq:pfr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{31}
\]


donde $h_{i}$ es el coeficiente de transferencia de calor del lado de los tubos (interno), $h_{o}$ es el coeficiente de transferencia de calor del lado de la carcasa/camisa (externo), $\delta_{w}$ es el espesor de la pared del tubo, y $k_{w}$ es la conductividad térmica de la pared. La conductividad térmica de la pared depende de la temperatura y se determina a partir del material de pared seleccionado (con las mismas correlaciones que la operación unitaria Tubería). Los materiales admitidos son Steel, Acero al carbono (*Carbon Steel*), Hierro fundido (*Cast Iron*), Acero inoxidable (*Stainless Steel*), PVC y Cobre comercial (*Commercial Copper*). Como $U$ depende de la temperatura a través de $k_{w}(T)$ , se vuelve a calcular en cada paso de volumen.

###### Cálculo automático del HTC {#cálculo-automático-del-htc-1-.unnumbered}

Cuando las propiedades de la pared están habilitadas, DWSIM puede calcular opcionalmente los coeficientes de transferencia de calor interno y externo en cada paso de volumen a partir de las propiedades locales del fluido de proceso y del refrigerante.

**HTC interno (lado de los tubos)**. Se usa la correlación de Dittus–Boelter:



<a id="eq:pfr_tube_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{n},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{32}
\]


donde $n=0.4$ para calentamiento ( $T_{c}>T$ ) y $n=0.3$ para enfriamiento, el número de Reynolds es $\text{Re}=\rho\,v\,D/\mu$ con la velocidad $v=\dot{m}/(\rho\,N_{t}\,\pi D^{2}/4)$ por tubo, y se impone un número de Nusselt mínimo de 3.66 para flujo laminar. Las propiedades del fluido de proceso (densidad $\rho$ , viscosidad $\mu$ , capacidad calorífica $c_{p}$ , conductividad térmica $k$ ) se toman de la corriente de proceso en cada paso.

**HTC externo (lado de la camisa/carcasa)**. Se usa una correlación de Dittus–Boelter para camisa anular:



<a id="eq:pfr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{33}
\]


donde $D_{h}=D_{j}-D_{o}$ es el diámetro hidráulico de la camisa anular, $D_{j}$ es el diámetro de la camisa, $D_{o}=D+2\delta_{w}$ es el diámetro externo del tubo, y el número de Reynolds se calcula a partir del flujo de refrigerante en la sección transversal anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Las propiedades del refrigerante (densidad, viscosidad, conductividad térmica) se pueden especificar manualmente o leer de una corriente de servicio conectada.

###### Métodos de integración de ODE {#métodos-de-integración-de-ode-.unnumbered}

DWSIM ofrece cinco integradores numéricos para el PFR, que se seleccionan con la opción del solver:



<a id="tab:pfr_solvers"></a>



| **Índice** | **Método** | **Notas** |
|:--:|:---|:---|
| 0 | Runge–Kutta implícito (5.º orden) | Recomendado para sistemas rígidos |
| 1 | Runge–Kutta explícito 4(5) | Para problemas no rígidos |
| 2 | Adams–Moulton | Predictor–corrector de varios pasos |
| 3 | BDF de Gear | Para sistemas muy rígidos |
| 4 | OSLO RK4(5) | Runge–Kutta adaptativo con control de paso integrado |

Tabla 5: Solvers de ODE disponibles para el PFR.



###### Control adaptativo del tamaño de paso {#control-adaptativo-del-tamaño-de-paso-.unnumbered}

El PFR usa una estrategia adaptativa de dos niveles para garantizar soluciones físicamente válidas (flujos molares no negativos).







Nivel externo Si se detectan flujos molares negativos después de integrar con el paso de volumen por defecto delta V, todo el cálculo se repite con una fracción menor:





<a id="eq:pfr_outer_adapt"></a>

\[
\delta V\;\longrightarrow\;0.1\,\delta V\;\longrightarrow\;0.05\,\delta V\tag{34}
\]








Nivel interno En cada paso de volumen, si se encuentran concentraciones negativas, el paso se divide a la mitad repetidamente:





<a id="eq:pfr_inner_adapt"></a>

\[
\delta V\;\leftarrow\;\frac{\delta V}{2}\tag{35}
\]


hasta 30 veces. Las concentraciones negativas que están por debajo del umbral $|C_{i}|<10^{-6}$ mol/m³ se fijan en cero en lugar de provocar una reducción del paso.

###### Cálculo de la caída de presión {#cálculo-de-la-caída-de-presión-.unnumbered}

El PFR admite dos correlaciones de caída de presión, que se seleccionan automáticamente según haya o no un lecho de catalizador.

###### Lecho empacado: ecuación de Ergun {#lecho-empacado-ecuación-de-ergun-.unnumbered}

Para los reactores que contienen un lecho de catalizador, la caída de presión por unidad de longitud es



<a id="eq:ergun"></a>

\[
-\frac{dP}{dL}=\frac{150\,\mu\,(1-\varepsilon_{b})^{2}}{\varepsilon_{b}^{3}\,d_{p}^{2}}\,u+\frac{1.75\,\rho\,(1-\varepsilon_{b})}{\varepsilon_{b}^{3}\,d_{p}}\,u^{2}\tag{36}
\]


donde $\mu$ es la viscosidad del fluido (Pa·s), $\epsilon_{b}$ la fracción de vacío del lecho, $d_{p}$ el diámetro de partícula (m), $\rho$ la densidad del fluido (kg/m³), y $u$ la velocidad superficial (m/s).

###### Tubo vacío: correlación de Beggs & Brill {#tubo-vacío-correlación-de-beggs-brill-.unnumbered}

Para tubos vacíos (sin catalizador), se usa la correlación de flujo multifásico de Beggs & Brill, que tiene en cuenta la retención de líquido, el patrón de flujo y la fricción en sistemas gas–líquido.

###### Conversiones de los componentes {#conversiones-de-los-componentes-1-.unnumbered}



<a id="eq:pfr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}}\tag{37}
\]


###### Perfiles de salida {#perfiles-de-salida-.unnumbered}

El PFR registra la concentración, la temperatura y la presión en cada paso de volumen, y así produce perfiles axiales que se pueden visualizar en la interfaz gráfica de DWSIM.

##### Comparación entre el CSTR y el PFR



<a id="tab:comparison"></a>



| **Característica** | **CSTR** | **PFR** |
|:---|:---|:---|
| Hipótesis de mezcla | Mezcla perfecta | Sin mezcla axial |
| Método de solución | Iteración pseudotransitoria | Integración de ODE sobre el volumen |
| Variación espacial | Ninguna (uniforme) | A lo largo del reactor |
| Opciones de solver de ODE | N/A | 5 solvers disponibles |
| Dos salidas (división V/L) | Sí | No |
| Volumen del espacio de cabeza | Sí | No |
| Modo dinámico | Sí | No |
| Caída de presión | Especificada por el usuario | Ergun / Beggs & Brill |
| Especificación del catalizador | Masa total (kg) | Carga (kg m$^{-3}$) |
| Perfiles axiales | N/A | T, P, composición vs. volumen |
| Intercambio de calor | $U\!\cdot\!A\!\cdot\!(T_c-T)$ | $U\!\cdot\!\delta A\!\cdot\!(T_c-T)$ por paso |
| Configuraciones de flujo del refrigerante | Const. $T_c$, cocorriente/contracorriente | Const. $T_c$, cocorriente/contracorriente |
| Corriente de servicio | Opcional | Opcional |
| Resistencia térmica de la pared | $1/U = 1/h_i +\delta_w/k_w + 1/h_o$ | Igual |
| HTC interno automático | Recipiente agitado (Nu $= C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3}$) | Dittus–Boelter (lado de los tubos) |
| HTC externo automático | Camisa anular (Dittus–Boelter) | Camisa anular (Dittus–Boelter) |

Tabla 6: Comparación resumida de los modelos CSTR y PFR de DWSIM.



#### Reactores generales

##### Reactor de conversión (*Conversion Reactor*)

###### Resumen {#resumen-10-.unnumbered}

El Reactor de conversión (*Conversion Reactor*) es el modelo de reacción más simple disponible en DWSIM. El usuario especifica directamente la conversión fraccional de una o más reacciones, y el modelo calcula la composición de salida y el balance de energía resultantes. Como no requiere expresiones cinéticas ni datos de equilibrio, es ideal para estudios preliminares, para verificar balances de masa o para situaciones en las que solo se conoce la conversión global.

###### Principio de funcionamiento {#principio-de-funcionamiento-.unnumbered}

Para cada reacción asignada al reactor, el usuario define un valor de conversión entre 0 y 1 (o una expresión que depende de la temperatura). El modelo consume el componente base según esa conversión y ajusta todas las demás especies mediante la estequiometría de la reacción.

Cuando hay varias reacciones, se agrupan por rango (prioridad). Todas las reacciones del mismo rango se resuelven simultáneamente con un algoritmo de optimización Simplex que encuentra el conjunto de avances de reacción que cumple las conversiones especificadas. Las reacciones de rangos diferentes se resuelven secuencialmente, del rango más bajo al más alto, para que los productos de un grupo se conviertan en los reactivos del siguiente.

###### Definición de la conversión {#definición-de-la-conversión-.unnumbered}

La conversión del componente base de la reacción \$j\$ se define como:



<a id="eq:conv_def"></a>

\[
X_{j}=\frac{n_{0,j}-n_{f,j}}{n_{0,j}}\tag{38}
\]


donde $n_{0,j}$ es el flujo molar inicial del componente base y $n_{f,j}$ es su flujo molar final. La conversión puede ser un valor fijo o una función de la temperatura $T$ (en Kelvin), que se ingresa como una expresión matemática en la configuración de la reacción.

###### Cálculo de los flujos molares {#cálculo-de-los-flujos-molares-.unnumbered}

Para una reacción con coeficientes estequiométricos $\nu_{i}$ (negativos para los reactivos, positivos para los productos) y componente base $b$ , el flujo molar de cada especie a la salida es:



<a id="eq:conv_moles"></a>

\[
n_{i,\text{out}}=n_{i,\text{in}}+\frac{\nu_{i}}{\left|\nu_{b}\right|}\cdot X_{j}\cdot n_{b,\text{in}}\tag{39}
\]


###### Reacciones en paralelo y optimización Simplex {#reacciones-en-paralelo-y-optimización-simplex-.unnumbered}

Cuando dos o más reacciones del mismo rango comparten reactivos, sus avances se determinan simultáneamente. El modelo construye una función objetivo que minimiza la suma de los cuadrados de las diferencias entre las conversiones calculadas y las conversiones objetivo:



<a id="eq:conv_simplex"></a>

\[
\min_{\xi_{1},\dots,\xi_{m}}\sum_{j=1}^{m}\left(X_{j}^{\text{calc}}-X_{j}^{\text{target}}\right)^{2}\tag{40}
\]


Este problema se resuelve con el método Simplex de Nelder-Mead.

###### Balance de energía {#balance-de-energía-2-.unnumbered}

Una vez determinada la composición de salida, un cálculo flash termodinámico (T-P o P-H, según el modo de operación) proporciona la distribución final de fases y las propiedades. El calor de reacción $\Delta H_{r}$ de cada reacción se calcula a partir de las entalpías de los componentes.

En el modo isotérmico, el reactor calcula la carga térmica $Q$ requerida para mantener la temperatura especificada:



<a id="eq:conv_energy"></a>

\[
Q=H_{\text{out}}-H_{\text{in}}\tag{41}
\]


En el modo adiabático ( $Q=0$ ), la temperatura de salida se encuentra iterativamente con un flash P-H.

###### Modos de operación admitidos {#modos-de-operación-admitidos-.unnumbered}



<a id="tab:conv_modes"></a>



| **Modo**                    | **Especificado**          | **Calculado**      |
|:----------------------------|:--------------------------|:-------------------|
| Isotérmico                  | $T_{\text{out}}$, $P$ | $Q$              |
| Adiabático                  | $P$ ($Q=0$)           | $T_{\text{out}}$ |
| No isotérmico/no adiabático | $Q$, $P$              | $T_{\text{out}}$ |

Tabla 7: Modos de operación del Reactor de conversión



###### Consejos prácticos {#consejos-prácticos-.unnumbered}

- Asegúrese de que la conversión especificada no supere la restricción del reactivo limitante; de lo contrario, el modelo puede producir flujos molares negativos.

- Para las conversiones que dependen de la temperatura, la expresión debe usar $T$ como variable (temperatura en Kelvin). Ejemplo: `0.5 + 0.001*(T - 300)` .

- Use los rangos de reacción para modelar etapas de reacción secuenciales (p. ej., A → B → C) y asigne el rango más bajo a la primera etapa.

##### Reactor de equilibrio (*Equilibrium Reactor*)

###### Resumen {#resumen-11-.unnumbered}

El Reactor de equilibrio (*Equilibrium Reactor*) calcula la composición de salida a partir del equilibrio químico. En lugar de especificar qué tan rápido o hasta dónde avanza una reacción, el usuario define la relación de equilibrio, y el modelo encuentra el conjunto de avances de reacción que cumple simultáneamente esas condiciones de equilibrio.

Este modelo es adecuado cuando las reacciones son lo bastante rápidas para que la corriente de salida se acerque al equilibrio termodinámico, lo que es común en procesos a alta temperatura como el reformado, el desplazamiento de gas de agua (water-gas shift) y la combustión.

###### Principio de funcionamiento {#principio-de-funcionamiento-1-.unnumbered}

Para cada reacción de equilibrio, el modelo necesita la constante de equilibrio \$K\_{eq}\$ en función de la temperatura. A partir de las expresiones de equilibrio y de la composición de la alimentación, el modelo resuelve un sistema de ecuaciones no lineales para encontrar los avances de reacción \$\xi_j\$ que cumplen simultáneamente todas las condiciones de equilibrio.

###### Constante de equilibrio {#constante-de-equilibrio-.unnumbered}

La constante de equilibrio se puede proporcionar de varias maneras:



<a id="tab:eq_Ke_bases"></a>



| **Base**            | **Expresión**                       |
|:--------------------|:------------------------------------|
| Actividad           | $K_a = \prod_i a_i^{\nu_i}$       |
| Fugacidad           | $K_f = \prod_i \hat{f}_i^{\nu_i}$ |
| Concentración molar | $K_c = \prod_i C_i^{\nu_i}$       |
| Fracción molar      | $K_x = \prod_i x_i^{\nu_i}$       |
| Presión parcial     | $K_p = \prod_i p_i^{\nu_i}$       |

Tabla 8: Bases disponibles para la constante de equilibrio



La dependencia de $K_{eq}$ con la temperatura se puede proporcionar de tres formas:

1.  Valor constante: un solo número.

2.  Expresión: una fórmula matemática que usa \$T\$ (en Kelvin).

3.  A partir de la energía de Gibbs: se calcula automáticamente a partir de la energía de Gibbs estándar de formación de las especies:



<a id="eq:eq_Ke_gibbs"></a>

\[
\ln K_{eq}(T)=-\frac{\Delta G_{r}^{\circ}(T)}{RT}\tag{42}
\]


donde $\Delta G_{r}^{\circ}=\sum_{i}\nu_{i},G_{f,i}^{\circ}$ es la energía de Gibbs estándar de reacción.

###### Ecuación de equilibrio {#ecuación-de-equilibrio-.unnumbered}

Para cada reacción $j$ , la condición de equilibrio escrita en forma logarítmica es:



<a id="eq:eq_condition"></a>

\[
f_{j}(\boldsymbol{\xi})=\sum_{i}\nu_{i,j}\ln\!\left(\frac{n_{i}(\boldsymbol{\xi})}{n_{\text{total}}(\boldsymbol{\xi})}\right)-\ln K_{eq,j}(T)=0\tag{43}
\]


donde $n_{i}(\boldsymbol{\xi})$ son los flujos molares en función de todos los avances de reacción, y $n_{\text{total}}$ es el flujo molar total. La forma exacta depende de la base elegida (actividad, fugacidad, etc.).

###### Método de solución {#método-de-solución-.unnumbered}

El sistema de \$m\$ ecuaciones no lineales (una por reacción) con $m$ incógnitas (los avances de reacción $\xi_{1},\dots,\xi_{m}$ ) se resuelve con un método de Newton-Raphson. El jacobiano se estima numéricamente, y los avances se actualizan iterativamente:



<a id="eq:eq_newton"></a>

\[
\boldsymbol{\xi}^{(k+1)}=\boldsymbol{\xi}^{(k)}-\mathbf{J}^{-1}\cdot\mathbf{f}\!\left(\boldsymbol{\xi}^{(k)}\right)\tag{44}
\]


La iteración continúa hasta que los residuos están por debajo de la tolerancia especificada (por defecto: $10^{-6}$ ). Para mejorar la robustez, el modelo limita el tamaño de paso de cada actualización de los avances para no saltar a regiones no físicas (flujos molares negativos).

###### Balance de energía {#balance-de-energía-3-.unnumbered}

El balance de energía funciona de la misma manera que en el Reactor de conversión:

- **Modo isotérmico:** el modelo calcula la carga térmica $Q$ necesaria para mantener la temperatura especificada.

- **Modo adiabático:** la temperatura de salida se encuentra iterativamente (el equilibrio se debe volver a resolver en cada temperatura candidata hasta que $Q=0$ ).

###### Consejos prácticos {#consejos-prácticos-1-.unnumbered}

- Cuando se usa la opción "From Gibbs energy" para $K_{eq}$ , la precisión depende de la calidad de los datos de energía de Gibbs de formación de la base de datos de compuestos.

- Para reacciones con constantes de equilibrio muy grandes o muy pequeñas, la formulación logarítmica ayuda a evitar el desbordamiento numérico.

- El solver de Newton-Raphson puede requerir buenas estimaciones iniciales; en los casos difíciles, intente primero con una temperatura inicial más cercana o con un conjunto de reacciones más simple.

##### Reactor de Gibbs

###### Resumen {#resumen-12-.unnumbered}

El Reactor de Gibbs (*Gibbs Reactor*) encuentra la composición de salida que minimiza la energía de Gibbs total del sistema, sujeta a las restricciones de balance de elementos. A diferencia del Reactor de equilibrio (*Equilibrium Reactor*), el usuario no tiene que especificar qué reacciones ocurren: el modelo determina automáticamente la composición de equilibrio a partir de principios termodinámicos.

Este es el modelo de equilibrio más general disponible. Es especialmente útil cuando la red de reacciones es compleja o desconocida, porque solo hay que definir la lista de especies que pueden formarse como productos.

###### Fundamento termodinámico {#fundamento-termodinámico-.unnumbered}

A temperatura y presión constantes, un sistema cerrado alcanza el equilibrio cuando su energía de Gibbs total está en un mínimo. La energía de Gibbs total de la mezcla es:



<a id="eq:gibbs_total"></a>

\[
G_{\text{total}}=\sum_{i=1}^{N}n_{i}\,\mu_{i}=\sum_{i=1}^{N}n_{i}\left[G_{f,i}^{\circ}+RT\ln\!\left(\frac{n_{i}}{\sum_{k}n_{k}}\right)\right]\tag{45}
\]


donde $n_{i}$ es la cantidad molar de la especie \$i\$, \$\mu_i\$ es su potencial químico, $G_{f,i}^{\circ}$ es la energía de Gibbs estándar de formación, $R$ es la constante de los gases, y $T$ es la temperatura absoluta.

###### Problema de optimización {#problema-de-optimización-.unnumbered}

El modelo resuelve la siguiente minimización con restricciones:



<a id="eq:gibbs_min"></a>

\[
\min_{\mathbf{n}}\;G_{\text{total}}(\mathbf{n})\tag{46}
\]


sujeta a las restricciones de balance de elementos:



<a id="eq:gibbs_elem"></a>

\[
\sum_{i=1}^{N}a_{e,i}\,n_{i}=b_{e},\quad e=1,\dots,E\tag{47}
\]


y a la no negatividad:



<a id="eq:gibbs_nonneg"></a>

\[
n_{i}\geq0,\quad i=1,\dots,N\tag{48}
\]


donde $a_{e,i}$ es el número de átomos del elemento $e$ en la especie $i$ , $b_{e}$ es la cantidad total del elemento $e$ en la alimentación (que se conserva), y $E$ es el número de elementos distintos.

###### Método de solución {#método-de-solución-1-.unnumbered}

DWSIM usa el solver IPOPT (Interior Point OPTimizer), un algoritmo de programación no lineal de última generación. Las principales características de la implementación son:

- **Construcción de la matriz de elementos:** el modelo construye la matriz $\mathbf{A}=[a_{e,i}]$ automáticamente a partir de las fórmulas moleculares de todas las especies presentes.

- **Estimación inicial por programación lineal:** antes de llamar a IPOPT, el modelo resuelve un problema LP simplificado para obtener un punto de partida factible, lo que mejora mucho la confiabilidad de la convergencia.

- **Soporte multifásico:** la energía de Gibbs incluye las contribuciones de las fases vapor, líquida y sólida, con modelos de fugacidad adecuados para cada una.

###### Modos de operación {#modos-de-operación-4-.unnumbered}

El Reactor de Gibbs admite dos enfoques de cálculo distintos:



<a id="tab:gibbs_modes"></a>



| **Modo** | **Descripción** |
|:---|:---|
| Minimización directa | Minimiza la energía de Gibbs total sin que haga falta definir reacciones. El usuario solo selecciona qué especies pueden estar presentes. |
| Avances de reacción | Usa las reacciones especificadas y minimiza $G$ con respecto a los avances de reacción $\xi_j$, de forma similar al Reactor de equilibrio, pero lo resuelve mediante optimización en lugar de búsqueda de raíces. |

Tabla 9: Modos de cálculo del Reactor de Gibbs



Para los modos térmicos, se aplican las mismas opciones que en los demás reactores (isotérmico, adiabático y carga térmica especificada).

###### Consejos prácticos {#consejos-prácticos-2-.unnumbered}

- En el modo de minimización directa, el conjunto de especies que usted incluye determina la solución. Si una especie que podría ser producto no está en la lista, no puede aparecer en la salida. En cambio, incluir demasiadas especies termodinámicamente despreciables no suele causar problemas; sus cantidades de equilibrio simplemente serán muy pequeñas.

- El Reactor de Gibbs suele ser más costoso computacionalmente que el Reactor de equilibrio porque resuelve un problema completo de optimización no lineal. Para sistemas de reacción simples y bien definidos, el Reactor de equilibrio puede ser más eficiente.

- El modo adiabático requiere un lazo de iteración externo sobre la temperatura, lo que aumenta el tiempo de cálculo. Si se proporciona una estimación inicial razonable de la temperatura, la convergencia mejora.

- Si el solver informa que el problema no es factible, verifique que los balances de elementos sean coherentes (es decir, que todos los elementos presentes en la alimentación se puedan repartir entre las especies de producto seleccionadas).

##### Reactor de Gibbs (Reaktoro)




![Modelo del Reactor de Gibbs (Reaktoro)](images/screens80/reaktorogibbs.png)

*Modelo del Reactor de Gibbs (Reaktoro)*



La versión Reaktoro del Reactor de Gibbs (*Gibbs Reactor*) es un reactor isotérmico de uso general en el que las especies de producto se determinan sobre la marcha. El usuario define los compuestos reactivos, los elementos activos y otros parámetros. Los productos formados serán función de la Energía libre de Gibbs (*Gibbs Free Energy*) global del sistema según los reactivos y elementos seleccionados.

###### Guía de configuración y cálculo {#guía-de-configuración-y-cálculo-4-.unnumbered}

1.  Configure las conexiones del reactor.

2.  Fases (*Phases*): seleccione las fases activas (Acuoso, Gaseoso, Líquido y Mineral) en la salida del reactor. Debe seleccionar al menos una fase.

3.  Caída de presión (*Pressure Drop*): defina la caída de presión a través del reactor.

4.  Base de datos de componentes (*Component Database*): seleccione la base de datos de componentes que se usará.

5.  Paquete de propiedades (*Property Package*): seleccione el paquete de propiedades que se usará.

6.  Compuestos (*Compounds*): seleccione los compuestos con los que se alimentará el reactor.

7.  Elementos (*Elements*): seleccione los elementos activos en el reactor.

8.  Compound Names: puede cambiar las correspondencias de nombres de compuestos para que coincidan con compuestos específicos de la base de datos seleccionada.

9.  Ejecute el cálculo una vez para obtener una lista de especies de producto.

10. Vuelva al editor y asocie las especies de producto con compuestos de DWSIM. Si se asocia más de una especie con el mismo compuesto, el flujo de salida del compuesto será la suma de los flujos de las especies asociadas.

11. Ejecute el cálculo de nuevo para obtener los flujos de producto correctos.

