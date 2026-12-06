# Electrolizador de membrana

El Electrolizador de membrana (*Membrane Electrolyzer*) es la sala de celdas de una planta de cloro-álcali de membrana. La salmuera alimenta los compartimentos anódicos y la soda cáustica diluida (o el agua) los compartimentos catódicos de todas las celdas; el bloque devuelve el cloro, el hidrógeno, la salmuera agotada y la soda cáustica, y escribe la potencia de CC en una corriente de energía y el calor a agregar en otra.

**Corriente:** El flujo de electrones es el número de electrolizadores por las celdas por electrolizador por el área de membrana por la densidad de corriente, dividido por la constante de Faraday. Si la carga se define por la producción de cloro, el bloque calcula la corriente.

**Balance de materia:** En el cátodo, el agua da hidrógeno e hidróxido. La eficiencia de corriente cáustica es la fracción de la corriente que el Na$^+$ transporta a través de la membrana, con el número de transporte de agua por Na$^+$. El hidróxido que vuelve al anolito se neutraliza con el HCl de la salmuera y con el ácido de la reacción secundaria anódica de oxígeno (2 $\ce{H2O}$ = $\ce{O2}$ + 4 $\ce{H+}$ + 4 e$^-$, una fracción de la corriente que fija el usuario); lo que queda forma clorato hasta la tasa fijada y luego oxígeno. Por lo tanto, el oxígeno en el cloro es un resultado: 1.7 % vol sin ácido y 0.76 % vol con salmuera acidificada a 96.5 % de eficiencia de corriente, dentro de los rangos del BREF de 1.5 a 2.0 y de 0.5 a 1.0 % vol.

**Voltaje:** El valor predeterminado es la recta del factor k $V = U_0 + K j$, con $U_0$ a 90 °C, 32 % de NaOH y 210 g/L de NaCl, corregida por el cambio del voltaje reversible en otras condiciones. El modo detallado suma el voltaje reversible, los sobrepotenciales de Tafel de ambos electrodos y las caídas óhmicas de la membrana y de la estructura. El voltaje reversible usa el voltaje estándar de CODATA (2.1883 V a 25 °C) y las actividades del paquete, e incluye el sodio transportado a través de la membrana, que una patente denomina potencial de membrana.

**Energía:** Ambos compartimentos salen a una misma temperatura. En modo adiabático, el bloque calcula la temperatura a la que las salidas llevan la entalpía de entrada más la potencia de CC; con una temperatura fija, informa el calor a agregar. Informa el voltaje termoneutro (gases secos y agua líquida), el calor Joule y el calor que absorbe el vapor de agua de los gases húmedos, y la energía por tonelada de cloro y de NaOH, en CC y en CA.







| Sala de celdas bipolar de la Tabla 2.2 del BREF, 6 kA/m<sup>2</sup>, 90 °C | Bloque | Referencia |
|:---|:---|:---|
| voltaje de celda | 3.19 V | 3.2 V |
| energía de CC | 2500 kWh/t | 2600 kWh/t |
| energía de CA (rectificador de 97 %) | 2577 kWh/t | 2279 a 3000, mediana 2573 |
| voltaje termoneutro, gases secos | 2.36 V | 2.31 V a 25 °C |
| voltaje detallado a 3 kA/m<sup>2</sup> | 2.77 V | 2.70 a 2.77 V (US 8,535,509) |
| soda cáustica, salmuera agotada | 32.8 %, 198 g/L | 32 $\pm$ 1 %, 200 a 210 g/L |



