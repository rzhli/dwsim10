# Biorreator de Lodo Ativado

#### Tanques e cinética

O bloco contém de um a dez tanques de mistura completa em série. Cada tanque $t$ segue


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


em que o termo de transferência se aplica apenas ao oxigênio. Um tanque é anóxico, aerado com um $K_{L}a$ definido, ou mantido em um set point de oxigênio dissolvido; com um set point, o bloco calcula a transferência que o mantém,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


O reciclo interno leva licor misto do último tanque para um tanque escolhido (o primeiro tanque anóxico de uma estação de remoção de nutrientes), e o lodo de retorno entra no primeiro tanque.

As taxas $r$ vêm do ASM1 (Henze et al. 1987, na forma do BSM1, com os parâmetros do BSM a 15 C ou o conjunto de Henze a 20 C, corrigidos pela lei de temperatura do BSM), ou do ASM2d (Henze et al. 2000, STR 9), com remoção biológica de fósforo e a precipitação de fosfato em hidróxido metálico. O bloco constrói a estequiometria do ASM2d a partir da continuidade de DQO, N, P e carga, por isso um rendimento ou um teor calibrado mantém os balanços fechados, e ele escreve as taxas anóxicas dos organismos acumuladores de fósforo com a função de chaveamento $K_{O}/(K_{O}+S_{O})$, que permanece finita em um tanque anaeróbio. Os nitrificantes podem ser retardados por fenol e sulfeto na entrada por meio de termos de inibição não competitiva ($K_{I}$ 7 mg/L para o fenol, para que 3 mg/L reduzam a nitrificação em 30 % como relata o BREF CWW, e 5 mg S/L para o sulfeto).

#### Decantador

Quando o decantador está incluído, o bloco usa o decantador de dez camadas de Takacs et al. (1991) como no BSM1. A velocidade de sedimentação é


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


e as camadas acima da alimentação carregam o fluxo de clarificação apenas enquanto a camada abaixo contém menos que o limiar $X_{t}$. O bloco suaviza essa mudança em uma faixa de 2 g/m3 e o mínimo de dois fluxos em uma faixa de 0.05 g/(m$^{2}$ d), o que não altera uma camada longe do limiar e evita que as iterações de Newton oscilem. As frações particuladas do lodo de fundo e do efluente mantêm as proporções da alimentação, como no BSM1. A outra opção é um decantador ideal com frações solúveis, particuladas e de descarte definidas.

#### Aeração, energia e emissões

A vazão de ar decorre do oxigênio transferido, da eficiência padrão de transferência de oxigênio por metro de submergência, de $\alpha$, de $\beta$, do fator de incrustação e da temperatura, e a potência do soprador decorre da compressão adiabática até a submergência mais a perda no difusor,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


A porta de potência carrega a potência do soprador mais a energia de bombeamento do BSM. O bloco também dá as energias de aeração e de bombeamento do BSM, o índice de qualidade do efluente, a idade do lodo, a relação A/M e a produção de lodo, e estima os gases de efeito estufa com os fatores Tier 1 do IPCC 2019, que o usuário pode substituir:


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


com $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ para uma estação aeróbia centralizada e $B_{o}=0.25$ kg $\ce{CH4}$/kg DQO.

#### Solução

O estado estacionário vem de uma continuação pseudo-transiente: passos de Euler implícito com um passo de tempo crescente, cada um resolvido por Newton com um jacobiano por diferenças finitas, e uma última solução por Newton das equações estacionárias. Os passos seguem a partida da estação, por isso a solução permanece no ramo com biomassa. Se uma biomassa for lavada no caminho, o bloco a recoloca quando uma semente dela cresceria na solução. O bloco guarda o seu último estado no arquivo, por isso uma solução posterior parte dele.

