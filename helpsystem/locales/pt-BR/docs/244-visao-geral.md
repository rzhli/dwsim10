# Visão geral

O menu CAD (*CAD Tools*) da janela do fluxograma transforma uma simulação resolvida nos documentos de um projeto de planta: um modelo 3D da planta, construído no SolidCraft, e os desenhos do processo e dos seus equipamentos, feitos no CADCraft. Os desenhos são o diagrama de fluxo de processo (PFD), o diagrama de tubulação e instrumentação (P&ID), um desenho de arranjo geral de cada equipamento, um isométrico de cada linha, as folhas de dados e a planta de locação (plot plan). O menu e os seus diálogos são os mesmos nas interfaces Clássica e Multiplataforma.

O SolidCraft e o CADCraft são programas separados que você instala à parte; o CADCraft também vem na suíte ArtCraft, junto com o SolidCraft. O DWSIM aciona os programas de linha de comando deles, `solidcraft-cli` e `cadcraft-cli`, e não se vincula a nenhuma parte deles, de modo que uma ferramenta só funciona onde o seu programa está instalado. O DWSIM procura cada programa na pasta escolhida em um diálogo do menu CAD, depois na pasta indicada pela variável de ambiente `SOLIDCRAFT_HOME` ou `CADCRAFT_HOME`, depois nas pastas de instalação usuais e no `PATH`.

|  |  |
|:---|:---|
| **Item de menu** | **O que faz** |
| **Exportar Modelo 3D da Planta (*Export 3D Plant Model*)** | Constrói o modelo 3D do fluxograma e o salva como um projeto do SolidCraft, um arquivo STEP, imagens, a lista de linhas, o levantamento de materiais e um visualizador web. |
| **Atualizar os Dados do Modelo 3D da Planta (*Update 3D Plant Model Data*)** | Envia os dados de operação do fluxograma resolvido para o modelo 3D sem construí-lo de novo. |
| **Redefinir o Arranjo 3D da Planta (*Reset 3D Plant Layout*)** | Esquece as posições dos itens movidos no SolidCraft, para que o próximo modelo siga de novo o desenho do fluxograma. |
| **Exportar Diagrama de Fluxo de Processo (*Export Process Flow Diagram*)** | O PFD com a sua tabela de correntes. |
| **Exportar P&ID (*Export P&ID*)** | O P&ID com os números das linhas, as malhas de controle, os indicadores, as válvulas de alívio e uma folha de legenda. |
| **Exportar Desenhos de Equipamentos (*Export Equipment Drawings*)** | Um desenho de arranjo geral de cada vaso, coluna, tanque, trocador, bomba e compressor. |
| **Exportar Isométricos de Tubulação (*Export Piping Isometrics*)** | Um isométrico de cada linha do modelo 3D, com os dados da linha e a lista de materiais. |
| **Exportar Folhas de Dados (*Export Data Sheets*)** | Uma folha de dados para cada item de equipamento, cada malha de controle e cada indicador local. |
| **Exportar Planta de Locação (*Export Plot Plan*)** | A planta de locação do modelo 3D com as coordenadas dos equipamentos. |
| **Exportar Todos os Desenhos (*Export All Drawings*)** | Todos os desenhos acima em uma única execução, reunidos em um único PDF do conjunto de desenhos. |

#### O diálogo de uma ferramenta

Cada item do menu abre um diálogo antes de rodar. Os grupos que o diálogo mostra dependem da ferramenta:

- **Programa** (*Program*): a pasta do SolidCraft ou do CADCraft que o DWSIM encontrou e a versão do seu programa de linha de comando. O botão Procurar (*Browse*) escolhe outra pasta. Se a versão for mais antiga que as usadas para fazer as exportações (SolidCraft 0.30, CADCraft 0.17), ela aparece em laranja: a ferramenta ainda roda, mas partes da exportação podem falhar.

- **Saída** (*Output*): a pasta de saída, ou o arquivo DXF de um desenho de uma folha, e se o resultado deve ser aberto quando a ferramenta terminar. A escolha é salva com a simulação, de forma relativa à pasta dela quando estiver dentro dessa pasta, para que a próxima exportação da mesma simulação vá para o mesmo lugar.

- **Desenho e Carimbo** (*Drawing* e *Title block*): a norma de desenho, os arquivos salvos e os campos do carimbo, descritos junto com os desenhos mais adiante.

- **Itens a desenhar** (*Items to draw*): nas ferramentas que desenham uma folha por item ou por linha, a lista de onde escolher.

- **Modelo 3D** (*3D model*): nos isométricos e na planta de locação, se o modelo 3D mudou no SolidCraft desde a última vez que o DWSIM o leu.

- **Padrões** (*Defaults*): devolve as opções do diálogo e a sua saída aos valores padrão.




![O diálogo do diagrama de fluxo de processo, com o carimbo preenchido.](images/screens_cad/dialog_pfd.png)

*O diálogo do diagrama de fluxo de processo, com o carimbo preenchido.*



#### Arquivos de uma exportação anterior

Quando uma exportação for substituir os arquivos de uma exportação anterior, o primeiro clique em Exportar (*Export*) lista esses arquivos e transforma o botão em Substituir (*Replace*); o segundo clique roda a ferramenta. Se um desenho foi editado no CADCraft ou em outro programa de CAD, ele perde essas edições quando é substituído, por isso o diálogo oferece manter os arquivos antigos: marque *Manter os arquivos antigos* (*Keep the old files*) e eles serão movidos para uma pasta chamada Superseded, com a data e a hora, ao lado dos novos. O modelo 3D fica de fora dessa verificação, porque exportá-lo de novo é a forma de atualizá-lo, e os itens movidos no SolidCraft são mantidos.

#### Progresso e cancelamento

Uma ferramenta roda em segundo plano, então o DWSIM fica livre enquanto o SolidCraft ou o CADCraft trabalha. Uma pequena janela mostra a etapa em que a ferramenta está (nas ferramentas que desenham muitas folhas, qual folha de quantas) e o tempo decorrido. Cancelar (*Cancel*) fecha o SolidCraft ou o CADCraft na hora e encerra a ferramenta; o que já foi concluído fica na pasta de saída. Quando a ferramenta termina, a janela diz o que aconteceu e pode abrir a pasta de saída, e as mensagens do fluxograma listam os arquivos salvos e o que ficou de fora. Se você fechar a janela, a ferramenta continua rodando.




![A janela de progresso durante uma renderização.](images/screens_cad/progress.png)

*A janela de progresso durante uma renderização.*



