# Límites

- El modelo de yacimiento es black-oil. La composición de la corriente del pozo en la superficie se deduce de los caudales de petróleo, gas y agua y de las dos composiciones fijas.

- El acoplamiento es explícito, con un retraso de un paso de informe.

- Se acoplan los productores en control de THP con una tabla de levantamiento. La optimización del gas lift del simulador de yacimientos no se puede controlar desde el diagrama de flujo; el retorno de gas de levantamiento usa repartos fijos.

- Una ejecución resuelve el diagrama de flujo una vez por paso de informe, por lo que la duración de una ejecución la determina el tamaño de la red: segundos por paso para unos pocos pozos, minutos para decenas de pozos.

