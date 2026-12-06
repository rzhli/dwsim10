# Reactor de urea

Las alimentaciones se mezclan en el fondo y ascienden a través de tanques agitados en serie de igual volumen de líquido (10 de forma predeterminada). En cada tanque el líquido y el gas están en equilibrio de fases con el paquete de urea, mientras que el carbamato se deshidrata a urea con la velocidad de Kummel et al. \[5\]:


\[
r = k_1 c_T x_c \left(1-\frac{Q}{K}\right),\qquad
k_1 = 2.5\times10^{8}\exp\left(-\frac{100\ \mathrm{kJ/mol}}{RT}\right)\ \mathrm{s^{-1}}
\]


donde $x_c$ es el CO<sub>2</sub> del líquido que no es urea, $Q$ es el cociente de actividades de $\ce{NH2COO- + NH4+ <=> urea + H2O}$ en el líquido especiado y $K$ es su constante de equilibrio. El biuret se forma con la velocidad de Shen \[6\], con un factor para datos de planta. Cada tanque cierra su balance de energía con las entalpías de formación de DWSIM, y el reactor opera de forma adiabática, con la carga térmica de una corriente de energía o a una temperatura de salida fija. El bloque también sirve como condensador de piscina de una planta de stripping con CO2.

**Verificaciones:** Con un volumen muy grande, el reactor da la conversión de equilibrio de cada efluente publicado a su temperatura. Los reactores industriales mantienen su conversión en aproximadamente el 90 a 97 % de ese equilibrio.







| Efluente | Publicado | Equilibrio | Aproximación |
|:---|:---|:---|:---|
| Stripping con CO<sub>2</sub> de EFMA, 183 °C, N/C 2.95 | 60 % | 65.9 % | 91.0 % |
| EP 0 435 008, 183 °C, N/C 2.8 | 57 % | 64.3 % | 88.7 % |
| US 4,321,410, 195 °C, N/C 3.89 | 69.6 % | 72.0 % | 96.7 % |
| US 5,763,660, ejemplo 1, 188 °C | 73.3 % | 77.9 % | 94.1 % |



Un reactor de 100 m<sup>3</sup> a 140 bar y 183 °C, alimentado como un reactor de stripping con CO2 de 2000 t/d, alcanza una conversión de 58.7 % (EFMA 60 %) con 25.1 min de residencia del líquido (BREF 20 a 30 min).

