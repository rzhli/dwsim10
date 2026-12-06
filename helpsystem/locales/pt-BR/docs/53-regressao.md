# Regressão

#### Objetivo

O ajuste minimiza a soma dos quadrados dos desvios ponderados,


\[
F=\sum_{k}\left[w_{k}\,\frac{y_{k}^{\mathrm{calc}}-y_{k}^{\mathrm{meas}}}{y_{\max}}\right]^{2},
\]


onde $y_{\max}$ é o maior valor medido da coluna do ponto. A divisão pelo maior valor da coluna impede que os pontos perto de zero (o primeiro líquido abaixo de um ponto de orvalho, o último gás em solução) dominem. Se a simulação não consegue produzir um valor medido, ele conta como um desvio de 100 %. Um peso igual a zero mostra a grandeza nos resultados sem ajustá-la.

Um novo experimento começa com peso 5 na pressão de saturação e 3 nas massas específicas. A razão gás-óleo em solução, o Bo e o Bt de uma liberação diferencial dependem do óleo residual do último estágio, que o laboratório mede com a menor exatidão; quando o relatório permitir, ajuste o volume de óleo e o gás liberado, referidos ao ponto de bolha, e atribua peso zero a essas três grandezas.

#### Variáveis

Parâmetros de interação do metano (multiplicador):  
é o que mais desloca a pressão de saturação.

Translação de volume das frações pesadas (multiplicador):  
desloca as massas específicas do líquido sem alterar o equilíbrio de fases.

Tc, pc e fator acêntrico das frações pesadas (multiplicadores):  
alteram o equilíbrio e os volumes em conjunto.

Forma da distribuição da fração pesada:  
redistribui a fração pesada entre frações leves e pesadas. Muitas vezes é do que um gás condensado precisa para reproduzir o seu volume de líquido retrógrado.

Massa molar da fração pesada (multiplicador):  
a massa molar medida de um C7+ pode ter um erro de vários por cento, e os limites desta variável devem refletir isso.

Viscosidade (LBC): volume crítico das frações pesadas (multiplicador):  
a variável usual para reproduzir viscosidades medidas com a correlação de Lohrenz-Bray-Clark. Ela altera apenas a viscosidade.

Viscosidade (LBC): coeficientes 2 a 5 (multiplicadores):  
os coeficientes do polinômio da correlação. Eles são fortemente correlacionados entre si e com o volume crítico: use um ou dois.

Viscosidade (estados correspondentes): coeficiente e expoente da massa molar (multiplicadores):  
os dois parâmetros da massa molar da mistura do modelo de Pedersen.

As viscosidades medidas entram no objetivo somente quando uma variável do modelo de viscosidade está sendo ajustada, para que elas não puxem o comportamento de fases. Quando somente variáveis de viscosidade são ajustadas, os demais dados não entram.

A minimização é um método de Levenberg-Marquardt sobre as variáveis escaladas pelos seus limites. Os passos sugeridos ajustam a pressão de saturação com o multiplicador de interação do metano, depois as massas específicas com a translação de volume, depois todas as grandezas com esses dois e Tc, e por último as viscosidades com o volume crítico das frações pesadas (Lohrenz-Bray-Clark) ou o coeficiente da massa molar (estados correspondentes).

#### O que o ajuste informa

Depois de um ajuste, a aba Resumo (*Summary*) lista a sensibilidade dos dados a cada variável e os alertas:

- uma variável que terminou em um dos seus limites;

- uma variável à qual os dados não respondem;

- duas variáveis com correlação acima de 0.95 em valor absoluto: os dados fixam uma combinação das duas, e uma delas deve ficar fora do ajuste.

Ajuste somente as variáveis que os dados pedem. Se a translação de volume e a pressão crítica estiverem ambas livres, por exemplo, os dados de massa específica raramente separam as duas.

