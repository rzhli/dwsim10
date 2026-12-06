# Viscosidade

#### Lohrenz-Bray-Clark

A viscosidade $\mu$ de uma fase é a viscosidade $\mu^{*}$ do gás diluído, obtida pela correlação de Stiel e Thodos com a regra de mistura de Herning e Zipperer, mais um termo na densidade reduzida $\rho_{r}=\sum x_{i}v_{ci}/v$:


\[
\left[\left(\mu-\mu^{*}\right)\xi+10^{-4}\right]^{1/4}=a_{1}+a_{2}\rho_{r}+a_{3}\rho_{r}^{2}+a_{4}\rho_{r}^{3}+a_{5}\rho_{r}^{4},
\]


com $\xi=T_{c}^{1/6}M^{-1/2}p_{c}^{-2/3}$ da mistura e os coeficientes 0.1023, 0.023364, 0.058533, $-$<!-- -->0.040758 e 0.0093324. A mesma expressão serve para gás e líquido. O resultado depende da quarta potência de um polinômio na densidade, portanto é sensível aos volumes críticos: o volume crítico das frações pesadas é a variável natural para ajustar, e um ajuste o mantém separado do volume crítico que os parâmetros de interação usam.

#### Estados correspondentes

O modelo de Pedersen e Fredenslund usa a viscosidade do metano, o fluido de referência, a uma temperatura e uma pressão correspondentes:


\[
\mu(T,p)=\left(\frac{T_{c,mix}}{T_{c0}}\right)^{-1/6}\left(\frac{p_{c,mix}}{p_{c0}}\right)^{2/3}\left(\frac{M_{mix}}{M_{0}}\right)^{1/2}\frac{\alpha_{mix}}{\alpha_{0}}\,\mu_{0}\!\left(T_{0},p_{0}\right),
\]




\[
T_{0}=T\,\frac{T_{c0}\,\alpha_{0}}{T_{c,mix}\,\alpha_{mix}},\qquad p_{0}=p\,\frac{p_{c0}\,\alpha_{0}}{p_{c,mix}\,\alpha_{mix}},
\]


onde o subscrito 0 é o metano, as propriedades pseudocríticas vêm das regras de mistura dos autores, e a massa molar da mistura pondera os componentes pesados pelas médias mássica e numérica $M_{w}$ e $M_{n}$:


\[
M_{mix}=1.304\times10^{-4}\left(M_{w}^{2.303}-M_{n}^{2.303}\right)+M_{n}.
\]


O coeficiente de acoplamento é $\alpha=1+7.378\times10^{-3}\rho_{r}^{1.847}M^{0.5173}$, com $\rho_{r}$ a densidade reduzida do metano no estado correspondente. A viscosidade do metano é a correlação de Hanley, Haynes e McCarty, com o termo de baixa temperatura de Pedersen e Fredenslund, e sua densidade é a equação de 32 termos de McCarty. O coeficiente $1.304\times10^{-4}$ e o expoente 2.303 são as variáveis de ajuste.

O modelo geralmente precisa de menos ajuste que a correlação de Lohrenz-Bray-Clark para óleos. Para óleos pesados, o estado correspondente do metano fica abaixo de seu ponto de congelamento, e o resultado é então uma extrapolação.

