# Secador rotatorio de DDG (*DDG Rotary Drum Dryer*)

El bloque es un tambor rotatorio de fuego directo y en cocorriente que seca la torta húmeda y el jarabe hasta obtener DDG. Entran la alimentación y el gas caliente de un quemador; salen el DDG y los gases de escape.

- **Producto:** el DDG conserva todos los sólidos y el agua de la humedad del producto, y sale a la temperatura del producto (95 °C por defecto; 93 a 102 °C en plantas \[15\]).

- **Gases de escape:** el agua evaporada, los compuestos volátiles de la alimentación y el gas caliente salen a la temperatura de los gases de escape. El agua se cuenta como vapor, porque permanece como vapor a su baja presión parcial incluso por debajo de 100 °C.

- **Pérdida de calor (*Heat loss*):** el 5 % del calor que cede el gas se pierde a través de la carcasa y los ciclones (una estimación).

- **Reciclo de producto:** el producto seco reciclado no cambia el balance. Fija la humedad de la alimentación mezclada en el tambor y la carga del tambor.

- **Tamaño del tambor:** la velocidad de capa delgada de Newton de Bhadra et al. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/min a la temperatura media del gas, da el tiempo hasta la humedad del producto, y la retención dividida por la densidad aparente y el llenado da el volumen del tambor (una estimación).

#### Datos de entrada {#datos-de-entrada-5-.unnumbered}

- **Humedad del producto** (10 % por defecto), **temperatura del producto** y **reciclo de producto**.

- **Especificación (*Specification*):** la temperatura de los gases de escape, para la que el bloque resuelve el flujo de gas y lo escribe en la corriente de gas caliente (que entonces debe ser una alimentación del diagrama de flujo), o el flujo de la corriente de gas caliente, para el que resuelve la temperatura de los gases de escape.

- **Pérdida de calor** (*Heat loss*), **densidad aparente del producto** y **llenado del tambor**.

#### Resultados {#resultados-25-.unnumbered}

El bloque informa el flujo y la humedad del producto, la humedad de la alimentación mezclada, el flujo y las temperaturas del gas, el agua y los volátiles evaporados, el punto de rocío del agua y la humedad relativa de los gases de escape, el calor del gas por encima de 25 °C (la carga del quemador sobre el poder calorífico inferior), el calor por kg de agua, la pérdida de calor, la velocidad y el tiempo de secado, y el volumen del tambor. Advierte cuando el gas entra por encima de 593 °C, el límite de incendio de Kingsly et al. \[15\], cuando la alimentación es más húmeda que el 65 a 68 % con el que la mezcla se pega a los álabes, y cuando los gases de escape están a menos de 10 K de su punto de rocío.

Para el ejemplo de US 10,605,528 \[17\], en el que 51,429 y 77,143 lb/h de alimentación con 65 % de humedad se secan hasta 12 % con el gas a 700 °F y los gases de escape a 190 °F, el bloque da 3045 kJ por kg de agua, 2.5 y 1.3 % por debajo de los 3122 y 3085 kJ/kg de la patente, y los flujos de producto quedan dentro del 0.2 %.

