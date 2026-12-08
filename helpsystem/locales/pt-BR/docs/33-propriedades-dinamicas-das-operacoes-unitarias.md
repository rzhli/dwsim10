# Propriedades dinâmicas das operações unitárias

Além dos blocos dedicados de simulação dinâmica (medidores, controladores), muitas operações unitárias padrão expõem propriedades dinâmicas avançadas quando o fluxograma é executado no modo dinâmico. Essas propriedades controlam fenômenos físicos como a massa térmica da parede, a troca de calor com o ambiente, a inércia rotacional e a incrustação. Esta seção descreve os recursos dinâmicos disponíveis para cada categoria de operação unitária.

#### Tanque

O Tanque (*Tank*) agora suporta um balanço de energia rigoroso com perda de calor para o ambiente e um modo de tanque fechado com acompanhamento da pressão do espaço de vapor. As seguintes propriedades dinâmicas estão disponíveis:

- **Closed Tank**: quando essa opção está ativada, o tanque é modelado como um vaso selado. A pressão é calculada pelo flash volume-temperatura do conteúdo acumulado, em vez de ser fixada na pressão atmosférica.

- **Temperatura ambiente** (*Ambient Temperature*) e **Ambient UA Product**: quando UA \> 0, a troca de calor com a vizinhança é calculada como $Q_{amb}=UA\,(T_{amb}-T_{fluid})$ e somada ao balanço de energia a cada passo de tempo.

- **Pressão de Operação** (*Operating Pressure*): informa a pressão interna atual (somente leitura no modo de tanque aberto; calculada por flash no modo de tanque fechado).

#### Vaso (separador)

O modelo dinâmico do Vaso foi corrigido para usar a corrente de acumulação (em vez da corrente misturada) nos cálculos da fração de líquido e da vazão mássica, o que garante um acompanhamento consistente das fases durante os transientes. A EDO da temperatura da parede agora inclui o passo de tempo correto e a massa térmica da parede no denominador.

#### Aquecedor e resfriador

O Aquecedor (*Heater*) e o Resfriador (*Cooler*) compartilham o mesmo conjunto de recursos dinâmicos:

- **Wall Thermal Mass** (J/K): quando essa propriedade recebe um valor maior que zero, a fonte de calor deixa de transferir energia diretamente para o fluido. Em vez disso, a fonte aquece a parede, e a parede troca calor com o fluido por meio de um acoplamento UA interno, o que introduz um atraso térmico realista.

- **Temperatura da parede** (*Wall Temperature*) (K): a temperatura atual da parede, atualizada a cada passo de tempo pela EDO $\frac{dT_{wall}}{dt}=\frac{Q_{source}+Q_{amb}-Q_{fluid}}{M_{wall}\,c_{p,wall}}$ .

- **Temperatura ambiente** (*Ambient Temperature*) e **Ambient UA Product**: troca de calor com o ambiente, idêntica à do modelo do Tanque.

#### Válvula {#sec:valve-dynamics}

A Válvula (*Valve*) agora modela a dinâmica do atuador e a detecção de cavitação:

- **Actuator Time Constant** (s): substitui a fila discreta de atraso por um atraso de primeira ordem. A abertura real se move em direção ao alvo de acordo com $OP(t+\Delta t)=OP+\left(OP_{target}-OP\right)\left(1-e^{-\Delta t/\tau}\right)$ .

- **Opening Setpoint** (%): a abertura-alvo da válvula para o atraso do atuador.

- **Liquid Pressure Recovery Factor** ( $F_{L}$ ): usado na detecção de cavitação de acordo com a IEC 60534.

- **Cavitation Alarm**: recebe o valor True quando a queda de pressão excede $F_{L}^{2}(P_{1}-P_{v})$ .

Quando a corrente que entra em uma válvula ou sai dela mantém a sua vazão no modo dinâmico, a válvula calcula a pressão do seu outro lado. Se a opção **Modo dinâmico: resolver vazões especificadas com a equação completa da válvula** (*Dynamic mode: solve flow specs with the full valve equation*) estiver ligada, a válvula encontra essa pressão invertendo a mesma equação que usa quando as duas pressões são conhecidas, incluindo os limites de escoamento crítico da IEC 60534. Se a corrente de saída pedir mais vazão do que a válvula deixa passar quando o escoamento é crítico, a execução para com uma mensagem que informa a maior vazão que a válvula consegue passar. Se a opção estiver desligada, a válvula usa as formas simplificadas das versões anteriores, que não consideram o escoamento crítico. As válvulas novas e as válvulas que o Assistente de Dinâmica (*Dynamics Wizard*) dimensiona têm a opção ligada. Quando um arquivo salvo por uma versão anterior é aberto, as suas válvulas mantêm a opção desligada, para que o arquivo dê os mesmos resultados de antes. A opção fica no editor da válvula e é habilitada nos modos de cálculo Kv e Cv.

Em estado estacionário, quando uma válvula no modo Kv ou Cv atinge o limite de escoamento crítico, a pressão de saída que ela calcula é a pressão em que o escoamento se torna crítico, e o DWSIM mostra um aviso, porque uma pressão menor a jusante passa a mesma vazão.

#### Trocador de calor

O Trocador de Calor (*Heat Exchanger*) dinâmico acrescenta o crescimento da incrustação e a massa térmica da parede:

- **Fouling Rate**: taxa de crescimento linear da resistência de incrustação (m2.K/kW por segundo). A resistência de incrustação atual aumenta a cada passo: $R_{f}(t)=R_{f}(t-\Delta t)+\dot{R}_{f}\,\Delta t$ . O coeficiente global efetivo passa a ser $U_{eff}=1/(1/U_{clean}+R_{f})$ .

- **Wall Thermal Mass** (J/K) e **Temperatura da parede** (*Wall Temperature*) (K): quando a massa térmica da parede é \> 0, a transferência de calor é dividida em duas resistências (do fluido quente para a parede e da parede para o fluido frio), e a temperatura da parede evolui dinamicamente entre os dois fluidos.

#### Bomba, compressor e expansor

Essas três operações unitárias de equipamentos rotativos, que antes apenas delegavam o cálculo ao estado estacionário no modo dinâmico, agora têm modelos dinâmicos completos, com acúmulo de material, acompanhamento da pressão e inércia rotacional:

- **Volume**: volume interno da carcaça, usado para a corrente de acumulação e para o flash pressão-volume.

- **Rotational Inertia** ( $J$ , kg.m2): momento de inércia do conjunto rotativo (motor/gerador + impelidor/rotor). Quando é \> 0, a velocidade varia em rampa até o alvo de acordo com $J\,d\omega/dt=\pm\tau_{motor}$ , em vez de mudar instantaneamente.

- **Current Speed** e **Target Speed** (RPM): velocidade de rotação atual e de setpoint.

- **Motor Torque** / **Generator Torque** (N.m): torque de acionamento ou de frenagem disponível.

- **Surge Flow Fraction** e **Surge Alarm** (somente no compressor): quando a vazão volumétrica cai abaixo da fração especificada da vazão de projeto, o alarme de surge recebe o valor True.

#### Coluna de destilação rigorosa

O modelo dinâmico rigoroso da coluna inclui os seguintes recursos novos:

- **Souders-Brown Coefficient** ( $C_{SB}$ , m/s): quando é \> 0, ativa as verificações de inundação e de gotejamento em cada prato a cada passo de tempo. A inundação é detectada quando a velocidade do vapor excede $v_{flood}=C_{SB}\sqrt{(\rho_{L}-\rho_{V})/\rho_{V}}$ ; o gotejamento é detectado quando ela cai abaixo de 10% da velocidade de inundação.

- **Flooding Alarm** e **Weeping Alarm**: indicadores booleanos ativados quando algum estágio excede o respectivo limite.

- **Apply Murphree Efficiency**: quando essa opção está ativada, a Eficiência de Murphree (*Murphree Efficiency*) de estágio de cada prato é aplicada à vazão de vapor no modo dinâmico, o que reduz proporcionalmente a transferência de massa efetiva.

- **Time Step Discretization**: número de subpassos internos por passo de integração, o que permite uma resolução mais fina para a dinâmica rígida (stiff) da coluna.

#### Coluna de destilação shortcut

A Coluna Shortcut (*Shortcut Column*) agora suporta o modo dinâmico, com volumes de acúmulo separados para o condensador e o refervedor. O cálculo de estado estacionário de Fenske-Underwood-Gilliland é usado na inicialização; nos passos de tempo seguintes, os inventários do condensador e do refervedor são acompanhados de forma independente, com troca de vapor (para cima) e de líquido de refluxo (para baixo) a cada passo. Propriedades dinâmicas disponíveis:

- **Condenser Volume** e **Reboiler Volume** (m3): volumes de retenção de líquido do tambor de refluxo e do fundo do refervedor.

- **Condenser UA** e **Reboiler UA** (W/K): capacidade de transferência de calor de cada trocador de calor.

#### Filtro

O Filtro (*Filter*) agora suporta o crescimento dinâmico da torta e ciclos periódicos de retrolavagem:

- **Cake Mass** (kg): massa de torta acumulada, que cresce a cada passo como $\Delta m_{cake}=W_{solids}\,\eta\,\Delta t$ , onde $\eta$ é a eficiência de separação.

- **Backwash Interval** e **Backwash Duration** (s): quando o intervalo é \> 0, o filtro alterna entre filtração e retrolavagem. Durante a retrolavagem, a torta é removida e a vazão de filtrado é interrompida.

A vazão de filtrado é calculada pela lei de Darcy, usando a massa atual da torta, a resistência específica da torta e a resistência do meio filtrante.

#### Separador de componentes

O Separador de Componentes (*Component Separator*) agora suporta o modo dinâmico com retenção interna. O material se acumula em um volume especificado pela propriedade **Volume**, e as frações de separação dos componentes são aplicadas ao conteúdo acumulado a cada passo de tempo.

#### Separador de sólidos

O Separador de Sólidos (*Solids Separator*) agora suporta o modo dinâmico com retenção de sólidos e descarga em batelada:

- **Solids Holdup** (kg): massa atual de sólidos acumulados, que cresce de acordo com a eficiência de separação configurada.

- **Maximum Solids Holdup** (kg): quando é \> 0, os sólidos se acumulam até que o máximo seja atingido; então uma descarga em batelada é disparada e a retenção volta a zero. Quando é definido como 0, a descarga é contínua.

