# Recuperación de esencias (*Essence Recovery*)

El bloque toma el condensado del primer efecto del evaporador y produce la esencia de fase acuosa y el aceite de esencia. Entran la corriente de esencia y el calor del rehervidor (una corriente de energía); salen la esencia de fase acuosa, el aceite de esencia y el agua agotada.

- **Columna (*Column*):** una columna de destilación con un rehervidor y un condensador total, con 10 etapas de rectificación y 6 de agotamiento por defecto. El bloque resuelve los balances por componente de las etapas con flujos molares constantes, un compuesto a la vez, y actualiza los valores K de cada etapa a partir de su líquido.

- **Valores K (*K-values*):** el bloque toma puntos de burbuja del paquete con 14 contenidos de etanol del líquido, desde agua pura hasta 55 % de etanol, y cada etapa toma los valores K con su propio contenido de etanol.

- **Compuestos del aceite:** los terpenos, el linalool y los aldehídos se destilan con vapor. El aceite libre por encima de su solubilidad hierve con el agua, por lo que salen con el destilado.

- **Especificación (*Specification*):** el etanol de la esencia de fase acuosa (13 % por defecto; 12 a 15 % en plantas \[11\]) o el factor de concentración (fold) sobre la alimentación. El vapor de rehervido fija el agotamiento y el reflujo.

- **Enfriador y decantador:** el destilado se enfría a 4 °C \[14\], y un decantador separa la esencia de fase acuosa del aceite de esencia por el equilibrio líquido-líquido del paquete. La fase oleosa toma una parte del etanol, por lo que el bloque corrige la columna hasta que la esencia de fase acuosa cumple la especificación.

#### Resultados {#resultados-27-.unnumbered}

El bloque informa las cargas del rehervidor, del condensador y del enfriador, el vapor de rehervido y la relación de reflujo, las temperaturas de cabeza y de fondo, los flujos y el factor de concentración, el etanol de la esencia y del agua agotada, la recuperación de cada compuesto del aroma, las relaciones acetaldehído/etanol y butirato de etilo/etanol de la esencia, el d-limoneno del aceite de esencia y el tamaño de la columna.







| Esencia de fase acuosa con 13 % de etanol        | Bloque | Referencia     |
|:-------------------------------------------------|:-------|:---------------|
| Factor de concentración en volumen sobre el jugo |        | a 150 \[15\]   |
| Acetaldehído/etanol                              |        | a 0.05 \[16\]  |
| Butirato de etilo/etanol                         |        | a 0.005 \[16\] |
| Metanol/etanol                                   |        | \[11\]         |
| d-Limoneno del aceite de esencia                 | %      | % \[11\]       |



El factor de concentración es mayor que el valor típico de 150 porque la corriente de esencia del evaporador del DOE lleva el 76 % del etanol del jugo; si la corriente lo llevara todo, la misma esencia tendría un factor de aproximadamente 145.

