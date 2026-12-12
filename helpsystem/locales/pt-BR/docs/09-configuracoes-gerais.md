# Configurações gerais

As configurações do aplicativo podem ser acessadas pelo item de menu **Editar \> Configurações Gerais** (*Edit \> General Settings*) (Figura [1](#fig:generalconfig1)):



<a id="fig:generalconfig1"></a>
![<span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Seção Configurações Gerais (<em>General Settings</em>).](images/screens58/cui_gensettings.png)

*Figura 1: <span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Seção Configurações Gerais (<em>General Settings</em>).*



#### Solver

A aba de configuração do Solver mostra um grupo de configurações que controlam o comportamento do solver do DWSIM. Consulte o artigo da Wiki[Solver Configuration](http://dwsim.inforside.com.br/wiki/index.php?title=Solver_Configuration)para mais detalhes.

#### Fluxograma

##### Recortar/copiar/colar objetos do fluxograma

- **Componentes** (*Compounds*): controla como os componentes são tratados nas operações de recortar/copiar/colar.

- **Pacotes de Propriedades** (*Property Packages*): controla como os pacotes de propriedades são tratados nas operações de recortar/copiar/colar.

##### Desfazer/refazer

- **Recalcular o fluxograma** (*Recalculate flowsheet*): define se o fluxograma deve ser recalculado após as operações de desfazer/refazer.

##### Editores de objetos

- **Habilitar múltiplos editores** (*Enable multiple editors*): permite exibir vários editores de objetos ao mesmo tempo.

- **Fechar os editores ao desfazer a seleção** (*Close editors on deselecting*): fecha os editores quando o objeto que está sendo editado deixa de estar selecionado.

- **Posição inicial padrão** (*Default initial placement*): local padrão onde os editores de objetos são exibidos.

#### Conjuntos de dados do usuário

Na aba de banco de dados, há opções para remover, adicionar e editar conjuntos de dados de componentes e de parâmetros de interação definidos pelo usuário.

#### Componentes do usuário

Adicione referências a arquivos JSON com dados de componentes puros, para que eles fiquem disponíveis na inicialização para todos os fluxogramas, existentes e novos:




![](images/screens88/Captura de tela 2024-07-09 141433.png)



#### Backup

A aba Backup tem opções para controlar a frequência de gravação do arquivo de backup. Você também pode configurar a opção de salvar um arquivo existente com outro nome, em vez de sobrescrevê-lo.

#### <span id="subsec:Other" label="subsec:Other"></span>Outros

##### Mensagens

- **Show tips**: exibe dicas contextuais na janela de informações do fluxograma (log).

- **Mostrar ”Novidades”** (*Show What’s New*): exibe uma janela com informações sobre as novidades da versão em execução.

##### Modo de depuração

- **Nível de Depuração** (*Debug level*): controla a quantidade de informações escritas na janela de informações do fluxograma (log) durante a resolução da simulação.

- **Redirect console output**: redireciona a saída do console para a janela de console dentro do DWSIM.

##### Idioma da interface

- **Idioma** (*Language*): define o idioma da interface. Requer reinicialização.

##### CAPE-OPEN

- **Remover a Fase Sólida...** (*Remove solid phases...*): esta opção serve para compatibilidade com o ChemSep. Se ela estiver habilitada, o DWSIM oculta a fase sólida das correntes de matéria para as operações unitárias CAPE-OPEN.

##### Propriedades constantes dos componentes

- **Ignorar as propriedades constantes dos componentes...** (*Ignore compound constant properties...*): se esta opção estiver habilitada, o DWSIM deixa de usar as constantes dos componentes salvas nos arquivos de simulação carregados e usa os dados dos próprios bancos de dados de componentes.

##### Configurações da ponte DWSIM/Python

- **Python Binaries Path**: define o caminho onde ficam os binários do GNU Octave. Isso só é necessário se você executa o DWSIM no Windows.

- **Python Process Timeout**: define o tempo limite dos processos do Octave, em minutos.

