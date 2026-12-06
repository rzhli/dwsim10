# Blanqueador de aceite (*Oil Bleacher*)

El aceite y la tierra de blanqueo entran a un blanqueador al vacío, y un filtro separa el aceite blanqueado de la tierra agotada.

- **Color, clorofila e índice de peróxido:** las corrientes no los llevan, por lo que son datos de entrada del bloque, y el bloque da sus valores a la salida con la isoterma de Freundlich relativa $(1-r)/m = \alpha\,r^{b}$, donde $r$ es la fracción que queda y $m$ la dosis de arcilla en % del aceite \[19\]. Con $b = 1$, los valores por defecto de $\alpha$ reproducen el blanqueo de Medina-Juárez y Gámez-Meza \[19\]. Ajuste $\alpha$ y $b$ a los datos de la arcilla.

- **Lo que retiene la tierra:** todo el jabón, los fosfátidos hasta el fósforo dado (2 ppm) y una parte de los tocoferoles (8.26 %).

- **Aumento de los ácidos grasos libres:** la tierra activada con ácido aumenta los ácidos grasos libres (0.106 puntos por defecto) por hidrólisis de los triglicéridos, por lo que el diagrama de flujo necesita glicerol.

- **Tierra agotada y agua:** la tierra agotada retiene 30 % de aceite, el aceite blanqueado conserva 0.05 % de humedad, y el resto del agua va al vacío.

El bloque informa la dosis de arcilla, el color, la clorofila y el índice de peróxido del aceite blanqueado, el flujo y la dosis de arcilla para un color rojo objetivo, el fósforo, el jabón, los ácidos grasos libres y los tocoferoles, la tierra agotada y el aceite que se pierde con ella, el rendimiento, la carga térmica y el volumen.

