# Incerteza e calibração

*Utilitários \> Ferramentas de Efluentes \> Incerteza e Calibração* (*Utilities \> Wastewater Tools \> Uncertainty and Calibration*) funciona em qualquer fluxograma, porque lê e escreve propriedades de objetos pelos seus nomes:

- a **análise de incerteza** sorteia as entradas escolhidas de distribuições uniformes, triangulares, normais ou lognormais por amostragem por hipercubo latino, resolve o fluxograma para cada amostra e dá as estatísticas das saídas, um histograma e os coeficientes de regressão padronizados com o $R^{2}$ do modelo linear (Sin et al. 2011);

- a **estimação de parâmetros** ajusta propriedades graváveis a casos em estado estacionário ou a uma série temporal de uma execução dinâmica por mínimos quadrados ponderados (Levenberg-Marquardt), e dá os erros padrão, os intervalos de 95 %, a correlação e o índice de colinearidade de Brun et al. (2001).

A configuração e os dados são salvos em um arquivo `.dwcal`, que abre sozinho quando está ao lado do fluxograma com o mesmo nome. Quando dois parâmetros têm forte correlação (como as taxas de crescimento e de decaimento autotróficas a partir de dados do efluente), os seus intervalos de um único parâmetro subestimam a incerteza, e o índice de colinearidade indica isso.

