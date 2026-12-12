# Limites

- O modelo de reservatório é black-oil. A composição da corrente do poço na superfície resulta das vazões de óleo, gás e água e das duas composições fixas.

- O acoplamento é explícito, com um atraso de um passo de relatório.

- Os produtores em controle de THP com uma tabela de elevação são acoplados. A otimização de gas lift do simulador de reservatório não pode ser comandada a partir do fluxograma; o retorno de gás de elevação usa frações fixas.

- Uma execução resolve o fluxograma uma vez por passo de relatório, portanto o tempo de uma execução é definido pelo tamanho da rede: segundos por passo para alguns poços, minutos para dezenas de poços.

