# Corrientes de maíz en el paquete Sugar Solutions

La masa de maíz no necesita un paquete propio. El paquete Sugar Solutions reconoce los compuestos de maíz por sus funciones:







| Función | Compuestos | Tratamiento |
|:---|:---|:---|
| Maltosa, maltotriosa, dextrinas | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | sólidos disueltos, término de Margules con el agua |
| Sólidos insolubles | todos los compuestos marcados como sólidos (almidón, proteína, ceniza, celulosa, xilano) y las células de levadura | siempre sólidos, fuera del modelo del líquido |



La glucosa, el agua y el etanol conservan sus funciones, y el glicerol y los ácidos orgánicos permanecen en la parte NRTL. Los oligosacáridos cuentan como sólidos disueltos para la densidad, la capacidad calorífica, la viscosidad, la conductividad térmica y la tensión superficial de la solución, como lo hacen las impurezas de la caña, y nunca cristalizan.

**Actividad del agua:** cuando se escribían como glucanos en los grupos de S-UNIFAC, los oligosacáridos resultaban demasiado ideales, y una cadena DP10 ponía la actividad del agua por encima de 1. Por eso, cada uno toma un término de Margules con el agua, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, con una constante $A_{12} = A_{21} = -4.4679$ ajustada a los 25 puntos de maltosa de Jamehbozorg y Sadeghi \[4\] (298 a 308 K, hasta 1.8 mol/kg). La maltotriosa y las dextrinas toman 1.5 y 5 veces la constante de la maltosa, porque la hidratación de una cadena crece con su longitud. Las fuentes abiertas no dan actividades del agua para estos dos, por lo que están por verificar.

**Levadura:** los compuestos de biomasa de levadura (números CAS que empiezan con *BIO-*) son sólidos insolubles, por lo que la levadura de un vino de caña o de maíz permanece en la fase sólida. Con este cambio, los casos de caña de las versiones anteriores dan el mismo etanol.







| Comprobación | Paquete | Referencia |
|:---|:---|:---|
| Actividad del agua de la maltosa, desviación media y máxima | y 0.0013 | Jamehbozorg y Sadeghi \[4\] |
| Punto de ebullición de un vino con 14 % de etanol y 4.3 % de sólidos disueltos | K por encima del agua y el etanol |  |
| Densidad de soluciones de dextrina al 7 y al 26 % a 25 °C | dentro de 3 % | vinaza delgada y jarabe \[21\] |



Cuando una corriente lleva compuestos de maíz, el paquete escribe las propiedades de corriente *Corn: ...* después de cada cálculo (sólidos totales y suspendidos, humedad, almidón, proteína bruta y aceite en base seca, etanol en g/L y % en volumen, glucosa, glicerol y el equivalente de dextrosa), para que los ajustes, las especificaciones y la hoja de cálculo puedan leerlas. Un diagrama de flujo de caña no las recibe.

