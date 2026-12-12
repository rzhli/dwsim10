# Visão geral

As ferramentas de cimento e cal modelam uma linha de forno de cimento por via seca e os fornos de cal que calcinam calcário e dolomita. Elas fazem parte da edição Patreon, para membros Premium, nas interfaces Clássica e Multiplataforma:

- as operações unitárias **Pré-aquecedor de Ciclones** (*Cyclone Preheater*), **Calcinador** (*Calciner*), **Forno Rotativo** (*Rotary Kiln*) e **Resfriador de Grelha** (*Grate Cooler*);

- o **Forno de Cal** (*Lime Kiln*) das ferramentas de papel e celulose, estendido para calcário e dolomita;

- dez componentes adicionais e novas capacidades caloríficas do óxido de cálcio, do quartzo e da hematita até 1800 K;

- uma mudança no flash do DWSIM, que agora mantém os componentes sempre sólidos na fase sólida de uma mistura;

- o caso *Dry-process cement clinker plant* da Biblioteca de Casos (*Case Library*) e o tutorial avançado sobre uma linha de forno de cimento.

Os quatro blocos da linha de forno ficam em *Alumina and Minerals* na paleta, e funcionam com qualquer pacote de propriedades (os casos usam Peng-Robinson), porque os minerais são componentes sempre sólidos. Os blocos obtêm todo calor de reação das entalpias de formação que o DWSIM tem: a entalpia de um estado é a entalpia de sólido dos sólidos e a entalpia de gás ideal dos gases a partir de 25 °C, mais a entalpia de formação de cada componente. Um combustível é qualquer componente com C, H, O, N e S, como o coque de petróleo (*Petroleum Coke*), com a sua umidade como água (*Water*) e as suas cinzas como óxidos; o seu PCI também vem das entalpias de formação.

#### Componentes

Dez componentes com a etiqueta *Cement* vêm na pasta de componentes adicionais. As capacidades caloríficas dos minerais foram ajustadas à entalpia tabelada $H(T)-H(298.15)$ de Robie e Hemingway (1995), para que os calores das transições (quartzo a 844 K, hematita a 950 K, os polimorfos da belita) estejam incluídos na entalpia; C3A e C4AF usam a capacidade calorífica de Hanein et al. (2020).







| Componente | Fórmula | $\Delta_f H$ (kJ/mol) | Maior erro em $H(T)$ |
|:---|:---|:---|:---|
| Carbonato de cálcio (calcário) | $\ce{CaCO3}$ | -1207.4 | 0.41 % até 1200 K |
| Carbonato de magnésio (magnesita) | $\ce{MgCO3}$ | -1113.3 | 0.34 % até 1000 K |
| Carbonato de cálcio e magnésio (dolomita) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % até 1100 K |
| Óxido de magnésio (periclásio) | $\ce{MgO}$ | -601.6 | 0.77 % até 1800 K |
| Silicato tricálcico (alita) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % até 1800 K |
| Silicato dicálcico (belita) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % até 1700 K |
| Ferrita dicálcica | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % até 1700 K |
| Aluminato tricálcico | $\ce{Ca3Al2O6}$ | -3587.8 | exata (Hanein) |
| Ferroaluminato tetracálcico | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | exata (Hanein) |
| Coque de petróleo | C, H, S, O, N | +10.31 | a partir do PCI |



O componente de calcário é separado do *Calcium Carbonate (Calcite)* do banco de dados de eletrólitos, que tem uma capacidade calorífica constante. O coque de petróleo é a parte seca e livre de cinzas de um coque verde de grau para fornos (Paula et al. 2010); a sua entalpia de formação dá o PCI publicado de 33974 kJ/kg como recebido. O óxido de cálcio, o dióxido de silício (quartzo) e o óxido de ferro(III) (hematita) receberam capacidades caloríficas ajustadas a Robie e Hemingway até 1800 K; abaixo de 520 K, onde os casos de Bayer os usam, as suas entalpias mudam menos de 0.5 %.

**Componentes sempre sólidos em uma mistura:** antes desta versão, um componente marcado como sempre sólido ia para a fase sólida apenas quando estava sozinho em uma corrente. Em uma mistura com gases, o flash o colocava na fase líquida com a entalpia de líquido, por isso uma corrente de calcita, C3S e nitrogênio aquecida até 1000 K dava um resultado 3 % abaixo no Peng-Robinson, 69 % abaixo na Lei de Raoult (*Raoult’s Law*) e 60 % acima no NRTL. Agora o flash trata cada componente sempre sólido que uma corrente contém como um sólido forçado, e a mesma corrente aquece com desvio de até 0.01 % da soma dos seus componentes nos três pacotes. As 162 amostras e casos da Biblioteca de Casos deram resultados idênticos antes e depois da mudança.







| Reação ou grandeza a 25 °C | DWSIM | Referência |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t de CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie e Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| calor teórico do clínquer do CEMCAP, farinha crua de óxidos | 1782 kJ/kg | 1650 a 1800 (ECRA) |
| o mesmo com a alumina da caulinita | 1859 kJ/kg |  |
| Coque de petróleo, PCI como recebido | 33974 kJ/kg | 33974 (Paula et al.) |



