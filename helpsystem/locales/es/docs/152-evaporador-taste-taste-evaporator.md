# Evaporador TASTE (*TASTE Evaporator*)

El bloque es el evaporador de tiempo corto acelerado térmicamente (TASTE) de una planta de jugo: de 2 a 7 efectos de película descendente en serie con alimentación directa. Entran el jugo y el calor del vapor (una corriente de energía); salen el concentrado, el condensado del primer efecto (la corriente de esencia) y el condensado de los otros efectos.

- **Efectos:** cada efecto trabaja a la presión de saturación de la temperatura de su vapor (por defecto, los 190, 175, 150, 130 y 110 °F del balance del DOE \[12\]). El jugo hierve por encima de ella según la elevación del punto de ebullición del paquete, porque cada efecto es un flash del jugo a esa presión con su entalpía.

- **Precalentadores:** desde el último efecto hasta el segundo, el precalentador de cada efecto toma el vapor que calienta ese efecto y lleva el jugo hasta la temperatura de ese vapor menos la aproximación (10 °F).

- **Pasteurización:** el vapor vivo calienta el jugo hasta la temperatura de pasteurización (96 °C por defecto; 95 a 98 °C durante 10 a 30 s \[11\]) antes del primer efecto, donde el jugo se expande súbitamente (flash).

- **Calor de cada efecto:** el primer efecto toma el vapor vivo; cada efecto posterior toma el vapor del efecto anterior, menos lo que toma su precalentador y la pérdida de calor (2 % por defecto).

- **Flash del condensado:** el condensado de cada cámara de vapor fluye a la cámara siguiente y se expande súbitamente a su presión más baja, por lo que su calor sensible se suma al vapor de calentamiento, como en el balance del DOE.

- **Vapor:** el bloque resuelve el vapor del primer efecto para el Brix del concentrado.

- **Áreas:** el área de cada efecto es su calor dividido por $U \Delta T$, con $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K) ajustado al evaporador piloto de película descendente de Prost et al. \[13\] hasta 36 Brix, multiplicado por un factor de U.

#### Resultados {#resultados-26-.unnumbered}

El bloque informa el vapor, la economía de vapor, la carga del condensador, la pérdida de calor, el calor del flash del condensado, la carga de los precalentadores, la fracción del etanol de la alimentación en la corriente de esencia y, para cada efecto, la temperatura del jugo, el Brix, la evaporación, el calor y el área. Advierte cuando el primer efecto hierve por encima del límite de 330 K de las constantes de Henry, cuando la pasteurización está fuera de 95 a 98 °C o de 10 a 30 s, y cuando U extrapola el ajuste por encima de 36 Brix.

Con el balance de cinco efectos del informe del DOE \[12\] (48,872 lb/h de jugo a 11.74 Brix hasta 65 Brix, vapor a 212 °F), sin pérdida de calor ni pasteurización, como en el balance:







| Cantidad | Bloque | DOE \[12\] |
|:---|:---|:---|
| Agua evaporada, lb/h | ,975 | ,047 |
| Vapor, lb/h |  |  |
| Economía de vapor |  |  |
| Evaporación de los efectos 1 a 5, lb/h | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Elevación del punto de ebullición del último efecto | K | K a más de 60 Brix |



Con 6 y 7 efectos, la economía es de 5.20 y 6.01, frente a los 5.3 y los 5.7 a 6 de las plantas.

