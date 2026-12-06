# Interface principal

#### Tela de boas-vindas

O DWSIM abre em uma tela de boas-vindas. Ela fica na mesma janela das simulações: é substituída pela primeira simulação que você cria ou abre, e volta quando a última simulação é fechada.

A coluna da esquerda reúne tudo o que pode ser feito antes de existir uma simulação:

- **Modelagem de Processos** (*Process Modeling*) - Criar Novo (*Create New*), Criar Novo com o Assistente (*Create New with Wizard*), Create New with AI Assistant e Carregar Arquivo (*Load File*).

- **Criação de Componentes do Usuário / Regressão de Dados** (*User Compound Creation / Data Regression*) - cria um novo estudo de regressão de dados ou carrega um estudo de um arquivo, cria um componente manualmente, cria rapidamente um sólido ou inicia o assistente de criação de componentes.

- **Documentação** (*Documentation*) - este guia do usuário em HTML e em PDF, os tutoriais online, os recursos de aprendizado, a lista de publicações e a documentação da API.

- **Apoiar/Patrocinar** (*Support/Sponsor*) - GitHub Sponsors, Patreon e Buy Me a Coffee.

- **Aplicativo** (*Application*) - Preferências (*Preferences*) e Sobre o DWSIM (*About DWSIM*).

O lado direito tem quatro abas:

- **Arquivos Recentes** (*Recent Files*) - as últimas quinze simulações abertas, da mais recente para a mais antiga. Clique duas vezes em uma delas para abri-la. A lista pode ser esvaziada em Arquivo \> Abrir Recentes \> Limpar Lista (*File \> Open Recent \> Clear List*).

- **Exemplos** (*Samples*) - as simulações de exemplo que acompanham o DWSIM.

- **Fluxogramas do FOSSEE** (*FOSSEE Flowsheets*) - os fluxogramas enviados ao FOSSEE Flowsheeting Project. Quando você clica duas vezes em um deles, o DWSIM faz o download e o abre.

- **Biblioteca de Casos** (*Case Library*) - os casos resolvidos da Biblioteca de Casos do DWSIM, uma coleção online; a lista é baixada quando a aba é aberta. Quando você clica duas vezes em um caso, o DWSIM faz o download e o abre.




![A tela de boas-vindas do DWSIM.](images/screens102/Captura de tela 2026-08-21 101615.png)

*A tela de boas-vindas do DWSIM.*



#### Janela da simulação

As simulações são abertas como abas de uma única janela, e não como janelas separadas. A aba que está na frente fornece a barra de menus, as barras de ferramentas e os painéis, e o título da janela mostra o seu nome. Você pode arrastar uma aba para fora da janela quando quiser ver duas simulações lado a lado, e soltá-la de volta depois. Quando você fecha uma aba, o DWSIM pede confirmação, porque as alterações não salvas são perdidas.

Uma nova simulação começa com um fluxograma vazio e com o **Assistente de Configuração da Simulação** (*Simulation Setup Wizard*) por cima dele.




![Uma nova simulação com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).](images/screens102/Captura de tela 2026-08-21 101702.png)

*Uma nova simulação com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).*



#### Painéis

A janela da simulação é um conjunto de painéis encaixáveis. Qualquer um deles pode ser redimensionado, movido para outra borda, empilhado como uma aba ao lado de outro painel ou fixado para que se recolha em uma faixa quando não estiver em uso. A disposição padrão é:

- **Editor** (esquerda) - o editor de propriedades do objeto selecionado no fluxograma. As correntes e as operações unitárias abrem um editor organizado como o da Interface Clássica (*Classic UI*); os outros objetos usam um editor genérico com abas para Conexões (*Connections*), Propriedades (*Properties*), Custom Properties, Dinâmica (*Dynamics*), Resultados (*Results*) e Aparência (*Appearance*), e o editor mostra apenas as abas que se aplicam ao objeto.

- **Fluxograma** (*Flowsheet*) (centro) - o diagrama de fluxo do processo.

- **Resultados** (*Results*) (centro) - a lista de objetos do fluxograma, com uma grade de propriedades e um relatório em texto do objeto selecionado.

- **Correntes de Matéria** (*Material Streams*) (centro) - uma coluna por corrente de matéria e uma linha por propriedade. As propriedades especificadas das correntes de alimentação podem ser editadas diretamente nesta grade.

- **Planilha** (*Spreadsheet*) (centro) - uma planilha cujas células podem ler do fluxograma e escrever nele.

- **Gerenciador de Dinâmica** (*Dynamics Manager*) (centro) - conjuntos de eventos, matrizes de causa e efeito, integradores e agendamentos.

- **Objetos** (*Objects*) (direita) - a paleta de objetos, agrupada por categoria. Para adicionar um objeto, arraste-o para o diagrama ou clique duas vezes nele.

- **Log** (embaixo) - as mensagens do solver e do aplicativo, das mais recentes para as mais antigas.

- **Controles do Integrador** (*Integrator Controls*) (embaixo) - executa o agendamento de uma simulação dinâmica.

Os painéis são mostrados e ocultados pelo menu **Exibir** (*View*). A disposição deles é salva dentro do arquivo da simulação, por isso um fluxograma reabre com o layout com que foi salvo. A Interface Clássica guarda o seu próprio layout no mesmo arquivo, e uma interface não interfere no layout da outra.

#### Menus e barras de ferramentas

A barra de menus pertence à simulação que está na frente:

- **Arquivo** (*File*) - novo, abrir e arquivos recentes, salvar e salvar como, exportar o fluxograma como imagem PNG, desenho SVG ou arquivo PDF, e fechar.

- **Editar** (*Edit*) - desfazer e refazer, os comandos da área de transferência e de seleção, clonar e desconectar, e as duas janelas de configuração: Configurações da Simulação (*Simulation Settings*) (Alt+M) e Configurações Gerais (*General Settings*) (Alt+G).

- **Solver** - Resolver (*Solve*) (F5), Forçar Cálculo (*Force Solve*) e Abortar (*Abort*), além das chaves Calculadora do Fluxograma Ativa (*Flowsheet Calculator Active*) (F6) e Solver de Ajuste Simultâneo (*Simultaneous Adjust Solver*) (F7).

- **Inserir** (*Insert*) - correntes de matéria e de energia, tabelas de propriedades, tabelas mestras de propriedades, tabelas de planilha, gráficos e blocos de texto.

- **Ferramentas** (*Tools*) - o gerenciador de extensões de operações unitárias, as ferramentas de criação de componentes e de caracterização de petróleo, o gerenciador de reações, a regressão de dados, o gerenciador de scripts, o editor de sistemas de unidades, os relatórios do inspetor e as ferramentas de IA.

- **Dinâmica** (*Dynamics*) - a chave do modo dinâmico, o gerenciador de dinâmica, os controles do integrador e a ferramenta de sintonia de controladores PID.

- **Utilitários** (*Utilities*) - os cálculos independentes descritos mais adiante nesta parte.

- **Análise** (*Flowsheet Analysis*) - a análise de sensibilidade, o otimizador multivariável, o resumo dos balanços de massa e energia e o gráfico de propriedades.

- **Resultados** (*Results*) - o visualizador de relatórios Markdown.

- **Plugins** - os plugins encontrados na pasta de plugins ao lado do aplicativo.

- **Exibir** (*View*) - mostrar ou ocultar o painel Editor, a Paleta de Objetos, o painel Log e a barra de ferramentas secundária, fechar todos os editores abertos, e os comandos de zoom.

- **Ajuda** (*Help*) - o guia do usuário, o suporte, o relato de erros e a janela Sobre.

As extensões instaladas adicionam suas próprias entradas aos menus Arquivo, Editar, Exibir, Ferramentas, Utilitários, Dinâmica, Resultados e Ajuda, de acordo com a categoria que cada uma declara.

A barra de ferramentas principal, abaixo do menu, é dividida em grupos: salvar e configurações da simulação; o solver de estado estacionário, com a chave da calculadora, Forçar Cálculo, Resolver e Abortar; desfazer e refazer; o solver dinâmico; os **estados do fluxograma**, em que a solução atual pode ser armazenada com um nome, restaurada depois ou removida; e os comandos de zoom, conectar, excluir e inspetor.

Uma segunda barra de ferramentas, oculta por padrão e ativada em Exibir \> Mostrar Barra de Ferramentas Secundária (*View \> Show Sub-Toolbar*), traz as chaves Grade (*Grid*), Encaixar (*Snap*) e Seleção Múltipla (*Multi-Select*), os oito comandos de alinhamento e espaçamento, e uma caixa que encontra um objeto pelo nome e o traz para a vista.

A barra de status, no pé da janela, mostra a última ação à esquerda e o nível de zoom atual à direita.

#### Aparência

A aparência do aplicativo é definida na aba **Interface** da janela Preferências (*Preferences*):

- **Tema** (*Theme*) - Claro (*Light*), Escuro (*Dark*) ou Padrão do sistema (*System default*). Claro e Escuro são lembrados entre as sessões e são aplicados desde a tela de abertura.

- **Fator de Escala** (*Scaling Factor*) - entre 0.2 e 3.0, para telas de alta densidade. A alteração tem efeito na próxima vez que o DWSIM iniciar.

- **Culture** - inglês, português (Brasil), alemão, espanhol, russo, francês e chinês simplificado.

Os tamanhos de fonte usados pelos editores de objetos e pelos relatórios em texto ficam na aba **Fluxograma** (*Flowsheet*) da mesma janela.

