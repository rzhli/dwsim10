# Sistemas da planta e sistemas auxiliares

#### Visão geral {#visão-geral-72}

Uma planta de processo é mais do que o seu processo principal. Em torno dele estão o sistema de alívio e tocha, as drenagens, o tratamento de efluentes e as utilidades: água de resfriamento, vapor, gás combustível, nitrogênio, ar de instrumentos e água de incêndio. Cada um desses sistemas tem os seus próprios fluxogramas, listas de linhas e folhas de dados, e os engenheiros que o projetam costumam trabalhar nele separadamente do processo.

O DWSIM mantém esses sistemas no mesmo fluxograma que o processo principal. Cada objeto e cada corrente registra o sistema da planta a que pertence, e também pode registrar uma área ou unidade da planta. Se um objeto não tiver um sistema, ele pertence ao processo principal, de modo que um fluxograma salvo com uma versão anterior abre com tudo no processo principal. Com os sistemas definidos, o fluxograma, a planta 3D, os desenhos de CAD e os relatórios podem mostrar um sistema de cada vez, e o DWSIM pode gerar os documentos de cada sistema em uma pasta própria.

Os sistemas da planta, as visualizações e os documentos de um sistema fazem parte do DWSIM aberto, nas duas interfaces. O assistente Sistemas Auxiliares (*Auxiliary Systems*), que adiciona sistemas inteiros à planta, faz parte do DWSIM Patreon, e cada sistema que ele adiciona exige o nível dos blocos que usa (Seção [Assistente de sistemas auxiliares](#sec:aux-wizard)).

#### Os sistemas da planta

Um fluxograma sempre tem o processo principal. Os outros sistemas são destes tipos, cada um com um nome padrão, um código para a numeração dos desenhos e uma cor:

- alívio e tocha (REL);

- drenagem fechada (CDR), drenagem oleosa e pluvial (ODR, SDR);

- tratamento de efluentes (ETP);

- água de resfriamento (CWS), vapor e condensado (STM), gás combustível (FGS), nitrogênio (NIT), ar de instrumentos (IAS) e água de incêndio (FWS).

Você pode renomear um sistema e alterar o seu código e a sua cor. Se você remover um sistema, os seus objetos voltam ao processo principal, e o próprio processo principal não pode ser removido.

##### Atribuição dos objetos

Abra **Exibir \> Sistemas da Planta \> Gerenciador de Sistemas da Planta...** (*View \> Plant Systems \> Plant Systems Manager...*) na janela do fluxograma. A janela lista os sistemas da planta na parte superior, com nome, código, tipo e cor, e os objetos abaixo, filtrados pelo sistema selecionado na lista. A lista de objetos mostra o sistema e a área de cada objeto, e você pode alterar ambos ali. Os botões **Adicionar Sistema** (*Add System*) e **Remover Sistema** (*Remove System*) gerenciam a lista de sistemas.

Você também pode selecionar objetos no fluxograma e usar o item **Sistema da Planta** (*Plant System*) do menu do botão direito para colocá-los em um sistema. Na interface multiplataforma, a seção Informações Gerais (*General Info*) de cada editor tem as linhas **Sistema da planta** (*Plant system*) e **Área ou unidade** (*Area or unit*).

##### Propostas

O DWSIM reconhece alguns objetos e propõe um sistema para eles. Quando você clica em **Propor Sistemas** (*Propose Systems*), a janela lista cada proposta com o motivo e uma caixa de seleção, e **Aplicar as Propostas Marcadas** (*Apply the Checked Proposals*) aplica as que você mantiver. O DWSIM propõe estes sistemas:

- as redes de tocha (RELIEF-NET e FLARE) e as tochas vão para alívio e tocha, e a rede de água de incêndio (FW-NET) vai para água de incêndio;

- a corrente de saída de uma válvula de alívio vai para alívio e tocha, enquanto a própria válvula fica com o equipamento que ela protege, como em um P&ID;

- os blocos de águas residuárias vão para tratamento de efluentes, mas somente se o fluxograma também tiver outras operações unitárias, porque em uma estação de tratamento de águas residuárias eles são o processo principal;

- uma corrente de vapor d’água puro vai para vapor, e uma corrente de nitrogênio puro vai para nitrogênio;

- uma corrente entre dois objetos do mesmo sistema auxiliar vai com eles, assim como uma corrente que tem um objeto auxiliar em uma extremidade e não tem nada na outra.

##### Visualizações

O menu **Exibir \> Sistemas da Planta** (*View \> Plant Systems*) tem três visualizações do fluxograma:

- **Colorir por sistema** (*Colour by system*) desenha um halo na cor do seu sistema em torno de cada objeto de um sistema auxiliar, com uma legenda no canto inferior direito;

- **Mostrar um sistema** (*Show one system*) desenha o sistema escolhido por completo e esmaece o restante da planta;

- **Ocultar os sistemas** (*Hide the systems*) volta ao fluxograma simples.

A janela 3D acompanha a visualização: os itens de cada sistema assumem a sua cor, ou esmaecem quando outro sistema é mostrado. Quando você altera um sistema ou a visualização, a cena 3D é reconstruída.

#### Documentos de um sistema

Os diálogos de CAD (*CAD Tools*) (veja a seção Desenhos com o CADCraft) têm uma linha **Sistema da planta** (*Plant system*) quando a planta tem sistemas auxiliares. A linha funciona assim:

- para o PFD e o P&ID, o DWSIM desenha somente o sistema escolhido. Uma linha que cruza o limite do sistema termina em um conector de continuação que indica o equipamento do outro lado, como “FROM PRO E-101”, e o número do desenho leva o código do sistema, como PFD-CWS-001;

- para os desenhos de equipamentos, as isométricas e as folhas de dados, o DWSIM marca somente os itens do sistema escolhido;

- para a planta de arranjo, o DWSIM desenha a planta inteira e dá ao equipamento do sistema escolhido contornos mais grossos na sua cor, com uma nota que indica o sistema.

As janelas de relatório das duas interfaces têm um campo **Sistema da planta**, com **Planta inteira** (*Whole plant*) como padrão. Se você escolher um sistema, as seções que listam todos os objetos listam somente os objetos desse sistema, a imagem do fluxograma mostra o sistema com o restante esmaecido, e o subtítulo indica o sistema. As seções em que você mesmo escolheu os objetos mantêm a sua escolha.

A janela Sistemas da Planta (*Plant Systems*) tem mais dois botões para o sistema selecionado:

- **Gerar os Documentos** (*Make the Documents*) gera o PFD, o P&ID, a planta de arranjo, as folhas de dados e os desenhos de equipamentos do sistema, com a sua lista de equipamentos e a sua lista de linhas como arquivos CSV e um arquivo de simulação do sistema, em uma pasta própria (por exemplo “CWS - Água de resfriamento”) ao lado dos outros desenhos, e depois abre a pasta. Os desenhos precisam do CADCraft;

- **Salvar como Simulação...** (*Save as Simulation...*) grava o sistema em um arquivo de simulação próprio. O arquivo tem os objetos do sistema e as correntes que cruzam o seu limite, com as suas condições, de modo que ele abre com as suas próprias alimentações e produtos.

#### Assistente de sistemas auxiliares {#sec:aux-wizard}

O assistente Sistemas Auxiliares (*Auxiliary Systems*) adiciona sistemas inteiros à planta. Abra-o em **Exibir \> Sistemas da Planta \> Adicionar Sistemas Auxiliares...** (*View \> Plant Systems \> Add Auxiliary Systems...*) na janela do fluxograma, ou pelo botão **Adicionar Sistemas Auxiliares...** da janela Sistemas da Planta (*Plant Systems*). Resolva o fluxograma antes de abrir o assistente, porque os sistemas são dimensionados a partir dos resultados do processo.

O assistente tem estas etapas:

1.  **Processo Principal** (*Main Process*) oferece aplicar primeiro as propostas do DWSIM, para que os objetos que ele reconhece saiam do processo principal;

2.  **Sistemas** (*Systems*) lista os sistemas que o assistente pode adicionar, com uma breve descrição de cada um. Se um sistema não puder ser adicionado a este fluxograma, ele aparece como indisponível com o motivo, e se um sistema exigir um nível mais alto do DWSIM Patreon, ele mostra o nível e fica bloqueado;

3.  uma etapa para cada sistema escolhido, com a sua base e uma prévia do que ele vai adicionar;

4.  **Revisar** (*Review*) resume os sistemas antes de o DWSIM construí-los.

Quando você clica em Concluir (*Finish*), o DWSIM adiciona os objetos de cada sistema abaixo do desenho, em uma região própria, conecta-os entre si e às correntes da planta, e os coloca no seu sistema. Os objetos que já estavam no fluxograma ficam onde estão. Se um tag já estiver em uso, o novo objeto recebe um sufixo, como E-1-2. O assistente inteiro corresponde a um único passo de desfazer.

##### Alívio e tocha

A etapa pede a contrapressão nas saídas das válvulas de alívio que descarregam para a tocha (1.5 bar por padrão) e se a planta drena o líquido do coletor da tocha. A prévia informa o número de válvulas de alívio, a maior carga para a tocha, o tipo de tocha e o tamanho do coletor. O DWSIM ativa o sistema de alívio da planta 3D (veja a seção DWSIM 3D: o fluxograma como uma planta 3D) com essa base. No nível 3 do DWSIM Patreon, o assistente também pode colocar a rede de tocha RELIEF-NET no fluxograma, com as suas correntes, no sistema de alívio.

##### Drenagem fechada

As drenagens dos fluidos inflamáveis ou tóxicos seguem para um vaso de drenagem fechada, e a sua bomba o esvazia em uma hora para o tanque de slop. A etapa pede a pressão acima da qual uma drenagem perigosa recebe duas válvulas em série (10 bar manométricos por padrão). No fluxograma, a alimentação do vaso é o líquido do maior inventário perigoso, na vazão da bomba. Os objetos são o vaso V-CDR, a bomba P-CDR, o misturador MIX-SLOP e o tanque de slop TK-SLOP.

##### Drenagem oleosa e pluvial

Os funis das drenagens de água e de fluidos inertes e a chuva da área de processo pavimentada seguem para um separador água-óleo (API 421). A etapa pede a chuva de projeto da curva IDF local (120 mm/h por padrão), o coeficiente de escoamento superficial (0.9) e o teor de óleo da água oleosa (1 %). A chuva é Q = C i A sobre a área pavimentada. O separador OWS envia o seu óleo para o tanque de slop, quando a drenagem fechada é adicionada na mesma execução, e a sua água OWS-WATER para o tratamento de efluentes. Este sistema precisa de água entre os componentes.

##### Tratamento de efluentes

A etapa **Fontes de Efluente** (*Effluent Sources*) lista os produtos aquosos da planta, que são as correntes de produto com pelo menos 90 % de água, e você pode escolher até seis delas. A água do separador água-óleo está na lista quando a drenagem oleosa é adicionada na mesma execução.

A etapa **Qualidade do Efluente** (*Effluent Quality*) mostra a DQO que o DWSIM estima a partir da demanda teórica de oxigênio dos orgânicos dissolvidos das fontes, e o óleo que ele estima a partir dos hidrocarbonetos pesados. Corrija a DQO e digite os sólidos suspensos totais, o nitrogênio total Kjeldahl, a amônia, a alcalinidade e o pH a partir dos dados da planta.

A etapa **Trem de Tratamento** (*Treatment Train*) propõe as etapas a partir dessa qualidade, e você pode alterá-las:

- flotação por ar dissolvido quando há óleo;

- neutralização de pH quando o pH está fora da faixa de 6 a 9;

- lodo ativado, ou um reator UASB antes do lodo ativado quando a DQO está acima de 2 000 mg/L;

- um filtro terciário opcional com desinfecção UV.

O trem começa com a caracterização do afluente dos blocos de águas residuárias (veja a seção sobre a caracterização do afluente dos blocos de águas residuárias) e termina na corrente ETP-EFFLUENT. O assistente adiciona os componentes dos blocos de águas residuárias à simulação (e os gases do biogás quando o reator UASB é escolhido), e o trem recebe um pacote de propriedades NRTL próprio, de modo que o pacote de propriedades do processo não muda. O lodo ativado usa o clarificador ideal dentro do bloco. O tratamento de efluentes exige o nível 2 do DWSIM Patreon.

##### Água de resfriamento

Cada resfriador e cada condensador do processo cuja saída está pelo menos 5 K acima da temperatura de fornecimento recebe um usuário de água de resfriamento. A etapa pede as temperaturas de fornecimento e de retorno (30 e 40 °C por padrão), e a prévia informa a vazão de água de resfriamento, a evaporação da torre de resfriamento e a sua reposição com a purga a 5 ciclos de concentração. Se a saída de um resfriador estiver fria demais para água de resfriamento, a prévia indica isso e o resfriador fica de fora.

Cada usuário é um aquecedor que lê a sua carga térmica da corrente de energia do seu resfriador, de modo que a água de resfriamento acompanha o processo quando as cargas térmicas mudam. Os retornos se juntam e passam pela torre de resfriamento, que resfria a água de volta à temperatura de fornecimento, e a bomba P-CW e um reciclo fecham o circuito.

##### Vapor

Cada aquecedor e refervedor até 240 °C recebe vapor no nível mais baixo que atinge a sua saída: baixa pressão (5 bar) até 130 °C, média pressão (12 bar) até 170 °C e alta pressão (42 bar) até 240 °C. Uma bomba de água de alimentação e a caldeira B-STM geram vapor no nível mais alto necessário, e válvulas redutoras alimentam os níveis mais baixos. Cada usuário recebe um condensador de vapor, e o condensado é coletado. A etapa pede a temperatura da água de alimentação (105 °C por padrão). As vazões de vapor vêm das cargas térmicas do fluxograma resolvido, de modo que não acompanham o processo se ele mudar depois.

##### Gás combustível

Os aquecedores acima de 240 °C são fornos. O gás natural passa pelo vaso knock-out V-FG e pela válvula de controle de pressão PCV-FG até os queimadores dos fornos e da caldeira de vapor, quando o vapor é adicionado na mesma execução. O combustível de cada queimador é a sua carga térmica dividida pela eficiência (85 % por padrão) e pelo poder calorífico do gás natural. O assistente adiciona metano à simulação quando ele não está presente.

##### Nitrogênio

Um compressor de ar, um pós-resfriador e um gerador PSA produzem nitrogênio com cerca de 99.5 %, que segue para os usuários através de um pulmão. Cada tanque recebe o nitrogênio que substitui o líquido que ele bombeia para fora, cada vaso e coluna recebe uma purga (2 Nm<sup>3</sup>/h por padrão), e você pode adicionar outros usuários. O assistente adiciona nitrogênio e oxigênio à simulação quando eles não estão presentes.

##### Ar de instrumentos

Um compressor, um pós-resfriador e um pulmão alimentam as válvulas de controle da planta. O DWSIM conta uma malha de controle para cada válvula, vaso, tanque, aquecedor, resfriador, trocador de calor, bomba e compressor do processo, e três para cada coluna, e cada válvula de controle consome 1.5 Nm<sup>3</sup>/h por padrão. Você pode adicionar outros usuários, como os analisadores e o ar de serviço.

##### Água de incêndio

O assistente Sistema de Combate a Incêndio (*Fire Water System*) constrói a rede FW-NET na planta com os seus padrões: hidrantes em anel e a norma mais recente do local. A etapa pede o tipo de sistema e o local, e a janela de proteção contra incêndio edita a rede depois. A água de incêndio exige o nível 3 do DWSIM Patreon.

#### Uso a partir de scripts

A FluentAPI dá acesso aos sistemas por meio de `flowsheet.Systems`: ela adiciona, edita e remove sistemas, atribui objetos e áreas, lista os membros de um sistema, e propõe e aplica os sistemas que o DWSIM reconhece. `flowsheet.Systems.SaveSystem(id, path)` salva um sistema como uma simulação, e `CadExport.ExportSystemPFD` e `CadExport.ExportSystemDocuments` geram os seus desenhos e documentos.

#### Notas e limitações

- Os sistemas auxiliares são dimensionados a partir dos resultados do processo no momento em que o assistente é executado. Somente a água de resfriamento lê as cargas térmicas do processo; os outros sistemas mantêm as vazões daquele momento, então execute o assistente novamente em uma cópia da planta após uma grande alteração.

- O reator de biofilme de leito móvel não é oferecido no tratamento de efluentes, porque o seu estado estacionário não converge com um clarificador separado no primeiro dimensionamento.

- O ar de instrumentos e o nitrogênio são estimativas a partir de regras práticas e da contagem de equipamentos no fluxograma; substitua-os pelos dados do projeto quando você os tiver.

- Os editores de objetos clássicos não têm as linhas de sistema e de área. Em vez disso, use o menu do botão direito e a janela Sistemas da Planta (*Plant Systems*).

