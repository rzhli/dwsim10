# Pacote Ammonium Nitrate (NH4NO3-H2O)

#### Líquido

A água e o Ammonium Nitrate (AN) formam um único líquido da solução diluída até o fundido seco, com os líquidos puros como referência; abaixo do seu ponto de fusão, o fundido está sub-resfriado. Um NRTL molecular errava as atividades da água em 5 a 10 %, porque a solução diluída abaixa a atividade da água como um sal que dá dois íons, enquanto o fundido se comporta como um líquido molecular. Por isso o pacote especia o sal em íons livres e pares iônicos,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


com $K_A = 1.8867$ e $K_B = -0.13247$ K. Para $n$ mol de AN em $n_w$ mol de água, a fração dissociada $\alpha$ resolve


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


Os íons livres, os pares e a água se misturam idealmente, e o fundido puro com o seu próprio emparelhamento é a referência do AN, por isso $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$. Uma série de Redlich-Kister de quatro termos nas frações molares das fórmulas acrescenta o excesso:


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


A sua entalpia em excesso não depende da temperatura, por isso a capacidade calorífica das soluções é a ideal. Um NRTL com termos de temperatura dava 4 J/(g K) às soluções de 60 a 90 % a 150 °C, e é por isso que o excesso tem essa forma.

#### Cristal e fundido

O cristal é o cristal do NBS 1982 ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) com as transições de Kiiski \[13\] no aquecimento, cada uma espalhada em 1 K para que um flash PH possa parar dentro de uma transição:







| Transição      | T (°C) | Calor (J/mol) |
|:---------------|:-------|:--------------|
| IV para III    | 32.3   | 1473          |
| III para II    | 84.2   | 1241          |
| II para I      | 125.2  | 4210          |
| I para fundido | 169.6  | 5899          |



A capacidade calorífica do fundido, 146.7 J/(mol K), vem do ajuste. O líquido está saturado quando $\ln a_{AN} = -(G_l - G_s)/RT$, e então o flash cristaliza AN até que o líquido esteja saturado. O calcário e os outros componentes sólidos ficam sólidos, por isso uma mistura de nitrato de amônio e cálcio mantém a sua carga.

#### Vapor

**Nitrato de amônio:** o NH<sub>4</sub>NO<sub>3</sub> sai do líquido pela sua dissociação, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, com $K$ obtido dos gases do NBS 1982 e do fundido. O vapor leva o par como o componente AN. A amônia livre no líquido abaixa a pressão do HNO<sub>3</sub>, já que $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$.

**Amônia:** o NH<sub>3</sub> livre segue a lei de Henry (Sander, 2015) quando está diluído e a sua pressão de vapor quando está puro, com


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


entre esses extremos, por isso uma alimentação de amônia fica gás ou líquido como a amônia pura. Só com a lei de Henry, a alimentação de amônia gasosa de um neutralizador saía líquida e o laço da US 4,645,656 ficava 12 K mais frio.

**Ácido nítrico:** o HNO<sub>3</sub> não vaporiza neste pacote. Ele dilui o líquido idealmente e leva o calor de diluição do NBS 1982 do HNO<sub>3</sub> em $n$ H<sub>2</sub>O.

#### Regressão e verificações







| Dados | Pontos | Desvio |
|:---|:---|:---|
| atividades da água isopiésticas a 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70 e 80 % | 29 | dentro de 1.8 % |
| Campbell et al. (1956), 90 % | 7 | 9 a 10 % abaixo |
| Othmer e Frohlich (1960) | 35 | rms 2.5 % |
| Estados de ebulição da US 4,645,656, 76.9 a 98 % | 4 | dentro de 1.5 K |
| Solubilidade de Linke (1965), 0 a 160 °C | 32 | dentro de 0.7 % até 70 °C, 1.0 a 1.4 % solúvel demais de 80 a 130 °C |
| Calores de solução do NBS 1982, 3 a 20 H<sub>2</sub>O | 12 | dentro de 0.42 kJ/mol |



A série de 90 % de Campbell e o estado da patente de 94.1 % a 121 °C não concordam entre si, e o ajuste mantém os estados da patente, que vêm de uma planta.

- **Estados de ebulição:** o neutralizador do BREF a 76 % e 180 °C ferve a 4.22 bar (BREF 4 bar), e a solução a 73.5 % a 169.5 °C ferve a 3.55 bar (BREF 3.5 bar).

- **Calores de reação:** NH<sub>3</sub>(g) e HNO<sub>3</sub>(l) até o cristal dão -145.56 kJ/mol (NBS -145.35), e com ácido a 54 % até a solução, -104.52 kJ/mol (US 4,645,656: cerca de 104 MJ/kmol).

- **Cristalização:** as temperaturas de cristalização são 117.7, 133.2, 157.2 e 167.1 °C para 95, 97, 99 e 99.8 % de AN, contra 126, 141, 157 e 168 °C de Linke e Kiiski.

- **Do fundido às pérolas:** de um fundido a 175 °C até o sólido a 30 °C, o AN libera 408 kJ/kg (cerca de 420 kJ/kg estimados a partir da capacidade calorífica do sólido).

- **Dissociação:** o fundido puro mantém 99, 161 e 402 Pa de cada gás a 170, 180 e 200 °C. Sobre AN a 97 % a 160 °C, o vapor leva 1284 ppm (mol) de AN, e 0.1 % de NH<sub>3</sub> livre reduz esse valor para 9 ppm.

