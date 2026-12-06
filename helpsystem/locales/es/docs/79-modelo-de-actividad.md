# Modelo de actividad

La energía de Gibbs de exceso del líquido es el modelo S-UNIFAC de Spiliotis y Tassios \[1\] sobre el agua, el etanol y los azúcares, más términos de Margules ajustados para soluciones de caña:



\[
\frac{G^{E}}{RT}=x_{U}\,\frac{G^{E}_{\text{S-UNIFAC}}}{RT}\Big|_{x'}+\sum_{\text{pairs }i,j}x_{i}x_{j}\left(A_{ji}x_{i}+A_{ij}x_{j}\right)
\]


S-UNIFAC es UNIFAC-LLE con dos grupos principales nuevos: CHOH$_\text{sugar}$, con los subgrupos CH$_{2}$OH, CHOH$_\text{axial}$, CHOH$_\text{equatorial}$ y los subgrupos COH de las cetosas, y CH-O-CH para el enlace glicosídico de los disacáridos. Se aplica al agua, el etanol y los azúcares renormalizados entre sí ($x'$), y $x_{U}$ es su fracción molar total. La ceniza y los no azúcares orgánicos entran solo a través de los términos de Margules. Cada parámetro de par cambia con la temperatura como



\[
A=a+b\,\tau,\qquad\tau=\frac{1000}{T}-\frac{1000}{348.15}
\]








| Par $i$/$j$ | $a_{ij}$ | $b_{ij}$ | $a_{ji}$ | $b_{ji}$ |
|:---|:--:|:--:|:--:|:--:|
| Agua / sacarosa | $-2.7108$ | $-4.1875$ | $1.0568$ | $0.1547$ |
| Agua / ceniza, agua / no azúcares orgánicos | $-19.5941$ | $-9.4816$ | $-1.7995$ | 0 |
| Sacarosa / ceniza, sacarosa / no azúcares orgánicos | $-32.3125$ | $-21.937$ | $-3.5614$ | 0 |



Los términos agua-sacarosa se ajustaron a la solubilidad de la sacarosa en agua de 0 a 100 °C \[2\], a la elevación del punto de ebullición de jarabes de sacarosa pura en condiciones de tacho (65 a 85 °C y 3 a 4.5 kg de sacarosa por kg de agua) \[3\] y a la actividad del agua de soluciones diluidas \[4\]. Los términos de impurezas se ajustaron al coeficiente de solubilidad de melazas de caña australianas (la correlación SC-1 de Miller y Beath, según Broadfoot y Fraga \[6\]) y a la elevación del punto de ebullición de jarabes de caña de pureza 60 a 90 \[3\]. La impureza se divide como la ceniza y los no azúcares orgánicos de la caña, y los azúcares reductores, como mitad glucosa y mitad fructosa.

#### Cristalización {#cristalización-.unnumbered}

La sacarosa cristaliza cuando su actividad en el líquido alcanza la del sólido,



\[
\ln\left(x\gamma\right)=-\frac{\Delta H_{f}}{RT}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta c_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


con $T_{f}=459.15$ K, $\Delta H_{f}=57$ kJ/mol y $\Delta c_{p}=200.1$ J/(mol K), los valores del modelo S-UNIFAC. El flash por defecto trata el sólido, el líquido y el vapor a la vez: un calentador a la temperatura de ebullición de un tacho da la masa cocida con sus cristales, su licor madre y el vapor que sale de ella.

