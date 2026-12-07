# Mode dynamique

Chaque bloc des eaux usées fonctionne dans le mode dynamique de DWSIM. Une résolution en régime permanent efface l’état dynamique, de sorte qu’une exécution dynamique part de la dernière solution stationnaire. Chaque pas maintient l’entrée et prend un pas TR-BDF2 de longueur $h$ : un étage trapézoïdal jusqu’à $t_{n}+\gamma h$ et un étage BDF2 passant par $t_{n}$, $t_{n}+\gamma h$ et $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


avec $\gamma=2-\sqrt{2}$, de sorte que les deux étages ont le même facteur $\gamma h/2$ et partagent la matrice de Newton. La méthode est d’ordre deux et L-stable, et elle n’utilise aucun état antérieur au pas, si bien qu’une entrée qui change à chaque pas, comme le fait un affluent mesuré, ne réduit pas son ordre. Lorsque Newton échoue sur le pas entier, le bloc le couvre avec des sous-pas qui commencent petits et doublent. Le Bioréacteur à boues activées (*Activated Sludge Bioreactor*) et le Clarificateur secondaire (*Secondary Clarifier*) intègrent les réservoirs et les couches du clarificateur ; dans le clarificateur, dix couches portent aussi chaque fraction soluble avec les débits globaux, comme dans BSM1, de sorte que les solubles de l’effluent et de la boue de retour sont retardés et mélangés. Le Digesteur de boues et l’UASB cinétique intègrent ADM1. Le Bassin d’égalisation (*Equalization Tank*) contient un volume de liquide et la masse de chaque composé : avec une sortie en trop-plein, il reste plein, et avec une sortie pompée, son niveau suit le débit entrant moins le débit sortant. Le Décanteur primaire (*Primary Clarifier*), le Bassin de lagunage (*Stabilization Pond*), le séparateur API, le Contact au chlore (*Chlorine Contact*) et l’UASB empirique retardent leurs sorties du temps de séjour de leur volume,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


et les autres blocs suivent leur entrée à chaque pas.

