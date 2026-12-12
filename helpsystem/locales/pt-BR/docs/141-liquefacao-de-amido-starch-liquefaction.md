# Liquefação de Amido (*Starch Liquefaction*)

O bloco representa o cozedor a jato e o tanque de liquefação de uma planta de moagem a seco. O mosto e, quando é uma corrente do fluxograma, o vapor do cozedor a jato entram; o liquefeito sai na temperatura de liquefação e na menor pressão de entrada, e a carga térmica fecha o balanço de energia.

**Perfil de cadeias:** a alfa-amilase corta o amido ao acaso, por isso as unidades de glicose terminam em cadeias de $n$ unidades com a distribuição mais provável, $w_n = n p^{n-1}(1-p)^2$ em massa. O bloco coloca DP1, DP2 e DP3 em glicose, maltose e maltotriose, e toda cadeia de 4 ou mais unidades nas dextrinas, e resolve $p$ para que os quatro componentes tenham o DE pedido. O menor DE que ele consegue obter é 10.99, o DE do grupo de dextrinas; o cozimento a jato sozinho dá cerca de DE 7.

**Curva de DE:** quando o tempo de residência e a dose de enzima são dados, o bloco obtém o DE de


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


com a dose em KNU(S) por g de sólidos secos. As constantes vêm dos pontos do cozimento a jato e de 30 min da US 7,244,597 e dos pontos de 90 min da US 8,216,817 em três doses \[10\], a 80 a 85 °C.

**Balanços:** cada cadeia formada consome uma molécula de água do mosto, e a hidrólise libera 4.31 kJ/mol por ligação quebrada \[1\]. O vapor do jato é o vapor que aquece o mosto da sua temperatura até a temperatura do cozedor a jato e se condensa nele (IAPWS-IF97).

#### Entradas {#entradas-4-.unnumbered}

- **Especificação** (*Specification*): o DE do hidrolisado de amido (15 por padrão), ou o tempo de residência e a dose de alfa-amilase na curva de DE. Os açúcares e as dextrinas da alimentação não entram no DE do hidrolisado.

- **Amido não liquefeito**, % do amido.

- **Temperatura de liquefação** (85 °C), **temperatura do cozedor a jato** (105 °C), **tempo de retenção do jato** (5 min) e **pressão do vapor**.

#### Resultados {#resultados-23-.unnumbered}

O bloco informa o DE da alimentação, do hidrolisado e de todo o carboidrato dissolvido, o perfil de DP1 a DP4+, o comprimento médio de cadeia, o amido alimentado e liquefeito, a água consumida, o DE da curva e o tempo de que a curva precisa para o DE pedido, os sólidos totais na entrada e na saída, o calor de hidrólise, a carga térmica, o vapor do jato, a vazão de enzima e os volumes do tanque e do tubo de retenção.

Nas patentes, a curva de DE dá 15.00, 16.37 e 17.37 após 90 min, contra os 15.0, 16.3 e 17.4 medidos nas três doses. Com DE 15, a cisão aleatória dá 1.9, 3.2, 4.0 e 90.9 % de DP1, DP2, DP3 e DP4+, a menos de 2 pontos de um perfil de HPLC. O calor de 60 a 85 °C fica a menos de 5.6 % de $m\,c_p\,\Delta T$ com água e os sólidos de Choi-Okos.

