# Pré-tratamento industrial

O **Separador Água-Óleo API** (*API Oil-Water Separator*) dimensiona os canais pela API 421 (ou avalia uma geometria dada): a velocidade de ascensão da gota de projeto,


\[
V_{t}=\frac{g\left(\rho_{w}-\rho_{o}\right)d^{2}}{18\,\mu},
\]


uma velocidade horizontal de 15 $V_{t}$ (no máximo 15 mm/s), o fator de turbulência e de curto-circuito e a área. O óleo sai segundo uma distribuição log-normal de gotas (mediana de 400 $\mu$m por padrão), totalmente acima do diâmetro de corte e em proporção abaixo dele.

A **Flotação por Ar Dissolvido** (*Dissolved Air Flotation*) calcula a vazão de reciclo para uma relação ar/sólidos definida,


\[
\frac{A}{S}=\frac{1.3\,s_{a}\left(fP-1\right)R}{S_{a}\,Q},
\]


com a solubilidade do ar $s_{a}$ pela lei de Henry, e remove SST, óleo e DQO particulada com ou sem coagulante. A **Dosagem Química** (*Chemical Dosing*) adiciona cloreto férrico, sulfato férrico, sulfato de alumínio, sulfato ferroso oxidado ou cal por dose ou por razão molar em relação ao fosfato; a remoção de fosfato segue $1-e^{-k\,MR}$ com $k=1.96$ para o ferro (98 % a uma razão de 2, US EPA 2010) e 1.30 para o alumínio, a alcalinidade cai 3 eq por mol de metal, e os precipitados vão para os estados de fosfato e de hidróxido metálicos do ASM2d. A **Neutralização de pH** (*pH Neutralization*) calcula a dose de NaOH, cal, $\ce{H2SO4}$, HCl ou $\ce{CO2}$ para um pH alvo (ou o pH para uma dose) a partir do sistema carbonato da corrente. O **Tanque de Equalização** (*Equalization Tank*) mistura até quatro entradas; o seu nível e as suas concentrações importam no modo dinâmico.

