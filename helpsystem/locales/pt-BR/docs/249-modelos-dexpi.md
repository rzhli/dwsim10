# Modelos DEXPI

DEXPI é o formato aberto de troca da indústria de processos para P&IDs e diagramas de fluxo de processo: um arquivo que carrega os equipamentos, a tubulação, a instrumentação e os dados de processo como objetos, com o desenho ao lado deles, para que uma ferramenta de engenharia leia o que outra escreveu. Um arquivo DEXPI contém um de dois modelos. Um modelo de processo descreve o processo da forma como um simulador o faz: etapas de processo, correntes com as suas condições e composições, fluxos de energia e controle. Um modelo de planta é o conteúdo de um P&ID: equipamentos com bocais, tubulação com as suas válvulas e conexões, instrumentos e malhas de controle.

O DWSIM trabalha com os dois, nos dois sentidos, a partir do menu CAD (*CAD Tools*):

- **Exportar Modelo de Processo DEXPI** (*Export DEXPI Process Model*): escreve o fluxograma como um modelo de processo.

- **Exportar Modelo de P&ID DEXPI** (*Export DEXPI P&ID Model*): escreve o P&ID do fluxograma como um modelo de planta.

- **Importar Fluxograma de um Desenho (PFD, P&ID)** (*Import Flowsheet from Drawing (PFD, P&ID)*): constrói um fluxograma a partir de um arquivo DEXPI ou de vários, e atualiza um fluxograma existente com uma nova revisão do seu modelo.

As duas exportações fazem parte do DWSIM e não precisam do SolidCraft, do CADCraft ou do Assistente de IA (*AI Assistant*). A importação lê os arquivos com o dwsim-dexpi, um pequeno programa instalado uma única vez, descrito a seguir.

#### O programa dwsim-dexpi

Os arquivos DEXPI são lidos pelo dwsim-dexpi, um programa gratuito distribuído separadamente. Ele é construído sobre a biblioteca pyDEXPI e é licenciado, como essa biblioteca, sob a GNU Affero General Public License; o DWSIM só o executa e lê o arquivo que ele escreve. Ele lê arquivos DEXPI 2.0 e 2.0.1 e os arquivos Proteus XML do DEXPI 1.3, e não precisa do Python nem de qualquer outro programa instalado. Para instalá-lo:

1.  Baixe o pacote para o seu sistema (Windows, Linux ou macOS) em https://github.com/DanWBR/dwsim-dexpi/releases/latest.

2.  Descompacte-o na pasta `extenders/dexpi` dentro da pasta onde o DWSIM está instalado. O programa também pode ficar em qualquer pasta indicada pela variável de ambiente `DWSIM_DEXPI_HOME`, ou em uma pasta do `PATH`.

3.  Leia o arquivo DEXPI de novo.

Quando o programa não está instalado, a importação avisa isso, com a página de download e a pasta onde descompactá-lo, e oferece abrir a página. Cada leitura leva alguns segundos, a maior parte deles para o programa iniciar.

#### Exportação do fluxograma como modelo de processo DEXPI

CAD \> Exportar Modelo de Processo DEXPI (*CAD Tools \> Export DEXPI Process Model*) pede um nome de arquivo e escreve o fluxograma como um modelo de processo DEXPI 2.0.1 (um arquivo .xml). O log do fluxograma diz quantas etapas de processo, correntes, fluxos de energia e malhas de controle foram escritos, e o que ficou de fora. Resolva o fluxograma primeiro: os valores escritos são os que ele tem naquele momento. O arquivo contém:

- **Etapas de processo:** cada operação unitária como a etapa de processo DEXPI do seu tipo (uma bomba como bombeamento, um compressor como compressão, um aquecedor, um resfriador e um trocador de calor como as suas etapas de transferência de calor, uma coluna como destilação ou absorção, um reator como reação química, um vaso separador como separação por flash, uma válvula como regulagem de vazão, misturadores e divisores, tanques, filtros e tubos), nomeada pela sua tag.

- **Portas:** uma para cada corrente de matéria conectada, com o seu papel quando o modelo tem um: as saídas de vapor e de líquido de um vaso, os produtos de topo e de fundo de uma coluna, as alimentações.

- **Alimentações e produtos:** as correntes que entram e saem do fluxograma começam em uma fonte e terminam em um sumidouro.

- **Correntes:** temperatura, pressão e vazão mássica, cada uma marcada como especificada (uma alimentação) ou calculada, e a composição como frações molares e como a vazão mássica de cada componente. Esses valores são dados para a corrente como um todo e para cada fase presente (vapor, líquido, um segundo líquido e sólido), com a vazão, a massa específica, a viscosidade, a vazão volumétrica e a entalpia específica da fase.

- **Componentes:** listados uma vez, cada um com o seu número CAS e, para os componentes dos bancos de dados do DWSIM que os têm, o nome IUPAC e o identificador ChEBI, os dois identificadores pelos quais a norma nomeia um componente puro. Um componente adicionado pelo usuário, sem número CAS, é escrito só pelo nome.

- **Dados dos equipamentos:** o que o fluxograma resolvido tem para cada item: o aumento de pressão e a altura manométrica de uma bomba, a potência e a eficiência de um compressor ou de um expansor, a carga térmica de um aquecedor ou de um resfriador, a carga térmica e a área de um trocador de calor, a queda de pressão de uma válvula, de um tubo ou de um orifício, o volume de um CSTR ou de um PFR.

- **Colunas rigorosas:** os pratos entre o condensador e o refervedor, cada alimentação e retirada lateral no prato em que está, a razão de refluxo e as cargas térmicas do condensador e do refervedor. Uma alimentação no estágio do condensador ou do refervedor é escrita como um refluxo ou como um boil-up.

- **Correntes de energia:** cada uma como um fluxo de energia com o seu valor, térmico para as cargas térmicas e mecânico para a potência no eixo de bombas, compressores e expansores.

- **Controle:** cada controlador PID como um sistema de instrumentação: uma atividade que mede a pressão, a temperatura, a vazão ou o nível de uma corrente ou de um item, uma atividade que controla essa variável, com o set point, e a válvula em que ele atua. Um medidor é escrito como uma atividade de medição.

- **Diagrama:** um bloco com a tag para cada item, na posição que ele tem no fluxograma, e as correntes desenhadas entre as suas portas, para que o layout acompanhe o modelo.

Ajustes, especificações, controladores Python e MPC e outros blocos sem correntes de matéria ficam de fora, e o log os lista.

#### Exportação do P&ID como modelo de planta DEXPI

CAD \> Exportar Modelo de P&ID DEXPI (*CAD Tools \> Export DEXPI P&ID Model*) escreve o P&ID do fluxograma como um modelo de planta DEXPI 2.0.1, a forma em que as ferramentas de P&ID trocam os seus desenhos. Ele diz o mesmo que o desenho de P&ID do menu CAD diz, com as mesmas tags, números de linha, marcas de bocais e números de malha. O arquivo contém:

- **Equipamentos:** cada operação unitária como a classe de equipamento do seu tipo, com a sua tag e um bocal para cada corrente conectada.

- **Peças nas linhas:** as válvulas, os misturadores e os divisores como tês, as válvulas de alívio e as placas de orifício.

- **Linhas:** cada corrente de matéria como uma linha com o seu número, o código do fluido e o diâmetro nominal, do bocal ou da peça de onde ela sai até aquele em que ela entra. As alimentações e os produtos terminam em conectores de continuação de folha.

- **Instrumentos:** cada controlador e medidor como um instrumento com as suas letras e o número da malha, o ponto que ele mede (um bocal de equipamento ou uma linha) e, para um controlador que move uma válvula, o atuador e a válvula.

- **Dados de projeto:** a altura manométrica, a potência e a vazão de uma bomba, a potência de um compressor ou de uma turbina, a carga térmica e a área de um aquecedor ou de um trocador e o volume de um tanque ou de um vaso, a partir do fluxograma resolvido.

- **Diagrama:** todos os itens na posição que têm no fluxograma, desenhados como um contorno simples com a sua tag, as linhas com os seus números e os balões dos instrumentos com as suas linhas de sinal.

Uma corrente nomeada conforme um número de linha, como a importação de um P&ID a nomeia (DN80-MNb-47121-75HB13), mantém esse número, com o seu diâmetro, o código do fluido e a classe de tubulação, neste modelo, no desenho de P&ID e na lista de linhas. Por isso, um fluxograma construído a partir de um P&ID sai de novo com os números de linha com que entrou. As correntes de energia, os ajustes e os outros blocos lógicos ficam de fora, e as notas no log do fluxograma avisam isso. Os símbolos do diagrama são contornos simples, mais simples que os do desenho de P&ID.

#### Importação de um modelo DEXPI

Um arquivo DEXPI é aberto com CAD \> Importar Fluxograma de um Desenho (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*), o assistente da seção anterior: escolha o arquivo .xml na página Desenho (*Drawing*) e clique em Ler o desenho (*Read the drawing*). O arquivo é lido como está, então o Assistente de IA (*AI Assistant*) não é necessário e o mesmo arquivo sempre dá a mesma leitura. A página então mostra o diagrama do modelo, quando o arquivo tem um, com um ponto em cada item, e as outras quatro páginas funcionam como para um desenho: os equipamentos e as linhas podem ser corrigidos, os componentes e o pacote de propriedades são escolhidos na página Processo (*Process*), e a última página verifica, constrói, resolve e compara.

##### A partir de um modelo de processo

- **Equipamentos:** cada etapa de processo como o objeto do DWSIM do seu tipo, com a tag da etapa. As fontes e os sumidouros se tornam as extremidades abertas das alimentações e dos produtos. As válvulas de bloqueio e de retenção e as etapas simples de transporte são substituídas por uma ligação direta, e as etapas de mistura e de divisão se tornam misturadores e divisores.

- **Correntes:** temperatura, pressão e vazão mássica, e a composição, dada como a vazão mássica de cada componente, como frações mássicas ou como frações molares. As frações molares são convertidas em vazões mássicas com as massas molares dos componentes depois que eles são escolhidos na página Processo. Quando o modelo dá as fases de uma corrente, a fração de vapor vai junto e distingue as saídas de vapor das saídas de líquido.

- **Saídas:** o papel de cada porta (produto de topo ou de fundo, vapor, líquido) coloca a corrente na saída correspondente de um vaso ou de uma coluna.

- **Colunas:** uma coluna cujos pratos o modelo informa se torna uma coluna rigorosa com esse número de estágios entre o condensador e o refervedor e com a razão de refluxo do modelo. Uma alimentação ou uma retirada lateral cuja porta pertence a um prato vai para esse prato; se o modelo a deixar na própria coluna, ela vai para o estágio do meio, para ser movida no editor da coluna.

- **Dados dos equipamentos:** a carga térmica, a temperatura, a pressão, a eficiência, a razão de pressões, a área, o coeficiente global e o volume que uma etapa informa sobre si mesma. Esses dados são usados onde as correntes deixam o item em aberto: um aquecedor ou um resfriador sem temperatura de saída recebe a sua carga térmica, um trocador de calor sem temperaturas de saída recebe a sua carga térmica ou a sua área e o seu coeficiente global, e um compressor sem pressão de saída recebe a sua razão de pressões. A página Verificar e construir (*Check and build*) lista cada valor tirado do modelo.

- **Malhas de controle:** cada sistema de instrumentação que mede uma variável e a controla se torna um controlador PID que lê a corrente ou o item medido e move a válvula sobre a qual a atividade de controle atua.

- **Componentes:** pelos seus nomes. Se o banco de dados não tiver o nome de um componente, ele é procurado pelos outros nomes que o modelo dá para ele: o seu identificador, o seu nome IUPAC, o seu identificador ChEBI ou um número CAS na sua descrição. Assim, um modelo que nomeia a água só como oxidane ou como CHEBI:15377 ainda encontra Water. A página Verificar e construir diz quais componentes foram encontrados dessa forma.

##### A partir de um modelo de planta (um P&ID)

- **Equipamentos:** os equipamentos com tag, pela sua classe: bombas, compressores, trocadores de calor, vasos, tanques, colunas, filtros e os demais.

- **Válvulas:** as válvulas que um atuador move se tornam válvulas de controle, com a tag da sua malha, e as válvulas de segurança se tornam válvulas de alívio, cada uma com a sua pressão de ajuste. As válvulas de bloqueio, as válvulas de retenção, as reduções e os flanges são substituídos por uma ligação direta.

- **Tubulação:** as linhas entre os itens, cada uma com o seu número de linha (diâmetro, código do fluido, número e classe de tubulação). Os ramais sem saída, como drenos e conexões de instrumentos, ficam de fora, e um tê com mais de duas linhas se torna um misturador ou um divisor. Os conectores de continuação de folha são as extremidades abertas das alimentações e dos produtos.

- **Bocais:** a altura de cada bocal no seu equipamento, que distingue o topo do fundo de um vaso, de um tanque ou de uma coluna.

- **Dados de projeto:** a carga térmica e a área de projeto de um trocador de calor, a altura manométrica de projeto de uma bomba e a capacidade de um tanque, usadas como a especificação do item. Uma bomba recebe o aumento de pressão correspondente à sua altura manométrica em água (1000 kg/m3), que deve ser corrigido para o fluido. A pressão e a temperatura de projeto de cada item são guardadas para a verificação descrita abaixo.

- **Malhas de controle:** cada malha que controla pressão, temperatura, vazão ou nível se torna um controlador PID que lê a linha, o bocal ou o item que o seu transmissor mede e move a sua válvula.

Um P&ID não traz temperaturas, pressões, vazões ou composições, então o fluxograma que ele gera consiste nos equipamentos e nas suas conexões: informe as alimentações e as especificações antes de resolver, ou leia-o junto com um modelo de processo, como descrito a seguir. O assistente o trata como trata um desenho de P&ID e deixa de fora as válvulas de alívio e as conexões de tocha, dreno e respiro.

##### Vários arquivos como uma única planta

Vários arquivos DEXPI podem ser lidos como uma única planta: selecione-os juntos no diálogo de arquivos, e eles aparecem na caixa separados por ponto e vírgula. Duas combinações são reconhecidas:

- **As folhas de um P&ID:** são unidas onde uma linha sai de uma folha em um conector de continuação e entra em outra. Os conectores são pareados pela referência que um faz ao número do outro, por um número que eles compartilham ou pelo número de linha das linhas em que eles terminam, e só quando um único par se encaixa. A imagem mostra as folhas lado a lado.

- **Um P&ID e um modelo de processo da mesma planta:** o modelo de processo passa as suas condições de correntes, vazões e composições e os seus dados de equipamentos para as linhas e os itens do P&ID com as mesmas tags, para que o fluxograma tenha o detalhe do P&ID (válvulas de controle, malhas de controle, números de linha) e os dados do modelo de processo. Uma corrente vai para a linha que une os mesmos dois itens, passando pelas peças que só o P&ID tem. As junções, que não têm tags em um P&ID, são associadas pelos itens que elas unem. As notas da última página dizem quantos itens e correntes foram associados.

##### O que a última página acrescenta para um modelo

- **Malhas de controle:** os controladores PID são construídos inativos. Depois que o fluxograma é resolvido, uma malha de pressão, temperatura ou vazão toma o valor resolvido do que ela mede como o seu set point, e cada controlador toma a abertura da sua válvula como a saída da qual ele parte. Defina a sintonia, e o set point de uma malha de nível, antes de uma execução dinâmica.

- **Limites de projeto:** quando um P&ID dá a pressão e a temperatura de projeto dos seus equipamentos, o fluxograma resolvido é verificado contra elas: os resultados listam cada corrente em um item que está acima da sua pressão ou temperatura de projeto, ou abaixo das mínimas. Um trocador é verificado contra os limites mais amplos dos seus dois lados.

- **Válvulas de alívio:** uma válvula de alívio vem com a sua pressão de ajuste, mostrada na nota que a deixa de fora. Se ela for marcada na página Equipamento (*Equipment*), ela é construída como um objeto Relief Valve com essa pressão de ajuste, totalmente aberta a 10 % acima dela.

- **Segmentos de tubulação:** quando as linhas informam o seu diâmetro no número da linha, Segmentos de tubulação para as linhas dimensionadas (*Pipe segments for the sized lines*) cria um Segmento de Tubulação (*Pipe Segment*) para cada uma, nomeado conforme a linha, um trecho reto de 10 m com os diâmetros do seu tamanho, que deve receber o seu traçado real à mão ou com Importar Segmento de Tubulação de um Isométrico (*Import Pipe Segment from Piping Isometric*).

#### Atualização de um fluxograma a partir de uma nova revisão

Um fluxograma construído a partir de um desenho ou de um modelo DEXPI pode ser atualizado quando chega uma nova revisão. Abra o fluxograma, importe a nova revisão com CAD \> Importar Fluxograma de um Desenho (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) e, na página Verificar e construir (*Check and build*), marque Atualizar os itens com as mesmas tags, sem acrescentar nada (*Update the items with the same tags, add nothing*). A opção aparece quando o fluxograma já tem itens com as tags da leitura, e então o botão passa a mostrar Atualizar o fluxograma (*Update the flowsheet*).

A atualização encontra cada item pela sua tag, e cada corrente pela sua tag ou pelos dois itens que ela liga. As alimentações recebem a temperatura, a pressão, a vazão e a composição da nova revisão, os itens recebem as suas especificações (temperaturas e pressões de saída, razões de divisão e os dados do equipamento) e, quando Resolver e comparar com a tabela (*Solve and compare with the table*) está marcado, o fluxograma é resolvido e comparado com os dados das correntes. Os resultados listam quantos itens e linhas foram encontrados, os itens e as linhas da revisão que não estão no fluxograma, e os itens do fluxograma que não estão na revisão. Esses itens ficam como estão: uma atualização não acrescenta, não remove e não reconecta nada, de modo que uma mudança no equipamento ou na tubulação é feita à mão ou com uma nova importação.

#### Verificações com os exemplos

As exportações e a importação foram verificadas umas contra as outras com os exemplos que acompanham o DWSIM e com o P&ID de referência da especificação DEXPI:

- **Problema de Cavett, modelo de processo:** quando é exportado e importado de volta, ele resulta nos mesmos vasos, válvulas, compressores e misturadores com as mesmas correntes, os três reciclos são encontrados novamente como laços, e as correntes resolvidas coincidem com os valores exportados. Os blocos de reciclo são escritos como etapas simples de transporte.

- **Problema de Cavett, P&ID e modelo de processo juntos:** quando os dois arquivos exportados são lidos como uma única planta, eles devolvem os seus 12 itens e 17 correntes com os seus dados, e o fluxograma reconstruído converge para os valores exportados.

- **Atualização:** com a alimentação aumentada em 10 % no modelo exportado, a atualização encontrou todos os 12 itens e as 17 correntes, não acrescentou nada e, depois da resolução, a vazão de cada corrente ficou 10 % maior.

- **Colunas:** as duas colunas do exemplo Extractive Distillation voltam como colunas rigorosas com os seus 18 e 38 pratos, as suas razões de refluxo e as suas alimentações nos estágios que tinham. O fluxograma reconstruído ainda precisa das estimativas do seu reciclo para convergir, e um modelo não carrega essas estimativas.

- **Controle:** os dois controladores do exemplo Separator Pressure and Level Control voltam sobre as suas válvulas, e a malha de pressão tem a pressão resolvida como set point.

- **P&ID de referência:** quando foi importado e exportado de novo, ele manteve os números de linha de todas as linhas que foram construídas, e as suas duas malhas de controle se tornaram controladores nas suas válvulas.

#### Arquivos DEXPI e o Assistente de IA

O Assistente de IA (*AI Assistant*) pode trabalhar com um arquivo DEXPI ao lado da simulação por meio do servidor que acompanha o pyDEXPI (o Model Context Protocol): ele carrega o arquivo, procura itens pela tag, segue a tubulação e lista os equipamentos, as linhas e os instrumentos, para que uma pergunta como quais linhas chegam a um tanque, ou como as pressões de projeto de um P&ID se comparam com as pressões do fluxograma, possa ser feita no chat. O pyDEXPI é instalado separadamente (`pip install "pydexpi[mcp]"`, com Python 3.12 ou mais recente) e adicionado ao arquivo `mcp_servers.json` do assistente como um servidor cujo comando é `pydexpi-mcp`.

#### A partir de scripts

As mesmas ferramentas são executadas a partir de scripts, com o fluxograma da Automation API ou com o fluxograma `Inner` da FluentAPI:

- **CadExport.ExportDexpi(flowsheet, file):** grava o modelo de processo.

- **CadExport.ExportDexpiPid(flowsheet, file):** grava o modelo P&ID.

- **ImportFromDrawing(flowsheet, file, ...):** das importações de CAD aceita um arquivo DEXPI .xml onde aceita um desenho ou uma leitura salva; vários arquivos vão em um único texto, separados por ponto e vírgula, e `pipeSegments: true` cria os segmentos de tubulação.

- **UpdateFromDrawing(flowsheet, file, ...):** atualiza o fluxograma a partir de uma nova revisão.

O programa dwsim-dexpi também funciona sozinho: `dwsim-dexpi model.xml -o model.reading.json` grava a leitura como um arquivo JSON, que o assistente de importação abre com Abrir uma leitura salva (*Open a saved reading*), e vários arquivos podem ser informados de uma vez. Quando um modelo dá os seus valores para vários casos (um caso de projeto, um caso de verão e um de inverno), o valor sem caso é lido, ou então o primeiro; `--case NAME` lê os valores desse caso, e as notas da leitura listam os casos que o modelo tem.

#### Limitações

- **Pacote de propriedades e reações:** um modelo DEXPI não tem nenhum dos dois. A importação pede os componentes e o pacote de propriedades na página Processo (*Process*), e os reatores são construídos sem reações.

- **Nomes dos componentes:** se um modelo nomeia os seus componentes com letras ou códigos internos e não informa um número CAS ou outro identificador, eles precisam ser escolhidos à mão.

- **Modelos incompletos:** muitos modelos de processo DEXPI trazem condições apenas para algumas das correntes. As verificações listam as alimentações que não têm temperatura, pressão ou vazão.

- **Reciclos e estimativas:** um modelo não carrega as estimativas das quais um reciclo ou uma coluna parte, de modo que, em um fluxograma com reciclos entre colunas, pode ser preciso informá-las antes que ele convirja.

- **Bombas:** a altura manométrica de uma bomba se torna um aumento de pressão calculado com a densidade da água.

- **Malhas de controle:** uma malha é lida com uma medição e uma válvula e vem inativa; uma malha de nível mantém o set point padrão, porque um estado estacionário não retém líquido em um vaso. Os controladores que não são PID ficam de fora da exportação.

- **Válvulas de alívio:** uma válvula de alívio é construída isoladamente; ela não é conectada a uma rede de tocha.

- **Trocadores de calor:** os dois lados são escritos como entradas e saídas simples, e são encontrados novamente na importação pelas suas temperaturas.

- **Casos:** o assistente de importação lê um caso; outro caso é lido com o programa dwsim-dexpi e aberto como uma leitura salva.

- **Exportação de P&ID:** os símbolos são contornos simples, e a marca de isolamento de um número de linha é escrita como o tipo de isolamento da linha.

