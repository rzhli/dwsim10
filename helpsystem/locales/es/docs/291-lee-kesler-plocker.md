# Lee-Kesler-Plocker

El paquete Lee-Kesler-Plocker es un modelo de estados correspondientes: la mezcla se representa con un fluido simple y un fluido de referencia, cada uno de los cuales obedece a una ecuación de Benedict-Webb-Rubin, y sus propiedades se interpolan con el factor acéntrico de la mezcla. Sus derivadas son las más complejas de todos los paquetes, por lo que cada ingrediente se escribe a continuación.

#### Reglas pseudocríticas de la mezcla

Con las magnitudes de los pares



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


las propiedades críticas de la mezcla son



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


El hidrógeno entra en estas reglas con las constantes efectivas (con corrección cuántica) de Gunn, Chueh y Prausnitz, evaluadas a la temperatura del cálculo con la masa molar $M$ (g/mol):



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


Los $k_{jk}$ del hidrógeno de la tabla van con estas constantes. Si un par con hidrógeno no está en la tabla, toma



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


con $T_{c,k}$ en K y $V_{c,k}$ en m3/kmol, ajustado a los once pares con hidrógeno de la tabla y a las solubilidades del hidrógeno en n-dodecano, benceno, tolueno, ciclohexano y metilciclohexano. Se conservan los valores de la tabla y los valores establecidos por el usuario. Como las constantes del hidrógeno dependen de la temperatura, las derivadas de los coeficientes de fugacidad con respecto a la temperatura se toman por diferencias finitas cuando hay hidrógeno.

Los otros pares que no están en la tabla reciben una estimación cuando un compuesto es un hidrocarburo (solo elementos C y H, o una fracción de petróleo) y el otro es un hidrocarburo más ligero, nitrógeno o monóxido de carbono, siempre que $T_{c2}/T_{c1}\geq1.3$ (el componente 2 es el más pesado):



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


El dióxido de carbono con un hidrocarburo de $T_{c}\geq304.21$ K toma



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


con $V_{c,k}$ en m3/kmol, y el sulfuro de hidrógeno toma el valor del dióxido de carbono menos 0.027. La ecuación [5](#eq:d-lkp-hckij) ajusta los 87 pares de hidrocarburos de la tabla con una desviación rms de 0.011, y la fila del nitrógeno dentro de 0.02; ambas correlaciones se ajustaron a la tabla y a parámetros obtenidos por regresión de unos 800 puntos de solubilidad de metano, etano, nitrógeno, monóxido de carbono, dióxido de carbono y sulfuro de hidrógeno en alcanos pesados, aromáticos y naftenos. Todos los demás pares toman 1. Los valores de la tabla y los valores establecidos por el usuario nunca se reemplazan, y el editor de parámetros muestra las estimaciones.

#### Compresibilidad y coeficiente de fugacidad

Cada fluido (simple $s$ y de referencia $h$ , con su propio conjunto de constantes) da una compresibilidad a partir del volumen reducido $V_{r}=P_{c}V/(RT_{c})$ , y la mezcla interpola con $w_{h}=0.3978$ :



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


con $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ , $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ , $D=d_{1}+d_{2}/T_{r}$ (los dos conjuntos de constantes de los fluidos son la tabla estándar de Lee-Kesler). El coeficiente de fugacidad del componente se construye a partir de las derivadas de las reglas de mezcla con respecto a la composición,



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


donde $\ln\varphi_{m}$ es el coeficiente de fugacidad de la mezcla (de estados correspondientes), $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ es la desviación de entalpía reducida, $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ , y



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


Las derivadas de las reglas de mezcla por pares son



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### Derivada con respecto a la temperatura

Como $T_{r}=T/T_{cm}$ y $P_{r}=P/P_{cm}$ es constante en $T$ , cada fluido necesita las derivadas de Benedict-Webb-Rubin a $P_{r}$ fijo. Si el residuo se escribe como $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ , con $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ , la diferenciación implícita da



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


con $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ , $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ , $D'=-d_{2}/T_{r}^{2}$ . El coeficiente de fugacidad de un solo fluido y su derivada con respecto a la temperatura son



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


donde $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ . Las derivadas de la mezcla interpolan los dos fluidos, $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ , y lo mismo ocurre con $d\ln\varphi_{m}/dT_{r}$ , y la derivada del componente se ensambla como



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


La derivada de la desviación de entalpía reducida es el único ingrediente no analítico y se toma por una diferencia finita central con un paso pequeño. La derivada con respecto a la composición deriva la misma expresión de fugacidad a través de las reglas de mezcla pseudocríticas; como esas reglas entran tanto directamente como a través de las funciones de estados correspondientes, algunos términos de la mezcla también se toman por diferencias finitas, por lo que el paquete usa una derivada híbrida con respecto a la composición.

