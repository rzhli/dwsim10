# Construcción de una planta

El caso *Corn-only dry-grind ethanol plant* de la Biblioteca de casos (*Case Library*) muele 143 t/h de maíz (1.2 Mt por año), el tamaño de una planta brasileña que solo procesa maíz y que quema astillas de eucalipto:

- el maíz se mezcla con agua de cocción y backset hasta 32 % de sólidos, se licúa hasta DE 15 y se fermenta en lotes de 60 h;

- la columna de vino despoja el vino con vapor vivo, y el rectificador y el tamiz molecular producen etanol anhidro;

- las cribas de paletas retiran la fibra de la vinaza completa, un decantador separa el resto en la torta proteica y la vinaza delgada \[9\], el 30 % de la vinaza delgada vuelve como backset, y el resto se evapora hasta jarabe, del que una centrífuga retira el aceite de maíz;

- un secador produce el DDG de alta proteína a partir de la torta, y otro seca la fibra con el jarabe para obtener un producto de fibra.







| Cantidad | Caso | Referencia |
|:---|:---|:---|
| Etanol anhidro, L/t de maíz |  | a 445 (plantas brasileñas, 420 a 440) |
| Etanol del vino, % v/v del líquido |  | \[13\] |
| Aceite de maíz, kg/t de maíz |  | (formulario de RenovaCalc \[20\]) |
| DDG de alta proteína, kg/t y proteína bruta tal como se alimenta | , 42.9 % | \[20\], 42.9 % \[19\] |
| Producto de fibra, kg/t y proteína bruta tal como se alimenta | , 12.4 % | \[20\], 13.9 % \[19\] |
| Coproductos en base seca, kg/t de maíz |  | \[20\] |
| Energía térmica, MJ/L de etanol |  | para una planta que seca todos sus DG \[18\] |
| Astillas de eucalipto con 35 % de humedad, kg/t de maíz |  | a 464 en Brasil |



Cuando se construye una planta, hay que tener cuidado con tres puntos:

- Las columnas de DWSIM no llevan sólidos. Pase los sólidos no volátiles alrededor de la columna de vino con un separador de componentes, caliéntelos hasta la temperatura del fondo, y únalos al producto de fondo como la vinaza completa.

- El rectificador converge mejor con sus alimentaciones como líquidos, así que condense la flegma y la corriente de regeneración del tamiz molecular. Entonces, la energía de una planta tiene que excluir la vaporización que el modelo repite: en una planta, los vapores del rectificador van directamente a los tamices.

- Si la regeneración del tamiz se cierra con un reciclo mientras el rectificador tiene una especificación de flujo de fondo, el agua que la regeneración devuelve va al destilado, y el lazo deriva hacia etanol hidratado húmedo. El caso mantiene la regeneración como una alimentación en su valor convergido.

