# Vue d’ensemble

Les outils chlore-alcali modélisent une usine chlore-alcali à membrane : la saumure, les cellules d’électrolyse, les trains de chlore, d’hydrogène et de soude caustique, et la boucle de saumure qui renvoie la saumure appauvrie aux cellules. Ils font partie de l’édition Patreon, pour les membres Premium, dans les interfaces classique et multiplateforme :

- le paquet de propriétés **Chlore-alcali (NaCl-NaOH-H2O)** dans l’extension électrolytique Plus ;

- l’opération unitaire **Électrolyseur à membrane** (*Membrane Electrolyzer*) ;

- quatre composés supplémentaires, et une correction de la pression critique et du facteur acentrique du chlore dans la base de données des composés ;

- une nouvelle option du **Train d’évaporateurs** (*Evaporator Train*), qui prend le point d’ébullition dans le paquet de propriétés au lieu de la corrélation de la liqueur noire ;

- le cas *Membrane chlor-alkali plant* de la Bibliothèque de cas (*Case Library*) et le tutoriel avancé sur une salle de cellules chlore-alcali.

L’Électrolyseur à membrane (*Membrane Electrolyzer*) se trouve sous *Chimie et polymères* (*Chemicals and Polymers*) dans la palette. Le saturateur, la purification de la saumure, le déchlorateur, la finition au sulfite, les refroidisseurs de chlore, les compresseurs et le liquéfacteur utilisent les blocs Mélangeur, Réchauffeur, Refroidisseur, Réacteur de conversion (*Conversion Reactor*), Séparateur de solides (*Solids Separator*), Soupape, Séparateur et Compresseur de DWSIM. La tour de séchage est la Tour d’absorption d’acide fort (*Strong Acid Tower*) des outils pour l’acide sulfurique, et l’évaporateur de soude caustique est le Train d’évaporateurs (*Evaporator Train*).

#### Composés

Quatre composés portant l’étiquette *Chlore-alcali* (*Chlor-Alkali*) sont fournis dans le dossier des composés supplémentaires. Leurs enthalpies de formation proviennent de NBS 1982, lues sur les images des pages des tables.







| Composé | Formule | Type | Enthalpie de formation (kJ/mol) |
|:---|:---|:---|:---|
| Acide hypochloreux | $\ce{HClO}$ | soluté | -120.9 (dissous, non dissocié) |
| Hypochlorite de sodium | $\ce{NaClO}$ | soluté | -347.3 (dissous, ionisé) |
| Bisulfite de sodium | $\ce{NaHSO3}$ | soluté | -866.34 (dissous, ionisé) |
| Hydroxyde de magnésium (brucite) | $\ce{Mg(OH)2}$ | solide | -924.54 (cristal) |



Un soluté reste dans le liquide et ne se vaporise pas ; un solide reste toujours solide. Les capacités calorifiques des trois solutés ne figurent pas dans les tables ouvertes, si bien que leurs fichiers contiennent des valeurs approximatives, signalées dans leurs commentaires.

La base de données des composés contenait une pression critique de 77.0 bar et un facteur acentrique de 0.073 pour le chlore. Les tables IUPAC (Angus et al. 1984) donnent 79.914 bar, et le facteur acentrique qui correspond à cette pression et à la pression de vapeur de Stull est 0.090. Avec les deux valeurs corrigées, Peng-Robinson donne la pression de vapeur du chlore à 0.9 % près de 240 à 380 K, alors qu’il s’en écartait de -2.4 à +5.2 % auparavant. Un schéma de procédé enregistré avant la modification garde sa propre copie des données du chlore.

