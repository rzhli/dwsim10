# Pacote de propriedades Ácido Sulfúrico (H2O-H2SO4-SO3)

#### Componentes e modelo {#componentes-e-modelo-.unnumbered}

O fluxograma contém três componentes aparentes: água, ácido sulfúrico e trióxido de enxofre. Um líquido pode ser escrito como $\ce{H2SO4}$ e água ou como água e $\ce{SO3}$, porque o pacote lê apenas as suas unidades de $\ce{H2O}$ e de $\ce{SO3}$. Dentro do líquido, um modelo NRTL químico distribui o ácido em oito espécies verdadeiras: $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$ e $\ce{H2S2O7}$, a última para o óleum. As constantes de equilíbrio e os parâmetros do NRTL foram regredidos com dados abertos: as atividades de Zeleznik \[1\], as pressões parciais de Gmitro e Vermeulen \[2\], os pontos de ebulição de Li et al. \[3\], os calores de diluição do NBS \[4\] e as pressões de vapor do óleum de um boletim de produto \[5\]. Abaixo de 5 mol/kg (cerca de 33 % em massa), a energia de Gibbs de mistura se funde suavemente com o modelo de Pitzer de Sippola \[6\], que traz o termo eletrostático de longo alcance de que o ácido diluído precisa.

#### Vapor {#vapor-.unnumbered}

O vapor é um gás ideal no qual $\ce{H2SO4 <=> H2O + SO3}$ está em equilíbrio, com a constante de Gmitro e Vermeulen \[2\]. Assim, uma corrente somente de água e $\ce{H2SO4}$ coloca $\ce{SO3}$ no seu vapor, como faz o ácido forte. O pacote tem o seu próprio flash, que procura a concentração do líquido e fecha os balanços das unidades de $\ce{H2O}$ e de $\ce{SO3}$. Depois, ele escreve o vapor com os componentes da alimentação, para que o balanço de cada componente feche.

#### Entalpia {#entalpia-.unnumbered}

A entalpia do líquido é a dos seus líquidos puros (água e ácido a 100 % do JANAF \[7\], $\ce{SO3}$ líquido do NBS \[4\]) mais a entalpia de mistura do modelo. A entalpia do vapor é a entalpia de formação do gás reagido mais o seu calor de gás ideal. Ambas são então levadas à referência de gás ideal do DWSIM, de modo que os calores de absorção e de diluição aparecem em todo bloco que usa o pacote. Por exemplo, $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ libera 132.39 kJ/mol, como dão o NBS e o JANAF.

#### Outras propriedades {#outras-propriedades-.unnumbered}

- **Massa específica:** as tabelas de Domke para o ácido e de Knietsch para o óleum.

- **Capacidade calorífica:** a derivada da entalpia.

- **Viscosidade e condutividade térmica:** os métodos básicos do DWSIM, que não são ajustados a dados de ácido.

- **Outros componentes:** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$ e os demais seguem o gás ideal no vapor, e a lei de Henry ou a sua pressão de vapor no líquido.

#### O que esperar {#o-que-esperar-4-.unnumbered}







| Verificação | Pacote | Referência |
|:---|:--:|:--:|
| Azeótropo a 1 atm | 98.5 % em massa, 322 °C | Gmitro e Vermeulen \[2\] |
| Pontos de ebulição, 8.9 e 28.2 % em massa | dentro de 0.4 K | Li et al. \[3\] |
| Calor de dissolução a 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ a 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Capacidade calorífica do ácido a 96 % a 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Ar com 3 % de água sobre ácido a 96 % a 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | abaixo de 50 \[8\] |
| Óleum a 65 % a 30 °C | 199 mm Hg | 186.5 (Miles et al.) \[5\] |
| Óleum a 20 % a 1 atm | ferve a 144 °C | 142 °C \[5\] |



Entre 88 e 96 % em massa e abaixo de 75 °C, a pressão da água fica 1.1 a 1.5 vezes acima da de Zeleznik, porque as fontes discordam nessa região e o modelo segue o lado do azeótropo. Os dados do óleum foram lidos de gráficos, de modo que as pressões do óleum têm uma exatidão de cerca de 20 %.

