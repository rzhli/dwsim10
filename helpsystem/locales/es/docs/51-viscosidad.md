# Viscosidad

#### Lohrenz-Bray-Clark

La viscosidad $\mu$ de una fase es la viscosidad $\mu^{*}$ del gas diluido, de la correlación de Stiel y Thodos con la regla de mezcla de Herning y Zipperer, más un término en la densidad reducida $\rho_{r}=\sum x_{i}v_{ci}/v$:


\[
\left[\left(\mu-\mu^{*}\right)\xi+10^{-4}\right]^{1/4}=a_{1}+a_{2}\rho_{r}+a_{3}\rho_{r}^{2}+a_{4}\rho_{r}^{3}+a_{5}\rho_{r}^{4},
\]


con $\xi=T_{c}^{1/6}M^{-1/2}p_{c}^{-2/3}$ de la mezcla y los coeficientes 0.1023, 0.023364, 0.058533, $-$<!-- -->0.040758 y 0.0093324. La misma expresión sirve para el gas y el líquido. El resultado depende de la cuarta potencia de un polinomio en la densidad, por lo que es sensible a los volúmenes críticos: el volumen crítico de las fracciones pesadas es la variable natural para ajustar, y un ajuste lo mantiene separado del volumen crítico que usan los parámetros de interacción.

#### Estados correspondientes

El modelo de Pedersen y Fredenslund toma la viscosidad del metano, el fluido de referencia, a una temperatura y una presión correspondientes:


\[
\mu(T,p)=\left(\frac{T_{c,mix}}{T_{c0}}\right)^{-1/6}\left(\frac{p_{c,mix}}{p_{c0}}\right)^{2/3}\left(\frac{M_{mix}}{M_{0}}\right)^{1/2}\frac{\alpha_{mix}}{\alpha_{0}}\,\mu_{0}\!\left(T_{0},p_{0}\right),
\]




\[
T_{0}=T\,\frac{T_{c0}\,\alpha_{0}}{T_{c,mix}\,\alpha_{mix}},\qquad p_{0}=p\,\frac{p_{c0}\,\alpha_{0}}{p_{c,mix}\,\alpha_{mix}},
\]


donde el subíndice 0 es el metano, las propiedades pseudocríticas provienen de las reglas de mezcla de los autores, y la masa molar de la mezcla pondera los componentes pesados mediante los promedios en masa y en número $M_{w}$ y $M_{n}$:


\[
M_{mix}=1.304\times10^{-4}\left(M_{w}^{2.303}-M_{n}^{2.303}\right)+M_{n}.
\]


El coeficiente de acoplamiento es $\alpha=1+7.378\times10^{-3}\rho_{r}^{1.847}M^{0.5173}$, donde $\rho_{r}$ es la densidad reducida del metano en el estado correspondiente. La viscosidad del metano es la correlación de Hanley, Haynes y McCarty, con el término de baja temperatura de Pedersen y Fredenslund, y su densidad, la ecuación de 32 términos de McCarty. El coeficiente $1.304\times10^{-4}$ y el exponente 2.303 son las variables de ajuste.

Para los petróleos, el modelo suele necesitar menos ajuste que la correlación de Lohrenz-Bray-Clark. Para los petróleos pesados, el estado correspondiente del metano cae por debajo de su punto de congelación, y el resultado es entonces una extrapolación.

