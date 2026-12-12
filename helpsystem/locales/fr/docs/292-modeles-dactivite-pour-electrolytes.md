# Modèles d’activité pour électrolytes

Les modèles pour électrolytes ajoutent une contribution électrostatique et, à l’usage, sont couplés à un équilibre de spéciation chimique qui est lui-même résolu par itération de Newton. Les dérivées analytiques des coefficients d’activité servent deux consommateurs. Le premier est ce solveur de spéciation, qui reçoit une jacobienne exacte au lieu d’une reconstruction par différences finies de tout le modèle à chaque itération. Le second est le paquet de propriétés lui-même : les dérivées des coefficients d’activité sont assemblées en dérivées des valeurs K, ce dont a besoin le solveur de colonnes rigoureux, et sont décrites dans la dernière sous-section ci-dessous.

#### UNIQUAC étendu (*Extended UNIQUAC*)

Le coefficient d’activité est constitué des termes combinatoire et résiduel d’UNIQUAC (comme ci-dessus) plus un terme électrostatique de Debye-Hückel. Le terme résiduel utilise $\psi_{ji}=\exp\!\big[-(u_{ji}-u_{ii})/T\big]$ avec $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ , de sorte qu’en écrivant $\Delta u_{ji}=u_{ji}-u_{ii}$ et $\Delta u_{ji}^{T}=u_{ji}^{T}-u_{ii}^{T}$ ,



<a id="eq:d-exu-dpsidt"></a>

\[
\frac{\partial\psi_{ji}}{\partial T}=\psi_{ji}\!\left(-\frac{\Delta u_{ji}^{T}}{T}+\frac{\Delta u_{ji}}{T^{2}}\right)\tag{1}
\]


ce qui alimente la dérivée par rapport à la température du terme résiduel d’UNIQUAC donnée plus haut. Le terme de Debye-Hückel est linéaire en le paramètre $A(T)$ , de sorte que $\ln\gamma_{i}^{\mathrm{DH}}=A(T)f_{i}(I_{x})$ et $\partial\ln\gamma_{i}^{\mathrm{DH}}/\partial T=(A'(T)/A(T))\ln\gamma_{i}^{\mathrm{DH}}$ . Ici $I_{x}=\tfrac{1}{2}\sum_{k}m_{k}z_{k}^{2}$ est la force ionique en molalité, $m_{k}=x_{k}/(x_{w}M_{w})$ , et, avec $s=\sqrt{I_{x}}$ , $b=1.5$ , $\beta=1+bs$ , les parties eau et ions sont $f_{w}=\tfrac{2M_{w}}{b^{3}}(1+bs-1/\beta-2\ln\beta)$ et $f_{i}=-z_{i}^{2}s/\beta$ . La dérivée par rapport à la composition intervient à travers $s$ :



<a id="eq:d-exu-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{w}^{\mathrm{DH}}}{\partial x_{k}} & =\frac{2AM_{w}s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}},\qquad\frac{\partial\ln\gamma_{i}^{\mathrm{DH}}}{\partial x_{k}}=-\frac{Az_{i}^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}\\
\frac{\partial s}{\partial x_{k}} & =\frac{1}{2s}\frac{\partial I_{x}}{\partial x_{k}},\qquad\frac{\partial I_{x}}{\partial x_{k}}=\frac{z_{k}^{2}}{2M_{w}x_{w}}-\frac{I_{x}\delta_{wk}}{x_{w}}
\end{aligned}\tag{2}
\]


La référence des ions à dilution infinie est constante vis-à-vis de la composition ; sa partie résiduelle dépend de la température, et sa dérivée par rapport à la température est soustraite pour les ions.

#### NRTL pour électrolytes (eNRTL) (*Electrolyte NRTL*)

Le coefficient d’activité eNRTL est la somme d’un terme à longue portée de Pitzer-Debye-Hückel et d’un terme à courte portée de composition locale. Ses paramètres d’interaction sont indépendants de la température, de sorte que la seule dépendance en température vient de la constante de Debye-Hückel $A_{\varphi}(T)\propto T^{-3/2}$ . Comme le terme à longue portée est linéaire en $A_{\varphi}$ , la dérivée par rapport à la température est exacte :



<a id="eq:d-enr-dt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{3}{2T}\,\ln\gamma_{i}^{\mathrm{LR}}\tag{3}
\]


La dérivée du terme à longue portée par rapport à la composition est explicite grâce à la force ionique en fraction molaire $I_{x}=\tfrac{1}{2}\sum_{k}x_{k}z_{k}^{2}$ (de sorte que $\partial I_{x}/\partial x_{k}=\tfrac{1}{2}z_{k}^{2}$ ) : avec $s=\sqrt{I_{x}}$ , $\rho=14.9$ , $\beta=1+\rho s$ et le préfacteur $P=(1000/M_{s})^{1/2}A_{\varphi}$ , les dérivées des ions et du solvant sont



<a id="eq:d-enr-lr"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{\mathrm{LR}}}{\partial x_{k}} & =-P\!\left[\frac{2z_{i}^{2}}{\beta}+\frac{(z_{i}^{2}-6I_{x})\beta-(z_{i}^{2}s-2I_{x}s)\rho}{\beta^{2}}\right]\!\frac{\partial s}{\partial x_{k}}\\
\frac{\partial\ln\gamma_{m}^{\mathrm{LR}}}{\partial x_{k}} & =(1000/M_{s})^{1/2}\,2A_{\varphi}M_{s}\frac{s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}
\end{aligned}\tag{4}
\]


Le terme à courte portée multipaire est une fonction explicite de la composition, construite uniquement à partir de sommes, de produits, de quotients et d’exponentielles ; sa dérivée par rapport à la composition est obtenue exactement, à la précision machine, par différentiation automatique en mode direct de la même expression, ce qui évite une dérivation manuelle sujette aux erreurs.

#### Des coefficients d’activité aux valeurs K

Les deux sous-sections ci-dessus donnent $\partial\ln\gamma_{i}/\partial T$ et $\partial\ln\gamma_{i}/\partial n_{j}$ pour les modèles eux-mêmes. Pour atteindre les valeurs K, il faut l’expression que le paquet évalue réellement autour d’eux, qui est définie par morceaux : un électrolyte aqueux comporte des espèces ioniques, des solutés au-dessus de leur température critique et des composés condensables ordinaires, et chacun prend une forme différente. En notant $m_{i}$ la molalité de l’espèce $i$ et $w$ la masse de solvant par mole de mélange,



<a id="eq:d-elec-phi"></a>

\[
\varphi_{i}^{L}=\begin{cases}
m_{i}\,\gamma_{i} & \text{ions and salts}\\
K_{H,i}(T)/P & \text{supercritical solutes}\\
\gamma_{i}\,P_{i}^{\mathrm{sat}}(T)/P & \text{condensable components}
\end{cases}\tag{5}
\]


Chaque branche est dérivée séparément. La molalité ne contient pas la température, donc pour un ion $\partial\ln\varphi_{i}/\partial T=\partial\ln\gamma_{i}/\partial T$ . Pour un composé condensable, la pression de vapeur contribue aussi, ce qui donne $\partial\ln\gamma_{i}/\partial T+\partial\ln P_{i}^{\mathrm{sat}}/\partial T$ . La branche supercritique n’a aucune dépendance vis-à-vis de la composition. Le dioxyde de carbone et le sulfure d’hydrogène sont l’exception qui mérite d’être citée : leurs constantes de Henry sont données par des corrélations explicites de la forme $\exp\!\left(a-b/T-c\ln T+eT\right)$ , dont la dérivée logarithmique $b/T^{2}-c/T+e$ est exacte. Les autres constantes de Henry et les pressions de vapeur proviennent de l’une des douzaines de corrélations propres à chaque composé et sont différenciées de façon centrée en température ; chacune est une fonction régulière d’une seule variable, de sorte que le résultat est pratiquement exact et n’est pas la même chose que de différencier une valeur K entière.

La dérivée par rapport à la composition suit la même séparation. Seule la branche ionique contient la composition en dehors du coefficient d’activité, à travers la molalité $m_{i}=x_{i}/w$ avec $w=\sum_{k\in\mathrm{solv}}x_{k}M_{k}$ . Sur la base du nombre total de moles qu’utilisent les solveurs, les deux termes unitaires de $\partial\ln x_{i}/\partial n_{j}$ et de $\partial\ln w/\partial n_{j}$ s’annulent et laissent



<a id="eq:d-elec-dlnm"></a>

\[
\frac{\partial\ln m_{i}}{\partial n_{j}}=\frac{\delta_{ij}}{x_{i}}-\begin{cases}
M_{j}/w & j\in\mathrm{solv}\\
0 & \text{otherwise}
\end{cases}\tag{6}
\]


La phase vapeur est idéale par défaut, auquel cas ses coefficients de fugacité sont des constantes et disparaissent ; avec l’option de gaz réel, elle suit Peng-Robinson et réutilise la forme explicite de la première section. Les dérivées des valeurs K découlent alors des relations générales de la section « Portée et notation ».

Un point pratique s’applique à tout modèle d’activité abordé de cette façon. La dérivée et la valeur doivent être évaluées à la même composition. Cela semble trivial, et c’est la façon la plus courante pour qu’une forme explicite par ailleurs correcte devienne fausse : un modèle qui renormalise la composition qu’on lui transmet, et qui est appelé au milieu d’une routine de dérivation ayant déjà lu la composition non normalisée, renverra une valeur sur une base et une dérivée sur une autre. L’écart est assez petit pour passer inaperçu lors d’une vérification rapide et assez grand pour gâcher une direction de Newton.

