# Evaporador TASTE (*TASTE Evaporator*)

O bloco é o evaporador TASTE (*thermally accelerated short time evaporator*) de uma planta de suco: de 2 a 7 efeitos de filme descendente em série com alimentação direta. O suco e o calor do vapor (uma corrente de energia) entram; o concentrado, o condensado do primeiro efeito (o condensado de essência) e o condensado dos outros efeitos saem.

- **Efeitos:** cada efeito opera na pressão de saturação da temperatura do seu vapor (por padrão, os 190, 175, 150, 130 e 110 °F do balanço do DOE \[12\]). O suco ferve acima dela pela elevação do ponto de ebulição do pacote, porque cada efeito é um flash do suco nessa pressão com a sua entalpia.

- **Pré-aquecedores:** do último efeito ao segundo, o pré-aquecedor de cada efeito usa o vapor que aquece esse efeito e leva o suco até a temperatura desse vapor menos a aproximação (10 °F).

- **Pasteurização:** vapor direto aquece o suco até a temperatura de pasteurização (96 °C por padrão; 95 a 98 °C por 10 a 30 s \[11\]) antes do primeiro efeito, onde o suco sofre flash.

- **Calor de cada efeito:** o primeiro efeito recebe o vapor direto; cada efeito seguinte recebe o vapor do efeito anterior, menos o que o seu pré-aquecedor usa e a perda de calor (2 % por padrão).

- **Flash do condensado:** o condensado de cada calandra escoa para a próxima calandra e sofre flash na sua pressão mais baixa, por isso o seu calor sensível se soma ao vapor de aquecimento, como no balanço do DOE.

- **Vapor:** o bloco resolve o vapor do primeiro efeito para obter o Brix do concentrado.

- **Áreas:** a área de cada efeito é o seu calor dividido por $U \Delta T$, com $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K) ajustado ao evaporador piloto de filme descendente de Prost et al. \[13\] até 36 Brix, vezes um fator de U.

#### Resultados {#resultados-26-.unnumbered}

O bloco informa o vapor, a economia de vapor, a carga térmica do condensador, a perda de calor, o calor do flash do condensado, a carga térmica dos pré-aquecedores, a parcela do etanol da alimentação no condensado de essência e, para cada efeito, a temperatura do suco, o Brix, a evaporação, o calor e a área. Ele avisa quando o primeiro efeito ferve acima do limite de 330 K das constantes de Henry, quando a pasteurização está fora de 95 a 98 °C ou de 10 a 30 s, e quando U extrapola o ajuste acima de 36 Brix.

No balanço de cinco efeitos do relatório do DOE \[12\] (48,872 lb/h de suco a 11.74 Brix até 65 Brix, vapor a 212 °F), sem perda de calor nem pasteurização, como no balanço:







| Grandeza | Bloco | DOE \[12\] |
|:---|:---|:---|
| Água evaporada, lb/h | ,975 | ,047 |
| Vapor, lb/h |  |  |
| Economia de vapor |  |  |
| Evaporação dos efeitos 1 a 5, lb/h | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Elevação do ponto de ebulição do último efeito | K | K a 60+ Brix |



Com 6 e 7 efeitos, a economia é de 5.20 e 6.01, contra 5.3 e 5.7 a 6 nas plantas.

