# Desodorizador de aceite (*Oil Deodorizer*)

El aceite se despoja con vapor al vacío. Cada lípido (ácidos grasos libres, tocoferoles, esteroles, escualeno y, en muy pequeña medida, los triglicéridos) y el hexano siguen la ecuación de Bailey con la presión de vapor del paquete de propiedades:

- **Platos de flujo cruzado**, con vapor directo en cada plato: $\ln(x_{in}/x_{out}) = E\,A\,(P^{sat}/P)\,(S/O)$, donde $S/O$ son los moles de vapor por mol de aceite;

- **Etapas en contracorriente**, una columna de relleno o de platos: la ecuación de Kremser con el factor de agotamiento $E\,A\,(P^{sat}/P)\,(V/L)$.

$E$ es la eficiencia de vaporización (0.5 por defecto, 0.3 a 0.7 según AOCS) y $A$ el coeficiente de actividad de los volátiles (1). Los vapores llevan los compuestos despojados, el agua y el aceite neutro arrastrado (0.1 % del aceite). Los isómeros trans de los ácidos linolénico y linoleico no son compuestos, por lo que el bloque los informa a partir de velocidades de primer orden que reproducen a Henon et al. \[20\] a 270 °C. El sistema de vacío suma el vapor motriz y la potencia de los sistemas del BREF de la UE \[21\], o no suma nada cuando se fija en *Ninguno* (*None*).

El bloque informa los ácidos grasos libres de entrada y de salida, el vapor de despojamiento, la retención de tocoferoles y esteroles, el destilado con su FFA y su aceite neutro, el rendimiento, los isómeros trans, la carga térmica, el vapor motriz, la potencia de vacío, los calores del vapor y la retención de aceite.

Para el aceite blanqueado de Medina-Juárez \[19\] a 250 °C, 3 mbar y 1 % de vapor en 4 etapas en contracorriente, el aceite desodorizado conserva 0.026 % de FFA y 577 ppm de tocoferoles, con 1.33 % de ácidos grasos trans. El destilado es 0.76 % del aceite, dentro del intervalo de 0.3 a 1.0 % de AOCS.

#### Como despojador de aceite {#como-despojador-de-aceite-.unnumbered}

Con el modo en contracorriente, el sistema de vacío fijado en *Ninguno* (*None*) y una baja eficiencia, el bloque es el despojador de aceite de una planta de molienda. Cuando se ajusta al despojador de una planta brasileña descrita por Paraíso et al. \[22\], que despoja 7490 kg/h de aceite con 2 % de hexano hasta 1360 ppm en dos etapas, $E$ es 0.056 con el coeficiente de actividad del hexano del paquete (2.0). Las etapas de equilibrio dejarían solo 6 ppm, por lo que la planta está limitada por la transferencia de masa.

