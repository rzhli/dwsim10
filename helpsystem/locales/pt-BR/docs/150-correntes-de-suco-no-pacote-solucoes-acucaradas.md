# Correntes de suco no pacote Soluções Açucaradas

O suco de laranja não precisa de um pacote próprio. O pacote Soluções Açucaradas (*Sugar Solutions*) reconhece os componentes do suco pelos seus papéis:







| Papel | Componentes | Tratamento |
|:---|:---|:---|
| Ácido cítrico | Citric acid (juice) | sólido dissolvido, termo de Margules com a água |
| Não açúcares do suco | Orange Juice Non-Sugars | sólido dissolvido, termo de Margules com a água |
| Sólidos insolúveis | Orange Pulp Solids | sempre sólido, fora do modelo do líquido |
| Aroma | metanol, acetaldeído, os ésteres, os aldeídos, o linalol e os terpenos, quando o componente tem pressão de vapor | soluto de Henry na água do suco |



A água, os açúcares e o etanol mantêm seus papéis, e o etanol mantém o seu NRTL com a água, por isso os casos de cana e de milho não mudam. O ácido cítrico e os não açúcares contam no Brix.

**Ácido cítrico:** uma constante de Margules com a água, $g/RT = x_w x_c A (x_w + x_c)$ com $A = -3.9624$, ajustada à atividade da água nos 28 pontos de congelamento de Apelblat e Manzurola \[5\], de 0.05 a 4.5 mol/kg. A atividade da água desvia 0.0013 em média e 0.0034 no máximo.

**Não açúcares do suco:** um suco é escrito com os açúcares e o ácido do concentrado de Valência da Flórida de Chen et al. \[6\] como 94 % dos seus sólidos solúveis e 6 % de não açúcares. A constante deles, $A = -0.5587$, é ajustada à elevação do ponto de ebulição do suco de laranja de Moresi e Spinosi \[7\], de 40 a 65 Brix:







| Brix | Pacote  | Moresi e Spinosi \[7\] | Curva de congelamento de Chen \[6\] |
|:----:|:-------:|:----------------------:|:-----------------------------------:|
|  12  | 0.27 °C |        0.37 °C         |               0.30 °C               |
|  40  | 1.51 °C |        1.79 °C         |               1.56 °C               |
|  60  | 4.01 °C |        4.07 °C         |               3.68 °C               |
|  65  | 5.21 °C |        4.90 °C         |               4.61 °C               |



**Componentes do aroma:** os componentes do aroma e o solvente aquoso $S$ (a água e todo sólido dissolvido) formam um único termo de energia de Gibbs em excesso,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


em que $H_{px}$ é a constante de Henry na base de fração molar e $p^*$ é a pressão de vapor do componente. Em diluição infinita em água, a pressão parcial do componente é $x_a H_{px,a}$, qualquer que seja a sua própria pressão de vapor. Em uma fase oleosa ($x_S$ perto de zero), os componentes do aroma se misturam idealmente e rejeitam a água, por isso o d-limoneno e a água se separam em dois líquidos. As constantes de Henry do metanol, do acetato de etila e do butirato de etila são ajustes a coeficientes de atividade em diluição infinita medidos \[8, 9\]; as outras seguem van ’t Hoff a partir dos valores recomendados de Sander \[10\].

Acima de 330 K, as constantes de Henry extrapolam a sua inclinação a 298 K, o que superestima a volatilidade dos álcoois no primeiro efeito de um evaporador em 27 a 51 %. Os blocos informam isso nas suas notas.

Quando uma corrente contém componentes de suco de laranja, o pacote escreve as propriedades de corrente *Orange: ...* após cada cálculo (o Brix do soro, a acidez, a razão Brix/acidez, os sólidos insolúveis, o óleo recuperável, o etanol e a vazão de sólidos solúveis), para que ajustes, especificações e a planilha possam lê-las.

