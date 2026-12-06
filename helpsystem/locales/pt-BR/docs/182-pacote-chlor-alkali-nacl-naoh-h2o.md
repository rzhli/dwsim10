# Pacote Chlor-Alkali (NaCl-NaOH-H2O)

#### Líquido

Água, hidróxido de sódio e cloreto de sódio formam o líquido. A atividade da água e a solubilidade da halita vêm do modelo de Pitzer de Lach et al. (2015), que inclui o par iônico $\ce{NaOH^0}$ e vale de 0 a 250 °C para o NaOH e até 150 °C para as misturas NaOH-NaCl. Os coeficientes de atividade e a atividade da água são derivadas de uma única energia de Gibbs em excesso, por isso concordam entre si. Quando o cloreto de sódio passa da saturação, o excesso vai para a fase sólida como halita: o flash move a quantidade de halita que deixa o líquido saturado.

Os outros sais e solutos (clorato, sulfato, carbonato, sulfito, hipoclorito, ácido hipocloroso, HCl, os cloretos de cálcio e de magnésio) permanecem dissolvidos e não vaporizam. Calcita, barita, witherita, gipsita, anidrita, fluorita e hidróxido de magnésio permanecem sólidos. O cloro se dissolve pela lei de Henry com a constante do NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) a 25 °C e -23.4 kJ/mol), e os outros gases seguem as constantes de Henry do DWSIM ou a sua pressão de vapor.

O pacote UNIQUAC Estendido (*Extended UNIQUAC*) existente foi testado primeiro. Ele reproduz a salmoura de NaCl, mas não reproduz a soda cáustica concentrada: o NaOH a 50 % ferve 5.6 K abaixo do valor real, o seu calor de diluição sai 60 % abaixo, e o coeficiente de atividade médio a 20 mol/kg sai 46 % abaixo. Por isso o novo pacote usa o modelo de Lach.

#### Entalpia

Lach et al. ajustaram apenas atividades da água, e as capacidades caloríficas do seu modelo de 40 a 50 % de NaOH são erráticas. Por isso o pacote constrói a entalpia do líquido a partir de dados: a entalpia de formação do NaOH e do NaCl dissolvidos em $n$ mol de água a 25 °C (NBS 1982), mais o calor sensível a composição constante, a partir dos calores específicos de um manual de soda cáustica (0 a 50 % de NaOH, 16 a 149 °C) e das entalpias específicas de soluções de NaCl de Pitzer, Peiper e Busey (1984, 0 a 6 mol/kg, 0 a 170 °C). Ele subtrai a entalpia de formação que o DWSIM tem para cada componente, como fazem os pacotes de ácido sulfúrico e fosfórico, para que os calores de solução, de diluição e de vaporização sejam obtidos e para que um reator ou o eletrolisador que soma o calor de reação a partir dessas entalpias de formação obtenha o calor verdadeiro. A halita obtém a sua entalpia de cristal do NBS 1982.

#### Verificações







| Grandeza | Pacote | Referência |
|:---|:---|:---|
| NaCl, 1 a 6.1 mol/kg, 25 °C: $\gamma_\pm$ | desvio de até 0.2 % | Hamer e Wu (1972) |
| NaOH, 0.1 a 29 mol/kg, 25 °C: $\gamma_\pm$ | desvio de até 2.5 % | Hamer e Wu (1972) |
| NaCl, 3 a 6 mol/kg, 25 a 100 °C: $\phi$ | desvio de até 0.006 | PPB (1984) |
| NaOH a 10, 20, 30 %, em ebulição a 1 atm | -1.2, -0.4, +0.7 K | manual de soda cáustica |
| NaOH a 40, 50 %, em ebulição a 1 atm | +3.4, +3.2 K | manual de soda cáustica |
| salmoura de 210 g/L em ebulição a 49 e 60 kPa | 84.9 e 90.1 °C | 85 e 90 °C |
| solubilidade do NaCl a 25, 60, 90 °C | desvio de até 0.11 % em massa | Potter et al. (1977) |
| NaOH a 50 % e 120 °F diluído a 20 % com água a 80 °F | 143.1 °F | 143 °F (gráfico do manual) |
| NaOH a 32 % e salmoura de 300 g/L aquecidos de 25 a 90 °C | desvio de até 0.06 % | manual, PPB |
| calor de solução do NaCl em 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| água no cloro resfriado a 15 e 20 °C a 1 atm | 1.68, 2.31 % vol | 1.7 a 2.3 (BREF) |



