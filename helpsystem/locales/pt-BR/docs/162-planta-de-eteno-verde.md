# Planta de eteno verde

A planta da Biblioteca de Casos (*Case Library*) produz 200 kt/a (25 t/h) de eteno a partir de etanol hidratado a 93 % em massa, com base no projeto de Maia \[2\]:

- **Reação:** quatro leitos adiabáticos a 475 °C, LHSV de 0.15 h<sup>-1</sup> e atividade de subprodutos de 0.1, com vapor para o leito 1 (2.6 kg por kg do seu etanol);

- **Recuperação:** quench a 40 °C, três estágios de compressão até 21.77 bar, a Torre de Lavagem Cáustica (*Caustic Wash Tower*) com 6 estágios e uma peneira molecular;

- **Purificação:** um splitter de C2 com 80 estágios. O seu condensador ventila o hidrogênio em refluxo total, e o eteno sai como retirada lateral do estágio 8.







| Grandeza | Planta | Referência |
|:---|:---|:---|
| Eteno grau polímero | 25.19 t/h, 99.994 % | 25.00 t/h; no mínimo 99.9 % \[2\] |
| Etano, hidrogênio e CO<sub>2</sub> no produto | 54, 4.6, 0.9 ppm | no máximo 900, 20, 3 ppm \[2\] |
| Etanol anidro por t de eteno | 1.676 t | 1.687 t \[2\] |
| Recuperação de eteno após os reatores | 99.47 % | 98.97 % \[2\] |
| Potência dos compressores | 2.27 MW | 2.72 MW para a planta inteira \[2\] |
| Condensador do splitter de C2 | 10.2 MW | 9.4 MW a -65 °C \[2\] |



Três pontos exigem cuidado quando uma planta é montada:

- **Hidrogênio no splitter de C2:** o hidrogênio tem um K de cerca de 30 no topo do splitter de C2. Por isso, um condensador parcial que ventila alguns kmol/h deixa cerca de 500 ppm em um destilado líquido. Um condensador de refluxo total com uma retirada lateral alguns estágios abaixo leva esse teor a poucos ppm. Essa coluna converge com o método do Ponto de Bolha (*Bubble Point*) e não com o Naphtali-Sandholm.

- **Um único pacote de propriedades:** mantenha o quench no mesmo pacote que o restante da planta. Neste fluxograma, o UNIFAC Modificado (NIST) (*Modified UNIFAC (NIST)*) no quench deu uma carga térmica do resfriador de 0.7 MW contra 25.5 MW com o Peng-Robinson, porque as entalpias dos dois pacotes não se combinam entre as correntes.

- **CO<sub>2</sub> do eteno bruto:** o eteno bruto da planta leva 1832 ppm de CO<sub>2</sub>, contra os 756 ppm de Maia, por isso a torre cáustica recebe um sexto estágio e 0.010 t de NaOH por t de eteno.

