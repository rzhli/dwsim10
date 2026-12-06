# Análisis de corrientes de soja (*Soybean Stream Analysis*)

La utilidad está en el menú Utilidades (*Utilities*). Trabaja con la composición global de una corriente e informa:

- **Composición:** la humedad, el aceite (triglicéridos, ácidos grasos libres, fosfátidos, esteroles, tocoferoles y escualeno), el hexano en ppm, la proteína (N $\times$ 6.25), los carbohidratos solubles, la fibra, la ceniza, el aceite en una miscela (aceite sobre aceite y hexano), el jabón y los productos químicos de refinación;

- **Harina en base seca:** la proteína, el aceite, la fibra y la ceniza sin el agua ni el hexano;

- **Calidad del aceite:** los ácidos grasos libres como ácido oleico, los índices de acidez, de yodo y de saponificación, la materia insaponificable, los tocoferoles, los esteroles y el escualeno en mg/kg de aceite, el fósforo en mg/kg de aceite, los fosfátidos, el jabón y el perfil de ácidos grasos.

Los índices de yodo y de saponificación provienen de los ácidos grasos del aceite, y el escualeno, los esteroles y los fosfátidos suman sus dobles enlaces al índice de yodo como lo hacen en la titulación de Wijs. El preajuste de aceite crudo da un índice de yodo de 131.5 y un índice de saponificación de 191.2 mg KOH/g, que están dentro de los rangos del Codex.

La utilidad también escribe una corriente a partir de las magnitudes de la planta. Tiene cinco tipos de corriente: semilla u hojuelas de soja, harina, miscela, aceite crudo y aceite refinado. Cada tipo toma un perfil de ácidos grasos, los ácidos grasos libres, los esteroles, los tocoferoles con su fracción alfa, el escualeno y el fósforo. Los preajustes son el grano de la base de diseño (13 % de humedad, 35.5 % de proteína, 19.5 % de aceite), una harina hipro de 48 % de proteína, una miscela completa de 28 % de aceite, un aceite crudo con 0.5 % de FFA y 720 ppm de fósforo, y un aceite RBD. Reemplácelos con los datos de la planta.

Después de cada cálculo, el paquete escribe las propiedades de corriente *Soybean: ...* (humedad, aceite, proteína, proteína en base seca, hexano, aceite en la miscela, ácidos grasos libres, índice de yodo, fósforo y jabón), para que los ajustes, las especificaciones y la hoja de cálculo puedan leerlas.

