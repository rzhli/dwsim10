# Extrator por Percolação

Os flocos entram pela extremidade da miscela e o solvente pela outra extremidade, e eles se encontram em contracorrente em uma cascata de estágios ideais (Earle \[14\]). Em cada estágio, a solução retida pelos sólidos tem o teor de óleo da miscela que drena deles, e os sólidos retêm a mesma massa de solução por kg de sólidos isentos de óleo e de solvente em todos os estágios. Assim, os estágios de lavagem seguem a equação de Kremser, e o número de estágios pode ser fracionário.

#### Entradas {#entradas-2-.unnumbered}

- **Especificação** (*Specification*): o número de estágios ideais, a recuperação de óleo ou o óleo residual no farelo (óleo sobre óleo e sólidos depois que o solvente sai). Para as duas últimas, o bloco determina o número de estágios.

- **Solução retida pelos sólidos:** 0.5 kg/kg por padrão; 0.45 a 0.65 nas plantas.

- **Tempo de residência, massa específica aparente do leito e altura do leito**, para o volume do leito e o diâmetro de um extrator rotativo.

#### Resultados {#resultados-21-.unnumbered}

O bloco informa o óleo na miscela concentrada, a recuperação de óleo, o óleo e o solvente no farelo úmido (lex), o óleo residual no farelo, a razão solvente/flocos, os estágios ideais, o fator de esgotamento, a temperatura de saída, o volume do leito e o diâmetro. As notas listam o óleo na miscela de cada estágio. O bloco avisa quando a razão solvente/flocos está fora de 0.6 a 1.5, porque os extratores industriais operam com 0.8 a 1.0.

Para o extrator de uma planta de 125 t/h descrita por Potrich \[15\], o bloco dá uma miscela de 75.68 t/h com 32.96 % de óleo (75.76 t/h e 32.93 % na tese) e um lex com 31.98 % de hexano e 0.540 % de óleo (31.90 % e 0.54 %). A planta funciona como 4.15 estágios ideais.

