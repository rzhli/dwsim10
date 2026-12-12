# Tren de precipitadores

El licor cargado y la pulpa de semilla pasan por tanques agitados en serie. En cada tanque, la gibbsita se deposita sobre la semilla con la velocidad de crecimiento de White y Bateman \[16\], tal como la implementa SysCAD:



\[
G=k_{G}\exp(-E/RT)\,C^{-0.5}\left(\frac{A-A^{*}}{C}\right)^{2}\quad\mu\text{m/h}
\]


con $k_{G}=2.5\times10^{12}$ (el valor por defecto de la planta de SysCAD) y $E/R=8500$ K. El hidrato se deposita a $\rho G$ por m<sup>2</sup> de superficie de semilla ($\rho=2420$ kg/m<sup>3</sup>), y la superficie es la superficie específica por el hidrato retenido en el tanque. La superficie específica se mantiene en el valor de la semilla o sigue el número de partículas de esferas iguales, que disminuye por aglomeración con el núcleo $K\,G/(D_{i}+D_{j})$ de Livk e Ilievski. Los tanques siguen un perfil de temperatura, con la carga de enfriamiento en el puerto de calor, o funcionan de forma adiabática. La distribución de tamaño de partícula y la nucleación no se modelan.







| Comprobación | Modelo | Publicado |
|:---|:--:|:--:|
| Lote con semilla fina, 74 °C (US 4305913): A/C a 8 / 16 h | 0.500 / 0.459 | aproximadamente 0.475 |
| BayeX, 18 tanques a 65 °C \[18\]: rms del perfil de A/C | 0.013 | (una constante $k_{G}$ ajustada) |
| BayeX: productividad, g/L | 81.1 | 78.1 \[18\] |
| BayeX: ganancia de 24 $\times$ 4000 sobre 12 $\times$ 8000 m<sup>3</sup>, g/L | 0.76 | 0.8 \[18\] |



La constante de crecimiento de la planta ajusta el lote, mientras que el modelo BayeX necesita una constante 2.5 veces mayor: la constante de crecimiento es un parámetro de ajuste de cada refinería.

