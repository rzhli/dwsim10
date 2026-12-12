# Trem de Precipitadores

O licor rico (pregnant liquor) e a suspensão de semente passam por tanques agitados em série. Em cada tanque, a gibbsita se deposita sobre a semente com a taxa de crescimento de White e Bateman \[16\], como o SysCAD a implementa:



\[
G=k_{G}\exp(-E/RT)\,C^{-0.5}\left(\frac{A-A^{*}}{C}\right)^{2}\quad\mu\text{m/h}
\]


com $k_{G}=2.5\times10^{12}$ (o padrão de planta do SysCAD) e $E/R=8500$ K. O hidrato se deposita a $\rho G$ por m<sup>2</sup> de superfície de semente ($\rho=2420$ kg/m<sup>3</sup>), e a superfície é a superfície específica vezes o hidrato retido no tanque. A superfície específica fica no valor da semente ou segue o número de partículas de esferas iguais, que cai por aglomeração com o kernel $K\,G/(D_{i}+D_{j})$ de Livk e Ilievski. Os tanques seguem um perfil de temperatura, com a carga térmica de resfriamento na porta de calor, ou operam de forma adiabática. A distribuição de tamanho de partículas e a nucleação não são modeladas.







| Verificação | Modelo | Publicado |
|:---|:--:|:--:|
| Batelada com semente fina, 74 °C (US 4305913): A/C em 8 / 16 h | 0.500 / 0.459 | cerca de 0.475 |
| BayeX, 18 tanques a 65 °C \[18\]: rms do perfil de A/C | 0.013 | (um $k_{G}$ ajustado) |
| BayeX: produtividade, g/L | 81.1 | 78.1 \[18\] |
| BayeX: ganho de 24 $\times$ 4000 sobre 12 $\times$ 8000 m<sup>3</sup>, g/L | 0.76 | 0.8 \[18\] |



A constante de crescimento de planta ajusta a batelada, enquanto o modelo BayeX precisa de uma constante 2.5 vezes maior: a constante de crescimento é um parâmetro de ajuste de cada refinaria.

