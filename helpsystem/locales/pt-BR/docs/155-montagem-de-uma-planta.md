# Montagem de uma planta

O caso *Orange juice plant* da Biblioteca de Casos (*Case Library*) processa 100 t/h de fruta:

- dois separadores de componentes dividem a fruta no suco com polpa, no óleo da casca que os sprays lavam e no resíduo da casca, e um finisher retira a polpa do suco (52.1 t/h a 11.5 Brix);

- o Evaporador TASTE (*TASTE Evaporator*) concentra o suco até 66 Brix em cinco efeitos, e um resfriador resfria o FCOJ até $-$<!-- -->10 °C;

- a Recuperação de Essência (*Essence Recovery*) produz a essência aquosa com 13 % de etanol e o óleo de essência;

- a água dos sprays e o reciclo de água amarela levam o óleo da casca para a Recuperação de Óleo da Casca (*Peel Oil Recovery*);

- a fábrica de ração seca o resíduo, a polpa e o lodo até pellets e recupera d-limoneno do vapor do secador.







| Grandeza | Caso | Referência |
|:---|:---|:---|
| FCOJ a 66 Brix | t/h, 267 caixas/t | caixas/t (CitrusBR 2019/20) |
| Água evaporada por t de FCOJ | t | t \[18\] |
| Economia de vapor do evaporador |  | sem perda de calor \[12\] |
| Essência aquosa | kg/h, 188 vezes | a 150 vezes \[15\] |
| Óleo prensado a frio | kg/h | a 300 kg/h \[11, 19\] |
| d-Limoneno | kg/h | kg/h da fábrica de ração \[19\] |
| Pellets com 10 % de umidade | t/h | t/h \[19\] |
| Calor por t de fruta | GJ | GJ de gás, planta de vários produtos \[12\] |



Três pontos exigem cuidado quando uma planta é montada:

- A fruta, o suco e o resíduo devem entrar à pressão atmosférica. Se um aquecedor da fábrica de ração recebe o resíduo a 2 bar, ele mantém a sua água líquida a 110 °C e informa apenas o calor sensível.

- O reciclo de água amarela devolve óleo à emulsão, por isso o óleo prensado a frio é um pouco maior que o óleo novo que os sprays lavam vezes as recuperações.

- O concentrado sai do último efeito sob vácuo; coloque uma bomba depois do evaporador.

