# Courants de jus dans le paquet Solutions sucrées

Le jus d’orange n’a pas besoin de paquet propre. Le paquet Solutions sucrées reconnaît les composés du jus par leurs rôles :







| Rôle | Composés | Traitement |
|:---|:---|:---|
| Acide citrique | Citric acid (juice) | solide dissous, terme de Margules avec l’eau |
| Non-sucres du jus | Orange Juice Non-Sugars | solide dissous, terme de Margules avec l’eau |
| Solides insolubles | Orange Pulp Solids | toujours solides, en dehors du modèle liquide |
| Arôme | méthanol, acétaldéhyde, les esters, les aldéhydes, le linalol et les terpènes, lorsque le composé a une pression de vapeur | soluté de Henry dans l’eau du jus |



L’eau, les sucres et l’éthanol conservent leurs rôles, et l’éthanol conserve son NRTL avec l’eau, de sorte que les cas de canne et de maïs ne changent pas. L’acide citrique et les non-sucres comptent dans le Brix.

**Acide citrique :** une constante de Margules avec l’eau, $g/RT = x_w x_c A (x_w + x_c)$ avec $A = -3.9624$, ajustée sur l’activité de l’eau aux 28 points de congélation d’Apelblat et Manzurola \[5\] de 0.05 à 4.5 mol/kg. L’activité de l’eau s’écarte de 0.0013 en moyenne et de 0.0034 au maximum.

**Non-sucres du jus :** un jus est écrit avec les sucres et l’acide du concentré Valencia de Floride de Chen et al. \[6\] comme 94 % de ses solides solubles et 6 % de non-sucres. Leur constante, $A = -0.5587$, est ajustée sur l’élévation du point d’ébullition du jus d’orange de Moresi et Spinosi \[7\] de 40 à 65 Brix :







| Brix | Paquet  | Moresi et Spinosi \[7\] | Courbe de congélation de Chen \[6\] |
|:----:|:-------:|:-----------------------:|:-----------------------------------:|
|  12  | 0.27 °C |         0.37 °C         |               0.30 °C               |
|  40  | 1.51 °C |         1.79 °C         |               1.56 °C               |
|  60  | 4.01 °C |         4.07 °C         |               3.68 °C               |
|  65  | 5.21 °C |         4.90 °C         |               4.61 °C               |



**Composés d’arôme :** les composés d’arôme et le solvant aqueux $S$ (l’eau et tous les solides dissous) forment un terme d’énergie de Gibbs d’excès,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


avec $H_{px}$ la constante de Henry en base de fraction molaire et $p^*$ la pression de vapeur du composé. À dilution infinie dans l’eau, la pression partielle du composé est $x_a H_{px,a}$, quelle que soit sa propre pression de vapeur. Dans une phase huile ($x_S$ proche de zéro), les composés d’arôme se mélangent idéalement et rejettent l’eau, de sorte que le d-limonène et l’eau se séparent en deux liquides. Les constantes de Henry du méthanol, de l’acétate d’éthyle et du butyrate d’éthyle sont des ajustements sur des coefficients d’activité à dilution infinie mesurés \[8, 9\] ; les autres suivent van ’t Hoff à partir des valeurs recommandées de Sander \[10\].

Au-dessus de 330 K, les constantes de Henry extrapolent leur pente à 298 K, ce qui surestime la volatilité des alcools au premier effet d’un évaporateur de 27 à 51 %. Les blocs le signalent dans leurs notes.

Lorsqu’un courant contient des composés du jus d’orange, le paquet écrit les propriétés de courant *Orange: ...* après chaque calcul (le Brix du sérum, l’acidité, le rapport Brix/acide, les solides insolubles, l’huile récupérable, l’éthanol et le débit de solides solubles), de sorte que les ajustements, les spécifications et le tableur peuvent les lire.

