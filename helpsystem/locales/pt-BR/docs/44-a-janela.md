# A janela

As entradas ficam à esquerda e os resultados à direita. **Carregar caso** (*Load case*) e **Salvar caso** (*Save case*) leem e gravam tudo o que a janela contém em um arquivo com a extensão `.dwrsc`. Um arquivo de caso com o nome do fluxograma, salvo ao lado dele, é carregado quando a janela abre.

#### Simulador de reservatório

**Verificação** (*Check*) procura o shell do Linux, o Python e os pacotes do OPM no ambiente Python cujo caminho é informado, e diz o que está faltando. **Instalar** (*Install*) cria o ambiente e baixa o OPM Flow. O caminho fica dentro do ambiente Linux (`~/dwsim-opm/venv` por padrão) e aceita letras, dígitos e os caracteres `/ . _ - ~`.

#### Modelo de reservatório

O modelo de reservatório é informado pelo seu caminho do Windows, ou por um caminho dentro do WSL quando o caminho começa com `/` ou `~`. A pasta de saída do simulador de reservatório é `rc_out`, ao lado do modelo de reservatório, a menos que outra seja informada. **Ler o modelo de reservatório** (*Read the reservoir model*) inicia o simulador, lista as unidades do modelo de reservatório, seus passos de relatório, poços e grupos, e o encerra.

A ferramenta executa uma cópia do modelo de reservatório (com `_RC` no nome) que pede os vetores de resumo que o acoplamento lê. O arquivo original fica como está.

#### Fluxograma

Rede de Tubulações dos poços (*Pipe Network of the wells*):  
a rede cujos blocos Fonte (*Source*) representam os produtores.

Composição do óleo de tanque a partir de, Composição do gás do separador a partir de (*Stock tank oil composition from, Separator gas composition from*):  
duas correntes de matéria do fluxograma. Somente suas composições são usadas. As vazões de óleo e gás do reservatório são volumes de superfície; elas se tornam mols dessas duas misturas, e de água quando o poço a produz.

Componente água (*Water compound*):  
o componente que recebe a água produzida.

Densidade do óleo de tanque (*Stock tank oil density*):  
converte o volume de óleo em massa. Ela precisa ser a densidade que o modelo de reservatório usa (palavra-chave `DENSITY`). Se for zero, a densidade é obtida do pacote de propriedades do fluxograma.

#### Poços

Cada produtor do modelo de reservatório é associado a um bloco Fonte (*Source*) da rede. **Associar os poços às fontes pelo nome** (*Map the wells to the sources by name*) preenche a tabela para as fontes cujo rótulo contém o nome do poço. Durante a execução, a fonte recebe a vazão mássica do poço, e a pressão que a rede encontra nela é o que volta para o reservatório.

#### Acoplamento

Relaxação do limite de THP (*Relaxation of the THP limit*):  
a fração da distância entre o limite atual e a pressão da rede que o limite percorre a cada passo. Um valor de 0.5 é um bom começo; 1 usa a pressão da rede como está.

Maior variação do limite de THP por passo (*Largest THP limit change per step*):  
na unidade de pressão do modelo de reservatório. Se um limite salta acima do que um poço consegue entregar, o simulador de reservatório fecha o poço, e o poço continua fechado quando o limite volta a cair. Um limite de alguns bar por passo deixa a vazão acompanhar o limite. Zero não impõe limite.

Reutilizar a solução do fluxograma (*Reuse the flowsheet solution*):  
pula a resolução do fluxograma em um passo em que as vazões de todos os poços variaram menos que esta fração desde a última solução.

Tempo limite de uma resolução do fluxograma (*Time limit of a flowsheet solve*):  
se o fluxograma de um passo não for resolvido nesse tempo, o passo conta como falho.

Passos de relatório a executar (*Report steps to run*):  
zero executa o modelo de reservatório até o fim.

Executar o reservatório sozinho (*Run the reservoir alone*):  
mantém os limites de THP do modelo de reservatório e deixa o fluxograma de fora. É a referência com a qual se compara uma execução acoplada.

#### Retornos do fluxograma para o reservatório

Um retorno lê um valor do fluxograma após cada passo e o define no reservatório para o passo seguinte.







| **Retorno** | **O que define** |
|:---|:---|
| Gas injection, Water injection | A vazão de injeção de um grupo (`GCONINJE`; os injetores do grupo passam para controle de grupo) ou de um injetor (`WCONINJE`). |
| Oil, Gas, Water or Liquid production limit | O limite de um grupo (`GCONPROD`). O simulador de reservatório distribui o corte entre os poços pelas regras de grupo do modelo de reservatório. |
| Lift gas supply | A vazão de gás de elevação de cada produtor de um grupo (`WELTARG ... LIFT`), dividida igualmente ou pelos pesos informados. As tabelas de elevação dos poços precisam do eixo de gás de elevação. |



O valor vem de uma corrente de matéria lida como gás, como água ou como óleo de tanque (volume padrão), de uma propriedade de qualquer objeto ou de uma constante. Ele é multiplicado pelo fator, mantido entre o mínimo e o máximo, e pode ser sub-relaxado. As constantes e os limites estão nas unidades do modelo de reservatório; um máximo igual a zero significa sem limite. O alvo é um grupo do modelo de reservatório, ou um injetor para os retornos de injeção.

#### Tabelas para o modelo de reservatório

Duas tabelas podem ser geradas a partir do fluido do fluxograma, para que o reservatório e a superfície trabalhem com o mesmo fluido.

PVT black-oil (*Black-oil PVT*):  
as palavras-chave `DENSITY`, `PVTO`, `PVDG` e `PVTW`, por recombinação do óleo de tanque com o gás do separador em cada razão gás-óleo, levada ao ponto de bolha na temperatura do reservatório com o pacote de propriedades do fluxograma. A densidade do óleo de tanque da tabela é copiada para a janela.

Tabela de elevação (*Lift table*):  
uma tabela `VFPPROD` para uma coluna de produção dada pelo seu comprimento, elevação vertical e diâmetro, calculada com a operação unitária Tubo (*Pipe*) sobre as vazões de óleo, pressões na cabeça do poço, cortes de água, razões gás-óleo e vazões de gás de elevação listadas. Os pontos em que o poço não consegue fluir são extrapolados e contados na linha de status.

Cada tabela é salva como um arquivo de inclusão. A tabela PVT vai na seção `PROPS` do modelo de reservatório, no lugar das palavras-chave que ela substitui; a tabela de elevação vai na seção `SCHEDULE`, antes dos controles de poço que a usam.

#### Execução e resultados

**Executar** (*Run*) salva uma cópia privada do fluxograma e trabalha sobre ela, de modo que o fluxograma aberto fica como está e continua utilizável durante a execução. **Parar** (*Stop*) encerra a execução após o passo atual e mantém o que foi calculado. Os resultados acompanham a execução:

Resumo (*Summary*):  
óleo acumulado, vazão e pressão finais, soluções do fluxograma bem-sucedidas e falhas, e as notas da execução.

Campo (*Field*):  
óleo, gás e água dos poços acoplados em função do tempo, com a injeção e a pressão média do reservatório.

Poços (*Wells*):  
vazão de óleo e limite de THP de cada poço em função do tempo, e uma tabela com a razão gás-óleo, o corte de água, a pressão de fundo, o limite de THP e a pressão da rede por passo.

Retornos (*Returns*):  
o valor que cada retorno tinha em vigor e o valor lido do fluxograma, passo a passo.

Log:  
as mensagens da execução.

**Exportar CSV** (*Export CSV*) grava as três tabelas em um arquivo.

#### Notas de uma execução

As notas na aba Resumo (*Summary*) apontam o que merece atenção:

The flowsheet did not solve in some steps:  
nesses passos, os limites de THP e os retornos mantiveram os valores do último passo bem-sucedido. A cópia do fluxograma é carregada novamente antes do próximo passo. Uma Rede de Tubulações (*Pipe Network*) é mal resolvida em vazões muito baixas; se o modelo de reservatório reduz um poço a uma vazão pequena, o poço pode perder produção enquanto o limite fica no valor do último passo bem-sucedido.

The reservoir injected less than the target:  
o injetor está fechado ou em seu limite de pressão.

The limit never acted:  
o grupo ficou abaixo do limite durante toda a execução.

Wells stopped producing:  
com o passo em que cada um parou.

