# Construcción de una planta

El caso *Orange juice plant* de la Biblioteca de casos (*Case Library*) procesa 100 t/h de fruta:

- dos separadores de componentes dividen la fruta en el jugo con pulpa, el aceite de cáscara que lavan los rociadores y el residuo de cáscara, y un finalizador retira la pulpa del jugo (52.1 t/h a 11.5 Brix);

- el Evaporador TASTE (*TASTE Evaporator*) concentra el jugo hasta 66 Brix en cinco efectos, y un enfriador enfría el FCOJ a $-$<!-- -->10 °C;

- la Recuperación de esencias (*Essence Recovery*) produce la esencia de fase acuosa con 13 % de etanol y el aceite de esencia;

- el agua de los rociadores y el reciclo de agua amarilla llevan el aceite de cáscara a la Recuperación de aceite de cáscara (*Peel Oil Recovery*);

- la planta de raciones seca el residuo, la pulpa y el lodo hasta obtener pellets y recupera d-limoneno del vapor del secador.







| Cantidad | Caso | Referencia |
|:---|:---|:---|
| FCOJ a 66 Brix | t/h, 267 cajas/t | cajas/t (CitrusBR 2019/20) |
| Agua evaporada por t de FCOJ | t | t \[18\] |
| Economía de vapor del evaporador |  | sin pérdida de calor \[12\] |
| Esencia de fase acuosa | kg/h, factor 188 | factor de 133 a 150 \[15\] |
| Aceite prensado en frío | kg/h | a 300 kg/h \[11, 19\] |
| d-Limoneno | kg/h | kg/h de la planta de raciones \[19\] |
| Pellets con 10 % de humedad | t/h | t/h \[19\] |
| Calor por t de fruta | GJ | GJ de gas, planta multiproducto \[12\] |



Cuando se construye una planta, hay que tener cuidado con tres puntos:

- La fruta, el jugo y el residuo deben entrar a presión atmosférica. Si un calentador de la planta de raciones toma el residuo a 2 bar, mantiene su agua líquida a 110 °C e informa solo el calor sensible.

- El reciclo de agua amarilla devuelve aceite a la emulsión, por lo que el aceite prensado en frío es un poco mayor que el aceite fresco que lavan los rociadores multiplicado por las recuperaciones.

- El concentrado sale del último efecto al vacío; coloque una bomba después del evaporador.

