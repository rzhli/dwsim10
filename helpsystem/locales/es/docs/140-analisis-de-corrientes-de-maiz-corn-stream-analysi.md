# Análisis de corrientes de maíz (*Corn Stream Analysis*)

La utilidad está en el menú Utilidades (*Utilities*). Trabaja con la composición global de una corriente, por lo que no necesita que la corriente esté calculada, e informa:

- **Composición, % de la corriente:** humedad, etanol, otros volátiles, sólidos totales (lo que queda cuando se seca la muestra), sólidos suspendidos, sólidos disueltos, aceite, almidón y proteína bruta.

- **Base seca, % de los sólidos totales:** almidón, proteína bruta, aceite, fibra, ceniza y células de levadura. La proteína bruta es el nitrógeno de los compuestos no volátiles multiplicado por 6.25, como en un análisis Kjeldahl, por lo que cuenta la proteína del maíz y la levadura.

- **El líquido a 20 °C, como una muestra centrifugada para HPLC:** densidad, etanol en g/L y % en volumen, DP1 (glucosa), DP2 (maltosa), DP3, DP4+ (las dextrinas), glicerol y ácidos láctico, acético y succínico, en g/L. Si una corriente tiene menos de la mitad de agua y etanol, como el maíz o el DDG, no recibe estos valores.

- **Carbohidratos:** el DE de los carbohidratos disueltos por la fórmula de Murthy ($100 \times 180.16/M$ para cada cadena, ponderado por masa), su perfil de DP1 a DP4+, el almidón y los azúcares como glucosa, y el etanol teórico a 0.511 kg por kg de glucosa.

La utilidad también escribe una corriente a partir de las magnitudes del laboratorio de la planta: la humedad o los sólidos totales, el etanol y el ácido acético, y el almidón, la proteína, el aceite, la fibra, la ceniza, la levadura, los azúcares y los subproductos como % de los sólidos totales. La fibra se escribe como 42 % de celulosa y 58 % de xilano, y el aceite como 51 % de trilinoleína y 49 % de trioleína. Diez preajustes provienen de un único balance de masa del maíz de diseño, por lo que concuerdan entre sí: maíz (14 % de humedad; 72 % de almidón, 9.5 % de proteína, 4.0 % de aceite, 11.0 % de fibra, 1.5 % de ceniza y 2.0 % de azúcares en base seca \[5, 6\]), masa, licuado, vino, vinaza completa y delgada, torta húmeda, jarabe, un DDG de alta proteína \[8\] y un DDGS \[7\]. Reemplácelos con los datos de la planta.

Como las otras herramientas de análisis de corrientes, la utilidad copia la tabla de la corriente seleccionada, la exporta a un archivo CSV o de texto, y exporta una tabla con una columna para cada corriente de materia.







| Comprobación | Utilidad | Referencia |
|:---|:---|:---|
| Etanol teórico del maíz de diseño | L/t | L/t en plantas brasileñas (94.1 %) |
| Preajuste de vino, etanol en el líquido | % v/v | % con 32 % de sólidos \[13\] |
| Preajuste de DDG de alta proteína, proteína bruta y aceite tal como se alimenta | y 11.09 % | Embrapa \[8\] |
| Densidad del líquido de la vinaza delgada a 20 °C | kg/m$^3$ | a 1030 kg/m$^3$ con los sólidos \[21\] |



