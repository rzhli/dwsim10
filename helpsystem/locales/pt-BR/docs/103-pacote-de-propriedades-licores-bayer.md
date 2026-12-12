# Pacote de propriedades Licores Bayer

O pacote é construído sobre a base de coeficiente de atividade do DWSIM. Ele lê o licor como água e sais dissolvidos (NaOH, aluminato de sódio, $\ce{Na2CO3}$, $\ce{Na2SO4}$, NaCl, oxalato de sódio e os sais orgânicos), e os minerais, o hidrato e a alumina como sólidos.

#### Propriedades {#propriedades-.unnumbered}

- **Massa específica:** a água mais os volumes molares aparentes do NaOH e do aluminato de sódio (regra de Young), ajustados aos dados de Königsberger et al. \[5\] e Hnědkovský et al. \[6\]. Os outros sais de sódio recebem o volume do NaOH por mol de sódio.

- **Capacidade calorífica:** a correlação de Langa \[3\], por meio do SysCAD.

- **Calores de dissolução:** a tabela de NaOH do NBS \[4\] em função da razão entre água e sal, e os calores de dissolução dos outros sais. O calor de dissolução do $\ce{NaAlO2}$ em NaOH diluído concorda com Coulier e Tremaine \[7\] dentro de 3 kJ/mol.

- **Elevação do ponto de ebulição e atividade da água:** Dewey \[3\], por meio do SysCAD, sobre a molalidade dos sais por kg de água livre. Um licor a T ferve sob a pressão de saturação da água a T menos a elevação do ponto de ebulição.

- **Solubilidade da gibbsita:** a alumina de equilíbrio $A^{*}$ de Rosenberg e Healy \[8\], com o efeito do carbonato, do cloreto, do sulfato e do carbono orgânico. A correlação de Misra \[9\] está disponível como verificação.

- **Solubilidade do oxalato:** Beckham e Grocott \[10\], por meio do SysCAD.

- **Viscosidade:** a correlação da EMA com a razão de Alexandrov para a molalidade cáustica, e um fator do usuário.

#### O que esperar {#o-que-esperar-3-.unnumbered}







| Verificação | Resultado | Fonte |
|:---|:--:|:--:|
| Massa específica, 124 pontos | 2.4 kg/m<sup>3</sup> rms | \[5\] |
| Massa específica até 573 K | 4.7 kg/m<sup>3</sup> rms | \[6\] |
| Capacidade calorífica, cinco licores | dentro de 0.001 kJ/(kg K) | \[3\] |
| Solubilidade da gibbsita, coluna do modelo da Tabela 6 | dentro de 0.4 g/L | \[8\] |
| Solubilidade da gibbsita, 13 licores medidos | 1.0 g/L rms (artigo: 1.2) | \[8\] |
| Elevação do ponto de ebulição do flash, 0.2 a 5 bar | dentro de 0.02 K de Dewey | \[3\] |



