# La ventana

Las entradas están a la izquierda y los resultados a la derecha. **Nuevo estudio** (*New study*), **Cargar estudio** (*Load study*) y **Guardar estudio** (*Save study*) están arriba. Un estudio contiene todo lo que muestra la ventana (composición, caracterización, experimentos con sus tablas medidas, pesos y el fluido ajustado) en un archivo con la extensión `.dwpvt`. Si hay un estudio con el nombre del diagrama de flujo, guardado junto a él, se carga cuando se abre la ventana.

Las temperaturas, presiones y densidades se muestran en el sistema de unidades del diagrama de flujo. Las demás magnitudes tienen la unidad escrita en su etiqueta.

#### Fluido y caracterización

Ecuación de estado (*Equation of state*):  
Peng-Robinson, Peng-Robinson 1978 o Soave-Redlich-Kwong, siempre con traslación de volumen.

Temperatura del yacimiento (*Reservoir temperature*):  
la temperatura de los experimentos que no indican la suya.

Extremo pesado (*Heavy end*):  
el nombre, la cantidad, la masa molar y la gravedad específica de la última fracción del informe. La cantidad está en la base de la composición.

Forma de la distribución y masa molar mínima (*Distribution shape and lowest molar mass*):  
los dos parámetros de la distribución gamma de masa molar que divide el extremo pesado. Una forma de 1 es la distribución exponencial, la opción habitual cuando el informe no tiene un análisis extendido. La masa molar mínima por defecto es 90 g/mol para un C7+.

Último número de carbono de la división (*Last carbon number of the split*):  
las fracciones van desde el primer número de carbono del extremo pesado hasta este, y la última fracción contiene lo que queda.

Pseudocomponentes del extremo pesado (*Pseudocomponents of the heavy end*):  
el número de grupos en los que se agrupan las fracciones. Con cero, se conservan todas las fracciones. Cinco es una opción habitual para el trabajo de proceso y de yacimientos.

Propiedades críticas de las fracciones (*Critical properties of the fractions*):  
Kesler-Lee, Twu o Riazi-Daubert.

Constante de interacción del metano (*Methane interaction constant*):  
la constante de la regla que da el parámetro de interacción del metano con cada fracción pesada. El valor recomendado es 0.18, y con cero estos pares quedan sin parámetros de interacción.

Modelo de viscosidad (*Viscosity model*):  
Lohrenz-Bray-Clark, la correlación de los simuladores composicionales de yacimientos, o el modelo de estados correspondientes de Pedersen.

#### Composición

Una fila por componente, con su cantidad en cualquier base (porcentaje molar o fracción molar). Se reconocen los nombres de los componentes habituales de un informe PVT: N2, CO2, H2S, C1, C2, C3, i-C4, n-C4, i-C5, n-C5 y C6. Una fila con masa molar y gravedad específica es una fracción de petróleo que el informe da por separado (un C7, C8 o C9 de un análisis extendido, por ejemplo). Las filas se pueden pegar desde una hoja de cálculo.

#### Experimentos y datos medidos

La lista de la izquierda del grupo selecciona un experimento, **Quitar** (*Remove*) lo elimina, y **Agregar** (*Add*) crea uno del tipo elegido en la segunda lista. Cada experimento tiene un nombre, una temperatura (vacía para la temperatura del yacimiento), sus valores medidos individuales y una tabla con una fila por presión. Las celdas vacías son valores que no se midieron. Las filas se pueden pegar desde una hoja de cálculo, con Ctrl+V en la interfaz clásica y con el botón **Pegar** (*Paste*) en la multiplataforma.

En los experimentos que comienzan en el punto de saturación, la primera fila de la tabla es ese punto: su presión es la presión de saturación medida.

Presión de saturación (*Saturation pressure*):  
el punto de burbuja o el punto de rocío a la temperatura del experimento, y la densidad del fluido en ese punto.

Expansión a composición constante (*Constant composition expansion*):  
el fluido se expande en una celda cerrada. Columnas: volumen relativo (volumen total sobre el volumen a la saturación), la función Y de un petróleo por debajo de su punto de burbuja, la densidad, el factor Z y la compresibilidad de la fase única por encima de la saturación, y el volumen de líquido como fracción del volumen a la saturación para un gas condensado.

Liberación diferencial (*Differential liberation*):  
el petróleo se agota por etapas a la temperatura del yacimiento y el gas de cada etapa se retira. Columnas: el volumen de petróleo y el gas acumulado retirado, ambos referidos al volumen de petróleo en el punto de burbuja, la densidad del petróleo, el factor Z, el factor de volumen y la gravedad específica del gas, los habituales Rs, Bo y Bt, que se refieren al petróleo residual en condiciones estándar, y las viscosidades del petróleo y del gas. Las presiones por encima del punto de burbuja dan filas de petróleo subsaturado, que es como se suele tabular la viscosidad del petróleo en un informe. Las filas van en orden descendente de presión.

Agotamiento a volumen constante (*Constant volume depletion*):  
la celda se agota por etapas y se retira gas hasta que el volumen vuelve al volumen a la presión de saturación. Columnas: el volumen de líquido como fracción de la celda, los moles acumulados producidos como fracción de los moles iniciales, el factor Z del gas, el factor Z bifásico y la composición del gas producido.

Prueba de separador (*Separator test*):  
una etapa o más en serie que terminan en el tanque de almacenamiento. La tabla tiene una fila por etapa, con su presión y su temperatura. Valores: la relación gas-petróleo de cada etapa y la total, el factor volumétrico de formación en el punto de burbuja, la densidad del petróleo en tanque y la gravedad específica del gas.

Prueba de hinchamiento (*Swelling test*):  
un gas de inyección, escrito como `component=amount, ...`, se agrega al petróleo por pasos. Columnas: la fracción molar de gas en la mezcla, la presión de saturación, el factor de hinchamiento (volumen saturado sobre el volumen saturado del petróleo original) y la densidad a la saturación.

Presión mínima de miscibilidad (*Minimum miscibility pressure*):  
la presión más baja a la que el gas de inyección, escrito como en la prueba de hinchamiento, se vuelve miscible con el petróleo tras contactos repetidos. El experimento toma la primera presión de la búsqueda, que debe estar por debajo de la respuesta, y un valor medido cuando lo hay (de una prueba de tubo delgado). El resultado está en la pestaña Resumen, con el tipo de desplazamiento, y la pestaña Experimentos muestra la línea de unión más corta en función de la presión. La búsqueda tarda desde unos segundos hasta cerca de medio minuto, y un ajuste no la repite.

La expansión a composición constante también tiene una columna de viscosidad para la fase única, y el agotamiento a volumen constante, una para el gas.

#### Ajuste a los datos medidos

La primera lista tiene las variables que un ajuste puede mover, con una casilla y los límites de cada una. La segunda lista tiene el peso de cada magnitud medida. **Pasos sugeridos** (*Suggested steps*) ejecuta el ajuste en un orden por etapas, y **Puntos de partida** (*Starting points*) lo repite desde varios valores iniciales y conserva el mejor resultado.

#### Acciones y resultados

**Ejecutar** (*Run*) caracteriza el fluido y simula todos los experimentos. **Ajustar** (*Fit*) ejecuta la regresión y conserva el fluido ajustado en el estudio; **Descartar ajuste** (*Discard fit*) vuelve a la caracterización. **Enviar al diagrama de flujo** (*Send to flowsheet*) y **Exportar** (*Export*) se describen más adelante.

Resumen (*Summary*):  
una fila por magnitud medida de cada experimento, con el número de puntos, la desviación absoluta media y la mayor, y las notas del ajuste.

Fluido (*Fluid*):  
los componentes del modelo con sus fracciones molares, masas molares, propiedades críticas, factores acéntricos y traslaciones de volumen.

Experimentos (*Experiments*):  
la tabla simulada del experimento seleccionado junto a los valores medidos, y un gráfico de la magnitud seleccionada en función de la presión.

Registro (*Log*):  
los mensajes de la sesión.

