# Lee-Kesler-Plocker

O pacote Lee-Kesler-Plocker é um modelo de estados correspondentes: a mistura é representada por um fluido simples e um fluido de referência, cada um obedecendo a uma equação de Benedict-Webb-Rubin, e suas propriedades são interpoladas com o fator acêntrico da mistura. Suas derivadas são as mais complexas entre os pacotes, por isso cada ingrediente é escrito por extenso abaixo.

#### Regras pseudocríticas da mistura

Com as grandezas de par



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


as propriedades críticas da mistura são



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


O hidrogênio entra nessas regras com as constantes efetivas (com correção quântica) de Gunn, Chueh e Prausnitz, avaliadas na temperatura do cálculo com a massa molar $M$ (g/mol):



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


Os $k_{jk}$ do hidrogênio da tabela acompanham essas constantes. Um par com hidrogênio que não está na tabela recebe



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


com $T_{c,k}$ em K e $V_{c,k}$ em m3/kmol, ajustado aos onze pares com hidrogênio da tabela e às solubilidades do hidrogênio em n-dodecano, benzeno, tolueno, ciclo-hexano e metilciclo-hexano. Os valores da tabela e os valores definidos pelo usuário são mantidos. Como as constantes do hidrogênio dependem da temperatura, as derivadas dos coeficientes de fugacidade em relação à temperatura são calculadas por diferenças finitas quando há hidrogênio presente.

Outros pares que não estão na tabela recebem uma estimativa quando um componente é um hidrocarboneto (apenas os elementos C e H, ou uma fração de petróleo) e o outro é um hidrocarboneto mais leve, nitrogênio ou monóxido de carbono, desde que $T_{c2}/T_{c1}\geq1.3$ (sendo o componente 2 o mais pesado):



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


O dióxido de carbono com um hidrocarboneto de $T_{c}\geq304.21$ K recebe



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


com $V_{c,k}$ em m3/kmol, e o sulfeto de hidrogênio recebe o valor do dióxido de carbono menos 0.027. A Equação [5](#eq:d-lkp-hckij) ajusta os 87 pares de hidrocarbonetos da tabela com um desvio rms de 0.011, e a linha do nitrogênio dentro de 0.02; as duas correlações foram ajustadas à tabela e a parâmetros regredidos de cerca de 800 pontos de solubilidade de metano, etano, nitrogênio, monóxido de carbono, dióxido de carbono e sulfeto de hidrogênio em alcanos pesados, aromáticos e naftênicos. Todos os outros pares recebem 1. Os valores da tabela e os valores definidos pelo usuário nunca são substituídos, e o editor de parâmetros mostra as estimativas.

#### Fator de compressibilidade e coeficiente de fugacidade

Cada fluido (o simples $s$ e o de referência $h$ , cada um com seu próprio conjunto de constantes) fornece um fator de compressibilidade a partir do volume reduzido $V_{r}=P_{c}V/(RT_{c})$ , e a mistura interpola com $w_{h}=0.3978$ :



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


com $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ , $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ , $D=d_{1}+d_{2}/T_{r}$ (os dois conjuntos de constantes dos fluidos são a tabela padrão de Lee-Kesler). O coeficiente de fugacidade do componente é construído a partir das derivadas das regras de mistura em relação à composição,



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


em que $\ln\varphi_{m}$ é o coeficiente de fugacidade (de estados correspondentes) da mistura, $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ o desvio de entalpia reduzido, $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ , e



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


As derivadas das regras de mistura por pares são



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### Derivada em relação à temperatura

Como $T_{r}=T/T_{cm}$ e $P_{r}=P/P_{cm}$ é constante em $T$ , cada fluido precisa das derivadas de Benedict-Webb-Rubin a $P_{r}$ fixo. Escrevendo o resíduo $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ com $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ , a diferenciação implícita dá



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


com $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ , $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ , $D'=-d_{2}/T_{r}^{2}$ . O coeficiente de fugacidade de um único fluido e sua derivada em relação à temperatura são



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


em que $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ . As derivadas da mistura interpolam os dois fluidos, $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ e da mesma forma para $d\ln\varphi_{m}/dT_{r}$ , e a derivada do componente se monta como



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


A derivada do desvio de entalpia reduzido é o único ingrediente não analítico e é calculada por uma diferença finita central com passo pequeno. A derivada em relação à composição deriva a mesma expressão da fugacidade através das regras de mistura pseudocríticas; como essas regras entram tanto diretamente quanto através das funções de estados correspondentes, alguns termos da mistura também são calculados por diferenças finitas, de modo que o pacote usa uma derivada híbrida em relação à composição.

