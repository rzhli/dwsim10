# Criador de Compostos

#### Introdução

O novo utilitário Criador de Compostos (*Compound Creator*) substitui, em uma única ferramenta, os utilitários User Compound e Hypothetical Creator do DWSIM. Ele permite usar dados experimentais e a estrutura UNIFAC para calcular e/ou estimar todas as propriedades constantes e dependentes da temperatura de um composto que não está disponível em nenhum dos bancos de dados padrão (DWSIM e ChemSep).




![](images/screens64/Img_v43_030.png)



Para abrir o utilitário, use o cartão Componentes e Dados (*Compounds and Data*) da tela de boas-vindas ou vá em Arquivo \> Novo \> Estudo do Criador de Compostos (*File \> New \> Compound Creator Study*).

#### Entrada de dados: propriedades constantes

Informe um ID único para o composto. Pode ser qualquer número inteiro (um inteiro aleatório de 5 dígitos serve). Informe um nome para o composto.

O DWSIM facilita o cálculo da maioria das propriedades se você informar a estrutura UNIFAC. Com a estrutura UNIFAC, o DWSIM calcula todas as propriedades cuja caixa de seleção ao lado estiver marcada. Você pode informar os seus próprios valores nessas caixas de texto, mas, se a caixa de seleção estiver marcada e você alterar a estrutura UNIFAC, o DWSIM vai atualizar o valor com o seu próprio cálculo.




![](images/screens64/Compcreator0005.png)






![](images/screens64/Compcreator0016.png)



As caixas de texto de propriedades com fundo azul não são essenciais, mas são necessárias se você pretende usar o composto em uma simulação com os modelos PC-SAFT, Chao-Seader e/ou Grayson-Streed, por exemplo.

#### Propriedades dependentes da temperatura

Por padrão, as propriedades dependentes da temperatura são calculadas por rotinas internas do DWSIM, mas, se você tiver dados tabulados disponíveis, pode usá-los para que o DWSIM gere coeficientes e os use no lugar dessas rotinas.

Por exemplo, digamos que você tenha dados de densidade do líquido. Você pode informá-los na tabela Densidade do Líquido (*Liquid Density*) (basta verificar se as unidades atuais são as mesmas dos seus dados) e clicar em "Regredir" (*Regress*). Se algo der errado durante a regressão, o DWSIM informa na caixa de texto abaixo dos botões.




![](images/screens64/Compcreator0006.png)






![](images/screens64/Compcreator0007.png)



Para ver os dados regredidos, clique em "View Regression". Você deve ver os seus pontos e uma linha que representa a equação ajustada que o DWSIM vai usar nas suas simulações.




![](images/screens64/Compcreator0008.png)



#### Importação de dados de fontes online

Você pode importar dados de compostos de algumas fontes online, como o banco de dados Cheméo. Vá em Componente \> Importar Dados de Fontes Online (*Compound \> Import Data from Online Sources*) e explore as opções disponíveis.

Depois que você terminar de importar os dados das fontes online, os dados informados antes nas caixas de texto serão substituídos para as propriedades que você selecionou.




![](images/screens64/Img_v43_030.png)



#### Importação de dados de componentes puros do NIST ThermoML

O DWSIM inclui um cache offline de dados experimentais de componentes puros extraídos do NIST ThermoML Archive. Com ele, você obtém um componente totalmente preenchido (propriedades críticas, pontos normais de ebulição e de fusão, entalpia de fusão e correlações de capacidade calorífica de gás ideal e de pressão de vapor) sem precisar de conexão com a internet nem de uma conta no Cheméo.

O importador é aberto de dois lugares: pelo item **Índice local do ThermoData...** (*Local ThermoData Index...*) do menu **Adicionar de outras fontes** (*Add From Other Sources*), na etapa Componentes (*Compounds*) do assistente Nova Simulação (*New Simulation*), e por **Configurações \> Configurações Gerais \> Componentes** (*Settings \> General Settings \> Compounds*) em uma simulação já carregada.

Digite um nome, número CAS ou InChIKey na caixa de busca e escolha um componente na lista de resultados. O importador então:

1.  Reúne todos os registros ThermoML do componente selecionado no cache LiteDB local, de todas as fontes, e escolhe o melhor registro para cada propriedade (dando preferência aos ajustes fornecidos pela fonte, depois ao maior número de pontos de dados e depois à publicação mais recente).

2.  Para as propriedades disponíveis apenas como conjuntos de pontos (T, valor), ajusta uma equação DIPPR-101 para a pressão de vapor quando há pontos suficientes.

3.  Se o registro não tiver uma string SMILES (o que é comum no ThermoML), obtém uma do PubChem a partir do InChIKey, do número CAS ou do nome do componente.

4.  Fragmenta automaticamente o SMILES em grupos Joback, UNIFAC e UNIFAC Modificado (Dortmund).

5.  Preenche as lacunas restantes com uma cadeia de estimadores: Joback para as propriedades críticas, os pontos de ebulição/fusão, as energias de formação, o calor de fusão e o Cp de gás ideal; Lee-Kesler para o fator acêntrico; Rackett para a densidade do líquido. Quando a pressão de vapor não é fornecida nem ajustada, o DWSIM recorre, durante a execução, à sua correlação interna de Pvp de Lee-Kesler.

Os valores experimentais do ThermoML sempre têm prioridade sobre os valores estimados. O campo **Comentários** (*Comments*) do componente resultante é preenchido com um bloco de procedência que informa, para cada propriedade, se o valor veio de uma fonte (com citação do DOI), de um ajuste local de curva ou de qual estimador. Assim, você pode auditar a origem de cada número depois que o componente for adicionado à sua simulação.

O pacote offline é baixado automaticamente de um espelho público na primeira vez que o importador é usado e fica armazenado em` %LOCALAPPDATA%/DWSIM/PureCompound` (ou no equivalente XDG no Linux/macOS). As buscas seguintes consultam apenas o banco de dados local.

#### Criação do composto




![](images/screens64/Img_v43_031.png)



Se tudo estiver certo, você pode salvar os dados do composto em um arquivo de banco de dados XML. Vá em Componente \> Exportar Dados para Banco de Dados XML (*Compound \> Export Data to XML Database*). O banco de dados XML tem a vantagem de guardar vários compostos em um único arquivo.

Você também pode exportar o composto para um único arquivo JSON. O formato JSON é muito fácil de editar, se for necessário:




![](images/screens64/Img_v43_032.png)



Você também pode salvar os dados do criador de compostos em um arquivo se achar que vai precisar alterá-los depois, ou para usá-los como ponto de partida para outro composto (Arquivo \> Salvar Como (*File \> Save As*)):




![](images/screens64/Compcreator0016.png)



#### Adição do composto a uma simulação

##### Carregamento de compostos de bancos de dados XML

Para carregar o composto em uma simulação, vá em Configurações \> Configurações Gerais \> User-Defined Datasets (*Settings \> General Settings \> User-Defined Datasets*) e clique em Adicionar Conjunto de Dados do Usuário (*Add User Dataset*). Selecione o arquivo do banco de dados XML e clique em Abrir. Crie uma nova simulação e verifique se o composto está na lista (ele deve ser o último):




![](images/screens64/Img_v43_034.png)



##### Carregamento de compostos de arquivos JSON

Você pode carregar um componente de um arquivo JSON diretamente pelo menu Adicionar de outras fontes (*Add From Other Sources*) da etapa Componentes (*Compounds*) do assistente Nova Simulação (*New Simulation*) e pelo painel Configurações da Simulação (*Simulation Settings*).




![](images/screens64/Img_v43_001.png)



##### Observações

Quando você adiciona o composto à simulação, pode usar o Visualizador/Editor de Propriedades de Componentes Puros (*Pure Compound Property Viewer/Editor*) para editar os dados, mas essas alterações valem apenas para a simulação atual. Se precisar fazer alterações permanentes, use o utilitário Criador de Compostos (*Compound Creator*) para salvar o composto, ou edite diretamente o arquivo XML ou JSON e carregue-o de novo.

Se você informar dados tabulados de densidade do líquido para criar uma curva experimental, lembre-se de ativar a opção "Usar Dados Experimentais de Densidade do Líquido" (*Use Experimental Liquid Density Data*) na janela de configuração do pacote de propriedades; caso contrário, o DWSIM vai usar a correlação de Rackett para estimar a densidade do líquido.




![](images/screens64/Compcreator0020.png)



