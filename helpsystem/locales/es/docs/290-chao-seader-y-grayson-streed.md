# Chao-Seader y Grayson-Streed

Estos dos modelos son correlaciones semiempíricas y no ecuaciones de estado, y ambos son explícitos en la temperatura: en el lado del líquido no hay ninguna raíz cúbica que seguir ni ninguna iteración que deshacer, por lo que sus derivadas son las más directas de este apéndice. El coeficiente de fugacidad del líquido es el producto de un término de componente puro y un coeficiente de actividad de solución regular,



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


donde $\log_{10}\nu_{i}^{(0)}$ es un polinomio en la temperatura reducida $T_{r,i}$ con términos finales que dependen de la presión, $\log_{10}\nu_{i}^{(1)}$ es un segundo polinomio solo en $T_{r,i}$ , y $\omega_{i}^{\mathrm{CS}}$ es el factor acéntrico de Chao-Seader. Esta última magnitud se tabula por separado del factor acéntrico ordinario y las dos no se deben intercambiar: si se sustituye una por la otra, los coeficientes de fugacidad no cambian, pero la derivada del líquido recibe un error sistemático de decenas de por ciento, que es exactamente el tipo de defecto que una verificación contra diferencias finitas debe detectar. Si se deriva término a término y se convierte desde el logaritmo decimal,



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


El coeficiente de actividad es la expresión de solución regular $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ , con $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ . Los volúmenes molares y los parámetros de solubilidad se toman como constantes, por lo que toda la dependencia de la temperatura está en el factor $1/T$ y



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


La fase vapor de ambas correlaciones es Redlich-Kwong, y dos propiedades de esa ecuación hacen la mayor parte del trabajo. Primero, $a_{i}\propto T^{-1/2}$ mientras que $b_{i}$ es constante, por lo que el $a_{m}$ de la mezcla hereda la misma potencia y



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


Segundo, la relación $a_{i}/a_{m}$ que aparece bajo la raíz cuadrada de la expresión de fugacidad no depende en absoluto de la temperatura, porque el factor $T^{-1/2}$ se cancela exactamente entre el numerador y el denominador. Si el término de fugacidad que la contiene se escribe como $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ , el corchete depende solo de la composición y solo $A/B$ varía, lo que da $\partial t_{i}/\partial T=-3t_{i}/(2T)$ en un paso. La derivada de la compresibilidad se obtiene por diferenciación implícita de la cúbica exactamente como en las secciones anteriores, en la misma raíz que seleccionó la rutina de fugacidad.

Para estos dos paquetes solo se proporcionan las derivadas con respecto a la temperatura; la derivada con respecto a la composición recurre a diferencias finitas.

