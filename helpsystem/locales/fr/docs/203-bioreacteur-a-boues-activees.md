# Bioréacteur à boues activées

#### Réservoirs et cinétique

Le bloc contient de un à dix réservoirs parfaitement mélangés en série. Chaque réservoir $t$ suit


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


où le terme de transfert ne s’applique qu’à l’oxygène. Un réservoir est anoxique, aéré avec un $K_{L}a$ fixé, ou maintenu à une consigne d’oxygène dissous ; à une consigne, le bloc détermine le transfert qui la maintient,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


Le recyclage interne prend la liqueur mixte du dernier réservoir vers un réservoir choisi (le premier réservoir anoxique d’une station avec élimination des nutriments), et la boue de retour entre dans le premier réservoir.

Les vitesses $r$ proviennent d’ASM1 (Henze et al. 1987, sous la forme de BSM1, avec les paramètres BSM à 15 C ou le jeu de Henze à 20 C, corrigés par la loi de température BSM), ou d’ASM2d (Henze et al. 2000, STR 9), avec élimination biologique du phosphore et précipitation du phosphate sur l’hydroxyde métallique. Le bloc construit la stœchiométrie d’ASM2d à partir de la continuité de la DCO, de N, de P et de la charge, de sorte qu’un rendement ou une teneur calibrés maintient les bilans bouclés, et il écrit les vitesses anoxiques des organismes phosphatogènes avec le commutateur $K_{O}/(K_{O}+S_{O})$, qui reste fini dans un réservoir anaérobie. Les nitrifiants peuvent être ralentis par le phénol et le sulfure à l’entrée au moyen de termes d’inhibition non compétitive ($K_{I}$ 7 mg/L pour le phénol, de sorte que 3 mg/L réduisent la nitrification de 30 % comme le rapporte le BREF CWW, et 5 mg S/L pour le sulfure).

#### Clarificateur

Avec le clarificateur intégré, le bloc inclut le clarificateur à dix couches de Takacs et al. (1991) tel qu’utilisé dans BSM1. La vitesse de sédimentation est


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


et les couches au-dessus de l’alimentation ne portent le flux de clarification que tant que la couche située en dessous contient moins que le seuil $X_{t}$. Le bloc lisse ce commutateur sur 2 g/m3 et le minimum de deux flux sur 0.05 g/(m$^{2}$ d), ce qui ne modifie pas une couche éloignée du seuil et évite aux itérations de Newton d’osciller. Les fractions particulaires de la purge et de l’effluent gardent les proportions de l’alimentation, comme dans BSM1. Un clarificateur idéal avec des parts solubles, particulaires et de purge fixées est l’autre option.

#### Aération, énergie et émissions

Le débit d’air se déduit de l’oxygène transféré, du rendement de transfert d’oxygène standard par mètre d’immersion, de $\alpha$, de $\beta$, du facteur d’encrassement et de la température, et la puissance du surpresseur de la compression adiabatique jusqu’à l’immersion plus la perte du diffuseur,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


Le port de puissance porte la puissance du surpresseur plus l’énergie de pompage BSM. Le bloc donne aussi les énergies d’aération et de pompage de BSM, l’indice de qualité de l’effluent, l’âge des boues, le rapport F/M et la production de boues, et il estime les gaz à effet de serre avec les facteurs du niveau 1 de l’IPCC 2019 que l’utilisateur peut remplacer :


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


avec $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ pour une station aérobie centralisée et $B_{o}=0.25$ kg $\ce{CH4}$/kg DCO.

#### Résolution

Le régime permanent provient d’une continuation pseudo-transitoire : des pas d’Euler implicite avec un pas de temps croissant, chacun résolu par Newton avec un jacobien par différences finies, et une dernière résolution de Newton des équations stationnaires. Les pas suivent le démarrage de la station, de sorte que la solution reste sur la branche avec biomasse. Si une biomasse est lessivée en cours de route, le bloc la remet lorsqu’un germe de celle-ci croîtrait à la solution. Le bloc garde son dernier état dans le fichier, de sorte qu’une résolution ultérieure part de cet état.

