# Reator de Ureia (*Urea Reactor*)

As alimentações se misturam no fundo e sobem por tanques agitados em série de igual volume de líquido (10 por padrão). Em cada tanque, o líquido e o gás estão em equilíbrio de fases com o pacote de ureia, enquanto o carbamato se desidrata a ureia com a taxa de Kummel et al. \[5\]:


\[
r = k_1 c_T x_c \left(1-\frac{Q}{K}\right),\qquad
k_1 = 2.5\times10^{8}\exp\left(-\frac{100\ \mathrm{kJ/mol}}{RT}\right)\ \mathrm{s^{-1}}
\]


em que $x_c$ é o CO<sub>2</sub> do líquido que não é ureia, $Q$ é o quociente de atividades de $\ce{NH2COO- + NH4+ <=> urea + H2O}$ no líquido especiado e $K$ é a sua constante de equilíbrio. O biureto se forma com a taxa de Shen \[6\], com um fator para dados de planta. Cada tanque fecha o seu balanço de energia com as entalpias de formação do DWSIM, e o reator opera adiabático, com a carga térmica de uma corrente de energia ou com uma temperatura de saída fixa. O bloco também serve como o pool condenser de uma planta de stripping com CO2.

**Verificações:** com um volume muito grande, o reator dá a conversão de equilíbrio de cada efluente publicado na sua temperatura. Os reatores industriais mantêm a sua conversão em cerca de 90 a 97 % desse equilíbrio.







| Efluente | Publicado | Equilíbrio | Aproximação |
|:---|:---|:---|:---|
| Stripping com CO<sub>2</sub> da EFMA, 183 °C, N/C 2.95 | 60 % | 65.9 % | 91.0 % |
| EP 0 435 008, 183 °C, N/C 2.8 | 57 % | 64.3 % | 88.7 % |
| US 4,321,410, 195 °C, N/C 3.89 | 69.6 % | 72.0 % | 96.7 % |
| US 5,763,660, Exemplo 1, 188 °C | 73.3 % | 77.9 % | 94.1 % |



Um reator de 100 m<sup>3</sup> a 140 bar e 183 °C, alimentado como um reator de stripping com CO2 de 2000 t/d, atinge 58.7 % de conversão (EFMA 60 %) com 25.1 min de residência do líquido (BREF 20 a 30 min).

