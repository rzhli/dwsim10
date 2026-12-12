# Reator de Desidratação de Etanol (*Ethanol Dehydration Reactor*)

#### Reações e taxas

Sobre alumina ácida, o etanol se desidrata a eteno diretamente e por meio do éter dietílico, e pequenas quantidades de acetaldeído, hidrogênio, butenos, etano e CO<sub>2</sub> se formam no caminho. O bloco usa as nove taxas de lei de potência de Ovchinnikova et al. \[1\], ajustadas de 350 a 400 °C e de 1.03 a 1.07 bar com um catalisador moído:



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


com as pressões parciais em atm e $w_j$ em mol/(kg<sub>cat</sub> s).







|  | Reação | Taxa | $k_{0j}$ | $E_j$ (kJ/mol) |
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



O fator $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, com $a_j$ e $b_j$ na forma de Arrhenius, descreve como os propanóis do óleo fúsel inibem todas as taxas \[1\]; ele vale 1 na ausência deles. O propeno se forma a partir do 1-propanol e do isopropanol com as mesmas constantes. Qualquer isômero de buteno representa os butenos.

**Reversibilidade:** R1 e R2 são reversíveis:


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


As constantes de equilíbrio vêm das entalpias de formação, das entropias e das capacidades caloríficas de gás ideal do NIST WebBook, ajustadas de 450 a 900 K com desvio de até 0.0007 em $\ln K$ (estado padrão de 1 bar):


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ vale 2869 a 450 °C, por isso a desidratação a eteno é completa, enquanto $K_2$ vale 2.5 e o éter fica perto do seu equilíbrio.

**Água acima da faixa de ajuste:** R7 é de terceira ordem na água, e os dados chegam apenas a cerca de 0.6 atm de água. Acima dessa pressão, o bloco mantém o termo da água no seu valor a 0.6 atm. Se o cubo fosse extrapolado, um leito diluído com 3 kg de vapor por kg de etanol a 8.6 bar transformaria a maior parte do seu eteno em etano por meio de R7 e R8.

#### Fator de efetividade

As taxas são intrínsecas, e uma partícula comercial de catalisador opera sob controle de difusão interna. Cada reagente $s$ recebe um fator de efetividade a partir de um módulo de Thiele generalizado com o seu consumo total, e todas as suas reações o compartilham, porque elas veem a mesma concentração reduzida dentro da partícula:


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ é o volume da partícula dividido pela sua superfície (esfera, cilindro ou anel), $\rho_p$ a densidade da partícula, $C_s$ a concentração na superfície e $n_s$ a ordem ponderada pelas taxas. A difusividade efetiva combina a difusividade molecular de Fuller na mistura e a difusividade de Knudsen em poros de diâmetro $d_p$:


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


O fator de permeabilidade $\varepsilon_p/\tau$ é 0.2, como no modelo de grãos de \[1\]. O diâmetro de poro padrão de 200 nm reproduz as conversões que \[1\] informam para o seu reator multitubular, e representa os macroporos entre os grãos da alumina conformada. Com um fator por reação em vez de um por reagente, a lenta reação do acetaldeído corria em velocidade máxima enquanto a difusão limitava a desidratação, e os subprodutos saíam dez vezes mais altos que o real.

**Atividade de subprodutos:** um fator multiplica R4 a R8. Ele vale 1 para a cinética intrínseca e 0.45 por padrão, o que reproduz a seletividade de 98.1 % a eteno do projeto multitubular de \[1\]. Leitos adiabáticos diluídos com vapor a vários bar precisam de cerca de 0.1, ajustado ao exemplo 13 da US 4,232,179 \[5\]. Um fator de atividade do catalisador multiplica todas as taxas, para um leito mais adiante na sua campanha.

#### Leito

O bloco integra um leito pseudo-homogêneo unidimensional ao longo do seu comprimento com um método adaptativo de Dormand-Prince:


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


Os calores de reação vêm das entalpias de formação e das capacidades caloríficas de gás ideal do pacote de propriedades. A pressão segue a equação de Ergun com o diâmetro de uma esfera com a mesma razão volume/superfície. Nos três modos, $q$ é o seguinte:

- **Leito adiabático:** $q=0$.

- **Leito isotérmico:** o leito fica na temperatura da alimentação, e o bloco informa a carga térmica.

- **Tubos aquecidos:** $q = N_t U\pi d_t(T_m-T)$, com o coeficiente de parede de Li e Finlayson (1977) no lado do leito ($h_wd_p/\lambda = 0.17Re^{0.79}$ para esferas, $0.16Re^{0.93}$ para cilindros e anéis) em série com um coeficiente do lado do casco.

O catalisador é definido pela sua massa, pela WHSV (kg de etanol por kg de catalisador por hora) ou pela LHSV (m<sup>3</sup> de etanol líquido a 20 °C por m<sup>3</sup> de leito por hora), e o diâmetro do leito dá a altura. O leito integra um gás ideal, e a saída é escrita com um flash PH em $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$, para que o balanço de energia do fluxograma feche exatamente com o pacote.

Os resultados são a conversão de etanol, o rendimento de eteno, as seletividades na base C<sub>2</sub>, a conversão dos propanóis, as temperaturas de saída, mínima e máxima, a carga térmica, o coeficiente de parede, a massa de catalisador, o volume e as dimensões do leito, a WHSV e a LHSV, a perda de carga, o fator de efetividade de R1 na entrada e na saída, e a aproximação ao equilíbrio do éter. Uma nota avisa quando o leito opera fora de 350 a 400 °C.

#### Verificações







| Caso | Bloco | Referência |
|:---|:---|:---|
| PFR de laboratório, 400 °C, 1.112 g: rendimento de eteno | 89.6 % | 88.5 % \[1\] |
| Idem, 0.3 % mol de álcoois C3: seletividade a eteno | 97.6 % | 97.6 % \[1\] |
| Reator multitubular, linha 1: conversão, rendimento | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Reator multitubular, linha 2: conversão, rendimento | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Tubo piloto: conversão, seletividade | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179 exemplo 13: saída | 357 °C | 360 °C \[5\] |
| US 4,232,179 exemplo 16, reator 2: saída | 352 °C | 360 °C \[5\] |
| Trem de quatro leitos de 200 kt/a: conversão, rendimento | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



O tubo piloto usou outra alumina, que reage ao longo de todo o seu comprimento, enquanto a alumina de \[1\] termina a reação nos primeiros 0.2 m. Por isso o bloco posiciona corretamente o ponto frio (no primeiro quinto do tubo), mas o torna 28 K mais profundo. Todos os casos fecham os seus balanços de massa, de carbono e de energia.

