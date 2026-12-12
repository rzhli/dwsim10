# Parámetros

| Grupo | Parámetros |
|:---|:---|
| Tipo | lecho (agitado o en reposo), solventes |
| Secador y lote | área calentada en contacto con el lecho, sólido seco por lote, tiempo de carga y descarga |
| Operación | temperatura de la pared, presión de la cámara, solvente objetivo en el producto, temperatura límite del producto |
| Lecho | densidad aparente y conductividad térmica del lecho seco, capacidad calorífica del sólido, diámetro de las partículas |
| Agitación | velocidad del agitador, número de mezcla (indicado o calculado con una correlación), diámetro del secador |
| Contacto | coeficiente de contacto (cero para que se calcule), cobertura de la superficie, coeficiente de acomodación, conductividad térmica y capacidad calorífica del vapor |

El número de mezcla es propio de un secador y de su agitador. Se puede indicar, cuando se ajustó a una curva de secado del equipo, o tomar de las leyes de potencia del trabajo original \[1\], que lo correlacionan con el número de Froude del agitador:



\[
N_{mix}=C\,\mathrm{Fr}^{x}\qquad\mathrm{Fr}=\frac{\left(2\pi n\right)^{2}D}{2g}
\]


donde $D$ es el diámetro del disco o del tambor.

| Secador                       | $C$ | $x$ |
|:------------------------------|:-----:|:-----:|
| Secadores de discos           |  25   | 0.20  |
| Secadores de tambor rotatorio |  16   | 0.20  |
| Secadores de paletas          |   9   | 0.05  |

Los valores hallados en ese trabajo van de 2 a 25. Un valor constante de 7 describe sus curvas de velocidad de secado con un margen de alrededor del 50 %, de modo que el número de mezcla importa menos que el coeficiente de contacto y el contenido de solvente. El valor predeterminado del bloque es un valor indicado de 10.

