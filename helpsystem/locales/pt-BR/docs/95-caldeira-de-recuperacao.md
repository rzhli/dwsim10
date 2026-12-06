# Caldeira de Recuperação

O licor preto queima com o ar de combustão: o cloro sai como NaCl, o enxofre que não sai como $\ce{SO2}$ vai para $\ce{Na2S}$ conforme a eficiência de redução e para $\ce{Na2SO4}$, e o restante do sódio forma $\ce{Na2CO3}$. O carbono restante sai como $\ce{CO2}$, e o ar é aquele que dá o $\ce{O2}$ do gás de combustão quando a entrada de ar não está conectada. O balanço de calor segue o método das perdas de calor de Vakkilainen \[17\] e de Tran e Grace \[18\]: calor de reação a partir das entalpias de formação, calores sensíveis do licor, do ar e do gás de combustão, a entalpia do smelt fundido das tabelas NIST-JANAF, e as perdas por radiação e não contabilizadas como fração do calor fornecido. O restante gera vapor a partir da corrente de água de alimentação (pelas tabelas de vapor) até as condições do vapor, e o bloco grava a vazão de água de alimentação. Um tanque de dissolução opcional transforma o smelt e um licor fraco de lavagem em licor verde e vapor de respiro.







| Grandeza                                      | Modelo | Tran e Grace \[18\] |
|:----------------------------------------------|:------:|:-------------------:|
| Vapor a 62 bar e 482 °C, kg/kg de sólidos     |  3.49  |        3.53         |
| Calor para o vapor, kJ/kg de sólidos          |  9913  |       10,010        |
| Smelt, kg/kg de sólidos                       | 0.444  |        0.456        |
| Calor para formar o sulfeto, kJ/kg de sólidos |  1230  |        1330         |



O potássio é contado como sódio, e o vapor de sopragem de fuligem, o carbono não queimado e o reciclo de cinzas não são modelados.

