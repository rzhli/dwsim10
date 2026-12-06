# Secador Rotativo de DDG (*DDG Rotary Drum Dryer*)

O bloco é um tambor rotativo de fogo direto e fluxo paralelo que seca a torta úmida e o xarope até DDG. A alimentação e o gás quente de um queimador entram; o DDG e o gás de exaustão saem.

- **Produto:** o DDG retém todos os sólidos e a água da umidade do produto, e sai na temperatura do produto (95 °C por padrão; 93 a 102 °C nas plantas \[15\]).

- **Exaustão:** a água evaporada, os componentes voláteis da alimentação e o gás quente saem na temperatura de exaustão. A água é contada como vapor, porque continua vapor na sua baixa pressão parcial mesmo abaixo de 100 °C.

- **Perda de calor:** 5 % do calor que o gás cede se perdem pelo casco e pelos ciclones (uma estimativa).

- **Reciclo de produto:** o produto seco reciclado não altera o balanço. Ele define a umidade da alimentação misturada no tambor e a carga do tambor.

- **Tamanho do tambor:** a taxa de camada delgada de Newton de Bhadra et al. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/min na temperatura média do gás, dá o tempo até a umidade do produto, e o inventário dividido pela densidade aparente e pela fração de enchimento dá o volume do tambor (uma estimativa).

#### Entradas {#entradas-6-.unnumbered}

- **Umidade do produto** (10 % por padrão), **temperatura do produto** e **reciclo de produto**.

- **Especificação** (*Specification*): a temperatura de exaustão, para a qual o bloco resolve a vazão de gás e a escreve na corrente de gás quente (que então precisa ser uma alimentação do fluxograma), ou a vazão da corrente de gás quente, para a qual ele resolve a temperatura de exaustão.

- **Perda de calor** (*Heat loss*), **densidade aparente do produto** e **fração de enchimento do tambor**.

#### Resultados {#resultados-25-.unnumbered}

O bloco informa a vazão e a umidade do produto, a umidade da alimentação misturada, a vazão e as temperaturas do gás, a água e os voláteis evaporados, o ponto de orvalho da água e a umidade relativa da exaustão, o calor do gás acima de 25 °C (a carga do queimador no poder calorífico inferior), o calor por kg de água, a perda de calor, a taxa e o tempo de secagem e o volume do tambor. Ele avisa quando o gás entra acima de 593 °C, o limite de incêndio de Kingsly et al. \[15\], quando a alimentação está mais úmida que os 65 a 68 % em que a mistura gruda nas aletas, e quando a exaustão está a menos de 10 K do seu ponto de orvalho.

Para o exemplo da US 10,605,528 \[17\], em que 51,429 e 77,143 lb/h de alimentação com 65 % de umidade são secos até 12 % com o gás a 700 °F e a exaustão a 190 °F, o bloco dá 3045 kJ por kg de água, 2.5 e 1.3 % abaixo dos 3122 e 3085 kJ/kg da patente, e as vazões de produto ficam dentro de 0.2 %.

