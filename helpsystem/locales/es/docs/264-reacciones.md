# Reacciones

DWSIM admite reacciones químicas mediante el Administrador de reacciones químicas (*Chemical Reactions Manager*). El usuario dispone de tres tipos de reacciones:







Conversión, en la que se debe especificar la conversión (%) del reactivo limitante en función de la temperatura

Equilibrio, en la que se debe especificar la constante de equilibrio (K) en función de la temperatura, como un valor constante o calculada a partir de la energía libre de Gibbs de reacción ( $\Delta G/R$ ). Los órdenes de reacción de los componentes se obtienen de los coeficientes estequiométricos.

Cinética, en la que se deben especificar el factor de frecuencia (A) y la energía de activación (E) de la reacción directa (y opcionalmente de la reacción inversa), incluidos los órdenes de reacción (directa e inversa) de cada componente.



Para cada reacción química es necesario especificar los coeficientes estequiométricos de los compuestos y un compuesto base, que debe ser un reactivo. Este componente base se usa como referencia para calcular el calor de reacción.

#### Reacción de conversión

En la reacción de conversión se supone que el usuario tiene información sobre la conversión de uno de los reactivos en función de la temperatura. Si se conocen la conversión y los coeficientes estequiométricos, se pueden calcular las cantidades de los demás componentes de la reacción.

Considere la siguiente reacción química:



\[
aA+bB\rightarrow cC,
\]


\
donde *a*, *b* y *c* son los coeficientes estequiométricos de los reactivos y del producto, respectivamente. *A* es el reactivo limitante y *B* está en exceso. La cantidad de cada componente al final de la reacción se puede calcular entonces a partir de las siguientes relaciones estequiométricas:



\[
\begin{eqnarray}
N_{A} & = & N_{A_{0}}-N_{A_{0}}X_{A}\\
N_{B} & = & N_{B_{0}}-\frac{b}{a}N_{A_{0}}X_{A}\\
N_{C} & = & N_{C_{0}}+\frac{c}{a}(N_{A_{0}}X_{A})
\end{eqnarray}
\]


\
donde $N_{A,B,C}$ son las cantidades molares de los componentes al final de la reacción, $N_{A_{0},B_{0},C_{0}}$ son las cantidades molares de los componentes al inicio de la reacción y $X_{A}$ es la conversión del reactivo base *A*.

#### Reacción de equilibrio

En la reacción de equilibrio, la cantidad de cada componente en el equilibrio se relaciona con la constante de equilibrio mediante la siguiente relación:



\[
K=\underset{j=1}{\overset{n}{\prod}}(q_{j})^{\nu_{j}},
\]


\
donde *K* es la constante de equilibrio, *q* es la base de los componentes (presión parcial en la fase vapor o actividad en la fase líquida), $\nu$ es el coeficiente estequiométrico del componente *j* y *n* es el número de componentes de la reacción.

La constante de equilibrio se puede obtener de tres maneras distintas. Una es considerarla constante, otra es considerarla una función de la temperatura y, por último, calcularla automáticamente a partir de la energía libre de Gibbs a la temperatura de la reacción. Los dos primeros métodos requieren datos del usuario.

##### Método de solución

Para cada reacción que ocurre en paralelo en el sistema, se puede definir $\xi$ como el *grado de avance de la reacción*, de modo que la cantidad molar de cada componente en el equilibrio se obtiene mediante la siguiente relación:



\[
N_{j}=N_{j_{0}}+\underset{i}{\sum}\nu_{ij}\xi_{i},
\]


\
donde $\xi_{i}$ es la coordenada de la reacción *i* y $\nu_{ij}$ es el coeficiente estequiométrico del componente *j* en la reacción *i*. Si se define la fracción molar del componente *i* como $x_{j}=n_{j}/n_{t}$ , donde $n_{t}$ es el número total de moles, incluidos los inertes, se obtiene la siguiente expresión para cada reacción *i*:



\[
f_{i}(\xi)=\underset{i}{\sum}\ln(x_{i})-\ln(K_{i})=0,
\]


\
donde el sistema de ecuaciones F se puede resolver fácilmente con el método de Newton-Raphson .

#### Reacción cinética

La reacción cinética se define mediante los parámetros de la ecuación de Arrhenius (factor de frecuencia y energía de activación) tanto para el sentido directo como para el sentido inverso. Suponga que se tiene la siguiente reacción cinética:



\[
aA+bB\rightarrow cC+dD
\]


\
La velocidad de reacción del componente *A* se puede definir como



\[
r_{A}=k[A][B]-k'[C][D]
\]


donde



\[
\begin{eqnarray}
k & = & A\exp\left(-E/RT\right)\\
k' & = & A'\exp\left(-E'/RT\right)
\end{eqnarray}
\]


Las reacciones cinéticas se usan en los reactores de flujo pistón (PFR) y en los reactores continuos de tanque agitado (CSTR). En ellos, la relación entre la concentración molar y la velocidad de reacción está dada por



\[
F_{A}=F_{A_{0}}+\intop^{V}r_{A}dV,
\]


\
donde $F_{A}$ es el flujo molar del componente *A* y *V* es el volumen del reactor.

