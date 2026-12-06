# Desodorizador de Óleo (*Oil Deodorizer*)

O óleo é esgotado com vapor sob vácuo. Cada lipídio (ácidos graxos livres, tocoferóis, esteróis, esqualeno e, em quantidade muito pequena, os triglicerídeos) e o hexano seguem a equação de Bailey com a pressão de vapor do pacote de propriedades:

- **Pratos de fluxo cruzado**, com vapor de borbulhamento em cada prato: $\ln(x_{in}/x_{out}) = E\,A\,(P^{sat}/P)\,(S/O)$, em que $S/O$ são os mols de vapor por mol de óleo;

- **Estágios em contracorrente**, uma coluna recheada ou de pratos: a equação de Kremser com o fator de esgotamento $E\,A\,(P^{sat}/P)\,(V/L)$.

$E$ é a eficiência de vaporização (0.5 por padrão, 0.3 a 0.7 segundo a AOCS) e $A$ o coeficiente de atividade dos voláteis (1). O vapor leva os componentes esgotados, a água e o óleo neutro arrastado (0.1 % do óleo). Os isômeros trans dos ácidos linolênico e linoleico não são componentes, por isso o bloco os informa a partir de taxas de primeira ordem que reproduzem Henon et al. \[20\] a 270 °C. O sistema de vácuo acrescenta o vapor motriz e a potência dos sistemas do EU BREF \[21\], ou não acrescenta nada quando está definido como *Nenhum* (*None*).

O bloco informa os ácidos graxos livres na entrada e na saída, o vapor de esgotamento, a retenção de tocoferóis e de esteróis, o destilado com seus FFA e seu óleo neutro, o rendimento, os isômeros trans, a carga térmica, o vapor motriz, a potência do vácuo, os calores do vapor e o inventário de óleo.

Para o óleo branqueado de Medina-Juárez \[19\] a 250 °C, 3 mbar e 1 % de vapor em 4 estágios em contracorrente, o óleo desodorizado mantém 0.026 % de FFA e 577 ppm de tocoferóis, com 1.33 % de ácidos graxos trans. O destilado é 0.76 % do óleo, dentro da faixa de 0.3 a 1.0 % da AOCS.

#### Uso como stripper de óleo {#uso-como-stripper-de-óleo-.unnumbered}

Com o modo em contracorrente, o sistema de vácuo definido como *Nenhum* (*None*) e uma eficiência baixa, o bloco é o stripper de óleo de uma planta de esmagamento. Quando ajustado ao stripper de uma planta brasileira descrita por Paraíso et al. \[22\], em que 7490 kg/h de óleo com 2 % de hexano são esgotados até 1360 ppm em dois estágios, $E$ vale 0.056 com o coeficiente de atividade do hexano do pacote (2.0). Estágios de equilíbrio deixariam apenas 6 ppm, por isso a planta é limitada pela transferência de massa.

