# Outras propriedades

#### Ponto crítico verdadeiro

Os critérios de Gibbs para o ponto crítico verdadeiro de uma mistura de $n$ componentes podem ser expressos de várias formas, mas a mais conveniente quando se usa uma equação de estado cúbica explícita na pressão é



<a id="eq:PC1"></a>

\[
L=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n1} & \ldots & \ldots & A_{nn}
\end{array}\right|=0\tag{1}
\]




<a id="eq:PC2"></a>

\[
M=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n-1,1} & \ldots & \ldots & A_{n-1,n}\\
\frac{\partial L}{\partial n_{1}} & \ldots & \ldots & \frac{\partial L}{\partial n_{n}}
\end{array}\right|=0,\tag{2}
\]


onde



\[
A_{12}=\left(\frac{\partial^{2}A}{\partial n_{1}\partial n_{2}}\right)_{T,V}
\]


Todos os termos $A$ nas equações [1](#eq:PC1) e [2](#eq:PC2) são as derivadas segundas da energia de Helmholtz total $\underline{A}$ em relação aos mols, com $T$ e $V$ constantes. Os determinantes expressos por [1](#eq:PC1) e [2](#eq:PC2) são resolvidos simultaneamente para o volume e a temperatura críticos. A pressão crítica é então encontrada com a EOS original.

O DWSIM usa o método descrito por Heidemann e Khalil para o cálculo do ponto crítico verdadeiro com as equações de estado de *Peng-Robinson* e de *Soave-Redlich-Kwong*.

#### Tabela de consulta do envelope de fases

O DWSIM pode, opcionalmente, pré-calcular o envelope de fases de uma corrente de matéria e armazená-lo como uma tabela de consulta. Essa tabela é usada com dois objetivos: a identificação rápida da região de fases e a estimativa inicial da temperatura nos cálculos de flash baseados em entalpia e em entropia.

###### Identificação da região de fases

Dado um ponto de consulta $(T,P)$ , a tabela de consulta determina a região de fases pelo seguinte algoritmo:

1.  Se houver dados de equilíbrio sólido-líquido, interpole a temperatura solidus $T_{\mathrm{sol}}(P)$ a partir da curva SLE. Se $T<T_{\mathrm{sol}}$ , o ponto está na região Sólido. Se também houver uma curva liquidus e $T_{\mathrm{sol}}\leq T\leq T_{\mathrm{liq}}$ , a região é Sólido+Líquido.

2.  Um polígono fechado é formado pela concatenação da curva de bolha (ordenada por pressão crescente) com a curva de orvalho (invertida). Um teste de ponto em polígono por lançamento de raios determina se $(T,P)$ está dentro da região de equilíbrio líquido-vapor.

3.  Para pressões acima da pressão crítica $P_{c}$ , a linha de Widom média é interpolada na pressão de consulta. Se $T\leq T_{\mathrm{Widom}}(P)$ , o fluido é classificado como semelhante a líquido; caso contrário, como semelhante a vapor.

4.  Fora do envelope VLE, em pressões subcríticas: se $T\leq T_{c}$ , a fase é Líquido; caso contrário, é Vapor.

###### Estimativas iniciais do flash

A tabela de consulta armazena valores de entalpia $H$ e de entropia $S$ ao longo das curvas de bolha e de orvalho. Nos cálculos de flash pressão-entalpia (PH) e pressão-entropia (PS), o DWSIM interpola ao longo dessas curvas para fornecer uma estimativa inicial da temperatura $T_{0}$ , que substitui o valor padrão passado ao solver iterativo.

Para um flash PH com $(P,H)$ especificados:

- As curvas de bolha e de orvalho são percorridas em busca de segmentos em que a entalpia especificada fica entre os extremos do segmento na pressão dada.

- Se o ponto estiver entre a entalpia de bolha $H_{\mathrm{bub}}(P)$ e a entalpia de orvalho $H_{\mathrm{dew}}(P)$ , a temperatura é estimada por interpolação linear:



\[
T_{0}=T_{\mathrm{bub}}+\frac{H-H_{\mathrm{bub}}}{H_{\mathrm{dew}}-H_{\mathrm{bub}}}\left(T_{\mathrm{dew}}-T_{\mathrm{bub}}\right)
\]


- Se o ponto estiver fora da região bifásica, a temperatura da fronteira mais próxima (bolha ou orvalho) é usada como estimativa inicial.

O mesmo procedimento se aplica aos flashes PS, com os valores de entropia. Essas estimativas melhoram significativamente a convergência nas regiões supercrítica e próxima do ponto crítico, onde as estimativas iniciais padrão muitas vezes estão longe da solução.

###### Configuração

A tabela de consulta é controlada por duas propriedades da corrente de matéria:

- **GeneratePhaseEnvelopeLookup** (booleana, padrão False) - ativa ou desativa a geração da tabela de consulta. Quando ela está ativada, a tabela é construída de forma síncrona antes de cada cálculo de equilíbrio.

- **PhaseEnvelopeLookupMode** - escolhe entre*WidomOnly* (curvas de bolha, de orvalho e de Widom) e*FullEnvelope* (que inclui também as curvas de equilíbrio sólido-líquido).

A tabela é armazenada com a corrente de matéria quando a simulação é salva, de modo que não precisa ser recalculada quando a simulação é reaberta. Uma verificação da composição garante que uma tabela armazenada só é reutilizada se a composição da corrente não tiver mudado.

#### Propriedades de escoamento a frio de petróleo

##### Índice de refração

###### Procedimento API 2B5.1 {#procedimento-api-2b5.1-.unnumbered}



\[
\begin{eqnarray}
I & = & 0.02266\exp(0.0003905\times(1.8MeABP)+2.468SG-0.0005704(1.8MeABP)\times SG)\times \\
 &  & \times(1.8MeABP)^{0.0572}SG^{-0.72}
\end{eqnarray}
\]




\[
r=\left(\frac{1+2I}{1-I}\right)^{1/2}
\]


\
onde







$r$ Índice de refração

$SG$ Densidade relativa

$MeABP$ Ponto de ebulição médio (K)



##### Ponto de fulgor

###### Procedimento API 2B7.1 {#procedimento-api-2b7.1-.unnumbered}



\[
PF=\left\{ \left[0.69\times((t_{10ASTM}-273.15)\times9/5+32)-118.2\right]-32\right\} \times5/9+273.15
\]


\
onde







$PF$ Ponto de fulgor (K)

$t_{10ASTM}$ Temperatura de 10% vaporizado da ASTM D93 (K)



##### Ponto de fluidez

###### Procedimento API 2B8.1 {#procedimento-api-2b8.1-.unnumbered}



\[
PFL=\left[753+136(1-\exp(-0.15v_{100}))-572SG+0.0512v_{100}+0.139(1.8MeABP)\right]/1.8
\]


\
onde







$PFL$ Ponto de fluidez (K)

$v_{100}$ Viscosidade a 100 °F (cSt)



##### Ponto de congelamento

###### Procedimento API 2B11.1 {#procedimento-api-2b11.1-.unnumbered}



\[
PC=-2390.42+1826SG+122.49K-0.135\times1.8\times MeABP
\]


onde







$PC$ Ponto de congelamento (K)

$K$ Fator de caracterização API (API)



##### Ponto de névoa

###### Procedimento API 2B12.1 {#procedimento-api-2b12.1-.unnumbered}



\[
PN=\left[10^{(-7.41+5.49\log(1.8MeABP)-0.712\times(1.8MeABP)^{0.315}-0.133SG)}\right]/1.8
\]


onde







$PN$ Ponto de névoa (K)



##### Índice de cetano

###### Procedimento API 2B13.1 {#procedimento-api-2b13.1-.unnumbered}



\[
\begin{eqnarray}
IC & = & 415.26-7.673API+0.186\times(1.8MeABP-458.67)+3.503API\times \\
 &  & \times\log(1.8MeABP-458.67)-193.816\times\log(1.8MeABP-458.67)
\end{eqnarray}
\]


onde







$IC$ Índice de cetano

$API$ Grau API do óleo



#### Curvas de destilação e propriedades de derivados de petróleo {#sec:distillation-curves}

O utilitário Curvas de Destilação (*Distillation Curves*) informa as curvas de destilação de qualquer corrente de matéria (componentes reais, pseudocomponentes ou ambos) junto com as propriedades de produto que uma verificação de pool exige: ponto de fulgor, massas específicas, viscosidades, pontos de escoamento a frio e índice de cetano. Ele se destina aos produtos das torres de destilação atmosférica e a vácuo, em que cada corte tem de ser verificado em relação ao pool para o qual vai (nafta, querosene de aviação, diesel, gasóleo).

###### Onde encontrar

Na interface do Windows, abra-o em **Utilitários \> Curvas de Destilação** (*Utilities \> Distillation Curves*) ou anexe-o a uma corrente por meio de **Utilitários \> Adicionar Utilitário** (*Utilities \> Add Utility*), escolhendo Corrente de Matéria (*Material Stream*) e Curvas de Destilação. Na interface multiplataforma, use **Utilitários \> Curvas de Destilação...** ou a aba Utilitários do editor da corrente. A janela tem os dados de entrada à esquerda e as curvas (gráfico e tabela) e as propriedades de produto à direita; **Copiar dados** (*Copy data*) coloca as tabelas na área de transferência.

###### Configurações

- **Usar somente a fase líquida (*Liquid phase only*):** calcula as curvas da fase líquida da corrente em vez da corrente inteira.

- **Base da TBP (*TBP basis*):** percentual destilado em volume de líquido (padrão), em massa ou em mols para a curva TBP. As curvas D86, D1160 e EFV são sempre em volume de líquido e a curva D2887 em massa, como os seus métodos de ensaio as definem.

- **Percentuais destilados (*Percents distilled*):** os pontos a informar, separados por vírgulas, de 0 (ponto inicial de ebulição) a 100 (ponto final de ebulição). O padrão é 0, 5, 10, 30, 50, 70, 90, 95 e 100.

- **Pressão da D1160 (*D1160 pressure*):** a pressão da curva D1160 (10 mmHg por padrão).

- **Pressão e método da EFV (*EFV pressure and method*):** a pressão da curva de vaporização de flash de equilíbrio, e se ela vem de cálculos de flash ou da correlação de Riazi-Daubert.

##### Curva TBP a partir da composição da corrente

A curva de ponto de ebulição verdadeiro é construída a partir dos próprios componentes. Os componentes são ordenados pelo ponto de ebulição normal $T_{b,i}$; cada um ocupa a sua fração da corrente na base escolhida e ferve no seu ponto de ebulição normal no meio dessa fração. Em base de volume de líquido, a fração do componente $i$ é


\[
v_{i}=\frac{x_{i}M_{i}/\rho_{i}^{60}}{\sum_{k}x_{k}M_{k}/\rho_{k}^{60}}
\]


em que $\rho_{i}^{60}$ é a massa específica padrão do líquido do componente a 60°F (a partir da sua densidade relativa, para um pseudocomponente). Com a fração acumulada $V_{i}=\sum_{k\le i}v_{k}$, o componente $i$ dá o ponto $\left(100\,(V_{i}-v_{i}/2),\;T_{b,i}\right)$, e a curva passa por esses pontos por interpolação cúbica monotônica (Fritsch-Carlson), extrapolada linearmente até 0 e 100 %. Os traços de componentes que caem no mesmo percentual são unidos em um único ponto. Se a fração de um componente é muito menor que a do seu vizinho, ele definiria sozinho o final da curva: a curva iria do ponto do vizinho até o ponto de ebulição do traço ao longo de metade da fração do vizinho, e um componente pesado com fração molar de $10^{-15}$ deslocaria o ponto de 95 % em vários graus. Partindo do componente com a maior fração para fora, se a meia fração $h_{i}$ de um ponto é menor que um décimo da meia fração $h_{a}$ do seu vizinho interno, esse ponto é puxado em direção à temperatura $T_{ref}$ da reta que passa pelos dois pontos internos a ele,


\[
T_{i}=T_{ref}+\left(\frac{h_{i}}{0.1\,h_{a}}\right)^{2}\left(T_{b,i}-T_{ref}\right)
\]


de modo que um traço sai da curva à medida que desaparece da corrente, e um ponto da curva usado como especificação secundária de uma coluna varia suavemente com as variáveis da coluna. Uma corrente cortada de um ensaio com vários pseudocomponentes devolve a curva TBP do ensaio; uma corrente com poucos componentes dá uma curva grosseira.

##### ASTM D86

A curva D86 vem da curva TBP pelo procedimento API 3A1.1 aplicado ao contrário. Os pontos de 50 % se relacionam por


\[
T_{50}^{TBP}=0.87180\,\left(T_{50}^{D86}\right)^{1.0258}
\]


(temperaturas em °F), e cada segmento da curva por $\Delta T^{TBP}=A\,\left(\Delta T^{D86}\right)^{B}$, com os coeficientes da Tabela [1](#tab:d86-tbp). A inversão da lei de potência dá os segmentos da D86. O procedimento termina em 95 %: seu último segmento é 90–95 %, então ele é aplicado ao ponto de 95 % da TBP, e a curva D86 além de 95 % é extrapolada com a inclinação desse segmento. A correlação EFV de Riazi-Daubert, que trabalha com os pontos da D86 até 100 %, usa o ponto final extrapolado. Um segmento da D86 nunca é mais largo que o seu segmento da TBP: além desse ponto, a lei de potência invertida diverge (alguns componentes leves em uma retirada lateral colocam o ponto inicial de ebulição da TBP muito abaixo do seu ponto de 10 %), então cada segmento da D86 é limitado ao segmento da TBP de onde vem.



<a id="tab:d86-tbp"></a>



| Segmento (vol %) |  $A$  |  $B$  |
|:-----------------|:-------:|:-------:|
| 95–90            | 0.11798 | 1.6606  |
| 90–70            | 3.0419  | 0.75497 |
| 70–50            | 2.5282  | 0.82002 |
| 50–30            | 3.0305  | 0.80076 |
| 30–10            | 4.9004  | 0.71644 |
| 10–0             | 7.4012  | 0.60244 |

Tabela 1: Coeficientes do procedimento API 3A1.1



##### ASTM D2887 (destilação simulada)

A curva D2887 (percentual em massa) vem da curva TBP pelo procedimento API 3A3.1 aplicado ao contrário: os pontos de 50 % são iguais, e cada segmento segue $\Delta T^{TBP}=C\,\left(\Delta T^{SD}\right)^{D}$ com os coeficientes da Tabela [2](#tab:sd-tbp).



<a id="tab:sd-tbp"></a>



| Segmento (%) |  $C$   | $D$  |
|:-------------|:--------:|:------:|
| 100–95       | 0.02172  | 1.9733 |
| 95–90        | 0.97476  | 0.8723 |
| 90–70        | 0.31531  | 1.2938 |
| 70–50        | 0.19861  | 1.3975 |
| 50–30        | 0.05342  | 1.6988 |
| 30–10        | 0.011903 | 2.0253 |
| 10–5         | 0.15779  | 1.4296 |

Tabela 2: Coeficientes do procedimento API 3A3.1



##### ASTM D1160

A curva D1160 é uma destilação a vácuo. A curva TBP é primeiro levada a 10 mmHg com a relação de pressão de vapor de Maxwell-Bonnell (procedimento API 5A1.19), e a curva D1160 a 10 mmHg decorre da relação de Edmister-Okamoto da figura API 3A2.1: os pontos de 50 % são iguais, os segmentos acima de 50 % são iguais, e os segmentos abaixo de 50 % seguem as curvas digitalizadas da figura. Uma pressão diferente de 10 mmHg é alcançada novamente por Maxwell-Bonnell.

##### Vaporização de flash de equilíbrio (EFV)

São oferecidos dois métodos:

- **Flash:** cada ponto da EFV é a temperatura em que o vapor contém a fração dada do volume de líquido padrão da corrente, na pressão da EFV. A temperatura é encontrada entre os pontos de bolha e de orvalho pelo método de Illinois, com um cálculo de flash do pacote de propriedades a cada passo.

- **Correlação de Riazi-Daubert:** cada ponto da EFV vem do ponto da D86 no mesmo percentual e da densidade relativa ,


\[
T^{EFV}=a\,\left(T^{D86}\right)^{b}SG^{c}
\]


  com temperaturas em K e os coeficientes da equação 3.16 de Riazi para cada percentual.

##### Propriedades de produto

###### Densidade relativa, grau API e K de Watson

A densidade relativa é a massa da corrente dividida pelo seu volume de líquido padrão a 60°F, em relação à água. O ponto de ebulição médio (MeABP) é a média dos pontos de ebulição médios molar e cúbico, e o fator de caracterização de Watson é $K_{W}=(1.8\,\mathrm{MeABP})^{1/3}/SG$.

###### Massas específicas e viscosidades cinemáticas

A massa específica a 15°C é ancorada na massa específica padrão do líquido dos componentes (a sua densidade relativa, que é o que o ensaio mediu); o pacote de propriedades dá apenas a forma como a massa específica varia com a temperatura. Para qualquer temperatura $T$,


\[
\rho(T)=SG\,\rho_{w}^{60}\,\frac{\rho_{PP}(T)}{\rho_{PP}(60\,\text{\textdegree F})}
\]


Isso mantém corretas as massas específicas de cortes pesados, em que a massa específica do líquido de uma equação de estado cúbica fica muito longe do valor real. São informadas as massas específicas a 15 e 20°C e as viscosidades cinemáticas a 40 e 100°C (a viscosidade dinâmica do pacote de propriedades dividida por essa massa específica).

###### Ponto de fulgor

Procedimento API 2B7.1, a partir do ponto de 10 % da D86 (°F): vaso fechado $FP=0.69\,T_{10}^{D86}-118.2$, vaso aberto $FP=0.68\,T_{10}^{D86}-109.6$.

###### Índice de cetano

São dados dois valores: o índice do procedimento API 2B13.1, a partir do grau API e do MeABP, e o índice de cetano calculado da ASTM D4737 (procedimento A) , a partir dos pontos de 10, 50 e 90 % da D86 (°C) e da massa específica a 15°C (g/mL):


\[
\begin{eqnarray}
CCI & = & 45.2+0.0892\,T_{10N}+(0.131+0.901B)\,T_{50N}+(0.0523-0.420B)\,T_{90N}\\
 &  & +0.00049\,(T_{10N}^{2}-T_{90N}^{2})+107B+60B^{2}
\end{eqnarray}
\]


com $T_{10N}=T_{10}-215$, $T_{50N}=T_{50}-260$, $T_{90N}=T_{90}-310$, $B=\exp(-3.5\,(\rho_{15}-0.85))-1$.

###### Outras propriedades

O ponto de anilina (API 2B9.1), o ponto de fuligem (API 2B10.1), o índice de refração, os pontos de fluidez, de névoa e de congelamento e a pressão de vapor Reid usam as correlações do utilitário Propriedades de Escoamento a Frio de Petróleo (*Petroleum Cold Flow Properties*), alimentado com a curva D86 e a densidade relativa calculadas aqui. O ponto de fluidez fica vazio quando a viscosidade cinemática a 100°F está fora da faixa em que a correlação foi ajustada (até cerca de 1000 cSt). O teor de enxofre é o enxofre ponderado pela massa dos componentes que o contêm.

##### Uso dos resultados

Cada ponto de curva e cada propriedade de um utilitário anexado se tornam uma propriedade da sua corrente, com o nome que têm na tabela do utilitário: por exemplo `D86 95%`, `TBP 10%`, `EFV 50%` ou `Flash Point (Closed Cup)`. Eles podem ser lidos na planilha, variados em um estudo de sensibilidade, usados por um Ajuste (*Adjust*) e usados como especificações secundárias da coluna de destilação rigorosa (Seção [Especificações secundárias](23-operacoes-unitarias.md#sec:column-secondary-specs)). O utilitário recalcula sempre que a sua corrente muda, e as suas configurações são salvas com a simulação.

##### Validação

As conversões reproduzem os exemplos resolvidos do API Technical Data Book: procedimento 3A1.1 (os pontos de 10/30/50/70/90 % da D86 de 350, 380, 404, 433 e 469°F dão uma TBP de 316.6, 372.6, 411.2, 451.2 e 496.7°F, e vice-versa), 3A2.1 (D1160 para TBP a 10 mmHg) e 3A3.1 (destilação simulada para TBP); a correlação EFV de Riazi-Daubert reproduz o exemplo 3.2 de Riazi, e as correlações de produto reproduzem os exemplos dos procedimentos 2B7.1, 2B9.1, 2B10.1 e 2B13.1. Se uma corrente é construída a partir de pseudocomponentes cortados de uma curva TBP conhecida, ela devolve essa curva.

##### Limitações

- As curvas vêm dos componentes e dos seus pontos de ebulição normais: uma corrente com poucos componentes dá uma curva grosseira.

- As conversões D86, D1160 e D2887 são as do API Technical Data Book, com a sua precisão (alguns °F em curvas suaves). Os pontos fora da faixa de um método de ensaio, como os pontos pesados da D86 de um resíduo atmosférico, são extrapolações.

- As correlações de propriedades de produto foram ajustadas para frações de petróleo; para correntes de componentes reais muito distantes dessa classe, elas são apenas indicativas.

#### Parâmetros de Chao-Seader

Os parâmetros de Chao-Seader necessários aos modelos CS/GS são o fator acêntrico modificado, o parâmetro de solubilidade e o volume molar do líquido. Quando o fator acêntrico modificado não está disponível, ele é tomado como o fator acêntrico normal, lido dos bancos de dados ou calculado pelos métodos descritos anteriormente neste documento. O parâmetro de solubilidade é dado por



\[
\delta=\left(\frac{\Delta H_{v}-RT}{V_{L}}\right)^{1/2}
\]


onde







$\Delta H_{v}$ Calor molar de vaporização

$V_{L}$ Volume molar do líquido a 20 °C



