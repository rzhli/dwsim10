# Complément Excel pour les calculs thermodynamiques

#### Introduction

Le complément Excel de DWSIM expose à Microsoft Excel certaines des routines internes de calcul des propriétés thermodynamiques, notamment :

- Propriétés d’un composé pur (par exemple point d’ébullition, capacité calorifique, viscosité...)

- Propriétés d’un mélange monophasique (par exemple enthalpie, entropie, masse molaire, conductivité thermique, viscosité...)

- Calculateurs de flash pression-température, pression-enthalpie, pression-entropie, pression-fraction de vapeur et température-fraction de vapeur, avec l’algorithme de votre choix

- Autres fonctions auxiliaires

Le calcul des propriétés et des équilibres est désormais disponible dans Excel comme n’importe quelle autre fonction de complément.

#### Installation

Le complément Excel fait partie du simulateur DWSIM pour le bureau Windows : vous devez d’abord l’installer.

Retenez l’emplacement où DWSIM a été installé, car vous l’utiliserez pour trouver le fichier XLL du complément.

Après avoir installé DWSIM, ouvrez Excel et allez dans Fichier \> Options \> Compléments \> Gérer (Compléments Excel) \> Atteindre \> Parcourir. Plus d’informations : Ajouter ou supprimer des compléments dans Excel

Cherchez **DWSIM.xll** dans le répertoire d’installation de DWSIM si vous utilisez la version 32 bits d’Excel, sinon cherchez **DWSIM_64.xll** si vous utilisez la version 64 bits.

#### Utilisation

Les fonctions exposées par ce complément seront regroupées dans une catégorie nommée DWSIM :




![](images/screens64/Excel03.png)



Les fonctions de calcul des propriétés et des équilibres exigent des paramètres qui doivent être une ou plusieurs valeurs renvoyées par **GetPropPackList**, **GetCompoundList**, **GetPropList**, **GetCompoundPropList** et **GetPhaseList**. Elles se comprennent d’elles-mêmes et renvoient des valeurs listées dans une seule colonne, de sorte que vous devrez probablement sélectionner plusieurs cellules d’une même colonne et appeler les fonctions avec Ctrl+Maj+Entrée :




![](images/screens64/Excel04.png)



Par exemple, la fonction **PTFlash** exige le nom du paquet de propriétés à utiliser, les noms des composés et leurs fractions molaires, la température en K et la pression en Pa, et vous pouvez fournir en option de nouveaux paramètres d’interaction qui remplaceront ceux utilisés en interne par DWSIM. Les résultats du calcul seront renvoyés sous la forme d’une matrice (n+2) x (4), où n est le nombre de composés. La première ligne contiendra les noms des phases (Vapor, Liquid, Liquid2 et Solid, dans cet ordre), la deuxième contiendra les fractions molaires des phases et les autres lignes contiendront les fractions molaires des composés dans les phases correspondantes :




![](images/screens64/Excel05.png)



Pour les fonctions de calcul de flash PH, PS, TVF et PVF, une ligne supplémentaire est renvoyée, qui contient dans la première colonne la température en K ou la pression en Pa.

#### Remplacement des paramètres d’interaction

Vous pouvez remplacer directement les paramètres d’interaction utilisés par les paquets de propriétés lorsque vous appelez des calculs depuis Excel, en fournissant des matrices n x n contenant les valeurs, où n est le nombre de composés. Cette fonctionnalité est facultative et ne doit être utilisée que si vous savez exactement ce que vous faites.

Le tableau suivant montre les paramètres d’interaction que l’utilisateur peut définir pour chaque paquet de propriétés :




![](images/screens64/excel1.png)



