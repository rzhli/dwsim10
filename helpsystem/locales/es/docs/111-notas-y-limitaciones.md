# Notas y limitaciones

- El digestor no modela los orgánicos de la bauxita ni la digestión a alta temperatura de la boehmita.

- La reversión en el sedimentador y en los lavadores y la soda adsorbida en el lodo no se modelan.

- La precipitación lleva una superficie de semilla agrupada sin una distribución de tamaño de partícula, y la nucleación no se modela. Al final de un lote, el núcleo de aglomeración sobreestima la aglomeración.

- El paquete mantiene el oxalato de sodio como un compuesto disuelto, por lo que la torta de oxalato lo muestra en su licor.

- El equilibrio de caustificación Bayer (la C/S más alta que puede alcanzar la cal) no se modela; la eficiencia de la cal y la C/S objetivo son datos de entrada.

- Los reactores de conversión de DWSIM con paquetes de coeficientes de actividad, incluido Bayer Liquors, ponen el agua líquida a entalpía cero a 25 °C, por lo que a una reacción que forma agua líquida allí le faltan 44 kJ por mol de agua. Los bloques Bayer lo corrigen por sí mismos.

