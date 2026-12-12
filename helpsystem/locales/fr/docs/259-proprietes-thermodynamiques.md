# Propriétés thermodynamiques

#### Calcul des équilibres de phases

À l’équilibre vapeur-liquide (VLE), la fugacité de chaque composant est égale dans toutes les phases coexistantes :



<a id="eq:elv1"></a>

\[
f_{i}^{L}=f_{i}^{V}\tag{1}
\]


La fugacité d’un composant dans un mélange dépend de la température, de la pression et de la composition. Pour relier $f_{i}^{V}$ à ces variables, le coefficient de fugacité est défini par



\[
\phi_{i}=\frac{f_{i}^{V}}{y_{i}P},
\]


qui peut être calculé à partir de données PVT, couramment obtenues à partir d’une équation d’état. Pour un mélange de gaz parfaits, $\phi_{i}=1$ .

La fugacité du composant $i$ dans la phase liquide est reliée à la composition de cette phase par le coefficient d’activité $\gamma_{i}$ , qui est lui-même relié à $x_{i}$ et à la fugacité à l’état standard $f_{i}^{0}$ par



\[
\gamma_{i}=\frac{f_{i}^{L}}{x_{i}f_{i}^{0}}.
\]


La fugacité à l’état standard $f_{i}^{0}$ est la fugacité du composant pur $i$ à la température du système et à une pression et une composition de référence. Dans DWSIM, la fugacité à l’état standard de chaque composant est prise égale à celle du liquide pur à la température et à la pression du système (convention de Lewis-Randall).

Si une équation d’état est utilisée pour calculer les équilibres, la fugacité du $i$ -ième composant dans la phase liquide est calculée par



\[
\phi_{i}=\frac{f_{i}^{L}}{x_{i}P},
\]


avec le coefficient de fugacité $\phi_{i}$ calculé par l’EOS, tout comme pour le même composant dans la phase vapeur.

Le coefficient de fugacité du $i$ -ième composant, dans la phase liquide comme dans la phase vapeur, est obtenu à partir de la même équation d’état par les expressions suivantes


\[
\begin{eqnarray}
RT\ln\phi_{i}^{L} & = & \intop_{V^{L}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{L},
\end{eqnarray}
\]


\[
RT\ln\phi_{i}^{V}=\intop_{V^{V}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{V},
\]


où le facteur de compressibilité $Z$ est donné par



\[
Z^{L}=\frac{PV^{L}}{RT}
\]


\[
Z^{V}=\frac{PV^{V}}{RT}
\]


##### Modèles de calcul du coefficient de fugacité

###### *Équation d’état de Peng-Robinson* {#équation-détat-de-peng-robinson-.unnumbered}

L’équation de Peng-Robinson (PR) est une équation d’état cubique qui relie la température, la pression et le volume molaire pour les corps purs et les mélanges. Les équations d’état cubiques sont les modèles les plus simples capables de représenter à la fois les phases liquide et vapeur. L’EOS PR s’écrit


<a id="eq:PR"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)+b(V-b)}\tag{2}
\]








où

$P$ pression

$R$ constante universelle des gaz parfaits

$v$ volume molaire

$b$ paramètre de covolume (lié à la taille moléculaire)

$a$ paramètre d’attraction (lié aux forces intermoléculaires)



Pour les corps purs, les paramètres $a$ et $b$ sont donnés par :



\[
a(T)=[1+(0.37464+1.54226\omega-0.26992\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.07780(RT_{c})/P_{c}
\]








où

$\omega$ facteur acentrique

$T_{c}$ température critique

$P_{c}$ pression critique

$T_{r}$ température réduite, $T/Tc$



Pour les mélanges, l’équation[2](#eq:PR) est appliquée avec les paramètres moyens du mélange $a_{m}$ et $b_{m}$ calculés à partir des règles de mélange à un fluide de van der Waals :



<a id="eq:mixrule1"></a>

\[
a_{m}=\sum_{i}\sum_{j}x_{i}x_{j}\sqrt{(a_{i}a_{j})}(1-k_{ij})\tag{3}
\]




<a id="eq:mixrule2"></a>

\[
b_{m}=\sum_{i}x_{i}b_{i}\tag{4}
\]








où

$x_{i,j}$ fraction molaire du composant $i$ ou $j$ dans la phase (liquide ou vapeur)

$a_{i,j}$ constante $a$ du composant $i$ ou $j$

$b_{i,j}$ constante $b$ du composant $i$ ou $j$

$k_{ij}$ paramètre d’interaction binaire de la paire $i$ - $j$ (ajusté à des données VLE expérimentales)



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Les paramètres d’interaction binaire utilisés par DWSIM sont chargés depuis une banque de données (fichier) et peuvent être modifiés dans la fenêtre de configuration du Paquet de propriétés (Property Package*).</span> |
> |:---|:--:|

Le coefficient de fugacité obtenu à partir de l’EOS de Peng-Robinson est donné par



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{2\sqrt{2}B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+2,414B}{Z-0,414B}\right),
\]


où $Z$ est le facteur de compressibilité de la phase (liquide ou vapeur), obtenu en résolvant le polynôme cubique dérivé de l’équation [2](#eq:PR),



<a id="eq:PR_Z"></a>

\[
Z^{3}-(1-B)Z^{2}+(A-3B^{2}-2B)Z-(AB-B^{2}-2B)=0,\tag{5}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


###### *Équation d’état de Peng-Robinson (1978)* {#équation-détat-de-peng-robinson-1978-.unnumbered}

La version de 1978 de l’EOS PR introduit une modification du terme $a$ :

Si $\omega_{i}\leq0.491$ :



\[
c_{i}=0.37464+1.5422\omega_{i}-0.26992\omega_{i}^{2}
\]


Sinon :



\[
c_{i}=0.379642+1.48503\omega_{i}-0.164423\omega{}_{i}^{2}+0.016666\omega_{i}^{3}
\]




\[
a_{i}=[1+c_{i}(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]


###### *Équation d’état de Soave-Redlich-Kwong* {#équation-détat-de-soave-redlich-kwong-.unnumbered}

L’équation de Soave-Redlich-Kwong est également une équation d’état cubique en volume,



<a id="eq:SRK"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)},\tag{6}
\]


Les paramètres $a$ et $b$ sont donnés par :



\[
a(T)=[1+(0.48+1.574\omega-0.176\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.42747(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.08664(RT_{c})/P_{c}
\]


Les équations [3](#eq:mixrule1) et [4](#eq:mixrule2) sont utilisées pour calculer les paramètres du mélange. La fugacité est calculée par



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+B}{Z}\right)
\]


Le facteur de compressibilité de la phase $Z$ est obtenu à partir de l’équation [6](#eq:SRK),



<a id="eq:SRK_Z"></a>

\[
Z^{3}-Z^{2}+(A-B-B^{2})Z-AB=0,\tag{7}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


Les équations [5](#eq:PR_Z) et [7](#eq:SRK_Z), à basse température et basse pression, peuvent donner trois racines pour $Z$ . Dans ce cas, si les propriétés du liquide sont calculées, la plus petite racine est utilisée. Si la phase est une vapeur, la plus grande racine est utilisée. La racine restante n’a pas de sens physique ; à haute température et haute pression (conditions au-dessus du point pseudocritique), les équations [5](#eq:PR_Z) et [7](#eq:SRK_Z) ne donnent qu’une seule racine réelle.

###### *Peng-Robinson avec translation de volume* {#peng-robinson-avec-translation-de-volume-.unnumbered}

La translation de volume corrige une déficience bien connue des équations d’état cubiques à deux paramètres : la prédiction inexacte des volumes molaires du liquide. Une constante propre au composant est soustraite du volume molaire calculé par l’EOS :



\[
v=v^{EOS}-c,
\]


où $v=$ volume molaire corrigé, $v^{EOS}=$ volume calculé par l’EOS et $c=$ constante propre au composant. Ce décalage de volume équivaut à l’introduction d’un troisième paramètre dans l’EOS, mais il a la propriété importante que les conditions d’équilibre des phases (les égalités de fugacité) restent inchangées.

Il est aussi démontré que le VLE multicomposant reste inchangé lorsque le terme de décalage de volume *c* est introduit comme une moyenne en fractions molaires,



\[
v_{L}=v_{L}^{EOS}-\sum x_{i}c_{i}
\]


La translation de volume peut être appliquée à toute équation d’état cubique à deux paramètres, ce qui réduit sensiblement les erreurs de prédiction de la masse volumique du liquide inhérentes à tous ces modèles .

###### *Peng-Robinson-Stryjek-Vera* {#peng-robinson-stryjek-vera-.unnumbered}







PRSV1



Une modification du terme d’attraction de l’équation d’état de Peng-Robinson publiée par Stryjek et Vera en 1986 (PRSV) a nettement amélioré la précision du modèle en introduisant un paramètre ajustable de corps pur et en modifiant l’ajustement polynomial du facteur acentrique.

La modification est :



\[
\kappa=\kappa_{0}+\kappa_{1}\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


où $\kappa_{1}$ est un paramètre ajustable de corps pur. Stryjek et Vera ont publié dans leur article original des paramètres de corps purs pour de nombreux composés présentant un intérêt industriel.







PRSV2



Une modification ultérieure publiée en 1986 (PRSV2) a encore amélioré la précision du modèle en introduisant deux paramètres supplémentaires de corps pur dans la modification précédente du terme d’attraction.

La modification est :



\[
\kappa=\kappa_{0}+\left[\kappa_{1}+\kappa_{2}\left(\kappa_{3}-T_{r}\right)\left(1-T_{r}^{0}.5\right)\right]\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


où $\kappa_{1}$ , $\kappa_{2}$ et $\kappa_{3}$ sont des paramètres ajustables de corps pur.

PRSV2 est particulièrement avantageux pour les calculs de VLE. Bien que PRSV1 offre un avantage sur le modèle de Peng-Robinson pour décrire le comportement thermodynamique, il n’est encore pas assez précis, en général, pour les calculs d’équilibre de phases. Le comportement fortement non linéaire des méthodes de calcul d’équilibre de phases tend à amplifier des erreurs qui seraient autrement acceptablement petites. Il est donc recommandé d’utiliser PRSV2 pour les calculs d’équilibre lorsque l’on applique ces modèles à une conception. Cependant, une fois l’état d’équilibre déterminé, les valeurs thermodynamiques propres à chaque phase à l’équilibre peuvent être déterminées par l’un de plusieurs modèles plus simples avec une précision raisonnable.

##### Modèles de Chao-Seader et de Grayson-Streed

Chao-Seader () et Grayson-Streed () sont des modèles semi-empiriques plus anciens. La corrélation de Grayson-Streed est une extension de la méthode de Chao-Seader, particulièrement applicable à l’hydrogène. Dans DWSIM (*In DWSIM*), seules les valeurs d’équilibre produites par ces corrélations sont utilisées dans les calculs. La méthode de Lee-Kesler sert à déterminer l’enthalpie et l’entropie des phases liquide et vapeur.

###### *Chao Seader* {#chao-seader-.unnumbered}

Cette méthode est applicable aux systèmes d’hydrocarbures lourds à des pressions inférieures à 10 342 kPa (1 500 psia) et à des températures comprises entre -18 °C et 260 °C.

###### *Grayson Streed* {#grayson-streed-.unnumbered}

Recommandé pour simuler des systèmes d’hydrocarbures lourds à forte teneur en hydrogène.

##### Modèles de calcul du coefficient d’activité de la phase liquide

Le coefficient d’activité $\gamma_{i}$ quantifie l’écart du composant $i$ en phase liquide par rapport au comportement d’une solution idéale (loi de Raoult). Dans une solution idéale, l’enthalpie de mélange est nulle et toutes les interactions intermoléculaires sont identiques ; le coefficient d’activité est égal à l’unité pour chaque composant. Les mélanges non idéaux exigent $\gamma_{i}\neq1$ afin de corriger la concentration effective. Le coefficient d’activité est défini formellement par



\[
\gamma_{i}=[\frac{\partial(nG^{E}/RT)}{\partial n{}_{i}}]_{P,T,n_{j\neq i}}
\]


où $G^{E}$ représente l’énergie de Gibbs d’excès de la solution liquide, qui mesure l’écart de la solution par rapport au comportement idéal. Pour une solution idéale, $\gamma_{i}$ = 1. Des expressions de $G^{E}/RT$ fournissent les valeurs des coefficients d’activité.

###### *Modèles UNIQUAC et UNIFAC* {#modèles-uniquac-et-unifac-.unnumbered}

Le modèle UNIQUAC (Universal Quasi-Chemical) exprime l’énergie de Gibbs d’excès adimensionnelle $g\equiv G^{E}/RT$ comme la somme de deux contributions : un terme combinatoire $g^{C}$ qui rend compte des différences de taille et de forme moléculaires, et un terme résiduel $g^{R}$ qui rend compte des interactions énergétiques entre molécules :



\[
g\equiv g^{C}+g^{R}
\]


La fonction $g^{C}$ ne contient que des paramètres d’espèces pures, tandis que la fonction $g^{R}$ incorpore deux paramètres binaires pour chaque paire de molécules. Pour un système multicomposant,


\[
g^{C}=\sum_{i}x_{i}\ln\phi_{i}/x_{i}+5\sum_{i}q_{i}x_{i}\ln\theta_{i}/\phi_{i}
\]


et



\[
g^{R}=-\sum_{i}q_{i}x_{i}\ln(\sum_{j}\theta_{j}\tau_{j}i)
\]


où



\[
\phi_{i}\equiv(x_{i}r_{i})/(\sum_{j}x_{j}r_{j})
\]


et



\[
\theta_{i}\equiv(x_{i}q_{i})/(\sum_{j}x_{j}q_{j})
\]


L’indice $i$ désigne l’espèce, et $j$ est un indice qui représente toutes les espèces, y compris $i$ . Toutes les sommes portent sur toutes les espèces. Notez que $\tau_{ij}\neq\tau_{ji}$ . Lorsque $i=j$ , $\tau_{ii}=\tau_{jj}=1$ . Dans ces équations, $r_{i}$ (un volume moléculaire relatif) et $q_{i}$ (une surface moléculaire relative) sont des paramètres d’espèces pures. L’influence de la température dans $g$ intervient par l’intermédiaire des paramètres $\tau_{ij}$ , qui dépendent de la température :



\[
\tau_{ij}=\exp(u_{ij}-u_{jj})/RT
\]


Ainsi, les paramètres UNIQUAC sont des valeurs de $(u_{ij}-u_{jj})$ .

Une expression de $\gamma_{i}$ s’obtient en appliquant la relation suivante :



<a id="eq:gamaiuniquac"></a>

\[
\ln\gamma_{i}=\left[\partial(nG^{E}/RT)/\partial n_{i}\right]{}_{(P,T,n_{j\neq i})}\tag{8}
\]


Le résultat est représenté par les équations suivantes :



\[
\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}
\]




<a id="eq:gic"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})\tag{9}
\]




<a id="eq:ric"></a>

\[
\ln\gamma_{i}^{R}=q_{i}(1-\ln s_{i}-\sum_{j}\theta_{j}\tau_{ij}/s_{j})\tag{10}
\]


où



<a id="eq:ji"></a><a id="eq:li"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}/(\sum_{j}r_{j}x_{j})\tag{11}\\
L=q_{i}/(\sum_{j}q_{j}x_{j})\tag{12}
\end{eqnarray}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]


De nouveau, l’indice $i$ désigne l’espèce, $j$ et $l$ sont des indices qui représentent toutes les espèces, y compris $i$ . Toutes les sommes portent sur toutes les espèces, et $\tau_{ij}=1$ pour $i=j$ . Les valeurs des paramètres $(u_{ij}-u_{jj})$ sont obtenues par régression de données binaires VLE/LLE.

La méthode UNIFAC d’estimation des coefficients d’activité repose sur l’idée qu’un mélange liquide peut être considéré comme une solution de ses propres molécules. Ces unités structurales sont appelées sous-groupes. Le plus grand avantage de cette méthode est qu’un nombre relativement petit de sous-groupes peut être combiné pour former un très grand nombre de molécules.

Les coefficients d’activité ne dépendent pas seulement des propriétés des sous-groupes, mais aussi des interactions entre ces groupes. Des sous-groupes semblables sont rattachés à un groupe principal, comme « CH2 », « OH », « ACH » etc. ; l’identification des groupes principaux n’est que descriptive. Tous les sous-groupes qui appartiennent au même groupe principal sont considérés comme identiques vis-à-vis de l’interaction entre groupes. Par conséquent, les paramètres qui caractérisent les interactions entre les groupes sont identifiés par des paires de groupes principaux.

La méthode UNIFAC repose sur l’équation UNIQUAC, où les coefficients d’activité sont donnés par l’équation [8](#eq:gamaiuniquac). Appliquées à une solution de groupes, les équations [9](#eq:gic) et [10](#eq:ric) s’écrivent sous la forme :



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




\[
\ln\gamma_{i}^{R}=q_{i}(1-\sum_{k}(\theta_{k}\beta_{ik}/s_{k})-e_{ki}ln\beta_{ik}/s_{k})
\]


Les paramètres $J_{i}$ et $L_{i}$ sont toujours donnés par les éq. [11](#eq:ji) et [12](#eq:li). De plus, les définitions suivantes s’appliquent :


\[
r_{i}=\sum_{k}\nu_{k}^{(i)}R_{k}
\]




\[
q_{i}=\sum_{k}\nu_{k}^{(i)}Q_{k}
\]




\[
e_{ki}=(\nu_{k}^{(i)}Q_{k})/q_{i}
\]




\[
\beta_{ik}=\sum_{m}e_{mk}\tau_{mk}
\]




\[
\theta_{k}=(\sum_{i}x_{i}q_{i}e_{ki})/(\sum_{i}x_{j}q_{j})
\]




\[
s_{k}=\sum_{m}\theta_{m}\tau_{mk}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]




\[
\tau_{mk}=\exp(-a_{mk})/T
\]


L’indice $i$ désigne l’espèce, et $j$ est un indice qui parcourt toutes les espèces. L’indice $k$ désigne les sous-groupes, et $m$ est un indice qui parcourt tous les sous-groupes. Le paramètre $\nu_{k}^{(i)}$ est le nombre de sous-groupes $k$ dans une molécule de l’espèce $i$ . Les valeurs des paramètres de sous-groupes $R_{k}$ et $Q_{k}$ et des paramètres d’interaction $-a_{mk}$ sont obtenues dans la littérature.

###### ***Modèle UNIFAC modifié (Dortmund)*** {#modèle-unifac-modifié-dortmund-.unnumbered}

Le modèle UNIFAC, bien qu’il soit largement utilisé dans diverses applications, a certaines limites qui sont, d’une certaine façon, inhérentes au modèle. Certaines de ces limites sont :

1.  UNIFAC n’est pas capable de distinguer certains types d’isomères.

2.  L’approche $\gamma-\phi$ limite l’utilisation d’UNIFAC aux applications dans la plage de pression de 10-15 atm.

3.  La température est limitée à la plage d’environ 275-425 K.

4.  Les gaz non condensables et les composants supercritiques ne sont pas inclus.

5.  Les effets de proximité ne sont pas pris en compte.

6.  Les paramètres de l’équilibre liquide-liquide sont différents de ceux de l’équilibre vapeur-liquide.

7.  Les polymères ne sont pas inclus.

8.  Les électrolytes ne sont pas inclus.

Certaines de ces limites peuvent être surmontées. L’insensibilité à certains types d’isomères peut être éliminée par un choix soigneux des groupes utilisés pour représenter les molécules. Le fait que les paramètres de l’équilibre liquide-liquide soient différents de ceux de l’équilibre vapeur-liquide ne semble pas avoir de solution théorique à ce jour. Une solution consiste à utiliser les données des deux équilibres pour déterminer les paramètres, comme dans un modèle UNIFAC modifié. Les limites sur la pression et la température peuvent être surmontées si le modèle UNIFAC est utilisé avec des équations d’état, qui apportent avec elles les dépendances vis-à-vis de la pression et de la température.

Ces limites du modèle UNIFAC original ont conduit plusieurs auteurs à proposer des modifications à la fois de la partie combinatoire et de la partie résiduelle. Pour modifier la partie combinatoire, la base est la suggestion de Kikic et al. (1980) selon laquelle la correction de Staverman-Guggenheim sur le terme original de Flory-Huggins est très petite et peut, dans la plupart des cas, être négligée. En conséquence, cette correction a été retirée empiriquement du modèle UNIFAC. Parmi ces modifications, celle proposée par Gmehling et ses collaborateurs \[Weidlich et Gmehling, 1986 ; Weidlich et Gmehling, 1987 ; Gmehling et al., 1993\], connue sous le nom de modèle UNIFAC-Dortmund, est l’une des plus prometteuses. Dans ce modèle, la partie combinatoire de l’UNIFAC original est remplacée par :



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




<a id="eq:ji2"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}^{3/4}/(\sum_{j}r_{j}^{3/4}x_{j})\tag{13}
\end{eqnarray}
\]


où les autres grandeurs sont définies de la même façon que dans l’UNIFAC original. Ainsi, la correction de Staverman-Guggenheim est retirée empiriquement du modèle. Il est important de noter que, dans le modèle UNIFAC-Dortmund, les grandeurs $R_{k}$ et $Q_{k}$ ne sont plus calculées d’après le volume et la surface de van der Waals, comme proposé par Bondi (1968), mais sont des paramètres ajustables supplémentaires du modèle.

La partie résiduelle est toujours donnée par la solution de groupes, comme dans l’UNIFAC original, mais les paramètres d’interaction entre groupes sont maintenant considérés comme dépendant de la température, selon :



\[
\tau_{mk}=\exp(-a_{mk}^{(0)}+a_{mk}^{(1)}T+a_{mk}^{(2)}T^{2})/T
\]


Ces paramètres doivent être estimés à partir de données expérimentales d’équilibre de phases. Gmehling et al. (1993) ont présenté un tableau de paramètres pour 45 groupes principaux, ajustés à partir de données d’équilibre vapeur-liquide, d’enthalpies d’excès, de coefficients d’activité à dilution infinie et d’équilibre liquide-liquide. enthalpie et entropie du liquide et de la vapeur.

###### *Modèle UNIFAC modifié (NIST)* {#modèle-unifac-modifié-nist-.unnumbered}

Ce modèle est semblable à l’UNIFAC modifié (Dortmund), avec de nouveaux paramètres UNIFAC modifiés rapportés pour 89 groupes principaux et 984 interactions groupe-groupe à partir de données d’équilibre de phases évaluées de façon critique, dont l’équilibre vapeur-liquide (VLE), l’équilibre liquide-liquide (LLE), l’équilibre solide-liquide (SLE), l’enthalpie d’excès (HE), le coefficient d’activité à dilution infinie (AINF) et la capacité calorifique d’excès (CPE). Un nouveau cadre algorithmique d’évaluation de la qualité des données d’équilibre de phases a été appliqué pour qualifier la cohérence des données et écarter les données éventuellement erronées. Une amélioration substantielle par rapport aux versions précédentes d’UNIFAC est observée grâce à l’inclusion de données expérimentales de publications récentes et à une pondération appropriée fondée sur une procédure d’évaluation de la qualité. Les systèmes qui demandent une vérification supplémentaire des données d’équilibre de phases ont été identifiés là où le nombre de points expérimentaux est insuffisant ou là où les données existantes sont contradictoires.

###### *Modèle NRTL* {#modèle-nrtl-.unnumbered}

Wilson (1964) a présenté un modèle reliant $g^{E}$ à la fraction molaire, fondé principalement sur des considérations moléculaires, en utilisant le concept de composition locale. Fondamentalement, le concept de composition locale établit que la composition du système au voisinage d’une molécule donnée n’est pas égale à la composition globale du système, en raison des forces intermoléculaires.

L’équation de Wilson fournit une bonne représentation de l’énergie libre de Gibbs d’excès pour une variété de mélanges, et elle est particulièrement utile dans les solutions de composés polaires ou à tendance à l’association dans des solvants apolaires, où l’équation de Van Laar ou celle de Margules ne suffisent pas. L’équation de Wilson a l’avantage de s’étendre facilement aux solutions multicomposants mais présente deux inconvénients : le premier, le moins important, est que les équations ne sont pas applicables aux systèmes où les logarithmes des coefficients d’activité, tracés en fonction de *x*, présentent un maximum ou un minimum. Toutefois, ces systèmes ne sont pas courants. Le second, un peu plus sérieux, est que le modèle de Wilson n’est pas capable de prédire la miscibilité limitée, c’est-à-dire qu’il n’est pas utile pour les calculs LLE.

Renon et Prausnitz ont développé l’équation *NRTL* *(Non-Random, Two-Liquid)* fondée sur le concept de composition locale mais, contrairement au modèle de Wilson, le modèle NRTL est applicable aux systèmes à miscibilité partielle. L’équation du modèle est :



\[
\ln\gamma_{i}=\frac{\underset{j=1}{\overset{n}{\sum}}\tau_{ji}x_{j}G_{ji}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{ki}}+\underset{j=1}{\overset{n}{\sum}}\frac{x_{j}G_{ij}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\left(\tau_{ij}-\frac{\underset{m=1}{\overset{n}{\sum}}\tau_{mj}x_{m}G_{mj}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\right),
\]




\[
G_{ij}=exp(-\tau_{ij}\alpha_{ij}),
\]




\[
\tau_{ij}=a_{ij}/RT,
\]


\
où







$\gamma_{i}$ Coefficient d’activité du composant *i*

$x_{i}$ Fraction molaire du composant *i*

$a_{ij}$ Paramètre d’interaction entre *i-j* $(a_{ij}\neq a_{ji})$ (cal/mol)

$T$ Température (K)

$\alpha_{ij}$ paramètre de non-aléatoire de la paire *i-j* $(\alpha_{ij}=\alpha_{ji})$



La signification de $G_{ij}$ est semblable à celle de $\Lambda_{ij}$ dans l’équation de Wilson, c’est-à-dire que ce sont des paramètres énergétiques caractéristiques de l’interaction *ij*. Le paramètre est lié au caractère non aléatoire du mélange, c’est-à-dire au fait que les composants du mélange ne sont pas répartis au hasard mais suivent un motif dicté par la composition locale. Lorsqu’il est nul, le mélange est complètement aléatoire, et l’équation se réduit à l’équation de Margules à deux suffixes.

Pour les systèmes idéaux ou modérément idéaux, le modèle NRTL n’offre pas beaucoup d’avantages par rapport à Van Laar et à Margules à trois suffixes, mais pour les systèmes fortement non idéaux, cette équation peut fournir une bonne représentation des données expérimentales, bien que des données de bonne qualité soient nécessaires pour estimer les trois paramètres requis.

#### Enthalpie, entropie et capacités calorifiques

###### *Peng-Robinson, Soave-Redlich-Kwong* {#peng-robinson-soave-redlich-kwong-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Les valeurs de $H^{id}$ sont calculées à partir de la capacité calorifique du gaz parfait. Pour les mélanges, une moyenne molaire est utilisée.*</span> <span class="sans-serif">*La valeur calculée par l’EOS est celle de la phase, indépendamment du nombre de composants présents dans le mélange.*</span> |
> |:---|:--:|

Pour les équations d’état cubiques, l’enthalpie, l’entropie et les capacités calorifiques sont calculées à l’aide de *fonctions d’écart*, qui quantifient la différence entre la propriété du fluide réel et celle du mélange de gaz parfaits correspondant à la même température et à la même composition. Les fonctions d’écart sont définies par ,



\[
\frac{H-H^{id}}{RT}=X;\:\frac{S-S^{id}}{R}=Y
\]


Les valeurs de $X$ et de $Y$ sont calculées par les EOS PR et SRK, selon le tableau [1](#tab:Entalpia/Entropia-por-equações) :\



<a id="tab:Entalpia/Entropia-por-equações"></a>



|  |  |  |
|:--:|:--:|:--:|
|  | <span class="roman">$\frac{H-H^{id}}{RT}$</span> | $\frac{S-S^{id}}{R}$ |
| PR | $Z-1-\frac{1}{2^{1,5}bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{2^{1,5}bRT}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | <span class="roman">$\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$</span> | $\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$ |
| SRK | $Z-1-\frac{1}{bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{B}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | $\times\ln\left[1+\frac{b}{V}\right]$ | $\times\ln\left[1+\frac{B}{Z}\right]$ |

Tableau 1: Calcul de l’enthalpie et de l’entropie avec une EOS



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Dans DWSIM, $P_{o}$ = 1 atm.*</span> |
> |:---|:--:|

Les capacités calorifiques sont obtenues directement à partir de l’EOS, au moyen des relations thermodynamiques suivantes :



\[
C_{p}-C_{p}^{id}=T\intop_{\infty}^{V}\left(\frac{\partial^{2}P}{\partial T^{2}}\right)dV-\frac{T(\partial P/\partial T)_{V}^{2}}{(\partial P/\partial V)_{T}}-R
\]




\[
C_{p}-C_{v}=-T\frac{\left(\frac{\partial P}{\partial T}\right)_{V}^{2}}{\left(\frac{\partial P}{\partial V}\right)_{T}}
\]


###### *Lee-Kesler* {#lee-kesler-.unnumbered}

Les enthalpies, les entropies et les capacités calorifiques sont calculées par le modèle de Lee-Kesler au moyen des équations suivantes :



<a id="eq:LKH"></a>

\[
\frac{H-H^{id}}{RT_{c}}=T_{r}\left(Z-1-\frac{b_{2}+2b_{3}/T_{r}+3b_{4}/T_{r}^{2}}{T_{r}V_{r}}-\frac{c_{2}-3c_{3}/T_{r}^{2}}{2T_{r}V_{r}^{2}}+\frac{d_{2}}{5T_{r}V_{r}^{2}}+3E\right)\tag{14}
\]




\[
\frac{S-S^{id}}{R}+\ln\left(\frac{P}{P_{0}}\right)=\ln Z-\frac{b_{2}+b_{3}/T_{r}^{2}+2b_{4}/T_{r}^{3}}{V_{r}}-\frac{c_{1}-2c_{3}/T_{r}^{3}}{2V_{r}^{2}}+\frac{d_{1}}{5V_{r}^{5}}+2E
\]




\[
\frac{C_{v}-C_{v}^{id}}{R}=\frac{2\left(b_{3}+3b_{4}/T_{r}\right)}{T_{r}^{2}V_{r}}-\frac{3c_{3}}{T_{r}^{3}V_{r}^{2}}-6E
\]




\[
\frac{C_{p}-C_{p}^{id}}{R}=\frac{C_{v}-C_{v}^{id}}{R}-1-T_{r}\frac{\left(\frac{\partial P_{r}}{\partial T_{r}^{}}\right)_{V_{r}}^{2}}{\left(\frac{\partial P_{r}}{\partial V_{r}}\right)_{T_{r}}}
\]




\[
E=\frac{c_{4}}{2T_{r}^{3}\gamma}\left[\beta+1-\left(\beta+1+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)\right]
\]


> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Une méthode itérative est nécessaire pour calculer $V_{r}$ . L’utilisateur doit toujours surveiller les valeurs générées par DWSIM afin de détecter d’éventuels problèmes dans les facteurs de compressibilité générés par le modèle de Lee-Kesler.*</span> |
> |:---|:--:|



\[
Z=\frac{P_{r}V_{r}}{T_{r}}=1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)
\]




\[
B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}
\]




\[
C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}
\]




\[
D=d_{1}+d_{2}/T_{r}
\]


Chaque propriété doit être calculée à partir de deux fluides distincts du fluide principal, l’un simple et l’autre de référence. Par exemple, pour le facteur de compressibilité,



\[
Z=Z^{(0)}+\frac{\omega}{\omega^{(r)}}\left(Z^{(r)}-Z^{(0)}\right),
\]


où l’exposant $(0)$ se rapporte au fluide simple tandis que l’exposant $(r)$ se rapporte au fluide de référence. Ainsi, le calcul d’une propriété par le modèle de Lee-Kesler doit suivre la séquence ci-dessous (exemple du calcul de l’enthalpie) :

1.  $V_{r}$ et $Z^{(0)}$ sont calculés pour le fluide simple aux $T_{r}$ et $P_{r}$ du fluide, en utilisant l’équation [14](#eq:LKH) et avec les constantes du fluide simple, comme indiqué dans le tableau [2](#tab:Constantes-para-o) ; $(H-H^{0})/RT_{c}$ est alors calculé. Ce terme est $\left[(H-H^{0})/RT_{c}\right]^{(0)}$ . Dans ce calcul, $Z$ dans l’équation [14](#eq:LKH) est $Z^{(0)}$ .

2.  L’étape 1 est répétée, avec les mêmes $T_{r}$ et $P_{r}$ , mais en utilisant les constantes du fluide de référence comme indiqué dans le tableau [2](#tab:Constantes-para-o). Avec ces valeurs, l’équation [14](#eq:LKH) permet de calculer $\left[(H-H^{0})/RT_{c}\right]^{(r)}$ . Dans cette étape, $Z$ dans l’équation [14](#eq:LKH) est $Z^{(r)}$ .

3.  Enfin, on détermine l’enthalpie résiduelle du fluide étudié par



\[
\begin{eqnarray}
\left[(H-H^{0})/RT_{c}\right] & = & \left[(H-H^{0})/RT_{c}\right]^{(0)}+ \\
 &  & \frac{\omega}{\omega^{(r)}}\left(\left[(H-H^{0})/RT_{c}\right]^{(r)}-\left[(H-H^{0})/RT_{c}\right]^{(0)}\right),
\end{eqnarray}
\]


où $\omega^{(r)}=0,3978$ .\



<a id="tab:Constantes-para-o"></a>



|                       |               |                     |
|:---------------------:|:-------------:|:-------------------:|
|       Constante       | Fluide simple | Fluide de référence |
|       $b_{1}$       |   0.1181193   |      0.2026579      |
|       $b_{2}$       |   0.265728    |      0.331511       |
|       $b_{3}$       |   0.154790    |      0.027655       |
|       $b_{4}$       |   0.030323    |      0.203488       |
|       $c_{1}$       |   0.0236744   |      0.0313385      |
|       $c_{2}$       |   0.0186984   |      0.0503618      |
|       $c_{3}$       |      0.0      |      0.016901       |
|       $c_{4}$       |   0.042724    |      0.041577       |
| $d_{1}\times10^{4}$ |    0155488    |       0.48736       |
| $d_{2}\times10^{4}$ |   0.623689    |      0.0740336      |
|       $\beta$       |    0.65392    |        1.226        |
|      $\gamma$       |   0.060167    |       0.03754       |

Tableau 2: Constantes du modèle de Lee-Kesler



#### Vitesse du son

La vitesse du son dans une phase donnée est calculée par les équations suivantes :



\[
c=\sqrt{\frac{K}{\rho}},
\]








où:

$c$ Vitesse du son (m/s)

$K$ Module de compressibilité (Pa)

$\rho$ Masse volumique de la phase (kg/m³)



#### Coefficient de Joule-Thomson

En thermodynamique, l’effet Joule-Thomson (aussi appelé effet Joule-Kelvin, effet Kelvin-Joule ou détente de Joule-Thomson) décrit la variation de température d’un gaz réel ou d’un liquide lorsqu’il est forcé à travers une vanne ou un bouchon poreux en restant isolé de sorte qu’aucune chaleur n’est échangée avec l’environnement. Ce procédé est appelé laminage ou procédé de Joule-Thomson. À température ambiante, tous les gaz sauf l’hydrogène, l’hélium et le néon se refroidissent lors de la détente par le procédé de Joule-Thomson. La vitesse de variation de la température par rapport à la pression dans un procédé de Joule-Thomson est le coefficient de Joule-Thomson.

Le coefficient de Joule-Thomson d’une phase donnée est calculé par la définition suivante :



\[
\mu=\left(\frac{\partial T}{\partial P}\right)_{H},
\]


Le coefficient JT est calculé rigoureusement par les équations d’état PR et SRK, tandis que la corrélation de Goldzberg est utilisée pour tous les autres modèles,



\[
\mu=\frac{0.0048823T_{pc}\left(18/T_{pr}^{2}-1\right)}{P_{pc}C_{p}\gamma},
\]


pour les gaz, et



\[
\mu=-\frac{1}{\rho C_{p}},
\]


pour les liquides.

