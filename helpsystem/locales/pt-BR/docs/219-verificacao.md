# Verificação

Cada fase do trabalho tem um script de validação nos fontes do Patreon (`plus/DWSIM.Extensions.Wastewater/validation`). Os principais resultados:







| Verificação | Resultado |
|:---|:---|
| BSM1 em malha aberta (Alex et al. 2008, Apêndice 4) | todos os estados dos cinco tanques e das dez camadas com desvio de até $2\times10^{-4}$ |
| ASM1 a 10 e 20 C, conjuntos do BSM e de Henze | 225 verificações com um modelo independente em Python |
| BSM2 da planta inteira, afluente constante | efluente com desvio de até 0.3 % do modelo de Lund em Matlab após 200 dias |
| Digestor ADM1 do BSM2 | 21 estados dentro dos dígitos publicados, pH 7.264 (7.263) |
| Matriz e estação do ASM2d | matriz com desvio de até $4\times10^{-4}$ do STR 9; estação com desvio de até 0.05 % de uma solução independente |
| UASB com esgoto brasileiro | dentro das faixas de Saliba (2016), Souza (2010), Lobato e UFMG |
| API, DAF, coagulação, neutralização | exemplo da API 421, faixas do BREF, exemplo 9-2 da US EPA |
| Cloro e UV | dados de Kesar e Bhatti (2022) com desvio de até 4 %, WSA 2008 |
| BSM1 dinâmico, afluente diurno | amônia do efluente com desvio de até 0.001 mg N/L de uma solução precisa com passos de 15 min |
| BSM1 com tempo seco e chuva (Alex et al. 2008, malha aberta) | médias, EQ, produção de lodo e percentis 95 com desvio de até 0.5 % |
| BSM1 em malha fechada, Apêndice 5 e os arquivos de clima | estado estacionário com desvio de até 0.002 %; médias e índices com desvio de até 0.2 % de um modelo em Python |
| Gerador de afluente do BSM | a referência em Python até $1.3\times10^{-7}$; cargas de 609 dias com desvio de até 0.2 % do arquivo de Lund |
| ASM3, ring test do BSM1 (Saagi 2014) | efluente com desvio de até 0.0015 % |
| Modelo de $\ce{N2O}$ NDHA | taxas e matriz comparadas com uma referência em Python; balanço de N com $\ce{N2}$ e os gases |
| Benchmark de biofilme BM1 da IWA | substrato no seio do líquido e fluxos com desvio de até 3 % |
| MBR, valo de oxidação, SBR | modelos em Python até $4\times10^{-12}$ e 0.03 %; projeto de membrana de livro-texto exato |
| Especiação, minerais, química do digestor | minteq.v4 comparado com referências no estilo do PHREEQC; digestor de Flores-Alsina (2016) |
| Uso do biogás | CHP do bsm2-python (248.9 kW$_{el}$), rendimentos do Probiogas |
| Projetista de Lodo Ativado (*Activated Sludge Designer*) | os exemplos resolvidos da A 131, de Metcalf e Eddy e da NBR 12209 dentro do seu arredondamento |
| Incerteza e estimação | estatísticas comparadas com numpy e scipy; parâmetros sintéticos do BSM1 recuperados |



Com o arquivo de clima de tempestade do BSM1, o DWSIM e um modelo independente em Python concordam entre si com desvio de até 0.4 %, mas ambos dão uma amônia no efluente cerca de 6 % abaixo do relatório do BSM1 (5.36 contra 5.68 mg N/L) e um índice de qualidade do efluente 2 % abaixo dele, enquanto os sólidos, a DQO e o nitrato concordam com desvio de até 1.6 %. O arquivo dá o índice de qualidade do afluente publicado, e a causa não foi identificada.

O fluxograma de regressão ASM2d do WaterTAP difere do modelo publicado em cinco estados (substrato solúvel, fosfato, PHA e alcalinidade), e a solução independente concorda com o DWSIM nesses estados; o código do WaterTAP escreve os coeficientes de alcalinidade em massa e perde um fator de 1.5 em duas linhas.

