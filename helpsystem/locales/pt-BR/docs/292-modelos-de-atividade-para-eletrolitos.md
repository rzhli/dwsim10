# Modelos de atividade para eletrólitos

Os modelos de eletrólitos acrescentam uma contribuição eletrostática e, na prática, são acoplados a um equilíbrio de especiação química que, por sua vez, é resolvido por iteração de Newton. As derivadas analíticas do coeficiente de atividade servem a dois consumidores. O primeiro é esse solver de especiação, que recebe um jacobiano exato em vez de reconstruir todo o modelo por diferenças finitas a cada iteração. O segundo é o próprio pacote de propriedades: as derivadas dos coeficientes de atividade são montadas em derivadas dos valores K, que são o que o solver rigoroso de colunas precisa, e são descritas na última subseção abaixo.

#### UNIQUAC Estendido (*Extended UNIQUAC*)

O coeficiente de atividade é formado pelos termos combinatorial e residual do UNIQUAC (como acima) mais um termo eletrostático de Debye-Huckel. O termo residual usa $\psi_{ji}=\exp\!\big[-(u_{ji}-u_{ii})/T\big]$ com $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ , de modo que, escrevendo $\Delta u_{ji}=u_{ji}-u_{ii}$ e $\Delta u_{ji}^{T}=u_{ji}^{T}-u_{ii}^{T}$ ,



<a id="eq:d-exu-dpsidt"></a>

\[
\frac{\partial\psi_{ji}}{\partial T}=\psi_{ji}\!\left(-\frac{\Delta u_{ji}^{T}}{T}+\frac{\Delta u_{ji}}{T^{2}}\right)\tag{1}
\]


que alimenta a derivada do termo residual do UNIQUAC em relação à temperatura dada acima. O termo de Debye-Huckel é linear no parâmetro $A(T)$ , de modo que $\ln\gamma_{i}^{\mathrm{DH}}=A(T)f_{i}(I_{x})$ e $\partial\ln\gamma_{i}^{\mathrm{DH}}/\partial T=(A'(T)/A(T))\ln\gamma_{i}^{\mathrm{DH}}$ . Aqui $I_{x}=\tfrac{1}{2}\sum_{k}m_{k}z_{k}^{2}$ é a força iônica em base de molalidade, $m_{k}=x_{k}/(x_{w}M_{w})$ , e, com $s=\sqrt{I_{x}}$ , $b=1.5$ , $\beta=1+bs$ , as partes da água e dos íons são $f_{w}=\tfrac{2M_{w}}{b^{3}}(1+bs-1/\beta-2\ln\beta)$ e $f_{i}=-z_{i}^{2}s/\beta$ . A derivada em relação à composição entra através de $s$ :



<a id="eq:d-exu-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{w}^{\mathrm{DH}}}{\partial x_{k}} & =\frac{2AM_{w}s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}},\qquad\frac{\partial\ln\gamma_{i}^{\mathrm{DH}}}{\partial x_{k}}=-\frac{Az_{i}^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}\\
\frac{\partial s}{\partial x_{k}} & =\frac{1}{2s}\frac{\partial I_{x}}{\partial x_{k}},\qquad\frac{\partial I_{x}}{\partial x_{k}}=\frac{z_{k}^{2}}{2M_{w}x_{w}}-\frac{I_{x}\delta_{wk}}{x_{w}}
\end{aligned}\tag{2}
\]


A referência de diluição infinita dos íons é constante na composição; sua parte residual depende da temperatura, e sua derivada em relação à temperatura é subtraída para os íons.

#### NRTL para Eletrólitos (*Electrolyte NRTL*, eNRTL)

O coeficiente de atividade eNRTL é a soma de um termo de longo alcance de Pitzer-Debye-Huckel e de um termo de curto alcance de composição local. Seus parâmetros de interação não dependem da temperatura, de modo que a única dependência com a temperatura está na constante de Debye-Huckel $A_{\varphi}(T)\propto T^{-3/2}$ . Como o termo de longo alcance é linear em $A_{\varphi}$ , a derivada em relação à temperatura é exata:



<a id="eq:d-enr-dt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{3}{2T}\,\ln\gamma_{i}^{\mathrm{LR}}\tag{3}
\]


A derivada do termo de longo alcance em relação à composição tem forma fechada através da força iônica em base de fração molar $I_{x}=\tfrac{1}{2}\sum_{k}x_{k}z_{k}^{2}$ (de modo que $\partial I_{x}/\partial x_{k}=\tfrac{1}{2}z_{k}^{2}$ ): com $s=\sqrt{I_{x}}$ , $\rho=14.9$ , $\beta=1+\rho s$ e o prefator $P=(1000/M_{s})^{1/2}A_{\varphi}$ , as derivadas dos íons e do solvente são



<a id="eq:d-enr-lr"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{\mathrm{LR}}}{\partial x_{k}} & =-P\!\left[\frac{2z_{i}^{2}}{\beta}+\frac{(z_{i}^{2}-6I_{x})\beta-(z_{i}^{2}s-2I_{x}s)\rho}{\beta^{2}}\right]\!\frac{\partial s}{\partial x_{k}}\\
\frac{\partial\ln\gamma_{m}^{\mathrm{LR}}}{\partial x_{k}} & =(1000/M_{s})^{1/2}\,2A_{\varphi}M_{s}\frac{s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}
\end{aligned}\tag{4}
\]


O termo de curto alcance com múltiplos pares é uma função explícita da composição, construída apenas a partir de somas, produtos, quocientes e exponenciais; sua derivada em relação à composição é obtida exatamente, com precisão de máquina, por diferenciação automática em modo direto da mesma expressão, o que evita uma dedução manual sujeita a erros.

#### Dos coeficientes de atividade aos valores K

As duas subseções acima dão $\partial\ln\gamma_{i}/\partial T$ e $\partial\ln\gamma_{i}/\partial n_{j}$ para os próprios modelos. Para chegar aos valores K, é preciso a expressão que o pacote de fato avalia em torno deles, que é definida por partes: um eletrólito aquoso contém espécies iônicas, solutos acima da sua temperatura crítica e componentes condensáveis comuns, e cada um assume uma forma diferente. Escrevendo $m_{i}$ para a molalidade da espécie $i$ e $w$ para a massa de solvente por mol de mistura,



<a id="eq:d-elec-phi"></a>

\[
\varphi_{i}^{L}=\begin{cases}
m_{i}\,\gamma_{i} & \text{ions and salts}\\
K_{H,i}(T)/P & \text{supercritical solutes}\\
\gamma_{i}\,P_{i}^{\mathrm{sat}}(T)/P & \text{condensable components}
\end{cases}\tag{5}
\]


Cada ramo é derivado segundo os seus próprios termos. A molalidade não depende da temperatura, de modo que, para um íon, $\partial\ln\varphi_{i}/\partial T=\partial\ln\gamma_{i}/\partial T$ . Para um componente condensável, a pressão de vapor também contribui, o que dá $\partial\ln\gamma_{i}/\partial T+\partial\ln P_{i}^{\mathrm{sat}}/\partial T$ . O ramo supercrítico não depende da composição. O dióxido de carbono e o sulfeto de hidrogênio são a exceção que vale citar: suas constantes de Henry são dadas por correlações explícitas da forma $\exp\!\left(a-b/T-c\ln T+eT\right)$ , cuja derivada logarítmica $b/T^{2}-c/T+e$ é exata. As demais constantes de Henry e as pressões de vapor vêm de qualquer uma de uma dúzia de correlações por componente e são diferenciadas por diferenças centrais na temperatura; cada uma é uma única função suave de uma variável, de modo que isso é efetivamente exato e não é a mesma coisa que diferenciar numericamente um valor K inteiro.

A derivada em relação à composição segue a mesma divisão. Apenas o ramo iônico carrega composição fora do coeficiente de atividade, através da molalidade $m_{i}=x_{i}/w$ com $w=\sum_{k\in\mathrm{solv}}x_{k}M_{k}$ . Na base de mols totais que os solvers usam, os dois termos unitários de $\partial\ln x_{i}/\partial n_{j}$ e $\partial\ln w/\partial n_{j}$ se cancelam e deixam



<a id="eq:d-elec-dlnm"></a>

\[
\frac{\partial\ln m_{i}}{\partial n_{j}}=\frac{\delta_{ij}}{x_{i}}-\begin{cases}
M_{j}/w & j\in\mathrm{solv}\\
0 & \text{otherwise}
\end{cases}\tag{6}
\]


A fase vapor é ideal por padrão e, nesse caso, seus coeficientes de fugacidade são constantes e desaparecem; com a opção de gás real, ela é Peng-Robinson e reutiliza a forma fechada da primeira seção. As derivadas dos valores K seguem então das relações gerais da seção Escopo e notação.

Um ponto prático se aplica a qualquer modelo de atividade usado dessa forma. A derivada e o valor precisam ser avaliados na mesma composição. Isso parece trivial, e é a maneira mais comum de uma forma fechada, correta em tudo o mais, dar errado: se um modelo renormaliza a composição que recebe e é chamado no meio de uma rotina de derivada que já tinha lido a composição não normalizada, ele vai retornar um valor em uma base e uma derivada em outra. A discrepância é pequena o bastante para passar por uma verificação superficial e grande o bastante para estragar uma direção de Newton.

