# Limitações

- Se um fluxograma é resolvido na origem, ele ainda pode exigir trabalho para ser resolvido no DWSIM. Os dois programas diferem em seus algoritmos de coluna, na forma como convergem reciclos e nos parâmetros de seus pacotes de propriedades. Leia primeiro os erros na página Build e as observações na página Unidades (*Units*).

- Os resultados diferem onde os modelos de propriedades diferem. A comparação na página Build mostra em quanto.

- Um arquivo de palavras-chave do PRO/II contém a entrada do caso e não contém resultados, portanto não há com o que comparar a solução, e uma unidade deixada como marcador de posição não tem valores para passar a jusante.

- Os componentes hipotéticos e de petróleo são criados a partir das propriedades do arquivo quando a massa molar, o ponto de ebulição e a densidade estão todos presentes. Caso contrário, eles precisam ser criados manualmente.

- A cinética é convertida para reações de lei de potência. Outras expressões de taxa são mantidas como texto na conversão para você inserir no DWSIM.

- As colunas com retiradas laterais, pumparounds ou esgotadores laterais ficam como marcadores de posição.

- Os dados dinâmicos, os custos, o dimensionamento de equipamentos e os estudos da origem (sensibilidade, otimização, estudos de caso) são deixados de fora.

- As posições das unidades no desenho são mantidas quando o arquivo as tem. Quando o arquivo não as tem, a opção de reparo da página Build organiza o fluxograma.

