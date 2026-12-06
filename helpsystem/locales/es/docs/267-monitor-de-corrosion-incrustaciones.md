# Monitor de corrosión & incrustaciones

El monitor de corrosión e incrustaciones, *Corrosion & Scaling Monitor* (CSM), evalúa los riesgos de corrosión e incrustación en tuberías, intercambiadores de calor y equipos metálicos a partir de una corriente de materia acuosa de DWSIM. Es una extensión de operación unitaria: se asocia a un Segmento de tubería (*Pipe Segment*), a un Intercambiador de calor (*Heat Exchanger*) o a un Intercambiador de calor de carcasa y tubos avanzado (*Advanced Shell-and-Tube Heat Exchanger*) mediante **Herramientas** $\rightarrow$ **Administrador de extensiones de operaciones unitarias** (*Tools, Unit Operation Extension Manager*), y se ejecuta cada vez que se calcula la operación unitaria anfitriona. Lee la corriente de entrada de la anfitriona y sus perfiles calculados de temperatura, presión y velocidad, y deja todas las corrientes sin cambios. Los resultados se escriben como propiedades adicionales de la operación unitaria anfitriona (claves que empiezan por `CSA_`) y como un informe Markdown en `CSA_MarkdownReport`, que se abre en el Visor de informes Markdown (*Markdown Report Viewer*).

El cálculo se organiza en cuatro módulos secuenciales: (1) especiación iónica; (2) velocidades de corrosión; (3) índices de incrustación; (4) vida útil remanente y dosificación de inhibidores.

#### Especiación iónica {#sec:csm:speciation}

La especiación iónica determina las concentraciones y las actividades de los iones en solución a partir de la composición analítica (total) de la corriente (concentraciones totales de carbono, sulfuro, sulfato y cationes metálicos) y de las condiciones de operación $T$ y $P$.

##### Fuerza iónica {#fuerza-iónica-2-.unnumbered}

La fuerza iónica $I$ (mol kg$^{-1}$) se calcula como:


<a id="eq:ionic_strength"></a>

\[
I = \frac{1}{2}\sum_{i} m_i z_i^2\tag{1}
\]


donde $m_i$ es la molalidad del ion $i$ (mol kg$^{-1}$) y $z_i$ es su número de carga.

##### Coeficientes de actividad {#coeficientes-de-actividad-2-.unnumbered}

Se usa el modelo de Debye–Hückel extendido (EDHE) con parámetros de tamaño iónico individuales $a_i$ :


<a id="eq:edhe"></a>

\[
\log_{10}\gamma_i
    = -\frac{A\,z_i^2\,\sqrt{I}}{1 + B\,a_i\,\sqrt{I}}\tag{2}
\]


Los parámetros de Debye–Hückel $A$ y $B$ varían con la temperatura según las correlaciones de :


<a id="eq:A_DH"></a><a id="eq:B_DH"></a>

\[
\begin{align}
  A(T) &= 1.131 + 1.335\times10^{-3}(T-298.15)
            + 1.164\times10^{-5}(T-298.15)^2
  \tag{3} \\
  B(T) &= 3.281 + 5.793\times10^{-3}(T-298.15)
  \tag{4}
\end{align}
\]


donde $T$ es la temperatura en kelvin. Para fuerzas iónicas superiores a 0.5 mol kg$^{-1}$, se usa como alternativa el modelo de Davies:


<a id="eq:davies"></a>

\[
\log_{10}\gamma_i
    = -A\,z_i^2
      \left(\frac{\sqrt{I}}{1+\sqrt{I}} - 0.3\,I\right)\tag{5}
\]


##### Constantes de equilibrio {#constantes-de-equilibrio-.unnumbered}

Todas las constantes de equilibrio se corrigen con la temperatura. La constante de ionización del agua sigue a :


<a id="eq:Kw"></a>

\[
\ln K_w(T)
    = -\frac{4808.1}{T} - 7.077\ln T + 26.88\tag{6}
\]


Para el sistema carbonato, las constantes de primera y segunda disociación del ácido carbónico son:


<a id="eq:Ka1"></a><a id="eq:Ka2"></a>

\[
\begin{align}
  \log_{10}K_{a1,\mathrm{CO_{2}}}(T)
    &\approx -6.35 + 5.0\times10^{-3}(T-298.15)
  \tag{7} \\
  \log_{10}K_{a2,\mathrm{CO_{2}}}(T)
    &\approx -10.33 - 1.4\times10^{-2}(T-298.15)
  \tag{8}
\end{align}
\]


y para el sistema sulfuro :


<a id="eq:Ka1H2S"></a>

\[
\log_{10}K_{a1,\mathrm{H_{2}S}}(T)
    \approx -6.99 - 6.0\times10^{-3}(T-298.15)\tag{9}
\]


##### Procedimiento de solución {#procedimiento-de-solución-.unnumbered}

El balance de carga eléctrica de la solución es:


<a id="eq:charge_balance"></a>

\[
\sum_{\mathrm{cations}} z_i m_i
    = \sum_{\mathrm{anions}} |z_j| m_j\tag{10}
\]


El pH se determina de forma iterativa por Newton–Raphson hasta que $|\Delta\mathrm{pH}| < 10^{-8}$ y $|\Delta I| < 10^{-6}$, y los coeficientes de actividad se recalculan en cada iteración. La actividad de cada especie es entonces:


<a id="eq:activity"></a>

\[
a_i = \gamma_i \, m_i\tag{11}
\]


La Tabla [1](#tab:ion_params) lista los parámetros de tamaño iónico $a_i$ y las cargas $z_i$ usados en el modelo EDHE.



<a id="tab:ion_params"></a>



| Ion         | Fórmula         | $z_i$ | $a_i$ (Å) |
|:------------|:----------------|:-------:|:-----------:|
| Hidrógeno   | H$^{+}$       |    1    |     9.0     |
| Hidróxido   | OH$^{-}$      |   -1    |     3.5     |
| Calcio      | Ca$^{2+}$     |    2    |     6.0     |
| Magnesio    | Mg$^{2+}$     |    2    |     8.0     |
| Bario       | Ba$^{2+}$     |    2    |     5.0     |
| Estroncio   | Sr$^{2+}$     |    2    |     5.0     |
| Hierro(II)  | Fe$^{2+}$     |    2    |     6.0     |
| Hierro(III) | Fe$^{3+}$     |    3    |     9.0     |
| Sodio       | Na$^{+}$      |    1    |     4.0     |
| Potasio     | K$^{+}$       |    1    |     3.0     |
| Cloruro     | Cl$^{-}$      |   -1    |     3.0     |
| Sulfato     | SO$_{4}^{2-}$ |   -2    |     4.0     |
| Bicarbonato | HCO$_{3}^{-}$ |   -1    |     4.0     |
| Carbonato   | CO$_{3}^{2-}$ |   -2    |     4.5     |
| Bisulfuro   | HS$^{-}$      |   -1    |     3.5     |
| Sulfuro     | S$^{2-}$      |   -2    |     5.0     |

Tabla 1: Parámetros iónicos del modelo de Debye–Hückel extendido .



#### Modelos de velocidad de corrosión {#sec:csm:corrosion}

Se evalúan tres mecanismos de corrosión de forma independiente. La velocidad de corrosión total se estima de forma conservadora como la suma de las contribuciones individuales:


<a id="eq:CR_total"></a>

\[
\mathrm{CR}_{\mathrm{total}} = \mathrm{CR}_{\mathrm{CO_{2}}}
                               + \mathrm{CR}_{\mathrm{O_{2}}}
                               + \mathrm{CR}_{\mathrm{H_{2}S}}\tag{12}
\]


El riesgo se clasifica según los umbrales de NACE SP0775 (Tabla [2](#tab:corr_risk)).



<a id="tab:corr_risk"></a>



| Clasificación | $\mathrm{CR}_{\mathrm{total}}$ (mm/yr) |
|:--------------|:----------------------------------------:|
| Despreciable  |                $<0.025$                |
| Bajo          |            $0.025$–$0.1$             |
| Moderado      |             $0.1$–$0.25$             |
| Alto          |             $0.25$–$1.0$             |
| Severo        |                 $>1.0$                 |

Tabla 2: Clasificación del riesgo de corrosión .



##### Corrosión por CO$_{2}$: modelo de de Waard & Milliams {#sec:csm:co2}

La velocidad de corrosión por CO$_{2}$ se calcula con el modelo de de Waard & Milliams , ampliamente validado para sistemas de petróleo y gas:


<a id="eq:CR_CO2_base"></a>

\[
\log_{10}\mathrm{CR}_{\mathrm{base}}
    = 5.8 - \frac{1710}{T} + 0.67\,\log_{10}p_{\mathrm{CO_{2}}}\tag{13}
\]


donde $T$ es la temperatura en kelvin y $p_{\mathrm{CO_{2}}}$ es la presión parcial de CO$_{2}$ en bar. Esta es la ecuación en la que se basa el nomograma de de Waard–Milliams. El resultado está en mm/yr para acero al carbono desnudo en la condición de referencia ($\mathrm{pH} \approx 3.8$, sin película protectora).

La velocidad corregida es:


<a id="eq:CR_CO2"></a>

\[
\mathrm{CR}_{\mathrm{CO_{2}}}
    = \mathrm{CR}_{\mathrm{base}}\;
      f_{T}\; f_{\mathrm{pH}}\; f_{m}\; f_{\mathrm{mat}}\tag{14}
\]


**Factor de temperatura** $f_{T}$: por encima de aproximadamente 60 °C, una capa precipitada de FeCO$_{3}$ se vuelve protectora y reduce la velocidad de corrosión. Los valores se basan en NORSOK M-506 (Tabla [3](#tab:fT)).



<a id="tab:fT"></a>



| Temperatura (°C) | $f_{T}$ |
|:----------------:|:---------:|
|     $<60$      |   1.00    |
|      60–80       |   0.80    |
|      80–100      |   0.60    |
|     100–120      |   0.30    |
|     $>120$     |   0.15    |

Tabla 3: Factor de temperatura $f_{T}$ para la corrosión por CO$_{2}$ .



**Factor de pH** $f_{\mathrm{pH}}$: corrección respecto al pH de referencia de una solución que solo contiene CO$_{2}$ (sin alcalinidad añadida):


<a id="eq:f_pH"></a>

\[
f_{\mathrm{pH}}
    = \min\!\left(10,\;
        10^{0.317\,(\mathrm{pH}_{\mathrm{ref}} - \mathrm{pH})}\right)\tag{15}
\]


El límite superior de 10 impide que el pH reduzca la velocidad en más de un orden de magnitud por debajo de la referencia.

**Factor de transferencia de masa** $f_{m}$: la reacción en la superficie del acero y el transporte del CO$_{2}$ disuelto hasta la pared actúan como resistencias en serie :


<a id="eq:resistances"></a><a id="eq:Vm"></a><a id="eq:fm"></a>

\[
\begin{align}
  \frac{1}{\mathrm{CR}} &= \frac{1}{V_{r}} + \frac{1}{V_{m}} \tag{16} \\
  V_{m} &= 2.45\,\frac{U^{0.8}}{d^{0.2}}\,p_{\mathrm{CO_{2}}} \tag{17} \\
  f_{m} &= \frac{V_{m}}{V_{r} + V_{m}} \tag{18}
\end{align}
\]


donde $V_{r} = \mathrm{CR}_{\mathrm{base}}\,f_{\mathrm{pH}}$ es la velocidad controlada por la reacción (mm/yr), $V_{m}$ es la velocidad limitada por la transferencia de masa (mm/yr), $U$ es la velocidad del líquido (m s$^{-1}$), $d$ es el diámetro interno (m) y $p_{\mathrm{CO_{2}}}$ está en bar. El factor tiende a 1 cuando la transferencia de masa es rápida ($V_{m} \gg V_{r}$) y disminuye a medida que el flujo se hace más lento. Cuando no se dispone de la velocidad, el factor es 1.

**Factor de material** $f_{\mathrm{mat}}$: las aleaciones resistentes a la corrosión presentan velocidades sustancialmente menores que el acero al carbono (Tabla [4](#tab:fmat)).



<a id="tab:fmat"></a>



| Material                          | $f_{\mathrm{mat}}$ |
|:----------------------------------|:--------------------:|
| Acero al carbono (API 5L X52/X65) |        1.000         |
| Acero aleado martensítico 13% Cr  |        0.050         |
| Acero inoxidable dúplex 2205      |        0.010         |
| Inconel 625                       |        0.001         |
| Titanio Gr. 2                     |        0.000         |

Tabla 4: Factor de material $f_{\mathrm{mat}}$ para la corrosión por CO$_{2}$.



##### Corrosión por O$_{2}$ disuelto {#sec:csm:o2}

La corrosión por oxígeno está controlada por la corriente límite catódica de reducción del O$_{2}$:


<a id="eq:iL_O2"></a>

\[
i_{L} = 4F\,k_{m,\mathrm{O_{2}}}\,[\mathrm{O_{2}}]\tag{19}
\]


donde $F = 96485$ C mol$^{-1}$, $k_{m,\mathrm{O_{2}}}$ es el coeficiente de transferencia de masa del O$_{2}$ (m s$^{-1}$) y $[\mathrm{O_{2}}]$ es la concentración molar (mol L$^{-1}$). Conversión a velocidad de corrosión (factor de NACE RP0176 para el hierro, $n=2$):


<a id="eq:CR_O2"></a>

\[
\mathrm{CR}_{\mathrm{O_{2}}}
    = i_{L}\,f_{T}\,f_{\mathrm{Cl}}\,f_{\mathrm{mat}}
      \times 1.16\times10^{-3}\tag{20}
\]


El factor de cloruros tiene en cuenta la ruptura de la película pasiva:


<a id="eq:f_Cl"></a>

\[
f_{\mathrm{Cl}}
    = 1 + 0.5\,\log_{10}\!\left(1 + \frac{m_{\mathrm{Cl^{-}}}}{0.1}\right)\tag{21}
\]


##### Corrosión por H$_{2}$S y evaluación de SSC {#sec:csm:h2s}

La velocidad de corrosión uniforme por H$_{2}$S sigue a :


<a id="eq:CR_H2S"></a>

\[
\mathrm{CR}_{\mathrm{H_{2}S}}
    = 0.1\,p_{\mathrm{H_{2}S}}^{0.36}\,
      \exp\!\left[-3200\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]
      f_{v}\,f_{\mathrm{pH}}\,f_{\mathrm{mat}}\tag{22}
\]


donde $p_{\mathrm{H_{2}S}}$ está en kPa y:


<a id="eq:fv_H2S"></a>

\[
f_{v} = 1 + 0.15\,v^{1.2}\tag{23}
\]


con $v$ la velocidad del fluido en m s$^{-1}$.

La **evaluación de la fisuración por tensión en presencia de sulfuros (SSC)** sigue NACE MR0175 / ISO 15156 . El índice de severidad es:


<a id="eq:SSC_IS"></a><a id="eq:pH_lim"></a>

\[
\begin{align}
  \mathrm{IS} &= \mathrm{pH}_{\mathrm{lim}} - \mathrm{pH}
  \tag{24} \\
  \mathrm{pH}_{\mathrm{lim}}
    &= 3.5 + 0.5\,\log_{10}\!\left(\frac{p_{\mathrm{H_{2}S}}}{100}\right)
  \tag{25}
\end{align}
\]


El riesgo de SSC se señala cuando IS $>0$, $p_{\mathrm{H_{2}S}} \geq 0.3$ kPa, la dureza supera 250 HB (22 HRC) o la tensión de trabajo supera 450 MPa, y el material es susceptible (acero al carbono o 13% Cr).

#### Índices de incrustación {#sec:csm:scaling}

El índice de saturación general $\mathrm{SI}_{i}$ de la especie mineral $i$ es:


<a id="eq:SI"></a>

\[
\mathrm{SI}_{i} = \log_{10}\!\frac{Q_{i}}{K_{\mathrm{sp},i}(T)}\tag{26}
\]


donde $Q_{i}$ es el producto iónico calculado a partir de las actividades iónicas y $K_{\mathrm{sp},i}(T)$ es el producto de solubilidad. $\mathrm{SI} > 0$ indica sobresaturación (riesgo de precipitación); $\mathrm{SI} < 0$ indica subsaturación.

##### Productos de solubilidad {#productos-de-solubilidad-.unnumbered}

Los valores de $K_{\mathrm{sp}}$ dependientes de la temperatura se dan en la Tabla [5](#tab:Ksp).



<a id="tab:Ksp"></a>



| Mineral | Fórmula | $\log_{10}K_{\mathrm{sp}}(T)$ |
|:---|:---|:---|
| Calcita | CaCO$_{3}$ | $-171.91 - 0.0780\,T + 2839.3/T + 71.60\log_{10}T$ |
| Yeso | CaSO$_{4}{\cdot}2$H$_{2}$O | $-4.481 + 9.516\times10^{-3}T_{C} - 1.077\times10^{-4}T_{C}^{2}$ |
| Anhidrita | CaSO$_{4}$ | $-4.268 - 1.869\times10^{-3}T_{C} + 2.577\times10^{-7}T_{C}^{2}$ |
| Barita | BaSO$_{4}$ | $-9.90 - 1.24\times10^{-2}T_{C} + 5.9\times10^{-5}T_{C}^{2}$ |
| Celestina | SrSO$_{4}$ | $-6.63 - 6.7\times10^{-3}T_{C}$ |
| Siderita | FeCO$_{3}$ | $-10.89 + 3.0\times10^{-3}(T-298.15)$ |
| Mackinawita | FeS | $-3.60 - 8.0\times10^{-3}(T-298.15)$ |

Tabla 5: Correlaciones del producto de solubilidad de las principales fases minerales.



$T$ en kelvin; $T_{C} = T - 273.15$ en °C.

##### Índice de saturación de Langelier (LSI) {#índice-de-saturación-de-langelier-lsi-.unnumbered}

El LSI cuantifica la tendencia a la precipitación de CaCO$_{3}$:


<a id="eq:LSI"></a>

\[
\mathrm{LSI} = \mathrm{pH} - \mathrm{pH}_{s}\tag{27}
\]




<a id="eq:pHs"></a>

\[
\mathrm{pH}_{s}
    = \log_{10}\!\frac{K_{a2}}{K_{\mathrm{sp,calcite}}}
      - \log_{10}(a_{\mathrm{Ca^{2+}}})
      - \log_{10}(a_{\mathrm{HCO_{3}^{-}}})\tag{28}
\]


LSI $> 0$: formador de incrustaciones; LSI $< 0$: corrosivo (subsaturado).

##### Índice de estabilidad de Ryznar (RSI) {#índice-de-estabilidad-de-ryznar-rsi-.unnumbered}

El RSI ofrece una mejor correlación con el campo que el LSI:


<a id="eq:RSI"></a>

\[
\mathrm{RSI} = 2\,\mathrm{pH}_{s} - \mathrm{pH}\tag{29}
\]


La interpretación se da en la Tabla [6](#tab:RSI).



<a id="tab:RSI"></a>



|   RSI    | Tendencia                                    |
|:--------:|:---------------------------------------------|
| $<4.5$ | Incrustación severa                          |
| 4.5–5.5  | Incrustación intensa                         |
| 5.5–6.5  | Algo de incrustación                         |
| 6.5–7.0  | Estable / ligera tendencia a la incrustación |
| 7.0–8.0  | Estable / ligeramente corrosivo              |
| 8.0–9.0  | Corrosivo                                    |
| $>9.0$ | Muy corrosivo                                |

Tabla 6: Interpretación del índice de estabilidad de Ryznar .



##### Índice de Stiff–Davis (SDI) {#índice-de-stiffdavis-sdi-.unnumbered}

Para soluciones de alta fuerza iónica ($I > 0.5$ mol kg$^{-1}$, p. ej. agua de mar y salmueras producidas), el SDI corrige el efecto de la salinidad sobre la solubilidad de la calcita:


<a id="eq:SDI"></a>

\[
\mathrm{SDI} = \mathrm{pH} - (p\mathrm{Ca} + p\mathrm{Alk} + K')\tag{30}
\]




<a id="eq:Kprime_SD"></a>

\[
K'(T,I)
    = \bigl[1.845 + 8.0\times10^{-3}\,T_{C}
            - 1.0\times10^{-4}\,T_{C}^{2}\bigr]
      - 0.45\,\sqrt{I} - 0.06\,I\tag{31}
\]


#### Vida útil remanente {#sec:csm:rul}

El análisis de vida útil remanente (RUL) sigue API570 y API 579-1 / ASME FFS-1 .

##### Espesor de retiro {#espesor-de-retiro-.unnumbered}

El espesor mínimo requerido según ASME B31.3 §304.1.2 es:


<a id="eq:t_req"></a>

\[
t_{\mathrm{req}}
    = \frac{P\,D}{2(SE + PY)}\tag{32}
\]


donde $P$ es la presión de diseño (MPa), $D$ el diámetro exterior (mm), $S$ la tensión admisible (MPa), $E$ la eficiencia de la junta soldada, y $Y = 0.4$ para acero al carbono/aleado por debajo de 482 °C. El espesor de retiro es $t_{\mathrm{ret}} = \max(t_{\min}, t_{\mathrm{req}})$.

##### Velocidad de corrosión de diseño {#velocidad-de-corrosión-de-diseño-.unnumbered}

La velocidad de diseño es la más conservadora entre la del modelo mecanicista y la derivada de las inspecciones:


<a id="eq:CR_design"></a>

\[
\mathrm{CR}_{\mathrm{design}}
    = \max(\mathrm{CR}_{\mathrm{model}},\;\mathrm{CR}_{\mathrm{measured}})\tag{33}
\]




<a id="eq:CR_measured"></a>

\[
\mathrm{CR}_{\mathrm{measured}}
    = \frac{t_{\mathrm{prev}} - t_{\mathrm{last}}}
           {\Delta t_{\mathrm{insp}}}\tag{34}
\]


##### Cálculo de la RUL (API 570 Ec. 6.1) {#cálculo-de-la-rul-api-570-ec.-6.1-.unnumbered}

El espesor actual estimado es:


<a id="eq:t_current"></a>

\[
t_{\mathrm{current}}
    = t_{\mathrm{last}} - \mathrm{CR}_{\mathrm{design}}\,\Delta t\tag{35}
\]


y la vida útil remanente:


<a id="eq:RUL"></a>

\[
\mathrm{RUL}
    = \frac{t_{\mathrm{current}} - t_{\mathrm{ret}}}
           {\mathrm{CR}_{\mathrm{design}}}\tag{36}
\]


La vida proyectada se limita a 100 años, ya que una velocidad de corrosión cercana a cero da un valor no acotado.

##### Base del componente en la ejecución como extensión {#base-del-componente-en-la-ejecución-como-extensión-.unnumbered}

Cuando el monitor se ejecuta como extensión, la vida remanente se evalúa donde la velocidad de corrosión es mayor: el tramo de tubería con la mayor velocidad, o el segmento del intercambiador con la mayor velocidad. La pared se considera nueva con su espesor nominal, ya que el diagrama de flujo no contiene un historial de inspecciones, y la presión de diseño es la presión de entrada de la tubería o del lado de proceso del intercambiador. Para una tubería, $t_{\min}$ es un mínimo estructural según el tamaño de la tubería (1.8 mm hasta NPS 2, 2.0 mm para NPS 3, 2.3 mm para NPS 4, 2.8 mm para NPS 6 a 18 y 3.1 mm por encima), limitado a la mitad de la pared nominal. Para un tubo de intercambiador, $t_{\min}$ es el 60 % de la pared nominal, que corresponde al criterio habitual de taponamiento de un 40 % de pérdida de pared. Cuando el intercambiador no tiene geometría de carcasa y tubos, se supone un tubo de 19.05 mm $\times$ 2.11 mm.

##### MAWP e intervalo de inspección {#mawp-e-intervalo-de-inspección-.unnumbered}

La presión máxima de trabajo admisible (MAWP) con el espesor actual (ASME B31.3) es:


<a id="eq:MAWP"></a>

\[
\mathrm{MAWP}
    = \frac{2\,S\,E\,t_{\mathrm{current}}}{D - 2\,Y\,t_{\mathrm{current}}}\tag{37}
\]


Si $\mathrm{MAWP} < P_{\mathrm{design}}$, se genera una alerta de reducción de la capacidad nominal.

El intervalo de inspección se fija en el menor valor entre el máximo de la categoría de riesgo y la mitad de la RUL :


<a id="eq:t_insp"></a>

\[
t_{\mathrm{insp}}
    = \min\!\bigl(t_{\mathrm{max,cat}},\;\tfrac{1}{2}\,\mathrm{RUL}\bigr)\tag{38}
\]




<a id="tab:insp_intervals"></a>



| Riesgo de corrosión | $t_{\mathrm{max,cat}}$ (años) |
|:--------------------|:-------------------------------:|
| Despreciable        |               15                |
| Bajo                |               10                |
| Moderado            |                5                |
| Alto                |                2                |
| Severo              |                1                |

Tabla 7: Intervalos máximos de inspección por categoría de riesgo .



#### Dosificación de inhibidores químicos {#sec:csm:inhibitors}

En la ejecución como extensión, el inhibidor de corrosión se dimensiona en el punto con la mayor velocidad de corrosión, y los inhibidores de incrustación, en el punto con el mayor LSI. Los volúmenes de inyección usan el flujo volumétrico de líquido de la corriente de entrada de la anfitriona, con los objetivos por defecto de la Tabla [9](#tab:params).

##### Inhibidor de corrosión {#inhibidor-de-corrosión-.unnumbered}

La eficiencia de inhibición de las aminas y los fosfatos formadores de película sigue el modelo de adsorción de Langmuir :


<a id="eq:IE"></a>

\[
\eta = 100\,\bigl[1 - e^{-k_{\mathrm{ads}}\,C_{\mathrm{inh}}}\bigr]\tag{39}
\]




<a id="eq:kads"></a>

\[
k_{\mathrm{ads}}(T)
    = k_{\mathrm{ads}}^{0}\,
      \exp\!\left[-E_{a}\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]\tag{40}
\]


Los parámetros por familia de inhibidor se listan en la Tabla [8](#tab:inh_params).



<a id="tab:inh_params"></a>



| Tipo | Aplicación | $k_{\mathrm{ads}}^{0}$ (L mg$^{-1}$) | $E_{a}$ (K) |
|:---|:--:|:--:|:--:|
| Imidazolina + amida | CO$_{2}$ | 0.060 | 1200 |
| Imidazolina cuaternaria | CO$_{2}$/H$_{2}$S | 0.055 | 1500 |
| Sal de zinc + fosfato | O$_{2}$ | 0.040 | — |
| Formador de película de fosfato de zinc | General | 0.050 | — |

Tabla 8: Parámetros de adsorción de las principales familias de inhibidores de corrosión .



La dosis requerida y el volumen diario de producto son:


<a id="eq:C_inh"></a>

\[
C_{\mathrm{inh}}
    = -\frac{1}{k_{\mathrm{ads}}}\,
       \ln(1 - \eta^{*}), \qquad
  \eta^{*} = 1 - \frac{\mathrm{CR}^{*}}{\mathrm{CR}_{\mathrm{total}}}\tag{41}
\]




<a id="eq:V_prod"></a>

\[
V_{\mathrm{prod}}
    = \frac{C_{\mathrm{inh}}\,Q}{1000\,\chi_{\mathrm{active}}}\tag{42}
\]


donde $Q$ es el caudal del fluido (m$^{3}$ day$^{-1}$) y $\chi_{\mathrm{active}}$ es la fracción másica de principio activo en el producto comercial.

##### Inhibidores de incrustación: modelo de umbral {#inhibidores-de-incrustación-modelo-de-umbral-.unnumbered}

La inhibición por umbral se basa en concentraciones subestequiométricas de fosfonatos o polímeros para bloquear el crecimiento de los cristales . La dosis umbral para el CaCO$_{3}$ es:


<a id="eq:Cth_CaCO3"></a>

\[
C_{\mathrm{th,CaCO_{3}}}
    = A\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{HCO_{3}^{-}}}}{1000}}\;
      (\mathrm{LSI})^{0.6}\;
      e^{0.02(T_{C} - 25)}\;
      (1 + 0.3\sqrt{I})\tag{43}
\]


donde $c$ está en mg L$^{-1}$ y $A = 0.8$ para HEDP (LSI $< 1.5$) o $A = 1.8$ para DTPMP (LSI $\geq 1.5$).

Para el BaSO$_{4}$ :


<a id="eq:Cth_BaSO4"></a>

\[
C_{\mathrm{th,BaSO_{4}}}
    = 0.45\,
      \sqrt{c_{\mathrm{Ba^{2+}}}}\;
      \mathrm{SI}_{\mathrm{Barite}}^{0.7}\;
      e^{0.025(T_{C} - 25)}\;
      (1 + 0.5\sqrt{I})\tag{44}
\]


Cuando $\mathrm{SI}_{\mathrm{Barite}} > 2.0$, la inhibición por umbral por sí sola puede ser insuficiente; se debe evaluar la eliminación de sulfatos por nanofiltración o la dilución con agua producida.

Para el CaSO$_{4}$ (yeso / anhidrita), se prefieren las mezclas de ATMP y poliacrilato:


<a id="eq:Cth_CaSO4"></a>

\[
C_{\mathrm{th,CaSO_{4}}}
    = 1.5\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{SO_{4}^{2-}}}}{1000}}\;
      (\mathrm{SI}_{\mathrm{max}} + 1)^{0.7}\;
      e^{0.015(T_{C} - 25)}\tag{45}
\]


El coste diario estimado de productos químicos es:


<a id="eq:cost"></a>

\[
C_{\mathrm{chem}}
    = c_{\mathrm{unit}}\,
      \sum_{j} V_{\mathrm{prod},j}\tag{46}
\]


donde $c_{\mathrm{unit}}$ es el coste unitario del producto (USD L$^{-1}$; por defecto: 3.50 USD L$^{-1}$).

#### Análisis incremental en intercambiadores de calor {#sec:csm:hx}

El gradiente de temperatura a lo largo de un intercambiador de calor altera las constantes de equilibrio locales, los índices de saturación y las velocidades de corrosión. El CSM divide el intercambiador en $N$ segmentos ($N = 20$ por defecto) con interpolación lineal:


<a id="eq:T_segment"></a><a id="eq:Tw_segment"></a>

\[
\begin{align}
  T_{\mathrm{fluid},i}
    &= T_{\mathrm{in}} + \frac{i}{N-1}\,(T_{\mathrm{out}} - T_{\mathrm{in}})
  \tag{47} \\
  T_{\mathrm{wall},i}
    &= T_{w,\mathrm{in}} + \frac{i}{N-1}\,(T_{w,\mathrm{out}} - T_{w,\mathrm{in}})
  \tag{48}
\end{align}
\]


En cada segmento $i$, la especiación se recalcula a la temperatura local y se mantienen las concentraciones analíticas de entrada (sin precipitación acumulada), y todos los módulos de corrosión e incrustación se evalúan a la temperatura local de pared $T_{\mathrm{wall},i}$.

El frente de precipitación se define como la posición axial relativa $x_{f}$ en la que el LSI cruza cero, lo que indica el inicio de la deposición de CaCO$_{3}$ a lo largo del haz de tubos.

#### Parámetros de configuración {#sec:csm:params}

Todos los parámetros configurables y sus valores por defecto se listan en la Tabla [9](#tab:params). Cuando el monitor se ejecuta como extensión, la geometría, la velocidad, la presión y el flujo provienen de la operación unitaria anfitriona (Secciones [Vida útil remanente](#sec:csm:rul) y [Dosificación de inhibidores químicos](#sec:csm:inhibitors)), y las demás entradas mantienen sus valores por defecto.



<a id="tab:params"></a>



<table>
<caption>Tabla 9: Parámetros de configuración del monitor de corrosión &amp; incrustaciones.</caption>
<thead>
<tr>
<th style="text-align: left;">Parámetro</th>
<th style="text-align: center;">Unidad</th>
<th style="text-align: center;">Por defecto</th>
<th style="text-align: left;">Descripción</th>
</tr>
</thead>
<tbody>
<tr>
<td colspan="4" style="text-align: center;">Table <a href="#tab:params" data-reference-type="ref" data-reference="tab:params">84</a> (continuación)</td>
</tr>
<tr>
<td style="text-align: left;">Parámetro</td>
<td style="text-align: center;">Unidad</td>
<td style="text-align: center;">Por defecto</td>
<td style="text-align: left;">Descripción</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;">Continúa en la página siguiente…</td>
</tr>
<tr>
<td style="text-align: left;">Diámetro interno</td>
<td style="text-align: center;">m</td>
<td style="text-align: center;">0.1016</td>
<td style="text-align: left;">Diámetro interno de la tubería</td>
</tr>
<tr>
<td style="text-align: left;">Velocidad del fluido</td>
<td style="text-align: center;">m s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">1.0</td>
<td style="text-align: left;">Velocidad media del flujo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{CO_{2}}}\)</span></td>
<td style="text-align: center;">bar</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Presión parcial de CO<span class="math inline">\(_{2}\)</span> (0 = calcular)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{H_{2}S}}\)</span></td>
<td style="text-align: center;">kPa</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Presión parcial de H<span class="math inline">\(_{2}\)</span>S (0 = calcular)</td>
</tr>
<tr>
<td style="text-align: left;">O<span class="math inline">\(_{2}\)</span> disuelto</td>
<td style="text-align: center;">ppb</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Oxígeno disuelto</td>
</tr>
<tr>
<td style="text-align: left;">Material</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">Acero C.</td>
<td style="text-align: left;">Grado del material</td>
</tr>
<tr>
<td style="text-align: left;">Tensión de trabajo</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Tensión de operación</td>
</tr>
<tr>
<td style="text-align: left;">Dureza</td>
<td style="text-align: center;">HB</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Dureza Brinell</td>
</tr>
<tr>
<td style="text-align: left;">Espesor nominal</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">9.53</td>
<td style="text-align: left;">Espesor nominal de pared</td>
</tr>
<tr>
<td style="text-align: left;">Espesor mínimo</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">3.0</td>
<td style="text-align: left;">Espesor mínimo admisible</td>
</tr>
<tr>
<td style="text-align: left;">Diámetro exterior</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">114.3</td>
<td style="text-align: left;">Diámetro exterior</td>
</tr>
<tr>
<td style="text-align: left;">Presión de diseño</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: left;">Presión de diseño</td>
</tr>
<tr>
<td style="text-align: left;">Tensión admisible</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">138.0</td>
<td style="text-align: left;">Tensión admisible del material</td>
</tr>
<tr>
<td style="text-align: left;">Espesor últ. medición</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Espesor de la última inspección UT</td>
</tr>
<tr>
<td style="text-align: left;">Fecha de la última medición</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Fecha de la última inspección UT</td>
</tr>
<tr>
<td style="text-align: left;">Espesor anterior</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Espesor de la inspección anterior</td>
</tr>
<tr>
<td style="text-align: left;">Fecha med. anterior</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Fecha de la inspección anterior</td>
</tr>
<tr>
<td style="text-align: left;">Fecha de instalación</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Fecha de instalación del componente</td>
</tr>
<tr>
<td style="text-align: left;">Caudal del fluido</td>
<td style="text-align: center;">m<span class="math inline">\(^{3}\)</span> day<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">100</td>
<td style="text-align: left;">Caudal volumétrico total</td>
</tr>
<tr>
<td style="text-align: left;">Vel. corr. objetivo</td>
<td style="text-align: center;">mm/yr</td>
<td style="text-align: center;">0.10</td>
<td style="text-align: left;">Velocidad de corrosión objetivo tras la inhibición</td>
</tr>
<tr>
<td style="text-align: left;">LSI objetivo</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">0.0</td>
<td style="text-align: left;">Índice de Langelier objetivo</td>
</tr>
<tr>
<td style="text-align: left;">Coste del producto químico</td>
<td style="text-align: center;">USD L<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">3.50</td>
<td style="text-align: left;">Coste unitario del producto químico</td>
</tr>
</tbody>
</table>



#### Propiedades de salida {#sec:csm:outputs}

Después del cálculo, los resultados están disponibles como `ExtraProperties` de la operación unitaria anfitriona, a las que se accede desde el editor de objetos de DWSIM, la consola de IronPython y la API CAPE-OPEN (Tabla [10](#tab:outputs)). Un segmento de tubería también tiene claves por tramo (`CSA_Sec{n}_…`) y perfiles por incremento (`CSA_Inc…`); un intercambiador de calor tiene las condiciones de sus segmentos con la peor corrosión y la peor incrustación (`CSA_WorstCR_…`, `CSA_WorstLSI_…`).



<a id="tab:outputs"></a>



| Propiedad | Unidad | Descripción |
|:---|:---|:---|
| `CSA_MaxCR_mmyr` | mm/yr | Mayor velocidad de corrosión total |
| `CSA_MaxLSI` | — | Mayor índice de saturación de Langelier |
| `CSA_MaxSI_Barite` | — | Mayor índice de saturación de barita |
| `CSA_MaxSI_Gypsum` | — | Mayor índice de saturación de yeso |
| `CSA_HasSSCRisk` | — | 1 = riesgo de SSC; 0 = sin riesgo |
| `CSA_RUL_yr` | yr | Vida útil remanente |
| `CSA_CurrentThickness_mm` | mm | Espesor actual estimado |
| `CSA_RetirementThickness_mm` | mm | Espesor de retiro |
| `CSA_MAWP_MPa` | MPa | MAWP con el espesor actual |
| `CSA_IntegrityStatus` | — | Estado de integridad (API 570) |
| `CSA_NextInspection` | — | Fecha de la próxima inspección |
| `CSA_CorrInhib_Dose_ppm` | ppm | Dosis de inhibidor de corrosión |
| `CSA_ChemCost_USD_day` | USD/day | Coste diario de productos químicos |
| `CSA_TreatmentStrategy` | — | Estrategia de tratamiento principal |
| `CSA_MarkdownReport` | — | Informe completo (Markdown) |

Tabla 10: Principales propiedades de salida del monitor de corrosión & incrustaciones.



