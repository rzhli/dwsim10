# Neutralizador de AN

El amoníaco, el ácido nítrico y cualquier solución de reciclo o agua se mezclan en el neutralizador, y $\ce{NH3 + HNO3 -> NH4NO3}$ convierte la alimentación limitante hasta la conversión fijada en el bloque. El calor de reacción proviene de las entalpías del paquete y de las entalpías de formación de DWSIM. En modo adiabático, la solución hierve a la presión del neutralizador, y el agua sale como vapor con el nitrato de amonio de la disociación y el amoníaco libre. Con una temperatura de salida fija, la corriente de energía recibe el calor.

El bloque informa el AN producido y su concentración, el vapor y el vapor por t de AN, el NH<sub>3</sub>, el HNO<sub>3</sub> y el AN del vapor, el NH<sub>3</sub> y el nitrógeno perdidos por t de AN, el ácido o el amoníaco libre de la solución, su actividad del agua, la temperatura de cristalización y el margen hasta ella, la carga térmica y, con un volumen, el tiempo de residencia. Advierte por encima del límite de temperatura (180 °C de forma predeterminada), cuando la solución se vuelve ácida y cuando el margen hasta la cristalización es pequeño (10 K de forma predeterminada).

**Verificaciones:** Las verificaciones son los casos de validación de las fuentes:

- **Lazo de US 4,645,656:** 5.31 t/h de NH<sub>3</sub> y 36.46 t/h de ácido al 54 % a 65 °C con 299.52 t/h de la solución al 59.86 % a 155 °C salen a 177.7 °C (patente 180 °C) y 59.85 %. La patente indica 4.6 bar para el lazo, pero a 4.6 bar esa solución herviría (punto de burbuja 5.98 bar), por lo que la verificación se realiza a 10 bar.

- **Estados del BREF:** A 4 bar con ácido al 55 %, la salida es de 176.3 °C y 74.9 % con las alimentaciones a 25 °C, y de 182.6 °C y 79.5 % con las alimentaciones a 65 °C. El estado del BREF de 180 °C y 76 % queda entre ambos, porque el BREF no da las temperaturas de alimentación. Un reactor tubular con ácido al 63 % a 60 °C da 96.7 % a 1 atm (BREF 97 %).

- **Flashes de US 4,645,656, Tabla I:** Si una solución a 180 °C se somete a flash en una etapa hasta 0.085 a 0.2 bar, alcanza de 0.5 a 1.1 % por encima de las concentraciones impresas.

- **Planta del BREF a 4 bar con ácido al 60 %:** El vapor del neutralizador, menos el precalentamiento de las alimentaciones y un evaporador de 0.3 bar hasta 96 %, deja 218 kg de vapor de 5 bar por t de AN, mientras que el BREF da un neto de 190 kg/t.

- **Pérdidas de nitrógeno de AP-42:** Con alimentaciones estequiométricas, solo la disociación envía NH<sub>3</sub> al vapor (277 mg/kg a 4 bar). Con un exceso de 0.5 % de NH<sub>3</sub> el neutralizador pierde 1.0 kg de NH<sub>3</sub> por t, dentro de los 0.43 a 18 kg/t de AP-42 \[14\]. Un evaporador de 0.3 bar de 76 a 98 % pierde como máximo 0.63 kg de NH<sub>3</sub> por t por la disociación (AP-42: 0.27 a 16.7 kg/t).

