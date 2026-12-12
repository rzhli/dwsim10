# Verificación

Los cálculos se verificaron con datos publicados y con otro programa de PVT, sobre el petróleo y el gas condensado de los informes PVT de ejemplo de la monografía de Whitson y Brulé:

- el flash de la herramienta concuerda con una implementación independiente de la ecuación de Peng-Robinson en 60 mezclas de un petróleo con un solvente de inyección, incluidos puntos cercanos al punto crítico;

- la división del extremo pesado y las propiedades de Kesler-Lee reproducen las tablas de la monografía;

- con los mismos componentes y parámetros, el punto de burbuja, la liberación diferencial y las pruebas de separador concuerdan con el otro programa dentro de 0.02 %, y el agotamiento a volumen constante dentro de 0.006 %;

- el petróleo, con el extremo pesado en cinco pseudocomponentes y tres variables ajustadas, tiene su punto de burbuja 0.8 % por debajo, la densidad del petróleo de la liberación diferencial dentro de 0.8 %, el volumen de petróleo dentro de 1.5 % y la relación gas-petróleo total de las pruebas de separador dentro de 3 %;

- el gas condensado, con cuatro variables ajustadas, tiene su punto de rocío dentro de 0.1 %, el factor Z del gas dentro de 0.9 % y la condensación de líquido dentro de 7 % del mayor valor medido;

- un diagrama de flujo con el petróleo ajustado y los separadores propios de DWSIM da las relaciones gas-petróleo que la herramienta calcula para la misma prueba de separador;

- la viscosidad del metano reproduce las tablas de Hanley, Haynes y McCarty dentro de 1 % para el gas, el fluido denso y el líquido;

- la viscosidad medida del mismo petróleo (18 puntos de 1 a 345 bar) se reproduce dentro de 3.1 % del mayor valor con la correlación de Lohrenz-Bray-Clark sin ajuste, 2.4 % con el volumen crítico ajustado y 1.5 % con dos coeficientes más; el modelo de estados correspondientes da 1.6 % sin ajuste y 1.5 % con su coeficiente ajustado;

- la presión mínima de miscibilidad concuerda dentro de 2.6 % con siete valores publicados para sistemas de tres a trece componentes con dióxido de carbono, metano y gases mixtos, y dentro de 4.7 % con un octavo; un noveno caso, cuya fuente no imprime tres parámetros de interacción, no se reprodujo (13 % por encima).

