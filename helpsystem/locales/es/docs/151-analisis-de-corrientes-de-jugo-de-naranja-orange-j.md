# Análisis de corrientes de jugo de naranja (*Orange Juice Stream Analysis*)

La utilidad está en el menú Utilidades (*Utilities*). Trabaja con la composición global de una corriente, por lo que no necesita que la corriente esté calculada, e informa:

- **El suero (agua y sólidos solubles):** el Brix, que cuenta todos los sólidos solubles, por lo que es el Brix corregido por acidez del laboratorio de la planta; los azúcares totales, la sacarosa, la glucosa y la fructosa; la acidez como ácido cítrico; los no azúcares; y la relación Brix/ácido. La pulpa no es un soluto.

- **La densidad del suero a 20 °C:** la de la solución de sacarosa del mismo Brix.

- **La corriente:** agua, sólidos solubles, sólidos insolubles, aceite (los terpenos, el linalool y los aldehídos) y etanol, en %.

- **Aceite recuperable:** el volumen del aceite a 845 kg/m$^3$ sobre el volumen de la corriente a 20 °C, y la fracción de d-limoneno del aceite.

- **Aroma:** etanol, metanol, acetaldehído, los ésteres, los aldehídos y el linalool, en mg/kg.

- **Flujos:** los sólidos solubles y el concentrado a 66 Brix que producen.

La utilidad también escribe una corriente a partir de las magnitudes del laboratorio de la planta: el Brix o la humedad, la acidez, los no azúcares, la distribución de azúcares, los sólidos insolubles, el aceite y su perfil (aceite de cáscara prensado en frío o aceite de esencia, Orange Book, Tabla 8.1 \[11\]), el etanol y cuatro compuestos del aroma. Nueve preajustes cubren una planta: la fruta (composición del USDA), el jugo de concentración simple a 11.5 Brix, el FCOJ a 66 Brix, la esencia de fase acuosa, el aceite de esencia, el aceite de cáscara prensado en frío, la emulsión del extractor, el residuo de cáscara y los pellets. Reemplácelos con los datos de la planta.

Como las otras herramientas de análisis de corrientes, la utilidad copia la tabla de la corriente seleccionada, la exporta a un archivo CSV o de texto, y exporta una tabla con una columna para cada corriente de materia.

