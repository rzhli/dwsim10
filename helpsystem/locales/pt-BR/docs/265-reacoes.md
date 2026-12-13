# Reações

O DWSIM inclui suporte a reações químicas por meio do Gerenciador de Reações Químicas (*Chemical Reactions Manager*). Há três tipos de reações disponíveis para o usuário:







Conversão, em que você deve especificar a conversão (%) do reagente limitante em função da temperatura

Equilíbrio, em que você deve especificar a constante de equilíbrio (K) em função da temperatura, como um valor constante ou calculada a partir da energia livre de Gibbs de reação ( $\Delta G/R$ ). As ordens de reação dos componentes são obtidas dos coeficientes estequiométricos.

Cinética, em que você deve especificar o fator de frequência (A) e a energia de ativação (E) para a reação direta (e, opcionalmente, para a reação inversa), incluindo as ordens de reação (direta e inversa) de cada componente.



Para cada reação química, é necessário especificar os coeficientes estequiométricos dos componentes e um componente base, que deve ser um reagente. Esse componente base é usado como referência para calcular o calor de reação.

#### Reação de conversão

Na reação de conversão, supõe-se que o usuário tem informações sobre a conversão de um dos reagentes em função da temperatura. Quando a conversão e os coeficientes estequiométricos são conhecidos, é possível calcular as quantidades dos outros componentes da reação.

Considere a seguinte reação química:



\[
aA+bB\rightarrow cC,
\]


\
onde *a*, *b* e *c* são os coeficientes estequiométricos dos reagentes e do produto, respectivamente. *A* é o reagente limitante e *B* está em excesso. A quantidade de cada componente ao final da reação pode então ser calculada pelas seguintes relações estequiométricas:



\[
\begin{eqnarray}
N_{A} & = & N_{A_{0}}-N_{A_{0}}X_{A}\\
N_{B} & = & N_{B_{0}}-\frac{b}{a}N_{A_{0}}X_{A}\\
N_{C} & = & N_{C_{0}}+\frac{c}{a}(N_{A_{0}}X_{A})
\end{eqnarray}
\]


\
onde $N_{A,B,C}$ são as quantidades molares dos componentes ao final da reação, $N_{A_{0},B_{0},C_{0}}$ são as quantidades molares dos componentes no início da reação e $X_{A}$ é a conversão do reagente base *A*.

#### Reação de equilíbrio

Na reação de equilíbrio, a quantidade de cada componente no equilíbrio está relacionada à constante de equilíbrio pela seguinte relação:



\[
K=\underset{j=1}{\overset{n}{\prod}}(q_{j})^{\nu_{j}},
\]


\
onde *K* é a constante de equilíbrio, *q* é a base dos componentes (pressão parcial na fase vapor ou atividade na fase líquida), $\nu$ é o coeficiente estequiométrico do componente *j* e *n* é o número de componentes da reação.

A constante de equilíbrio pode ser obtida de três maneiras diferentes. Uma é considerá-la constante, outra é considerá-la uma função da temperatura e, por fim, a terceira é calculá-la automaticamente a partir da energia livre de Gibbs na temperatura da reação. Os dois primeiros métodos exigem dados do usuário.

##### Método de solução

Para cada reação que ocorre em paralelo no sistema, podemos definir $\xi$ como o *grau de avanço da reação*, de modo que a quantidade molar de cada componente no equilíbrio é obtida pela seguinte relação:



\[
N_{j}=N_{j_{0}}+\underset{i}{\sum}\nu_{ij}\xi_{i},
\]


\
onde $\xi_{i}$ é a coordenada da reação *i* e $\nu_{ij}$ é o coeficiente estequiométrico do componente *j* na reação *i*. Se definirmos a fração molar do componente *i* como $x_{j}=n_{j}/n_{t}$ , onde $n_{t}$ é o número total de mols, incluindo os inertes, temos a seguinte expressão para cada reação *i*:



\[
f_{i}(\xi)=\underset{i}{\sum}\ln(x_{i})-\ln(K_{i})=0,
\]


\
onde o sistema de equações F pode ser facilmente resolvido pelo método de Newton-Raphson .

#### Reação cinética

A reação cinética é definida pelos parâmetros da equação de Arrhenius (fator de frequência e energia de ativação) tanto para a ordem direta quanto para a ordem inversa. Suponha que temos a seguinte reação cinética:



\[
aA+bB\rightarrow cC+dD
\]


\
A taxa de reação do componente *A* pode ser definida como



\[
r_{A}=k[A][B]-k'[C][D]
\]


onde



\[
\begin{eqnarray}
k & = & A\exp\left(-E/RT\right)\\
k' & = & A'\exp\left(-E'/RT\right)
\end{eqnarray}
\]


As reações cinéticas são usadas em reatores de escoamento pistonado (PFRs) e em reatores de tanque agitado contínuo (CSTRs). Neles, a relação entre a concentração molar e a taxa de reação é dada por



\[
F_{A}=F_{A_{0}}+\intop^{V}r_{A}dV,
\]


\
onde $F_{A}$ é a vazão molar do componente *A* e *V* é o volume do reator.

