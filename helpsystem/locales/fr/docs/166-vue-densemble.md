# Vue d’ensemble

Les outils pour engrais modélisent les trois grands procédés azotés et phosphatés : l’urée sur la boucle de stripage au CO<sub>2</sub>, l’acide phosphorique par voie humide selon le procédé dihydrate, et le nitrate d’ammonium depuis le neutraliseur jusqu’aux prills. Ils font partie de l’édition Patreon, pour les membres Premium, dans les interfaces classique et multiplateforme :

- quatre paquets de propriétés dans l’extension électrolytique Plus : **Urée (boucle de synthèse)**, **Urée (recirculation et finition)**, **Acide phosphorique (H3PO4-H2O)** et **Nitrate d’ammonium (NH4NO3-H2O)** ;

- six opérations unitaires : le **Réacteur d’urée** (*Urea Reactor*), le **Stripper d’urée** (*Urea Stripper*), la **Tour de grelonnage** (*Prill Tower*), le **Réacteur d’attaque d’acide phosphorique** (*Phosphoric Acid Digester*), le **Filtre à phosphogypse** (*Phosphogypsum Filter*) et le **Neutraliseur AN** (*AN Neutralizer*) ;

- les cas *Urea CO2 stripping plant* et *Phosphoric acid dihydrate plant* de la Bibliothèque de cas (*Case Library*), ainsi que le tutoriel avancé sur une usine de nitrate d’ammonium.

Les blocs se trouvent sous *Chimie et polymères* dans la palette. Le condenseur de carbamate, les épurateurs, les évaporateurs, les ballons de flash et le concentrateur utilisent les blocs Refroidisseur, Réchauffeur, Flash et Réacteur de conversion de DWSIM avec les nouveaux paquets, de sorte qu’ils n’ont pas besoin de blocs propres.

#### Composés

Huit composés portant l’étiquette *Fertilizers* sont fournis dans le dossier des composés supplémentaires. Toutes leurs valeurs proviennent de NBS 1982 ou du NIST WebBook.







| Composé | Formule | Type | Enthalpie de formation (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatite | $\ce{Ca10(PO4)6F2}$ | solide | -13744 (cristal) |
| Hydroxyapatite | $\ce{Ca10(PO4)6(OH)2}$ | solide | -13477 (cristal) |
| Sulfate de calcium hémihydraté | $\ce{CaSO4.0.5H2O}$ | solide | -1576.74 (alpha) |
| Acide orthophosphorique | $\ce{H3PO4}$ | soluté | -1266.9 (liquide) |
| Acide fluorosilicique | $\ce{H2SiF6}$ | soluté | -2389.1 (aqueux) |
| Biuret | $\ce{C2H5N3O2}$ | fondu | -437.0 (gaz parfait) |
| Nitrate d’ammonium (AN) | $\ce{NH4NO3}$ | fondu | -181.17 (NH3 + HNO3 gaz) |
| Tétrafluorure de silicium | $\ce{SiF4}$ | gaz | -1614.94 (gaz parfait) |



**Types :** Un solide reste toujours solide et garde l’enthalpie de formation du cristal. Un soluté reste dans le liquide, avec une pression de vapeur négligeable et une capacité calorifique de gaz parfait égale à celle du liquide. Un fondu est pris en charge par le paquet urée ou le paquet nitrate d’ammonium, qui construit le liquide et le cristal à partir des valeurs du cristal indiquées dans les commentaires du fichier.

**Nitrate d’ammonium :** La base de données d’électrolytes contient déjà un sel nitrate d’ammonium pour les paquets électrolytiques, et il reste tel quel. Le nouveau composé est moléculaire, afin qu’un seul paquet puisse le porter de la solution jusqu’au fondu puis aux prills. Son gaz parfait est le gaz dissocié, parce que le nitrate d’ammonium se vaporise sous forme de NH<sub>3</sub> et de HNO<sub>3</sub> ; du cristal à ce gaz, il faut 184.39 kJ/mol, la valeur NBS.

**Enthalpies de formation des bases de données :** DWSIM contient -245.62 kJ/mol pour l’urée (NIST : -237.61), -272.60 pour HF (NBS : -271.1) et -801.14 pour l’acide sulfurique (JANAF : -735.13). Chaque nouveau paquet calcule l’enthalpie vraie d’une phase à partir de ses propres données de référence, puis soustrait l’enthalpie de formation que DWSIM contient pour chaque composé. Un bloc qui ajoute la chaleur de réaction à partir des enthalpies de formation de DWSIM obtient donc la vraie chaleur de réaction, quelle que soit la valeur de la base de données.

