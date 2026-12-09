# Estudo de LOPA

#### Visão geral {#visão-geral-74}

Uma análise de camadas de proteção (LOPA) toma os cenários de um estudo de perigos com as piores consequências e atribui números a eles. Para cada cenário, ela parte da frequência do evento iniciador, multiplica-a pelas condições habilitadoras e pelos modificadores condicionais e, em seguida, pela probabilidade de falha sob demanda (PFD) de cada camada independente de proteção. O resultado é a frequência mitigada, que o estudo compara com a frequência tolerável da gravidade da consequência. Quando a frequência mitigada está acima da tolerável, a diferença fornece a redução de risco que uma função instrumentada de segurança (SIF) precisa proporcionar, e portanto o seu nível de integridade de segurança (SIL). O método é descrito nos livros do CCPS sobre LOPA \[1, 2, 3\], e a IEC 61511-1 \[4\] define os requisitos das SIFs.

O estudo de LOPA do DWSIM segue um estudo de HAZOP do mesmo fluxograma (Seção [§](254-estudo-de-hazop.md#sec:hazop)). Ele toma os seus cenários das causas aceitas do estudo de HAZOP e as suas camadas candidatas das salvaguardas dessas causas, e toma os seus números de um catálogo em que cada entrada traz a sua fonte. Antes que o estudo dê crédito a uma camada, o DWSIM verifica a camada com o fluxograma e com as execuções dinâmicas do estudo de HAZOP. Tudo o que o assistente de IA propõe aguarda a equipe.

O estudo de LOPA faz parte do DWSIM Patreon, nível 2 (Premium), na interface clássica e na interface multiplataforma. Quando a assinatura está ativa, o menu **Segurança** (*Process Safety*) tem o item **Estudo de LOPA** (*LOPA Study*). A janela tem as abas **Estudo** (*Study*), **Critério** (*Criterion*), **Catálogo** (*Catalog*), **Cenários** (*Scenarios*) e **Resultados** (*Results*), na ordem do trabalho, e os botões **Novo estudo** (*New study*), **Excluir** (*Delete*), **Salvar** (*Save*) e **Exportar relatório...** (*Export report...*) no topo. O botão **Dicas** (*Hints*), ao lado deles, mostra e oculta o painel de dicas à direita das abas. A linha cinza no rodapé da janela mostra a situação do estudo: os cenários, os que não têm a frequência do seu evento iniciador e os eventos perigosos acima do critério. Os rótulos da janela ficam em inglês nos dois idiomas. Os estudos ficam guardados dentro do arquivo da simulação, então eles acompanham o fluxograma.

#### O estudo

**Novo estudo** (*New study*) inicia um estudo que segue o primeiro estudo de HAZOP do fluxograma. O novo estudo adota o idioma desse estudo de HAZOP e os níveis da sua matriz de risco. Quando o fluxograma tem mais de um estudo de HAZOP, a lista **Estudo HAZOP** (*HAZOP study*) na aba Estudo (*Study*) escolhe o estudo a seguir, e a linha abaixo dela resume esse estudo. Quando o estudo de LOPA já tem cenários, ele mantém o seu estudo de HAZOP, então a equipe inicia um novo estudo para seguir outro. A aba Estudo também contém o nome, a instalação, o escopo, a descrição, a equipe e as sessões.



<a id="fig:lopa_study"></a>
![A aba Estudo (<em>Study</em>) do estudo de exemplo, que segue o estudo de HAZOP “Unit 100 HAZOP”.](images/screens_lopa/lopa_01_study.png)

*Figura 1: A aba Estudo (<em>Study</em>) do estudo de exemplo, que segue o estudo de HAZOP “Unit 100 HAZOP”.*



#### O critério

A aba **Critério** (*Criterion*) fornece a frequência tolerável de cada nível de gravidade e a maior frequência de cada nível de probabilidade. Os níveis são os da matriz de risco do estudo de HAZOP. Quando a matriz não fornece os números, o DWSIM propõe $10^{-2}$ por ano para a menor gravidade e dez vezes menos para cada nível acima, e 1 por ano para a maior probabilidade e dez vezes menos para cada nível abaixo. A Tabela [1](#tab:lopa_criterion) apresenta os valores padrão para o modelo IEC 61882 do estudo de HAZOP. Uma empresa escreve o seu próprio critério de risco nas células.



<a id="tab:lopa_criterion"></a>



| **Gravidade** | **Frequência tolerável** | **Probabilidade** | **Maior frequência** |
|:---|:---|:---|:---|
| 1 Desprezível | $10^{-2}$ | A Remota | $10^{-4}$ |
| 2 Leve | $10^{-3}$ | B Improvável | $10^{-3}$ |
| 3 Moderada | $10^{-4}$ | C Possível | $10^{-2}$ |
| 4 Grave | $10^{-5}$ | D Provável | $10^{-1}$ |
| 5 Catastrófica | $10^{-6}$ | E Frequente | 1 |

Tabela 1: O critério padrão para o modelo IEC 61882, por ano.



As frequências toleráveis decidem se um evento perigoso atende ao critério. As maiores frequências dos níveis de probabilidade convertem a frequência mitigada de um cenário em um nível de probabilidade, que o estudo pode propor à planilha do HAZOP. Abaixo das tabelas, a equipe define a gravidade a partir da qual os cenários vão para a LOPA. Por padrão, ela é o segundo nível mais alto, então os cenários dos dois níveis mais altos vão para a LOPA. Quando a opção **Os cenários do mesmo evento perigoso se somam frente à sua frequência tolerável** (*The scenarios of the same hazardous event add up against its tolerable frequency*) está ativada, os cenários que levam ao mesmo evento perigoso somam as suas frequências, e a soma precisa atender à menor frequência tolerável entre eles.



<a id="fig:lopa_criterion"></a>
![A aba Critério (<em>Criterion</em>) com os níveis do modelo IEC 61882.](images/screens_lopa/lopa_07_criterion.png)

*Figura 2: A aba Critério (<em>Criterion</em>) com os níveis do modelo IEC 61882.*



#### O catálogo

A aba **Catálogo** (*Catalog*) mostra o catálogo que fornece os números ao estudo. O DWSIM inclui o catálogo “Open sources (DWSIM)”, com 18 eventos iniciadores e 16 camadas de proteção. Os seus valores vêm de documentos que qualquer pessoa pode ler gratuitamente, e cada valor traz a sua fonte: a maioria deles vem da diretriz de LOPA EGPC-PSM-GL-015 \[5\], que reproduz as tabelas do CCPS \[2\], e os demais vêm da edição gratuita do Kenexis SIS Engineering Handbook \[6\]. Cada evento iniciador lista os modos de falha do modelo do HAZOP que o adotam, e cada camada de proteção indica o tipo de salvaguarda que a adota por padrão. Entre as entradas estão a falha da malha de controle do BPCS (que inclui o seu transmissor e a sua válvula de controle) com 0.1 por ano, a falha de uma bomba, compressor, ventilador ou soprador, a perda de uma utilidade e a perda de energia elétrica com 0.1 por ano, a falha do operador em executar uma tarefa de rotina com 0.01 por oportunidade, a resposta do operador a um alarme com 10 min ou mais com uma PFD de 0.1, uma válvula de alívio de mola com 0.01, e uma SIF de SIL 1, 2 e 3 com 0.1, 0.01 e 0.001.

O catálogo do DWSIM permanece como está. A equipe o copia para inserir os números da empresa, exporta um catálogo como um arquivo JSON que outras pessoas importam, e associa um catálogo ao estudo, como faz com os modelos do estudo de HAZOP.



<a id="fig:lopa_catalog"></a>
![A aba Catálogo (<em>Catalog</em>) com o catálogo do DWSIM de eventos iniciadores e camadas de proteção.](images/screens_lopa/lopa_08_catalog.png)

*Figura 3: A aba Catálogo (<em>Catalog</em>) com o catálogo do DWSIM de eventos iniciadores e camadas de proteção.*



#### Cenários

**Obter os cenários do estudo HAZOP** (*Take the scenarios from the HAZOP study*) na aba Cenários (*Scenarios*) obtém todas as causas aceitas cuja gravidade antes das recomendações está no nível do critério ou acima dele. As causas que a equipe ainda não classificou ficam de fora até que a equipe as classifique, e o mesmo botão as obtém depois sem mexer nos cenários existentes. Quando a causa é um modo de falha do modelo, o DWSIM atribui ao cenário o seu evento iniciador a partir do catálogo: uma válvula de controle que falha ou um sensor de uma malha que lê errado recebe a falha da malha de controle do BPCS, uma bomba ou um compressor que para recebe a falha de uma bomba ou compressor, e a perda de uma utilidade ou da energia elétrica recebe a sua própria entrada. Para as causas que a equipe escreveu, a equipe escolhe uma entrada do catálogo ou escreve a sua própria frequência. Um erro de operador acontece uma vez em um certo número de tarefas, então a sua entrada é uma probabilidade por demanda, e a frequência é essa probabilidade vezes as demandas por ano.

Cada cenário tem a sua descrição (o nó, o desvio e a causa), a consequência, o evento perigoso, a gravidade, o evento iniciador nas palavras do catálogo e da equipe, a frequência, as demandas por ano, a fonte da frequência e as notas. Ele também guarda uma impressão digital da sua causa: o texto, as consequências, a gravidade, o modo de falha e o objeto. Quando a equipe altera a causa no estudo de HAZOP, o cenário mostra “Mudou no HAZOP” (*Changed in the HAZOP*), e quando a causa sai do estudo de HAZOP ou fica abaixo do critério, ele mostra “Fora do HAZOP” (*Not in the HAZOP*). **Take the change from the HAZOP** traz o novo texto, a nova consequência e a nova gravidade para o cenário e mantém o seu evento iniciador e os seus fatores.

A aba Cenários mostra a lista de cenários no topo e as partes do cenário selecionado em quatro subabas abaixo dela: **Cenário** (*Scenario*) (os seus campos e a proposta do assistente), **Fatores** (*Factors*), **Camadas de proteção** (*Protection layers*) e **Hipóteses da APR** (*PrHA hypotheses*). Cada parte cabe na tela de um notebook, então a lista e a parte em que a equipe trabalha ficam visíveis ao mesmo tempo.



<a id="fig:lopa_scenarios"></a>
![Os seis cenários do estudo de exemplo, com o cenário da PV-200 falhando fechada selecionado.](images/screens_lopa/lopa_02_scenarios.png)

*Figura 4: Os seis cenários do estudo de exemplo, com o cenário da PV-200 falhando fechada selecionado.*



A APR do fluxograma também pode fornecer cenários. **Ler a APR** (*Read the PrHA*) lista as suas linhas, e **Adicionar as linhas selecionadas como cenários** (*Add the selected lines as scenarios*) cria um cenário a partir de cada linha selecionada, com a frequência do vazamento como evento iniciador e a ignição do vazamento como fator. A equipe informa a gravidade, porque a APR classifica com a sua própria matriz 5x4.

#### Condições habilitadoras e modificadores condicionais

Cada cenário tem uma lista de fatores, cada um com um tipo (habilitadora, ignição, presença, fatalidade ou outro), um texto, uma probabilidade e uma fonte \[3\]. Uma condição habilitadora é um estado em que a planta precisa estar para que o evento iniciador leve ao perigo, e um modificador condicional é a probabilidade de que o perigo atinja alguém: a liberação sofre ignição, uma pessoa está na área ou a exposição é fatal. A frequência antes das camadas é o evento iniciador vezes todos os fatores.

Quando a APR já foi lida, o estudo oferece a ignição dos vazamentos dos objetos do cenário como fatores. Para cada vazamento há dois deles: a ignição total, imediata e retardada, que vale 1 com a configuração padrão de ignição retardada da APR (método B do Purple Book \[7\], em que toda nuvem que não sofre ignição imediatamente sofre ignição mais tarde), e a ignição imediata isoladamente.



<a id="fig:lopa_factors"></a>
![O cenário do dreno do V-100 deixado aberto após a manutenção, com o seu evento iniciador por demanda e os seus três fatores.](images/screens_lopa/lopa_04_factors.png)

*Figura 5: O cenário do dreno do V-100 deixado aberto após a manutenção, com o seu evento iniciador por demanda e os seus três fatores.*



#### Camadas de proteção e as verificações do DWSIM

As camadas candidatas de um cenário são as salvaguardas da sua causa, e cada uma recebe a entrada do catálogo do seu tipo: um alarme recebe a resposta do operador a um alarme, um controlador recebe a malha de controle do BPCS, um intertravamento recebe o intertravamento do BPCS e uma válvula de alívio recebe a válvula de alívio de mola. A equipe acrescenta camadas, altera a sua entrada do catálogo ou a sua PFD, e dá crédito a cada uma ou a deixa de fora. Quando um intertravamento é uma SIF, a equipe atribui a ele uma das entradas de SIF do catálogo, e o estudo o trata como uma SIF.

O DWSIM verifica cada camada antes que o estudo dê crédito a ela, e a coluna Verificação (*Check*) diz se a camada passou, foi recusada ou não foi verificada, com o motivo na coluna Motivo (*Why*).

Independência do evento iniciador:  
uma camada não pode precisar do objeto que falha, nem de uma parte da malha de controle desse objeto, porque a falha da malha do BPCS no catálogo cobre o transmissor, o controlador e a válvula da malha.

Independência das outras camadas:  
quando duas camadas compartilham um sensor ou um elemento final, elas contam uma vez. O DWSIM mantém uma delas nesta ordem: dispositivo de alívio, SIF, desarme do BPCS, alarme, válvula de retenção, controlador.

O BPCS:  
de acordo com a IEC 61511-1:2016, cláusula 9.3.4 \[4\], um cenário dá crédito a no máximo uma camada do BPCS quando o BPCS é o evento iniciador, e a duas quando não é. Os alarmes com a resposta do operador e os desarmes que não são SIFs contam como camadas do BPCS.

Procedimentos e isolamento manual:  
um procedimento não é uma camada de proteção por si só \[1\]. Um isolamento manual precisa de um alarme que avise o operador, e quando o cenário tem esse alarme, o isolamento manual é a resposta a ele e conta uma vez junto com ele.

A execução dinâmica:  
quando o estudo de HAZOP executou a causa no modelo dinâmico, um alarme precisa deixar ao operador o tempo de resposta do estudo de HAZOP (10 min por padrão) antes do limite, incluindo o deslocamento do operador de campo até a válvula, e um desarme precisa acontecer na execução.

A válvula de alívio:  
o orifício instalado da PSV precisa cobrir a área da API 520 \[8\] para a carga de alívio que o modelo estacionário do estudo de HAZOP calculou para a causa.

O DWSIM retira o crédito de uma camada recusada. A equipe ainda pode dar crédito a ela depois de escrever o seu motivo, e a próxima verificação mantém essa decisão.



<a id="fig:lopa_layers"></a>
![As camadas de proteção do cenário da PV-200 falhando fechada: o DWSIM recusou o alarme do PIT-200, que compartilha o seu transmissor com o desarme, e o isolamento manual, e o desarme passou.](images/screens_lopa/lopa_03_layers.png)

*Figura 6: As camadas de proteção do cenário da PV-200 falhando fechada: o DWSIM recusou o alarme do PIT-200, que compartilha o seu transmissor com o desarme, e o isolamento manual, e o desarme passou.*



#### Resultados e SIL alvo

**Calcular** (*Compute*) na aba Resultados (*Results*) multiplica a frequência de cada cenário antes das camadas pela PFD de cada camada creditada, o que fornece a frequência mitigada do cenário e o seu nível de probabilidade. Os cenários de um evento perigoso se somam, e a razão entre a soma e a menor frequência tolerável entre eles diz se o evento está dentro do critério. A frequência sem as SIFs conta apenas as camadas creditadas que não são SIFs, e a redução de risco que uma SIF precisa proporcionar é essa frequência dividida pela frequência tolerável. A sua faixa fornece o SIL alvo do evento (tabela [2](#tab:lopa_sil)), e a janela escreve uma recomendação para cada evento acima do critério.



<a id="tab:lopa_sil"></a>



| **Redução de risco para uma SIF** | **SIL alvo** |
|:---|:---|
| Até 10 | Uma SIF não é necessária; quando o evento está acima do critério, outra camada pode cobrir a diferença |
| Acima de 10, até 100 | SIL 1 |
| Acima de 100, até 1000 | SIL 2 |
| Acima de 1000, até 10000 | SIL 3 |
| Acima de 10000 | Além do SIL 3: altere o projeto |

Tabela 2: O SIL alvo a partir da redução de risco que uma SIF precisa proporcionar (IEC 61511-1, modo de baixa demanda).





<a id="fig:lopa_results"></a>
![A aba Resultados (<em>Results</em>) do estudo de exemplo: os eventos perigosos, os cenários e as SIFs.](images/screens_lopa/lopa_05_results.png)

*Figura 7: A aba Resultados (<em>Results</em>) do estudo de exemplo: os eventos perigosos, os cenários e as SIFs.*



#### Funções instrumentadas de segurança

Cada camada creditada cuja entrada do catálogo é uma SIF pertence à SIF do seu nome, e o SIL alvo de uma SIF é o maior alvo entre os eventos que ela protege. A grade de SIFs mostra o SIL que as camadas creditam, o alvo e o status (suficiente, elevar para um SIL maior ou alterar o projeto). O DWSIM redige a especificação de requisitos de segurança (SRS) de cada SIF: os sensores, a lógica, os elementos finais e o estado seguro vêm do intertravamento de mesmo nome no OTS (*Operator Training Simulator*), e o tempo do desarme após a falha vem das execuções dinâmicas do estudo de HAZOP. A equipe escreve o estado seguro, o tempo de segurança do processo, o tempo de resposta requerido e o intervalo de teste de prova, para o qual o DWSIM propõe 12 meses. O rascunho é um ponto de partida que a equipe completa e confere com a cláusula 10 da IEC 61511-1 \[4\].

#### Propostas ao estudo de HAZOP

**Propor os resultados ao estudo HAZOP** (*Propose the results to the HAZOP study*) envia, para cada cenário completo que veio de uma causa, a classificação depois das camadas (a gravidade e o nível de probabilidade da frequência mitigada) e a recomendação do seu evento a essa causa, como uma proposta marcada como LOPA. A equipe a aceita ou a rejeita na planilha do HAZOP. A LOPA não é o assistente de IA, então essas propostas ficam fora dos itens assistidos pela IA.

#### Dicas

O painel **Dicas** (*Hints*), à direita das abas, lista as verificações do DWSIM sobre o estudo ao lado das dicas do assistente de IA. O botão **Dicas** no topo mostra quantas dicas estão em aberto, e ele mostra e oculta o painel. Cada dica tem uma lâmpada: laranja para um aviso das verificações do DWSIM, amarela para uma informação e azul para uma dica do assistente. Quando a equipe seleciona uma dica, a caixa abaixo da lista mostra o seu texto completo, e os botões **Aceitar** (*Accept*), **Deixar de lado** (*Set aside*), **Mostrar o cenário** (*Show the scenario*) e **Pedir uma revisão ao assistente** (*Ask the assistant for a review*) respondem a ela. As verificações do DWSIM são executadas cada vez que uma aba é aberta. Elas encontram os cenários aos quais falta um número, os cenários cuja causa mudou no estudo de HAZOP ou saiu dele, as frequências de um evento iniciador escritas pela própria equipe, fatores que juntos reduzem a frequência mais de 100 vezes, camadas recusadas que a equipe credita, eventos perigosos acima do critério, e SIFs além do SIL 3, abaixo do seu alvo, sem um tempo de segurança do processo ou com uma resposta mais lenta que a metade dele.



<a id="fig:lopa_hints"></a>
![O painel Dicas (<em>Hints</em>) do estudo de exemplo, ao lado da aba Resultados (<em>Results</em>), com os cinco achados das verificações do DWSIM.](images/screens_lopa/lopa_06_hints.png)

*Figura 8: O painel Dicas (<em>Hints</em>) do estudo de exemplo, ao lado da aba Resultados (<em>Results</em>), com os cinco achados das verificações do DWSIM.*



#### Relatórios

**Exportar relatório** (*Export report*) grava em uma pasta o relatório em Word e em PDF, a pasta de trabalho do Excel com as planilhas Study, Scenarios, Layers, Events, SIF e Catalog, e o P&ID que o CADCraft desenha com os sensores e os elementos finais de cada SIF marcados (por enquanto, os seus balões de instrumento ficam pretos). O relatório traz o estudo e a equipe, o critério, os resultados por evento, cada cenário com os seus fatores, as suas camadas, as verificações do DWSIM e a tendência da execução dinâmica do HAZOP que as verifica, as SIFs com o rascunho da sua SRS, as recomendações, os cenários ainda a completar, os itens assistidos pela IA, e as entradas do catálogo que o estudo usa, com as suas fontes. **Formulário do documento...** (*Document form...*) escolhe o formulário do relatório, Petrobras N-381 ou ISO 7200, e preenche os seus campos (seção [Formulários dos documentos](247-desenhos-com-o-cadcraft.md#sec:document_forms)).

Os estudos de LOPA também entram no relatório da simulação. Quando o fluxograma tem um estudo de LOPA e a assinatura é Premium, a janela Relatório (*Report*) do menu Resultados (*Results*) oferece a seção **Estudo de LOPA** (*LOPA Study*), na qual você marca os estudos que o relatório inclui. A seção é gerada com as outras seções do relatório, em PDF, Word, Excel ou HTML.

#### O assistente de IA

O assistente de IA do DWSIM tem nove ferramentas para o estudo de LOPA. Os seus nomes começam com `dwsim_lopa_` e terminam em inspect, study, import, scenario, results, draft, tips, tip e export. Com elas, ele lê os estudos e o catálogo, inicia um estudo, obtém os cenários, lê um cenário com as suas verificações, lê os resultados, propõe um evento iniciador, fatores, camadas ou uma recomendação para um cenário, escreve dicas e exporta o relatório. Tudo o que ele escreve aguarda a equipe: uma proposta aguarda no seu cenário com **Aceitar proposta** (*Accept proposal*) e **Rejeitar proposta** (*Reject proposal*), e uma dica aguarda no painel Dicas. **Pedir ao assistente que revise este cenário** (*Ask the assistant to review this scenario*) na aba Cenários envia o cenário selecionado ao assistente.

#### Exemplo: a planta de separação em dois estágios

O arquivo `hazop_two_stage_separation.dwxmz` dos tutoriais contém, ao lado dos estudos de HAZOP da planta de separação em dois estágios, um estudo de LOPA em cada idioma (“Unit 100 LOPA” e “LOPA da Unidade 100”). O estudo obtém as 6 causas de gravidade 4 e 5. Duas causas de gravidade 3 ficam abaixo do critério, e 49 causas aceitas ficam de fora porque ainda não foram classificadas. A Tabela [3](#tab:lopa_example) apresenta os quatro eventos perigosos.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Evento perigoso** | **Tolerável** |  |  |  |  |
| **SIFs** | **Mitigada** |  |  |  |  |
| **de risco** |  |  |  |  |  |
| **alvo** |  |  |  |  |  |
| Sobrepressão no V-200 por blow-by de gás | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| Perda de contenção do V-100 no dreno | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| Sobrepressão no V-100 | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | além do SIL 3 |
| Sobrepressão no V-200 | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Tabela 3: Os eventos perigosos do estudo de exemplo, por ano.



Sobrepressão no V-200 por blow-by de gás:  
quando a LV-100 falha aberta, uma falha de malha do BPCS com 0.1 por ano, 2.62 t/h de gás passam (blow-by) para o V-200. O DWSIM recusou o isolamento manual da LV-100, porque um alarme não avisa o operador nesse cenário. A equipe acrescentou uma PSV-200 planejada, dimensionada para o blow-by (orifício H), com uma PFD de 0.01, o que leva o evento a $10^{-3}$ por ano. O evento ainda precisa de uma SIF de SIL 1 com uma redução de risco de 100.

Perda de contenção do V-100 no dreno:  
o operador deixa o dreno do V-100 aberto após a manutenção, com uma probabilidade de 0.01 por tarefa e 4 tarefas por ano. Os fatores são a manutenção com a unidade em operação (0.5), a ignição imediata do pequeno vazamento do espaço de líquido do V-100 que a APR calcula (0.4) e um técnico perto do dreno (0.25). O DWSIM recusou o checklist de retorno da manutenção porque ele é um procedimento, então o evento chega a $2\times10^{-3}$ por ano e precisa de SIL 3. Quando o evento iniciador é um erro do operador, as correções inerentes vêm primeiro: um lacre (car seal) ou um cadeado na válvula de dreno, ou uma segunda válvula de bloqueio, reduzem a frequência do próprio erro.

Sobrepressão no V-100:  
três cenários levam a ela: um tampão de hidrato na linha 3 (os 0.1 por ano da própria equipe, dois tampões em 20 anos), a PV-100 falhando fechada e a medição do PIC-100 falhando baixa. O desarme por pressão alta do V-100 (PIT-100 HH, que fecha a FV-100) é creditado em cada um como uma SIF de SIL 2. Nos cenários da PV-100 e do PIC-100, o DWSIM recusou o alarme do PIT-100 porque ele compartilha o PIT-100 com o desarme. No cenário da PV-100 falhando fechada, o desarme passou porque ele ocorre em 03:45 na execução dinâmica, com a falha em 01:00. Os três cenários somam $3\times10^{-3}$ por ano frente a $10^{-6}$, a menor frequência tolerável dos três. O evento precisa de uma redução de risco de 300000, além do SIL 3, então o projeto precisa mudar. O modelo estacionário do estudo de HAZOP mostra que o V-100 pode atingir 44 bar g frente à sua pressão de projeto estimada de 31.9 bar g, então uma válvula de alívio dimensionada para a saída bloqueada (1.13 t/h, orifício D) ou uma pressão de projeto acima de 44 bar g é onde a equipe procura primeiro.

Sobrepressão no V-200:  
quando a PV-200 falha fechada, a falha da malha do BPCS com 0.1 por ano é multiplicada pela presença de alguém na área (0.1, porque as rondas levam 2.4 h por dia) e pela ignição da liberação (0.3). O desarme por pressão alta do V-200 (PIT-200 HH, que fecha a LV-100 e coloca o PIC-200 em manual) é creditado como uma SIF de SIL 2 com uma PFD de $3\times10^{-3}$, e o DWSIM recusou o alarme do PIT-200 porque ele compartilha o transmissor. O evento chega a $9\times10^{-6}$ por ano, dentro de $10^{-5}$, e o SIL 2 creditado é suficiente. O rascunho da sua SRS mostra o desarme 02:05 após a falha, um tempo de segurança do processo de 600 s, um tempo de resposta de 60 s e um intervalo de teste de prova de 12 meses.

No total, um evento perigoso está dentro do critério e três estão acima dele. As dicas do DWSIM repetem os três eventos acima do critério, o desarme por pressão alta do V-100, que precisaria ir além do SIL 3, e a frequência própria da equipe para o cenário de hidrato. O relatório do estudo de exemplo (14 páginas) é publicado com os tutoriais, junto com a pasta de trabalho do Excel.

#### Limitações

- Os números do catálogo são valores típicos de fontes abertas. Uma empresa que tem os seus próprios dados, ou o seu próprio critério de risco, os coloca em uma cópia do catálogo e na aba Critério.

- O DWSIM verifica uma camada com o modelo somente quando o estudo de HAZOP executou a sua causa: os desarmes e os alarmes precisam de uma execução dinâmica, e as válvulas de alívio precisam do dimensionamento estacionário da causa. Uma camada que o fluxograma não tem, como uma válvula de alívio planejada, fica sem verificação.

- Os fatores e as PFDs que a equipe escreve são de responsabilidade da equipe. Uma SIF creditada abaixo da PFD do catálogo para o seu SIL precisa da verificação de SIL do seu projeto.

- A SRS é um rascunho. A equipe a completa e a confere com a IEC 61511-1 antes do projeto da SIF.

#### Referências

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, Nova York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Genebra, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, comitê de PSM da EGPC.

Kenexis, SIS Engineering Handbook, edição gratuita.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, Haia, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10.ª ed., American Petroleum Institute, Washington, 2020.

