# Otras propiedades

#### Punto crítico verdadero

Los criterios de Gibbs para el punto crítico verdadero de una mezcla de $n$ componentes se pueden expresar de varias formas, pero la más conveniente cuando se usa una ecuación de estado cúbica explícita en la presión es



<a id="eq:PC1"></a>

\[
L=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n1} & \ldots & \ldots & A_{nn}
\end{array}\right|=0\tag{1}
\]




<a id="eq:PC2"></a>

\[
M=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n-1,1} & \ldots & \ldots & A_{n-1,n}\\
\frac{\partial L}{\partial n_{1}} & \ldots & \ldots & \frac{\partial L}{\partial n_{n}}
\end{array}\right|=0,\tag{2}
\]


donde



\[
A_{12}=\left(\frac{\partial^{2}A}{\partial n_{1}\partial n_{2}}\right)_{T,V}
\]


Todos los términos $A$ de las ecuaciones [1](#eq:PC1) y [2](#eq:PC2) son las segundas derivadas de la energía de Helmholtz total $\underline{A}$ con respecto a los moles, a $T$ y $V$ constantes. Los determinantes expresados por [1](#eq:PC1) y [2](#eq:PC2) se resuelven simultáneamente para obtener el volumen y la temperatura críticos. Luego, la presión crítica se obtiene con la EOS original.

DWSIM usa el método descrito por Heidemann y Khalil para calcular el punto crítico verdadero con las ecuaciones de estado de *Peng-Robinson* y *Soave-Redlich-Kwong*.

#### Tabla de consulta de la envolvente de fases

DWSIM puede, de forma opcional, calcular de antemano la envolvente de fases de una corriente de materia y guardarla como una tabla de consulta. Esta tabla se usa con dos fines: la identificación rápida de la región de fases y la estimación de la temperatura inicial en los cálculos de flash basados en la entalpía y en la entropía.

###### Identificación de la región de fases

Dado un punto de consulta $(T,P)$ , la tabla de consulta determina la región de fases con el siguiente algoritmo:

1.  Si hay datos de Equilibrio sólido-líquido (*Solid-Liquid Equilibrium*) disponibles, se interpola la temperatura de solidus $T_{\mathrm{sol}}(P)$ a partir de la curva SLE. Si $T<T_{\mathrm{sol}}$ , el punto está en la región Sólido. Si también hay una curva de liquidus y $T_{\mathrm{sol}}\leq T\leq T_{\mathrm{liq}}$ , el punto está en la región Sólido+Líquido.

2.  Se forma un polígono cerrado concatenando la curva de burbuja (ordenada por presión ascendente) con la curva de rocío (invertida). Una prueba de punto en polígono por trazado de rayos determina si $(T,P)$ está dentro de la región de equilibrio vapor-líquido.

3.  Para presiones por encima de la presión crítica $P_{c}$ , la línea de Widom promediada se interpola a la presión de consulta. Si $T\leq T_{\mathrm{Widom}}(P)$ , el fluido se clasifica como de tipo líquido; en caso contrario, como de tipo vapor.

4.  Fuera de la envolvente VLE, a presiones subcríticas: si $T\leq T_{c}$ , la fase es Líquido; en caso contrario, es Vapor.

###### Estimaciones iniciales del flash

La tabla de consulta guarda los valores de entalpía $H$ y de entropía $S$ a lo largo de las curvas de burbuja y de rocío. En los cálculos de flash presión-entalpía (PH) y presión-entropía (PS), DWSIM interpola a lo largo de estas curvas para dar una estimación inicial de la temperatura $T_{0}$ que reemplaza el valor predeterminado que se pasa al solver iterativo.

Para un flash PH con $(P,H)$ especificados:

- Se buscan en las curvas de burbuja y de rocío los segmentos en los que la entalpía especificada queda acotada a la presión dada.

- Si el punto cae entre la entalpía de burbuja $H_{\mathrm{bub}}(P)$ y la entalpía de rocío $H_{\mathrm{dew}}(P)$ , la temperatura se estima por interpolación lineal:



\[
T_{0}=T_{\mathrm{bub}}+\frac{H-H_{\mathrm{bub}}}{H_{\mathrm{dew}}-H_{\mathrm{bub}}}\left(T_{\mathrm{dew}}-T_{\mathrm{bub}}\right)
\]


- Si el punto está fuera de la región bifásica, se usa como estimación inicial la temperatura del límite más cercano (de burbuja o de rocío).

El mismo procedimiento se aplica a los flashes PS con los valores de entropía. Estas estimaciones mejoran significativamente la convergencia en las regiones supercrítica y cercana al punto crítico, donde las estimaciones iniciales predeterminadas suelen estar lejos de la solución.

###### Configuración

La tabla de consulta se controla con dos propiedades de la corriente de materia:

- **GeneratePhaseEnvelopeLookup** (booleana, False de forma predeterminada) - habilita o deshabilita la generación de la tabla de consulta. Cuando está habilitada, la tabla se construye de forma síncrona antes de cada cálculo de equilibrio.

- **PhaseEnvelopeLookupMode** - elige entre*WidomOnly* (curvas de burbuja, de rocío y de Widom) y*FullEnvelope* (que además incluye las curvas de equilibrio sólido-líquido).

La tabla se guarda con la corriente de materia cuando se guarda la simulación, lo que evita recalcularla al volver a cargarla. Una verificación de la composición garantiza que una tabla guardada solo se reutilice si la composición de la corriente no cambió.

#### Propiedades de flujo en frío del petróleo

##### Índice de refracción

###### Procedimiento API 2B5.1 {#procedimiento-api-2b5.1-.unnumbered}



\[
\begin{eqnarray}
I & = & 0.02266\exp(0.0003905\times(1.8MeABP)+2.468SG-0.0005704(1.8MeABP)\times SG)\times \\
 &  & \times(1.8MeABP)^{0.0572}SG^{-0.72}
\end{eqnarray}
\]




\[
r=\left(\frac{1+2I}{1-I}\right)^{1/2}
\]


\
donde







$r$ Índice de refracción

$SG$ Gravedad específica

$MeABP$ Punto de ebullición medio promediado (K)



##### Punto de inflamación

###### Procedimiento API 2B7.1 {#procedimiento-api-2b7.1-.unnumbered}



\[
PF=\left\{ \left[0.69\times((t_{10ASTM}-273.15)\times9/5+32)-118.2\right]-32\right\} \times5/9+273.15
\]


\
donde







$PF$ Punto de inflamación (K)

$t_{10ASTM}$ Temperatura del 10% vaporizado según ASTM D93 (K)



##### Punto de fluidez

###### Procedimiento API 2B8.1 {#procedimiento-api-2b8.1-.unnumbered}



\[
PFL=\left[753+136(1-\exp(-0.15v_{100}))-572SG+0.0512v_{100}+0.139(1.8MeABP)\right]/1.8
\]


\
donde







$PFL$ Punto de fluidez (K)

$v_{100}$ Viscosidad a 100 °F (cSt)



##### Punto de congelación

###### Procedimiento API 2B11.1 {#procedimiento-api-2b11.1-.unnumbered}



\[
PC=-2390.42+1826SG+122.49K-0.135\times1.8\times MeABP
\]


donde







$PC$ Punto de congelación (K)

$K$ Factor de caracterización API (API)



##### Punto de enturbiamiento

###### Procedimiento API 2B12.1 {#procedimiento-api-2b12.1-.unnumbered}



\[
PN=\left[10^{(-7.41+5.49\log(1.8MeABP)-0.712\times(1.8MeABP)^{0.315}-0.133SG)}\right]/1.8
\]


donde







$PN$ Punto de enturbiamiento (K)



##### Índice de cetano

###### Procedimiento API 2B13.1 {#procedimiento-api-2b13.1-.unnumbered}



\[
\begin{eqnarray}
IC & = & 415.26-7.673API+0.186\times(1.8MeABP-458.67)+3.503API\times \\
 &  & \times\log(1.8MeABP-458.67)-193.816\times\log(1.8MeABP-458.67)
\end{eqnarray}
\]


donde







$IC$ Índice de cetano

$API$ Grado API del petróleo



#### Curvas de destilación y propiedades de productos del petróleo {#sec:distillation-curves}

La utilidad Curvas de destilación (*Distillation Curves*) informa las curvas de destilación de cualquier corriente de materia (compuestos reales, pseudocomponentes o ambos) junto con las propiedades de producto que hacen falta para verificar un pool: punto de inflamación, densidades, viscosidades, puntos de flujo en frío e índice de cetano. Está pensada para los productos de las torres atmosféricas y de vacío, en las que cada corte se debe verificar frente al pool al que va (nafta, combustible de aviación, diésel, gasóleo).

###### Dónde encontrarla

En la interfaz de Windows, ábrala desde **Utilidades \> Curvas de destilación** (*Utilities \> Distillation Curves*) o asóciela a una corriente mediante **Utilidades \> Agregar utilidad** (*Utilities \> Add Utility*), con Corriente de materia (*Material Stream*) y Curvas de destilación. En la interfaz multiplataforma, use **Utilidades \> Curvas de destilación...** (*Utilities \> Distillation Curves...*) o la pestaña Utilidades (*Utilities*) del editor de la corriente. La ventana tiene los datos de entrada a la izquierda y las curvas (gráfico y tabla) y las propiedades del producto a la derecha; **Copiar datos** (*Copy data*) coloca las tablas en el portapapeles.

###### Configuración

- **Usar solo la fase líquida** (*Liquid phase only*): calcula las curvas de la fase líquida de la corriente en lugar de las de toda la corriente.

- **Base de la TBP** (*TBP basis*): porcentaje destilado en volumen de líquido (por defecto), en masa o en moles para la curva TBP. Las curvas D86, D1160 y EFV siempre se expresan en volumen de líquido y la curva D2887 en masa, tal como las definen sus métodos de ensayo.

- **Porcentajes destilados** (*Percents distilled*): los puntos que se informan, separados por comas, de 0 (punto inicial de ebullición) a 100 (punto final de ebullición). Por defecto son 0, 5, 10, 30, 50, 70, 90, 95 y 100.

- **Presión de la D1160** (*D1160 pressure*): la presión de la curva D1160 (10 mmHg por defecto).

- **Presión y método de la EFV** (*EFV pressure and method*): la presión de la curva de vaporización flash de equilibrio, y si esta proviene de cálculos flash o de la correlación de Riazi-Daubert.

##### Curva TBP a partir de la composición de la corriente

La curva de punto de ebullición verdadero se construye a partir de los propios compuestos. Los compuestos se ordenan por punto normal de ebullición $T_{b,i}$; cada uno ocupa su parte de la corriente en la base elegida y hierve a su punto normal de ebullición en la mitad de esa parte. En base de volumen de líquido, la parte del compuesto $i$ es


\[
v_{i}=\frac{x_{i}M_{i}/\rho_{i}^{60}}{\sum_{k}x_{k}M_{k}/\rho_{k}^{60}}
\]


donde $\rho_{i}^{60}$ es la densidad estándar del líquido del compuesto a 60°F (obtenida de su densidad relativa en el caso de un pseudocomponente). Con la fracción acumulada $V_{i}=\sum_{k\le i}v_{k}$, el compuesto $i$ da el punto $\left(100\,(V_{i}-v_{i}/2),\;T_{b,i}\right)$, y la curva pasa por estos puntos mediante interpolación cúbica monótona (Fritsch-Carlson), extrapolada linealmente hasta 0 y 100 %. Las trazas de compuestos que caen en el mismo porcentaje se agrupan en un solo punto. Si la parte de un compuesto es mucho menor que la de su vecino, ese compuesto fijaría por sí solo el extremo de la curva: la curva iría desde el punto del vecino hasta el punto de ebullición de la traza a lo largo de la mitad de la parte del vecino, y un compuesto pesado con una fracción molar de $10^{-15}$ movería el punto del 95 % varios grados. Avanzando hacia fuera desde el compuesto con la mayor parte, si la media parte $h_{i}$ de un punto es menor que una décima de la media parte $h_{a}$ de su vecino interior, el punto se desplaza hacia la temperatura $T_{ref}$ de la recta que pasa por los dos puntos interiores a él,


\[
T_{i}=T_{ref}+\left(\frac{h_{i}}{0.1\,h_{a}}\right)^{2}\left(T_{b,i}-T_{ref}\right)
\]


de modo que una traza sale de la curva a medida que desaparece de la corriente, y un punto de la curva que se usa como especificación secundaria de una columna cambia de forma suave con las variables de la columna. Una corriente cortada de un ensayo con varios pseudocomponentes devuelve la curva TBP del ensayo; una corriente con pocos compuestos da una curva gruesa.

##### ASTM D86

La curva D86 se obtiene de la curva TBP aplicando a la inversa el procedimiento API 3A1.1 . Los puntos del 50 % se relacionan mediante


\[
T_{50}^{TBP}=0.87180\,\left(T_{50}^{D86}\right)^{1.0258}
\]


(temperaturas en °F), y cada segmento de la curva mediante $\Delta T^{TBP}=A\,\left(\Delta T^{D86}\right)^{B}$, con los coeficientes de la Tabla [1](#tab:d86-tbp). Al invertir la ley de potencias se obtienen los segmentos de la D86. El procedimiento termina en el 95 %: su último segmento es 90–95 %, por lo que se aplica al punto del 95 % de la TBP, y la curva D86 más allá del 95 % se extrapola con la pendiente de ese segmento. La correlación EFV de Riazi-Daubert, que trabaja con los puntos de la D86 hasta el 100 %, toma el punto final extrapolado. Un segmento de la D86 nunca es más ancho que su segmento de la TBP: más allá de ese punto, la ley de potencias invertida diverge (unos pocos componentes ligeros en una extracción lateral sitúan el punto inicial de ebullición de la TBP muy por debajo de su punto del 10 %), por lo que cada segmento de la D86 se limita al segmento de la TBP del que proviene.



<a id="tab:d86-tbp"></a>



| Segmento (% vol) |  $A$  |  $B$  |
|:-----------------|:-------:|:-------:|
| 95–90            | 0.11798 | 1.6606  |
| 90–70            | 3.0419  | 0.75497 |
| 70–50            | 2.5282  | 0.82002 |
| 50–30            | 3.0305  | 0.80076 |
| 30–10            | 4.9004  | 0.71644 |
| 10–0             | 7.4012  | 0.60244 |

Tabla 1: Coeficientes del procedimiento API 3A1.1



##### ASTM D2887 (destilación simulada)

La curva D2887 (porcentaje en masa) se obtiene de la curva TBP aplicando a la inversa el procedimiento API 3A3.1: los puntos del 50 % son iguales, y cada segmento sigue $\Delta T^{TBP}=C\,\left(\Delta T^{SD}\right)^{D}$ con los coeficientes de la Tabla [2](#tab:sd-tbp).



<a id="tab:sd-tbp"></a>



| Segmento (%) |  $C$   | $D$  |
|:-------------|:--------:|:------:|
| 100–95       | 0.02172  | 1.9733 |
| 95–90        | 0.97476  | 0.8723 |
| 90–70        | 0.31531  | 1.2938 |
| 70–50        | 0.19861  | 1.3975 |
| 50–30        | 0.05342  | 1.6988 |
| 30–10        | 0.011903 | 2.0253 |
| 10–5         | 0.15779  | 1.4296 |

Tabla 2: Coeficientes del procedimiento API 3A3.1



##### ASTM D1160

La curva D1160 es una destilación al vacío. Primero, la curva TBP se lleva a 10 mmHg con la relación de presión de vapor de Maxwell-Bonnell (procedimiento API 5A1.19), y luego la curva D1160 a 10 mmHg se obtiene de la relación de Edmister-Okamoto de la figura API 3A2.1: los puntos del 50 % son iguales, los segmentos por encima del 50 % son iguales y los segmentos por debajo del 50 % siguen las curvas digitalizadas de la figura. Una presión distinta de 10 mmHg se alcanza de nuevo mediante Maxwell-Bonnell.

##### Vaporización flash de equilibrio (EFV)

Se ofrecen dos métodos:

- **Flash:** cada punto de la EFV es la temperatura a la que el vapor contiene la parte indicada del volumen de líquido estándar de la corriente, a la presión de la EFV. La temperatura se halla entre los puntos de burbuja y de rocío por el método de Illinois, con un cálculo flash del paquete de propiedades en cada paso.

- **Correlación de Riazi-Daubert:** cada punto de la EFV se obtiene del punto de la D86 con el mismo porcentaje y de la densidad relativa ,


\[
T^{EFV}=a\,\left(T^{D86}\right)^{b}SG^{c}
\]


  con temperaturas en K y los coeficientes de la ecuación 3.16 de Riazi para cada porcentaje.

##### Propiedades del producto

###### Densidad relativa, gravedad API y K de Watson

La densidad relativa es la masa de la corriente dividida por su volumen de líquido estándar a 60°F, relativa al agua. El punto de ebullición medio (MeABP) es la media de los puntos de ebullición medios molar y cúbico, y el factor de caracterización de Watson es $K_{W}=(1.8\,\mathrm{MeABP})^{1/3}/SG$.

###### Densidades y viscosidades cinemáticas

La densidad a 15°C se ancla en la densidad estándar del líquido de los compuestos (su densidad relativa, que es lo que midió el ensayo); el paquete de propiedades solo da cómo cambia la densidad con la temperatura. Para cualquier temperatura $T$,


\[
\rho(T)=SG\,\rho_{w}^{60}\,\frac{\rho_{PP}(T)}{\rho_{PP}(60\,\text{\textdegree F})}
\]


Así, las densidades de los cortes pesados son correctas incluso donde la densidad del líquido de una ecuación de estado cúbica se aleja mucho de la real. Se informan las densidades a 15 y 20°C y las viscosidades cinemáticas a 40 y 100°C (la viscosidad dinámica del paquete de propiedades dividida por esta densidad).

###### Punto de inflamación

Procedimiento API 2B7.1, a partir del punto del 10 % de la D86 (°F): copa cerrada $FP=0.69\,T_{10}^{D86}-118.2$, copa abierta $FP=0.68\,T_{10}^{D86}-109.6$.

###### Índice de cetano

Se dan dos valores: el índice del procedimiento API 2B13.1, a partir de la gravedad API y el MeABP, y el índice de cetano calculado de ASTM D4737 (procedimiento A) , a partir de los puntos del 10, 50 y 90 % de la D86 (°C) y la densidad a 15°C (g/mL):


\[
\begin{eqnarray}
CCI & = & 45.2+0.0892\,T_{10N}+(0.131+0.901B)\,T_{50N}+(0.0523-0.420B)\,T_{90N}\\
 &  & +0.00049\,(T_{10N}^{2}-T_{90N}^{2})+107B+60B^{2}
\end{eqnarray}
\]


con $T_{10N}=T_{10}-215$, $T_{50N}=T_{50}-260$, $T_{90N}=T_{90}-310$, $B=\exp(-3.5\,(\rho_{15}-0.85))-1$.

###### Otras propiedades

El punto de anilina (API 2B9.1), el punto de humo (API 2B10.1), el índice de refracción, los puntos de fluidez, de enturbiamiento y de congelación y la presión de vapor Reid usan las correlaciones de la utilidad Propiedades de flujo en frío del petróleo (*Petroleum Cold Flow Properties*), alimentadas con la curva D86 y la densidad relativa calculadas aquí. El punto de fluidez se deja vacío cuando la viscosidad cinemática a 100°F queda fuera del intervalo en el que se ajustó la correlación (hasta unos 1000 cSt). El contenido de azufre es el azufre ponderado en masa de los compuestos que lo contienen.

##### Uso de los resultados

Cada punto de curva y cada propiedad de una utilidad asociada se convierte en una propiedad de su corriente, con el nombre que tiene en la tabla de la utilidad: por ejemplo, `D86 95%`, `TBP 10%`, `EFV 50%` o `Flash Point (Closed Cup)`. Estas propiedades se pueden leer desde la hoja de cálculo, variar en un estudio de sensibilidad, usar en un bloque de ajuste (*Adjust*) y usar como especificaciones secundarias de la columna de destilación rigurosa (Sección [Especificaciones secundarias](23-operaciones-unitarias.md#sec:column-secondary-specs)). La utilidad se recalcula cada vez que cambia su corriente, y su configuración se guarda con la simulación.

##### Validación

Las conversiones reproducen los ejemplos resueltos del API Technical Data Book: procedimiento 3A1.1 (los puntos del 10/30/50/70/90 % de la D86 de 350, 380, 404, 433 y 469°F dan una TBP de 316.6, 372.6, 411.2, 451.2 y 496.7°F, y a la inversa), 3A2.1 (D1160 a TBP a 10 mmHg) y 3A3.1 (destilación simulada a TBP); la correlación EFV de Riazi-Daubert reproduce el ejemplo 3.2 de Riazi, y las correlaciones de producto reproducen los ejemplos de los procedimientos 2B7.1, 2B9.1, 2B10.1 y 2B13.1. Si una corriente se construye con pseudocomponentes cortados de una curva TBP conocida, devuelve esa curva.

##### Limitaciones

- Las curvas provienen de los compuestos y de sus puntos normales de ebullición: una corriente con pocos compuestos da una curva gruesa.

- Las conversiones D86, D1160 y D2887 son las del API Technical Data Book, con su precisión (unos pocos °F en curvas suaves). Los puntos fuera del intervalo de un método de ensayo, como los puntos pesados de la D86 de un residuo atmosférico, son extrapolaciones.

- Las correlaciones de propiedades del producto se ajustaron con fracciones del petróleo; para corrientes de compuestos reales muy distintas de esa clase, solo son orientativas.

#### Parámetros de Chao-Seader

Los parámetros de Chao-Seader que necesitan los modelos CS/GS son el factor acéntrico modificado, el parámetro de solubilidad y el volumen molar del líquido. Cuando faltan, el factor acéntrico modificado se toma igual al factor acéntrico normal, leído de las bases de datos o calculado con los métodos descritos antes en este documento. El parámetro de solubilidad está dado por



\[
\delta=\left(\frac{\Delta H_{v}-RT}{V_{L}}\right)^{1/2}
\]


donde







$\Delta H_{v}$ Calor molar de vaporización

$V_{L}$ Volumen molar del líquido a 20 °C



