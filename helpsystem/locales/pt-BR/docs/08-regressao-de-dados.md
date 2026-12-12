# Regressão de dados

![](images/screens64/Regression01.png)



O utilitário Regressão de Dados (*Data Regression*) permite a regressão de dados binários experimentais para determinar os parâmetros de interação dos seguintes modelos:

- PC-SAFT

- Peng-Robinson

- Peng-Robinson-Stryjek-Vera 2

- Soave-Redlich-Kwong

- UNIQUAC

- NRTL

- Lee-Kesler-Plöcker

A faixa padrão do parâmetro de Lee-Kesler-Plöcker vai de 0.5 a 4, o que cobre o hidrogênio e os gases leves com hidrocarbonetos pesados; comece pelo valor que o editor de parâmetros mostra.

Os seguintes conjuntos de dados são suportados:

- ELV, temperatura e frações molares (Txy)

- ELV, pressão e frações molares (Pxy)

- ELV, temperatura, pressão e frações molares (TPxy)

- ELL, temperatura e frações molares (Txx)

- ELL, pressão e frações molares (Pxx)

- ELL, temperatura, pressão e frações molares (TPxx)

O utilitário Regressão de Dados também tem alguns recursos adicionais úteis, como:

- Cálculo de valores iniciais para os binários a partir da estrutura UNIFAC/MODFAC

- Cálculo de dados experimentais ausentes com modelos/binários conhecidos, para determinar os parâmetros de outros modelos

- Seleção do método de otimização

- Seleção da função objetivo (mínimos quadrados de temperatura/pressão mais frações de vapor)

O utilitário Regressão de Dados também permite carregar e salvar um estudo/caso de regressão para uso posterior. Atualmente, não é possível exportar os binários gerados para uma simulação ou um banco de dados - você terá de fazer isso manualmente.

#### Regressão de dados - como fazer

Neste exemplo, vamos regredir dados experimentais Txy para determinar os parâmetros de interação UNIQUAC do binário 1-propanol/água.

###### Título e descrição

Informe um título e uma descrição para o caso de regressão.




![](images/screens64/Regression002.png)



###### Seleção dos componentes

Selecione os componentes 1-Propanol e Water (água) nas caixas de combinação correspondentes.




![](images/screens64/Regression003.png)



###### Seleção do modelo

Selecione UNIQUAC na caixa de combinação Thermo Model. Na tabela abaixo, você pode informar suas próprias estimativas iniciais para os binários, para ajudar o otimizador a encontrar os valores que minimizam a diferença entre os valores calculados e os experimentais. Você também pode usar a estrutura UNIFAC para estimar valores iniciais pelos modelos UNIFAC e/ou UNIFAC Modificado.

Se a opção ***Usar Modelo de Fase Vapor Ideal*** (*Use Ideal Vapor Phase Model*) estiver marcada, o DWSIM calcula as fugacidades da fase vapor com o modelo ideal ( $\phi=1$ ); caso contrário, ele as calcula com a EOS de Peng-Robinson.




![](images/screens64/Regression004.png)



###### Entrada dos dados experimentais

Na seção ’Dados Experimentais’ (*Experimental Data*), selecione o tipo de dado (Txy) e as unidades de temperatura e de pressão. x1, x2 e y1 são sempre frações molares.

Informe os dados experimentais na tabela abaixo. Se você selecionou o tipo de dado Txy, a pressão só precisa ser informada na primeira célula da coluna correspondente. O mesmo vale para dados Pxy: você informa todas as pressões, e a temperatura só precisa ser informada na primeira célula.




![](images/screens64/Regression005.png)



###### Limpeza de células e linhas

O DWSIM só aceita a última linha em branco. Se quiser remover dados da tabela, selecione as células que deseja limpar e pressione a tecla "Del". Para remover uma linha inteira, selecione todas as células da linha e pressione "Shift+Del".

###### Cálculo de dados ausentes

O DWSIM pode "completar" o seu conjunto de dados experimentais usando modelos com parâmetros de interação conhecidos. Digamos, por exemplo, que você queira adicionar alguns pares de dados, mas só tenha a fração molar da fase líquida e a pressão. Nesse caso, você pode usar o DWSIM para estimar a fração molar da fase vapor e a temperatura que faltam.




![](images/screens64/Regression009.png)



Para estimar os dados ausentes, basta selecionar as células correspondentes, clicar com o botão direito do mouse e escolher o modelo que deseja usar no cálculo dos valores. O DWSIM então preenche as células selecionadas com os dados calculados.




![](images/screens64/Regression008.png)



###### Regressão dos dados

Na seção "Parâmetros da Regressão" (*Regression Parameters*), selecione o método de otimização na caixa de combinação "Método" (*Method*) e a Função Objetivo (*Objective Function*) na caixa de combinação correspondente. Atualmente, apenas a função objetivo de mínimos quadrados está disponível. Aqui, você tem as seguintes opções:

- Least Squares (min T/P): minimiza APENAS a diferença entre as pressões/temperaturas calculadas e experimentais

- Least Squares (min y): minimiza APENAS a diferença entre as frações molares da fase vapor calculadas e experimentais

- Least Squares (min T/P+y): minimiza a diferença entre as pressões/temperaturas calculadas e experimentais mais a diferença entre as frações molares da fase vapor

  


![](images/screens64/Regression006.png)



Agora clique em "Executar Regressão" (*Run Regression*). O DWSIM executa o otimizador para encontrar os valores ótimos dos binários a partir dos dados que você forneceu. O DWSIM avisa quando terminar e, depois disso, você pode salvar o caso de regressão para uso posterior.

IMPORTANTE: os parâmetros de interação calculados não são copiados para os bancos de dados de BIPs - os seus valores são apenas "mostrados" na caixa de texto de resultados. Você terá de informá-los manualmente na sua simulação.




![](images/screens64/Regression009.png)



Os arquivos de Regressão de Dados do DWSIM têm a extensão ".dwrsd".




![](images/screens64/Regression010.png)



#### Busca de dados de equilíbrio de fases binário

O utilitário Regressão de Dados (*Data Regression*) inclui uma busca integrada de conjuntos de dados experimentais de equilíbrio de fases binário, apoiada por um cache offline dos dados de misturas do NIST ThermoML. Abra a busca na janela Regressão de Dados, em **Search Online \> Search ThermoML Archive**.

Você pode buscar por um ou dois identificadores de componente (nome, número CAS ou InChIKey) e, opcionalmente, filtrar por tipo de dado (ELV / ELL / ESL), método de medição (célula estática, ebuliômetro, GC de headspace, DSC etc.) e faixa de temperatura ou de pressão. Os resultados são ordenados pelo número de pontos experimentais, para que os conjuntos de dados mais informativos apareçam primeiro.

Cada resultado mostra o par de componentes, o tipo de equilíbrio de fases, o número de pontos, as faixas de T/P, o método de medição e a citação bibliográfica completa, enriquecida pelo Crossref (autores, periódico, ano, DOI). Um clique duplo em um resultado carrega todos os pontos experimentais diretamente na grade de regressão: temperatura, pressão, frações molares da fase líquida (x) e, nos conjuntos de dados de ELV, frações molares da fase vapor (y). A grade fica então pronta para o ajuste de parâmetros com qualquer um dos modelos termodinâmicos suportados (PC-SAFT, Peng-Robinson, PRSV2, SRK, UNIQUAC, NRTL, Lee-Kesler-Plöcker).

Assim como no importador de componentes puros, o arquivo LiteDB subjacente fica em cache local em` %LOCALAPPDATA%/DWSIM/PhaseEquilibrium` e é baixado no primeiro uso. Depois disso, as buscas são totalmente offline.

