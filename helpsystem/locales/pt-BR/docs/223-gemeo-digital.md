# Gêmeo digital

Um gêmeo digital é um modelo dinâmico que é executado ao lado da planta que ele descreve. O Gêmeo Digital (*Digital Twin*) do DWSIM (DWSIM Patreon, nível 3, nas interfaces Clássica e multiplataforma) conecta um fluxograma dinâmico a uma planta em operação por meio de OPC UA. O modelo lê o que a planta lê, em sincronia com o relógio da planta, e calcula o que a planta deveria estar fazendo. Quando os dois concordam, o modelo informa coisas que a planta não consegue medir; quando eles se afastam, o desvio indica que algo mudou no equipamento. A janela é aberta a partir de **Gêmeo Digital \> Conexão com a Planta e Tags** (*Digital Twin \> Plant Connection and Tags*) na janela do fluxograma.

O gêmeo precisa de um fluxograma que seja resolvido no modo dinâmico, com um integrador e um cronograma. Tudo o que ele sabe (a conexão, o mapa de tags, os parâmetros, as configurações de previsão, reconciliação e otimização, as regras de escrita na planta e as configurações do serviço) é salvo no arquivo do fluxograma. As senhas são guardadas à parte, no armazenamento protegido do usuário, de modo que um colega que abrir o arquivo recebe o gêmeo sem as senhas. O site Tutorials tem um curso de oito páginas sobre o gêmeo, com o exemplo do resfriador final (aftercooler) e uma planta virtual.

A janela tem o painel **Dados da planta** (*Plant data*) à esquerda, com **Aplicar** (*Apply*), **Reverter** (*Revert*), **Exportar...** (*Export...*) e **Importar...** (*Import...*) na sua parte inferior, e as abas à direita. O botão de seta à esquerda dos cabeçalhos das abas oculta o painel, para que as abas usem a janela inteira, e o mesmo botão mostra o painel de novo.

#### A conexão com a planta e o mapa de tags

**A planta virtual:** **Planta virtual...** (*Virtual plant...*) inicia um segundo DWSIM com uma cópia da simulação salva. A cópia é executada como uma sessão do OTS (*Operator Training*), serve as suas tags por OPC UA no mesmo computador e abre a sua Estação do Instrutor (*Instructor Station*), na qual você pode alterar setpoints e injetar falhas, como ruído, deriva e congelamento de sensores, válvulas travadas e uma perda oculta de carga térmica em um aquecedor ou em um resfriador. O gêmeo confia no certificado desse servidor, mapeia as tags e se conecta, de modo que o gêmeo inteiro pode ser experimentado sem uma planta.

**A conexão:** com uma planta real, o painel **Dados da planta** (*Plant data*) recebe a URL do servidor, a segurança (a mais segura que o servidor oferece, ou None somente em redes de teste fechadas), um nome de usuário e uma senha, se o servidor os pedir, os intervalos de publicação e de amostragem, e o tempo depois do qual uma tag silenciosa passa a ser considerada desatualizada. O gêmeo assina as tags, guarda o carimbo de tempo e a qualidade de cada valor e se reconecta sozinho. Na primeira vez em que encontra um servidor, o gêmeo para e mostra **Confiar no certificado do servidor...** (*Trust server certificate...*) com o assunto, a impressão digital e a validade do certificado; uma pessoa confere a impressão digital com o responsável pelo servidor antes de aceitá-lo. O gêmeo nunca confia sozinho em um certificado, exceto no da planta virtual que ele mesmo iniciou.

**O mapa de tags:** **Procurar tags da planta...** (*Browse plant tags...*) abre o espaço de endereços do servidor, e **Mapear automaticamente** (*Map automatically*) associa os nomes das tags da planta aos objetos e pontos do modelo por meio de padrões de nome como `{tag}.{point}`. Cada tag tem um papel. Uma entrada aciona o modelo: uma alimentação, um setpoint, uma saída de controlador ou uma abertura de válvula. Uma medição também é calculada pelo modelo, de modo que os dois valores são comparados. Uma saída é calculada pelo modelo e publicada: um sensor virtual ou um setpoint recomendado. Cada tag também tem as suas unidades na planta, uma escala e um offset, um filtro de primeira ordem, um limite de pico (uma amostra que salta demais em relação ao último valor bom é rejeitada), um tempo depois do qual um valor que não muda é marcado como congelado, um valor de falha segura opcional, o ruído de medição (sigma) e uma constante de tempo para a correção do estado. A tabela sempre mostra as unidades da planta, e ela mostra as colunas da escala até o tempo de correção somente quando **Colunas avançadas** (*Advanced columns*), acima da tabela, está marcado.

**Qualidade dos dados:** cada tag está Good, Held (a última amostra veio com um status ruim), Spike, Frozen, Stale ou Falha segura (*Failsafe*). O modelo mantém o último valor bom de uma tag cuja qualidade não é boa. O gêmeo deixa as tags congeladas e desatualizadas fora dos resíduos, e ajusta os seus parâmetros somente com dados bons.




![O mapa de tags do exemplo do resfriador final após o mapeamento automático com a planta virtual.](images/screens_twin/tags.png)

*O mapa de tags do exemplo do resfriador final após o mapeamento automático com a planta virtual.*



#### Acompanhamento da planta

**Começar a acompanhar** (*Start following*) executa o modelo como uma sessão do OTS (*Operator Training*) cujo relógio é ancorado no relógio real: quando um passo demora mais do que deveria, o passo seguinte começa imediatamente, e quando o modelo não consegue alcançar a planta, a linha de status informa o quanto ele está atrasado. Antes de cada passo, o gêmeo escreve as entradas da planta no modelo. Com **Os controladores assumem a saída da planta** (*Controllers take the plant’s output*), cada controlador cuja saída está mapeada fica em manual enquanto o gêmeo acompanha a planta e recebe a sua saída do controlador da planta, de modo que o modelo vê as mesmas aberturas de válvulas e cargas térmicas que a planta. Com **Os vasos começam nos níveis da planta** (*Vessels start at the plant’s levels*), o primeiro passo reconstrói o holdup de cada vaso cujo nível difere do nível da planta em mais de 5 %. **Velocidade do modelo** (*Model speed*) fica em 1 para uma planta real.

Depois de cada passo, o gêmeo calcula o resíduo de cada tag medida (o valor da planta menos o valor do modelo), em unidades, como porcentagem do valor da planta e em sigmas, e o seu RMS. A aba **Valores ao vivo** (*Live values*) lista os resíduos com a qualidade e o carimbo de tempo de cada tag. Um resíduo que é grande desde o início geralmente vem do mapa de tags (uma entrada que falta, uma unidade errada); um resíduo que cresce lentamente significa que a planta mudou; um salto em uma única tag geralmente vem do instrumento.




![A aba Valores ao vivo (<em>Live values</em>) enquanto o gêmeo acompanha a planta virtual: os resíduos ficam abaixo de 0.1 %.](images/screens_twin/live.png)

*A aba Valores ao vivo (<em>Live values</em>) enquanto o gêmeo acompanha a planta virtual: os resíduos ficam abaixo de 0.1 %.*



Na janela do DWSIM 3D, cada objeto com tags medidas mostra um rótulo com os seus valores da planta e do modelo e o resíduo, e um halo na cor da sua pior tag: verde abaixo de 2 %, âmbar a partir de 2 %, vermelho a partir de 5 % e cinza quando os dados não são bons. Um clique em um objeto abre a tendência das suas tags, com a planta, o modelo e a previsão mais recente. Os visores de nível dos vasos, as barras de abertura das válvulas, os rotores das bombas e o brilho dos queimadores dos fornos acompanham a planta, e a tecla H oculta e mostra tudo isso.




![O gêmeo na janela do DWSIM 3D: valores da planta e do modelo sobre os equipamentos.](images/screens_twin/following_3d.png)

*O gêmeo na janela do DWSIM 3D: valores da planta e do modelo sobre os equipamentos.*



#### Saúde dos equipamentos e sensores virtuais

**Correção do estado:** um holdup que se afasta da planta fica desviado para sempre, porque o modelo não conhece o nível da planta. Para cada tag medida com um tempo de correção maior que zero, o gêmeo puxa o estado do modelo em direção à medição antes de cada passo: o nível de um vaso corrige a sua massa de líquido, a sua pressão corrige a massa do seu vapor, e a sua temperatura corrige a energia do holdup por meio de um flash na temperatura medida. O mapeamento automático coloca 30 s no nível, na pressão e na temperatura de cada vaso.

**Parâmetros acompanhados:** um parâmetro acompanhado é um número que o gêmeo ajusta lentamente para que o resíduo de uma tag medida vá a zero. Um ganho de entrada multiplica uma entrada antes que ela chegue ao modelo (a carga térmica de um aquecedor ou de um resfriador, a abertura de uma válvula); uma propriedade é escrita em um objeto do modelo (o UA de um trocador, o Kv de uma válvula, a eficiência de uma bomba). Cada parâmetro tem uma direção, um valor nominal, uma faixa, uma constante de tempo e o tempo durante o qual a planta precisa estar tranquila antes que o parâmetro se mova. O gêmeo só move o parâmetro enquanto a planta está tranquila e os dados são bons, e reduz o seu ritmo à metade sempre que o resíduo muda de sinal, para que ele se estabilize. O valor como porcentagem do nominal é a saúde do equipamento.

No exemplo do resfriador final, um parâmetro multiplica a saída do TIC-101 (a carga térmica do resfriador) e é guiado pela temperatura de saída do E-101. Quando 30 % da carga térmica do resfriador é retirada na planta virtual, o controlador da planta pede mais carga térmica e mantém a saída no setpoint, de modo que os instrumentos da planta mostram valores normais. O modelo, que entrega toda a carga térmica maior, fica mais frio, e o gêmeo reduz a efetividade até que ela se estabilize em 0.70, o que aparece como 70 % do nominal, em vermelho, sobre o resfriador na janela 3D.




![A efetividade da carga térmica do E-101 estabilizada em 70 % do nominal após uma perda oculta de 30 % da carga térmica na planta virtual.](images/screens_twin/params.png)

*A efetividade da carga térmica do E-101 estabilizada em 70 % do nominal após uma perda oculta de 30 % da carga térmica na planta virtual.*






![O gêmeo enquanto aprende a perda de carga térmica: as tags do resfriador e a sua efetividade em vermelho.](images/screens_twin/health_3d.png)

*O gêmeo enquanto aprende a perda de carga térmica: as tags do resfriador e a sua efetividade em vermelho.*



**Sensores virtuais:** uma tag com o papel de saída é um valor que o modelo calcula e que a planta não mede, como o gás para a tocha. O gêmeo mostra esse valor na aba Valores ao vivo, marca-o como valor do modelo na janela 3D e o publica no seu próprio servidor OPC UA.

#### Histórico e reprodução

Enquanto está conectado, o gêmeo registra a planta: o valor bruto e a qualidade de cada tag da planta. Enquanto acompanha a planta, ele também registra, depois de cada passo, os valores da planta e do modelo de cada tag mapeada e o valor de cada parâmetro. O registro vai para um arquivo CSV comprimido por hora, com um índice, em uma pasta nos dados locais de aplicativos do usuário ou em uma pasta de sua escolha, e os arquivos mais antigos que a retenção definida são excluídos. A aba **Histórico** (*History*) desenha qualquer período, com a planta e o modelo de cada tag em uma faixa própria, e o exporta para um arquivo CSV.




![A aba Histórico (<em>History</em>): a carga térmica do resfriador sobe em degrau, e a temperatura de saída do modelo cai e se recupera à medida que a efetividade se estabiliza em 0.70.](images/screens_twin/history.png)

*A aba Histórico (<em>History</em>): a carga térmica do resfriador sobe em degrau, e a temperatura de saída do modelo cai e se recupera à medida que a efetividade se estabiliza em 0.70.*



O gêmeo também pode percorrer um período registrado como se a planta estivesse ao vivo, a partir de um arquivo CSV (uma coluna de tempo e uma coluna por tag), do seu próprio historiador ou do histórico do servidor OPC UA (Historical Access), com uma velocidade de reprodução que multiplica a velocidade do modelo. Uma reprodução nunca é registrada. Uma hora da planta virtual registrada a cinco vezes o tempo real e reproduzida a dez vezes ficou a menos de 0.4 % RMS da execução ao vivo, tanto a partir do historiador quanto a partir do servidor.

#### Previsão e what-if

Entre dois passos, o gêmeo salva o estado do modelo e o entrega a um segundo DWSIM sem janelas, que coloca os controladores de volta nos modos dos controladores da planta e executa até o horizonte o mais rápido que puder. Meia hora da planta de exemplo leva cerca de um minuto. A aba **Previsão** (*Forecast*) executa uma previsão a cada poucos minutos (a cada 5 minutos, 30 minutos à frente, por padrão) ou sob demanda, e um what-if executa a mesma previsão com alterações nas entradas em instantes dados. O processo auxiliar aplica os limites de alarme da planta, e a linha de status lista os alarmes que ele prevê, com os minutos de antecedência. Após um degrau de setpoint, a previsão de 30 minutos ficou de 5 a 20 vezes mais próxima do que a planta virtual fez do que a simples manutenção dos valores atuais. Um ganho de entrada acompanhado na saída de um controlador não é levado para a previsão, porque o controlador da previsão move essa saída por conta própria; uma propriedade acompanhada é levada.




![Um what-if: o setpoint de saída do resfriador final vai de 45 para 42 °C daqui a um minuto, e o gêmeo não prevê nenhum alarme.](images/screens_twin/forecast.png)

*Um what-if: o setpoint de saída do resfriador final vai de 45 para 42 °C daqui a um minuto, e o gêmeo não prevê nenhum alarme.*



#### Escrita na planta

O gêmeo escreve somente as tags listadas nas suas regras. Cada regra tem um mínimo e um máximo (um valor fora deles é recusado), uma taxa máxima (o gêmeo leva o valor em rampa, no relógio da planta) e uma banda morta. Uma recomendação é digitada na aba **Escrita na planta** (*Write-back*) como uma tag e um valor, seguidos de **Recomendar** (*Recommend*), tomada do what-if mais recente com **Recomendar o último cenário hipotético** (*Recommend the last what-if*), ou deixada pelo assistente de IA. No modo consultivo, que é o padrão, uma pessoa seleciona cada recomendação e a aplica com **Aplicar** (*Apply*) ou a recusa com **Recusar** (*Turn down*). O modo armado aplica as recomendações quando chega a hora, dentro das regras; armar exige uma senha, da qual o fluxograma guarda somente um hash com sal, e o estado armado nunca é salvo. **Parar de escrever** (*Stop writing*) desarma o gêmeo, encerra todas as rampas e recusa o que está aguardando. Antes de cada escrita, o gêmeo verifica se está conectado a uma fonte ao vivo, se está acompanhando a planta, se o seu resíduo RMS e a sua parcela de dados bons estão dentro dos limites definidos e se a qualidade da tag é boa.

Uma tag de heartbeat informa à lógica da planta que o gêmeo está vivo: o gêmeo escreve um contador nela a cada poucos segundos, e o watchdog da planta reage quando o contador para. O servidor OPC UA de uma sessão do OTS (*Operator Training*), e portanto a planta virtual, tem uma pasta Watchdog para isso. Cada escrita, recusa, retenção, armação e desarmação vai para a lista Escritas (*Writes*), para o log e para o diário da sessão. O gêmeo também pode publicar os seus valores em um servidor OPC UA próprio, no namespace `urn:dwsim:twin`: o valor da planta e do modelo, o resíduo, a qualidade e a previsão de cada tag, a sua saúde, os seus parâmetros e o estado da escrita na planta, para que um SDCD ou um historiador os leia.




![A aba Escrita na planta (<em>Write-back</em>): 47 °C aplicados com uma rampa de 6 °C/min, e 60 °C recusados pela regra.](images/screens_twin/writeback.png)

*A aba Escrita na planta (<em>Write-back</em>): 47 °C aplicados com uma rampa de 6 °C/min, e 60 °C recusados pela regra.*



#### Reconciliação de dados

Os resíduos comparam cada medição com o modelo, uma tag por vez, de modo que um resíduo crescente não diz se foi a planta ou o instrumento que mudou. A reconciliação de dados olha para todas as medições em conjunto. Quando a planta está estável, o gêmeo calcula a média das suas entradas e das tags medidas ao longo da janela de estado estacionário e entrega as médias a um segundo DWSIM sem janelas, no qual o modelo é executado em estado estacionário. Em seguida, a reconciliação ajusta alguns valores do modelo para que ele concorde com as medições médias, cada uma ponderada pelo seu sigma: os parâmetros acompanhados, as pressões das alimentações quando **Ajustar as pressões das alimentações** (*Adjust the feed pressures*) está marcado, e as propriedades de objetos listadas em **Entradas extras a ajustar** (*Extra inputs to adjust*), cada uma dentro da sua faixa. Quando uma tag não tem sigma no mapa de tags, o gêmeo usa a sua dispersão ao longo da janela, com pelo menos 0.2 °C para uma temperatura e 1 % do valor para qualquer outra grandeza. Na planta de exemplo, uma reconciliação leva de 5 a 10 segundos, e o modelo que acompanha a planta continua sendo executado enquanto ela trabalha.

O gêmeo verifica o tempo todo se a planta está estável, em uma janela dos últimos 10 minutos de tempo de processo (o relógio da planta multiplicado pela velocidade do modelo). Cada tag medida precisa ficar dentro de uma dispersão e não pode derivar: uma tag com sigma é limitada a 8 sigmas de dispersão e 3 sigmas de deriva, e uma tag sem sigma é limitada a 2 % e 1 % da sua média. O nível de um vaso também não pode mover mais massa do que 1 % do líquido que passa pelo vaso ao longo da janela. O resultado é a segunda linha do status da conexão, por exemplo `Plant steady since 03:45 (31 tags over 10 min)`. Esses limites são salvos com as configurações do gêmeo, na seção `SteadyState` do arquivo que **Exportar...** (*Export...*) grava e que **Importar...** (*Import...*) lê.

A aba **Reconciliação** (*Reconciliation*) executa a reconciliação a cada poucos minutos enquanto a planta está estável (**Reconciliar a cada** (*Reconcile every*), 30 minutos por padrão) ou sob demanda (**Reconciliar agora** (*Reconcile now*)), com o solver escolhido em **Método** (*Method*). **Tags medidas** (*Measured tags*) lista cada medição com a sua média, o seu sigma, o valor reconciliado, o ajuste e o resíduo normalizado, que é o ajuste dividido pelo seu próprio desvio padrão. **Estimativas** (*Estimates*) lista o que a reconciliação ajustou, com o valor inicial, a estimativa e o seu sigma. A soma dos quadrados dos ajustes normalizados é comparada com o limite do qui-quadrado no nível de confiança definido (95 % por padrão) para a redundância das medições. Quando a soma está abaixo do limite, o teste global é aprovado, e as medições concordam com o modelo dentro dos seus sigmas. Quando ela está acima, pelo menos uma medição está errada ou o modelo não descreve parte do processo, e o gêmeo marca a tag com o maior resíduo normalizado como suspeita, nesta aba e na aba **Valores ao vivo** (*Live values*). A reconciliação não altera o modelo que acompanha a planta: **Usar as estimativas no espelho** (*Use the estimates in the mirror*) copia as suas estimativas dos parâmetros acompanhados para o gêmeo, dentro das suas faixas.

Na planta virtual, um bias de sensor fez o TT-101, o transmissor do controlador de temperatura do resfriador final, ler 3 °C a mais. Como o TIC-101 manteve o TT-101 no seu setpoint de 45 °C, o gás saiu do resfriador final a 42 °C enquanto as telas da planta mostravam 45 °C. A reconciliação foi reprovada no teste global, com uma soma de 176.57 contra um limite de 18.31 para 10 graus de liberdade, e apontou o TT-101 como suspeito, com um resíduo normalizado de 13.2 e uma temperatura reconciliada de 42.56 °C. Depois que o bias foi removido, o teste foi aprovado com 1.59.




![A aba Reconciliação (<em>Reconciliation</em>) com um transmissor que lê 3 °C a mais: o teste global é reprovado e o TT-101 é o suspeito.](images/screens_twin/reconciliation.png)

*A aba Reconciliação (<em>Reconciliation</em>) com um transmissor que lê 3 °C a mais: o teste global é reprovado e o TT-101 é o suspeito.*



#### Otimização em tempo real

Logo após uma reconciliação aprovada no teste global, o segundo DWSIM parte do estado estacionário reconciliado e move as tags de decisão para o melhor valor do objetivo dentro das restrições. A aba **Otimização** (*Optimization*) configura isso. **Otimizar após cada reconciliação** (*Optimize after each reconciliation*) ativa a otimização, e **Objetivo** (*Objective*) escolhe entre minimizar e maximizar. Cada termo do objetivo tem um alvo, um nome, as unidades em que o seu valor é lido e um peso. Um alvo é uma tag do mapa, um ponto da planta como `E-101.Duty` ou o id de uma propriedade de um objeto como `E-101.PROP_CL_3`. Sem uma **Expressão do objetivo** (*Objective expression*), o objetivo é a soma ponderada dos termos; com uma expressão, os termos entram nela pelo nome, na linguagem de expressões do bloco Spec. Cada restrição mantém um alvo entre um mínimo e um máximo, e **Manter os transmissores dentro dos seus limites de alarme** (*Keep the transmitters within their alarm limits*) adiciona como restrições os limites de alarme baixo e alto de cada transmissor.

Uma tag de decisão é uma tag com uma regra na aba **Escrita na planta** (*Write-back*), e o mínimo e o máximo da regra são a faixa que o otimizador pode usar. Para o setpoint de um controlador, o otimizador move o que o controlador mantém no modelo (a carga térmica do resfriador, para o setpoint de temperatura do resfriador final), e uma restrição mantém a variável controlada dentro da faixa da regra. Para qualquer outra entrada, como a abertura de uma válvula, o otimizador move a própria entrada. **Tags de decisão no ótimo** (*Decision tags at the optimum*) dá o valor recomendado de cada tag de decisão, e **Objetivo e restrições** (*Objective and constraints*) dá cada termo e cada restrição no ponto reconciliado e no ótimo, com as restrições que limitam o ótimo marcadas como no limite.

Quando o ótimo melhora o objetivo em pelo menos a porcentagem definida (0.5 % por padrão), o gêmeo o coloca na aba Escrita na planta como recomendações de `optimization of HH:mm`, com uma nota que informa o ganho; **Recomendar o ótimo** (*Recommend the optimum*) faz o mesmo manualmente. Um ótimo mais novo substitui as recomendações do anterior que ainda estão aguardando. As recomendações seguem a escrita na planta como qualquer outra: no modo consultivo, uma pessoa aplica cada uma, e o gêmeo leva a planta até ela em rampa, dentro da regra. **Otimizar agora** (*Optimize now*) executa uma reconciliação e, depois dela, a otimização. O gêmeo também registra o ótimo no historiador, em colunas que começam com `opt:`, e um gêmeo executado como serviço o escreve no seu arquivo de status.

Na planta de exemplo, o objetivo era minimizar a carga térmica do resfriador final, com a temperatura do tambor em 48 °C ou abaixo e o setpoint de temperatura do resfriador final como tag de decisão, dentro de uma regra de 40 a 55 °C. O otimizador elevou o setpoint de 45 para 48.89 °C, e a carga térmica caiu de 475.32 para 451.35 kW, 5.04 % a menos, em três iterações e cerca de 3 segundos. A temperatura do tambor, em 48 °C, foi a restrição que limitou o setpoint. Quando um ótimo desse tipo foi aplicado à planta virtual, a carga térmica da planta se estabilizou em 443.67 kW, contra os 444.77 kW que o otimizador havia previsto.




![A aba Otimização (<em>Optimization</em>): o setpoint do resfriador final vai de 45 para 48.89 °C, e o limite de temperatura do tambor o detém.](images/screens_twin/optimization.png)

*A aba Otimização (<em>Optimization</em>): o setpoint do resfriador final vai de 45 para 48.89 °C, e o limite de temperatura do tambor o detém.*



#### Execução como serviço

A aba **Serviço** (*Service*) salva um inicializador (um arquivo .cmd no Windows, um arquivo .sh no Linux e no macOS) que executa a simulação salva como um gêmeo sem janelas, sob um supervisor que o inicia de novo sempre que ele para, após um atraso que cresce quando o gêmeo continua falhando. O serviço se conecta, acompanha a planta, registra, faz previsões e escreve conforme as configurações da simulação. A sua pasta contém um log rotativo, o log do supervisor, um arquivo status.json que o serviço atualiza a cada cinco segundos e o arquivo de parada: quando um arquivo chamado stop aparece ali, o serviço para.

O serviço pode servir telas 3D somente leitura para a sala de controle e uma estação de campo, cada uma na sua própria porta e com a sua própria senha. A aba agrupa as suas configurações em três caixas: **Execução do serviço** (*Running the service*) (se o serviço se conecta e acompanha a planta assim que inicia, a pasta de logs, o tamanho e o número de arquivos de log, e o atraso antes de um reinício), **Telas da sala de controle** (*Screens of the control room*) e **Estação de campo** (*Field station*). Cada uma das duas últimas tem o seu próprio botão **Senha...** (*Password...*), e o texto ao lado do botão informa se uma senha está definida. Uma tela é a janela do DWSIM 3D em outro computador, iniciada com `DWSIM3D.exe -- --view`: ela mostra a planta que o gêmeo acompanha, com os seus rótulos, halos e tendências, e pode olhar, selecionar, abrir tendências e sobrevoar, mas não pode alterar nada. A ligação com as telas e com a estação de campo pode ser criptografada com TLS, com um certificado que o DWSIM cria para si mesmo; uma tela iniciada com `--tls-cert=link.crt` também verifica esse certificado. Um DWSIM em uma mesa pode servir telas sem o serviço, a partir da linha Telas (*Screens*) do painel Configurações (*Settings*) da janela 3D.




![A aba Serviço (<em>Service</em>).](images/screens_twin/service.png)

*A aba Serviço (<em>Service</em>).*



#### O gêmeo na janela 3D

O DWSIM 3D (**CAD \> Designer/Visualizador 3D** (*CAD Tools \> 3D Designer/Viewer*)) mostra a planta que o gêmeo acompanha. Além dos medidores ao vivo, dos rótulos com os valores da planta e do modelo e dos halos, a janela mostra o que o gêmeo conclui, envia o operador de campo aonde uma leitura é necessária, se move ao longo do relógio da planta e mantém à vista a manutenção e os alarmes. Uma faixa de uma linha no topo da janela informa a fonte, o relógio da planta e o quanto o modelo está distante da planta. A seta na extremidade direita da faixa abre as linhas que dizem o que o gêmeo está fazendo, com a reconciliação e o ótimo, e fica vermelha quando a reconciliação suspeita de um transmissor.

**Diagnóstico:** quando a reconciliação é reprovada no teste global, a faixa informa isso em vermelho e nomeia a tag suspeita, e o rótulo e o halo da suspeita ficam vermelhos na planta. **Ir para** (*Go to*) leva a vista até o instrumento. Quando a reconciliação é aprovada e a otimização encontra setpoints melhores, a faixa informa o ganho, e o rótulo de cada tag de decisão mostra para onde ela iria (por exemplo `TIC-101.SP 45.0 to 48.9 C at the optimum`). O rótulo de uma restrição que detém o ótimo informa que ela está **no limite** (*at its limit*).

**Rondas de campo:** quando a reconciliação suspeita de um transmissor, o gêmeo propõe uma ronda: a prancheta da barra inferior fica laranja, e o seu painel diz qual indicador local ler, no mesmo ponto da suspeita, e por quê. **Mostrar** (*Show me*) leva a vista até o indicador, onde há um sinalizador, e um caminho tracejado leva até ele a partir do operador de campo. Quando o operador pressiona **Estou indo** (*I’m going*), o gêmeo marca a ronda como assumida; o operador caminha até o indicador, lê o mostrador, digita o valor e pressiona **Enviar** (*Send*). Se a planta estiver estável, o gêmeo reconcilia imediatamente, e a leitura entra na reconciliação como mais uma medição, com o sigma de um indicador local. O painel então dá o veredito: na planta de exemplo, com o TT-101 lendo 3 °C a mais, a leitura local de 42.6 °C concorda com o valor reconciliado de 42.56 °C, e o gêmeo diz que o TT-101 lê 2.4 °C a mais e deve ser recalibrado ou substituído. A lista **Leituras de campo** (*Field readings*), abaixo das tags medidas da aba Reconciliação, nas duas interfaces, mostra cada leitura, quem a fez e a reconciliação que a usou. A reconciliação usa uma leitura durante 30 minutos depois que ela foi feita; esse tempo e os sigmas estão na seção `Field` do arquivo de configurações do gêmeo.




![A ronda proposta pelo gêmeo na janela 3D, com o veredito sobre o TT-101.](images/screens_twin/twin3d_round.png)

*A ronda proposta pelo gêmeo na janela 3D, com o veredito sobre o TT-101.*



**Barra de tempo:** a barra de tempo, ao lado da barra inferior, move a vista ao longo do relógio da planta. À esquerda do momento atual, os rótulos mostram os valores que a planta e o modelo tinham naquele momento, a partir da memória do espelho ou do historiador, e a faixa informa qual momento é mostrado. À direita, os rótulos mostram a previsão mais recente como um fantasma: cada valor que vai variar mais de 1 % é desenhado em roxo, com o seu valor futuro e o atual. **What-if** mostra da mesma forma o fim do what-if mais recente, e **Ótimo** (*Optimum*) mostra o ótimo da otimização mais recente, com as restrições que o limitam. **Atual** (*Now*) volta à planta ao vivo.




![A previsão como um fantasma: a temperatura do tambor 20 minutos à frente.](images/screens_twin/twin3d_time_ahead.png)

*A previsão como um fantasma: a temperatura do tambor 20 minutos à frente.*



**Notas de manutenção:** para cada parâmetro acompanhado, o gêmeo traça uma reta pela sua saúde (porcentagem do nominal) ao longo dos últimos dias no historiador e calcula quando a reta cruza o limite de limpeza, 70 % do nominal por padrão. Quando o limite está próximo, o equipamento recebe uma ordem de serviço pendurada sobre ele na planta, com a taxa, a data e uma pequena curva da sua saúde. **Notas de manutenção** (*Maintenance notes*) na faixa (**Ordens de serviço** (*Work orders*) quando há alguma) lista cada parâmetro, com as ordens de serviço primeiro, e um clique leva a vista até o equipamento. Quando o historiador ainda não tem histórico suficiente, a nota informa isso. A equipe de manutenção da janela 3D assume uma ordem de serviço do gêmeo antes dos trabalhos aleatórios.




![Uma ordem de serviço do gêmeo no resfriador final.](images/screens_twin/twin3d_maint.png)

*Uma ordem de serviço do gêmeo no resfriador final.*



**Alarmes:** quando entra um alarme muito alto ou muito baixo, a faixa pisca, o alarme desse tipo mais recente fica na faixa e, com **Seguir alarmes HH/LL** (*Follow HH/LL alarms*) marcado, a vista voa até o instrumento e o seleciona. A opção vem ativada por padrão nas telas somente leitura da sala de controle e desativada na janela do fluxograma. Os alarmes que já estavam ativos quando a janela foi aberta não movem a vista.

**Tocha ao vivo:** quando o fluxograma tem uma rede de tubulações com uma Ponta do Flare (*Flare Tip*), o gêmeo desenha a chama da ponta que mais queima, conforme a última resolução da rede a deixou, com a sua radiação, e a desenha de novo quando a liberação de calor muda mais de 10 %, no máximo a cada 30 segundos. Abaixo de 0.5 MW, a ponta queima somente o gás de purga e a janela não desenha uma chama. A faixa informa a liberação de calor e o alvo mais exposto, com a sua radiação.




![A tocha ao vivo da rede de tocha de exemplo.](images/screens_twin/twin3d_flare.png)

*A tocha ao vivo da rede de tocha de exemplo.*



Uma tela da sala de controle pode começar em um equipamento com `DWSIM3D.exe -- --view --focus=E-101`: a vista enquadra esse objeto assim que a cena chega, o que é adequado para uma tela ao lado do equipamento ou para um link a partir de uma ordem de serviço.

#### Exercícios a partir do histórico da planta

Enquanto o modelo acompanha a planta, o gêmeo guarda uma cópia do modelo a cada 15 minutos de tempo da planta, na pasta `snapshots` do historiador, durante 7 dias. **Exercício de treinamento...** (*Training exercise...*) na aba Histórico transforma o período mostrado em um exercício do OTS (*Operator Training*): ele pega a cópia logo antes do período, coloca os controladores de volta nos modos que eles tinham na planta e adiciona um cenário que parte desse estado. O cenário reproduz as entradas da planta (alimentações, válvulas e as outras tags de entrada) e os parâmetros acompanhados como foram registrados, de modo que a falha oculta se desenvolve no exercício como se desenvolveu na planta, e os alarmes do período se tornam objetivos a evitar. Os setpoints, os modos e as saídas dos controladores ficam com o treinando: as alterações que os operadores fizeram na planta vão, em vez disso, para a resposta esperada do cenário, e a descrição, que o instrutor lê, nomeia a falha oculta. Um segundo DWSIM sem janelas monta o arquivo, como na previsão.

Quando o período começa antes da primeira cópia, o exercício começa na primeira cópia. As configurações das cópias estão na seção `Training` do arquivo de configurações do gêmeo (**Exportar...** (*Export...*) e **Importar...** (*Import...*) na primeira aba): `SnapshotMinutes`, `RetentionDays` e `Enabled`.

Na planta de exemplo, a carga térmica do resfriador final caiu para 68 % do nominal na planta virtual. O gêmeo criou um exercício de 19 minutos que parte de uma cópia feita 2 minutos antes da falha e, como a planta não entrou em nenhum alarme nesse período, o cenário não tem objetivos a evitar. Quando o exercício foi executado sem que ninguém mexesse nos controladores, as suas temperaturas ficaram a menos de 3.2 % (RMS) do registro da planta, e as vazões, os níveis e as pressões a menos de 2.5 %.

#### O assistente de IA e o gêmeo

O assistente de IA lê o gêmeo enquanto ele está em execução. Ele lista os maiores resíduos e a qualidade dos dados, explica a saúde dos equipamentos, lê o histórico, executa previsões e what-ifs, reconcilia os dados da planta e nomeia o instrumento a verificar quando o teste global é reprovado, lê o ótimo mais recente, lê os valores em um momento do passado ou da previsão, lista as notas de manutenção e cria um exercício de treinamento a partir de um trecho do histórico. Quando as regras de escrita na planta permitem uma tag, ele deixa uma recomendação com o seu motivo para que uma pessoa a aplique, ou coloca o ótimo na aba Escrita na planta (*Write-back*). Ele nunca confia em um certificado de servidor, nunca arma a escrita na planta e nunca aplica uma escrita.

