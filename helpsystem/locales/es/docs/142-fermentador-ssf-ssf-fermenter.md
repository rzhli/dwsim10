# Fermentador SSF (*SSF Fermenter*)

El bloque fermenta un licuado con sacarificación y fermentación simultáneas, como un lote durante el tiempo de fermentación o como una cascada de tanques agitados. Entran el licuado y, cuando son una corriente del diagrama de flujo, la levadura y los nutrientes; salen el vino y el venteo de $\ce{CO2}$, y la carga térmica (negativa para el enfriamiento) cierra el balance de energía.

**Cinética (*Kinetics*):** las concentraciones están en g/L de líquido a 20 °C, con los carbohidratos como glucosa.

- La hidrólisis por la glucoamilasa es de primer orden en cada grupo de cadenas, con inhibición competitiva por la glucosa, $h = \mathrm{dose}/(1 + G/K_i)$. El almidón y las dextrinas pasan a glucosa, y una fracción $\phi$ de las dextrinas pasa por maltosa.

- La levadura produce etanol a $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ por g de células. La ventana de etanol de Murthy \[11\] da $f = 1$ por debajo de 95 g/L, y después cae linealmente hasta 0 a 150 g/L, y el $\ce{CO2}$ es estequiométrico.

- El glicerol y los ácidos succínico y láctico son rendimientos fijos sobre el etanol.

- El lote empieza con una inoculación de 1 g/L de células. Cuando la alimentación trae menos, el bloque hace crecer la diferencia con la glucosa de la masa.

Las constantes de velocidad provienen de un ajuste a los azúcares de Kumar y Singh \[12\] durante 72 h con 30 % de sólidos y a 32 °C:







| Constante | Valor |
|:---|:--:|
| Hidrólisis de dextrinas, maltotriosa y maltosa | 0.522, 0.345 y 0.235 1/h |
| Dextrinas que pasan por maltosa, $\phi$ | 53.4 % |
| Inhibición por glucosa, $K_i$ | 197 g/L |
| Producción de etanol, $q_{p,\max}$ (inoculación de 1 g/L) | 4.47 g/(g h) |
| Rendimiento de glicerol | 0.0992 g/g de etanol |



Los datos solo fijan $q_{p,\max}$ multiplicado por la masa de levadura, por lo que la velocidad de crecimiento es cero por defecto y la inoculación es una suposición.

**Calor:** los calores de reacción a 25 °C provienen de los avances de reacción con las entalpías ancladas: 4.31 kJ/mol por enlace hidrolizado, 67.9 kJ por mol de glucosa fermentada a etanol y $\ce{CO2}$ (737 kJ por kg de etanol), y 65.9, 101.3 y 163.7 kJ por mol de glucosa a glicerol, ácido láctico y ácido succínico. El agua cierra el balance de masa de los rendimientos agrupados.

#### Datos de entrada {#datos-de-entrada-4-.unnumbered}

- **Operación (*Operation*):** por lotes, con el tiempo de fermentación (60 h por defecto) y el tiempo entre lotes, o una cascada continua, con el número de tanques y el tiempo de residencia.

- **Temperatura de fermentación** (32 °C), **inoculación de levadura** y **llenado de trabajo**.

- **Cinética (*Kinetics*):** el factor de dosis de glucoamilasa, relativo a la dosis de Kumar y Singh, y cada constante ajustada, la velocidad de crecimiento y la ventana de etanol.

- **Rendimientos** de glicerol, ácido succínico y ácido láctico.

#### Resultados {#resultados-24-.unnumbered}

El bloque informa el etanol del vino en g/L y en % v/v, la glucosa, las dextrinas y el glicerol que quedan, el almidón que queda, el etanol y el $\ce{CO2}$ producidos, el etanol perdido con el venteo, la eficiencia frente a la teórica, el pico de glucosa y el tiempo hasta 1 g/L de glucosa, el calor de reacción y su valor por kg de etanol, la carga térmica y el volumen del fermentador. Las notas dan los azúcares y el etanol cada 12 h del lote.







| Comprobación | Bloque | Referencia |
|:---|:---|:---|
| Etanol y glicerol a las 72 h | y 13.8 g/L | como se midieron \[12\] |
| Glucosa, desviación media y máxima | y 7.6 g/L | Kumar y Singh \[12\] |
| Arranque de planta de Dai y Hahn, etanol a las 60 h | g/L | aproximadamente 135 g/L \[14\] |
| Licuado con 32 % de sólidos, 72 h | % v/v, 93.9 % del teórico | % v/v, 92 % \[13\] |
| Calor retirado por kg de etanol | kJ | kJ solo para la fermentación |



