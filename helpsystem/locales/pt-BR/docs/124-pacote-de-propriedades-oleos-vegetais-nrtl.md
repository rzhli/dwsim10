# Pacote de propriedades Óleos Vegetais (NRTL)

#### Modelo {#modelo-4-.unnumbered}

O pacote é o NRTL com vapor ideal. Ele traz três pares ajustados:







| Par | Dados | Forma | Ajuste |
|:---|:---|:---|:---|
| n-hexano e triglicerídeos | 24 pontos de bolha de hexano e óleo de algodão \[8\] | atérmico, $\alpha$ = 0.10 | média 3.7 K |
| n-hexano e água | solubilidades mútuas da IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dentro de 16 % |
| água e lipídios | água em óleo de soja a 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dentro de 5 % |



Os triglicerídeos, os ácidos graxos livres e os componentes minoritários se misturam idealmente entre si, de modo que os voláteis do desodorizador seguem a lei de Raoult. Os pares que o pacote não define usam o banco de dados NRTL do DWSIM ou a sua estimativa UNIFAC. O par hexano e óleo é atérmico, porque os dados de ponto de bolha variam em temperatura e em composição ao mesmo tempo e não conseguem separar os seus efeitos. O seu $\alpha$ de 0.10 é o menor valor para o qual a água dissolvida em uma miscela cai do valor do óleo para o valor do hexano à medida que o hexano é adicionado. Um $\alpha$ menor ajusta melhor os pontos de bolha, mas deixa o óleo absorver água sem limite com alguns por cento de hexano.

#### Propriedades do óleo {#propriedades-do-óleo-.unnumbered}

- **Massa específica, capacidade calorífica e viscosidade:** os dados de óleo de soja de Garcia Rojas et al. \[11\], de 293 a 433 K. A viscosidade usa um ajuste de Vogel dos seus pontos.

- **Calor de vaporização dos triglicerídeos:** a inclinação da curva de pressão de vapor do ChemSep, porque o ChemSep não fornece esse calor e a estimativa do DWSIM dá metade do valor medido para a triestearina a 25 °C.

- **Viscosidade da miscela:** a média mássica de $\ln\mu$ mais um termo de Grunberg-Nissan ajustado à tabela de miscelas de Othmer e Agarwal \[12\].

#### Flash {#flash-.unnumbered}

As misturas de hexano, água e óleo formam um vapor, uma fase oleosa e uma fase aquosa na maior parte de uma planta de esmagamento, e os sólidos do farelo ficam ao lado delas. O pacote tem o seu próprio flash para elas:

1.  Os sólidos do farelo e os reagentes de refino saem como uma fase sólida pura.

2.  O fluido passa por uma substituição sucessiva trifásica a partir de vários pontos iniciais, incluindo as respostas dos flashes trifásico e de água imiscível do DWSIM.

3.  Entre as respostas que fecham os balanços, o flash fica com aquelas em que cada componente tem a mesma fugacidade em todas as fases e que passam em um teste de estabilidade para as fases que elas não têm. A resposta de menor energia de Gibbs vence.

Os flashes PH e PS executam os laços aninhados do DWSIM em torno deste flash PT.

#### O que esperar {#o-que-esperar-5-.unnumbered}







| Verificação | Pacote | Referência |
|:---|:--:|:--:|
| Pontos de bolha de hexano e óleo a 310 mm Hg | média 3.7 K, maior 10.2 K | Câmara et al. \[8\] |
| Heteroazeótropo de hexano e água a 1 atm | 61.5 °C, 5.3 % em massa de água | 61.6 °C, cerca de 5 % \[6\] |
| Água em hexano a 25, 60 e 100 °C | dentro de 2 % | SDS-81 \[9\] |
| Massa específica, capacidade calorífica e viscosidade do óleo de soja | dentro de 0.2, 1.6 e 2.6 % | Garcia Rojas et al. \[11\] |
| Massa específica e viscosidade da miscela | dentro de 2.1 e 14 % | Othmer e Agarwal \[12\] |
| Calor de vaporização da triestearina, 298 e 539 K | dentro de 3.4 % | Verevkin e Nagrimanov \[13\] |



