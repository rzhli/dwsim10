# Torre de Lavagem Cáustica (*Caustic Wash Tower*)

#### Modelo

O gás entra abaixo do estágio inferior e a soda cáustica acima do estágio superior. Em cada estágio $j$, o CO<sub>2</sub> do gás se move em direção à pressão de CO<sub>2</sub> sobre o líquido desse estágio pela eficiência de Murphree $E$, na razão molar entre o CO<sub>2</sub> e o gás inerte:


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


As incógnitas são o carbono do líquido que sai de cada estágio. O bloco executa algumas substituições amortecidas e depois Newton com um jacobiano por diferenças finitas. A substituição sozinha oscila quando a soda cáustica se esgota.

**Especiação:** $Y^*_j$ vem da especiação de Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$ e CO<sub>2</sub> dissolvido na água do estágio. O balanço de cargas


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


é resolvido em $\log a_H$, com o balanço de carbono e os equilíbrios


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


As constantes são as expressões analíticas do banco de dados PHREEQC do USGS (phreeqc.dat), que para o sistema carbonato são as de Plummer e Busenberg \[6\]. A 25 °C, elas dão $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$ e $\log K_H=-1.468$. Os coeficientes de atividade dos íons e a atividade da água vêm do modelo UNIQUAC Estendido (*Extended UNIQUAC*) do pacote de eletrólitos do Plus, com os parâmetros de Thomsen \[7\] do seu banco de dados. O CO<sub>2</sub> dissolvido recebe um coeficiente de atividade igual a 1.

**Correntes:** as correntes levam os componentes aparentes Sodium Hydroxide, Sodium Carbonate e Sodium Bicarbonate, com CO<sub>2</sub> dissolvido e água; o Peng-Robinson mantém os sais no líquido. Sem um componente Sodium Bicarbonate, o bloco escreve cada 2 mol de bicarbonato como 1 mol de carbonato com CO<sub>2</sub> e água. O gás lavado sai saturado sobre o estágio superior. Os outros componentes do gás não se dissolvem. As duas saídas saem a uma única temperatura obtida do balanço de energia com o calor de reação, e os estágios operam nessa temperatura.

**Resultados:** o bloco informa o CO<sub>2</sub> na entrada e na saída (ppm molar e mássico), o NaOH alimentado e consumido, o NaOH acima dos 2 mol estequiométricos por mol de CO<sub>2</sub>, o NaOH livre, o carbonato e o bicarbonato da soda exausta, o pH dos estágios de topo e de fundo, o CO<sub>2</sub> em equilíbrio com o estágio de topo, o calor de reação, a água que o gás leva, e o diâmetro (fator de capacidade) e a altura da torre.

#### Por que um bloco próprio

O pacote UNIQUAC Estendido (*Extended UNIQUAC*) do Plus não consegue levar o gás de uma planta de eteno verde por uma coluna de absorção do DWSIM, por dois motivos. A sua tabela de Henry não inclui o eteno, por isso o pacote trataria o eteno como uma espécie neutra dissolvida. Com o eteno registrado, o flash do eteno bruto (99.8 % de eteno, 30 kg/h de água, 21.8 bar) não converge. O bloco mantém o gás no pacote do fluxograma e usa o modelo de eletrólitos apenas para o líquido.

#### Verificações

- As quatro constantes de equilíbrio coincidem com os valores de log_k do phreeqc.dat a 25 °C com desvio de até 0.006, e $K_2$ coincide com a expressão de \[6\] a 10, 40 e 80 °C.

- Uma solução de NaHCO<sub>3</sub> a 0.01 mol/kg tem pH de 8.25, contra $(pK_1+pK_2)/2=8.34$.

- A torre cáustica de Maia \[2\] (756 ppm de CO<sub>2</sub> a 21.8 bar, 5 estágios, 0.10 t/h de NaOH) dá 1.84 ppm contra 2.05 ppm, com a eficiência de estágio de 70 % ajustada a ela. O NaOH é 3 vezes a quantidade estequiométrica, e um terço dele reage.

- Com menos sódio que CO<sub>2</sub>, a soda cáustica se esgota em bicarbonato e o CO<sub>2</sub> passa pela torre (233 ppm mol).

- O sódio, o carbono, a massa e a energia fecham em todos os casos.

