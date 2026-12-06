# Leito Conversor de SO2

O leito converte $\ce{SO2 + 1/2 O2 -> SO3}$ adiabaticamente até que o gás esteja em equilíbrio a uma temperatura que fica um número definido de kelvins acima da sua temperatura de saída. Assim, uma aproximação de 0 K é um leito de equilíbrio, e uma aproximação maior deixa mais $\ce{SO2}$. A constante de equilíbrio é a correlação de Eklund conforme apresentada por Zaker et al. \[9\], $\ln K_{p} = -11.24 + 11818.055/T$ em atm$^{-1/2}$, ou o ajuste de van’t Hoff das tabelas JANAF, $\ln K_{p} = -11.2564 + 11846.93/T$. As duas concordam dentro de 2 % acima de 700 K. O calor de reação vem das entalpias de formação dos componentes, e o gás aquece cerca de 3 K por ponto percentual de conversão quando o gás tem 11 % de $\ce{SO2}$.

O leito informa as suas temperaturas de entrada e de saída, o $\ce{SO2}$ convertido, a conversão de equilíbrio na temperatura de saída, $K_{p}$, o calor liberado, o diâmetro na velocidade de gás definida e o volume de catalisador. Ele avisa quando o gás entra abaixo da temperatura na qual o catalisador começa a funcionar (410 °C, ou 380 °C para um catalisador promovido com césio) e quando ele sai acima de 630 °C.

