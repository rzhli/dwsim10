# Descripción general

La herramienta Análisis PVT (*PVT Analysis*) lleva un fluido de yacimiento desde su informe PVT de laboratorio hasta un modelo de ecuación de estado que pueden usar el diagrama de flujo y un simulador de yacimientos. Hace cuatro cosas:

1.  Caracteriza el fluido: el extremo pesado de la composición informada (C7+ o una fracción posterior) se divide en fracciones de número de carbono único, cada una recibe propiedades críticas, y las fracciones se agrupan en unos pocos pseudocomponentes.

2.  Simula los experimentos del informe PVT con una ecuación de estado cúbica: presión de saturación, expansión a composición constante, liberación diferencial, agotamiento a volumen constante, prueba de separador y prueba de hinchamiento, con las viscosidades del petróleo y del gas.

3.  Ajusta propiedades de las fracciones pesadas a los datos medidos por regresión, e informa qué tan bien determinan los datos cada variable ajustada.

4.  Calcula la presión mínima de miscibilidad del fluido con un gas de inyección.

5.  Envía el fluido al diagrama de flujo (componentes, paquete de propiedades y una corriente) y lo escribe para un simulador de yacimientos, como modelo composicional o como tablas black-oil.

La herramienta forma parte de la edición Patreon, para los miembros Premium y Premium+. Es el elemento **Análisis PVT** (*PVT Analysis*) del menú **Herramientas** (*Tools*) del diagrama de flujo, en la interfaz clásica y en la multiplataforma. La ventana se abre para cualquier usuario; **Ejecutar** (*Run*), **Ajustar** (*Fit*), **Enviar al diagrama de flujo** (*Send to flowsheet*) y **Exportar** (*Export*) requieren la membresía.

La herramienta tiene sus propios cálculos de equilibrio de fases. No dependen del algoritmo de flash seleccionado en el diagrama de flujo, y la herramienta no lo cambia.

