# Descripción general

Las herramientas de cemento y cal modelan una línea de horno de cemento por vía seca y los hornos de cal que calcinan caliza y dolomita. Forman parte de la edición Patreon, para los miembros Premium, en las interfaces Clásica y Multiplataforma:

- las operaciones unitarias **Precalentador de ciclones** (*Cyclone Preheater*), **Calcinador** (*Calciner*), **Horno rotatorio** (*Rotary Kiln*) y **Enfriador de parrilla** (*Grate Cooler*);

- el **Horno de cal** (*Lime Kiln*) de las herramientas de celulosa y papel, extendido a la caliza y a la dolomita;

- diez compuestos adicionales, y nuevas capacidades caloríficas del óxido de calcio, el cuarzo y la hematita hasta 1800 K;

- un cambio en el flash de DWSIM, que ahora mantiene los compuestos siempre sólidos en la fase sólida de una mezcla;

- el caso *Dry-process cement clinker plant* de la Biblioteca de casos (*Case Library*) y el tutorial avanzado sobre una línea de horno de cemento.

Los cuatro bloques de la línea de horno se encuentran en *Alumina and Minerals* en la paleta, y funcionan con cualquier paquete de propiedades (los casos usan Peng-Robinson), porque los minerales son compuestos siempre sólidos. Los bloques toman todos los calores de reacción de las entalpías de formación que DWSIM contiene: la entalpía de un estado es la entalpía de sólido de los sólidos y la entalpía de gas ideal de los gases desde 25 °C, más la entalpía de formación de cada compuesto. Un combustible es cualquier compuesto con C, H, O, N y S, como el coque de petróleo (Petroleum Coke), con su humedad como agua (Water) y sus cenizas como óxidos; su LHV también proviene de las entalpías de formación.

#### Compuestos

Diez compuestos con la etiqueta *Cement* vienen en la carpeta de compuestos adicionales. Las capacidades caloríficas de los minerales se ajustaron a la entalpía tabulada $H(T)-H(298.15)$ de Robie y Hemingway (1995), de modo que los calores de las transiciones (el cuarzo a 844 K, la hematita a 950 K, los polimorfos de la belita) quedan incluidos en la entalpía; el C3A y el C4AF toman la capacidad calorífica de Hanein et al. (2020).







| Compuesto | Fórmula | $\Delta_f H$ (kJ/mol) | Mayor error en $H(T)$ |
|:---|:---|:---|:---|
| Carbonato de calcio (caliza) | $\ce{CaCO3}$ | -1207.4 | 0.41 % hasta 1200 K |
| Carbonato de magnesio (magnesita) | $\ce{MgCO3}$ | -1113.3 | 0.34 % hasta 1000 K |
| Carbonato de calcio y magnesio (dolomita) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % hasta 1100 K |
| Óxido de magnesio (periclasa) | $\ce{MgO}$ | -601.6 | 0.77 % hasta 1800 K |
| Silicato tricálcico (alita) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % hasta 1800 K |
| Silicato dicálcico (belita) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % hasta 1700 K |
| Ferrita dicálcica | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % hasta 1700 K |
| Aluminato tricálcico | $\ce{Ca3Al2O6}$ | -3587.8 | exacto (Hanein) |
| Aluminoferrita tetracálcica | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | exacto (Hanein) |
| Coque de petróleo | C, H, S, O, N | +10.31 | a partir del LHV |



El compuesto de caliza es distinto del *Calcium Carbonate (Calcite)* de la base de datos de electrolitos, que contiene una capacidad calorífica constante. El coque de petróleo es la parte seca y libre de cenizas de un coque verde de grado para horno (Paula et al. 2010); su entalpía de formación da el LHV publicado de 33974 kJ/kg tal como se recibe. El óxido de calcio, el dióxido de silicio (cuarzo) y el óxido de hierro(III) (hematita) recibieron capacidades caloríficas ajustadas a Robie y Hemingway hasta 1800 K; por debajo de 520 K, donde los usan los casos de Bayer, sus entalpías cambian menos de 0.5 %.

**Compuestos siempre sólidos en una mezcla:** antes de esta versión, un compuesto marcado como siempre sólido pasaba a la fase sólida solo cuando estaba solo en una corriente. En una mezcla con gases, el flash lo ponía en la fase líquida con la entalpía de líquido, por lo que si una corriente de calcita, C3S y nitrógeno se calentaba a 1000 K, el resultado quedaba un 3 % bajo en Peng-Robinson, un 69 % bajo en la ley de Raoult y un 60 % alto en NRTL. Ahora el flash trata cada compuesto siempre sólido que contiene una corriente como un sólido forzado, y la misma corriente se calienta dentro de 0.01 % de la suma de sus compuestos en los tres paquetes. Los 162 ejemplos y los casos de la Biblioteca de casos dieron resultados idénticos antes y después del cambio.







| Reacción o magnitud a 25 °C | DWSIM | Referencia |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie y Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| calor teórico del clínker de CEMCAP, harina cruda de óxidos | 1782 kJ/kg | 1650 a 1800 (ECRA) |
| lo mismo con la alúmina procedente de la caolinita | 1859 kJ/kg |  |
| coque de petróleo, LHV tal como se recibe | 33974 kJ/kg | 33974 (Paula et al.) |



