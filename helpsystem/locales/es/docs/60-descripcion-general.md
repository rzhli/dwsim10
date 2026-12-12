# Descripción general

La herramienta Solubilidad y cribado de solventes (*Solubility and Solvent Screening*) calcula cuánto de un compuesto sólido se disuelve en los demás compuestos de un diagrama de flujo, con el paquete de propiedades de la simulación. Responde a las preguntas que surgen cuando se diseña una cristalización: qué solvente disuelve mejor el producto en caliente y peor en frío, cómo cambia la solubilidad con la temperatura, y cuánto producto saca de la solución un antisolvente.

La herramienta no necesita corrientes ni operaciones unitarias. Trabaja con los compuestos y con un paquete de propiedades del diagrama de flujo abierto, y no cambia la simulación.

La herramienta forma parte de la edición Patreon, para los miembros Premium+. Es el elemento **Solubilidad y cribado de solventes** (*Solubility and Solvent Screening*) del menú **Utilidades** (*Utilities*) del diagrama de flujo, en la interfaz clásica y en la multiplataforma.

#### Lo que se necesita

Un soluto con datos de fusión:  
el compuesto debe tener un punto de fusión y una entalpía de fusión. La lista de solutos muestra solo los compuestos que tienen ambos, con el punto de fusión más alto primero.

Los solventes como compuestos de la simulación:  
la herramienta evalúa los compuestos que ya están en el diagrama de flujo. Agregue los solventes candidatos a la simulación antes de abrirla.

Un paquete de propiedades que describa el líquido:  
un modelo de coeficientes de actividad (NRTL, UNIQUAC, UNIFAC y similares) o una ecuación de estado. Con NRTL y UNIQUAC, el resultado depende de los parámetros de interacción de cada par soluto-solvente.

