# Propriétés de transport

#### Masse volumique

###### *Phase liquide* {#phase-liquide-.unnumbered}

Pour les paquets de propriétés qui ne sont pas fondés sur une EOS, le volume molaire de la phase liquide est calculé avec l’équation de Rackett modifiée lorsque des données expérimentales ne sont pas disponibles ,



<a id="eq:liqdens"></a>

\[
V_{s}=\frac{RT_{C}}{P_{C}}Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},\tag{1}
\]








où:

$V_{s}$ Volume molaire saturé (m³/mol)

$T_{c}$ Température critique (K)

$P_{c}$ Pression critique (Pa)

$T_{r}$ Température réduite

$Z_{RA}$ Constante de Rackett du composant (ou du mélange)

$R$ Constante des gaz parfaits (8,314 J/\[mol.K\])



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Si $T\geqslant T_{cm},$ , la méthode de Rackett ne fournit pas de valeur pour $V_{s}$ et, dans ce cas, DWSIM utilise le facteur de compressibilité généré par l’EOS pour calculer la masse volumique de la phase liquide.*</span> |
> |:---|:--:|

Pour les mélanges, l’équation [1](#eq:liqdens) devient



\[
V_{s}=R\left(\sum\frac{x_{i}T_{c_{i}}}{P_{c_{i}}}\right)Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},
\]








avec $\:$ $T_{r}=T/T_{cm}$ , et





\[
T_{c_{m}}=\sum\sum\phi_{i}\phi_{j}T_{c_{ij}},
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]




\[
T_{c_{ij}}=\left[\frac{8\left(V_{c_{i}}V_{c_{j}}\right)^{1/2}}{\left(V_{c_{i}}^{1/3}+V_{c_{j}}^{1/3}\right)^{3}}\right]\left(T_{c_{i}}T_{c_{j}}\right)^{1/2},
\]








où:

$x_{i}$ Fraction molaire

$V_{c_{i}}$ Volume critique (m³/mol)



Si $Z_{RA}$ n’est pas disponible, il est calculé à partir du facteur acentrique du composant,



\[
Z_{RA}=0.2956-0.08775\omega,
\]


Si le composant (ou le mélange) n’est pas saturé, une correction est appliquée afin de tenir compte de l’effet de la pression sur le volume,



\[
V=V_{s}\left[1-\left(0.0861488+0.0344483\omega\right)\ln\frac{\beta+P}{\beta+P_{vp}}\right],
\]








avec





\[
\begin{eqnarray}
\frac{\beta}{P} & = & -1-9.070217\left(1-T_{r}\right)^{1/3}+62.45326\left(1-T_{r}\right)^{2/3}-135.1102\left(1-T_{r}\right)+ \\
 &  & +\exp\left(4.79594+0.250047\omega+1.14188\omega^{2}\right)\left(1-T_{r}\right)^{4/3},
\end{eqnarray}
\]








où:

$V$ Volume du liquide comprimé (m³/mol)

$P$ Pression (Pa)

$P_{vp}$ Pression de vapeur / pression du point de bulle (Pa)



Enfin, la masse volumique est calculée à partir du volume molaire par la relation suivante :



\[
\rho=\frac{MM}{1000V},
\]








où:

$\rho$ Masse volumique (kg/m³)

$V$ Volume spécifique du fluide (m³/mol)

$MM$ Masse molaire de la phase liquide (kg/kmol)



###### *Phase vapeur* {#phase-vapeur-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Pour le paquet de propriétés* Gaz parfait *(Property Package*), le facteur de compressibilité est considéré comme égal à 1.</span> |
> |:---|:--:|

La masse volumique de la phase vapeur est calculée à partir du facteur de compressibilité généré par le modèle d’EOS, selon l’équation suivante :



\[
\rho=\frac{MM\,P}{1000ZRT},
\]








où:

$\rho$ Masse volumique (kg/m³)

$MM$ Masse molaire de la phase vapeur (kg/kmol)

$P$ Pression (Pa)

$Z$ Facteur de compressibilité de la phase vapeur

$R$ Constante des gaz parfaits (8,314 J/\[mol.K\])

$T$ Température (K)



Pour les gaz parfaits, la même équation est utilisée, avec Z = 1.

###### *Mélange* {#mélange-.unnumbered}

S’il y a deux phases à la température et à la pression du système, la masse volumique du mélange est calculée par l’expression suivante :



\[
\rho_{m}=f_{l}\rho_{l}+f_{v}\rho_{v},
\]








où:

$\rho_{m,l,v}$ Masse volumique du mélange / de la phase liquide / de la phase vapeur (kg/m³)

$f_{l,v}$ Fraction volumique de la phase liquide / vapeur



#### Viscosité

###### *Phase liquide* {#phase-liquide-1-.unnumbered}

Lorsque des données expérimentales du mélange ne sont pas disponibles, la viscosité du mélange en phase liquide est estimée à l’aide d’une règle de mélange logarithmique :



\[
\eta_{L}=\exp\left(\sum_{i}x_{i}\ln\eta_{i}\right),
\]


où $\eta_{i}$ est la viscosité du liquide du composant pur à la température du système, évaluée à partir de la corrélation



\[
\eta=\exp\left(A+B/T+C\ln T+DT^{E}\right),
\]


où *A, B, C, D* et *E* sont des coefficients expérimentaux (ou générés par DWSIM dans le cas des pseudo-composés ou des composés hypothétiques).

###### *Phase vapeur* {#phase-vapeur-1-.unnumbered}

La viscosité de la phase vapeur est calculée en deux étapes. D’abord, lorsque des données expérimentales ne sont pas disponibles, la dépendance vis-à-vis de la température est donnée par l’équation de *Lucas* ,



\[
\eta\xi=\left[0,.807T_{r}^{0,618}-0.357\exp(-0.449T_{r})+0.34\exp(-4.058T_{r})+0.018\right]
\]




\[
\xi=0,176\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6},
\]








où

$\eta$ Viscosité ( $\mu P$ )

$T_{c},P_{c}$ Propriétés critiques du composant (ou du mélange)

$T_{r}$ Température réduite, $T/T_{c}$

$MM$ Masse molaire (kg/kmol)



Dans la seconde étape, la viscosité expérimentale ou calculée par la méthode de Lucas est corrigée pour tenir compte de l’effet de la pression, par la méthode de *Jossi-Stiel-Thodos* ,



\[
\begin{eqnarray}
\left[\left(\eta-\eta_{0}\right)\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6}+1\right]^{1/4} & = & 1.023+0.23364\rho_{r}+ \\
 & + & 0.58533\rho_{r}^{2}-0.40758\rho_{r}^{3}+0.093324\rho_{r}^{4},
\end{eqnarray}
\]








où

$\eta,\eta_{0}$ Viscosité corrigée / viscosité calculée par la méthode de Lucas ( $\mu P$ )

$T_{c},P_{c}$ Propriétés critiques du composant

$\rho_{r}$ Masse volumique réduite, $\rho/\rho_{c}=V/V_{c}$

$MM$ Masse molaire (kg/kmol)



Si la phase vapeur contient plus d’un composant, la viscosité est calculée par la même procédure, mais avec les propriétés requises calculées par une moyenne molaire.

#### Tension superficielle

Lorsque des données expérimentales ne sont pas disponibles, la tension superficielle de la phase liquide est calculée par une moyenne molaire des tensions individuelles des composants, qui sont calculées avec l’équation de *Brock*-*Bird* ,



\[
\frac{\sigma}{P_{c}^{2/3}T_{c}^{1/3}}=\left(0.132\alpha_{c}-0.279\right)\left(1-T_{r}\right)^{11/9}
\]




\[
\alpha_{c}=0.9076\left[1+\frac{T_{br}\ln(P_{c}/1.01325)}{1-T_{br}}\right],
\]








où

$\sigma$ Tension superficielle (N/m)

$T_{c}$ Température critique (K)

$P_{c}$ Pression critique (Pa)

$T_{br}$ Point d’ébullition normal réduit, $T_{b}/T_{c}$



#### Compressibilité isotherme

La compressibilité isotherme d’une phase donnée est calculée selon la définition thermodynamique :



\[
\beta=-\frac{1}{V}\frac{\partial V}{\partial P}
\]


L’expression ci-dessus est calculée rigoureusement par les équations d’état PR et SRK. Pour les autres modèles, une approximation numérique de la dérivée est utilisée.

#### Module de compressibilité

Le module de compressibilité (*Bulk Modulus*) d’une phase est défini comme l’inverse de la compressibilité isotherme :



\[
K=\frac{1}{\beta}
\]

