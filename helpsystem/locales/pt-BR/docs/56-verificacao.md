# Verificação

Os cálculos foram verificados com dados publicados e com outro programa de PVT, no óleo e no gás condensado dos relatórios PVT de exemplo da monografia de Whitson e Brulé:

- o flash da ferramenta concorda com uma implementação independente da equação de Peng-Robinson em 60 misturas de um óleo com um solvente de injeção, incluindo pontos próximos ao ponto crítico;

- a divisão da fração pesada e as propriedades de Kesler-Lee reproduzem as tabelas da monografia;

- com os mesmos componentes e parâmetros, o ponto de bolha, a liberação diferencial e os testes de separador concordam com o outro programa dentro de 0.02 %, e a depleção a volume constante dentro de 0.006 %;

- o óleo, com a fração pesada em cinco pseudocomponentes e três variáveis ajustadas, tem o ponto de bolha 0.8 % abaixo, a massa específica do óleo da liberação diferencial dentro de 0.8 %, o volume de óleo dentro de 1.5 % e a razão gás-óleo total dos testes de separador dentro de 3 %;

- o gás condensado, com quatro variáveis ajustadas, tem o ponto de orvalho dentro de 0.1 %, o fator Z do gás dentro de 0.9 % e o volume de líquido retrógrado dentro de 7 % do maior valor medido;

- um fluxograma com o óleo ajustado e os próprios separadores do DWSIM dá as razões gás-óleo que a ferramenta calcula para o mesmo teste de separador;

- a viscosidade do metano reproduz as tabelas de Hanley, Haynes e McCarty dentro de 1 % para o gás, o fluido denso e o líquido;

- a viscosidade medida do mesmo óleo (18 pontos de 1 a 345 bar) é reproduzida dentro de 3.1 % do maior valor pela correlação de Lohrenz-Bray-Clark sem ajuste, dentro de 2.4 % com o volume crítico ajustado e dentro de 1.5 % com dois coeficientes ajustados também; o modelo de estados correspondentes dá 1.6 % sem ajuste e 1.5 % com o seu coeficiente ajustado;

- a pressão mínima de miscibilidade concorda dentro de 2.6 % com sete valores publicados para sistemas de ternários a treze componentes com dióxido de carbono, metano e gases mistos, e dentro de 4.7 % com um oitavo; um nono caso, cuja fonte não publica três parâmetros de interação, não foi reproduzido (13 % acima).

