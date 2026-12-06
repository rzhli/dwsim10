# Modelo

#### Congelación

El producto de un vial se trata como un único bloque concentrado que intercambia calor con la bandeja, con el coeficiente de transferencia de calor de congelación y el área exterior del vial. La bandeja pasa de la temperatura de alimentación a la temperatura de bandeja de congelación con la velocidad de rampa y se mantiene durante el tiempo de espera. El producto se enfría como líquido hasta la temperatura de nucleación, donde el subenfriamiento se libera como hielo. Luego se congela a la temperatura de congelación y se enfría como sólido. El bloque advierte cuando el producto no está completamente congelado al final de la etapa.

#### Secado primario

El hielo se sublima en un frente que se desplaza desde la parte superior de la torta hasta el fondo del vial. En cada instante, el calor que llega al frente es igual al calor que se lleva el vapor que sale de él \[1\]:



\[
\frac{T_{sh}-T_{sub}}{\dfrac{1}{K_{v}A_{v}}+\dfrac{L_{f}}{k_{ice}A_{p}}}=\Delta H_{s}\,\frac{A_{p}\left(P_{ice}\left(T_{sub}\right)-P_{ch}\right)}{R_{p}}
\]


donde $T_{sh}$ es la temperatura de la bandeja, $T_{sub}$ la temperatura del frente, $A_{v}$ y $A_{p}$ las áreas exterior e interior del vial, $L_{f}$ el espesor de la capa congelada que aún queda en el vial, $k_{ice}$ la conductividad térmica del hielo, $\Delta H_{s}$ el calor de sublimación, $P_{ice}$ la presión de vapor del hielo y $P_{ch}$ la presión de la cámara. El coeficiente de transferencia de calor del vial depende de la presión de la cámara, y la resistencia de la capa seca depende de su espesor $L_{d}$:



\[
K_{v}=K_{C}+\frac{K_{P}\,P_{ch}}{1+K_{D}\,P_{ch}}\qquad R_{p}=R_{0}+\frac{A_{1}\,L_{d}}{1+A_{2}\,L_{d}}
\]


La ecuación se resuelve para $T_{sub}$ y el frente avanza con la velocidad de sublimación hasta que el hielo desaparece. La temperatura en el fondo del vial, el punto más caliente del producto, se compara con la temperatura de colapso de la formulación. La presión de vapor y el calor de sublimación del hielo provienen de las correlaciones de Murphy y Koop \[2\].

El espesor de la capa congelada proviene de los volúmenes del hielo y de los solutos en el vial, con la densidad de la alimentación obtenida del paquete de propiedades.

#### Secado secundario

El agua que queda ligada al sólido después del secado primario sale por desorción. El producto sigue la temperatura de la bandeja, y la humedad $w$, en kg de agua por kg de sólido seco, disminuye a una velocidad proporcional a su distancia de la humedad de equilibrio:



\[
\frac{dw}{dt}=-k\left(T\right)\left(w-w_{eq}\right)\qquad k\left(T\right)=k_{ref}\exp\left[-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{T_{ref}}\right)\right]
\]


La etapa termina cuando la humedad alcanza el objetivo.

