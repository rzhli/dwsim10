# Limitaciones

- Un diagrama de flujo que se resuelve en el origen puede requerir trabajo para resolverse en DWSIM. Los dos programas difieren en sus algoritmos de columnas, en cómo hacen converger los reciclos y en los parámetros de sus paquetes de propiedades. Lea primero los errores de la página Construir y las observaciones de la página Unidades.

- Los resultados difieren donde difieren los modelos de propiedades. La comparación de la página Construir muestra en cuánto.

- Un archivo de palabras clave de PRO/II contiene la entrada del caso y no tiene resultados, por lo que no hay con qué comparar la solución, y una unidad que queda como marcador de posición no tiene valores que pasar aguas abajo.

- Los componentes hipotéticos y de petróleo se crean a partir de las propiedades del archivo cuando están la masa molar, el punto de ebullición y la densidad. Si no están, hay que crearlos a mano.

- La cinética se convierte para las reacciones de ley de potencias. Las demás expresiones de velocidad se conservan como texto en la conversión para que usted las introduzca en DWSIM.

- Las columnas con extracciones laterales, pumparounds o despojadores laterales quedan como marcadores de posición.

- Los datos dinámicos, los costos, el dimensionamiento de equipos y los estudios del origen (sensibilidad, optimización, estudios de caso) no se importan.

- Las posiciones de las unidades en el dibujo se conservan cuando el archivo las tiene. Cuando no las tiene, la opción de reparación de la página Construir distribuye el diagrama de flujo.

