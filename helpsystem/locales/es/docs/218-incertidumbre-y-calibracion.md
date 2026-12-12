# Incertidumbre y calibración

*Utilidades \> Herramientas de aguas residuales \> Incertidumbre y calibración* (*Utilities \> Wastewater Tools \> Uncertainty and Calibration*) funciona con cualquier diagrama de flujo, porque lee y escribe las propiedades de los objetos por sus nombres:

- el **análisis de incertidumbre** toma las entradas elegidas de distribuciones uniformes, triangulares, normales o lognormales mediante muestreo por hipercubo latino, resuelve el diagrama de flujo para cada muestra y da las estadísticas de las salidas, un histograma y los coeficientes de regresión estandarizados con el $R^{2}$ del modelo lineal (Sin et al. 2011);

- la **estimación de parámetros** ajusta propiedades modificables a casos en estado estacionario o a una serie temporal de una ejecución dinámica por mínimos cuadrados ponderados (Levenberg-Marquardt), y da los errores estándar, los intervalos del 95 %, la correlación y el índice de colinealidad de Brun et al. (2001).

La configuración y los datos se guardan en un archivo `.dwcal`, que se abre automáticamente cuando está junto al diagrama de flujo con el mismo nombre. Cuando dos parámetros están fuertemente correlacionados (como ocurre con las velocidades de crecimiento y de decaimiento autótrofas a partir de datos del efluente), sus intervalos de un solo parámetro subestiman la incertidumbre, y el índice de colinealidad lo indica.

