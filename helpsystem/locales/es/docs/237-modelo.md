# Modelo

#### Lecho agitado

El lecho agitado sigue el modelo de penetración de Schlünder y Mollekopf \[1\], en la forma dada en \[2\]. El calor atraviesa dos resistencias en serie: el contacto entre la pared y la primera capa de partículas, con el coeficiente $h_{ws}$, y la penetración en el lecho. El agitador mezcla el lecho después de un número de revoluciones $N_{mix}$, el número de mezcla, de modo que el lecho permanece en contacto con la pared durante periodos de



\[
t_{R}=\frac{N_{mix}}{n}
\]


donde $n$ es la velocidad del agitador. En cada periodo, un frente de secado entra en el lecho desde la pared. La posición reducida del frente, $\xi$, se obtiene de



\[
\xi\sqrt{\pi}\,\exp\left(\xi^{2}\right)\left[1+\left(\frac{h_{ws}}{h_{dry}}-1\right)\mathrm{erf}\left(\xi\right)\right]=\left(\frac{h_{ws}}{h_{dry}}-1\right)\frac{c_{p,s}\left(T_{w}-T_{b}\right)}{X\,\lambda}
\]


donde $X$ es el contenido de solvente del lecho, en kg por kg de sólido seco, $\lambda$ el calor de vaporización, $c_{p,s}$ la capacidad calorífica del sólido, $T_{w}$ la temperatura de la pared y $T_{b}$ la temperatura del lecho. Los coeficientes son



\[
h_{sb,dry}=\frac{2}{\sqrt{\pi}}\sqrt{\frac{k\,\rho\,c_{p,s}}{t_{R}}}\qquad\frac{1}{h_{dry}}=\frac{1}{h_{ws}}+\frac{1}{h_{sb,dry}}\qquad\frac{1}{h_{wet}}=\frac{1}{h_{ws}}+\frac{\mathrm{erf}\left(\xi\right)}{h_{sb,dry}}
\]


con $k$ la conductividad térmica y $\rho$ la densidad aparente del lecho seco. La velocidad de secado por unidad de área calentada es



\[
N_{v}=\frac{h_{wet}\left(T_{w}-T_{b}\right)\exp\left(-\xi^{2}\right)}{\lambda}
\]


Al final del periodo el lecho se mezcla: su contenido de solvente disminuye en la cantidad evaporada, y su temperatura aumenta con la parte del calor que quedó en las partículas secas. Mientras el lecho contiene mucho líquido, casi todo el calor evapora solvente y el lecho se mantiene cerca de la temperatura de ebullición. A medida que se seca, el lecho se calienta hacia la temperatura de la pared y la velocidad disminuye. El modelo da la velocidad decreciente sin un contenido crítico de humedad.

Antes de que el líquido hierva, el lecho húmedo se calienta desde la temperatura de la alimentación hasta la temperatura de ebullición con las mismas dos resistencias.

#### Lecho en reposo

En un secador de bandejas el lecho no se mezcla. Un frente de secado avanza desde la placa calentada hacia el interior del lecho, y el calor atraviesa la resistencia de contacto y la capa seca que queda detrás del frente:



\[
N_{v}=\frac{T_{w}-T_{s}}{\lambda\left(\dfrac{1}{h_{ws}}+\dfrac{a}{k}\right)}
\]


donde $T_{s}$ es la temperatura de ebullición y $a$ el espesor de la capa seca. El frente avanza hasta que el solvente que queda en el lecho alcanza el objetivo. La profundidad del lecho se obtiene del sólido seco del lote, de la densidad aparente y del área calentada. En este modo, el vapor tiene la composición del líquido de la torta.

#### Contacto entre la pared y las partículas

El coeficiente de contacto sigue a Schlünder \[3\]. Depende del diámetro de las partículas, de la conductividad térmica del vapor y de la presión, a través del recorrido libre medio de las moléculas del vapor, y disminuye a medida que el vacío se hace más profundo. Se puede indicar un valor en su lugar.

