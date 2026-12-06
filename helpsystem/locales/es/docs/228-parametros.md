# Parámetros

| Grupo | Parámetros |
|:---|:---|
| Vials and Batch | diámetros exterior e interior del vial, volumen de llenado, viales por lote, tiempo de carga y descarga |
| Formulation | densidad de los solutos, temperaturas de congelación y de nucleación, temperatura de colapso, agua ligada después del secado primario, humedad objetivo y de equilibrio |
| Freezing | temperatura de la bandeja, velocidad de rampa, tiempo de espera, coeficiente de transferencia de calor |
| Primary Drying | temperatura de la bandeja, velocidad de rampa, presión de la cámara, espera después de que desaparece el hielo, $K_{C}$, $K_{P}$, $K_{D}$, $R_{0}$, $A_{1}$, $A_{2}$, conductividad térmica del hielo, capacidad del equipo |
| Secondary Drying | temperatura de la bandeja, velocidad de rampa, presión de la cámara, constante de velocidad de desorción con su temperatura de referencia, energía de activación y calor de desorción |

Los parámetros de transferencia de calor del vial corresponden a un vial en un liofilizador dado, y los parámetros de resistencia corresponden a una formulación a una concentración dada. Ambos se miden, y existen valores publicados para viales y excipientes comunes. Los valores predeterminados son los de un vial 6R y de una solución con 5 % de manitol \[1\]. Los valores predeterminados de las etapas de congelación y de secado secundario son valores típicos y deben reemplazarse por datos del producto.

La capacidad del equipo es la mayor velocidad de sublimación que pueden manejar la cámara y el condensador, como una recta en función de la presión de la cámara. El bloque advierte cuando la velocidad máxima del lote la supera. Si ambos coeficientes son cero, la verificación se omite.

