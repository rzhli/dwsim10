# Modo dinâmico

Todo bloco de efluentes funciona no modo dinâmico do DWSIM. Uma solução em estado estacionário apaga o estado dinâmico, por isso uma execução dinâmica parte da última solução estacionária. Cada passo mantém a entrada e dá um passo TR-BDF2 de comprimento $h$: um estágio trapezoidal até $t_{n}+\gamma h$ e um estágio BDF2 por $t_{n}$, $t_{n}+\gamma h$ e $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


com $\gamma=2-\sqrt{2}$, para que os dois estágios tenham o mesmo fator $\gamma h/2$ e compartilhem a matriz de Newton. O método é de segunda ordem e L-estável, e não usa nenhum estado anterior ao passo, por isso uma entrada que muda a cada passo, como um afluente medido, não reduz a sua ordem. Quando o Newton falha no passo inteiro, o bloco o cobre com subpassos que começam pequenos e dobram. O Biorreator de Lodo Ativado (*Activated Sludge Bioreactor*) e o Decantador Secundário (*Secondary Clarifier*) integram os tanques e as camadas do decantador; no decantador, as dez camadas também transportam cada fração solúvel com as vazões principais, como no BSM1, por isso os solúveis do efluente e do lodo de retorno são atrasados e misturados. O Digestor de Lodo (*Sludge Digester*) e o UASB cinético integram o ADM1. O Tanque de Equalização (*Equalization Tank*) mantém um volume de líquido e a massa de cada componente: com uma saída por transbordamento, ele permanece cheio, e com uma saída bombeada, o seu nível segue a vazão de entrada menos a vazão de saída. O Decantador Primário (*Primary Clarifier*), a Lagoa de Estabilização (*Stabilization Pond*), o separador API, o Contato com Cloro (*Chlorine Contact*) e o UASB empírico atrasam as suas saídas pelo tempo de residência do seu volume,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


e os outros blocos seguem a sua entrada a cada passo.

