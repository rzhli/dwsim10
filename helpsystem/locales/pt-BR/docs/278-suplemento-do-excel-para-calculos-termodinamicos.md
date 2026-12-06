# Suplemento do Excel para cálculos termodinâmicos

#### Introdução

O suplemento DWSIM para Excel expõe ao Microsoft Excel algumas das rotinas internas de cálculo de propriedades termodinâmicas, incluindo:

- Propriedades de componentes puros (por exemplo, ponto de ebulição, capacidade calorífica, viscosidade...)

- Propriedades de misturas monofásicas (por exemplo, entalpia, entropia, massa molar, condutividade térmica, viscosidade...)

- Calculadoras de flash pressão-temperatura, pressão-entalpia, pressão-entropia, pressão-fração de vapor e temperatura-fração de vapor, com um algoritmo à sua escolha

- Outras funções auxiliares

As funcionalidades de cálculo de propriedades e de equilíbrio passam a estar disponíveis no Excel como qualquer outra função de suplemento.

#### Instalação

O suplemento do Excel faz parte do DWSIM Simulator para Windows Desktop - você precisa instalá-lo primeiro.

Lembre-se do local onde o DWSIM foi instalado, porque você vai usar esse local para encontrar o arquivo XLL do suplemento.

Depois de instalar o DWSIM, abra o Excel e vá em Arquivo \> Opções \> Suplementos \> Gerenciar (Suplementos do Excel) \> Ir \> Procurar (*File \> Options \> Add-Ins \> Manage (Excel Add-Ins) \> Go \> Browse*). Mais informações: Adicionar ou remover suplementos no Excel

Procure **DWSIM.xll** no diretório de instalação do DWSIM se você estiver usando a versão 32 bits do Excel; caso contrário, procure **DWSIM_64.xll** se estiver usando a versão 64 bits.

#### Uso

As funções expostas por este suplemento ficam agrupadas em uma categoria chamada DWSIM:




![](images/screens64/Excel03.png)



As funções de cálculo de propriedades e de equilíbrio exigem parâmetros que devem ser um ou mais valores retornados por **GetPropPackList**, **GetCompoundList**, **GetPropList**, **GetCompoundPropList** e **GetPhaseList**. Essas funções são autoexplicativas e retornam valores listados em uma única coluna, então provavelmente você terá de selecionar algumas células em uma única coluna e chamar as funções com Ctrl+Shift+Enter:




![](images/screens64/Excel04.png)



Por exemplo, a função **PTFlash** exige o nome do pacote de propriedades a ser usado, os nomes dos componentes e as frações molares, a temperatura em K, a pressão em Pa e, opcionalmente, novos parâmetros de interação que substituirão os usados internamente pelo DWSIM. Os resultados do cálculo são retornados como uma matriz (n+2) x (4), onde n é o número de componentes. A primeira linha contém os nomes das fases (Vapor, Liquid, Liquid2 e Solid, nessa ordem), a segunda contém as frações molares das fases e as demais linhas contêm as frações molares dos componentes nas fases correspondentes:




![](images/screens64/Excel05.png)



Nas funções de cálculo de flash PH, PS, TVF e PVF, é retornada uma linha adicional que contém a temperatura em K ou a pressão em Pa na primeira coluna.

#### Substituição dos parâmetros de interação

Você pode substituir diretamente os parâmetros de interação usados pelos pacotes de propriedades ao chamar os cálculos a partir do Excel, fornecendo matrizes n x n com os valores, onde n é o número de componentes. Esse recurso é opcional e deve ser usado apenas quando você sabe exatamente o que está fazendo.

A tabela a seguir mostra os parâmetros de interação que o usuário pode definir para cada pacote de propriedades:




![](images/screens64/excel1.png)



