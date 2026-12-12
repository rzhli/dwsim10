# Importação de documentos com o Assistente de IA

Três ferramentas do menu CAD (*CAD Tools*) fazem o caminho inverso: elas leem os documentos de uma planta para dentro da simulação. Importar Fluxograma de um Desenho (PFD, P&ID) (*Import Flowsheet from Drawing (PFD, P&ID)*) constrói um fluxograma a partir de um diagrama de fluxo de processo ou de um P&ID, Importar Segmento de Tubulação de um Isométrico (*Import Pipe Segment from Piping Isometric*) cria o perfil hidráulico de um Segmento de Tubulação (*Pipe Segment*) a partir de um isométrico, e Configurar Equipamento a partir de uma Folha de Dados (*Set Equipment up from Data Sheet*) configura uma bomba, um compressor, um expansor, um trocador casco e tubo, um vaso ou uma válvula de controle a partir da sua folha de dados. Cada uma delas roda como um assistente com o mesmo layout do Assistente de Simulação (*Simulation Wizard*), com as etapas listadas à esquerda, igual na interface clássica e na interface multiplataforma, e permite avançar e voltar entre as etapas enquanto a leitura é corrigida.

O Assistente de IA (*AI Assistant*) lê o documento: uma imagem, um PDF, ou um desenho DXF ou DWG, que o CADCraft plota primeiro e cujos textos o DWSIM lê do arquivo para conferir as tags que o modelo informa. A página é enviada ao modelo inteira e em blocos com todo o detalhe; para uma folha de dados em PDF, o texto da página vai junto, para que os números sejam lidos como estão escritos. O modelo só lê. O DWSIM confere a leitura, mostra-a para correção e constrói a partir dela, e a leitura pode ser salva em um arquivo e aberta de novo mais tarde, sem ler o documento uma segunda vez.

A leitura precisa de um modelo que leia imagens (um modelo de visão, como Claude, GPT-4o ou Gemini), escolhido nas configurações do Assistente de IA. A primeira página de cada assistente avisa isso, mostra o modelo com que o Assistente de IA lê e tem um botão que abre essas configurações: a janela de configurações na interface clássica e a página de configurações no navegador web na interface multiplataforma. O Assistente de IA guarda o modelo e as chaves de API escolhidos lá de uma execução para a outra (no Windows, as chaves são criptografadas para o usuário), então a escolha vale mesmo quando o painel de chat não é aberto. Quando ele está configurado para um modelo que roda no computador (Ollama, LM Studio ou llama.cpp), esse modelo raramente lê bem um documento: o primeiro clique no botão de leitura para com uma nota, e o botão se torna Ler com o modelo local (*Read with the local model*), para ler com ele mesmo assim.

Enquanto o Assistente de IA lê, uma barra em movimento ao lado dos botões, a etapa em andamento e o tempo decorrido mostram que ele está trabalhando; uma leitura leva de um a três minutos, e Cancelar (*Cancel*) a interrompe a qualquer momento. Quando a leitura termina, o status diz qual modelo leu o documento e quanto tempo levou. Se a leitura falhar, o status dá o motivo e o log do fluxograma tem os detalhes.

#### Fluxograma a partir de um PFD ou P&ID

O assistente tem cinco páginas:

- **Desenho** (*Drawing*): o arquivo e o seu tipo (detectar, PFD ou P&ID), a leitura, e o desenho como o modelo o viu.

- **Equipamento** (*Equipment*): os itens lidos, com as suas tags, a categoria desenhada e o objeto do DWSIM em que cada um se transforma, que pode ser alterado; um ponto marca cada item no desenho. Desmarque um item para deixá-lo de fora.

- **Linhas** (*Lines*): cada linha, com a sua origem e o seu destino (um item ou o limite de bateria) e os valores da tabela de correntes, desenhada como setas sobre o desenho.

- **Processo** (*Process*): o tipo de processo que o modelo deduz do texto do desenho (serviços dos equipamentos, nomes das correntes, utilidades, notas), que escolhe o pacote de propriedades a partir de uma tabela de processos e pacotes (o processamento de gás natural usa Peng-Robinson, por exemplo), os componentes e as unidades do desenho. Cada escolha pode ser alterada aqui ou no Assistente de Simulação (*Simulation Wizard*), que a página abre.

- **Verificar e construir** (*Check and build*): as verificações da leitura e a construção. As verificações apontam linhas que não terminam em lugar algum, itens com mais linhas do que o seu objeto tem bocais, itens em que não entra nem sai nenhuma corrente, uma tabela de correntes que não fecha o balanço em torno de um item e, para um desenho de CAD, tags que não estão escritas nele.

A construção posiciona cada item onde o desenho o tem, cria uma corrente para cada linha no bocal que o desenho mostra (o topo ou o fundo de um vaso ou de uma coluna, o lado de um trocador, a saída de vapor ou de líquido conforme a fração de vapor ou a temperatura da tabela), e acrescenta as correntes de energia de que os itens precisam e um reciclo em cada laço. Com Configurar os itens a partir da tabela de correntes (*Set the items up from the stream table*) marcado, as alimentações recebem da tabela a temperatura, a pressão, a vazão e a composição, e os itens recebem as temperaturas e pressões de saída, as razões de divisão e os componentes-chave de uma coluna shortcut. Uma coluna com uma alimentação e dois produtos se torna uma coluna shortcut; com mais alimentações, retiradas laterais ou mais produtos, ela se torna uma coluna de destilação, ou uma coluna de absorção quando entram linhas de fora no seu topo ou no seu fundo (refluxo, boil-up, solvente ou gás), com cada alimentação no estágio para o qual o seu bocal aponta e com tantos estágios quantos são os pratos escritos no desenho. O fluxograma é então resolvido e comparado com a tabela de correntes, e o nome da simulação, os comentários e os metadados do fluxograma (o tipo de processo, a sua descrição e os componentes-chave, os reagentes e os produtos) são preenchidos a partir do desenho.

Um P&ID é desenhado da forma como a planta é construída, e o assistente o ajusta antes das verificações: as válvulas de alívio e as conexões de tocha, dreno e respiro ficam de fora (elas não carregam vazão em operação normal), o gás combustível, o gás piloto, o ar de combustão e o ar de instrumentos de um forno ficam de fora para que ele mantenha a sua serpentina de processo, um item que só queima o que recebe (uma turbina a gás) encerra as suas linhas, e as junções onde as linhas se encontram se tornam misturadores e divisores. Cada um desses ajustes aparece entre as verificações, e qualquer coisa deixada de fora pode ser marcada para ser construída.

Um modelo DEXPI pode ser escolhido no lugar de um desenho: um arquivo .xml, ou vários selecionados juntos, é lido pelo programa dwsim-dexpi, sem o Assistente de IA, e passa pelas mesmas páginas. A seção Modelos DEXPI descreve o que um modelo fornece.

A última página tem, além da construção, as opções que se aplicam à leitura em questão. Atualizar os itens com as mesmas tags, sem acrescentar nada (*Update the items with the same tags, add nothing*) aparece quando o fluxograma já tem itens com as tags da leitura: essa opção atualiza esses itens e as suas correntes e deixa o resto como está, para uma nova revisão de um desenho já importado. Segmentos de tubulação para as linhas dimensionadas (*Pipe segments for the sized lines*) aparece quando as linhas informam o seu diâmetro no número da linha (DN80-..., 6"-P-1234): essa opção cria um Segmento de Tubulação (*Pipe Segment*) para cada uma, um trecho reto de 10 m com os diâmetros do seu tamanho. Uma válvula de alívio marcada na página Equipamento é construída como um objeto Relief Valve; uma válvula comum ainda pode ser escolhida lá.




![A página Linhas (<em>Lines</em>) da importação do fluxograma, com a leitura do problema de Cavett desenhada sobre o desenho.](images/screens_cad/import_lines.png)

*A página Linhas (<em>Lines</em>) da importação do fluxograma, com a leitura do problema de Cavett desenhada sobre o desenho.*



#### Ajuste à tabela de correntes (Patreon Edition)

Um desenho raramente informa as eficiências das suas máquinas ou a razão de refluxo das suas colunas. Na Patreon Edition, a última página da importação do fluxograma lista o que ela pode ajustar à tabela de correntes depois que o fluxograma é construído e resolvido: a eficiência adiabática de cada compressor e expansor cuja temperatura de saída está na tabela, a eficiência de cada bomba (oferecida desmarcada, já que uma bomba mal aquece o que bombeia) e a razão de refluxo de cada coluna rigorosa que trabalha com uma. Ajustar à tabela (*Fit to the table*) roda a reconciliação de dados nas temperaturas, pressões e vazões da tabela, e nas composições do que sai de uma coluna ajustada, com o fluxograma resolvido pelo solver simultâneo em cada ponto. Os valores ajustados ficam nos itens, o fluxograma é resolvido mais uma vez, e a página informa cada valor, o valor que ele substituiu e o seu desvio padrão.




![O ajuste do tutorial do ciclo de refrigeração: a eficiência do compressor volta a 80 %, o valor do fluxograma original, e todas as quatro correntes coincidem com a tabela.](images/screens_cad/import_fit.png)

*O ajuste do tutorial do ciclo de refrigeração: a eficiência do compressor volta a 80 %, o valor do fluxograma original, e todas as quatro correntes coincidem com a tabela.*



#### Segmento de Tubulação a partir de um isométrico de tubulação

O modelo segue a linha do início ao fim e informa cada trecho reto com a sua direção (norte, sul, leste, oeste, para cima ou para baixo), o seu comprimento e quanto ele sobe, as conexões e as válvulas ao longo dele, e o número da linha, o diâmetro, o diâmetro externo e a parede, o schedule, o material, as elevações de início e de fim e a lista de materiais. A página Traçado (*Route*) mostra os trechos para correção ao lado de um esboço isométrico que redesenha a rota à medida que eles mudam. A página Segmento de tubulação (*Pipe segment*) confere a rota com a lista de materiais (o comprimento de tubo e o número de cotovelos) e com as elevações de início e de fim, lista as seções que o perfil recebe e as coloca no Segmento de Tubulação (*Pipe Segment*) escolhido ou em um novo, nomeado conforme a linha:

- **Seções retas:** uma para cada trecho, com o seu comprimento, o seu desnível e o seu azimute (o rumo da sua direção na folha), em tantos incrementos quantos forem os metros (pelo menos cinco).

- **Conexões:** cotovelos, curvas, tês, reduções e válvulas gaveta, globo, esfera, borboleta, de retenção e angulares, com a mesma conexão repetida em sequência como uma única seção dessa quantidade. Flanges, soldas, suportes e instrumentos ficam de fora.

- **Diâmetros:** a partir do diâmetro externo e da parede quando o isométrico os escreve, ou, caso contrário, a partir do diâmetro nominal e do schedule na tabela de tubos do Segmento de Tubulação.

- **Material:** aço carbono, aço inoxidável, PVC, cobre ou ferro fundido, a partir do material ou da classe de tubulação, o que define a rugosidade.

Quando uma linha ocupa várias folhas, o usuário escolhe todas elas na primeira página, ou um PDF com uma página por folha, e o assistente lê cada folha e as junta em uma única linha. As folhas entram na ordem dos números de folha que os seus carimbos escrevem, ou na ordem dada quando as folhas não os escrevem, e as verificações avisam quando as folhas trazem números de linha ou diâmetros diferentes, quando uma folha não começa onde a anterior termina e quando falta uma folha da linha. O Perfil Hidráulico (*Hydraulic Profile*) do editor do Segmento de Tubulação abre o mesmo assistente com Importar de Isométrico (*Import from Isometric*), nas duas interfaces, e o perfil que ele escreve aparece no editor assim que o assistente fecha. Quando a folha escreve as coordenadas do início da linha, o perfil começa ali, para que Desenhar em 2.5D (*Draw in 2.5D*) no editor de perfil e o modelo 3D desenhem a linha onde a folha a coloca.




![A rota de uma linha do tutorial de laços de reciclo, lida a partir do seu isométrico.](images/screens_cad/import_isometric.png)

*A rota de uma linha do tutorial de laços de reciclo, lida a partir do seu isométrico.*



#### Equipamento a partir de uma folha de dados

O modelo informa cada valor da folha com o seu rótulo, a sua unidade e a chave padrão que ele representa, o caso de operação a que ele pertence quando a folha tem várias colunas, o lado de um trocador e a corrente de um valor dado corrente por corrente. A página Valores (*Values*) mostra esses valores para correção. A página Equipamento (*Equipment*) escolhe o item que recebe a folha (o item com a tag da folha é escolhido primeiro) e o caso de operação, e lista as alterações, cada uma com o valor que ela substitui, para marcar uma a uma:

- **Bomba:** a eficiência e o aumento de pressão (ou a altura manométrica com a massa específica); com curvas de desempenho na folha, as curvas de altura manométrica, eficiência, potência e NPSH com a rotação e o diâmetro do impelidor, e a bomba operando sobre as suas curvas.

- **Compressor e expansor:** as eficiências adiabática e politrópica, a pressão de saída (ou a razão de pressões) e a rotação.

- **Trocador casco e tubo:** o rating casco e tubo com o tipo TEMA, o diâmetro do casco, os tubos, os seus passes, o passo e o arranjo, as chicanas, a incrustação e o lado em que corre o fluido quente; sem a geometria, ou como alternativa desmarcada, a área e o coeficiente global.

- **Vaso:** o diâmetro interno, o comprimento entre tangentes, os tampos e a orientação, com o volume e a altura de líquido calculados a partir deles no modo dinâmico.

- **Válvula de controle:** o Kv ou o Cv nominal, a característica e a abertura: como a folha a escreve, ou, caso contrário, aquela com a qual a própria válvula, resolvida com a sua entrada, leva a sua saída à pressão da folha. Quando um líquido sofre flash através da válvula, o escoamento fica bloqueado (choked) no coeficiente de vazão dela, então essa válvula mantém a sua especificação de pressão e as alterações do coeficiente são oferecidas desmarcadas.

As verificações comparam a folha com ela mesma (o aumento de pressão com a altura manométrica e a massa específica, a potência no eixo com a potência hidráulica e a eficiência, a área com os tubos, a carga térmica com U, a área e a LMTD, o Kv nominal com o necessário) e com o ponto de operação da simulação. Depois que as alterações são feitas, o fluxograma é resolvido e a saída é comparada com a folha. Com a escolha Criar o novo equipamento (*Make the new equipment*), um novo item é criado com as correntes de entrada e de saída nomeadas como na folha e as entradas ajustadas para a temperatura, a pressão e a vazão do caso de operação; a composição delas é definida à mão, a menos que o fluido tenha o nome de um dos componentes.




![A folha de dados de um compressor do exemplo de processamento de gás natural aplicada ao seu compressor: a saída coincide com a folha.](images/screens_cad/import_datasheet.png)

*A folha de dados de um compressor do exemplo de processamento de gás natural aplicada ao seu compressor: a saída coincide com a folha.*



#### Limitações

- Um desenho sem dados de correntes constrói só a topologia, e as composições e as especificações são definidas à mão.

- Os reatores são construídos sem reações; acrescente as reações e as especificações de cada reator depois da construção.

- Um trocador colocado em rating casco e tubo pode não convergir quando a sua solução anterior tinha a saída quente na temperatura da entrada fria, ou quando o seu lado quente condensa.

