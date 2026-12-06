# Reactor de deshidratación de etanol (*Ethanol Dehydration Reactor*)

#### Reacciones y velocidades

Sobre alúmina ácida, el etanol se deshidrata a etileno directamente y a través del éter dietílico, y en el camino se forman pequeñas cantidades de acetaldehído, hidrógeno, butenos, etano y CO<sub>2</sub>. El bloque usa las nueve velocidades de ley de potencias de Ovchinnikova et al. \[1\], ajustadas de 350 a 400 °C a 1.03 a 1.07 bar con un catalizador molido:



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


con las presiones parciales en atm y $w_j$ en mol/(kg<sub>cat</sub> s).







|  | Reacción | Velocidad | $k_{0j}$ | $E_j$ (kJ/mol) |
|:---|:---|:---|:---|:---|
| R1 | $\ce{C2H5OH <=> C2H4 + H2O}$ | $k_1 P_E$ | 1.412e10 | 141.5 |
| R2 | $\ce{2 C2H5OH <=> (C2H5)2O + H2O}$ | $k_2 P_E^2$ | 7.434e9 | 125.1 |
| R3 | $\ce{(C2H5)2O -> 2 C2H4 + H2O}$ | $k_3 P_D$ | 1.587e4 | 52.1 |
| R4 | $\ce{C2H5OH -> CH3CHO + H2}$ | $k_4 P_E$ | 2.069e7 | 119.7 |
| R5 | $\ce{2 C2H4 -> C4H8}$ | $k_5 P_{C2}^2$ | 0.9027 | 63.6 |
| R6 | $\ce{(C2H5)2O -> C4H8 + H2O}$ | $k_6 P_D$ | 9.041e5 | 95.2 |
| R7 | $\ce{CH3CHO + 3 H2O -> 2 CO2 + 5 H2}$ | $k_7 P_A P_W^3$ | 0.0195 | 1.0 |
| R8 | $\ce{C2H4 + H2 -> C2H6}$ | $k_8 P_{C2} P_H$ | 0.2254 | 1.0 |
| R9 | $\ce{C3H7OH -> C3H6 + H2O}$ | $k_9 P_P$ | 1.331e9 | 120.0 |



El factor $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, con $a_j$ y $b_j$ en la forma de Arrhenius, describe cómo los propanoles del aceite de fusel inhiben todas las velocidades \[1\]; vale 1 sin ellos. El propileno se forma a partir del 1-propanol y del isopropanol con las mismas constantes. Cualquier isómero de buteno representa a los butenos.

**Reversibilidad:** R1 y R2 son reversibles:


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


Las constantes de equilibrio provienen de las entalpías de formación, las entropías y las capacidades caloríficas de gas ideal del NIST WebBook, ajustadas de 450 a 900 K dentro de 0.0007 en $\ln K$ (estado estándar de 1 bar):


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ vale 2869 a 450 °C, por lo que la deshidratación a etileno llega a ser completa, mientras que $K_2$ vale 2.5 y el éter permanece cerca de su equilibrio.

**Agua por encima del intervalo de ajuste:** R7 es de tercer orden en el agua, y los datos llegan solo a aproximadamente 0.6 atm de agua. Por encima de esa presión, el bloque mantiene el término del agua en su valor a 0.6 atm. Si se extrapolara el cubo, un lecho diluido con 3 kg de vapor por kg de etanol a 8.6 bar convertiría la mayor parte de su etileno en etano a través de R7 y R8.

#### Factor de efectividad

Las velocidades son intrínsecas, y un pellet comercial trabaja bajo control por difusión interna. Cada reactivo $s$ recibe un factor de efectividad a partir de un módulo de Thiele generalizado con su consumo total, y todas sus reacciones lo comparten, porque todas ven la misma concentración reducida dentro del pellet:


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ es el volumen del pellet dividido por su superficie (esfera, cilindro o anillo), $\rho_p$ la densidad del pellet, $C_s$ la concentración en la superficie y $n_s$ el orden ponderado por las velocidades. La difusividad efectiva combina la difusividad molecular de Fuller en la mezcla y la difusividad de Knudsen en poros de diámetro $d_p$:


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


El factor de permeabilidad $\varepsilon_p/\tau$ es 0.2, como en el modelo de granos de \[1\]. El diámetro de poro por defecto de 200 nm reproduce las conversiones que \[1\] informan para su reactor multitubular, y representa los macroporos entre los granos de la alúmina conformada. Con un factor por reacción en lugar de uno por reactivo, la lenta reacción del acetaldehído avanzaba a plena velocidad mientras la difusión limitaba la deshidratación, y los subproductos resultaban diez veces más altos.

**Actividad de subproductos:** un factor multiplica R4 a R8. Vale 1 para la cinética intrínseca, y 0.45 por defecto, lo que reproduce la selectividad a etileno del 98.1 % del diseño multitubular de \[1\]. Los lechos adiabáticos diluidos con vapor a varios bar necesitan aproximadamente 0.1, ajustado al ejemplo 13 de US 4,232,179 \[5\]. Un factor de actividad del catalizador multiplica todas las velocidades, para un lecho más avanzado en su campaña.

#### Lecho

El bloque integra un lecho pseudohomogéneo unidimensional a lo largo de su longitud con un método adaptativo de Dormand-Prince:


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


Los calores de reacción provienen de las entalpías de formación y de las capacidades caloríficas de gas ideal del paquete de propiedades. La presión sigue la ecuación de Ergun con el diámetro de una esfera con la misma relación volumen/superficie. En los tres modos, $q$ es el siguiente:

- **Lecho adiabático:** $q=0$.

- **Lecho isotérmico:** el lecho permanece a la temperatura de la alimentación, y el bloque informa la carga térmica.

- **Tubos calentados:** $q = N_t U\pi d_t(T_m-T)$, con el coeficiente de pared de Li y Finlayson (1977) en el lado del lecho ($h_wd_p/\lambda = 0.17Re^{0.79}$ para esferas, $0.16Re^{0.93}$ para cilindros y anillos) en serie con un coeficiente del lado de la carcasa.

El catalizador se obtiene de su masa, de la WHSV (kg de etanol por kg de catalizador por hora) o de la LHSV (m<sup>3</sup> de etanol líquido a 20 °C por m<sup>3</sup> de lecho por hora), y el diámetro del lecho da la altura. El lecho integra un gas ideal, y la salida se escribe con un flash PH en $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$, para que el balance de energía del diagrama de flujo con el paquete cierre exactamente.

Los resultados son la conversión de etanol, el rendimiento de etileno, las selectividades en base C<sub>2</sub>, la conversión de propanol, las temperaturas de salida, mínima y máxima, la carga térmica, el coeficiente de pared, la masa de catalizador, el volumen y el tamaño del lecho, la WHSV y la LHSV, la caída de presión, el factor de efectividad de R1 a la entrada y a la salida, y la aproximación al equilibrio del éter. Una nota advierte cuando el lecho opera fuera de 350 a 400 °C.

#### Comprobaciones







| Caso | Bloque | Referencia |
|:---|:---|:---|
| PFR de laboratorio, 400 °C, 1.112 g: rendimiento de etileno | 89.6 % | 88.5 % \[1\] |
| Igual, 0.3 % molar de alcoholes C3: selectividad a etileno | 97.6 % | 97.6 % \[1\] |
| Reactor multitubular, fila 1: conversión, rendimiento | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Reactor multitubular, fila 2: conversión, rendimiento | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Tubo piloto: conversión, selectividad | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179, ejemplo 13: salida | 357 °C | 360 °C \[5\] |
| US 4,232,179, ejemplo 16, reactor 2: salida | 352 °C | 360 °C \[5\] |
| Tren de cuatro lechos de 200 kt/y: conversión, rendimiento | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



El tubo piloto usaba otra alúmina, que reacciona a lo largo de toda su longitud, mientras que la alúmina de \[1\] termina la reacción en los primeros 0.2 m. Por eso, el bloque sitúa bien el punto frío (en el primer quinto del tubo), pero lo hace 28 K más profundo. Todos los casos cierran sus balances de masa, de carbono y de energía.

