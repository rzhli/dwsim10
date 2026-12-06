# Propriedades termodinâmicas

#### Cálculo do equilíbrio de fases

No equilíbrio líquido–vapor (VLE), a fugacidade de cada componente é igual em todas as fases coexistentes :



<a id="eq:elv1"></a>

\[
f_{i}^{L}=f_{i}^{V}\tag{1}
\]


A fugacidade de um componente em uma mistura depende da temperatura, da pressão e da composição. Para relacionar $f_{i}^{V}$ a essas variáveis, define-se o coeficiente de fugacidade como



\[
\phi_{i}=\frac{f_{i}^{V}}{y_{i}P},
\]


que pode ser calculado a partir de dados PVT, normalmente obtidos de uma equação de estado. Para uma mistura de gases ideais, $\phi_{i}=1$ .

A fugacidade do componente $i$ na fase líquida está relacionada à composição dessa fase pelo coeficiente de atividade $\gamma_{i}$ , que por sua vez está relacionado a $x_{i}$ e à fugacidade no estado padrão $f_{i}^{0}$ por



\[
\gamma_{i}=\frac{f_{i}^{L}}{x_{i}f_{i}^{0}}.
\]


A fugacidade no estado padrão $f_{i}^{0}$ é a fugacidade do componente puro $i$ na temperatura do sistema e em uma pressão e composição de referência. No DWSIM, a fugacidade no estado padrão de cada componente é tomada como a do líquido puro na temperatura e na pressão do sistema (convenção de Lewis–Randall).

Se uma equação de estado for usada para calcular os equilíbrios, a fugacidade do $i$ -ésimo componente na fase líquida é calculada por



\[
\phi_{i}=\frac{f_{i}^{L}}{x_{i}P},
\]


com o coeficiente de fugacidade $\phi_{i}$ calculado pela EOS, assim como é calculado para o mesmo componente na fase vapor.

O coeficiente de fugacidade do $i$ -ésimo componente, tanto na fase líquida quanto na fase vapor, é obtido da mesma equação de estado pelas seguintes expressões


\[
\begin{eqnarray}
RT\ln\phi_{i}^{L} & = & \intop_{V^{L}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{L},
\end{eqnarray}
\]


\[
RT\ln\phi_{i}^{V}=\intop_{V^{V}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{V},
\]


onde o fator de compressibilidade $Z$ é dado por



\[
Z^{L}=\frac{PV^{L}}{RT}
\]


\[
Z^{V}=\frac{PV^{V}}{RT}
\]


##### Modelos de cálculo do coeficiente de fugacidade

###### *Equação de estado de Peng-Robinson* {#equação-de-estado-de-peng-robinson-.unnumbered}

A equação de Peng–Robinson (PR) é uma equação de estado cúbica que relaciona temperatura, pressão e volume molar para componentes puros e misturas. As equações de estado cúbicas são os modelos mais simples capazes de representar as fases líquida e vapor simultaneamente. A EOS PR é escrita como


<a id="eq:PR"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)+b(V-b)}\tag{2}
\]








onde

$P$ pressão

$R$ constante universal dos gases

$v$ volume molar

$b$ parâmetro de covolume (relacionado ao tamanho molecular)

$a$ parâmetro de atração (relacionado às forças intermoleculares)



Para substâncias puras, os parâmetros $a$ e $b$ são dados por:



\[
a(T)=[1+(0.37464+1.54226\omega-0.26992\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.07780(RT_{c})/P_{c}
\]








onde

$\omega$ fator acêntrico

$T_{c}$ temperatura crítica

$P_{c}$ pressão crítica

$T_{r}$ temperatura reduzida, $T/Tc$



Para misturas, a Equação[2](#eq:PR) é aplicada com os parâmetros médios da mistura $a_{m}$ e $b_{m}$ , calculados pelas regras de mistura de um fluido de van der Waals:



<a id="eq:mixrule1"></a>

\[
a_{m}=\sum_{i}\sum_{j}x_{i}x_{j}\sqrt{(a_{i}a_{j})}(1-k_{ij})\tag{3}
\]




<a id="eq:mixrule2"></a>

\[
b_{m}=\sum_{i}x_{i}b_{i}\tag{4}
\]








onde

$x_{i,j}$ fração molar do componente $i$ ou $j$ na fase (líquida ou vapor)

$a_{i,j}$ constante $a$ do componente $i$ ou $j$

$b_{i,j}$ constante $b$ do componente $i$ ou $j$

$k_{ij}$ parâmetro de interação binária para o par $i$ – $j$ (ajustado a dados experimentais de VLE)



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Os parâmetros de interação binária usados pelo DWSIM são carregados de um banco de dados (arquivo) e podem ser modificados na janela de configuração do Pacote de Propriedades (Property Package*).</span> |
> |:---|:--:|

O coeficiente de fugacidade obtido pela EOS de Peng–Robinson é dado por



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{2\sqrt{2}B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+2,414B}{Z-0,414B}\right),
\]


onde $Z$ é o fator de compressibilidade da fase (líquida ou vapor), obtido pela resolução do polinômio cúbico derivado da Equação [2](#eq:PR),



<a id="eq:PR_Z"></a>

\[
Z^{3}-(1-B)Z^{2}+(A-3B^{2}-2B)Z-(AB-B^{2}-2B)=0,\tag{5}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


###### *Equação de estado de Peng-Robinson (1978)* {#equação-de-estado-de-peng-robinson-1978-.unnumbered}

A versão de 1978 da EOS PR introduz uma modificação no termo $a$ :

Se $\omega_{i}\leq0.491$ :



\[
c_{i}=0.37464+1.5422\omega_{i}-0.26992\omega_{i}^{2}
\]


Caso contrário:



\[
c_{i}=0.379642+1.48503\omega_{i}-0.164423\omega{}_{i}^{2}+0.016666\omega_{i}^{3}
\]




\[
a_{i}=[1+c_{i}(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]


###### *Equação de estado de Soave-Redlich-Kwong* {#equação-de-estado-de-soave-redlich-kwong-.unnumbered}

A equação de Soave-Redlich-Kwong também é uma equação de estado cúbica no volume,



<a id="eq:SRK"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)},\tag{6}
\]


Os parâmetros $a$ e $b$ são dados por:



\[
a(T)=[1+(0.48+1.574\omega-0.176\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.42747(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.08664(RT_{c})/P_{c}
\]


As equações [3](#eq:mixrule1) e [4](#eq:mixrule2) são usadas para calcular os parâmetros da mistura. A fugacidade é calculada por



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+B}{Z}\right)
\]


O fator de compressibilidade da fase $Z$ é obtido da equação [6](#eq:SRK),



<a id="eq:SRK_Z"></a>

\[
Z^{3}-Z^{2}+(A-B-B^{2})Z-AB=0,\tag{7}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


As equações [5](#eq:PR_Z) e [7](#eq:SRK_Z), em condições de baixa temperatura e pressão, podem fornecer três raízes para $Z$ . Nesse caso, se as propriedades do líquido estiverem sendo calculadas, usa-se a menor raiz. Se a fase for vapor, usa-se a maior raiz. A raiz restante não tem significado físico; em altas temperaturas e pressões (condições acima do ponto pseudocrítico), as equações [5](#eq:PR_Z) e [7](#eq:SRK_Z) fornecem apenas uma raiz real.

###### *Peng-Robinson com translação de volume* {#peng-robinson-com-translação-de-volume-.unnumbered}

A translação de volume corrige a conhecida deficiência das equações de estado cúbicas de dois parâmetros: a previsão imprecisa dos volumes molares do líquido. Uma constante específica de cada componente é subtraída do volume molar calculado pela EOS:



\[
v=v^{EOS}-c,
\]


onde $v=$ volume molar corrigido, $v^{EOS}=$ volume calculado pela EOS, e $c=$ constante específica do componente. Esse deslocamento de volume equivale a introduzir um terceiro parâmetro na EOS, mas tem a importante propriedade de manter inalteradas as condições de equilíbrio de fases (igualdades de fugacidade).

Também se mostra que o VLE multicomponente não se altera quando o termo de deslocamento de volume *c* é introduzido como uma média ponderada pelas frações molares,



\[
v_{L}=v_{L}^{EOS}-\sum x_{i}c_{i}
\]


A translação de volume pode ser aplicada a qualquer equação de estado cúbica de dois parâmetros, e reduz substancialmente os erros de previsão da densidade do líquido inerentes a todos esses modelos .

###### *Peng-Robinson-Stryjek-Vera* {#peng-robinson-stryjek-vera-.unnumbered}







PRSV1



Uma modificação no termo de atração da equação de estado de Peng-Robinson, publicada por Stryjek e Vera em 1986 (PRSV), melhorou significativamente a precisão do modelo ao introduzir um parâmetro ajustável de componente puro e ao modificar o ajuste polinomial do fator acêntrico.

A modificação é:



\[
\kappa=\kappa_{0}+\kappa_{1}\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


onde $\kappa_{1}$ é um parâmetro ajustável de componente puro. Stryjek e Vera publicaram parâmetros de componente puro para muitos compostos de interesse industrial no seu artigo original.







PRSV2



Uma modificação posterior, publicada em 1986 (PRSV2) , melhorou ainda mais a precisão do modelo ao introduzir dois parâmetros adicionais de componente puro na modificação anterior do termo de atração.

A modificação é:



\[
\kappa=\kappa_{0}+\left[\kappa_{1}+\kappa_{2}\left(\kappa_{3}-T_{r}\right)\left(1-T_{r}^{0}.5\right)\right]\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


onde $\kappa_{1}$ , $\kappa_{2}$ e $\kappa_{3}$ são parâmetros ajustáveis de componente puro.

O PRSV2 é particularmente vantajoso para cálculos de VLE. Embora o PRSV1 ofereça uma vantagem sobre o modelo de Peng-Robinson na descrição do comportamento termodinâmico, em geral ele ainda não é preciso o suficiente para cálculos de equilíbrio de fases. O comportamento altamente não linear dos métodos de cálculo de equilíbrio de fases tende a amplificar erros que, de outra forma, seriam aceitavelmente pequenos. Por isso, recomenda-se usar o PRSV2 nos cálculos de equilíbrio quando esses modelos forem aplicados a um projeto. No entanto, uma vez determinado o estado de equilíbrio, os valores termodinâmicos específicos de cada fase no equilíbrio podem ser determinados por um de vários modelos mais simples, com um grau razoável de precisão.

##### Modelos de Chao-Seader e Grayson-Streed

Chao-Seader () e Grayson-Streed () são modelos semiempíricos mais antigos. A correlação de Grayson-Streed é uma extensão do método de Chao-Seader com aplicabilidade especial ao hidrogênio. No DWSIM, apenas os valores de equilíbrio produzidos por essas correlações são usados nos cálculos. O método de Lee-Kesler é usado para determinar a entalpia e a entropia das fases líquida e vapor.

###### *Chao Seader* {#chao-seader-.unnumbered}

Este método é aplicável a sistemas de hidrocarbonetos pesados em pressões abaixo de 10 342 kPa (1 500 psia) e temperaturas entre -18 °C e 260 °C.

###### *Grayson Streed* {#grayson-streed-.unnumbered}

Recomendado para simular sistemas de hidrocarbonetos pesados com alto teor de hidrogênio.

##### Modelos de cálculo do coeficiente de atividade da fase líquida

O coeficiente de atividade $\gamma_{i}$ quantifica o desvio do componente $i$ na fase líquida em relação ao comportamento de solução ideal (lei de Raoult). Em uma solução ideal, a entalpia de mistura é zero e todas as interações intermoleculares são idênticas; o coeficiente de atividade é igual a um para todos os componentes. As misturas não ideais exigem $\gamma_{i}\neq1$ para corrigir a concentração efetiva. O coeficiente de atividade é definido formalmente como



\[
\gamma_{i}=[\frac{\partial(nG^{E}/RT)}{\partial n{}_{i}}]_{P,T,n_{j\neq i}}
\]


onde $G^{E}$ representa a energia de Gibbs em excesso da solução líquida, que é uma medida de quanto a solução se afasta do comportamento ideal. Para uma solução ideal, $\gamma_{i}$ = 1. As expressões para $G^{E}/RT$ fornecem os valores dos coeficientes de atividade.

###### *Modelos UNIQUAC e UNIFAC* {#modelos-uniquac-e-unifac-.unnumbered}

O modelo UNIQUAC (Universal Quasi-Chemical) expressa a energia de Gibbs em excesso adimensional $g\equiv G^{E}/RT$ como a soma de duas contribuições: um termo combinatorial $g^{C}$ , que leva em conta as diferenças de tamanho e de forma das moléculas, e um termo residual $g^{R}$ , que leva em conta as interações energéticas entre as moléculas:



\[
g\equiv g^{C}+g^{R}
\]


A função $g^{C}$ contém apenas parâmetros das espécies puras, enquanto a função $g^{R}$ incorpora dois parâmetros binários para cada par de moléculas. Para um sistema multicomponente,


\[
g^{C}=\sum_{i}x_{i}\ln\phi_{i}/x_{i}+5\sum_{i}q_{i}x_{i}\ln\theta_{i}/\phi_{i}
\]


e



\[
g^{R}=-\sum_{i}q_{i}x_{i}\ln(\sum_{j}\theta_{j}\tau_{j}i)
\]


onde



\[
\phi_{i}\equiv(x_{i}r_{i})/(\sum_{j}x_{j}r_{j})
\]


e



\[
\theta_{i}\equiv(x_{i}q_{i})/(\sum_{j}x_{j}q_{j})
\]


O subscrito $i$ indica a espécie, e $j$ é um índice que representa todas as espécies, incluindo $i$ . Todas as somas são feitas sobre todas as espécies. Observe que $\tau_{ij}\neq\tau_{ji}$ . Quando $i=j$ , $\tau_{ii}=\tau_{jj}=1$ . Nessas equações, $r_{i}$ (um volume molecular relativo) e $q_{i}$ (uma área superficial molecular relativa) são parâmetros das espécies puras. A influência da temperatura em $g$ entra por meio dos parâmetros $\tau_{ij}$ , que dependem da temperatura:



\[
\tau_{ij}=\exp(u_{ij}-u_{jj})/RT
\]


Dessa forma, os parâmetros do UNIQUAC são valores de $(u_{ij}-u_{jj})$ .

Uma expressão para $\gamma_{i}$ é obtida pela aplicação da seguinte relação:



<a id="eq:gamaiuniquac"></a>

\[
\ln\gamma_{i}=\left[\partial(nG^{E}/RT)/\partial n_{i}\right]{}_{(P,T,n_{j\neq i})}\tag{8}
\]


O resultado é representado pelas seguintes equações:



\[
\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}
\]




<a id="eq:gic"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})\tag{9}
\]




<a id="eq:ric"></a>

\[
\ln\gamma_{i}^{R}=q_{i}(1-\ln s_{i}-\sum_{j}\theta_{j}\tau_{ij}/s_{j})\tag{10}
\]


onde



<a id="eq:ji"></a><a id="eq:li"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}/(\sum_{j}r_{j}x_{j})\tag{11}\\
L=q_{i}/(\sum_{j}q_{j}x_{j})\tag{12}
\end{eqnarray}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]


Novamente, o subscrito $i$ identifica as espécies, e $j$ e $l$ são índices que representam todas as espécies, incluindo $i$ . Todas as somas são feitas sobre todas as espécies, e $\tau_{ij}=1$ para $i=j$ . Os valores dos parâmetros $(u_{ij}-u_{jj})$ são obtidos por regressão de dados binários de VLE/LLE.

O método UNIFAC para a estimativa de coeficientes de atividade se baseia no conceito de que uma mistura líquida pode ser considerada uma solução das unidades estruturais que formam as suas moléculas. Essas unidades estruturais são chamadas de subgrupos. A maior vantagem desse método é que um número relativamente pequeno de subgrupos pode ser combinado para formar um número muito grande de moléculas.

Os coeficientes de atividade dependem não apenas das propriedades dos subgrupos, mas também das interações entre esses grupos. Os subgrupos semelhantes são relacionados a um grupo principal, como “CH2”, “OH”, “ACH” etc.; a identificação dos grupos principais é apenas descritiva. Todos os subgrupos que pertencem ao mesmo grupo principal são considerados idênticos com relação à interação entre grupos. Consequentemente, os parâmetros que caracterizam as interações entre os grupos são identificados por pares de grupos principais.

O método UNIFAC se baseia na equação UNIQUAC, em que os coeficientes de atividade são dados pela equação [8](#eq:gamaiuniquac). Quando são aplicadas a uma solução de grupos, as equações [9](#eq:gic) e [10](#eq:ric) são escritas na forma:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




\[
\ln\gamma_{i}^{R}=q_{i}(1-\sum_{k}(\theta_{k}\beta_{ik}/s_{k})-e_{ki}ln\beta_{ik}/s_{k})
\]


Os parâmetros $J_{i}$ e $L_{i}$ ainda são dados pelas eqs. [11](#eq:ji) e [12](#eq:li). Além disso, aplicam-se as seguintes definições:


\[
r_{i}=\sum_{k}\nu_{k}^{(i)}R_{k}
\]




\[
q_{i}=\sum_{k}\nu_{k}^{(i)}Q_{k}
\]




\[
e_{ki}=(\nu_{k}^{(i)}Q_{k})/q_{i}
\]




\[
\beta_{ik}=\sum_{m}e_{mk}\tau_{mk}
\]




\[
\theta_{k}=(\sum_{i}x_{i}q_{i}e_{ki})/(\sum_{i}x_{j}q_{j})
\]




\[
s_{k}=\sum_{m}\theta_{m}\tau_{mk}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]




\[
\tau_{mk}=\exp(-a_{mk})/T
\]


O subscrito $i$ identifica as espécies, e $j$ é um índice que percorre todas as espécies. O subscrito $k$ identifica os subgrupos, e $m$ é um índice que percorre todos os subgrupos. O parâmetro $\nu_{k}^{(i)}$ é o número de subgrupos $k$ em uma molécula da espécie $i$ . Os valores dos parâmetros dos subgrupos $R_{k}$ e $Q_{k}$ e os parâmetros de interação $-a_{mk}$ são obtidos na literatura.

###### ***Modelo UNIFAC modificado (Dortmund)*** {#modelo-unifac-modificado-dortmund-.unnumbered}

O modelo UNIFAC, apesar de ser amplamente usado em diversas aplicações, tem algumas limitações que são, de certa forma, inerentes ao modelo. Algumas dessas limitações são:

1.  O UNIFAC não consegue distinguir alguns tipos de isômeros.

2.  A abordagem $\gamma-\phi$ limita o uso do UNIFAC a aplicações abaixo da faixa de pressão de 10-15 atm.

3.  A temperatura está limitada à faixa de aproximadamente 275-425 K.

4.  Os gases não condensáveis e os componentes supercríticos não estão incluídos.

5.  Os efeitos de proximidade não são levados em conta.

6.  Os parâmetros do equilíbrio líquido-líquido são diferentes dos parâmetros do equilíbrio líquido-vapor.

7.  Os polímeros não estão incluídos.

8.  Os eletrólitos não estão incluídos.

Algumas dessas limitações podem ser superadas. A insensibilidade a alguns tipos de isômeros pode ser eliminada por uma escolha cuidadosa dos grupos usados para representar as moléculas. O fato de os parâmetros do equilíbrio líquido-líquido serem diferentes dos parâmetros do equilíbrio líquido-vapor parece não ter, no momento, uma solução teórica. Uma solução é usar dados de ambos os equilíbrios para determinar os parâmetros, como em um modelo UNIFAC modificado. As limitações de pressão e de temperatura podem ser superadas se o modelo UNIFAC for usado com equações de estado, que trazem consigo as dependências da pressão e da temperatura.

Essas limitações do modelo UNIFAC original levaram vários autores a propor mudanças tanto na parte combinatorial quanto na parte residual. Para modificar a parte combinatorial, a base é a sugestão de Kikic et al. (1980), no sentido de que a correção de Staverman-Guggenheim sobre o termo original de Flory-Huggins é muito pequena e pode, na maioria dos casos, ser desprezada. Como resultado, essa correção foi removida empiricamente do modelo UNIFAC. Entre essas modificações, a proposta por Gmehling e colaboradores \[Weidlich e Gmehling, 1986; Weidlich e Gmehling, 1987; Gmehling et al., 1993\], conhecida como modelo UNIFAC-Dortmund, é uma das mais promissoras. Nesse modelo, a parte combinatorial do UNIFAC original é substituída por:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




<a id="eq:ji2"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}^{3/4}/(\sum_{j}r_{j}^{3/4}x_{j})\tag{13}
\end{eqnarray}
\]


onde as demais grandezas são definidas da mesma forma que no UNIFAC original. Assim, a correção de Staverman-Guggenheim é retirada empiricamente do modelo. É importante notar que, no modelo UNIFAC-Dortmund, as grandezas $R_{k}$ e $Q_{k}$ não são mais calculadas a partir do volume e da área superficial de van der Waals, como proposto por Bondi (1968), mas são parâmetros ajustáveis adicionais do modelo.

A parte residual ainda é dada pela solução de grupos, exatamente como no UNIFAC original, mas agora os parâmetros de interação de grupos são considerados dependentes da temperatura, de acordo com:



\[
\tau_{mk}=\exp(-a_{mk}^{(0)}+a_{mk}^{(1)}T+a_{mk}^{(2)}T^{2})/T
\]


Esses parâmetros devem ser estimados a partir de dados experimentais de equilíbrio de fases. Gmehling et al. (1993) apresentaram uma matriz de parâmetros para 45 grupos principais, ajustados com dados de equilíbrio líquido-vapor, entalpias de excesso, coeficientes de atividade em diluição infinita e equilíbrio líquido-líquido. entalpia e entropia do líquido e do vapor.

###### *Modelo UNIFAC modificado (NIST)* {#modelo-unifac-modificado-nist-.unnumbered}

Este modelo é semelhante ao UNIFAC modificado (Dortmund), com novos parâmetros do UNIFAC modificado publicados para 89 grupos principais e 984 interações grupo–grupo, obtidos com dados de equilíbrio de fases avaliados criticamente, incluindo dados de equilíbrio líquido–vapor (VLE), equilíbrio líquido–líquido (LLE), equilíbrio sólido–líquido (SLE), entalpia de excesso (HE), coeficiente de atividade em diluição infinita (AINF) e capacidade calorífica de excesso (CPE). Uma nova estrutura algorítmica para a avaliação da qualidade de dados de equilíbrio de fases foi aplicada para qualificar a consistência dos dados e descartar possíveis dados errôneos. Observa-se uma melhoria substancial em relação às versões anteriores do UNIFAC, porque foram incluídos dados experimentais de publicações recentes e foi feita uma ponderação adequada, baseada em um procedimento de avaliação da qualidade. Foram identificados os sistemas que exigem uma verificação adicional dos dados de equilíbrio de fases, nos quais o número de pontos experimentais disponíveis é insuficiente ou os dados existentes são conflitantes.

###### *Modelo NRTL* {#modelo-nrtl-.unnumbered}

Wilson (1964) apresentou um modelo que relaciona $g^{E}$ à fração molar, baseado principalmente em considerações moleculares, usando o conceito de composição local. Basicamente, o conceito de composição local afirma que a composição do sistema na vizinhança de uma dada molécula não é igual à composição global do sistema, por causa das forças intermoleculares.

A equação de Wilson fornece uma boa representação da energia livre de Gibbs em excesso para uma variedade de misturas, e é particularmente útil em soluções de compostos polares ou com tendência à associação em solventes apolares, onde a equação de Van Laar ou a de Margules não são suficientes. A equação de Wilson tem a vantagem de ser facilmente estendida a soluções multicomponentes, mas tem duas desvantagens: a primeira, a menos importante, é que as equações não são aplicáveis a sistemas em que os logaritmos dos coeficientes de atividade, quando representados em função de *x*, apresentam um máximo ou um mínimo. No entanto, esses sistemas não são comuns. A segunda, um pouco mais séria, é que o modelo de Wilson não é capaz de prever miscibilidade limitada, ou seja, ele não é útil para cálculos de LLE.

Renon e Prausnitz desenvolveram a equação *NRTL* *(Non-Random, Two-Liquid)* com base no conceito de composição local, mas, ao contrário do modelo de Wilson, o modelo NRTL é aplicável a sistemas de miscibilidade parcial. A equação do modelo é:



\[
\ln\gamma_{i}=\frac{\underset{j=1}{\overset{n}{\sum}}\tau_{ji}x_{j}G_{ji}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{ki}}+\underset{j=1}{\overset{n}{\sum}}\frac{x_{j}G_{ij}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\left(\tau_{ij}-\frac{\underset{m=1}{\overset{n}{\sum}}\tau_{mj}x_{m}G_{mj}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\right),
\]




\[
G_{ij}=exp(-\tau_{ij}\alpha_{ij}),
\]




\[
\tau_{ij}=a_{ij}/RT,
\]


\
onde







$\gamma_{i}$ Coeficiente de atividade do componente *i*

$x_{i}$ Fração molar do componente *i*

$a_{ij}$ Parâmetro de interação entre *i-j* $(a_{ij}\neq a_{ji})$ (cal/mol)

$T$ Temperatura (K)

$\alpha_{ij}$ parâmetro de não aleatoriedade para o par *i-j* $(\alpha_{ij}=\alpha_{ji})$



O significado de $G_{ij}$ é semelhante ao de $\Lambda_{ij}$ da equação de Wilson, isto é, eles são parâmetros energéticos característicos da interação *ij*. O parâmetro está relacionado à não aleatoriedade da mistura, isto é, ao fato de os componentes da mistura não estarem distribuídos aleatoriamente, mas seguirem um padrão ditado pela composição local. Quando ele é zero, a mistura é completamente aleatória, e a equação se reduz à equação de Margules de dois sufixos.

Para sistemas ideais ou moderadamente ideais, o modelo NRTL não oferece muita vantagem sobre as equações de Van Laar e de Margules de três sufixos, mas, para sistemas fortemente não ideais, essa equação pode fornecer uma boa representação dos dados experimentais, embora sejam necessários dados de boa qualidade para estimar os três parâmetros exigidos.

#### Entalpia, entropia e capacidades caloríficas

###### *Peng-Robinson, Soave-Redlich-Kwong* {#peng-robinson-soave-redlich-kwong-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Os valores de $H^{id}$ são calculados a partir da capacidade calorífica do gás ideal. Para misturas, usa-se uma média molar.*</span> <span class="sans-serif">*O valor calculado pela EOS é o da fase, independentemente do número de componentes presentes na mistura.*</span> |
> |:---|:--:|

Para as equações de estado cúbicas, a entalpia, a entropia e as capacidades caloríficas são calculadas por meio de *funções de afastamento*, que quantificam a diferença entre a propriedade do fluido real e a da mistura de gás ideal correspondente na mesma temperatura e composição. As funções de afastamento são definidas como ,



\[
\frac{H-H^{id}}{RT}=X;\:\frac{S-S^{id}}{R}=Y
\]


os valores de $X$ e $Y$ são calculados pelas EOS PR e SRK, de acordo com a tabela [1](#tab:Entalpia/Entropia-por-equações):\



<a id="tab:Entalpia/Entropia-por-equações"></a>



|  |  |  |
|:--:|:--:|:--:|
|  | <span class="roman">$\frac{H-H^{id}}{RT}$</span> | $\frac{S-S^{id}}{R}$ |
| PR | $Z-1-\frac{1}{2^{1,5}bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{2^{1,5}bRT}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | <span class="roman">$\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$</span> | $\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$ |
| SRK | $Z-1-\frac{1}{bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{B}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | $\times\ln\left[1+\frac{b}{V}\right]$ | $\times\ln\left[1+\frac{B}{Z}\right]$ |

Tabela 1: Cálculo da entalpia/entropia com uma EOS



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*No DWSIM, $P_{o}$ = 1 atm.*</span> |
> |:---|:--:|

As capacidades caloríficas são obtidas diretamente da EOS, por meio das seguintes relações termodinâmicas:



\[
C_{p}-C_{p}^{id}=T\intop_{\infty}^{V}\left(\frac{\partial^{2}P}{\partial T^{2}}\right)dV-\frac{T(\partial P/\partial T)_{V}^{2}}{(\partial P/\partial V)_{T}}-R
\]




\[
C_{p}-C_{v}=-T\frac{\left(\frac{\partial P}{\partial T}\right)_{V}^{2}}{\left(\frac{\partial P}{\partial V}\right)_{T}}
\]


###### *Lee-Kesler* {#lee-kesler-.unnumbered}

As entalpias, as entropias e as capacidades caloríficas são calculadas pelo modelo de Lee-Kesler por meio das seguintes equações:



<a id="eq:LKH"></a>

\[
\frac{H-H^{id}}{RT_{c}}=T_{r}\left(Z-1-\frac{b_{2}+2b_{3}/T_{r}+3b_{4}/T_{r}^{2}}{T_{r}V_{r}}-\frac{c_{2}-3c_{3}/T_{r}^{2}}{2T_{r}V_{r}^{2}}+\frac{d_{2}}{5T_{r}V_{r}^{2}}+3E\right)\tag{14}
\]




\[
\frac{S-S^{id}}{R}+\ln\left(\frac{P}{P_{0}}\right)=\ln Z-\frac{b_{2}+b_{3}/T_{r}^{2}+2b_{4}/T_{r}^{3}}{V_{r}}-\frac{c_{1}-2c_{3}/T_{r}^{3}}{2V_{r}^{2}}+\frac{d_{1}}{5V_{r}^{5}}+2E
\]




\[
\frac{C_{v}-C_{v}^{id}}{R}=\frac{2\left(b_{3}+3b_{4}/T_{r}\right)}{T_{r}^{2}V_{r}}-\frac{3c_{3}}{T_{r}^{3}V_{r}^{2}}-6E
\]




\[
\frac{C_{p}-C_{p}^{id}}{R}=\frac{C_{v}-C_{v}^{id}}{R}-1-T_{r}\frac{\left(\frac{\partial P_{r}}{\partial T_{r}^{}}\right)_{V_{r}}^{2}}{\left(\frac{\partial P_{r}}{\partial V_{r}}\right)_{T_{r}}}
\]




\[
E=\frac{c_{4}}{2T_{r}^{3}\gamma}\left[\beta+1-\left(\beta+1+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)\right]
\]


> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*É necessário um método iterativo para calcular $V_{r}$ . O usuário deve sempre observar os valores gerados pelo DWSIM para detectar eventuais problemas nos fatores de compressibilidade gerados pelo modelo de Lee-Kesler.*</span> |
> |:---|:--:|



\[
Z=\frac{P_{r}V_{r}}{T_{r}}=1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)
\]




\[
B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}
\]




\[
C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}
\]




\[
D=d_{1}+d_{2}/T_{r}
\]


Cada propriedade deve ser calculada com base em dois fluidos além do fluido principal, um simples e outro de referência. Por exemplo, para o fator de compressibilidade,



\[
Z=Z^{(0)}+\frac{\omega}{\omega^{(r)}}\left(Z^{(r)}-Z^{(0)}\right),
\]


onde o sobrescrito $(0)$ se refere ao fluido simples, enquanto o sobrescrito $(r)$ se refere ao fluido de referência. Dessa forma, o cálculo de propriedades pelo modelo de Lee-Kesler deve seguir a sequência abaixo (exemplo do cálculo da entalpia):

1.  $V_{r}$ e $Z^{(0)}$ são calculados para o fluido simples nos valores de $T_{r}$ e $P_{r}$ do fluido. Com a equação [14](#eq:LKH) e as constantes do fluido simples, como mostra a tabela [2](#tab:Constantes-para-o), calcula-se $(H-H^{0})/RT_{c}$ . Esse termo é $\left[(H-H^{0})/RT_{c}\right]^{(0)}$ . Nesse cálculo, $Z$ na equação [14](#eq:LKH) é $Z^{(0)}$ .

2.  A etapa 1 é repetida com os mesmos $T_{r}$ e $P_{r}$ , mas com as constantes do fluido de referência, como mostra a tabela [2](#tab:Constantes-para-o). Com esses valores, a equação [14](#eq:LKH) permite calcular $\left[(H-H^{0})/RT_{c}\right]^{(r)}$ . Nessa etapa, $Z$ na equação [14](#eq:LKH) é $Z^{(r)}$ .

3.  Por fim, determina-se a entalpia residual do fluido de interesse por



\[
\begin{eqnarray}
\left[(H-H^{0})/RT_{c}\right] & = & \left[(H-H^{0})/RT_{c}\right]^{(0)}+ \\
 &  & \frac{\omega}{\omega^{(r)}}\left(\left[(H-H^{0})/RT_{c}\right]^{(r)}-\left[(H-H^{0})/RT_{c}\right]^{(0)}\right),
\end{eqnarray}
\]


onde $\omega^{(r)}=0,3978$ .\



<a id="tab:Constantes-para-o"></a>



|                       |                |                      |
|:---------------------:|:--------------:|:--------------------:|
|       Constante       | Fluido simples | Fluido de referência |
|       $b_{1}$       |   0.1181193    |      0.2026579       |
|       $b_{2}$       |    0.265728    |       0.331511       |
|       $b_{3}$       |    0.154790    |       0.027655       |
|       $b_{4}$       |    0.030323    |       0.203488       |
|       $c_{1}$       |   0.0236744    |      0.0313385       |
|       $c_{2}$       |   0.0186984    |      0.0503618       |
|       $c_{3}$       |      0.0       |       0.016901       |
|       $c_{4}$       |    0.042724    |       0.041577       |
| $d_{1}\times10^{4}$ |    0155488     |       0.48736        |
| $d_{2}\times10^{4}$ |    0.623689    |      0.0740336       |
|       $\beta$       |    0.65392     |        1.226         |
|      $\gamma$       |    0.060167    |       0.03754        |

Tabela 2: Constantes do modelo de Lee-Kesler



#### Velocidade do som

A velocidade do som em uma dada fase é calculada pelas seguintes equações:



\[
c=\sqrt{\frac{K}{\rho}},
\]








onde:

$c$ Velocidade do som (m/s)

$K$ Módulo de compressibilidade volumétrico (Pa)

$\rho$ Densidade da fase (kg/m³)



#### Coeficiente de Joule-Thomson

Em termodinâmica, o efeito Joule–Thomson (também conhecido como efeito Joule–Kelvin, efeito Kelvin–Joule ou expansão de Joule–Thomson) descreve a variação de temperatura de um gás ou de um líquido real quando ele é forçado a passar por uma válvula ou por um tampão poroso enquanto é mantido isolado, de modo que não haja troca de calor com o ambiente. Esse procedimento é chamado de processo de estrangulamento ou processo de Joule–Thomson. À temperatura ambiente, todos os gases, exceto o hidrogênio, o hélio e o neônio, se resfriam quando se expandem pelo processo de Joule–Thomson. A taxa de variação da temperatura em relação à pressão em um processo de Joule–Thomson é o coeficiente de Joule–Thomson.

O coeficiente de Joule-Thomson de uma dada fase é calculado pela seguinte definição:



\[
\mu=\left(\frac{\partial T}{\partial P}\right)_{H},
\]


O coeficiente JT é calculado rigorosamente pelas equações de estado PR e SRK, enquanto a correlação de Goldzberg é usada para todos os outros modelos,



\[
\mu=\frac{0.0048823T_{pc}\left(18/T_{pr}^{2}-1\right)}{P_{pc}C_{p}\gamma},
\]


para gases, e



\[
\mu=-\frac{1}{\rho C_{p}},
\]


para líquidos.

