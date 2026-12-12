# Paquet de propriétés Kraft Liquors

Le paquet est construit sur la base de coefficients d’activité de DWSIM, comme Solutions sucrées. Les solides dissous d’une liqueur sont regroupés selon leur teneur en matières sèches.

#### Rôles des composés {#rôles-des-composés-.unnumbered}

- **Eau** (*Water*).

- **Solides dissous :** les sels de la base de données d’électrolytes, les pseudo-composés *Pulp* et *Sugar*, et tout composé dont l’ébullition a lieu au-dessus de 800 K. Ils ne précipitent pas, de sorte qu’ils restent dans la liqueur ou dans le fondu.

- **Solides :** le bois, la pâte et la chaux, ainsi que les sels de calcium des boues de chaux. Ce sont des solides forcés.

- **Composés volatils :** tout le reste (méthanol, gaz soufrés réduits, air et fumées), avec NRTL entre eux et avec l’eau.

#### Activité de l’eau et élévation du point d’ébullition {#activité-de-leau-et-élévation-du-point-débullition-.unnumbered}

La teneur en matières sèches $S$ est la masse des solides dissous rapportée à l’eau et aux solides dissous du liquide. L’activité de l’eau est celle qui place le point d’ébullition normal de la liqueur à l’élévation du point d’ébullition atmosphérique de la corrélation, et elle se déplace vers les autres températures avec l’enthalpie partielle d’excès de l’eau (Gibbs-Helmholtz) :



\[
\ln a_{w}(T)=\ln\frac{101325}{P^{sat}_{w}(T_{b})}+\frac{\bar{h}^{E}_{w}}{R}\left(\frac{1}{T}-\frac{1}{T_{b}}\right),\qquad T_{b}=373.124+\Delta T_{b}(S)
\]


Deux corrélations d’élévation du point d’ébullition sont disponibles. **Eucalyptus**, la corrélation par défaut, est celle de Ferreira et al. \[9\] pour une liqueur de E. globulus jusqu’à 72 % de matières sèches, avec $X=S/(1-S)$ :



\[
\Delta T_{b}=7.454\,X\quad(S<0.43),\qquad\Delta T_{b}=3.231+3.148\,X\quad(S\geq0.43)
\]


**Generic** est $\Delta T_{b}=BPR_{50}\cdot9.1\,S/(8.1-7.1\,S)$ \[10\], avec $BPR_{50}=7.5$ K par défaut.

#### Enthalpie et autres propriétés {#enthalpie-et-autres-propriétés-.unnumbered}

- **Capacité calorifique et enthalpie :** la forme du rapport IR3 de Fricke et al. \[8\], ajustée sur les 32 enthalpies de son Tableau 2 (10 à 80 % de matières sèches, 45 à 120 °C, écart quadratique moyen 0.52 kJ/kg), avec $t$ en °C et $x$ la fraction massique de matières sèches :


\[
c_{p}=c_{p,w}(1-x)+(1.5420+0.009850\,t)\,x+(2.5611-0.047927\,t)(1-x)\,x^{2.5638}
\]


  La chaleur de dilution à dilution infinie à 80 °C est $Q(x)=222.23\,x-84.29\,x^{2}+43.34\,x^{3}$ kJ/kg de matières sèches, et l’enthalpie d’excès de la liqueur est $x\,(Q(x)-Q(1))$ à 80 °C plus la capacité calorifique d’excès intégrée à partir de 80 °C.

- **Masse volumique :** $\rho_{25}=997+649\,S$ (Frederick) jusqu’à 60 % de matières sèches, et un second segment ajusté sur Karlsson et al. \[11\] au-dessus, avec le facteur de température de Frederick.

- **Viscosité :** $\ln(\mu/\mu_{w})=(6.6359\,S-14.8325\,S^{2}+25.5113\,S^{3})\left(1+1.3625\,(373.15/T-1)\right)$, ajustée sur Karlsson et al. \[11\] et Clay \[10\]. La viscosité de la liqueur noire varie beaucoup d’une usine à l’autre, de sorte que le paquet a un facteur de viscosité pour reproduire une liqueur mesurée.

- **Conductivité thermique et tension superficielle :** Clay \[10\] et Ferreira et al.

Les réglages du paquet (corrélation d’élévation du point d’ébullition, $BPR_{50}$ et facteur de viscosité) sont modifiés dans la fenêtre Analyse des courants de pâte.

#### À quoi s’attendre {#à-quoi-sattendre-2-.unnumbered}







| Grandeur | Paquet | Référence |
|:---|:--:|:--:|
| Élévation du point d’ébullition à 1 atm, 15 à 72 % de matières sèches | à 0.02 K près | \[9\] |
| Élévation du point d’ébullition, table générique | à 0.04 K près | \[10\] |
| Masse volumique, 44 à 85 % de matières sèches, 110 à 175 °C | à 1.4 % près | \[11\] |
| Capacité calorifique à 50 et 65 % de matières sèches, 104 °C | à 1.3 et 3.2 % près | IFRF |
| Augmentation d’enthalpie de 80 à 100 °C, 20 à 80 % de matières sèches | à 0.4 kJ/kg près | \[8\] |



