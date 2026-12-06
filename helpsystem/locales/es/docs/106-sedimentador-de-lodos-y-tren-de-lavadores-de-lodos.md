# Sedimentador de lodos y Tren de lavadores de lodos

El **Sedimentador de lodos** (*Mud Settler*) divide una pulpa en un rebose con un contenido de sólidos fijado (g/L) y una descarga inferior con un contenido de sólidos fijado (%), con el mismo licor en ambos. También sirve como filtro de hidrato. El **Tren de lavadores de lodos** (*Mud Washer Train*) es un tren de decantación en contracorriente con una eficiencia de mezcla por lavador. Resuelve todos los lavadores a la vez y escribe las salidas a la temperatura adiabática.

Con lavadores ideales, la soda que queda con el lodo es igual al resultado del lavado en contracorriente $(R-1)/(R^{N+1}-1)$, donde $R$ es la relación de lavado, con una precisión de 1e-12. Con el digestor del caso del oeste de Pará y seis lavadores con 2.8 t de agua de lavado por t de lodo \[14\], el factor de lodo es 1.36 t/t, dentro del intervalo de 0.7 a 2 t/t del IAI \[15\], y los lavadores recuperan el 98.9 % de la soda soluble. La reversión (gibbsita que precipita sobre el lodo en los lavadores) no se modela; en su lugar, los bloques informan la sobresaturación.

