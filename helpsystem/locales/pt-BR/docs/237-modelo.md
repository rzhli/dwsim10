# Modelo

#### Leito agitado

O leito agitado segue o modelo de penetração de Schlünder e Mollekopf \[1\], na forma dada em \[2\]. O calor atravessa duas resistências em série: o contato entre a parede e a primeira camada de partículas, com o coeficiente $h_{ws}$, e a penetração no leito. O agitador mistura o leito após um número de revoluções $N_{mix}$, o número de mistura, por isso o leito permanece em contato com a parede por períodos de



\[
t_{R}=\frac{N_{mix}}{n}
\]


em que $n$ é a rotação do agitador. Em cada período, uma frente de secagem entra no leito a partir da parede. A posição reduzida da frente, $\xi$, vem de



\[
\xi\sqrt{\pi}\,\exp\left(\xi^{2}\right)\left[1+\left(\frac{h_{ws}}{h_{dry}}-1\right)\mathrm{erf}\left(\xi\right)\right]=\left(\frac{h_{ws}}{h_{dry}}-1\right)\frac{c_{p,s}\left(T_{w}-T_{b}\right)}{X\,\lambda}
\]


em que $X$ é o teor de solvente do leito, em kg por kg de sólido seco, $\lambda$ o calor de vaporização, $c_{p,s}$ a capacidade calorífica do sólido, $T_{w}$ a temperatura da parede e $T_{b}$ a temperatura do leito. Os coeficientes são



\[
h_{sb,dry}=\frac{2}{\sqrt{\pi}}\sqrt{\frac{k\,\rho\,c_{p,s}}{t_{R}}}\qquad\frac{1}{h_{dry}}=\frac{1}{h_{ws}}+\frac{1}{h_{sb,dry}}\qquad\frac{1}{h_{wet}}=\frac{1}{h_{ws}}+\frac{\mathrm{erf}\left(\xi\right)}{h_{sb,dry}}
\]


com $k$ a condutividade térmica e $\rho$ a densidade aparente do leito seco. A taxa de secagem por unidade de área aquecida é



\[
N_{v}=\frac{h_{wet}\left(T_{w}-T_{b}\right)\exp\left(-\xi^{2}\right)}{\lambda}
\]


No fim do período, o leito é misturado: o seu teor de solvente cai na quantidade evaporada, e a sua temperatura sobe com a parte do calor que ficou nas partículas secas. Enquanto o leito contém muito líquido, quase todo o calor evapora solvente e o leito permanece perto da temperatura de ebulição. À medida que seca, o leito aquece em direção à temperatura da parede e a taxa cai. O modelo dá a taxa decrescente sem um teor de umidade crítico.

Antes que o líquido ferva, o leito úmido é aquecido da temperatura da alimentação até a temperatura de ebulição com as mesmas duas resistências.

#### Leito em repouso

Em um secador de bandejas, o leito não é misturado. Uma frente de secagem se move da placa aquecida para dentro do leito, e o calor atravessa a resistência de contato e a camada seca atrás da frente:



\[
N_{v}=\frac{T_{w}-T_{s}}{\lambda\left(\dfrac{1}{h_{ws}}+\dfrac{a}{k}\right)}
\]


em que $T_{s}$ é a temperatura de ebulição e $a$ a espessura da camada seca. A frente avança até que o solvente que resta no leito atinja o valor alvo. A profundidade do leito vem do sólido seco da batelada, da densidade aparente e da área aquecida. Neste modo, o vapor tem a composição do líquido na torta.

#### Contato entre a parede e as partículas

O coeficiente de contato segue Schlünder \[3\]. Ele depende do diâmetro da partícula, da condutividade térmica do vapor e da pressão, por meio do livre percurso médio das moléculas de vapor, e cai à medida que o vácuo fica mais profundo. Um valor pode ser informado em seu lugar.

