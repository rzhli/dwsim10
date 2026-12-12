# Licuefacción de almidón (*Starch Liquefaction*)

El bloque es el cocedor a chorro y el tanque de licuefacción de una planta de molienda seca. Entran la masa y, cuando es una corriente del diagrama de flujo, el vapor del cocedor a chorro; el licuado sale a la temperatura de licuefacción y a la presión de entrada más baja, y la carga térmica cierra el balance de energía.

**Perfil de cadenas:** la alfa-amilasa corta el almidón al azar, por lo que las unidades de glucosa terminan en cadenas de $n$ unidades con la distribución más probable, $w_n = n p^{n-1}(1-p)^2$ en masa. El bloque pone DP1, DP2 y DP3 en glucosa, maltosa y maltotriosa, y cada cadena de 4 o más unidades en las dextrinas, y resuelve $p$ para que los cuatro compuestos tengan el DE pedido. El DE más bajo que puede obtener es 10.99, el DE del grupo de dextrinas; la cocción a chorro sola da aproximadamente DE 7.

**Curva de DE:** cuando se dan el tiempo de residencia y la dosis de enzima, el bloque toma el DE de


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


con la dosis en KNU(S) por g de sólidos secos. Las constantes provienen de los puntos de cocción a chorro y de 30 min de US 7,244,597 y de los puntos de 90 min de US 8,216,817 con tres dosis \[10\], a 80 a 85 °C.

**Balances:** cada cadena formada toma una molécula de agua de la masa, y la hidrólisis libera 4.31 kJ/mol por enlace cortado \[1\]. El vapor del chorro es el vapor que calienta la masa desde su temperatura hasta la temperatura del cocedor a chorro y se condensa en ella (IAPWS-IF97).

#### Datos de entrada {#datos-de-entrada-3-.unnumbered}

- **Especificación (*Specification*):** el DE del hidrolizado de almidón (15 por defecto), o el tiempo de residencia y la dosis de alfa-amilasa en la curva de DE. Los azúcares y las dextrinas de la alimentación no entran en el DE del hidrolizado.

- **Almidón sin licuar**, % del almidón.

- **Temperatura de licuefacción** (85 °C), **temperatura del cocedor a chorro** (105 °C), **tiempo de retención del chorro** (5 min) y **presión del vapor**.

#### Resultados {#resultados-23-.unnumbered}

El bloque informa el DE de la alimentación, del hidrolizado y de todos los carbohidratos disueltos, el perfil de DP1 a DP4+, la longitud media de cadena, el almidón alimentado y licuado, el agua consumida, el DE de la curva y el tiempo que la curva necesita para el DE pedido, los sólidos totales de entrada y de salida, el calor de hidrólisis, la carga térmica, el vapor del chorro, el flujo de enzima, y los volúmenes del tanque y del tubo de retención.

Con las patentes, la curva de DE da 15.00, 16.37 y 17.37 después de 90 min frente a los 15.0, 16.3 y 17.4 medidos con las tres dosis. Con DE 15, la escisión aleatoria da 1.9, 3.2, 4.0 y 90.9 % de DP1, DP2, DP3 y DP4+, dentro de 2 puntos de un perfil de HPLC. El calor de 60 a 85 °C queda dentro del 5.6 % de $m\,c_p\,\Delta T$ con agua y los sólidos de Choi-Okos.

