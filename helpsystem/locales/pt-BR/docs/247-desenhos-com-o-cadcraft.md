# Desenhos com o CADCraft

#### Normas de desenho e o carimbo

Todo desenho tem uma folha com margem, zonas de referência, uma tabela de revisões e um carimbo em uma de três normas:

- **ISO:** folhas da série A com a margem da ISO 5457 e o carimbo da ISO 7200.

- **ASME:** folhas ANSI em polegadas conforme a ASME Y14.1, com aprovações e um bloco de revisões.

- **Petrobras:** folhas da série A com a legenda da N-381 e o código de documento da N-1710.

Os desenhos são escritos com a osifont, a fonte livre ISO 3098 para CAD. Onde ela não está instalada, o CADCraft escreve os desenhos com a sua própria fonte e o DWSIM salva o arquivo da fonte na pasta de saída, para que você a instale. O carimbo recebe os campos do diálogo:

|  |  |
|:---|:---|
| **Campo** | **No carimbo** |
| **Empresa (*Company*)** | O proprietário legal (cliente). |
| **Número do projeto (*Project number*)** | Colocado antes de cada número de documento: P-1234-PFD-001. |
| **Revisão (*Revision*) e Descrição da revisão (*Revision description*)** | O campo de revisão e a primeira linha da tabela de revisões. |
| **Status** | Preliminar, para revisão, para aprovação, aprovado, para construção, conforme construído, ou qualquer texto. |
| **Elaborado por (*Prepared by*), Verificado por (*Checked by*) e Aprovado por (*Approved by*)** | As pessoas; se Elaborado por ficar vazio, o campo recebe o autor da simulação. |
| **Departamento (*Department*) e Área (*Area*)** | Onde a norma tem esses campos. |
| **Logotipo (*Logo*)** | Um desenho DXF ou DWG, ou uma imagem PNG, JPEG ou BMP, escalado para caber no campo ao lado do proprietário (ISO, ASME) ou no campo da marca (Petrobras). Uma imagem também vai para o carimbo do desenho de arranjo geral do modelo 3D. |

Cada desenho é salvo como um arquivo DXF; o DWG, o PDF e o PNG ao lado dele podem, cada um, ser deixados de fora. As ferramentas de desenho compartilham essas escolhas, que ficam guardadas nas configurações.




![Um carimbo ISO preenchido a partir do diálogo, com um logotipo.](images/screens_cad/title_block.png)

*Um carimbo ISO preenchido a partir do diálogo, com um logotipo.*



#### Formulários dos documentos<span id="sec:document_forms" label="sec:document_forms"></span>

O botão Formulário do documento... (*Document form...*) do diálogo abre os campos que os formulários dos documentos compartilham. O mesmo botão está nas janelas dos estudos de HAZOP e LOPA, da Gestão de Mudanças e da Análise Preliminar de Riscos, para que os desenhos e os relatórios das ferramentas de Segurança de Processo usem os mesmos dados. O DWSIM guarda os campos com as configurações das ferramentas CAD.

- **Projeto** (*Project*): a empresa dona do documento, o número do projeto, o cliente, o programa, a área, o departamento, a solicitação de mudança, a confidencialidade, um campo livre e o logotipo. A lista de confidencialidade tem os quatro níveis da N-381 (PÚBLICA, INTERNA, RESERVADA e CONFIDENCIAL), e você pode digitar outro.

- **Revisão e responsáveis** (*Revision and people*): a letra ou o número da revisão atual, a sua situação e a sua descrição, e quem a elaborou, verificou e aprovou.

- **Contratada:** a empresa, o contrato, o responsável técnico, o registro e o número do documento na contratada, que preenchem o campo 18 da N-381.

- **Revisões anteriores** (*Earlier revisions*): as revisões anteriores à atual, da mais antiga para a mais recente. A primeira folha da N-381 as lista no seu índice de revisões, e os desenhos as listam na tabela de revisões.

- **Rodapé da N-381** (*Footer of N-381*): o texto ao pé da primeira folha e da legenda (item 4.3.3 da norma). Quando você o deixa vazio, os formulários usam o texto da norma.

Formulário dos relatórios (*Form of the reports*) escolhe o formulário dos arquivos Word, PDF e Excel que as ferramentas de Segurança de Processo escrevem:

- **Nenhum** (*None*): o leiaute do DWSIM, que os relatórios tinham antes.

- **Petrobras N-381:** os arquivos Word e PDF começam com a primeira folha do Anexo A (Figura A.1), com o índice de revisões. As páginas seguintes levam o cabeçalho da Figura A.2 quando estão em retrato e a legenda da Figura A.3 quando estão em paisagem. Os rótulos do formulário estão em português, como a norma os escreve, e o texto está em Arial.

- **ISO 7200:** a primeira página começa com o cabeçalho de documento da ISO 7200, e as páginas seguintes levam uma faixa com o proprietário, o título, o número, a revisão e a página. Os rótulos estão em inglês.

Quando um formulário é escolhido, as pastas de trabalho do Excel levam o proprietário, o título, o número e a revisão no cabeçalho da página, e o número da página no rodapé. O cartaz do mapa de riscos da NR-5 leva a legenda da N-381 ou o cabeçalho da ISO 7200 no seu canto inferior direito. As revisões de um estudo se tornam as revisões do seu relatório: a primeira é a emissão original (0), e as seguintes são A, B, C na N-381 ou 1, 2, 3 na ISO 7200. O logotipo vai para o campo 1 da N-381 e para o campo ao lado do proprietário na ISO 7200. O DWSIM não desenha a marca da Petrobras, então a empresa coloca ali o seu próprio logotipo, e o DWSIM deixa o campo 31 (o código QR) em branco.

#### Diagrama de fluxo de processo

Cada operação unitária é desenhada como o seu símbolo de equipamento onde o seu ícone está no fluxograma, e cada corrente é desenhada ao longo de uma rota de segmentos horizontais e verticais que mantém um afastamento dos itens e das outras linhas (a Folga das linhas (*Line clearance*) do diálogo, em mm na folha). As correntes são numeradas, e uma tabela de correntes dá as condições, as vazões e as vazões por componente de cada corrente nas unidades do fluxograma.




![O diagrama de fluxo de processo do exemplo de biodiesel.](images/screens_cad/pfd.png)

*O diagrama de fluxo de processo do exemplo de biodiesel.*



#### Diagrama de tubulação e instrumentação

O P&ID acrescenta o que o PFD deixa de fora: números de linha no formato diâmetro, serviço, número e isolamento (2"-P-14-H), os bocais dos itens, as malhas de controle com os seus transmissores, controladores e válvulas de controle, os indicadores locais, as válvulas de alívio e as conexões de utilidades. Uma folha de legenda mostra os símbolos que o diagrama usa; ela é salva como PDF e PNG próprios, `nome - PID legend`.




![O P&amp;ID do exemplo de biodiesel.](images/screens_cad/pid.png)

*O P&amp;ID do exemplo de biodiesel.*



#### Desenhos de equipamentos

Cada vaso, coluna, tanque, trocador, bomba e compressor recebe um desenho de arranjo geral a partir da geometria do modelo 3D: uma vista frontal e uma vista em planta em uma escala padrão, as dimensões principais, os bocais marcados N1, N2 e assim por diante com uma tabela de bocais, os dados do item vindos da simulação e as suas condições de projeto preliminares. Essas condições tomam a pressão de projeto 10 % acima da pressão de operação (pelo menos 1 bar), a temperatura de projeto 25 °C acima da temperatura de operação, o material conforme a temperatura e a classe de pressão dos flanges a partir das classes da ASME B16.5.




![O arranjo geral de um separador gás-líquido.](images/screens_cad/ga_separator.png)

*O arranjo geral de um separador gás-líquido.*



#### Isométricos de tubulação

Cada linha do modelo 3D recebe um isométrico: a sua rota de bocal a bocal, ou até o limite de bateria, em projeção isométrica e fora de escala, com os cotovelos, os flanges e as soldas (de oficina e de campo), os spools de até 12 m, o comprimento verdadeiro de cada trecho, as elevações, as coordenadas das extremidades, o sentido do escoamento e uma seta de norte. Ao lado do desenho vêm os dados da linha (condições de operação e de projeto preliminar, material, classe de pressão dos flanges, velocidade, perda de carga) e a lista de materiais.




![O isométrico da linha de produto de biodiesel.](images/screens_cad/isometric.png)

*O isométrico da linha de produto de biodiesel.*



#### Folhas de dados

Há uma folha de dados para cada item de equipamento (as suas condições de operação corrente por corrente, os dados de processo, as condições de projeto preliminares e os materiais, as dimensões principais e os bocais), para cada malha de controle (transmissor, controlador e válvula de controle, com o coeficiente de vazão da válvula) e para cada indicador local, em unidades de engenharia métricas.




![A folha de dados de uma bomba.](images/screens_cad/datasheet_pump.png)

*A folha de dados de uma bomba.*



#### Planta de locação

A planta de locação mostra cada item em planta no lugar onde o modelo 3D o coloca, com a sua tag e as suas coordenadas, o pipe rack com os seus vãos, o limite de bateria, uma grade de coordenadas, as dimensões globais, uma seta do norte e a tabela de localização dos equipamentos, em uma escala padrão. Ela também desenha o terreno que você construiu no DWSIM 3D: os prédios com os seus nomes e uma tag (B-1, B-2 e assim por diante) que a tabela de localização lista, as estradas com os seus eixos, as áreas pavimentadas, as cercas e os muros, as árvores e as curvas de nível do solo, quando você o modelou. Enquanto a janela 3D ainda desenha o seu próprio terreno ao redor da planta, a planta de locação também desenha uma estrada de acesso ao redor da planta; quando você assume o terreno como objetos, a planta de locação desenha apenas as suas estradas.




![A planta de locação do exemplo de biodiesel.](images/screens_cad/plot_plan.png)

*A planta de locação do exemplo de biodiesel.*



#### Escolha do que desenhar

Os desenhos de equipamentos, os isométricos e as folhas de dados listam os seus itens, linhas ou folhas no diálogo. Os itens selecionados no fluxograma vêm marcados, ou todos eles, quando você não seleciona nenhum, então, se você selecionar dois itens e abrir Exportar Desenhos de Equipamentos (*Export Equipment Drawings*), a ferramenta desenha esses dois. Uma exportação parcial substitui só as folhas dos itens escolhidos.




![Dois itens da lista marcados, os que estão selecionados no fluxograma.](images/screens_cad/dialog_items.png)

*Dois itens da lista marcados, os que estão selecionados no fluxograma.*



#### Os isométricos, a planta de locação e o modelo 3D

Os isométricos e a planta de locação posicionam os itens onde o modelo 3D os tem, a partir das posições guardadas com a simulação. Se o projeto foi salvo no SolidCraft depois da última vez que o DWSIM o leu, os itens podem ter sido movidos lá desde então: o diálogo avisa isso em laranja e oferece ler as posições primeiro, o que precisa do SolidCraft e leva alguns segundos. A exportação do modelo 3D também lê as posições.

Se você mover ou redimensionar itens no DWSIM 3D, ou alterar o terreno, depois que o modelo 3D foi exportado, o projeto no SolidCraft continua com as posições antigas. Os desenhos sempre usam as posições que o DWSIM tem, portanto estão atualizados, e a caixa de diálogo informa que o modelo do SolidCraft mostrará as alterações após a próxima exportação. Update 3D Plant Model Data também avisa sobre isso, porque uma atualização de dados não move nada.

#### Exportar Todos os Desenhos e o conjunto de desenhos

Exportar Todos os Desenhos (*Export All Drawings*) faz os seis tipos de desenho em uma única execução, em uma única pasta. Se um tipo não puder ser feito (um fluxograma que não tem linhas também não tem isométricos), isso é informado e os outros tipos continuam. Com *Conjunto de desenhos* (*Drawing set*) marcado, os PDFs são reunidos em um único arquivo, `nome - drawing set.pdf`, que abre com uma lista de desenhos (cada desenho, o item ou a linha que ele mostra, a página em que ele começa e o seu arquivo) e tem um marcador para cada tipo de desenho e para cada folha. O conjunto de desenhos precisa dos arquivos PDF.




![Exportar Todos os Desenhos (<em>Export All Drawings</em>) sobre uma exportação anterior, com o modelo 3D salvo no SolidCraft depois da última vez que o DWSIM o leu.](images/screens_cad/dialog_all.png)

*Exportar Todos os Desenhos (<em>Export All Drawings</em>) sobre uma exportação anterior, com o modelo 3D salvo no SolidCraft depois da última vez que o DWSIM o leu.*






![A primeira página da lista de desenhos do exemplo de biodiesel.](images/screens_cad/drawing_list.png)

*A primeira página da lista de desenhos do exemplo de biodiesel.*



