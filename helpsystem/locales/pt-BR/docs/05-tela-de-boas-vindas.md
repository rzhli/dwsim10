# Tela de boas-vindas

Quando o DWSIM inicia, ele mostra a tela de boas-vindas (Figura [1](#fig:figura-boasvindas)). A tela ocupa a janela principal até que você crie ou abra uma simulação. Você pode fechá-la com o botão no canto superior direito, e o menu Exibir \> Tela Inicial (*View \> Home Screen*) volta a mostrá-la.



<a id="fig:figura-boasvindas"></a>
![A Página Inicial (<em>Start Page</em>) da tela de boas-vindas do DWSIM.](images/screens110/welcome_classic.png)

*Figura 1: A Página Inicial (<em>Start Page</em>) da tela de boas-vindas do DWSIM.*



A barra à esquerda mostra o nome e a versão do DWSIM e as quatro páginas da tela. Na parte de baixo da barra, o DWSIM mostra o seu nível de apoio e um link que compara os níveis. As quatro páginas são as seguintes:

- **Página Inicial (*Start Page*):** Esta página mostra as últimas simulações que você abriu, em uma linha, e os cartões que iniciam as tarefas principais. Os cartões ficam em cinco grupos: Simular (*Simulate*), Segurança e Alívio (*Safety and Relief*), Escoamento e Produção (*Flow and Production*), Operação da Planta (*Plant Operation*) e Dados (*Data*).

- **Arquivos Recentes (*Recent Files*):** Esta página lista todas as simulações que você abriu recentemente. Quando você clica em uma delas, o painel à direita mostra o pacote de propriedades, os componentes e um resumo do fluxograma, e um clique duplo abre a simulação.

- **Exemplos e Casos (*Examples and Cases*):** Esta página lista os exemplos instalados com o DWSIM e os casos da Biblioteca de Casos (*Case Library*) on-line (Figura [2](#fig:welcome-examples)). Você pode filtrá-los por indústria, por tipo de estudo e por origem. Os links ao lado do filtro de origem abrem o repositório da Biblioteca de Casos e a página onde você pode contribuir com um caso.

- **Aprender (*Learn*):** Esta página tem links para este guia do usuário em PDF e em HTML, para os tutoriais on-line, para a documentação da API, para a literatura sobre o DWSIM e para a página onde você pode apoiar o projeto.



<a id="fig:welcome-examples"></a>
![A página Exemplos e Casos (<em>Examples and Cases</em>) da tela de boas-vindas.](images/screens110/welcome_examples_classic.png)

*Figura 2: A página Exemplos e Casos (<em>Examples and Cases</em>) da tela de boas-vindas.*



Quando você clica em um cartão, o DWSIM abre um assistente curto. O assistente pede as poucas informações de que a tarefa precisa, monta o fluxograma e então abre a ferramenta. Os cartões são os seguintes:

- **Nova Simulação (*New Simulation*):** Você escolhe os componentes, o pacote de propriedades e um processo típico, e o DWSIM começa a partir de um fluxograma pronto.

- **Nova Simulação Dinâmica (*New Dynamic Simulation*):** O assistente transforma um fluxograma em estado estacionário já convergido em um modelo dinâmico, com controladores, eventos e um integrador.

- **A partir de um Desenho ou de Outro Simulador (*From a Drawing or Another Simulator*):** O DWSIM monta o fluxograma a partir de um PFD ou de um P&ID, ou importa uma simulação feita em outro simulador. O cartão aparece quando a importação de desenhos ou a importação de simulações está instalada.

- **Descreva para o Assistente de IA (*Describe It to the AI Assistant*):** Você descreve o processo com as suas palavras, e o assistente monta o fluxograma. O cartão aparece quando o Assistente de IA está instalado.

- **Estudo de Despressurização (*Depressurization Study*):** O estudo acompanha a pressão e a temperatura de um vaso durante a despressurização, com ou sem fogo.

- **Rede de Flare (*Flare Network*):** Você avalia uma rede de flare existente ou projeta uma nova a partir das cargas de alívio. Este cartão precisa do nível 3.

- **Sistema de Combate a Incêndio (*Fire Water System*):** Você projeta ou verifica um sistema de hidrantes, sprinklers, dilúvio ou espuma de acordo com a norma do local. Este cartão precisa do nível 3.

- **Estudo de Segurança de Processo (*Process Safety Study*):** Você faz um HAZOP, uma análise preliminar de perigos, uma LOPA ou uma gestão de mudanças sobre um fluxograma. Este cartão precisa do nível 2.

- **Escoamento Integrado (*Integrated Production*):** O DWSIM acopla o reservatório, os poços e a rede de coleta até a entrada da planta. Este cartão precisa do nível 3.

- **Gêmeo Digital (*Digital Twin*):** Você conecta um fluxograma aos dados da planta e acompanha o processo enquanto ele opera. Este cartão precisa do nível 3.

- **Treinamento de Operadores (*Operator Training*):** Você monta um simulador de treinamento de operadores a partir de um fluxograma dinâmico, com uma IHM e exercícios guiados. Este cartão precisa do nível 3.

- **Componentes e Dados (*Compounds and Data*):** Você cria componentes e sólidos, regride parâmetros de interação e gerencia os bancos de dados de componentes.

Se um cartão precisa de um nível de apoio, ele mostra o nível em um selo (L2 ou L3). Quando o seu nível é menor do que o nível de que o cartão precisa, o cartão mostra também um cadeado, e um clique nele abre a comparação dos níveis.

Os seguintes itens são exibidos na janela principal do DWSIM:

- ***Barra de menus***, com botões para abrir, salvar e criar simulações e casos do criador de compostos e da regressão de dados, configurar a simulação ativa e as preferências gerais, iniciar ferramentas, configurar o modo de exibição das janelas filhas etc.;

- ***Barra de botões,*** para abrir, salvar e criar novas simulações em estado estacionário e casos do criador de compostos e da regressão de dados.

Há várias formas de acessar as operações mais comuns com arquivos de simulação e com casos do criador de compostos e da regressão de dados - abrir, salvar e criar. Nas próximas seções, você será guiado por alguns passos necessários para criar e configurar uma simulação em estado estacionário, um caso do criador de compostos e/ou um caso de regressão de dados.

