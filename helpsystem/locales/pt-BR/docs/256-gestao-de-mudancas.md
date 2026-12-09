# Gestão de mudanças

#### Visão geral {#visão-geral-75}

Uma planta muda depois dos seus estudos de perigos: um set point sobe, um alarme muda, uma válvula é substituída, um componente entra. A OSHA 29 CFR 1910.119(l) \[1\] e as diretrizes do CCPS \[2, 3\] pedem que a empresa revise cada mudança antes que ela entre em serviço, e que treine os operadores e verifique a planta antes da partida (a revisão de segurança de pré-partida da 1910.119(i)). A revisão precisa saber o que a mudança afeta.

A gestão de mudanças (MOC) do DWSIM compara o fluxograma aberto, que é a planta depois da mudança, com a planta antes dela. Ela pondera cada condição operacional frente aos seus limites e encontra o que a mudança atinge no estudo de HAZOP (Seção [§](254-estudo-de-hazop.md#sec:hazop)), na APR, no estudo de LOPA (Seção [§](255-estudo-de-lopa.md#sec:lopa)) e no treinamento de operadores. Ela executa novamente as causas atingidas na nova planta e mantém o registro da mudança até o seu encerramento. Tudo o que o assistente de IA propõe aguarda a equipe.

A gestão de mudanças faz parte do DWSIM Patreon, nível 2 (Premium), na interface clássica e na interface multiplataforma. Quando a assinatura está ativa, o menu **Segurança** (*Process Safety*) tem o item **Gestão de Mudanças** (*Management of Change*). A janela tem as abas **Linhas de base** (*Baselines*), **Alterações** (*Changes*), **Comparação** (*Comparison*), **Impacto** (*Impact*), **Requantificação** (*Requantification*), **Documentos** (*Documents*) e **Registro** (*Record*), na ordem do trabalho, e os botões **Nova mudança** (*New change*), **Excluir** (*Delete*), **Salvar** (*Save*) e **Exportar relatório...** (*Export report...*) no topo. O botão **Dicas** (*Hints*), ao lado deles, mostra e oculta o painel de dicas à direita das abas. A janela abre na aba Linhas de base enquanto o fluxograma não tem uma mudança, e na aba Alterações quando já tem uma. A linha cinza no rodapé da janela mostra a situação da mudança selecionada: se ela foi comparada, as linhas de impacto e os documentos ainda pendentes, e os pontos do registro ainda em aberto. Os rótulos da janela ficam em inglês, e cada mudança tem o seu próprio idioma (inglês ou português) para o relatório e para as respostas do DWSIM. As mudanças e as linhas de base ficam guardadas dentro do arquivo da simulação.

#### Linhas de base

Uma linha de base é uma cópia do fluxograma guardada dentro do arquivo da simulação: os objetos e as suas conexões, os componentes, os pacotes de propriedades, as reações, e os intertravamentos e os cenários do treinamento de operadores. Os estudos ficam de fora dela, porque os números nos estudos já representam a planta antes da mudança. A equipe cria uma linha de base na aba Linhas de base (*Baselines*) quando o fluxograma é a planta que ela estudou, e marca os estudos aos quais a linha de base corresponde. No exemplo desta seção, a planta de separação em dois estágios das seções de HAZOP e de LOPA, a linha de base guarda 31 objetos em 137 kB. Quando uma mudança é encerrada, uma nova linha de base da planta depois da mudança passa a ser a mais recente.

#### As mudanças e a planta antes delas

**Nova mudança** (*New change*) numera a mudança (MOC-001, MOC-002, ...) e a compara com a linha de base mais recente. A aba Alterações (*Changes*) contém o título, a descrição, quem solicita a mudança, o seu tipo (permanente, temporária, emergencial ou substituição equivalente), a data em que uma mudança temporária deixa de valer, o status (rascunho, triagem, revisão, aprovada, implementada, encerrada) e o idioma. Em vez de uma linha de base, a planta antes da mudança pode ser outro arquivo de simulação, que o DWSIM lê como XML sem abri-lo. O fluxograma aberto é sempre a planta depois da mudança.



<a id="fig:moc_changes"></a>
![A aba Alterações (<em>Changes</em>) com a mudança do exemplo, MOC-001, em inglês, e a mesma mudança em português, MOC-002.](images/screens_moc/moc_01_changes.png)

*Figura 1: A aba Alterações (<em>Changes</em>) com a mudança do exemplo, MOC-001, em inglês, e a mesma mudança em português, MOC-002.*



No exemplo, a operação quer enviar mais gás para o coletor de gás combustível, então ela solicita elevar o set point do PIC-200, que mantém a pressão do V-200, de 8 para 9 bar. A mudança também eleva o alarme H do PIT-200 de 10.5 para 11 bar, para que ele não soe na operação normal. O alarme HH em 12 bar e o desarme por pressão alta do V-200 permanecem como estão.

#### A comparação

A aba Comparação (*Comparison*) reconstrói os objetos da planta antes da mudança a partir do seu XML, com os tipos do fluxograma aberto, para que as duas plantas leiam os seus valores pelas mesmas propriedades, nomes e unidades. A Tabela [1](#tab:moc_kinds) lista o que a comparação examina.



<a id="tab:moc_kinds"></a>



| **Tipo** | **O que ela compara** |
|:---|:---|
| Objetos | Objetos adicionados, removidos e renomeados; as conexões, pelo id do objeto |
| Entradas | As propriedades graváveis das operações unitárias e das correntes de alimentação; o set point, os ganhos, o modo e a faixa de saída dos controladores; a pressão de ajuste e o orifício das válvulas de alívio |
| Alarmes | Os alarmes H, HH, L e LL dos instrumentos e a variável que eles medem |
| Intertravamentos | Os intertravamentos do treinamento de operadores, campo a campo |
| Modelos | Componentes, pacotes de propriedades e reações |
| Condições operacionais | Ponderadas frente aos seus limites |

Tabela 1: O que a comparação examina.



Uma condição operacional conta quando um limite a vigia e a mudança cruza o limite, ou retira mais de 25 % da margem até ele. Os limites são os alarmes dos instrumentos, a pressão de ajuste de uma válvula de alívio frente à pressão da sua entrada, e os limites de projeto dos estudos de HAZOP frente à maior pressão e à maior temperatura das correntes do equipamento. A condição antes da mudança é ponderada frente ao limite de antes, e a condição depois frente ao limite de depois, então uma redução na pressão de ajuste de uma válvula de alívio aparece mesmo quando a pressão não muda. Uma corrente que nenhum limite vigia conta quando a sua pressão varia mais de 5 %, a sua temperatura mais de 10 K, a sua vazão mássica mais de 10 % ou uma fração molar mais de 0.02. Cada diferença é classificada como *além de um limite* (*past a limit*), *atenção* (*attention*) (uma margem que encolheu, uma salvaguarda que mudou) ou *mudado* (*changed*). No exemplo, a comparação encontra as duas edições, e ambas precisam de atenção.



<a id="fig:moc_comparison"></a>
![A comparação da MOC-001: o alarme H do PIT-200 e o set point do PIC-200.](images/screens_moc/moc_03_comparison.png)

*Figura 2: A comparação da MOC-001: o alarme H do PIT-200 e o set point do PIC-200.*



#### O que a mudança atinge

A aba Impacto (*Impact*) lista as partes dos estudos, do treinamento de operadores ou de uma triagem que a mudança atinge, cada uma com o seu motivo. Um nó do HAZOP é atingido quando um dos seus objetos mudou, uma causa quando o seu objeto ou uma das suas salvaguardas mudou, e um desvio quando uma condição do nó se moveu em direção a um limite no sentido do desvio. A APR lista os vazamentos de cada linha ou item de equipamento cujo inventário ou cujas condições mudaram. A LOPA lista os cenários cujos objetos ou camadas mudaram, e as SIFs cujo intertravamento, sensores ou elementos finais mudaram. O treinamento lista os operadores dos alarmes, intertravamentos e controladores alterados, e os cenários do OTS que usam os objetos alterados. Uma mudança de um alarme atinge apenas o que depende desse nível de alarme: uma salvaguarda de alarme que cita o nível, e um intertravamento ou uma SIF que o lê. Quando o fluxograma não tem um estudo, uma triagem sobre o modelo ocupa o lugar dele, e ela recomenda um estudo de HAZOP quando encontra algo grave.

A equipe marca cada item como revalidado ou não aplicável, com uma nota, e uma nova comparação mantém as respostas. As listas **Estudo** (*Study*) e **Status** no topo mostram as linhas de um estudo ou as que ainda estão pendentes, e os botões ao lado de **Marcar as linhas selecionadas** (*Mark the selected lines*) respondem a várias linhas selecionadas de uma vez. No exemplo, a mudança atinge 20 itens: o nó 3 V-200 e seis das suas causas em cada estudo de HAZOP, o cenário 6 (PV-200 falha fechada) em cada estudo de LOPA por meio da sua camada de alarme do PIT-200, e quatro itens de treinamento.



<a id="fig:moc_impact"></a>
![O impacto da MOC-001.](images/screens_moc/moc_04_impact.png)

*Figura 3: O impacto da MOC-001.*



#### Os números antes e depois

A aba Requantificação (*Requantification*) executa novamente, no fluxograma aberto, a quantificação estacionária e, quando solicitado, as execuções dinâmicas das causas do HAZOP atingidas, e verifica novamente as camadas dos cenários de LOPA que as seguem. Ela trabalha sobre cópias dos estudos, então os estudos mantêm os números que a equipe aprovou, e esses são os números antes da mudança. Um estudo de HAZOP inicia as suas execuções dinâmicas a partir de um estado armazenado, o que desfaria a mudança. Por isso, as execuções partem de uma cópia temporária do estado com os campos que a mudança alterou aplicados por cima, e o DWSIM remove a cópia após as execuções. A Tabela [2](#tab:moc_example) apresenta os números do exemplo para a causa em que a PV-200 falha fechada.



<a id="tab:moc_example"></a>



| **Número**                        | **Antes** | **Depois** |
|:----------------------------------|:----------|:-----------|
| Primeiro alarme (H do PIT-200)    | 02:15     | 02:25      |
| Limite (HH e o desarme em 12 bar) | 03:00     | 02:55      |
| Tempo de segurança do processo    | 00:45     | 00:30      |
| Desarme por pressão alta do V-200 | 03:05     | 03:00      |

Tabela 2: PV-200 falha fechada, antes e depois da MOC-001 (execução dinâmica, falha em 01:00).



Com o V-200 a 9 bar, o alarme H chega mais tarde e o limite mais cedo, então o operador tem 30 s em vez de 45 s. O desarme ainda atua antes que o limite HH seja ultrapassado, então a verificação da SIF no estudo de LOPA ainda passa. Um limite que chega mais tarde é lido como mudado, e não como melhor, porque a mudança pode ter movido o alarme ou o desarme que define o limite.



<a id="fig:moc_before_after"></a>
![A aba Requantificação (<em>Requantification</em>) da MOC-001: 12 causas, 8 execuções dinâmicas e 2 cenários de LOPA.](images/screens_moc/moc_05_before_after.png)

*Figura 4: A aba Requantificação (<em>Requantification</em>) da MOC-001: 12 causas, 8 execuções dinâmicas e 2 cenários de LOPA.*



#### Os documentos

A aba Documentos (*Documents*) lista os documentos que a mudança pede que a equipe revise, cada um com o seu motivo. O DWSIM monta a lista a partir de três fontes:

- **As diferenças:** se um objeto é adicionado, removido ou conectado de outra forma, a lista inclui o diagrama de fluxo de processo (PFD), o P&ID, a lista de linhas, de equipamentos ou de instrumentos, os isométricos, a planta de locação (plot plan) ou a configuração do sistema de controle, e a folha de dados de um novo equipamento. Um alarme alterado pede a lista de alarmes e set points, um intertravamento alterado pede a matriz de causa e efeito, a pressão de ajuste ou o orifício de uma válvula de alívio pedem as memórias de cálculo e as folhas de dados dos dispositivos de alívio, uma condição de corrente pede o balanço de massa e energia, e uma entrada de um equipamento pede a sua folha de dados.

- **Os estudos:** o relatório de cada estudo de HAZOP, APR e LOPA com itens na aba Impacto, e o material de treinamento de operadores quando a mudança atinge cenários de treinamento.

- **A triagem:** os documentos de cada pergunta do questionário respondida com Sim (*Yes*), como as fichas de dados de segurança (FDS) para um novo componente, a especificação de requisitos de segurança para uma SIF e os procedimentos.

Em cada linha, a equipe escreve o número do documento, a revisão que incorpora a mudança, o responsável e uma nota, e define o status como Pendente (*Pending*), Revisado (*Revised*) ou Não aplicável (*Not applicable*). **Revisado**, **Não aplicável** e **Pendente** marcam todas as linhas selecionadas, e a lista **Status** filtra a tabela. **Adicionar documento** (*Add document*) adiciona um documento que só a equipe conhece, e **Remover documento** (*Remove document*) o remove. Se uma linha que o DWSIM listou não precisa de revisão, marque-a como Não aplicável com uma nota. A lista acompanha a mudança enquanto ela está aberta: quando a equipe compara novamente ou responde à triagem, as linhas mantêm as suas respostas, novas linhas entram e uma linha cujo motivo deixou de existir sai. Depois que a mudança é encerrada, a lista permanece como estava.

**Gravar rascunhos...** (*Write drafts...*) grava, a partir do fluxograma aberto, os documentos que o DWSIM consegue gerar, em uma pasta que você escolhe. Se mais de uma linha estiver selecionada, ele grava essas linhas; caso contrário, grava todas as linhas que puder. A coluna Rascunho (*Draft*) diz o que o DWSIM consegue gravar para cada linha e, depois que ele os gravou, os arquivos e a data. Os rascunhos são:

- o PFD com a tabela de correntes, o P&ID com os objetos alterados e adicionados marcados, a folha de dados de um item, a planta de locação e os isométricos de tubulação, todos desenhados pelo CADCraft (se o CADCraft não estiver instalado, o PFD é a imagem do fluxograma com a mudança marcada);

- o balanço de massa e energia do gerador de relatórios, em PDF e Excel;

- a lista de equipamentos, a lista de instrumentos, a lista de alarmes e set points e a matriz de causa e efeito, como pastas de trabalho do Excel geradas a partir do modelo, nas quais as linhas dos objetos que a mudança afetou vêm preenchidas e dizem o que mudou;

- a lista de linhas, como um arquivo CSV;

- o rascunho da especificação de requisitos de segurança de cada SIF do estudo de LOPA, como uma pasta de trabalho do Excel;

- o relatório de cada estudo de HAZOP e de LOPA, e a pasta de trabalho de inventário de uma APR.

O DWSIM não tem um gerador para a configuração do sistema de controle, as memórias de cálculo dos dispositivos de alívio, as fichas de dados de segurança, o material de treinamento, os procedimentos e o plano de emergência, nem para os documentos que a equipe acrescentou. Um rascunho é o ponto de partida da revisão, então o status da linha continua com a equipe.



<a id="fig:moc_documents"></a>
![A aba Documentos (<em>Documents</em>) da MOC-001: oito documentos do DWSIM e um que a equipe acrescentou.](images/screens_moc/moc_07_documents.png)

*Figura 5: A aba Documentos (<em>Documents</em>) da MOC-001: oito documentos do DWSIM e um que a equipe acrescentou.*



#### O registro e o encerramento

A aba Registro (*Record*) contém a triagem (doze perguntas, que o DWSIM responde a partir da comparação e do impacto quando consegue, e que a equipe responde ou altera), as ações, as aprovações e a revisão de segurança de pré-partida (oito pontos). Uma linha acima dessas partes lista o que ainda falta entre a mudança e o seu encerramento, incluindo os documentos que ainda estão pendentes. **Encerrar a mudança...** (*Close the change...*) a encerra, com os pontos que ainda estavam em aberto escritos na nota de encerramento. Cada estudo de HAZOP, APR e LOPA que a mudança atingiu recebe uma revisão com o número da mudança e os seus itens, que os relatórios desses estudos mostram. Uma nova linha de base da planta depois da mudança passa a ser a mais recente.



<a id="fig:moc_record"></a>
![A triagem da MOC-001, com as respostas do DWSIM e da equipe.](images/screens_moc/moc_06_record.png)

*Figura 6: A triagem da MOC-001, com as respostas do DWSIM e da equipe.*



A triagem e a revisão de pré-partida fazem as perguntas de um questionário, e a linha acima da tabela de triagem indica o nome dele. Uma empresa que tem o seu próprio questionário de gestão de mudanças pode carregá-lo no lugar do questionário do DWSIM. **Exportar questionário...** (*Export questionnaire...*) grava o questionário atual em um arquivo JSON, que é o ponto de partida para o questionário próprio da empresa, e **Importar questionário...** (*Import questionnaire...*) carrega um arquivo. O arquivo tem um campo `Name`, uma lista `Screening` e uma lista `Pssr`. Cada pergunta tem um campo `Key`, o seu campo `Text` em inglês e o seu campo `TextPt` em português, um campo `Rule` e uma lista `Documents`. A regra é a chave da pergunta do DWSIM cuja resposta automática a pergunta adota (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` ou `newstudy` na triagem); se ela estiver vazia, apenas a equipe responde. A lista `Documents` contém o que vai para a aba Documentos quando a resposta é Sim: um tipo que o DWSIM conhece (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) ou o nome de um documento da empresa. A mudança atual adota o questionário importado enquanto está aberta, e as novas mudanças do fluxograma também; as respostas às perguntas que mantêm a sua chave permanecem. Cada mudança guarda a sua própria cópia, então um questionário carregado depois não reescreve o registro de uma mudança encerrada. **Usar o do DWSIM** (*Use DWSIM’s*) volta ao questionário do DWSIM.

#### Marcações, relatório e o assistente de IA

**Marcar no fluxograma e no 3D** (*Mark on the flowsheet and in 3D*) coloca um halo nos objetos alterados (laranja) e adicionados (verde) do fluxograma, e os destaca e rotula na janela 3D. **Exportar relatório...** (*Export report...*), no topo da janela, grava o relatório em Word e PDF, a pasta de trabalho e o P&ID com a mudança marcada. O relatório tem uma seção com os documentos e indica o questionário da triagem. No P&ID, as linhas, os equipamentos e os instrumentos marcados recebem a cor da sua marcação. O painel Dicas (*Hints*) lista os achados das verificações do DWSIM sobre a mudança: uma comparação ausente, uma condição além de um limite, uma válvula de alívio ou um intertravamento com itens pendentes, números que pioraram sem uma ação, um SIL alvo que subiu, uma mudança temporária com a data vencida, treinamento pendente depois que a mudança é aprovada, documentos pendentes depois que a mudança é implementada, e uma mudança em serviço sem a sua revisão de pré-partida. O assistente de IA lê a mudança por meio das suas ferramentas, escreve dicas e pode deixar uma proposta (uma descrição, respostas da triagem e ações), que entra na mudança somente quando a equipe a aceita. Somente a equipe aprova, implementa ou encerra uma mudança, responde aos itens de impacto, marca os documentos e assina as aprovações. **Formulário do documento...** (*Document form...*) escolhe o formulário do relatório, Petrobras N-381 ou ISO 7200, e preenche os seus campos (seção [Formulários dos documentos](247-desenhos-com-o-cadcraft.md#sec:document_forms)).

As mudanças também entram no relatório da simulação. Quando o fluxograma tem uma mudança e a assinatura é Premium, a janela Relatório (*Report*) do menu Resultados (*Results*) oferece a seção **Gestão de Mudanças** (*Management of Change*), na qual você marca as mudanças que o relatório inclui. A seção é gerada com as outras seções do relatório, em PDF, Word, Excel ou HTML.

#### Limitações

- A comparação lê o que o fluxograma contém. Uma mudança fora do modelo, como um novo procedimento, um novo material de construção ou uma mudança no quadro de pessoal, precisa das respostas da equipe na triagem.

- O modelo estacionário usa as condições do fluxograma aberto como elas estão. Se a mudança desloca o ponto de operação, o fluxograma precisa ser resolvido no novo ponto antes da comparação.

- A requantificação executa as causas que a mudança atinge. Uma causa que a mudança afeta por outro caminho, que as ligações do estudo não mostram, precisa da revisão da equipe ou de uma requantificação do estudo inteiro na janela do HAZOP.

- O DWSIM guarda nomes e datas como as aprovações; ele não tem usuários, assinaturas ou notificações. Uma empresa que precisa deles também mantém a mudança no seu sistema de fluxo de trabalho e anexa o relatório.

#### Referências

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, parágrafos (i) Pre-startup safety review e (l) Management of change, U.S. Department of Labor.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

