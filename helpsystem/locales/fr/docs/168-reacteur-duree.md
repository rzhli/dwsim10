# Réacteur d’urée

Les alimentations se mélangent au fond et montent à travers des réservoirs agités en série de volume de liquide égal (10 par défaut). Dans chaque réservoir, le liquide et le gaz sont en équilibre de phases avec le paquet urée, tandis que le carbamate se déshydrate en urée à la vitesse de Kummel et al. \[5\] :


\[
r = k_1 c_T x_c \left(1-\frac{Q}{K}\right),\qquad
k_1 = 2.5\times10^{8}\exp\left(-\frac{100\ \mathrm{kJ/mol}}{RT}\right)\ \mathrm{s^{-1}}
\]


où $x_c$ est le CO<sub>2</sub> du liquide qui n’est pas de l’urée, $Q$ est le quotient d’activité de $\ce{NH2COO- + NH4+ <=> urea + H2O}$ sur le liquide spéciés et $K$ est sa constante d’équilibre. Le biuret se forme à la vitesse de Shen \[6\], avec un facteur pour les données d’usine. Chaque réservoir boucle son bilan d’énergie avec les enthalpies de formation de DWSIM, et le réacteur fonctionne en mode adiabatique, avec la charge d’un courant d’énergie ou à une température de sortie fixée. Le bloc sert aussi de condenseur à bain d’une usine de stripage au CO2.

**Vérifications :** Avec un très grand volume, le réacteur donne la conversion d’équilibre de chaque effluent publié à sa température. Les réacteurs industriels maintiennent leur conversion à environ 90 à 97 % de cet équilibre.







| Effluent                                          | Publié | Équilibre | Approche |
|:--------------------------------------------------|:-------|:----------|:---------|
| EFMA stripage au CO<sub>2</sub>, 183 °C, N/C 2.95 | 60 %   | 65.9 %    | 91.0 %   |
| EP 0 435 008, 183 °C, N/C 2.8                     | 57 %   | 64.3 %    | 88.7 %   |
| US 4,321,410, 195 °C, N/C 3.89                    | 69.6 % | 72.0 %    | 96.7 %   |
| US 5,763,660 exemple 1, 188 °C                    | 73.3 % | 77.9 %    | 94.1 %   |



Un réacteur de 100 m<sup>3</sup> à 140 bar et 183 °C, alimenté comme un réacteur de stripage au CO2 de 2000 t/j, atteint 58.7 % de conversion (EFMA 60 %) avec 25.1 min de temps de séjour du liquide (BREF 20 à 30 min).

