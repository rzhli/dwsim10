# Caracterización del afluente

El bloque **Afluente de aguas residuales** (*Wastewater Influent*) escribe las fracciones de un agua residual a partir de su análisis: COD, COD filtrada, BOD$_5$, TSS, TKN, amonio, nitrato, fósforo total y fosfato, alcalinidad, pH, oxígeno disuelto, sulfato y coliformes fecales. Divide la COD según un conjunto de fracciones:

- **BSM1:** las fracciones del afluente medio de BSM1; con sus valores predeterminados el bloque escribe exactamente el afluente de BSM1;

- **STR 9:** el efluente primario típico del informe ASM2d de la IWA, con un 40 % de la COD fácilmente biodegradable como acetato;

- **STOWA:** los inertes solubles a partir de la COD filtrada del efluente y la división biodegradable a partir de la BOD (STOWA 1996);

- **Usuario (*User*):** las fracciones que introduce el usuario.

Con ASM1 el nitrógeno orgánico es un estado soluble y uno particulado; con ASM2d las fracciones llevan contenidos fijos de N y P, y el bloque advierte cuando los totales quedan por debajo de lo que contienen las fracciones orgánicas. Los sólidos inorgánicos son los TSS menos 0.75 g por g de COD particulada. El carbono inorgánico se deduce de la alcalinidad y del pH; cuando estos implican más $\ce{CO2}$ disuelto del que contiene el agua saturada con $\ce{CO2}$ puro (unos 34 mmol/L a 25 C), el bloque advierte, porque un pH bajo que proviene de ácidos orgánicos corresponde a la COD.

