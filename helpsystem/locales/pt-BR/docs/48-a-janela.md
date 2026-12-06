# A janela

As entradas ficam à esquerda e os resultados à direita. **Novo estudo** (*New study*), **Carregar estudo** (*Load study*) e **Salvar estudo** (*Save study*) ficam no topo. Um estudo contém tudo o que a janela mostra (composição, caracterização, experimentos com suas tabelas medidas, pesos e o fluido ajustado) em um arquivo com a extensão `.dwpvt`. Um estudo com o nome do fluxograma, salvo ao lado dele, é carregado quando a janela abre.

Temperaturas, pressões e massas específicas são mostradas no sistema de unidades do fluxograma. As outras grandezas têm a unidade escrita em seu rótulo.

#### Fluido e caracterização

Equação de estado (*Equation of state*):  
Peng-Robinson, Peng-Robinson 1978 ou Soave-Redlich-Kwong, sempre com translação de volume.

Reservoir temperature:  
a temperatura dos experimentos que não informam a sua própria.

Heavy end:  
o nome, a quantidade, a massa molar e a densidade relativa da última fração do relatório. A quantidade está na base da composição.

Distribution shape and lowest molar mass:  
os dois parâmetros da distribuição gama de massa molar que divide a fração pesada. Uma forma igual a 1 é a distribuição exponencial, a escolha usual quando o relatório não tem uma análise estendida. A menor massa molar padrão é 90 g/mol para um C7+.

Last carbon number of the split:  
as frações vão do primeiro número de carbono da fração pesada até este, e a última fração contém o que sobra.

Pseudocomponents of the heavy end:  
o número de grupos em que as frações são agrupadas. Zero mantém todas as frações. Cinco é uma escolha comum para trabalhos de processo e de reservatório.

Critical properties of the fractions:  
Kesler-Lee, Twu ou Riazi-Daubert.

Methane interaction constant:  
a constante da regra que fornece o parâmetro de interação do metano com cada fração pesada. O valor recomendado é 0.18, e zero deixa esses pares sem parâmetros de interação.

Viscosity model:  
Lohrenz-Bray-Clark, a correlação dos simuladores composicionais de reservatório, ou o modelo de estados correspondentes de Pedersen.

#### Composição

Uma linha por componente, com sua quantidade em qualquer base (porcentagem molar ou fração molar). Os nomes dos componentes usuais de um relatório PVT são reconhecidos: N2, CO2, H2S, C1, C2, C3, i-C4, n-C4, i-C5, n-C5 e C6. Uma linha com massa molar e densidade relativa é uma fração de petróleo que o relatório fornece separadamente (um C7, C8 ou C9 de uma análise estendida, por exemplo). As linhas podem ser coladas de uma planilha.

#### Experimentos e dados medidos

A lista à esquerda do grupo seleciona um experimento, **Remover** (*Remove*) o exclui, e **Adicionar** (*Add*) cria um experimento do tipo escolhido na segunda lista. Cada experimento tem um nome, uma temperatura (vazia para a temperatura do reservatório), seus valores medidos únicos e uma tabela com uma linha por pressão. As células vazias são valores que não foram medidos. As linhas podem ser coladas de uma planilha, com Ctrl+V na interface Clássica e com o botão **Colar** (*Paste*) na interface Multiplataforma.

Nos experimentos que começam no ponto de saturação, a primeira linha da tabela é esse ponto: sua pressão é a pressão de saturação medida.

Pressão de saturação (*Saturation pressure*):  
o ponto de bolha ou o ponto de orvalho na temperatura do experimento, e a massa específica do fluido nesse ponto.

Constant composition expansion:  
o fluido é expandido em uma célula fechada. Colunas: volume relativo (volume total dividido pelo volume na saturação), a função Y de um óleo abaixo de seu ponto de bolha, a massa específica, o fator Z e a compressibilidade da fase única acima da saturação, e o volume de líquido como fração do volume na saturação para um gás condensado.

Differential liberation:  
o óleo é depletado em estágios na temperatura do reservatório e o gás de cada estágio é removido. Colunas: o volume de óleo e o gás acumulado removido, ambos referidos ao volume de óleo no ponto de bolha, a massa específica do óleo, o fator Z, o fator volume e a densidade relativa do gás, os usuais Rs, Bo e Bt, que são referidos ao óleo residual nas condições padrão, e as viscosidades do óleo e do gás. As pressões acima do ponto de bolha fornecem linhas de óleo subsaturado, e é assim que a viscosidade do óleo de um relatório costuma ser tabelada. As linhas vão em ordem decrescente de pressão.

Constant volume depletion:  
a célula é depletada em estágios e o gás é removido até que o volume volte ao volume na pressão de saturação. Colunas: o volume de líquido como fração da célula, os mols acumulados produzidos como fração dos mols iniciais, o fator Z do gás, o fator Z bifásico e a composição do gás produzido.

Separator test:  
um estágio ou mais em série, terminando no tanque. A tabela tem uma linha por estágio, com sua pressão e temperatura. Valores: a razão gás-óleo de cada estágio e a total, o fator volume de formação no ponto de bolha, a massa específica do óleo de tanque e a densidade relativa do gás.

Swelling test:  
um gás de injeção, escrito como `component=amount, ...`, é adicionado ao óleo em etapas. Colunas: a fração molar de gás na mistura, a pressão de saturação, o fator de inchamento (volume saturado dividido pelo volume saturado do óleo original) e a massa específica na saturação.

Minimum miscibility pressure:  
a menor pressão em que o gás de injeção, escrito como no teste de inchamento, se torna miscível com o óleo após contatos repetidos. O experimento recebe a primeira pressão da busca, que precisa estar abaixo da resposta, e um valor medido quando houver um (de um teste de slim tube). O resultado fica na aba Resumo (*Summary*), com o tipo de deslocamento, e a aba Experimentos (*Experiments*) mostra a menor linha de amarração em função da pressão. A busca leva de alguns segundos a cerca de meio minuto, e um ajuste não a repete.

A expansão a composição constante também tem uma coluna de viscosidade para a fase única, e a depleção a volume constante tem uma para o gás.

#### Ajuste aos dados medidos

A primeira lista tem as variáveis que um ajuste pode mover, com uma caixa de seleção e os limites de cada uma. A segunda lista tem o peso de cada grandeza medida. **Etapas sugeridas** (*Suggested steps*) executa o ajuste em uma ordem por etapas, e **Pontos iniciais** (*Starting points*) o repete a partir de vários valores iniciais e mantém o melhor resultado.

#### Ações e resultados

**Executar** (*Run*) caracteriza o fluido e simula todos os experimentos. **Ajustar** (*Fit*) executa a regressão e mantém o fluido ajustado no estudo; **Descartar ajuste** (*Discard fit*) volta à caracterização. **Enviar ao fluxograma** (*Send to flowsheet*) e **Exportar** (*Export*) são descritos abaixo.

Resumo (*Summary*):  
uma linha por grandeza medida de cada experimento, com o número de pontos, o desvio absoluto médio e o maior desvio, e as notas do ajuste.

Fluido (*Fluid*):  
os componentes do modelo com suas frações molares, massas molares, propriedades críticas, fatores acêntricos e translações de volume.

Experimentos (*Experiments*):  
a tabela simulada do experimento selecionado ao lado dos valores medidos, e um gráfico da grandeza selecionada em função da pressão.

Log:  
as mensagens da sessão.

