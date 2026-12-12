# Ferramentas de simulação dinâmica

#### Modo Painel de Controle

O modo Painel de Controle (*Control Panel*) torna o fluxograma somente leitura e deve ser usado quando um cronograma está sendo executado no modo de tempo real. Nesse cenário, os valores das variáveis podem ser alterados por meio de caixas de entrada. Você também pode alterar alguns parâmetros do Controlador PID (*PID Controller*) clicando nos ícones dos controladores no fluxograma.




![Um fluxograma em execução no modo dinâmico Painel de Controle (<em>Control Panel</em>) (tempo real).](images/screens60/cpmode.png)

*Um fluxograma em execução no modo dinâmico Painel de Controle (<em>Control Panel</em>) (tempo real).*



#### Sintonia de controladores PID

A ferramenta Sintonia de Controladores PID (*PID Controller Tuning*) pode ser usada para sintonizar os parâmetros (Kp, Ki e Kd) de um ou mais Controladores PID (*PID Controllers*). Ela usa um otimizador numérico (Simplex) para obter os parâmetros PID que minimizam a soma dos quadrados dos erros (PV - SP) ao longo de toda a execução de um cronograma.




![Ferramenta de Sintonia de Controladores PID (<em>PID Controller Tuning Tool</em>)](images/screens60/pidtuning.png)

*Ferramenta de Sintonia de Controladores PID (<em>PID Controller Tuning Tool</em>)*



