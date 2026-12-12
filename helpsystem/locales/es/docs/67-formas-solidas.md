# Formas sólidas

Un compuesto que cristaliza en más de una forma (polimorfos) puede tener la lista de sus formas. La lista se introduce en el editor de compuestos, en el grupo de sólidos, en el campo **Formas sólidas (polimorfos)** (*Solid forms (polymorphs)*). Cada forma se escribe como su nombre, el punto de fusión en K, la entalpía de fusión en kJ/mol y, opcionalmente, el cambio de capacidad calorífica en la fusión en J/(mol.K) y la densidad en kg/m<sup>3</sup>, separados por punto y coma, con una barra vertical entre las formas:

    Form I; 441.75; 28.1 | Form II; 429.55; 27.6

La lista por sí sola no cambia ningún cálculo. El campo **Forma sólida en uso** (*Solid form in use*), justo debajo, toma el nombre de una de las formas y copia sus datos en el punto de fusión, la entalpía de fusión y el cambio de capacidad calorífica del compuesto, que luego usan todos los cálculos sólido-líquido de la simulación: los flashes con sólidos, el Cristalizador y esta herramienta.

Cada forma tiene su propio lado derecho en la ecuación [1 (Cómo se calcula la solubilidad)](61-como-se-calcula-la-solubilidad.md#eq:solscreen_sle). A una temperatura dada, la forma con el valor más bajo es la estable, y es también la menos soluble; una forma metaestable se disuelve más. Dos formas son monotrópicas cuando la misma es estable hasta su punto de fusión, y enantiotrópicas cuando la forma estable cambia a una temperatura de transición inferior a ambos puntos de fusión.

Con un nombre en **Forma sólida del soluto** (*Solid form of the solute*), el estudio se calcula para esa forma, sea cual sea la forma en uso del compuesto. Cuando el soluto tiene formas, la pestaña Mensajes muestra la forma estable a la temperatura baja, cuántas veces más solubles son allí las otras formas, y para cada par si es monotrópico o enantiotrópico, con la temperatura de transición. El Cristalizador tiene la misma opción en su campo **Crystal Form**.

La comparación entre formas se basa solo en sus datos de fusión. Pequeños errores en las entalpías de fusión desplazan una temperatura de transición en decenas de kelvin, por lo que una transición calculada aquí es una indicación que debe confirmarse experimentalmente. La forma en uso no cambia por sí sola cuando la temperatura cruza una transición.

