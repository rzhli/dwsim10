# Estudo de HAZOP

#### Visão geral {#visão-geral-73}

Um estudo de perigos e operabilidade (HAZOP) percorre uma planta uma parte de cada vez e pergunta, para cada variável de processo, o que acontece se ela se desviar da intenção de projeto: mais pressão, menos vazão, ausência de nível, fluxo reverso. Para cada desvio, a equipe anota as causas, as consequências, as salvaguardas que o detectam ou o interrompem, o risco e as recomendações. O método é descrito na IEC 61882 \[1\], e as diretrizes do CCPS \[2\] e o guia de HAZOP de Crawley e Tyler \[3\] descrevem como uma equipe o conduz.

Uma equipe de HAZOP passa boa parte do tempo copiando informações que já estão na simulação: as condições operacionais de cada linha, as malhas, os limites de alarme, os intertravamentos e as válvulas de alívio. O estudo de HAZOP do DWSIM parte dessas informações. O DWSIM propõe os nós, escreve as causas que consegue encontrar no fluxograma com as suas salvaguardas e dá a cada causa os seus números a partir do modelo estacionário e, quando o fluxograma tem uma configuração dinâmica, a partir de uma execução dinâmica. A equipe lê, corrige e completa a planilha, classifica os riscos e escreve as recomendações. Tudo o que o programa ou o assistente de IA propõe continua sendo um rascunho até que a equipe o aceite.

O estudo de HAZOP faz parte do DWSIM Patreon, nível 2 (Premium), na interface clássica e na interface multiplataforma. Quando a assinatura está ativa, um menu **Segurança** (*Process Safety*) aparece na barra de menus principal com o item **Estudo de HAZOP** (*HAZOP Study*). Os estudos ficam guardados dentro do arquivo da simulação, então eles acompanham o fluxograma, e um fluxograma pode conter vários estudos. A linha cinza no rodapé da janela mostra a situação do estudo: os nós, os desvios sem causa, os rascunhos a revisar, as causas sem classificação e as ações em aberto.

#### O estudo e o seu modelo

A aba **Estudo** (*Study*) contém o nome do estudo, a instalação, o escopo, a base (o caso de projeto e a sua revisão), a equipe e as sessões. **Novo estudo** (*New study*) inicia um estudo com o modelo IEC 61882 em inglês, e a lista **Modelo** (*Template*) com **Usar este modelo** (*Use this template*) o altera. Um modelo define o idioma do estudo, os seus parâmetros de processo, as palavras-guia de cada parâmetro, as colunas da planilha e a matriz de risco.

O DWSIM inclui o modelo IEC 61882 em inglês e em português. Ele tem as onze palavras-guia da IEC 61882:2016 (não, mais, menos, assim como, parte de, reverso, diferente de, cedo, tarde, antes, depois), dez parâmetros (vazão, pressão, temperatura, nível, composição, reação, fase, utilidades, partida e parada, manutenção), as treze colunas da planilha padrão e uma matriz de risco 5x5 com as categorias Baixo, Médio, Alto e Muito alto. Uma empresa pode copiar o modelo, alterá-lo e exportá-lo como um arquivo JSON que outras pessoas importam. Quando um estudo já tem nós, ele mantém o seu modelo, porque os desvios da planilha seguem esse modelo.



<a id="fig:hazop_study"></a>
![A aba Estudo (<em>Study</em>) do estudo de exemplo: detalhes, modelo, equipe e sessões.](images/screens_hazop/hazop_en_01_study.png)

*Figura 1: A aba Estudo (<em>Study</em>) do estudo de exemplo: detalhes, modelo, equipe e sessões.*



#### Nós

**Propor nós** (*Propose nodes*) divide o fluxograma em nós. Cada nó começa em um item principal (um vaso, tanque, coluna, trocador, aquecedor ou resfriador, reator, bomba, compressor ou expansor) e inclui as linhas ao seu redor até um limite. Um limite é uma válvula de controle, uma válvula cuja queda de pressão está acima de um valor (3 bar por padrão), uma válvula de alívio ou outro item principal. A válvula em um limite fica com o nó a montante dela, um misturador fica com o nó que ele alimenta, e um divisor fica com o nó que o alimenta. Os controladores e os instrumentos ficam com o nó do que eles medem, e o DWSIM escreve uma intenção de projeto para cada nó a partir das suas condições operacionais.

Em seguida, a equipe ajusta os nós. Ela pode mesclar nós, criar um novo nó com alguns objetos de outro (**Criar um nó com estes** (*Make a node of these*)), renomeá-los, alterar a sua intenção de projeto e a sua cor, e adicionar ou remover objetos. Os objetos do fluxograma que não estão em um nó aparecem listados abaixo da grade de nós. Quando um nó está selecionado, ele aparece na sua cor no fluxograma 2D, na janela 3D (**Mostrar em 3D** (*Show in 3D*)) e no P&ID (**P&ID do nó**, que o CADCraft desenha com cada nó na sua cor e com o seu número).

Abaixo dos objetos, a aba Nós (*Nodes*) contém os limites de projeto dos equipamentos do nó. Até que a equipe escreva os valores das folhas de dados, o DWSIM os estima como 1.1 vez a pressão operacional (pelo menos 1 bar acima dela) e a temperatura operacional mais 25 °C, e os marca como estimativas. Abaixo dos limites de projeto, a grade de isolamento manual mostra as válvulas onde o operador de campo pode isolar o nó e o deslocamento até cada uma delas (seção [Isolamento manual e a janela 3D](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![A aba Nós (<em>Nodes</em>) com a linha de gás do V-100, um nó que a equipe criou a partir do nó do V-100.](images/screens_hazop/hazop_en_03_gas_node.png)

*Figura 2: A aba Nós (<em>Nodes</em>) com a linha de gás do V-100, um nó que a equipe criou a partir do nó do V-100.*



#### Desvios, causas e salvaguardas

**Sugerir a partir do modelo** (*Suggest from the model*) na aba Planilha (*Worksheet*) preenche os desvios do nó a partir do modelo do estudo e acrescenta as causas que o modelo de simulação consegue encontrar por regras:

- uma válvula de controle que falha fechada, falha aberta, trava ou dá passagem, na saída de gás ou de líquido de um vaso ou na sua alimentação;

- uma válvula manual fechada por engano ou aberta demais;

- uma válvula do nó a montante que falha aberta e deixa o gás passar (blow-by) para o nó;

- uma bomba ou um compressor que para, o que também traz fluxo reverso;

- a perda de resfriamento ou de aquecimento em um resfriador ou em um aquecedor, e a incrustação ou um vazamento de tubo em um trocador;

- um sensor de malha que lê baixo ou alto, o que faz o controlador mover a sua válvula no sentido errado;

- uma mudança na alimentação, a falha do ar de instrumentos ou da energia elétrica, e um incêndio em poça sob cada vaso.

Cada causa vem com as salvaguardas que o fluxograma contém para o seu desvio: os alarmes H, HH, L e LL dos medidores, os controladores, os intertravamentos do OTS (*Operator Training Simulator*) e as válvulas de alívio. Uma salvaguarda que depende do objeto que falhou fica de fora. Os medidores que vigiam um nó são os seus próprios e todo medidor que mede um dos seus objetos ou um objeto conectado a eles, então um transmissor de pressão de um vaso continua protegendo o vaso quando a equipe o coloca no nó da linha de gás do vaso. Por exemplo, um intertravamento que fecha a mesma válvula que falhou aberta não conta, e um controlador não protege contra a falha da sua própria válvula ou do seu próprio sensor.

As causas do modelo entram como rascunhos, em itálico, com a origem “modelo” (*model*). A equipe as aceita uma a uma (**Aceitar** (*Accept*)) ou todas de uma vez (**Aceitar todos os rascunhos** (*Accept all drafts*)), remove as que não se aplicam, edita o texto delas e acrescenta as suas próprias causas, que as regras não conseguem ver: erro humano, manutenção, corrosão, eventos externos, os perigos das substâncias. Um desvio que não se aplica ao nó pode ser marcado como tal, e a planilha o oculta.

Os botões acima da planilha formam quatro grupos: **Modelo** (*Model*) para o que o DWSIM calcula (**Sugerir a partir do modelo**, **Quantificar com o modelo** (*Quantify with the model*) e **Execução dinâmica...** (*Dynamic run...*)), **Causas** (*Causes*) para o que a equipe faz com as linhas (**Adicionar causa** (*Add cause*), **Remover causa** (*Remove cause*) e **Não aplicável** (*Not applicable*)), **Rascunhos** (*Drafts*) para as causas que as regras escreveram, e **Assistente** (*Assistant*) para as propostas do assistente de IA.

#### Quantificação em estado estacionário

**Quantificar com o modelo** (*Quantify with the model*) dá a cada causa do nó os seus números a partir do modelo estacionário. Os resultados vão para a coluna Resultado do modelo (*Model result*) e para o relatório.

Saída bloqueada:  
o vaso pode atingir a maior pressão a montante dele (a pressão de equalização, ou settle-out), que o estudo compara com a sua pressão de projeto. Quando a pressão passa da pressão de projeto, a carga de alívio é a vazão da linha bloqueada, e o DWSIM dimensiona o orifício com a API 520 Parte I \[4\] para a pressão de alívio com 10 % de sobrepressão. Em uma saída de líquido, o estudo também apresenta o tempo que o nível leva para chegar ao topo do vaso.

Válvula totalmente aberta:  
a vazão vem do próprio Kv da válvula com as equações da IEC 60534-2-1 \[6\]. Na saída de líquido de um vaso, o gás passa (blow-by) para o vaso a jusante, e o estudo apresenta a vazão de gás, quantas vezes ela é a vazão normal de gás desse vaso e a carga de alívio quando a pressão a montante está acima da sua pressão de projeto.

Perda de resfriamento ou de aquecimento:  
o DWSIM resolve o fluxograma novamente com a carga térmica igual a zero, informa a temperatura de saída antes e depois e deixa o fluxograma de volta como estava.

Incêndio em poça:  
o calor recebido pela área molhada do vaso e a carga de alívio seguem a API 521 \[5\].

#### Execuções dinâmicas

Quando o fluxograma tem um cronograma de dinâmica com um integrador, **Executar no modelo dinâmico** (*Run in the dynamic model*) executa cada causa do nó no modelo dinâmico, por meio da sessão do OTS (*Operator Training Simulator*), enquanto o operador não age. **Execução dinâmica...** (*Dynamic run...*), no grupo Modelo acima da planilha, mostra as configurações das execuções. Nelas você escolhe o cronograma, o estado armazenado de onde as execuções partem, a duração de cada execução (30 min por padrão), quando a falha começa (1 min por padrão) e o tempo de que o operador precisa para responder a um alarme (10 min por padrão). Cada falha é executada uma vez, mesmo quando vários desvios a compartilham, e a planta volta ao seu estado após cada execução.

A execução registra os alarmes e os desarmes com os seus tempos. O tempo de segurança do processo de um desvio vai do seu primeiro alarme (H ou L) até o seu limite, que é o alarme HH ou LL ou um desarme cuja condição vigia a mesma variável. A planilha marca em vermelho as causas em que esse tempo é menor que o tempo de resposta do operador, e as causas cujo limite chega sem um alarme antes dele. Para a válvula de nível LV-100 travada da planta de separação em dois estágios, o nível atinge H em 17:05 e HH em 27:00 da execução: o operador tem 9.9 minutos, menos que os 10 minutos do tempo de resposta.



<a id="fig:hazop_dynamic"></a>
![A planilha do nó V-100 com o resultado de uma execução dinâmica.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Figura 3: A planilha do nó V-100 com o resultado de uma execução dinâmica.*



#### Isolamento manual e a janela 3D {#sec:hazop_3d}

A grade de isolamento manual da aba Nós (*Nodes*) lista as válvulas onde o operador de campo pode isolar o nó: as suas válvulas manuais, a estação de bypass de cada válvula de controle e as válvulas que existem apenas no campo 3D. Para cada uma, ela informa o deslocamento a partir da sala de controle. Depois que a janela 3D é aberta para o fluxograma, ela informa as portas das suas salas de controle, e o DWSIM estima o deslocamento como o caminho mais curto ao longo dos eixos da planta a partir da porta mais próxima, a 1.2 m/s. Quando alguém caminha da porta até uma válvula no modo de operador de campo da janela 3D e a gira, a janela cronometra o deslocamento, e esse tempo substitui a estimativa.

Quando o deslocamento é conhecido, cada causa do modelo recebe uma salvaguarda “Isolamento manual” que diz o que o operador de campo faz (abrir o bypass de uma válvula travada, fechar as válvulas de bloqueio de uma válvula que falhou aberta, fechar ou abrir uma válvula manual) e quanto tempo o deslocamento leva. A execução dinâmica compara o deslocamento mais um minuto de preparação com o tempo que o processo permite: o tempo de segurança do processo, ou o tempo da falha até o limite quando um alarme não vem antes dele.

Quando uma linha da planilha está selecionada, a janela 3D coloca marcadores sobre o local da consequência (o vaso cujo nível ou pressão atinge o seu limite), o ponto de alívio, o objeto que falha e a válvula do isolamento manual com o seu deslocamento.



<a id="fig:hazop_3d"></a>
![A janela 3D com o nó V-100 na sua cor e os marcadores da LV-100 travada: o limite de nível do V-100, e a causa com o deslocamento até o bypass da LV-100.](images/screens_hazop/hazop_3d_pins.jpg)

*Figura 4: A janela 3D com o nó V-100 na sua cor e os marcadores da LV-100 travada: o limite de nível do V-100, e a causa com o deslocamento até o bypass da LV-100.*



#### Classificações, recomendações e ações

Cada causa tem uma gravidade e uma probabilidade antes das recomendações e novamente depois delas, e a matriz do modelo do estudo fornece a categoria de risco de cada par. A planilha colore as células de risco por categoria. Cada linha da coluna Recomendações (*Recommendations*) vira uma ação com um número, um responsável, uma data de vencimento, um status (aberta, em andamento, fechada) e uma resposta. A aba **Ações** (*Actions*) as lista com filtros por nó, risco e status, e a aba **Matriz de risco** (*Risk matrix*) conta as causas em cada célula da matriz, antes e depois das recomendações.



<a id="fig:hazop_actions"></a>
![A lista de ações do estudo de exemplo.](images/screens_hazop/hazop_en_06_actions.png)

*Figura 5: A lista de ações do estudo de exemplo.*





<a id="fig:hazop_matrix"></a>
![A matriz de risco do estudo de exemplo, antes e depois das recomendações.](images/screens_hazop/hazop_en_07_matrix.png)

*Figura 6: A matriz de risco do estudo de exemplo, antes e depois das recomendações.*



#### Relatórios

**Exportar relatório** (*Export report*) grava em uma pasta o relatório em Word e em PDF, a pasta de trabalho do Excel com o estudo, uma planilha por nó e a lista de ações, a lista de ações separadamente e os P&IDs com os nós nas suas cores (um com todos os nós e um por nó). O relatório traz os detalhes do estudo, a equipe e as sessões, o modelo do estudo, uma imagem do fluxograma com os nós, uma planilha por nó com os números do modelo, os cenários das execuções dinâmicas agrupados por falha com as suas tendências, a matriz de risco e a lista de ações. Quando o assistente de IA trouxe itens para o estudo, o relatório termina com eles e com a resposta da equipe a cada um (seção [Dicas e revisões](#sec:hazop_hints)). **Formulário do documento...** (*Document form...*) escolhe o formulário do relatório, Petrobras N-381 ou ISO 7200, e preenche os seus campos (seção [Formulários dos documentos](247-desenhos-com-o-cadcraft.md#sec:document_forms)).

Os estudos de HAZOP também entram no relatório da simulação. Quando o fluxograma tem um estudo de HAZOP e a assinatura é Premium, a janela Relatório (*Report*) do menu Resultados (*Results*) oferece a seção **Estudo de HAZOP** (*HAZOP Study*), na qual você marca os estudos que o relatório inclui. A seção é gerada com as outras seções do relatório, em PDF, Word, Excel ou HTML.

#### O assistente de IA

O assistente de IA do DWSIM tem ferramentas para o estudo de HAZOP. Ele lê o estudo, os nós e os números do modelo, e redige o que as regras não conseguem ver. Uma causa que o assistente acrescenta entra como rascunho com a origem “assistente”. Para uma causa que a planilha já tem, o que o assistente propõe (consequências, salvaguardas, recomendações e classificações) aguarda nessa causa até que a equipe clique em **Aceitar proposta** (*Accept proposal*) ou **Rejeitar proposta** (*Reject proposal*).

#### Dicas e revisões {#sec:hazop_hints}

A janela do HAZOP tem um painel **Dicas** (*Hints*) ao lado das suas abas. Quando uma linha da planilha ou da lista de nós tem dicas em aberto, uma lâmpada aparece no seu cabeçalho: amarela para informação, laranja quando uma das dicas é um aviso. O painel mostra as dicas da linha selecionada (a causa, o seu desvio e o seu nó), ou do estudo inteiro nas abas sem seleção. O botão **Dicas** no topo conta as dicas em aberto e oculta ou mostra o painel, e a lista acima das dicas mostra todas elas, somente os avisos ou somente as do assistente. Quando a equipe seleciona uma dica, o painel mostra o seu texto, a sua evidência e a sua origem, e três botões respondem a ela: **Aceitar** (*Accept*) (ou **Aceitar a proposta** (*Accept the proposal*), que grava a proposta da dica na causa), **Deixar de lado** (*Set aside*) e **Mostrar a linha** (*Show the row*).

##### As verificações do DWSIM

O DWSIM verifica o estudo por conta própria toda vez que ele muda, sem o assistente de IA e sem custo. As verificações encontram:

- uma salvaguarda que precisa do objeto que falha, ou um alarme ou um desarme que lê o mesmo transmissor da malha de controle que falha;

- um alarme que deixa ao operador menos tempo que o tempo de resposta do operador do estudo antes do desarme, do alívio ou do limite de projeto;

- um pico de pressão acima da pressão de projeto sem um dispositivo de alívio;

- causas aceitas sem classificação, riscos altos sem recomendação e classificações depois das recomendações que são piores do que antes;

- desvios sem causas, e nós que têm apenas causas de equipamento;

- limites de projeto que ainda são estimativas;

- ações sem responsável ou sem data de vencimento, atrasadas ou redigidas de forma vaga.

Um achado não pode ser aceito. Ele desaparece quando a equipe altera o estudo, ou quando a equipe o deixa de lado porque não concorda com ele.

##### Revisões pelo assistente

Os botões **Revisar este nó** (*Review this node*), **O que está faltando?** (*What’s missing?*) e **Questionar esta classificação** (*Challenge this ranking*) enviam uma solicitação sobre o nó ou a causa selecionada ao assistente de IA, que abre no fluxograma com a solicitação como a pergunta do usuário. O assistente lê os achados do DWSIM e a planilha, e escreve os seus pontos como dicas no painel, cada uma com a sua evidência e, para uma causa, uma proposta opcional. As suas dicas entram no estudo somente quando a equipe as aceita.

A profundidade da revisão depende do modelo de IA. Um modelo no computador do usuário com menos de 30 bilhões de parâmetros revisa na profundidade básica: ele explica os achados do DWSIM no chat e escreve no máximo duas dicas, sem propostas. Um modelo local maior ou um modelo hospedado (Claude, GPT, Gemini) revisa na profundidade completa: ele também lê os alarmes e os resultados do modelo do nó, busca na sua base de conhecimento o checklist do equipamento, os critérios das camadas independentes de proteção e as causas de erro humano e de manutenção, e escreve dicas com propostas. A página de configurações do assistente tem a opção **Safety review depth** para fixar a profundidade.

Para a causa “LV-100 falha fechada” do exemplo, uma revisão completa feita pelo claude-opus-5-5 escreveu quatro dicas (figura [7](#fig:hazop_hints)). A primeira diz que o bypass manual da LV-100 não pode contar como uma camada independente de proteção, porque um alarme não chama o operador até ele na execução dinâmica. A segunda diz que as consequências deixam de fora os 37.1 bar g da execução. A terceira propõe as classificações 4D antes e 4B depois de um desarme por nível muito alto e de uma válvula de alívio. A quarta diz que o LIC-100 e os alarmes de nível leem o mesmo transmissor.



<a id="fig:hazop_hints"></a>
![As dicas da causa “LV-100 falha fechada”: os achados do DWSIM (amarelo e laranja) e a revisão do assistente de IA (azul).](images/screens_hazop/hazop_en_08_hints.png)

*Figura 7: As dicas da causa “LV-100 falha fechada”: os achados do DWSIM (amarelo e laranja) e a revisão do assistente de IA (azul).*



##### A análise preliminar de riscos

A janela da análise preliminar de riscos (APR, ou PrHA em inglês) tem o mesmo painel, com as lâmpadas nas linhas da sua planilha e nas edificações da sua localização. As suas verificações encontram uma edificação ocupada que a localização manda reforçar ou mudar de lugar enquanto as recomendações da planilha não a citam, cada ponto de encontro dentro da zona de perigo de um cenário, o maior incêndio quando ele precisa de mais água do que os pontos de água de incêndio fornecem, categorias depois das recomendações que são piores do que antes ou mais baixas sem uma nota, uma linha da maior gravidade sem uma recomendação que isole o inventário, as categorias da equipe a dois ou mais níveis de distância das do DWSIM, e recomendações do HAZOP para um nó que as suas linhas da APR não mencionam. Uma dica do assistente sobre uma linha pode trazer uma mudança nela, que o DWSIM grava na linha quando a equipe a aceita.

##### O registro no relatório

Quando o estudo tem itens do assistente, o relatório termina com uma seção **Itens assistidos pela IA** (*Items assisted by the AI*). Ela lista cada causa que o assistente redigiu, cada proposta e cada dica que ele escreveu, com o modelo, a data e a resposta da equipe (aceita, deixada de lado ou aguardando a equipe), e os achados das verificações do DWSIM que a equipe deixou de lado. A pasta de trabalho do HAZOP e a pasta de trabalho da APR têm a mesma lista em uma planilha, e nas planilhas de análise as causas que o assistente redigiu levam a marca (IA).

#### Exemplo: a planta de separação em dois estágios

Os tutoriais do DWSIM têm um estudo de exemplo da planta de separação em dois estágios do curso de treinamento de operadores, no arquivo `hazop_two_stage_separation.dwxmz`, que contém o mesmo estudo em inglês e em português. Uma alimentação de 10800 kg/h entra no separador V-100 a 30 bar pela válvula manual FV-100. O PIC-100 mantém a pressão do V-100 com a PV-100 na saída de gás, e o LIC-100 mantém o seu nível com a LV-100, que deixa o líquido sofrer flash no separador V-200 a 8 bar.

O DWSIM propôs dois nós, V-100 e V-200, e a equipe criou um terceiro a partir do nó do V-100 para a linha de gás (correntes 3 e 4, a PV-100 e a sua malha). O modelo encontrou 55 causas nos três nós, e a equipe acrescentou duas: um tampão de hidrato na linha de gás em um dia frio, e o dreno do V-100 deixado aberto após a manutenção. Uma porta da sala de controle foi colocada a 25 m e 20 m do canto da planta, e um deslocamento até o bypass da LV-100 foi cronometrado no campo em 96 s. A Tabela [1](#tab:hazop_example) apresenta alguns dos números do estudo.



<a id="tab:hazop_example"></a>



| **Causa** | **O que o modelo fornece** |
|:---|:---|
| PV-100 falha fechada | O V-100 pode atingir 44 bar g, acima da sua pressão de projeto de 31.9 bar g (estimada); uma carga de alívio de 1.13 t/h precisa de 0.07 in$^2$ (API 520, orifício D). O PIT-100 atinge H em 02:25 e HH em 03:40 da execução, e o desarme por pressão alta atua em 03:45: 1.3 min para o operador. |
| LV-100 falha aberta | 2.62 t/h de gás passam (blow-by) para o V-200, 3.9 vezes a sua vazão normal de gás; o V-200 precisaria de 0.596 in$^2$ (orifício H) a 8 bar g. O LIT-100 atinge L em 04:45 e LL em 06:55, e o desarme por nível baixo atua em 07:00. |
| LV-100 travada | O LIT-100 atinge H em 17:05 e HH em 27:00: 9.9 min, menos que os 10 min da resposta do operador. O operador de campo abre o bypass da LV-100 em cerca de 2.6 min (o deslocamento cronometrado mais 1 min). |
| LV-100 falha fechada | O nível do V-100 chega ao topo em cerca de 15 min (4.2 m$^3$ livres a 16.3 m$^3$/h). |
| Incêndio em poça sob o V-100 | 8.3 m$^2$ molhados recebem 245 kW; uma carga de alívio de 2.8 t/h precisa de 0.158 in$^2$ (API 521 e API 520, orifício E). |

Tabela 1: Números do estudo de exemplo a partir do modelo estacionário e do modelo dinâmico.



A equipe classificou oito causas. Antes das recomendações, seis delas tinham risco Alto e duas risco Médio; com as recomendações implantadas, todas as oito têm risco Médio. O relatório do estudo de exemplo (60 páginas) é publicado com os tutoriais, junto com a pasta de trabalho do Excel.

#### Limitações

- As regras encontram apenas as causas que o fluxograma consegue mostrar (equipamentos, válvulas, instrumentos e utilidades). Erro humano, manutenção, corrosão, eventos externos e os perigos das substâncias ficam a cargo da equipe e do assistente de IA.

- Os números estacionários de uma saída bloqueada são estimativas de estudo de alívio: a maior pressão a montante do vaso e a vazão da linha bloqueada. As execuções dinâmicas fornecem os tempos, e elas precisam de um cronograma de dinâmica com um integrador.

- Os limites de projeto são estimativas até que a equipe escreva os valores das folhas de dados.

- As dicas do assistente de IA são tão boas quanto o modelo que as escreve. Um modelo local pequeno explica os achados do DWSIM, e a equipe pondera uma dica como qualquer outra contribuição ao estudo.

- A estimativa do deslocamento segue os eixos da planta e não conhece os obstáculos entre a porta e a válvula; um deslocamento cronometrado no campo é o número melhor.

#### Referências

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Genebra, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3.ª ed., Wiley/AIChE, Nova York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3.ª ed., Elsevier, Amsterdã, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10.ª ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7.ª ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Genebra, 2011.

