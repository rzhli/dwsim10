# Neutralizador cáustico (*Caustic Neutralizer*)

El aceite y la lejía entran al mezclador de retención, y un separador de discos retira la pasta jabonosa. Si el agua de lavado está conectada, un segundo separador lava el aceite.

- **Reacciones:** la lejía neutraliza primero el ácido fosfórico y después los ácidos grasos libres, hasta los ácidos grasos libres residuales dados (0.03 %).

- **Aceite neutro en la pasta jabonosa:** el bloque lo toma del exceso de lejía con la tabla de Logan \[18\], o el usuario da el factor de refinación. Una parte del exceso de lejía (67 % por defecto) saponifica aceite neutro a jabón y glicerol, lo que da los factores de refinación reales de la misma tabla.

- **Separador y lavado:** después del separador, el aceite conserva 10 ppm de fósforo y 250 ppm de jabón, y después del lavado, 2 ppm y 40 ppm. El aceite neutro conserva 0.5 % de humedad.

- **Energía:** las entalpías de las corrientes de DWSIM no incluyen las entalpías de formación, por lo que el bloque suma los calores de reacción: $-$<!-- -->55.84 kJ/mol por ácido graso, $-$<!-- -->156.6 kJ/mol para el $\ce{H3PO4}$, y tres neutralizaciones por triglicérido saponificado.

El bloque no cambia la corriente de lejía. Informa el exceso de lejía y el flujo de lejía que da el exceso objetivo, para que el usuario pueda fijar la lejía o usar un ajuste. También informa la concentración de la lejía en % en peso, Baumé y normalidad, los factores de refinación, la pérdida de refinación, el rendimiento, el jabón y el fósforo en el aceite neutro, la pasta jabonosa, el calor de reacción y los tamaños. Para el aceite con 2.5 % de FFA de Logan \[18\] con 5, 40 y 80 % de exceso, los factores de refinación reales son 1.85, 1.61 y 1.81, frente a 1.86, 1.61 y 1.81.

