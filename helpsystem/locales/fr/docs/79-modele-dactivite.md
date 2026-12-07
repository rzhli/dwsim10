# Modèle d’activité

L’énergie de Gibbs d’excès du liquide est donnée par le modèle S-UNIFAC de Spiliotis et Tassios \[1\] sur l’eau, l’éthanol et les sucres, plus des termes de Margules ajustés pour les solutions de canne :



\[
\frac{G^{E}}{RT}=x_{U}\,\frac{G^{E}_{\text{S-UNIFAC}}}{RT}\Big|_{x'}+\sum_{\text{pairs }i,j}x_{i}x_{j}\left(A_{ji}x_{i}+A_{ij}x_{j}\right)
\]


S-UNIFAC est UNIFAC-LLE avec deux nouveaux groupes principaux : CHOH$_\text{sugar}$, avec les sous-groupes CH$_{2}$OH, CHOH$_\text{axial}$, CHOH$_\text{equatorial}$ et les sous-groupes COH des cétoses, et CH-O-CH pour la liaison glycosidique des disaccharides. Il est appliqué à l’eau, à l’éthanol et aux sucres renormalisés entre eux ($x'$), et $x_{U}$ est leur fraction molaire totale. Les cendres et les non-sucres organiques n’entrent que par les termes de Margules. Chaque paramètre de couple varie avec la température selon



\[
A=a+b\,\tau,\qquad\tau=\frac{1000}{T}-\frac{1000}{348.15}
\]








| Couple $i$/$j$ | $a_{ij}$ | $b_{ij}$ | $a_{ji}$ | $b_{ji}$ |
|:---|:--:|:--:|:--:|:--:|
| Eau / saccharose | $-2.7108$ | $-4.1875$ | $1.0568$ | $0.1547$ |
| Eau / cendres, eau / non-sucres organiques | $-19.5941$ | $-9.4816$ | $-1.7995$ | 0 |
| Saccharose / cendres, saccharose / non-sucres organiques | $-32.3125$ | $-21.937$ | $-3.5614$ | 0 |



Les termes eau-saccharose ont été ajustés sur la solubilité du saccharose dans l’eau de 0 à 100 °C \[2\], sur l’élévation du point d’ébullition de sirops de saccharose purs aux conditions de cuite (65 à 85 °C et 3 à 4.5 kg de saccharose par kg d’eau) \[3\] et sur l’activité de l’eau de solutions diluées \[4\]. Les termes des impuretés ont été ajustés sur le coefficient de solubilité de la mélasse de canne australienne (la corrélation SC-1 de Miller et Beath, telle que donnée par Broadfoot et Fraga \[6\]) et sur l’élévation du point d’ébullition de sirops de canne de pureté 60 à 90 \[3\]. Les impuretés sont réparties en cendres et en non-sucres organiques de la canne, et les sucres réducteurs pour moitié en glucose et pour moitié en fructose.

#### Cristallisation {#cristallisation-.unnumbered}

Le saccharose cristallise lorsque son activité dans le liquide atteint celle du solide,



\[
\ln\left(x\gamma\right)=-\frac{\Delta H_{f}}{RT}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta c_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


avec $T_{f}=459.15$ K, $\Delta H_{f}=57$ kJ/mol et $\Delta c_{p}=200.1$ J/(mol K), les valeurs du modèle S-UNIFAC. Le flash par défaut traite le solide, le liquide et la vapeur ensemble : un réchauffeur à la température d’ébullition d’une cuite donne la masse cuite avec ses cristaux, son eau mère et la vapeur qui s’en échappe.

