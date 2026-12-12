# Fermentador SSF (*SSF Fermenter*)

O bloco fermenta um liquefeito com sacarificação e fermentação simultâneas, como uma batelada durante o tempo de fermentação ou como uma cascata de tanques agitados. O liquefeito e, quando são uma corrente do fluxograma, a levedura e os nutrientes entram; o vinho e o respiro de $\ce{CO2}$ saem, e a carga térmica (negativa para resfriamento) fecha o balanço de energia.

**Cinética:** as concentrações estão em g/L de líquido a 20 °C, com os carboidratos expressos como glicose.

- A hidrólise pela glucoamilase é de primeira ordem em cada grupo de cadeias, com inibição competitiva pela glicose, $h = \mathrm{dose}/(1 + G/K_i)$. O amido e as dextrinas vão para glicose, e uma parcela $\phi$ das dextrinas passa pela maltose.

- A levedura produz etanol a $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ por g de células. A janela de etanol de Murthy \[11\] dá $f = 1$ abaixo de 95 g/L, caindo linearmente até 0 em 150 g/L, e o $\ce{CO2}$ é estequiométrico.

- O glicerol e os ácidos succínico e lático são rendimentos fixos sobre o etanol.

- A batelada começa com um inóculo de 1 g/L de células. Quando a alimentação traz menos, o bloco cultiva a diferença sobre a glicose do mosto.

As constantes de taxa vêm de um ajuste aos açúcares de Kumar e Singh \[12\] ao longo de 72 h com 30 % de sólidos e 32 °C:







| Constante | Valor |
|:---|:--:|
| Hidrólise de dextrina, maltotriose e maltose | 0.522, 0.345 e 0.235 1/h |
| Dextrinas que passam pela maltose, $\phi$ | 53.4 % |
| Inibição pela glicose, $K_i$ | 197 g/L |
| Produção de etanol, $q_{p,\max}$ (inóculo de 1 g/L) | 4.47 g/(g h) |
| Rendimento de glicerol | 0.0992 g/g de etanol |



Os dados só fixam $q_{p,\max}$ vezes a massa de levedura, por isso a taxa de crescimento é zero por padrão e o inóculo é uma hipótese.

**Calor:** os calores de reação a 25 °C vêm das extensões de reação sobre as entalpias ancoradas: 4.31 kJ/mol por ligação hidrolisada, 67.9 kJ por mol de glicose fermentada a etanol e $\ce{CO2}$ (737 kJ por kg de etanol), e 65.9, 101.3 e 163.7 kJ por mol de glicose convertida a glicerol, ácido lático e ácido succínico. A água fecha o balanço de massa dos rendimentos agrupados.

#### Entradas {#entradas-5-.unnumbered}

- **Operação** (*Operation*): batelada, com o tempo de fermentação (60 h por padrão) e o tempo entre bateladas, ou uma cascata contínua, com o número de tanques e o tempo de residência.

- **Temperatura de fermentação** (32 °C), **inóculo de levedura** e **fração útil de enchimento**.

- **Cinética** (*Kinetics*): o fator de dose de glucoamilase, relativo à dose de Kumar e Singh, cada constante ajustada, a taxa de crescimento e a janela de etanol.

- **Rendimentos** de glicerol, ácido succínico e ácido lático.

#### Resultados {#resultados-24-.unnumbered}

O bloco informa o etanol do vinho em g/L e em % v/v, a glicose, as dextrinas e o glicerol remanescentes, o amido remanescente, o etanol e o $\ce{CO2}$ produzidos, o etanol perdido com o respiro, a eficiência em relação ao teórico, o pico de glicose e o tempo até 1 g/L de glicose, o calor de reação e o seu valor por kg de etanol, a carga térmica e o volume do fermentador. As notas dão os açúcares e o etanol a cada 12 h da batelada.







| Verificação | Bloco | Referência |
|:---|:---|:---|
| Etanol e glicerol em 72 h | e 13.8 g/L | conforme medido \[12\] |
| Glicose, desvio médio e maior desvio | e 7.6 g/L | Kumar e Singh \[12\] |
| Partida da planta de Dai e Hahn, etanol em 60 h | g/L | cerca de 135 g/L \[14\] |
| Liquefeito com 32 % de sólidos, 72 h | % v/v, 93.9 % do teórico | % v/v, 92 % \[13\] |
| Calor removido por kg de etanol | kJ | kJ só para a fermentação |



