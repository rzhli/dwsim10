# Pacote de propriedades Licores Kraft

O pacote é construído sobre a base de coeficiente de atividade do DWSIM, como o pacote Soluções Açucaradas. Os sólidos dissolvidos de um licor são agrupados pelo seu teor de sólidos secos.

#### Funções dos componentes {#funções-dos-componentes-.unnumbered}

- **Água**.

- **Sólidos dissolvidos:** os sais do banco de dados de eletrólitos, os pseudocomponentes *Pulp* e *Sugar*, e qualquer componente que ferve acima de 800 K. Eles não precipitam, de modo que ficam no licor ou no smelt fundido.

- **Sólidos:** madeira, polpa e cal, e os sais de cálcio da lama de cal. Eles são sólidos forçados.

- **Componentes voláteis:** todos os demais (metanol, os gases de enxofre reduzido, o ar e o gás de combustão), com NRTL entre si e com a água.

#### Atividade da água e elevação do ponto de ebulição {#atividade-da-água-e-elevação-do-ponto-de-ebulição-.unnumbered}

O teor de sólidos secos $S$ é a massa dos sólidos dissolvidos dividida pela massa de água e de sólidos dissolvidos do líquido. A atividade da água é aquela que coloca o ponto de ebulição normal do licor na elevação do ponto de ebulição atmosférica da correlação, e ela é levada a outras temperaturas com a entalpia parcial de excesso da água (Gibbs-Helmholtz):



\[
\ln a_{w}(T)=\ln\frac{101325}{P^{sat}_{w}(T_{b})}+\frac{\bar{h}^{E}_{w}}{R}\left(\frac{1}{T}-\frac{1}{T_{b}}\right),\qquad T_{b}=373.124+\Delta T_{b}(S)
\]


Há duas correlações de elevação do ponto de ebulição disponíveis. **Eucalipto** (*Eucalyptus*), a padrão, é a correlação de Ferreira et al. \[9\] para o licor de E. globulus até 72 % de sólidos, com $X=S/(1-S)$:



\[
\Delta T_{b}=7.454\,X\quad(S<0.43),\qquad\Delta T_{b}=3.231+3.148\,X\quad(S\geq0.43)
\]


A correlação **Generic** é $\Delta T_{b}=BPR_{50}\cdot9.1\,S/(8.1-7.1\,S)$ \[10\], com $BPR_{50}=7.5$ K por padrão.

#### Entalpia e outras propriedades {#entalpia-e-outras-propriedades-.unnumbered}

- **Capacidade calorífica e entalpia:** a forma do relatório IR3 de Fricke et al. \[8\], ajustada às 32 entalpias da sua Tabela 2 (10 a 80 % de sólidos, 45 a 120 °C, rms 0.52 kJ/kg), com $t$ em °C e $x$ a fração mássica de sólidos:


\[
c_{p}=c_{p,w}(1-x)+(1.5420+0.009850\,t)\,x+(2.5611-0.047927\,t)(1-x)\,x^{2.5638}
\]


  O calor de diluição até a diluição infinita a 80 °C é $Q(x)=222.23\,x-84.29\,x^{2}+43.34\,x^{3}$ kJ/kg de sólidos, e a entalpia de excesso do licor é $x\,(Q(x)-Q(1))$ a 80 °C mais a capacidade calorífica de excesso integrada a partir de 80 °C.

- **Massa específica:** $\rho_{25}=997+649\,S$ (Frederick) até 60 % de sólidos, e um segundo segmento ajustado a Karlsson et al. \[11\] acima disso, com o fator de temperatura de Frederick.

- **Viscosidade:** $\ln(\mu/\mu_{w})=(6.6359\,S-14.8325\,S^{2}+25.5113\,S^{3})\left(1+1.3625\,(373.15/T-1)\right)$, ajustada a Karlsson et al. \[11\] e Clay \[10\]. A viscosidade do licor preto varia muito de uma fábrica para outra, por isso o pacote tem um fator de viscosidade para reproduzir um licor medido.

- **Condutividade térmica e tensão superficial:** Clay \[10\] e Ferreira et al.

As configurações do pacote (correlação de elevação do ponto de ebulição, $BPR_{50}$ e o fator de viscosidade) são editadas na janela Análise de Correntes de Celulose (*Pulp Stream Analysis*).

#### O que esperar {#o-que-esperar-2-.unnumbered}







| Grandeza | Pacote | Referência |
|:---|:--:|:--:|
| Elevação do ponto de ebulição a 1 atm, 15 a 72 % de sólidos | dentro de 0.02 K | \[9\] |
| Elevação do ponto de ebulição, tabela genérica | dentro de 0.04 K | \[10\] |
| Massa específica, 44 a 85 % de sólidos, 110 a 175 °C | dentro de 1.4 % | \[11\] |
| Capacidade calorífica a 50 e 65 % de sólidos, 104 °C | dentro de 1.3 e 3.2 % | IFRF |
| Aumento de entalpia de 80 a 100 °C, 20 a 80 % de sólidos | dentro de 0.4 kJ/kg | \[8\] |



