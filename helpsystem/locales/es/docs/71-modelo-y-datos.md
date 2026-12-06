# Modelo y datos

El modelo es COSMO-SAC \[1\] con la parametrización GMHB1808 del Laboratorio Virtual de Predicción de Propiedades de la UFRGS (LVPP) \[2\]. La superficie de cada molécula se divide en segmentos. Dos segmentos en contacto tienen una energía que crece con la diferencia entre sus densidades de carga $\sigma_{m}$ y $\sigma_{n}$,



\[
\Delta W_{mn}=\frac{f_{pol}\,\alpha}{2}\left(\sigma_{m}+\sigma_{n}\right)^{2}+c_{HB}\,\max\left(0,\sigma_{acc}-\sigma_{HB}\right)\min\left(0,\sigma_{don}+\sigma_{HB}\right)
\]


donde el segundo término se suma cuando un segmento pertenece a un donador de enlace de hidrógeno y el otro a un aceptor. Los donadores son los átomos de hidrógeno unidos al oxígeno, con una clase para el agua y otra para los demás compuestos. Los aceptores son los átomos de oxígeno, nitrógeno y flúor, en cuatro clases: agua, átomos unidos al hidrógeno, átomos unidos a un solo átomo (como en las cetonas y los nitrilos) y átomos unidos a dos o más átomos (como en los éteres, los ésteres y las aminas terciarias). Cada par de clases tiene su propia constante $c_{HB}$. El coeficiente de actividad de un compuesto es la suma, sobre sus segmentos, de la diferencia entre los coeficientes de actividad de segmento en la mezcla y en el compuesto puro, más un término de Flory-Huggins basado en los volúmenes moleculares.

Los perfiles sigma son los de la base de datos de perfiles sigma del LVPP, versión 20.06, calculados con GAMESS al nivel HF/TZVP \[2\]. La base de datos se distribuye bajo la licencia MIT y contiene 1,755 moléculas, entre ellas los solventes comunes, el agua, los gases livianos, el ibuprofeno y el paracetamol.

La fase vapor, las entalpías y las demás propiedades se calculan como en los demás paquetes de coeficientes de actividad. La entalpía de exceso proviene de la derivada con respecto a la temperatura de los coeficientes de actividad.

