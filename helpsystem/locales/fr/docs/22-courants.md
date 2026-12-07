# Courants

#### Courant de matière (*Material Stream*)

Le courant de matière représente un flux de matière qui entre dans les opérations unitaires du schéma de procédé, en sort ou passe de l’une à l’autre. Son état thermodynamique est déterminé par un calcul de flash dont le type est choisi parmi les options suivantes:

- Température et pression

- Pression et enthalpie

- Pression et entropie

- Pression et fraction de vapeur

- Température et fraction de vapeur

La spécification de flash sélectionnée détermine les deux variables d’état intensives qui doivent être fournies; DWSIM calcule les autres propriétés thermodynamiques à partir de celles-ci:

- Température: température du courant

- Pression: pression absolue du courant

- Enthalpie: enthalpie spécifique du courant

- Entropie: entropie spécifique du courant

- Fraction molaire (*Molar Fraction*) (phase vapeur): la fraction molaire de la phase vapeur du courant

###### Composition

La composition du courant peut être spécifiée sur l’une des bases suivantes: fraction molaire, fraction massique, débit molaire, débit massique, fraction volumique de liquide dans les conditions normales, molalité ou molarité. La composition et les variables d’état d’un courant de matière ne sont modifiables que lorsqu’il n’a aucune connexion amont, c’est-à-dire lorsqu’il sert d’alimentation du schéma de procédé et non de sortie d’une opération unitaire. Lorsqu’un courant reçoit ses propriétés d’une opération unitaire amont, il passe en lecture seule: toutes ses propriétés sont calculées par ce bloc amont.

Lorsque la composition est spécifiée en fractions molaires ou massiques, les valeurs doivent totaliser un. DWSIM ne normalise la saisie qu’après que l’utilisateur a appuyé sur le bouton « Appliquer / Valider les modifications ».

Les options de saisie en molarité et en molalité sont destinées aux simulations d’électrolytes. Pour la molarité, les quantités de soluté sont saisies en moles et le volume de solvant en litres; pour la molalité, les quantités de soluté sont saisies en moles et la masse de solvant en kilogrammes.

###### Débit

Au moins une spécification de débit (massique, molaire ou volumique) doit être fournie. Les deux autres sont calculées avec l’équation d’état une fois la température et la pression connues. Lorsque la composition est donnée sous forme de débits molaires ou massiques de chaque constituant, le débit total du courant est calculé comme leur somme. Lorsque la composition est donnée en fractions, un débit total distinct doit être spécifié au niveau du courant.

##### Méthode de calcul (*Calculation Method*)

Une fois que les variables d’état, la composition et le débit requis sont spécifiés, le courant de matière est résolu dans l’ordre suivant:

1.  Un calcul d’équilibre de phases (flash) détermine le nombre de phases et la répartition de chaque constituant entre elles.

2.  Les propriétés thermodynamiques et de transport de chaque phase (masse volumique, enthalpie, viscosité, etc.) sont évaluées individuellement avec le paquet de propriétés sélectionné.

3.  Les propriétés globales du mélange sont calculées comme des moyennes des propriétés de chaque phase pondérées par la fraction de phase.

Par défaut, un flash température–pression (TP) est effectué, mais une autre spécification (par exemple, pression–enthalpie) peut être sélectionnée dans la configuration de la simulation. Lorsque le courant est en mode lecture seule (c’est-à-dire qu’il est la sortie d’une opération unitaire amont), le type de flash est déterminé par les paramètres fournis par cette opération; dans la plupart des cas, c’est aussi un flash TP.

###### Remplacement de la phase d’équilibre

Vous pouvez remplacer la phase d’équilibre en donnant à la propriété **Forcer la phase** (*Force Phase*) la valeur souhaitée (*Définition globale* (*Global Definition*), *Vapeur*, *Liquide* ou *Solide*). *Définition globale* est sélectionnée par défaut et lit la valeur dans les paramètres du schéma de procédé. Le réglage par défaut de la propriété commune à tout le schéma de procédé est *Ne pas forcer*.

Lorsque cette propriété est définie sur l’un des noms de phase (*Vapeur*, *Liquide* ou *Solide*), le calcul d’équilibre est ignoré et tous les constituants sont placés dans la phase sélectionnée, avec la même composition que le mélange.

##### Paramètres de sortie

Les éléments suivants sont calculés:

- Répartition des constituants entre les phases. Les compositions peuvent être affichées en fractions molaires ou massiques avec la liste déroulante Base de composition (*Composition Basis*).

- Propriétés des phases: enthalpie spécifique, entropie spécifique, masse molaire, masse volumique, débit volumique à T et P, fractions molaire et massique de la phase, facteur de compressibilité, capacité calorifique à pression constante (Cp), Cp/Cv, conductivité thermique, tension superficielle (phase liquide uniquement), viscosité cinématique, viscosité dynamique.

- Propriétés du mélange: enthalpie spécifique, entropie spécifique, masse molaire, masse volumique, conductivité thermique.

Si le paramètre d’algorithme de flash « Calculer les points de bulle et de rosée aux conditions du courant » est activé, ils sont aussi affichés dans la section de propriétés « Mélange ».

#### Courant d’énergie (*Energy Stream*)

Le courant d’énergie représente un débit de transfert d’énergie (puissance) qui entre dans la frontière de la simulation ou en sort. Il véhicule les puissances thermiques, le travail sur l’arbre ou la puissance électrique consommés ou produits par les opérations unitaires. Comme DWSIM résout des bilans en régime permanent, le courant d’énergie est spécifié comme une puissance (énergie par unité de temps) et non comme une quantité totale d’énergie.

La valeur de puissance est soit spécifiée directement par l’utilisateur (par exemple, pour imposer une puissance fixe à un réchauffeur), soit calculée par l’opération unitaire connectée à partir de son bilan d’énergie.

###### Paramètres d’entrée (*Input Parameters*)

Énergie: énergie par unité de temps (puissance) représentée par le courant;

###### Paramètres de sortie (*Output Parameters*)

Cet objet n’a aucun paramètre de sortie.

