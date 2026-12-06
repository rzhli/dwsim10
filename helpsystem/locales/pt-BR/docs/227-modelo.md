# Modelo

#### Congelamento

O produto de um frasco é tratado como um único corpo concentrado que troca calor com a prateleira, com o coeficiente de transferência de calor do congelamento e a área externa do frasco. A prateleira vai da temperatura da alimentação até a temperatura da prateleira no congelamento com a taxa de rampa e se mantém pelo tempo de patamar. O produto resfria como líquido até a temperatura de nucleação, onde o super-resfriamento é liberado como gelo. Depois ele congela na temperatura de congelamento e resfria como sólido. O bloco avisa quando o produto não está completamente congelado no fim da etapa.

#### Secagem primária

O gelo sublima em uma frente que se move do topo da torta até o fundo do frasco. A cada instante, o calor que chega à frente é igual ao calor levado pelo vapor que sai dela \[1\]:



\[
\frac{T_{sh}-T_{sub}}{\dfrac{1}{K_{v}A_{v}}+\dfrac{L_{f}}{k_{ice}A_{p}}}=\Delta H_{s}\,\frac{A_{p}\left(P_{ice}\left(T_{sub}\right)-P_{ch}\right)}{R_{p}}
\]


em que $T_{sh}$ é a temperatura da prateleira, $T_{sub}$ a temperatura da frente, $A_{v}$ e $A_{p}$ as áreas externa e interna do frasco, $L_{f}$ a espessura da camada congelada que ainda está no frasco, $k_{ice}$ a condutividade térmica do gelo, $\Delta H_{s}$ o calor de sublimação, $P_{ice}$ a pressão de vapor do gelo e $P_{ch}$ a pressão da câmara. O coeficiente de transferência de calor do frasco depende da pressão da câmara, e a resistência da camada seca depende da sua espessura $L_{d}$:



\[
K_{v}=K_{C}+\frac{K_{P}\,P_{ch}}{1+K_{D}\,P_{ch}}\qquad R_{p}=R_{0}+\frac{A_{1}\,L_{d}}{1+A_{2}\,L_{d}}
\]


A equação é resolvida para $T_{sub}$, e a frente avança com a taxa de sublimação até que o gelo acabe. A temperatura no fundo do frasco, o ponto mais quente do produto, é comparada com a temperatura de colapso da formulação. A pressão de vapor e o calor de sublimação do gelo vêm das correlações de Murphy e Koop \[2\].

A espessura da camada congelada vem dos volumes do gelo e dos solutos no frasco, com a densidade da alimentação obtida do pacote de propriedades.

#### Secagem secundária

A água que fica ligada ao sólido após a secagem primária sai por dessorção. O produto segue a temperatura da prateleira, e a umidade $w$, em kg de água por kg de sólido seco, cai a uma taxa proporcional à sua distância da umidade de equilíbrio:



\[
\frac{dw}{dt}=-k\left(T\right)\left(w-w_{eq}\right)\qquad k\left(T\right)=k_{ref}\exp\left[-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{T_{ref}}\right)\right]
\]


A etapa termina quando a umidade atinge o valor alvo.

