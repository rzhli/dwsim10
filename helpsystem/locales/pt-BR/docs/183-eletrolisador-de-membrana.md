# Eletrolisador de Membrana

O Eletrolisador de Membrana (*Membrane Electrolyzer*) é a sala de células de uma planta de cloro-soda por membrana. A salmoura alimenta os compartimentos anódicos, e a soda cáustica diluída (ou a água) alimenta os compartimentos catódicos de todas as células; o bloco devolve o cloro, o hidrogênio, a salmoura empobrecida e a soda cáustica, e escreve a potência CC em uma corrente de energia e o calor a adicionar em outra.

**Corrente:** O fluxo de elétrons é o número de eletrolisadores vezes as células por eletrolisador vezes a área da membrana vezes a densidade de corrente, dividido pela constante de Faraday. Quando a produção de cloro é a carga, o bloco calcula a corrente.

**Balanço material:** No catodo, a água dá hidrogênio e hidróxido. A eficiência de corrente cáustica é a fração da corrente que o Na$^+$ transporta através da membrana, com o número de transporte de água em mols de água por Na$^+$. O hidróxido que volta para o anólito é neutralizado pelo HCl da salmoura e pelo ácido da reação paralela anódica de oxigênio (2 $\ce{H2O}$ = $\ce{O2}$ + 4 $\ce{H+}$ + 4 e$^-$, com uma fração da corrente definida pelo usuário); o que sobra forma clorato até a taxa definida e depois oxigênio. Por isso o oxigênio no cloro é um resultado: 1.7 % vol sem ácido e 0.76 % vol com salmoura acidificada a 96.5 % de eficiência de corrente, dentro das faixas do BREF de 1.5 a 2.0 e de 0.5 a 1.0 % vol.

**Tensão:** O padrão é a reta do fator k $V = U_0 + K j$, com $U_0$ a 90 °C, 32 % de NaOH e 210 g/L de NaCl, corrigida pela variação da tensão reversível em outras condições. O modo detalhado soma a tensão reversível, as sobretensões de Tafel dos dois eletrodos e as quedas ôhmicas da membrana e da estrutura. A tensão reversível usa a tensão padrão do CODATA (2.1883 V a 25 °C) e as atividades do pacote, e inclui o sódio transportado através da membrana, que uma patente chama de potencial de membrana.

**Energia:** Os dois compartimentos saem a uma mesma temperatura. Se o bloco for adiabático, ele calcula a temperatura em que as saídas levam a entalpia de entrada mais a potência CC; com uma temperatura fixa, ele informa o calor a adicionar. Ele informa a tensão termoneutra (gases secos e água líquida), o calor Joule e o calor levado pelo vapor de água dos gases úmidos, e a energia por tonelada de cloro e de NaOH, em CC e em CA.







| Sala de células bipolar da Tabela 2.2 do BREF, 6 kA/m<sup>2</sup>, 90 °C | Bloco | Referência |
|:---|:---|:---|
| tensão da célula | 3.19 V | 3.2 V |
| energia CC | 2500 kWh/t | 2600 kWh/t |
| energia CA (retificador de 97 %) | 2577 kWh/t | 2279 a 3000, mediana 2573 |
| tensão termoneutra, gases secos | 2.36 V | 2.31 V a 25 °C |
| tensão detalhada a 3 kA/m<sup>2</sup> | 2.77 V | 2.70 a 2.77 V (US 8,535,509) |
| soda cáustica, salmoura empobrecida | 32.8 %, 198 g/L | 32 $\pm$ 1 %, 200 a 210 g/L |



