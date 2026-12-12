# Pacotes de propriedades de ureia

Os dois pacotes recebem Ammonia, Carbon dioxide, Water, Urea e Biuret como componentes aparentes e fazem a especiação interna do líquido em $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$ e nas moléculas livres, por isso uma corrente nunca precisa de um componente de íon ou de carbamato:


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


A formação de carbamato e o equilíbrio do bicarbonato são rápidos e ficam em equilíbrio em todo flash. A desidratação do carbamato a ureia é lenta, por isso apenas o Reator de Ureia (*Urea Reactor*) e o Stripper de Ureia (*Urea Stripper*) alteram a quantidade de ureia. Os outros gases (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) seguem a lei de Henry ou a sua pressão de vapor, e o vapor é SRK sem parâmetros binários.

Um único modelo de líquido não consegue cobrir as duas regiões de pressão de uma planta de ureia. Quando foi reajustado apenas aos dados de 5 a 30 bar, o modelo da síntese manteve 22 % rms na pressão, por isso cada região tem o seu próprio pacote, com a mesma referência de entalpia de gás ideal. Assim, as correntes dos dois pacotes se misturam sem um salto de entalpia.

#### Urea (Synthesis Loop)

O líquido é o UNIQUAC para eletrólitos de Isla e Irazoqui \[1\] conforme transcrito por Santos \[2\], com as constantes de equilíbrio de Anderson, a fugacidade padrão do NH<sub>3</sub> e a constante de Henry do CO<sub>2</sub>. Como transcrito, o modelo dá pressões de bolha de 82 a 93 bar onde Ramasamy \[3\] dá 136 a 160 bar. Por isso foram ajustados cinco deslocamentos constantes: $\ln K$ da formação de carbamato +1.000, $\ln K$ da desidratação do carbamato -0.426, $\ln K$ da formação de bicarbonato +2.508, $\ln f^0$ do NH<sub>3</sub> +0.501 e $\ln H$ do CO<sub>2</sub> -0.513. Os alvos foram a conversão e a pressão de bolha dos cinco pontos ótimos da Tabela 6.2 de Ramasamy, a correlação de Inoue e um líquido de pool condenser (N/C 2.95, H/C 0.4, 36 % de conversão) que ferve perto de 140 bar a 170 °C. Os deslocamentos não dependem da temperatura, por isso as entalpias de reação continuam as das constantes de Anderson.







| Ponto da Tabela 6.2 \[3\] | Conversão | Tabela | P de bolha (bar) | Tabela |
|:--------------------------|:----------|:-------|:-----------------|:-------|
| W 0.0, L 2.91, 194.2 °C   | 74.4 %    | 77.3 % | 147.6            | 160.0  |
| W 0.2, L 3.04, 192.9 °C   | 71.3 %    | 72.6 % | 145.5            | 154.5  |
| W 0.4, L 3.06, 191.6 °C   | 67.4 %    | 67.8 % | 141.5            | 148.2  |
| W 0.6, L 3.08, 190.5 °C   | 63.8 %    | 63.5 % | 137.6            | 142.8  |
| W 0.8, L 3.10, 188.9 °C   | 60.4 %    | 59.6 % | 132.2            | 135.9  |



As conversões na grade de Inoue ficam dentro de 1.8 ponto. Se 2 NH<sub>3</sub>(g) e CO<sub>2</sub>(g) formam ureia(l) e água(l) a 185 °C, o pacote dá -112.5 kJ/mol contra -110.5 kJ/mol dos dados do NIST e do JANAF.

#### Urea (Recirculation and Finishing)

O líquido é o UNIQUAC Estendido (*Extended UNIQUAC*) de Darde \[4\] como publicado, com a água simétrica, os solutos racionais assimétricos e o termo de Debye-Hückel. As constantes de equilíbrio da água, do amônio, do CO<sub>2</sub> e do bicarbonato vêm do banco de dados PHREEQC do USGS, a constante do carbamato vem dos dados de formação de Darde para $\ce{NH2COO-}$ com o NBS 1982, e as constantes de Henry do NH<sub>3</sub> e do CO<sub>2</sub> vêm de Rumpf e Maurer, conforme citadas por Darde. A ureia e o biureto usam o líquido puro como referência e os pares da água com NH<sub>3</sub>, CO<sub>2</sub> e os íons. O par ureia-água foi ajustado à solubilidade da IUPAC de 0 a 100 °C e ao fundido do evaporador final da US 5,273,623 (99.75 % a 138 °C e 0.03 bar).

Contra os 45 líquidos da Tabela 4.1 de Ramasamy (5.41 a 30 bar), que Darde não ajustou, o erro médio de pressão é de -2 % com 38 % rms. Os líquidos com CO<sub>2</sub>/NH<sub>3</sub> até 0.45 ficam 16 % abaixo, e os mais ricos dispersam mais. Nos evaporadores, o líquido é principalmente ureia e água com alguns por cento de NH<sub>3</sub> e CO<sub>2</sub>, mais perto da faixa diluída dos próprios dados de Darde.

#### O que os dois pacotes acrescentam

**Entalpia:** a entalpia do líquido é a soma das entalpias de estado padrão das espécies verdadeiras mais a entalpia em excesso do modelo de atividade. A ureia e o biureto vêm dos seus cristais do NIST com os dados de fusão. Então o pacote subtrai a entalpia de formação que o DWSIM guarda para cada componente.

**Pressão de vapor da ureia:** a ureia do DWSIM ferve a 465 K, o que mandaria o fundido para o vapor. Os pacotes usam Clausius-Clapeyron com as entalpias de sublimação e de fusão do NIST, ancoradas em 34 Pa a 138 °C a partir da ureia que sai do evaporador da US 5,273,623. Esse vapor inclui arraste, por isso a âncora é um limite superior.

**Cristalização:** o flash precipita ureia e biureto até que o líquido esteja saturado, com a entalpia de fusão do NIST (13.9 kJ/mol a 405.8 K). Uma solução a 80 % resfriada a 50 °C deixa um líquido com 66.96 % contra 67.03 % (IUPAC).

**Flash:** os pacotes têm o seu próprio flash: substituição sucessiva com amortecimento adaptativo e a divisão de Rachford-Rice, um teste do plano tangente da alimentação como vapor e como líquido, o candidato com a menor energia de Gibbs e, por fim, a cristalização. Os flashes PH, PS, PV e TV buscam a temperatura ou a pressão em torno dele.

**Densidade:** o líquido usa mistura ideal de volumes molares estimados, porque as fontes abertas não fornecem densidades de soluções de ureia; o vapor usa a compressibilidade do SRK.

