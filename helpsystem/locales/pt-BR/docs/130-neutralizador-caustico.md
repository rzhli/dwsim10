# Neutralizador Cáustico

O óleo e a lixívia entram no misturador de retenção, e uma centrífuga de discos retira a borra (soapstock). Se a água de lavagem estiver conectada, uma segunda centrífuga lava o óleo.

- **Reações:** a lixívia neutraliza primeiro o ácido fosfórico e depois os ácidos graxos livres, até o AGL residual informado (0.03 %).

- **Óleo neutro na borra:** o bloco o obtém do excesso de lixívia com a tabela de Logan \[18\], ou o usuário informa o fator de refino. Uma fração do excesso de lixívia (67 % por padrão) saponifica óleo neutro em sabão e glicerol, o que dá os fatores de refino reais da mesma tabela.

- **Centrífuga e lavagem:** depois da centrífuga, o óleo mantém 10 ppm de fósforo e 250 ppm de sabão, e depois da lavagem 2 ppm e 40 ppm. O óleo neutro mantém 0.5 % de umidade.

- **Energia:** as entalpias de corrente do DWSIM deixam de fora as entalpias de formação, de modo que o bloco soma os calores de reação: $-$<!-- -->55.84 kJ/mol por ácido graxo, $-$<!-- -->156.6 kJ/mol para o $\ce{H3PO4}$, e três neutralizações por triglicerídeo saponificado.

O bloco não altera a corrente de soda cáustica. Ele informa o excesso de soda e a vazão de soda que dá o excesso desejado, para que o usuário possa definir a soda ou usar um ajuste. Ele também informa a concentração da soda em % em massa, em Baumé e em normalidade, os fatores de refino, a perda de refino, o rendimento, o sabão e o fósforo no óleo neutro, a borra de neutralização, o calor de reação e as dimensões. Para o óleo com 2.5 % de FFA de Logan \[18\] com 5, 40 e 80 % de excesso, os fatores de refino reais são 1.85, 1.61 e 1.81, contra 1.86, 1.61 e 1.81.

