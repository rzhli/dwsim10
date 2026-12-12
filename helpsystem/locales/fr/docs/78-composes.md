# Composés

Le paquet reconnaît les composés d’une solution sucrée par leur numéro CAS (ou leur nom) et attribue un rôle à chacun :

- **Eau** (*Water*) et **Ethanol** : solvants.

- **Sucrose** : le soluté qui cristallise.

- **Glucose** et **Fructose** : les sucres réducteurs. Ils restent dissous à toutes les concentrations, comme dans une usine de sucre brut.

- **Cane ash** et **Cane organic non-sugars** : les impuretés dissoutes, non volatiles, issues du dossier des composés supplémentaires.

- **Sugarcane fibre** et **Cane mud solids** : les solides insolubles issus du dossier des composés supplémentaires. Le paquet les maintient en phase solide.

Les autres composés (air, gaz de combustion) prennent un coefficient d’activité de un et restent dans la vapeur, de sorte que les fumées d’une chaudière à bagasse ou l’air d’un séchoir peuvent partager le schéma de procédé avec le jus.

Les quatre pseudo-composés de la canne se trouvent dans le dossier des composés supplémentaires (*Sugarcane fibre*, *Cane ash*, *Cane organic non-sugars* et *Cane mud solids*). La fibre est C$_{6}$H$_{8.94}$O$_{4.32}$, avec une enthalpie de formation tirée du pouvoir calorifique supérieur de la bagasse sèche \[5\], de sorte qu’elle peut brûler dans un réacteur. Les cendres ont la masse molaire du chlorure de potassium, les non-sucres organiques la formule de l’acide aconitique, et les solides de boue sont du quartz.

