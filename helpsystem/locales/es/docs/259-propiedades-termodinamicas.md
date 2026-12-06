# Propiedades termodinámicas

#### Cálculo del equilibrio de fases

En el equilibrio vapor–líquido (VLE), la fugacidad de cada componente es igual en todas las fases coexistentes :



<a id="eq:elv1"></a>

\[
f_{i}^{L}=f_{i}^{V}\tag{1}
\]


La fugacidad de un componente en una mezcla depende de la temperatura, la presión y la composición. Para relacionar $f_{i}^{V}$ con estas variables, se define el coeficiente de fugacidad como



\[
\phi_{i}=\frac{f_{i}^{V}}{y_{i}P},
\]


que se puede calcular a partir de datos PVT, obtenidos comúnmente de una ecuación de estado. Para una mezcla de gases ideales, $\phi_{i}=1$ .

La fugacidad del componente $i$ en la fase líquida se relaciona con la composición de esa fase mediante el coeficiente de actividad $\gamma_{i}$ , que a su vez se relaciona con $x_{i}$ y con la fugacidad en el estado estándar $f_{i}^{0}$ mediante



\[
\gamma_{i}=\frac{f_{i}^{L}}{x_{i}f_{i}^{0}}.
\]


La fugacidad en el estado estándar $f_{i}^{0}$ es la fugacidad del componente puro $i$ a la temperatura del sistema y a una presión y una composición de referencia. En DWSIM, la fugacidad en el estado estándar de cada componente se toma como la del líquido puro a la temperatura y la presión del sistema (convención de Lewis–Randall).

Si se usa una ecuación de estado para calcular los equilibrios, la fugacidad del componente $i$ en la fase líquida se calcula mediante



\[
\phi_{i}=\frac{f_{i}^{L}}{x_{i}P},
\]


con el coeficiente de fugacidad $\phi_{i}$ calculado por la EOS, de la misma manera que para el mismo componente en la fase vapor.

El coeficiente de fugacidad del componente $i$ , ya sea en la fase líquida o en la fase vapor, se obtiene de la misma ecuación de estado mediante las siguientes expresiones


\[
\begin{eqnarray}
RT\ln\phi_{i}^{L} & = & \intop_{V^{L}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{L},
\end{eqnarray}
\]


\[
RT\ln\phi_{i}^{V}=\intop_{V^{V}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{V},
\]


donde el factor de compresibilidad $Z$ está dado por



\[
Z^{L}=\frac{PV^{L}}{RT}
\]


\[
Z^{V}=\frac{PV^{V}}{RT}
\]


##### Modelos de cálculo del coeficiente de fugacidad

###### *Ecuación de estado de Peng-Robinson* {#ecuación-de-estado-de-peng-robinson-.unnumbered}

La ecuación de Peng–Robinson (PR) es una ecuación de estado cúbica que relaciona la temperatura, la presión y el volumen molar de componentes puros y de mezclas. Las ecuaciones de estado cúbicas son los modelos más simples capaces de representar a la vez la fase líquida y la fase vapor. La EOS PR se escribe como


<a id="eq:PR"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)+b(V-b)}\tag{2}
\]








donde

$P$ presión

$R$ constante universal de los gases

$v$ volumen molar

$b$ parámetro de covolumen (relacionado con el tamaño molecular)

$a$ parámetro de atracción (relacionado con las fuerzas intermoleculares)



Para sustancias puras, los parámetros $a$ y $b$ están dados por:



\[
a(T)=[1+(0.37464+1.54226\omega-0.26992\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.07780(RT_{c})/P_{c}
\]








donde

$\omega$ factor acéntrico

$T_{c}$ temperatura crítica

$P_{c}$ presión crítica

$T_{r}$ temperatura reducida, $T/Tc$



Para mezclas, la Ecuación[2](#eq:PR) se aplica con los parámetros promediados de la mezcla $a_{m}$ y $b_{m}$ , calculados con las reglas de mezcla de un fluido de van der Waals:



<a id="eq:mixrule1"></a>

\[
a_{m}=\sum_{i}\sum_{j}x_{i}x_{j}\sqrt{(a_{i}a_{j})}(1-k_{ij})\tag{3}
\]




<a id="eq:mixrule2"></a>

\[
b_{m}=\sum_{i}x_{i}b_{i}\tag{4}
\]








donde

$x_{i,j}$ fracción molar del componente $i$ o $j$ en la fase (líquida o vapor)

$a_{i,j}$ constante $a$ del componente $i$ o $j$

$b_{i,j}$ constante $b$ del componente $i$ o $j$

$k_{ij}$ parámetro de interacción binaria del par $i$ – $j$ (ajustado a datos experimentales de VLE)



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Los parámetros de interacción binaria que usa DWSIM se cargan desde un banco de datos (archivo) y se pueden modificar en la ventana de configuración del Paquete de propiedades (Property Package*).</span> |
> |:---|:--:|

El coeficiente de fugacidad obtenido de la EOS de Peng–Robinson está dado por



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{2\sqrt{2}B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+2,414B}{Z-0,414B}\right),
\]


donde $Z$ es el factor de compresibilidad de la fase (líquida o vapor), que se obtiene resolviendo el polinomio cúbico derivado de la Ecuación [2](#eq:PR),



<a id="eq:PR_Z"></a>

\[
Z^{3}-(1-B)Z^{2}+(A-3B^{2}-2B)Z-(AB-B^{2}-2B)=0,\tag{5}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


###### *Ecuación de estado de Peng-Robinson (1978)* {#ecuación-de-estado-de-peng-robinson-1978-.unnumbered}

La versión de 1978 de la EOS PR introduce una modificación en el término $a$ :

Si $\omega_{i}\leq0.491$ :



\[
c_{i}=0.37464+1.5422\omega_{i}-0.26992\omega_{i}^{2}
\]


En caso contrario:



\[
c_{i}=0.379642+1.48503\omega_{i}-0.164423\omega{}_{i}^{2}+0.016666\omega_{i}^{3}
\]




\[
a_{i}=[1+c_{i}(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]


###### *Ecuación de estado de Soave-Redlich-Kwong* {#ecuación-de-estado-de-soave-redlich-kwong-.unnumbered}

La ecuación de Soave-Redlich-Kwong también es una ecuación de estado cúbica en el volumen,



<a id="eq:SRK"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)},\tag{6}
\]


Los parámetros $a$ y $b$ están dados por:



\[
a(T)=[1+(0.48+1.574\omega-0.176\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.42747(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.08664(RT_{c})/P_{c}
\]


Las ecuaciones [3](#eq:mixrule1) y [4](#eq:mixrule2) se usan para calcular los parámetros de la mezcla. La fugacidad se calcula mediante



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+B}{Z}\right)
\]


El factor de compresibilidad de la fase $Z$ se obtiene de la ecuación [6](#eq:SRK),



<a id="eq:SRK_Z"></a>

\[
Z^{3}-Z^{2}+(A-B-B^{2})Z-AB=0,\tag{7}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


Las ecuaciones [5](#eq:PR_Z) y [7](#eq:SRK_Z), a baja temperatura y baja presión, pueden dar tres raíces para $Z$ . En este caso, si se calculan propiedades del líquido, se usa la raíz más pequeña. Si la fase es vapor, se usa la raíz más grande. La raíz restante no tiene significado físico; a altas temperaturas y presiones (condiciones por encima del punto pseudocrítico), las ecuaciones [5](#eq:PR_Z) y [7](#eq:SRK_Z) dan una sola raíz real.

###### *Peng-Robinson con traslación de volumen* {#peng-robinson-con-traslación-de-volumen-.unnumbered}

La traslación de volumen corrige la conocida deficiencia de las ecuaciones de estado cúbicas de dos parámetros: la predicción inexacta de los volúmenes molares del líquido. Al volumen molar calculado por la EOS se le resta una constante específica de cada componente:



\[
v=v^{EOS}-c,
\]


donde $v=$ volumen molar corregido, $v^{EOS}=$ volumen calculado por la EOS, y $c=$ constante específica del componente. Este desplazamiento de volumen equivale a introducir un tercer parámetro en la EOS, pero tiene la importante propiedad de que las condiciones de equilibrio de fases (igualdad de fugacidades) permanecen inalteradas.

También se demuestra que el VLE multicomponente no se altera al introducir el término de desplazamiento de volumen *c* como un promedio ponderado por las fracciones molares,



\[
v_{L}=v_{L}^{EOS}-\sum x_{i}c_{i}
\]


La traslación de volumen se puede aplicar a cualquier ecuación de estado cúbica de dos parámetros, y reduce sustancialmente los errores de predicción de la densidad del líquido que son inherentes a todos estos modelos .

###### *Peng-Robinson-Stryjek-Vera* {#peng-robinson-stryjek-vera-.unnumbered}







PRSV1



Una modificación del término de atracción de la ecuación de estado de Peng-Robinson publicada por Stryjek y Vera en 1986 (PRSV) mejoró significativamente la exactitud del modelo, porque introdujo un parámetro ajustable de componente puro y modificó el ajuste polinómico del factor acéntrico.

La modificación es:



\[
\kappa=\kappa_{0}+\kappa_{1}\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


donde $\kappa_{1}$ es un parámetro ajustable de componente puro. Stryjek y Vera publicaron parámetros de componente puro para muchos compuestos de interés industrial en su artículo original.







PRSV2



Una modificación posterior publicada en 1986 (PRSV2) mejoró aún más la exactitud del modelo, porque introdujo dos parámetros adicionales de componente puro en la modificación anterior del término de atracción.

La modificación es:



\[
\kappa=\kappa_{0}+\left[\kappa_{1}+\kappa_{2}\left(\kappa_{3}-T_{r}\right)\left(1-T_{r}^{0}.5\right)\right]\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


donde $\kappa_{1}$ , $\kappa_{2}$ y $\kappa_{3}$ son parámetros ajustables de componente puro.

PRSV2 es especialmente ventajoso para los cálculos de VLE. Aunque PRSV1 ofrece una ventaja sobre el modelo de Peng-Robinson para describir el comportamiento termodinámico, en general todavía no es lo bastante exacto para los cálculos de equilibrio de fases. El comportamiento altamente no lineal de los métodos de cálculo del equilibrio de fases tiende a amplificar errores que de otro modo serían aceptablemente pequeños. Por lo tanto, se recomienda usar PRSV2 para los cálculos de equilibrio cuando se aplican estos modelos a un diseño. Sin embargo, una vez determinado el estado de equilibrio, los valores termodinámicos específicos de cada fase en el equilibrio se pueden determinar con uno de varios modelos más simples con un grado razonable de exactitud.

##### Modelos de Chao-Seader y Grayson-Streed

Chao-Seader () y Grayson-Streed () son modelos semiempíricos más antiguos. La correlación de Grayson-Streed es una extensión del método de Chao-Seader con una aplicabilidad especial al hidrógeno. En DWSIM, en los cálculos se usan solo los valores de equilibrio que producen estas correlaciones. El método de Lee-Kesler se usa para determinar la entalpía y la entropía de las fases líquida y vapor.

###### *Chao Seader* {#chao-seader-.unnumbered}

Este método es aplicable a sistemas de hidrocarburos pesados a presiones inferiores a 10 342 kPa (1 500 psia) y a temperaturas entre -18 °C y 260 °C.

###### *Grayson Streed* {#grayson-streed-.unnumbered}

Se recomienda para simular sistemas de hidrocarburos pesados con un alto contenido de hidrógeno.

##### Modelos de cálculo del coeficiente de actividad de la fase líquida

El coeficiente de actividad $\gamma_{i}$ cuantifica la desviación del componente $i$ en la fase líquida con respecto al comportamiento de solución ideal (ley de Raoult). En una solución ideal, la entalpía de mezcla es cero y todas las interacciones intermoleculares son idénticas; el coeficiente de actividad es igual a la unidad para todos los componentes. Las mezclas no ideales requieren $\gamma_{i}\neq1$ para corregir la concentración efectiva. El coeficiente de actividad se define formalmente como



\[
\gamma_{i}=[\frac{\partial(nG^{E}/RT)}{\partial n{}_{i}}]_{P,T,n_{j\neq i}}
\]


donde $G^{E}$ representa la energía de Gibbs en exceso de la solución líquida, que mide cuánto se aleja la solución del comportamiento ideal. Para una solución ideal, $\gamma_{i}$ = 1. Las expresiones de $G^{E}/RT$ proporcionan los valores de los coeficientes de actividad.

###### *Modelos UNIQUAC y UNIFAC* {#modelos-uniquac-y-unifac-.unnumbered}

El modelo UNIQUAC (Universal Quasi-Chemical) expresa la energía de Gibbs en exceso adimensional $g\equiv G^{E}/RT$ como la suma de dos contribuciones: un término combinatorio $g^{C}$ que tiene en cuenta las diferencias de tamaño y forma de las moléculas, y un término residual $g^{R}$ que tiene en cuenta las interacciones energéticas entre las moléculas:



\[
g\equiv g^{C}+g^{R}
\]


La función $g^{C}$ contiene solo parámetros de las especies puras, mientras que la función $g^{R}$ incorpora dos parámetros binarios por cada par de moléculas. Para un sistema multicomponente,


\[
g^{C}=\sum_{i}x_{i}\ln\phi_{i}/x_{i}+5\sum_{i}q_{i}x_{i}\ln\theta_{i}/\phi_{i}
\]


y



\[
g^{R}=-\sum_{i}q_{i}x_{i}\ln(\sum_{j}\theta_{j}\tau_{j}i)
\]


donde



\[
\phi_{i}\equiv(x_{i}r_{i})/(\sum_{j}x_{j}r_{j})
\]


y



\[
\theta_{i}\equiv(x_{i}q_{i})/(\sum_{j}x_{j}q_{j})
\]


El subíndice $i$ indica la especie, y $j$ es un índice que representa todas las especies, incluida $i$ . Todas las sumas se extienden a todas las especies. Observe que $\tau_{ij}\neq\tau_{ji}$ . Cuando $i=j$ , $\tau_{ii}=\tau_{jj}=1$ . En estas ecuaciones, $r_{i}$ (un volumen molecular relativo) y $q_{i}$ (un área superficial molecular relativa) son parámetros de las especies puras. La influencia de la temperatura en $g$ entra a través de los parámetros $\tau_{ij}$ , que dependen de la temperatura:



\[
\tau_{ij}=\exp(u_{ij}-u_{jj})/RT
\]


De esta manera, los parámetros de UNIQUAC son los valores de $(u_{ij}-u_{jj})$ .

Se obtiene una expresión para $\gamma_{i}$ al aplicar la siguiente relación:



<a id="eq:gamaiuniquac"></a>

\[
\ln\gamma_{i}=\left[\partial(nG^{E}/RT)/\partial n_{i}\right]{}_{(P,T,n_{j\neq i})}\tag{8}
\]


El resultado se representa con las siguientes ecuaciones:



\[
\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}
\]




<a id="eq:gic"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})\tag{9}
\]




<a id="eq:ric"></a>

\[
\ln\gamma_{i}^{R}=q_{i}(1-\ln s_{i}-\sum_{j}\theta_{j}\tau_{ij}/s_{j})\tag{10}
\]


donde



<a id="eq:ji"></a><a id="eq:li"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}/(\sum_{j}r_{j}x_{j})\tag{11}\\
L=q_{i}/(\sum_{j}q_{j}x_{j})\tag{12}
\end{eqnarray}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]


De nuevo, el subíndice $i$ identifica las especies, y $j$ y $l$ son índices que representan todas las especies, incluida $i$ . Todas las sumas se extienden a todas las especies, y $\tau_{ij}=1$ para $i=j$ . Los valores de los parámetros $(u_{ij}-u_{jj})$ se obtienen por regresión de datos binarios de VLE/LLE.

El método UNIFAC para la estimación de coeficientes de actividad se basa en la idea de que una mezcla líquida se puede considerar una solución de las unidades estructurales que forman sus moléculas. Estas unidades estructurales se llaman subgrupos. La mayor ventaja de este método es que un número relativamente pequeño de subgrupos se puede combinar para formar un número muy grande de moléculas.

Los coeficientes de actividad no dependen solo de las propiedades de los subgrupos, sino también de las interacciones entre estos grupos. Los subgrupos similares se relacionan con un grupo principal, como “CH2”, “OH”, “ACH”, etc.; la identificación de los grupos principales es solo descriptiva. Todos los subgrupos que pertenecen al mismo grupo principal se consideran idénticos con respecto a la interacción entre grupos. En consecuencia, los parámetros que caracterizan las interacciones entre los grupos se identifican por pares de grupos principales.

El método UNIFAC se basa en la ecuación UNIQUAC, en la que los coeficientes de actividad están dados por la ecuación [8](#eq:gamaiuniquac). Cuando se aplican a una solución de grupos, las ecuaciones [9](#eq:gic) y [10](#eq:ric) se escriben en la forma:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




\[
\ln\gamma_{i}^{R}=q_{i}(1-\sum_{k}(\theta_{k}\beta_{ik}/s_{k})-e_{ki}ln\beta_{ik}/s_{k})
\]


Los parámetros $J_{i}$ y $L_{i}$ siguen dados por las ecs. [11](#eq:ji) y [12](#eq:li). Además, se aplican las siguientes definiciones:


\[
r_{i}=\sum_{k}\nu_{k}^{(i)}R_{k}
\]




\[
q_{i}=\sum_{k}\nu_{k}^{(i)}Q_{k}
\]




\[
e_{ki}=(\nu_{k}^{(i)}Q_{k})/q_{i}
\]




\[
\beta_{ik}=\sum_{m}e_{mk}\tau_{mk}
\]




\[
\theta_{k}=(\sum_{i}x_{i}q_{i}e_{ki})/(\sum_{i}x_{j}q_{j})
\]




\[
s_{k}=\sum_{m}\theta_{m}\tau_{mk}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]




\[
\tau_{mk}=\exp(-a_{mk})/T
\]


El subíndice $i$ identifica las especies, y $j$ es un índice que recorre todas las especies. El subíndice $k$ identifica los subgrupos, y $m$ es un índice que recorre todos los subgrupos. El parámetro $\nu_{k}^{(i)}$ es el número de subgrupos $k$ en una molécula de la especie $i$ . Los valores de los parámetros de los subgrupos $R_{k}$ y $Q_{k}$ y los parámetros de interacción $-a_{mk}$ se obtienen de la literatura.

###### ***Modelo UNIFAC modificado (Dortmund)*** {#modelo-unifac-modificado-dortmund-.unnumbered}

El modelo UNIFAC, a pesar de usarse ampliamente en diversas aplicaciones, tiene algunas limitaciones que son, de algún modo, inherentes al modelo. Algunas de estas limitaciones son:

1.  UNIFAC no puede distinguir entre algunos tipos de isómeros.

2.  El enfoque $\gamma-\phi$ limita el uso de UNIFAC a aplicaciones por debajo del intervalo de presión de 10-15 atm.

3.  La temperatura está limitada al intervalo de aproximadamente 275-425 K.

4.  No se incluyen los gases no condensables ni los componentes supercríticos.

5.  No se tienen en cuenta los efectos de proximidad.

6.  Los parámetros del equilibrio líquido-líquido son distintos de los del equilibrio vapor-líquido.

7.  No se incluyen los polímeros.

8.  No se incluyen los electrolitos.

Algunas de estas limitaciones se pueden superar. La insensibilidad a algunos tipos de isómeros se puede eliminar con una elección cuidadosa de los grupos que se usan para representar las moléculas. El hecho de que los parámetros del equilibrio líquido-líquido sean distintos de los del equilibrio vapor-líquido no parece tener una solución teórica en este momento. Una solución es usar datos de ambos equilibrios para determinar los parámetros, como en un modelo UNIFAC modificado. Las limitaciones de presión y de temperatura se pueden superar si el modelo UNIFAC se usa con ecuaciones de estado, que llevan consigo las dependencias de la presión y de la temperatura.

Estas limitaciones del modelo UNIFAC original han llevado a varios autores a proponer cambios tanto en la parte combinatoria como en la parte residual. Para modificar la parte combinatoria, la base es la sugerencia de Kikic et al. (1980) de que la corrección de Staverman-Guggenheim al término original de Flory-Huggins es muy pequeña y, en la mayoría de los casos, se puede despreciar. Como resultado, esta corrección se eliminó empíricamente del modelo UNIFAC. Entre estas modificaciones, la propuesta por Gmehling y colaboradores \[Weidlich y Gmehling, 1986; Weidlich y Gmehling, 1987; Gmehling et al., 1993\], conocida como el modelo UNIFAC-Dortmund, es una de las más prometedoras. En este modelo, la parte combinatoria del UNIFAC original se reemplaza por:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




<a id="eq:ji2"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}^{3/4}/(\sum_{j}r_{j}^{3/4}x_{j})\tag{13}
\end{eqnarray}
\]


donde las demás magnitudes se definen de la misma manera que en el UNIFAC original. Así, la corrección de Staverman-Guggenheim se elimina empíricamente del modelo. Es importante observar que, en el modelo UNIFAC-Dortmund, las magnitudes $R_{k}$ y $Q_{k}$ ya no se calculan a partir del volumen y del área superficial de Van der Waals, como propuso Bondi (1968), sino que son parámetros ajustables adicionales del modelo.

La parte residual sigue dada por la solución de grupos, igual que en el UNIFAC original, pero ahora los parámetros de interacción de grupos se consideran dependientes de la temperatura, según:



\[
\tau_{mk}=\exp(-a_{mk}^{(0)}+a_{mk}^{(1)}T+a_{mk}^{(2)}T^{2})/T
\]


Estos parámetros se deben estimar a partir de datos experimentales de equilibrio de fases. Gmehling et al. (1993) presentaron una matriz de parámetros para 45 grupos principales, ajustada con datos de equilibrio vapor-líquido, entalpías de exceso, coeficientes de actividad a dilución infinita y equilibrio líquido-líquido. entalpía y entropía del líquido y del vapor.

###### *Modelo UNIFAC modificado (NIST)* {#modelo-unifac-modificado-nist-.unnumbered}

Este modelo es similar al UNIFAC modificado (Dortmund), con nuevos parámetros de UNIFAC modificado publicados para 89 grupos principales y 984 interacciones grupo–grupo, obtenidos con datos de equilibrio de fases evaluados críticamente, que incluyen datos de equilibrio vapor–líquido (VLE), equilibrio líquido–líquido (LLE), equilibrio sólido–líquido (SLE), entalpía de exceso (HE), coeficiente de actividad a dilución infinita (AINF) y capacidad calorífica de exceso (CPE). Se aplicó un nuevo marco algorítmico de evaluación de la calidad de los datos de equilibrio de fases para calificar la consistencia de los datos y descartar los datos posiblemente erróneos. Se observa una mejora sustancial con respecto a las versiones anteriores de UNIFAC, debido a la inclusión de datos experimentales de publicaciones recientes y a una ponderación adecuada basada en un procedimiento de evaluación de la calidad. Se identificaron los sistemas que requieren una verificación adicional de los datos de equilibrio de fases, en los que hay un número insuficiente de puntos experimentales o en los que los datos existentes son contradictorios.

###### *Modelo NRTL* {#modelo-nrtl-.unnumbered}

Wilson (1964) presentó un modelo que relaciona $g^{E}$ con la fracción molar, basado principalmente en consideraciones moleculares y con el concepto de composición local. Básicamente, el concepto de composición local establece que la composición del sistema en las proximidades de una molécula dada no es igual a la composición global del sistema, debido a las fuerzas intermoleculares.

La ecuación de Wilson da una buena representación de la energía libre de Gibbs en exceso para una variedad de mezclas, y es especialmente útil en soluciones de compuestos polares o con tendencia a la asociación en solventes apolares, donde la ecuación de Van Laar o la de Margules no son suficientes. La ecuación de Wilson tiene la ventaja de que se extiende fácilmente a soluciones multicomponentes, pero tiene dos desventajas: la primera, la menos importante, es que las ecuaciones no son aplicables a sistemas en los que los logaritmos de los coeficientes de actividad, cuando se grafican en función de *x*, muestran un máximo o un mínimo. Sin embargo, estos sistemas no son comunes. La segunda, un poco más seria, es que el modelo de Wilson no puede predecir la miscibilidad limitada, es decir, no sirve para los cálculos de LLE.

Renon y Prausnitz desarrollaron la ecuación *NRTL* *(Non-Random, Two-Liquid)* basada en el concepto de composición local pero, a diferencia del modelo de Wilson, el modelo NRTL es aplicable a sistemas de miscibilidad parcial. La ecuación del modelo es:



\[
\ln\gamma_{i}=\frac{\underset{j=1}{\overset{n}{\sum}}\tau_{ji}x_{j}G_{ji}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{ki}}+\underset{j=1}{\overset{n}{\sum}}\frac{x_{j}G_{ij}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\left(\tau_{ij}-\frac{\underset{m=1}{\overset{n}{\sum}}\tau_{mj}x_{m}G_{mj}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\right),
\]




\[
G_{ij}=exp(-\tau_{ij}\alpha_{ij}),
\]




\[
\tau_{ij}=a_{ij}/RT,
\]


\
donde







$\gamma_{i}$ Coeficiente de actividad del componente *i*

$x_{i}$ Fracción molar del componente *i*

$a_{ij}$ Parámetro de interacción entre *i-j* $(a_{ij}\neq a_{ji})$ (cal/mol)

$T$ Temperatura (K)

$\alpha_{ij}$ parámetro de no aleatoriedad del par *i-j* $(\alpha_{ij}=\alpha_{ji})$



El significado de $G_{ij}$ es similar al de $\Lambda_{ij}$ en la ecuación de Wilson, es decir, son parámetros energéticos característicos de la interacción *ij*. El parámetro se relaciona con la no aleatoriedad de la mezcla, es decir, con que los componentes de la mezcla no están distribuidos al azar, sino que siguen un patrón dictado por la composición local. Cuando es cero, la mezcla es completamente aleatoria y la ecuación se reduce a la ecuación de Margules de dos sufijos.

Para sistemas ideales o moderadamente ideales, el modelo NRTL no ofrece mucha ventaja sobre Van Laar y Margules de tres sufijos, pero para sistemas fuertemente no ideales esta ecuación puede dar una buena representación de los datos experimentales, aunque se necesitan datos de buena calidad para estimar los tres parámetros requeridos.

#### Entalpía, entropía y capacidades caloríficas

###### *Peng-Robinson, Soave-Redlich-Kwong* {#peng-robinson-soave-redlich-kwong-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Los valores de $H^{id}$ se calculan a partir de la capacidad calorífica de gas ideal. Para las mezclas, se usa un promedio molar.*</span> <span class="sans-serif">*El valor calculado por la EOS corresponde a la fase, independientemente del número de componentes presentes en la mezcla.*</span> |
> |:---|:--:|

Para las ecuaciones de estado cúbicas, la entalpía, la entropía y las capacidades caloríficas se calculan con *funciones de desviación*, que cuantifican la diferencia entre la propiedad del fluido real y la de la mezcla de gas ideal correspondiente a la misma temperatura y composición. Las funciones de desviación se definen como ,



\[
\frac{H-H^{id}}{RT}=X;\:\frac{S-S^{id}}{R}=Y
\]


los valores de $X$ y $Y$ se calculan con las EOS PR y SRK, según la tabla [1](#tab:Entalpia/Entropia-por-equações):\



<a id="tab:Entalpia/Entropia-por-equações"></a>



|  |  |  |
|:--:|:--:|:--:|
|  | <span class="roman">$\frac{H-H^{id}}{RT}$</span> | $\frac{S-S^{id}}{R}$ |
| PR | $Z-1-\frac{1}{2^{1,5}bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{2^{1,5}bRT}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | <span class="roman">$\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$</span> | $\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$ |
| SRK | $Z-1-\frac{1}{bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{B}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | $\times\ln\left[1+\frac{b}{V}\right]$ | $\times\ln\left[1+\frac{B}{Z}\right]$ |

Tabla 1: Cálculo de la entalpía y la entropía con una EOS



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*En DWSIM, $P_{o}$ = 1 atm.*</span> |
> |:---|:--:|

Las capacidades caloríficas se obtienen directamente de la EOS, mediante las siguientes relaciones termodinámicas:



\[
C_{p}-C_{p}^{id}=T\intop_{\infty}^{V}\left(\frac{\partial^{2}P}{\partial T^{2}}\right)dV-\frac{T(\partial P/\partial T)_{V}^{2}}{(\partial P/\partial V)_{T}}-R
\]




\[
C_{p}-C_{v}=-T\frac{\left(\frac{\partial P}{\partial T}\right)_{V}^{2}}{\left(\frac{\partial P}{\partial V}\right)_{T}}
\]


###### *Lee-Kesler* {#lee-kesler-.unnumbered}

Las entalpías, las entropías y las capacidades caloríficas se calculan con el modelo de Lee-Kesler mediante las siguientes ecuaciones:



<a id="eq:LKH"></a>

\[
\frac{H-H^{id}}{RT_{c}}=T_{r}\left(Z-1-\frac{b_{2}+2b_{3}/T_{r}+3b_{4}/T_{r}^{2}}{T_{r}V_{r}}-\frac{c_{2}-3c_{3}/T_{r}^{2}}{2T_{r}V_{r}^{2}}+\frac{d_{2}}{5T_{r}V_{r}^{2}}+3E\right)\tag{14}
\]




\[
\frac{S-S^{id}}{R}+\ln\left(\frac{P}{P_{0}}\right)=\ln Z-\frac{b_{2}+b_{3}/T_{r}^{2}+2b_{4}/T_{r}^{3}}{V_{r}}-\frac{c_{1}-2c_{3}/T_{r}^{3}}{2V_{r}^{2}}+\frac{d_{1}}{5V_{r}^{5}}+2E
\]




\[
\frac{C_{v}-C_{v}^{id}}{R}=\frac{2\left(b_{3}+3b_{4}/T_{r}\right)}{T_{r}^{2}V_{r}}-\frac{3c_{3}}{T_{r}^{3}V_{r}^{2}}-6E
\]




\[
\frac{C_{p}-C_{p}^{id}}{R}=\frac{C_{v}-C_{v}^{id}}{R}-1-T_{r}\frac{\left(\frac{\partial P_{r}}{\partial T_{r}^{}}\right)_{V_{r}}^{2}}{\left(\frac{\partial P_{r}}{\partial V_{r}}\right)_{T_{r}}}
\]




\[
E=\frac{c_{4}}{2T_{r}^{3}\gamma}\left[\beta+1-\left(\beta+1+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)\right]
\]


> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Se requiere un método iterativo para calcular $V_{r}$ . El usuario siempre debe revisar los valores que genera DWSIM para detectar cualquier problema en los factores de compresibilidad que genera el modelo de Lee-Kesler.*</span> |
> |:---|:--:|



\[
Z=\frac{P_{r}V_{r}}{T_{r}}=1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)
\]




\[
B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}
\]




\[
C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}
\]




\[
D=d_{1}+d_{2}/T_{r}
\]


Cada propiedad se debe calcular con base en dos fluidos además del principal, uno simple y otro de referencia. Por ejemplo, para el factor de compresibilidad,



\[
Z=Z^{(0)}+\frac{\omega}{\omega^{(r)}}\left(Z^{(r)}-Z^{(0)}\right),
\]


donde el superíndice $(0)$ se refiere al fluido simple, mientras que el superíndice $(r)$ se refiere al fluido de referencia. De esta manera, el cálculo de propiedades con el modelo de Lee-Kesler debe seguir la secuencia siguiente (ejemplo del cálculo de la entalpía):

1.  Se calculan $V_{r}$ y $Z^{(0)}$ para el fluido simple a las $T_{r}$ y $P_{r}$ del fluido. Con la ecuación [14](#eq:LKH) y con las constantes del fluido simple, que se muestran en la tabla [2](#tab:Constantes-para-o), se calcula $(H-H^{0})/RT_{c}$ . Este término es $\left[(H-H^{0})/RT_{c}\right]^{(0)}$ . En este cálculo, $Z$ en la ecuación [14](#eq:LKH) es $Z^{(0)}$ .

2.  Se repite el paso 1 con los mismos $T_{r}$ y $P_{r}$ , pero con las constantes del fluido de referencia que se muestran en la tabla [2](#tab:Constantes-para-o). Con estos valores, la ecuación [14](#eq:LKH) permite calcular $\left[(H-H^{0})/RT_{c}\right]^{(r)}$ . En este paso, $Z$ en la ecuación [14](#eq:LKH) es $Z^{(r)}$ .

3.  Por último, se determina la entalpía residual del fluido de interés mediante



\[
\begin{eqnarray}
\left[(H-H^{0})/RT_{c}\right] & = & \left[(H-H^{0})/RT_{c}\right]^{(0)}+ \\
 &  & \frac{\omega}{\omega^{(r)}}\left(\left[(H-H^{0})/RT_{c}\right]^{(r)}-\left[(H-H^{0})/RT_{c}\right]^{(0)}\right),
\end{eqnarray}
\]


donde $\omega^{(r)}=0,3978$ .\



<a id="tab:Constantes-para-o"></a>



|                       |               |                      |
|:---------------------:|:-------------:|:--------------------:|
|       Constante       | Fluido simple | Fluido de referencia |
|       $b_{1}$       |   0.1181193   |      0.2026579       |
|       $b_{2}$       |   0.265728    |       0.331511       |
|       $b_{3}$       |   0.154790    |       0.027655       |
|       $b_{4}$       |   0.030323    |       0.203488       |
|       $c_{1}$       |   0.0236744   |      0.0313385       |
|       $c_{2}$       |   0.0186984   |      0.0503618       |
|       $c_{3}$       |      0.0      |       0.016901       |
|       $c_{4}$       |   0.042724    |       0.041577       |
| $d_{1}\times10^{4}$ |    0155488    |       0.48736        |
| $d_{2}\times10^{4}$ |   0.623689    |      0.0740336       |
|       $\beta$       |    0.65392    |        1.226         |
|      $\gamma$       |   0.060167    |       0.03754        |

Tabla 2: Constantes del modelo de Lee-Kesler



#### Velocidad del sonido

La velocidad del sonido en una fase dada se calcula con las siguientes ecuaciones:



\[
c=\sqrt{\frac{K}{\rho}},
\]








donde:

$c$ Velocidad del sonido (m/s)

$K$ Módulo de compresibilidad volumétrica (Pa)

$\rho$ Densidad de la fase (kg/m³)



#### Coeficiente de Joule-Thomson

En termodinámica, el efecto Joule–Thomson (también conocido como efecto Joule–Kelvin, efecto Kelvin–Joule o expansión de Joule–Thomson) describe el cambio de temperatura de un gas o un líquido real cuando se lo fuerza a pasar por una válvula o un tapón poroso mientras se mantiene aislado, de modo que no intercambia calor con el entorno. Este procedimiento se llama proceso de estrangulamiento o proceso de Joule–Thomson. A temperatura ambiente, todos los gases excepto el hidrógeno, el helio y el neón se enfrían al expandirse en el proceso de Joule–Thomson. La tasa de cambio de la temperatura con respecto a la presión en un proceso de Joule–Thomson es el coeficiente de Joule–Thomson.

El coeficiente de Joule-Thomson de una fase dada se calcula según la siguiente definición:



\[
\mu=\left(\frac{\partial T}{\partial P}\right)_{H},
\]


El coeficiente JT se calcula de forma rigurosa con las ecuaciones de estado PR y SRK, mientras que para todos los demás modelos se usa la correlación de Goldzberg,



\[
\mu=\frac{0.0048823T_{pc}\left(18/T_{pr}^{2}-1\right)}{P_{pc}C_{p}\gamma},
\]


para gases, y



\[
\mu=-\frac{1}{\rho C_{p}},
\]


para líquidos.

