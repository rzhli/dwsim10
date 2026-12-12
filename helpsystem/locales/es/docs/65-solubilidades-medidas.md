# Solubilidades medidas

Las solubilidades medidas se escriben una por línea, como el solvente, la temperatura en la unidad del diagrama de flujo y la fracción molar del soluto en la solución saturada, separados por punto y coma:

    Ethanol; 25; 0.024
    Ethanol; 40; 0.050
    Toluene; 25; 0.29

El separador decimal es el del sistema operativo. El solvente debe ser un compuesto de la simulación, con su nombre tal como lo muestra el diagrama de flujo. Los puntos aparecen como marcadores en el gráfico de las curvas de solubilidad, en el color de la curva de su solvente, y en la pestaña Medido (*Measured*).

El coeficiente de actividad de un punto medido es el que los datos de fusión implican para él, el lado derecho de la ecuación [1 (Cómo se calcula la solubilidad)](61-como-se-calcula-la-solubilidad.md#eq:solscreen_sle) dividido por la fracción molar medida. Si se compara con el del modelo, se ve si una desviación proviene de los parámetros de interacción. Cuando los dos concuerdan y las solubilidades siguen difiriendo de otras fuentes, hay que revisar los datos de fusión.

