# Tutorial básico de simulação dinâmica

#### Introdução

Neste tutorial, vamos aprender a fazer a simulação dinâmica de um tanque de armazenamento de água, adicionando um Controlador PID (*PID Controller*) para manter o nível de líquido dentro do tanque em torno de um valor desejado.

#### Modelo no DWSIM (Interface Clássica)

Crie e configure uma nova simulação. Adicione água (*Water*) como único componente e use o pacote de propriedades Tabelas de Vapor (*Steam Tables*).

##### Construção do modelo

1.  Construa o seu modelo como na figura a seguir:

    


![Modelo do tanque de água](images/screens60/dynmodel1.png)

*Modelo do tanque de água*



2.  Ative o **Modo Dinâmico** (*Dynamic Mode*).

3.  Defina a Pressão (*Pressure*) da corrente de entrada como 130000 Pa e a Vazão Mássica (*Mass Flow*) como 10 kg/s. Na aba Condições da Corrente (*Stream Conditions*), defina Espec. P/F Dinâmica (*Dynamic P/F Spec*) como Vazão (*Flow*).

    


![Propriedades da corrente de entrada.](images/screens60/dynmodel2.png)

*Propriedades da corrente de entrada.*



4.  Defina o Tipo de Cálculo (*Calculation Type*) de V-01 como Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](máx) (IEC 60534) (*Kv\[Cv\](max) (IEC 60534)*) como 100, com Kv selecionado, deixe desmarcada a caixa Usar Relação Abertura (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) (*Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship*) e defina Abertura da Válvula (%) (*Valve Opening (%)*) como 50. A vazão de entrada é fixa, por isso V-01 apenas define a pressão de ms02; se a caixa estiver marcada, a válvula passa metade do seu Kv e o estado estacionário coloca ms02 abaixo da pressão atmosférica (0.78 bar).

5.  Defina o Volume de T-01 como 2 m3 e, no seu painel Propriedades do Modo Dinâmico (*Dynamic Mode Properties*), a Altura (*Height*) como 2 m. Deixe Reset Content desmarcado: cada execução deste tutorial começa a partir do estado armazenado NewState1, que foi gravado enquanto o tanque estava vazio, de modo que o tanque começa vazio todas as vezes.

6.  Defina o Tipo de Cálculo de V-02 como Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](máx) (IEC 60534) como 400, com Kv selecionado, marque Usar Relação Abertura (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) com Tipo de rel. Abertura/Kv\[Cv\] (*Opening/Kv\[Cv\] rel. type*) Linear, e defina Abertura da Válvula (%) como 50.

7.  Defina a Pressão da corrente de saída como 101325 Pa. Defina a sua Espec. P/F Dinâmica como Pressão.

Com as configurações acima, a vazão de água que entra no tanque fica fixa em 10 kg/s. O modelo dinâmico do tanque considera a contribuição da altura de líquido (pressão estática) na pressão da corrente de saída do tanque. Como a pressão da corrente de saída de V-02 é fixa, a vazão de saída real é calculada pela válvula com a abertura atual e as pressões das correntes conectadas. Como resultado, o nível de líquido dentro do tanque varia de acordo com a diferença entre as vazões de entrada e de saída.

##### Simulação dinâmica

1.  Adicione um Medidor de Nível (*Level Gauge*) e associe-o à propriedade de nível de líquido (Liquid Level) do tanque. Defina o seu valor máximo como 3 m.

2.  Clique em Armazenar Atual (*Store Current*) (grupo Estados do Fluxograma (*Flowsheet States*) da barra de ferramentas do fluxograma) e salve o estado atual do fluxograma como **NewState1**.

3.  Vá até o **Gerenciador de Dinâmica** (*Dynamics Manager*) e crie um novo Integrador (*Integrator*) (Int1) com Passo de Integração (ms) (*Integration Step (ms)*) igual a 5000 e Duração (*Duration*) igual a 10 minutos. Adicione primeiro o nível de líquido do tanque e depois as aberturas das duas válvulas como Variáveis Monitoradas (*Monitored Variables*) desse integrador.

4.  Crie um novo Cronograma (*Schedule*) (Sch1), selecione Int1 como o seu Integrador Associado (*Associated Integrator*), deixe Usar o Estado Atual (*Use Current State*) desmarcado e selecione NewState1 como o seu Estado Inicial do Fluxograma (*Initial Flowsheet State*).

5.  Abra o painel Controles do Integrador (*Integrator Controls*), selecione Sch1 na caixa Cronograma e clique em Executar Cronograma (*Run Schedule*). O nível de líquido no tanque sobe rapidamente no início (0.23 m depois de 1 minuto) e se estabiliza em 0.33 metro depois de cerca de 7 minutos, quando a coluna de líquido empurra exatamente 10 kg/s através de V-02.

6.  No painel Controles do Integrador (*Integrator Controls*), clique no botão **Ver Resultados** (*View Results*). Na planilha criada, selecione as colunas A e B (tempo e nível de líquido), clique com o botão direito e selecione Criar um Gráfico XY 2D a partir da Seleção (*Create 2D XY Chart from Selection*). Veja o gráfico gerado.

    


![Nível de líquido em função do tempo.](images/screens60/dynmodel3.png)

*Nível de líquido em função do tempo.*



##### Adição de um controlador PID

1.  Adicione um Controlador PID (*PID Controller*) ao fluxograma e defina a abertura de V-02 como a variável manipulada e o nível de líquido do tanque como a variável controlada. O set point deve ser igual a 1 (m). Defina Kp como 100, Ki e Kd como 0 (um novo controlador começa com Kp 10, Ki 2 e Kd 2) e marque Ação Reversa (*Reverse Acting*). Deixe a Faixa da Variável Manipulada (*Manipulated Variable Span*) da aba Avançado (*Advanced*) em 0: nesse caso, o controlador escala a sua saída pelo set point, de modo que, com um set point de 1 m, a abertura da válvula é 1 % mais Kp % por metro de erro de nível (Kp 100 abre V-02 em 100 % por metro).

2.  Adicione um novo Gráfico (*Chart*) ao fluxograma e associe-o ao item Histórico (*History*) do PID.

3.  Abra o painel Controles do Integrador e execute Sch1 novamente. V-02 fica fechada enquanto o tanque enche, e o nível de líquido se estabiliza em torno de 1.25 metro depois de 3 minutos, com V-02 cerca de 26 % aberta. Com ação apenas proporcional, o controlador precisa de um erro permanente para manter a válvula aberta: esse é o offset do controle proporcional.

4.  Agora defina o Ki do controlador como 10 e execute Sch1 novamente. A ação integral remove o offset: o nível de líquido sobe até cerca de 1.6 metro, oscila em torno do set point enquanto V-02 se move entre fechada e totalmente aberta, e se estabiliza em 1.0 metro depois de cerca de 8 minutos, com V-02 cerca de 29 % aberta.

    


![Nível de líquido em função do tempo com o controlador ativo.](images/screens60/dynmodel4.png)

*Nível de líquido em função do tempo com o controlador ativo.*



##### Sintonia de controladores PID

1.  Abra a Ferramenta de Sintonia de Controladores PID (*PID Controller Tuning Tool*) (Sintonia de Controladores PID (*PID Controller Tuning*) no menu Dinâmica (*Dynamics*)), selecione Sch1 em Cronograma (*Schedule*), marque o controlador adicionado à simulação em Controladores (*Controllers*), deixe Máx. de Iterações (*Max Iterations*) em 30 e clique em Iniciar Sintonia (*Start Tuning*). A ferramenta restaura o estado inicial do cronograma e executa o cronograma uma vez por iteração, buscando os valores de Kp, Ki e Kd com o menor erro total, e então grava os melhores ganhos no controlador. Quando parte de Kp 100, Ki 10 e Kd 0, ela termina perto de Kp 159, Ki 5.6 e Kd 15.8, e o erro total cai de 21.4 para 15.5. A busca não tem uma parte aleatória: os mesmos ganhos iniciais dão o mesmo resultado, e outros ganhos iniciais dão um resultado diferente, mas semelhante.

    


![Ferramenta de sintonia de controladores PID.](images/screens60/dynmodel5.png)

*Ferramenta de sintonia de controladores PID.*



2.  Abra o painel Controles do Integrador (*Integrator Controls*) e execute a simulação dinâmica. O nível de líquido atinge um pico perto de 1.5 metro cerca de 2.5 minutos após o início da execução e se estabiliza em 1 metro depois de 4 a 5 minutos. Observe que ainda há um sobressinal muito alto no nível de líquido, mesmo depois da sintonia do PID. A causa é o termo integral: com os limites de saída padrão (-1000 e 1000), o controlador nunca vê V-02 saturar, então, enquanto o tanque enche, a integral desce até o seu limite de Proteção contra Wind-Up (*Wind-Up Guard*) e mantém V-02 fechada até que o nível esteja bem acima do set point. Talvez você possa tentar sintonizá-lo novamente com valores iniciais diferentes de Kp, Ki e Kd e/ou aumentar o número de execuções do otimizador. Se você definir Saída Mín. (Absoluta) (*Min. Ouput (Absolute)*) e Saída Máx. (Absoluta) (*Max Output (Absolute)*) como 0 e 100, a faixa de abertura da válvula, o wind-up deixa de ocorrer: com os mesmos ganhos sintonizados, o nível atinge um pico de cerca de 1.14 metro e se estabiliza depois de 3 minutos.

    


![Nível de líquido em função do tempo com o controlador ativo.](images/screens60/dynmodel6.png)

*Nível de líquido em função do tempo com o controlador ativo.*



#### Modo de tempo real

1.  Mude o fluxograma para o **Modo Painel de Controle** (*Control Panel Mode*). Ele deve ficar escuro e somente leitura, ou seja, você não pode arrastar nem adicionar novos objetos.

2.  Execute a simulação dinâmica em modo de tempo real clicando no botão Tempo Real (*Real-Time*) (relógio) do painel Controles do Integrador (*Integrator Controls*). Uma execução em tempo real começa a partir do estado inicial do cronograma, de modo que o tanque volta a encher a partir de vazio, e avança um segundo de tempo de processo por segundo.

3.  Depois de algum tempo, clique no Controlador PID (*PID Controller*) e defina o valor de SP como 1.7 (m). Observe como o sistema reage a essa mudança: V-02 fecha, o nível ultrapassa o alvo até cerca de 2.1 metros, acima da altura de 2 m do tanque (o tanque grava um aviso no registro, porque este modelo não tem transbordamento), e se estabiliza em 1.7 metro cerca de 3 minutos depois da mudança, com V-02 cerca de 22 % aberta.

    


![Modo Painel de Controle com mudanças nos parâmetros do PID.](images/screens60/dynmodel7.png)

*Modo Painel de Controle com mudanças nos parâmetros do PID.*



4.  Lembre-se de que, depois de cada execução do integrador, você pode clicar em **Ver Resultados** (*View Results*) e inspecionar os valores das variáveis monitoradas nessa execução.

