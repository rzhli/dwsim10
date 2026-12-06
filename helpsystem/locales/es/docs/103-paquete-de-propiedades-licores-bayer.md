# Paquete de propiedades Licores Bayer

El paquete se basa en la base de coeficientes de actividad de DWSIM. Lee el licor como agua y sales disueltas (NaOH, aluminato de sodio, $\ce{Na2CO3}$, $\ce{Na2SO4}$, NaCl, oxalato de sodio y las sales orgánicas), y los minerales, el hidrato y la alúmina como sólidos.

#### Propiedades {#propiedades-.unnumbered}

- **Densidad:** el agua más los volúmenes molares aparentes del NaOH y del aluminato de sodio (regla de Young), ajustados a los datos de Königsberger et al. \[5\] y Hnědkovský et al. \[6\]. Las demás sales de sodio toman el volumen del NaOH por mol de sodio.

- **Capacidad calorífica:** la correlación de Langa \[3\], a través de SysCAD.

- **Calores de disolución:** la tabla del NaOH de NBS \[4\] en función de la relación agua/sal, y los calores de disolución de las demás sales. El calor de disolución del $\ce{NaAlO2}$ en NaOH diluido concuerda con Coulier y Tremaine \[7\] dentro de 3 kJ/mol.

- **Elevación del punto de ebullición y actividad del agua:** Dewey \[3\], a través de SysCAD, sobre la molalidad de las sales por kg de agua libre. Un licor a T hierve a la presión de saturación del agua a T menos la elevación del punto de ebullición.

- **Solubilidad de la gibbsita:** la alúmina de equilibrio $A^{*}$ de Rosenberg y Healy \[8\], con el efecto del carbonato, el cloruro, el sulfato y el carbono orgánico. Misra \[9\] está disponible como verificación.

- **Solubilidad del oxalato:** Beckham y Grocott \[10\], a través de SysCAD.

- **Viscosidad:** la correlación EMA con la relación de Alexandrov para la molalidad cáustica, y un factor del usuario.

#### Qué esperar {#qué-esperar-3-.unnumbered}







| Verificación | Resultado | Fuente |
|:---|:--:|:--:|
| Densidad, 124 puntos | 2.4 kg/m<sup>3</sup> rms | \[5\] |
| Densidad hasta 573 K | 4.7 kg/m<sup>3</sup> rms | \[6\] |
| Capacidad calorífica, cinco licores | dentro de 0.001 kJ/(kg K) | \[3\] |
| Solubilidad de la gibbsita, columna del modelo de la Tabla 6 | dentro de 0.4 g/L | \[8\] |
| Solubilidad de la gibbsita, 13 licores medidos | 1.0 g/L rms (artículo: 1.2) | \[8\] |
| Elevación del punto de ebullición del flash, 0.2 a 5 bar | dentro de 0.02 K de Dewey | \[3\] |



