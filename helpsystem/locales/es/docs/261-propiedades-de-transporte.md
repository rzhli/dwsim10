# Propiedades de transporte

#### Densidad

###### *Fase líquida* {#fase-líquida-.unnumbered}

En los paquetes de propiedades que no se basan en una EOS, el volumen molar de la fase líquida se calcula con la ecuación de Rackett modificada cuando no hay datos experimentales disponibles ,



<a id="eq:liqdens"></a>

\[
V_{s}=\frac{RT_{C}}{P_{C}}Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},\tag{1}
\]








donde:

$V_{s}$ Volumen molar saturado (m³/mol)

$T_{c}$ Temperatura crítica (K)

$P_{c}$ Presión crítica (Pa)

$T_{r}$ Temperatura reducida

$Z_{RA}$ Constante de Rackett del componente (o de la mezcla)

$R$ Constante de los gases ideales (8,314 J/\[mol.K\])



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Si $T\geqslant T_{cm},$ , el método de Rackett no da un valor para $V_{s}$ y, en este caso, DWSIM usa el factor de compresibilidad generado por la EOS para calcular la densidad de la fase líquida.*</span> |
> |:---|:--:|

Para mezclas, la ecuación [1](#eq:liqdens) se convierte en



\[
V_{s}=R\left(\sum\frac{x_{i}T_{c_{i}}}{P_{c_{i}}}\right)Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},
\]








con $\:$ $T_{r}=T/T_{cm}$ , y





\[
T_{c_{m}}=\sum\sum\phi_{i}\phi_{j}T_{c_{ij}},
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]




\[
T_{c_{ij}}=\left[\frac{8\left(V_{c_{i}}V_{c_{j}}\right)^{1/2}}{\left(V_{c_{i}}^{1/3}+V_{c_{j}}^{1/3}\right)^{3}}\right]\left(T_{c_{i}}T_{c_{j}}\right)^{1/2},
\]








donde:

$x_{i}$ Fracción molar

$V_{c_{i}}$ Volumen crítico (m³/mol)



Si $Z_{RA}$ no está disponible, se calcula a partir del factor acéntrico del componente,



\[
Z_{RA}=0.2956-0.08775\omega,
\]


Si el componente (o la mezcla) no está saturado, se aplica una corrección para tener en cuenta el efecto de la presión en el volumen,



\[
V=V_{s}\left[1-\left(0.0861488+0.0344483\omega\right)\ln\frac{\beta+P}{\beta+P_{vp}}\right],
\]








con





\[
\begin{eqnarray}
\frac{\beta}{P} & = & -1-9.070217\left(1-T_{r}\right)^{1/3}+62.45326\left(1-T_{r}\right)^{2/3}-135.1102\left(1-T_{r}\right)+ \\
 &  & +\exp\left(4.79594+0.250047\omega+1.14188\omega^{2}\right)\left(1-T_{r}\right)^{4/3},
\end{eqnarray}
\]








donde:

$V$ Volumen del líquido comprimido (m³/mol)

$P$ Presión (Pa)

$P_{vp}$ Presión de vapor / presión de punto de burbuja (Pa)



Por último, la densidad se calcula a partir del volumen molar mediante la siguiente relación:



\[
\rho=\frac{MM}{1000V},
\]








donde:

$\rho$ Densidad (kg/m³)

$V$ Volumen específico del fluido (m³/mol)

$MM$ Peso molecular de la fase líquida (kg/kmol)



###### *Fase vapor* {#fase-vapor-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Para el paquete de propiedades* Ideal Gas*, se considera que el factor de compresibilidad es igual a 1.*</span> |
> |:---|:--:|

La densidad de la fase vapor se calcula a partir del factor de compresibilidad generado por el modelo de EOS, según la siguiente ecuación:



\[
\rho=\frac{MM\,P}{1000ZRT},
\]








donde:

$\rho$ Densidad (kg/m³)

$MM$ Peso molecular de la fase vapor (kg/kmol)

$P$ Presión (Pa)

$Z$ Factor de compresibilidad de la fase vapor

$R$ Constante de los gases ideales (8,314 J/\[mol.K\])

$T$ Temperatura (K)



Para gases ideales, se usa la misma ecuación, con Z = 1.

###### *Mezcla* {#mezcla-.unnumbered}

Si hay dos fases a la temperatura y la presión del sistema, la densidad de la mezcla se calcula con la siguiente expresión:



\[
\rho_{m}=f_{l}\rho_{l}+f_{v}\rho_{v},
\]








donde:

$\rho_{m,l,v}$ Densidad de la mezcla / de la fase líquida / de la fase vapor (kg/m³)

$f_{l,v}$ Fracción volumétrica de la fase líquida / vapor



#### Viscosidad

###### *Fase líquida* {#fase-líquida-1-.unnumbered}

Cuando no hay datos experimentales de la mezcla disponibles, la viscosidad de la mezcla en fase líquida se estima con una regla de mezcla logarítmica:



\[
\eta_{L}=\exp\left(\sum_{i}x_{i}\ln\eta_{i}\right),
\]


donde $\eta_{i}$ es la viscosidad del líquido del componente puro a la temperatura del sistema, evaluada con la correlación



\[
\eta=\exp\left(A+B/T+C\ln T+DT^{E}\right),
\]


donde *A, B, C, D* y *E* son coeficientes experimentales (o generados por DWSIM en el caso de pseudocomponentes o compuestos hipotéticos).

###### *Fase vapor* {#fase-vapor-1-.unnumbered}

La viscosidad de la fase vapor se calcula en dos pasos. Primero, cuando no hay datos experimentales disponibles, la dependencia con la temperatura está dada por la ecuación de *Lucas* ,



\[
\eta\xi=\left[0,.807T_{r}^{0,618}-0.357\exp(-0.449T_{r})+0.34\exp(-4.058T_{r})+0.018\right]
\]




\[
\xi=0,176\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6},
\]








donde

$\eta$ Viscosidad ( $\mu P$ )

$T_{c},P_{c}$ Propiedades críticas del componente (o de la mezcla)

$T_{r}$ Temperatura reducida, $T/T_{c}$

$MM$ Peso molecular (kg/kmol)



En el segundo paso, la viscosidad experimental o calculada con el método de Lucas se corrige para tener en cuenta el efecto de la presión, con el método de *Jossi-Stiel-Thodos* ,



\[
\begin{eqnarray}
\left[\left(\eta-\eta_{0}\right)\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6}+1\right]^{1/4} & = & 1.023+0.23364\rho_{r}+ \\
 & + & 0.58533\rho_{r}^{2}-0.40758\rho_{r}^{3}+0.093324\rho_{r}^{4},
\end{eqnarray}
\]








donde

$\eta,\eta_{0}$ Viscosidad corregida / viscosidad calculada con el método de Lucas ( $\mu P$ )

$T_{c},P_{c}$ Propiedades críticas del componente

$\rho_{r}$ Densidad reducida, $\rho/\rho_{c}=V/V_{c}$

$MM$ Peso molecular (kg/kmol)



Si la fase vapor contiene más de un componente, la viscosidad se calcula con el mismo procedimiento, pero con las propiedades requeridas calculadas mediante un promedio molar.

#### Tensión superficial

Cuando no hay datos experimentales disponibles, la tensión superficial de la fase líquida se calcula como un promedio molar de las tensiones de cada componente, que se calculan con la ecuación de *Brock*-*Bird* ,



\[
\frac{\sigma}{P_{c}^{2/3}T_{c}^{1/3}}=\left(0.132\alpha_{c}-0.279\right)\left(1-T_{r}\right)^{11/9}
\]




\[
\alpha_{c}=0.9076\left[1+\frac{T_{br}\ln(P_{c}/1.01325)}{1-T_{br}}\right],
\]








donde

$\sigma$ Tensión superficial (N/m)

$T_{c}$ Temperatura crítica (K)

$P_{c}$ Presión crítica (Pa)

$T_{br}$ Punto de ebullición normal reducido, $T_{b}/T_{c}$



#### Compresibilidad isotérmica

La compresibilidad isotérmica de una fase dada se calcula según la definición termodinámica:



\[
\beta=-\frac{1}{V}\frac{\partial V}{\partial P}
\]


La expresión anterior se calcula de forma rigurosa con las ecuaciones de estado PR y SRK. Para los demás modelos, se usa una aproximación numérica de la derivada.

#### Módulo de compresibilidad volumétrica

El módulo de compresibilidad volumétrica (*Bulk Modulus*) de una fase se define como el inverso de la compresibilidad isotérmica:



\[
K=\frac{1}{\beta}
\]

