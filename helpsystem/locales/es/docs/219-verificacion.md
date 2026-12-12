# Verificación

Cada fase del trabajo tiene un script de validación en las fuentes de Patreon (`plus/DWSIM.Extensions.Wastewater/validation`). Los resultados principales son:







| Verificación | Resultado |
|:---|:---|
| BSM1 en lazo abierto (Alex et al. 2008, Apéndice 4) | todos los estados de los cinco tanques y de las diez capas dentro de $2\times10^{-4}$ |
| ASM1 a 10 y 20 C, conjuntos de BSM y de Henze | 225 verificaciones frente a un modelo independiente en Python |
| BSM2 de toda la planta, afluente constante | efluente dentro de 0.3 % del modelo en Matlab de Lund después de 200 días |
| digestor ADM1 de BSM2 | 21 estados dentro de los dígitos impresos, pH 7.264 (7.263) |
| matriz y planta de ASM2d | matriz dentro de $4\times10^{-4}$ de STR 9; planta dentro de 0.05 % de una solución independiente |
| UASB con aguas residuales domésticas brasileñas | dentro de los rangos de Saliba (2016), Souza (2010), Lobato y UFMG |
| API, DAF, coagulación, neutralización | ejemplo de API 421, bandas del BREF, ejemplo 9-2 de US EPA |
| Cloro y UV | datos de Kesar y Bhatti (2022) dentro de 4 %, WSA 2008 |
| BSM1 dinámico, afluente diurno | amoníaco del efluente dentro de 0.001 mg N/L de una solución precisa con pasos de 15 min |
| BSM1 en tiempo seco y lluvioso (Alex et al. 2008, lazo abierto) | promedios, EQ, producción de lodos y percentiles 95 dentro de 0.5 % |
| BSM1 en lazo cerrado, Apéndice 5 y los archivos meteorológicos | estado estacionario dentro de 0.002 %; promedios e índices dentro de 0.2 % de un modelo en Python |
| generador de afluente de BSM | la referencia en Python hasta $1.3\times10^{-7}$; cargas de 609 días dentro de 0.2 % del archivo de Lund |
| ASM3, ensayo interlaboratorio de BSM1 (Saagi 2014) | efluente dentro de 0.0015 % |
| modelo NDHA de $\ce{N2O}$ | velocidades y matriz frente a una referencia en Python; balance de N con $\ce{N2}$ y los gases |
| benchmark de biopelícula de la IWA BM1 | sustrato en el seno del líquido y flujos dentro de 3 % |
| MBR, zanja de oxidación, SBR | modelos en Python hasta $4\times10^{-12}$ y 0.03 %; diseño de membrana de libro de texto exacto |
| Especiación, minerales, química del digestor | minteq.v4 frente a referencias tipo PHREEQC; digestor de Flores-Alsina (2016) |
| Uso del biogás | CHP de bsm2-python (248.9 kW$_{el}$), rendimientos de Probiogas |
| Diseñador de lodos activados (*Activated Sludge Designer*) | los ejemplos resueltos de A 131, Metcalf y Eddy y NBR 12209 dentro de su redondeo |
| Incertidumbre y estimación | estadísticas frente a numpy y scipy; parámetros sintéticos de BSM1 recuperados |



Con el archivo meteorológico de tormenta de BSM1, DWSIM y un modelo independiente en Python concuerdan entre sí dentro de 0.4 %, pero ambos dan un amoníaco en el efluente aproximadamente 6 % por debajo del informe de BSM1 (5.36 frente a 5.68 mg N/L) y un índice de calidad del efluente 2 % por debajo, mientras que los sólidos, la COD y el nitrato concuerdan dentro de 1.6 %. El archivo da el índice de calidad del afluente publicado, y la causa no se ha identificado.

El diagrama de flujo de regresión de ASM2d de WaterTAP difiere del modelo publicado en cinco estados (sustrato soluble, fosfato, PHA y alcalinidad), y la solución independiente concuerda con DWSIM en ellos; el código de WaterTAP escribe los coeficientes de alcalinidad en masa y omite un factor de 1.5 en dos filas.

