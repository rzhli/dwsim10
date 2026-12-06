# Descripción general

Las herramientas de alúmina modelan una refinería Bayer para bauxita gibbsítica con digestión a baja temperatura, desde la bauxita hasta la alúmina calcinada y alrededor del ciclo del licor. Forman parte de la edición Patreon, para los miembros Premium y Premium+, en la interfaz clásica y en la multiplataforma:

- **Licores Bayer** (*Bayer Liquors*), un paquete de propiedades para los licores de aluminato cáusticos, los minerales de la bauxita, el lodo rojo, el hidrato y la alúmina;

- la utilidad **Análisis de corrientes Bayer** (*Bayer Stream Analysis*), que lee una corriente en las magnitudes de una refinería y escribe una corriente a partir de ellas;

- ocho operaciones unitarias: **Digestor de bauxita** (*Bauxite Digester*), **Sedimentador de lodos** (*Mud Settler*), **Tren de lavadores de lodos** (*Mud Washer Train*), **Tren de precipitadores** (*Precipitator Train*), **Calcinador de hidrato** (*Hydrate Calciner*), **Evaporador de licor** (*Liquor Evaporator*), **Caustificador Bayer** (*Bayer Causticizer*) y la **Remoción de oxalato** (*Oxalate Removal*), que se basan en la base de las operaciones unitarias de celulosa y papel;

- el caso *Gibbsitic bauxite alumina refinery* de la Biblioteca de casos (*Case Library*), que las une.

Las herramientas cubren la bauxita gibbsítica y la digestión a unos 140 a 150 °C. La digestión a alta temperatura de bauxita boehmítica y diaspórica, la distribución de tamaño de partícula del hidrato, la molienda y la clasificación no se modelan.

#### Convenciones del licor {#convenciones-del-licor-.unnumbered}

Las magnitudes del licor siguen la convención norteamericana, todas a 25 °C:

- **C (cáustico):** NaOH y aluminato de sodio, como g/L de $\ce{Na2CO3}$;

- **A (alúmina):** la alúmina disuelta, como g/L de $\ce{Al2O3}$;

- **S (soda total):** C más el carbonato de sodio, como g/L de $\ce{Na2CO3}$;

- **A/C** y **C/S**, y la relación molar $\alpha_{c}=0.96197/(A/C)$.

