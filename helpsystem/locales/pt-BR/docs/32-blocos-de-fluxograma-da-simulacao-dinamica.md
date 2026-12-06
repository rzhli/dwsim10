# Blocos de fluxograma da simulação dinâmica

#### Medidor Analógico

Mostra um medidor analógico no fluxograma. O medidor é associado a uma propriedade de um objeto do fluxograma.

#### Medidor Digital

Mostra um medidor digital no fluxograma. O medidor é associado a uma propriedade de um objeto do fluxograma.

#### Medidor de Nível

Mostra um medidor de nível no fluxograma. O medidor é associado a uma propriedade de um objeto do fluxograma.

#### Controlador PID

Texto introdutório retirado da Wikipédia: <https://en.wikipedia.org/wiki/PID_controller>

##### Introdução

Um controlador proporcional–integral–derivativo (controlador PID ou controlador de três termos) é um mecanismo de malha de controle com realimentação amplamente usado em sistemas de controle industrial e em várias outras aplicações que exigem controle modulado continuamente. Um controlador PID calcula continuamente um valor de erro ${\displaystyle e(t)}$ como a diferença entre um set point desejado (SP) e uma variável de processo medida (PV) e aplica uma correção com base em termos proporcional, integral e derivativo (indicados por P, I e D, respectivamente), daí o nome.

Em termos práticos, ele aplica automaticamente uma correção precisa e rápida a uma função de controle. Um exemplo do dia a dia é o piloto automático de velocidade de um carro: se só fosse aplicada uma potência constante do motor, a subida de uma ladeira reduziria a velocidade. O algoritmo PID do controlador restaura a velocidade medida para a velocidade desejada com atraso e sobressinal mínimos, aumentando a potência fornecida pelo motor.

##### Funcionamento básico

A característica que distingue o controlador PID é a capacidade de usar a influência dos três termos de controle, proporcional, integral e derivativo, sobre a saída do controlador para aplicar um controle preciso e ótimo. O diagrama de blocos em ([1](#fig:dyn1-1)) mostra os princípios de como esses termos são gerados e aplicados. Ele mostra um controlador PID que calcula continuamente um valor de erro $e(t)$ como a diferença entre um set point desejado $\textrm{SP}=r(t)$ e uma variável de processo medida $\textrm{PV}=y(t)$ e aplica uma correção com base em termos proporcional, integral e derivativo. O controlador tenta minimizar o erro ao longo do tempo ajustando uma variável de controle $u(t)$ , como a abertura de uma válvula de controle, para um novo valor determinado por uma soma ponderada dos termos de controle.



<a id="fig:dyn1-1"></a>
![<span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagrama de blocos de um controlador PID em uma malha de realimentação. r(t) é o valor desejado do processo ou set point (SP), e y(t) é o valor medido do processo (PV). (fonte: wikipedia)](images/screens60/PID_en.png)

*Figura 1: <span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagrama de blocos de um controlador PID em uma malha de realimentação. r(t) é o valor desejado do processo ou set point (SP), e y(t) é o valor medido do processo (PV). (fonte: wikipedia)*



Neste modelo:

- O termo **P** é proporcional ao valor atual do erro PV − SP $e(t)$ . Por exemplo, se o erro for grande e positivo, a saída de controle será proporcionalmente grande e positiva, considerando o fator de ganho "K". O uso apenas do controle proporcional resulta em um erro entre o set point e o valor real do processo, porque ele precisa de um erro para gerar a resposta proporcional. Se não houver erro, não haverá resposta corretiva.

- O termo **I** considera os valores passados do erro PV − SP e os integra ao longo do tempo para produzir o termo I. Por exemplo, se houver um erro PV − SP residual após a aplicação do controle proporcional, o termo integral procura eliminar o erro residual acrescentando um efeito de controle devido ao valor acumulado histórico do erro. Quando o erro é eliminado, o termo integral deixa de crescer. Isso faz o efeito proporcional diminuir à medida que o erro diminui, mas essa redução é compensada pelo efeito integral crescente.

- O termo **D** é a melhor estimativa da tendência futura do erro PV − SP, com base na sua taxa de variação atual. Às vezes ele é chamado de "controle antecipatório", porque na prática procura reduzir o efeito do erro SP − PV exercendo uma influência de controle gerada pela taxa de variação do erro. Quanto mais rápida a variação, maior o efeito de controle ou de amortecimento.







Sintonia O equilíbrio desses efeitos é obtido pela sintonia da malha, para produzir a função de controle ótima. As constantes de sintonia são indicadas como "K" e devem ser determinadas para cada aplicação de controle, porque dependem das características de resposta da malha completa externa ao controlador. Elas dependem do comportamento do sensor de medição, do elemento final de controle (como uma válvula de controle), de eventuais atrasos do sinal de controle e do próprio processo. Valores aproximados das constantes normalmente podem ser inseridos inicialmente com base no tipo de aplicação, mas costumam ser refinados, ou sintonizados, na prática, "perturbando" o processo com uma mudança de set point e observando a resposta do sistema.

Ação de controle O modelo matemático e a malha prática acima usam uma ação de controle "direta" para todos os termos, o que significa que um erro positivo crescente resulta em uma saída de controle positiva crescente da soma dos termos para aplicar a correção. No entanto, a saída é chamada de ação "reversa" se for necessário aplicar uma ação corretiva negativa. Por exemplo, se a válvula da malha de vazão tivesse abertura de 100–0% para uma saída de controle de 0–100%, a ação do controlador teria de ser invertida. Alguns esquemas de controle de processo e elementos finais de controle exigem essa ação reversa. Um exemplo seria uma válvula de água de resfriamento, cujo modo à prova de falhas, no caso de perda de sinal, seria a abertura de 100% da válvula; portanto, uma saída de 0% do controlador precisa causar uma abertura de 100% da válvula.

Wind-up integral O wind-up integral, também conhecido como wind-up do integrador ou reset wind-up, refere-se à situação em um controlador PID com realimentação em que ocorre uma grande mudança de set point (digamos, uma mudança positiva) e o termo integral acumula um erro significativo durante a subida (wind-up), o que provoca um sobressinal que continua a aumentar enquanto esse erro acumulado é descarregado (compensado por erros no sentido oposto). O problema específico é o sobressinal excessivo. Esse problema pode ser resolvido quando se impede que o termo integral acumule acima ou abaixo de limites predeterminados (proteção contra wind-up).



##### Forma matemática

A função de controle global


\[
{\displaystyle u(t)=K_{\text{p}}e(t)+K_{\text{i}}\int_{0}^{t}e(t')\,dt'+K_{\text{d}}{\frac{de(t)}{dt}},}
\]


em que ${\displaystyle K_{\text{p}}}$ , ${\displaystyle K_{\text{i}}}$ e ${\displaystyle K_{\text{d}}}$ , todos não negativos, são os coeficientes dos termos proporcional, integral e derivativo, respectivamente (às vezes indicados por P, I e D).

##### Uso seletivo dos termos de controle

Embora um controlador PID tenha três termos de controle, algumas aplicações precisam de apenas um ou dois termos para obter um controle adequado. Isso é feito zerando os parâmetros não usados, e o controlador é chamado de PI, PD, P ou I na ausência das outras ações de controle. Os controladores PI são bastante comuns em aplicações em que a ação derivativa seria sensível ao ruído de medição, mas o termo integral costuma ser necessário para que o sistema atinja o seu valor desejado.

##### Visão geral dos métodos de sintonia

Existem diversos métodos para a sintonia de uma malha PID. Os métodos mais eficazes geralmente envolvem o desenvolvimento de algum tipo de modelo do processo e, em seguida, a escolha de P, I e D com base nos parâmetros do modelo dinâmico. Os métodos de sintonia manual podem ser relativamente demorados, particularmente em sistemas com tempos de malha longos.

A escolha do método depende em grande parte de a malha poder ou não ser retirada de operação para a sintonia, e do tempo de resposta do sistema. Se o sistema puder ser retirado de operação, o melhor método de sintonia frequentemente consiste em submeter o sistema a uma mudança em degrau na entrada, medir a saída em função do tempo e usar essa resposta para determinar os parâmetros de controle.

###### Sintonia manual

Se o sistema precisar permanecer em operação, um método de sintonia consiste em primeiro ajustar os valores de $K_{i}$ e $K_{d}$ em zero. Aumente $K_{p}$ até que a saída da malha oscile; então $K_{p}$ deve ser ajustado para aproximadamente a metade desse valor, para uma resposta do tipo "decaimento de um quarto de amplitude". Em seguida, aumente $K_{i}$ até que qualquer offset seja corrigido em um tempo suficiente para o processo. No entanto, um $K_{i}$ excessivo causa instabilidade. Por fim, aumente $K_{d}$ , se necessário, até que a malha atinja a sua referência com rapidez aceitável após uma perturbação de carga. No entanto, um $K_{d}$ excessivo causa resposta excessiva e sobressinal. Uma sintonia rápida de malha PID geralmente apresenta um leve sobressinal para atingir o setpoint mais rapidamente; no entanto, alguns sistemas não aceitam sobressinal e, nesse caso, é necessário um sistema em malha fechada sobreamortecido, que exige um ajuste de $K_{p}$ significativamente menor que a metade do ajuste de $K_{p}$ que estava causando a oscilação.




![Resumo da sintonia manual de PID.](images/screens60/table2_pid.png)

*Resumo da sintonia manual de PID.*



###### Método de Ziegler–Nichols

Outro método heurístico de sintonia é formalmente conhecido como método de Ziegler–Nichols, introduzido por John G. Ziegler e Nathaniel B. Nichols na década de 1940. Como no método acima, os ganhos $K_{i}$ e $K_{d}$ são primeiro ajustados em zero. O ganho proporcional é aumentado até atingir o ganho último, $K_{u}$ , no qual a saída da malha começa a oscilar de forma constante. $K_{u}$ e o período de oscilação $T_{u}$ são usados para ajustar os ganhos da seguinte forma:




![Sintonia de Ziegler-Nichols.](images/screens60/table1_pid.png)

*Sintonia de Ziegler-Nichols.*



Esses ganhos se aplicam à forma ideal, paralela, do controlador PID. Quando eles são aplicados à forma padrão do PID, somente os parâmetros de tempo integral e derivativo ${\displaystyle T_{i}}$ e $T_{d}$ dependem do período de oscilação $T_{u}$ .

##### Implementação no DWSIM

O modelo de Controlador PID (*PID Controller*) do DWSIM permite configurar $K_{p}$ , $K_{i}$ e $K_{d}$ , definir o tipo de ação (direta ou reversa), definir o valor da Proteção contra Wind-Up integral (*Integral Wind-Up Guard*) e ativar ou desativar o controlador. No modo Painel de Controle (*Control Panel*) (tempo real), se você clicar sobre o ícone do Controlador PID, o DWSIM exibirá um pequeno painel no qual é possível ativá-lo ou desativá-lo, colocá-lo no modo de operação AUTO ou MANUAL e alterar os valores de SP e/ou MV.

###### Formas do PID

O DWSIM suporta duas formas de controlador PID. A forma **Parallel** (paralela, padrão) calcula os três termos de forma independente:



\[
u=K_{p}\,e+K_{i}\int e\,dt+K_{d}\,\frac{de}{dt}+\mathrm{offset}
\]


A forma **ISA/Standard** expressa o controlador em termos do ganho proporcional $K_{p}$ , do tempo integral $T_{i}=K_{p}/K_{i}$ e do tempo derivativo $T_{d}=K_{d}/K_{p}$ :



\[
u=K_{p}\left(\beta\,e+\frac{1}{T_{i}}\int e\,dt+T_{d}\,\frac{de}{dt}\right)+\mathrm{offset}
\]


onde $\beta$ é o peso do setpoint no termo proporcional (veja abaixo).

###### Melhorias no termo derivativo

Duas opções reduzem a sensibilidade a ruído e o chute derivativo (derivative kick) no termo derivativo:

- **Coef. do Filtro Derivativo** (*Derivative Filter Coefficient*) ( $\alpha$ , faixa de 0 a 1): aplica um filtro exponencial de primeira ordem à derivada bruta. $D_{\mathrm{filt}}=\alpha\,D_{\mathrm{filt}}+(1-\alpha)\,D_{\mathrm{raw}}$ . O valor 0 desativa o filtro (padrão).

- **Usar Derivada na PV** (*Derivative on PV*): quando essa opção está ativada, o termo derivativo é calculado a partir da variação da variável de processo, e não da variação do sinal de erro. Isso elimina o chute derivativo quando o setpoint muda abruptamente.

###### Ponderação do setpoint

Dois fatores de ponderação permitem que o controlador responda de forma diferente a mudanças de setpoint e a perturbações de carga:

- **Setpoint Weight P** ( $\beta$ , padrão 1.0): escala a contribuição do setpoint no termo proporcional. Se você reduzir $\beta$ abaixo de 1.0, a resposta inicial a mudanças de setpoint fica mais suave, o que reduz o sobressinal e mantém a rejeição total de perturbações.

- **Setpoint Weight D** ( $\gamma$ , padrão 1.0): escala a contribuição do setpoint no termo derivativo, o que dá um controle adicional sobre a resposta transiente.

###### Transferência sem solavancos (bumpless)

Quando o controlador passa do modo Manual para o modo Automático, o termo integral é recalculado automaticamente para que a saída do controlador seja igual ao valor atual da saída manual no momento da troca. Isso evita saltos bruscos na saída durante as transições de modo.

###### Limites da saída

A saída do controlador pode ser restringida entre valores mínimo e máximo configuráveis. Além disso, a proteção contra wind-up integral limita o termo integral acumulado para evitar sobressinal excessivo após grandes mudanças de setpoint ou erros persistentes.

###### Controle em cascata

O DWSIM suporta controle em cascata pela ligação de dois controladores PID. Defina a propriedade **Mestre da Cascata** (*Cascade Master ID*) do controlador interno (escravo) com o nome do controlador externo (mestre). A saída do controlador mestre passa então a ser o setpoint do controlador escravo a cada passo de tempo. Use a propriedade **Ordem de Execução** (*Execution Order*) para garantir que o controlador mestre seja executado antes do escravo.

###### Controle feedforward

Um caminho de compensação feedforward pode ser adicionado a qualquer controlador PID para melhorar a rejeição de perturbações. Configure as seguintes propriedades:

- **Variável de Perturbação** (*Disturbance Variable*): a perturbação medida (objeto da simulação e propriedade).

- **Ganho Feedforward** (*Feedforward Gain*): o ganho estático que relaciona a variação da perturbação à correção necessária na saída.

- **Tempo de Atraso do FF** (*Feedforward Lag Time*): aplica um filtro de atraso de primeira ordem à medição da perturbação para suavizar a ação feedforward.

A saída feedforward é somada à saída do PID antes que os limites da saída sejam aplicados.




![Parâmetros do Controlador PID (<em>PID Controller</em>).](images/screens60/pid_props.png)

*Parâmetros do Controlador PID (<em>PID Controller</em>).*






![Editor do PID no modo Painel de Controle (<em>Control Panel</em>) (tempo real).](images/screens60/pid_cp.png)

*Editor do PID no modo Painel de Controle (<em>Control Panel</em>) (tempo real).*



#### Controlador MPC

##### Introdução

O Controle Preditivo baseado em Modelo (MPC) é uma estratégia avançada de controle de processos que usa um modelo dinâmico do processo para prever o comportamento futuro e otimizar as ações de controle ao longo de um horizonte de tempo finito. Ao contrário dos controladores PID de malha única, o MPC consegue tratar sistemas com múltiplas entradas e múltiplas saídas (MIMO) com restrições simultâneas nas entradas e nas saídas.

O DWSIM implementa o algoritmo Dynamic Matrix Control (DMC), uma das formulações de MPC mais usadas nas indústrias de processo. O controlador usa modelos de resposta ao degrau para relacionar as variações nas variáveis manipuladas (MVs) aos seus efeitos sobre as variáveis controladas (CVs). As perturbações medidas (DVs) que têm modelos próprios acrescentam uma ação feedforward.

##### Parâmetros de configuração

O controlador MPC tem os seguintes parâmetros principais de sintonia:

- **Horizonte de Predição** (*Prediction Horizon*) ( $P$ ): o número de passos de tempo futuros ao longo dos quais o controlador prevê a saída do processo. Um horizonte mais longo captura uma parte maior da dinâmica do processo, mas aumenta o esforço computacional. Padrão: 30.

- **Horizonte de Controle** (*Control Horizon*) ( $M$ ): o número de movimentos de controle futuros que o otimizador calcula. Depois de $M$ passos, o movimento de controle é mantido constante pelo restante do horizonte de predição. Padrão: 5.

- **Tempo de Amostragem** (*Sample Time*): o intervalo de tempo, em segundos, entre ações de controle consecutivas. Em uma execução dinâmica, o controlador atua em múltiplos inteiros do intervalo de controle do integrador (o passo de integração multiplicado pela taxa de cálculo de controle): o tempo de amostragem é arredondado para o múltiplo mais próximo e, se o tempo de amostragem for menor que um intervalo, o controlador atua a cada intervalo. Os coeficientes de resposta ao degrau são gerados no intervalo efetivamente usado. Padrão: 1.0 s.

- **Peso de Supressão de Movimento** (*Move Suppression Weight*) ( $\lambda$ ): penaliza movimentos de controle grandes para produzir trajetórias de MV mais suaves. Valores maiores dão um controle mais conservador e mais lento. O peso é relativo à média da diagonal de $A^{T}QA$ para cada MV, de modo que ele não tem unidades e mantém o seu significado qualquer que seja o tamanho do ganho do processo. Valores entre 0.1 e 1 servem para a maioria das malhas; $\lambda=0$ dá a resposta mais rápida e é agressivo demais para processos integradores. Padrão: 0.1.

- **Usar Perturbações Medidas** (*Use Measured Disturbances*): liga ou desliga a ação feedforward dos modelos de perturbação. Quando essa opção está desligada, o controlador continua a ler e a registrar as perturbações. Padrão: ligado.

O horizonte de predição multiplicado pelo tempo de amostragem deve cobrir a maior parte da resposta do processo (tempo morto mais três a quatro constantes de tempo). Um horizonte de controle igual a 1 dá uma resposta suave e mais lenta; de 3 a 5 movimentos dão uma resposta mais rápida.

##### Variáveis controladas e manipuladas

Cada variável controlada (CV) é ligada a uma propriedade de um objeto da simulação e pode ser configurada com:

- **Valor Mín./Máx.** (*Min/Max Value*): a faixa de operação desejada para a CV. O controlador conduz a CV em direção ao ponto médio dessa faixa.

- **Peso** (*Weight*): a importância relativa desta CV no objetivo de controle. As CVs com peso maior têm prioridade quando o controlador precisa fazer concessões.

Cada variável manipulada (MV) também é ligada a uma propriedade de um objeto da simulação e pode ser configurada com restrições de mínimo e máximo que limitam a faixa física da MV.

##### Modelos de resposta ao degrau

O controlador MPC requer, para cada par CV-MV, um modelo de resposta ao degrau que descreve como uma mudança em degrau unitário na MV afeta a CV ao longo do tempo. Cada modelo é definido por uma função de transferência de primeira ordem com tempo morto (FOPDT):



\[
G(s)=\frac{K}{\tau\,s+1}\,e^{-\theta\,s}
\]


onde $K$ é o ganho do processo, $\tau$ é a constante de tempo e $\theta$ é o tempo morto. Os coeficientes de resposta ao degrau são gerados automaticamente a partir desses parâmetros por meio de:



\[
y(t)=K\left(1-e^{-(t-\theta)/\tau}\right),\quad t\geq\theta
\]


Para identificar os parâmetros FOPDT de um par CV-MV, faça um teste de degrau: aplique uma pequena mudança em degrau na MV e registre a resposta da CV ao longo do tempo. A partir da curva de resposta, determine o ganho (razão entre a variação da CV em estado estacionário e a variação da MV), a constante de tempo (tempo para atingir 63.2% do valor final depois que a resposta começa) e o tempo morto (atraso inicial antes que a CV comece a responder).

Um nível movido por uma válvula de saída continua a subir ou a descer após um degrau na MV. Para uma CV desse tipo, marque o modelo como **Integrador** (*Integrating*): o ganho passa a ser a inclinação da resposta, em unidades da CV por unidade da MV por segundo (para um nível, menos a variação da vazão de saída por unidade de abertura dividida pela massa específica do líquido e pela área da seção transversal do tanque), a constante de tempo é um atraso opcional antes da rampa, e a resposta ao degrau passa a ser



\[
y(t)=K\left[(t-\theta)-\tau\left(1-e^{-(t-\theta)/\tau}\right)\right],\quad t\geq\theta
\]


O controlador também trata o erro de modelo de uma CV integradora como uma rampa, de modo que o nível retorna ao seu setpoint após uma mudança na vazão de entrada.

##### Lei de controle

A cada passo de controle $k$ , o controlador mantém $\hat{y}(k+i)$ , os valores da CV previstos a partir de todos os movimentos passados das MVs. A predição é deslocada de uma amostra, atualizada com os movimentos das MVs medidos desde o último passo e levada até a medição pelo erro de modelo $d(k)=y(k)-\hat{y}(k)$ . A resposta livre ao longo do horizonte de predição é



\[
\hat{y}^{0}(k+i)=\hat{y}(k+i)+d(k)\quad\left(+\,i\,d(k)\ \text{for an integrating CV}\right),\quad i=1\ldots P
\]


Os $M$ movimentos futuros $\Delta u$ minimizam $\left\Vert r-\hat{y}^{0}-A\Delta u\right\Vert _{Q}^{2}+\Delta u^{T}R\,\Delta u$ , onde $r$ é o setpoint (o meio da faixa da CV), $A$ é a matriz dinâmica construída a partir dos coeficientes de resposta ao degrau ( $A_{ij}=s_{i-j+1}$ para $i\geq j$ , e zero nos demais casos), $Q$ contém os pesos das CVs e $R$ é $\lambda$ vezes a média da diagonal de $A^{T}QA$ :



\[
\Delta u=\left(A^{T}QA+R\right)^{-1}A^{T}Q\left(r-\hat{y}^{0}\right)
\]


Somente o primeiro movimento de cada MV é aplicado, restrito aos limites da MV, e o cálculo é repetido no passo seguinte. Os movimentos feitos pelo operador ou cortados pelos limites entram na predição como foram medidos.

##### Perturbações medidas

Uma perturbação medida (DV) é uma propriedade do fluxograma que o controlador lê e não move, como a vazão de alimentação de um tanque. Quando ela é ligada a uma CV por um modelo de perturbação, atua como feedforward: o controlador move as MVs assim que a perturbação muda, antes que a CV tenha se afastado do seu alvo.

Um modelo de perturbação tem a mesma forma de um modelo de resposta ao degrau, de primeira ordem com tempo morto ou integrador, com o ganho em unidades da CV por unidade da DV (por unidade da DV por segundo, em um modelo integrador). A cada passo de controle, a variação de cada DV desde o último passo, $\Delta v(k)=v(k)-v(k-1)$ , entra na predição da mesma forma que um movimento de MV:



\[
\hat{y}(k+i)\leftarrow\hat{y}(k+i)+s_{i+1}^{d}\,\Delta v(k),\quad i=0,1,\ldots
\]


onde $s^{d}$ são os coeficientes de resposta ao degrau do modelo de perturbação. A perturbação é mantida constante ao longo do horizonte, de modo que a resposta livre carrega todo o efeito previsto das suas variações passadas e o erro de modelo $d(k)$ guarda apenas o que os modelos não explicam. A matriz dinâmica e a lei de controle permanecem como estão, porque uma perturbação não é uma variável de decisão. Um modelo de perturbação integrador torna a sua CV uma CV integradora, com a extrapolação em rampa do erro de modelo. A variação é colocada uma amostra no passado, como um movimento de MV, o que é exato quando o tempo de amostragem é igual ao passo de integração: os eventos de um cronograma dinâmico são aplicados logo após os controladores.

A ação feedforward compensa quando a perturbação chega à CV através de um atraso ou de um tempo morto. Em um nível alimentado diretamente pela vazão de perturbação, a extrapolação em rampa do erro de modelo já percebe a nova inclinação uma amostra após um degrau, e o controlador move a válvula da mesma forma, com ou sem o modelo de perturbação. Com um segundo tanque antes do tanque controlado, com um atraso de cerca de 115 s, o modelo de perturbação reduziu o maior desvio de nível após um degrau na alimentação de 10 para 15 kg/s de 0.027 m para 0.009 m.

Se uma perturbação não tiver modelo, ou se Usar Perturbações Medidas (*Use Measured Disturbances*) estiver desligado, os movimentos ficam exatamente como seriam sem perturbações. Se uma perturbação não puder ser lida (porque o seu objeto foi removido), ela não gera nenhum movimento. O gráfico DV Trends mostra os valores das perturbações registrados a cada passo de controle.

##### Implementação no DWSIM

O Controlador MPC (*MPC Controller*) está disponível na paleta Dynamic Simulation Flowsheet Blocks. Para configurar um controlador MPC:

1.  Adicione as variáveis controladas (CVs) selecionando os objetos da simulação e as suas propriedades. Defina a faixa de operação desejada (mín./máx.) e o peso relativo de cada CV.

2.  Adicione as variáveis manipuladas (MVs) selecionando os objetos da simulação e as propriedades que o controlador vai ajustar. Defina as restrições físicas (mín./máx.) de cada MV.

3.  Adicione um modelo de resposta ao degrau para cada par CV-MV. Informe os parâmetros FOPDT (ganho, constante de tempo, tempo morto) obtidos de testes de degrau ou do conhecimento do processo, e marque o modelo como integrador para um nível ou outra CV que integre a MV. O controlador gera automaticamente os coeficientes discretos de resposta ao degrau.

4.  Opcionalmente, adicione perturbações medidas (DVs) e um modelo de perturbação para cada CV afetada por uma perturbação, com o seu ganho, constante de tempo, tempo morto e a opção de integrador, como nos modelos de resposta ao degrau.

5.  Configure o horizonte de predição, o horizonte de controle, o tempo de amostragem e o peso de supressão de movimento.

O controlador MPC é chamado a cada cálculo de controle do integrador dinâmico e atua no tempo de amostragem. Ele lê os valores atuais das CVs, calcula os movimentos ótimos das MVs com base nos modelos de resposta ao degrau e nos pesos e restrições configurados, e aplica o primeiro movimento de controle à simulação. A propriedade Ordem de Execução (*Execution Order*) determina a sequência em que os controladores são avaliados quando há mais de um no fluxograma. As variáveis, os modelos de resposta ao degrau e de perturbação e a sintonia são salvos com o arquivo da simulação.

#### Controlador Python

O **Controlador Python** (*Python Controller*) é um controlador personalizado do modo dinâmico, no qual a relação entre a Variável de Processo, o Set-Point e a Variável Manipulada (*Manipulated Variable*) é definida por um script IronPython.

Para mais informações, consulte o exemplo *Dynamic Water Tank Level Control with Custom Controller*.




![Exemplo de código do Controlador Python (<em>Python Controller</em>).](images/screens83/v83-5.png)

*Exemplo de código do Controlador Python (<em>Python Controller</em>).*



#### Caixa de Entrada

A Caixa de Entrada (*Input Box*) pode ser associada a uma propriedade de um objeto do fluxograma. Se você clicar na caixa, o DWSIM exibirá um campo de entrada no qual o usuário pode atualizar diretamente o valor da propriedade.

#### Interruptor

O Interruptor (*Switch*) pode ser associado a uma propriedade de um objeto do fluxograma. Quando o valor do interruptor muda, a propriedade associada é alternada entre dois valores predefinidos.

