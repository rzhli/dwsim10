# Envío del fluido al diagrama de flujo

**Enviar al diagrama de flujo** (*Send to flowsheet*) escribe el fluido de la última ejecución o del último ajuste en el diagrama de flujo abierto:

- los componentes definidos se convierten en compuestos de la base de datos, y los pseudocomponentes se convierten en pseudocomponentes de petróleo, todos con las propiedades críticas, los factores acéntricos y las masas molares del fluido;

- un paquete de propiedades de la ecuación de estado del estudio, con la etiqueta `PVT Analysis`, recibe todos los parámetros de interacción y las traslaciones de volumen;

- una corriente de materia con la etiqueta `PVT fluid` recibe la composición, a la temperatura del yacimiento y la presión de saturación.

Si se envía de nuevo, se actualizan los mismos compuestos, el paquete y la corriente. El algoritmo de flash del diagrama de flujo no se cambia. Muy cerca del punto crítico del fluido, el flash del diagrama de flujo puede diferir del de la herramienta.

