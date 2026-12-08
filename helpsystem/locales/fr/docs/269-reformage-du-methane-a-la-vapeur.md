# Reformage du méthane à la vapeur

#### Introduction

Ce tutoriel est fondé sur le document intitulé ”Simulation of a Methane Steam Reforming Reactor”, que l’on peut trouver [here](http://www.chem.mtu.edu/~jmkeith/fuel_cell_curriculum/kinetics/module8/ALL.doc).

Il montre comment construire un modèle de simulation qui prédit la conversion du méthane et le rendement en hydrogène dans un réacteur catalytique de reformage à la vapeur.

#### Contexte

Le gaz naturel est largement utilisé comme source d’hydrogène pour les piles à combustible et les applications industrielles en raison de l’infrastructure de distribution existante. Dans le reformage à la vapeur, le gaz naturel (principalement du méthane) réagit avec la vapeur sur un catalyseur pour produire un gaz de synthèse (syngas) riche en hydrogène et en monoxyde de carbone, avec du dioxyde de carbone comme sous-produit. La vapeur en excès qui n’a pas réagi est généralement présente dans le courant de reformat.

La réaction de reformage à la vapeur s’écrit :

CH4 + H2O ↔ 3 H2 + CO (1)

Dans le reformeur à la vapeur, la réaction de conversion du gaz à l’eau a aussi lieu :

CO + H2O ↔ H2 + CO2 (2)

L’addition des réactions de reformage à la vapeur et de conversion du gaz à l’eau donne la réaction globale :

CH4 + 2 H2O ↔ 4 H2 + CO2 (3)

Les constantes d’équilibre peuvent être exprimées en fonction des pressions partielles (en atm) et de la température en kelvins. L’indice des constantes d’équilibre suivantes renvoie au numéro de l’équation donné ci-dessus :

<span class="image placeholder" original-image-src="screens58/eq1.png" original-image-title="" width="40%">image</span>

Dans le réacteur, le méthane (CH4) et l’eau (H2O) sont alimentés comme réactifs, et du dioxyde de carbone (CO2), du monoxyde de carbone (CO) et de l’hydrogène (H2) sont produits sur un catalyseur au nickel sur support d’alumine.

Dans les expériences de laboratoire, un gaz inerte qui ne réagit pas, tel que l’hélium (He), peut aussi être présent. Dans sa forme la plus générale, les équations de conservation pour chacune de ces espèces sont données ci-dessous, où ***Fi*** désigne le débit molaire de l’espèce i en mol/h, ***W*** désigne la masse de catalyseur en g, et ***Ri*** désigne la vitesse de réaction de l’équation i en mol/(g-h) :

<span class="image placeholder" original-image-src="screens58/eq2.png" original-image-title="" width="50%">image</span>

Les vitesses de réaction sont données par :

<span class="image placeholder" original-image-src="screens58/eq3.png" original-image-title="" width="50%">image</span>

De plus, les coefficients des équations ci-dessus sont donnés par les relations d’Arrhenius suivantes :

<span class="image placeholder" original-image-src="screens58/eq4.png" original-image-title="" width="40%">image</span>

Notez que dans les expressions ci-dessus, R = 8.314 J/(mol-K) est la constante des gaz.

#### Énoncé du problème

Considérons une alimentation de 10000 mol/h de CH4, 10000 mol/h de H2O et 100 mol/h de H2 vers un réacteur de reformage à la vapeur qui fonctionne à 1000 K et à une pression d’alimentation de 1 atm. Déterminez la conversion globale du méthane en fonction de la masse de catalyseur jusqu’à 382 g.

La conversion globale du méthane trouvée dans la référence d’origine est égale à **76 %**. Nous allons essayer d’obtenir le même résultat dans DWSIM.

#### Modèle DWSIM (interface classique)

1.  Créez une nouvelle simulation en régime permanent (*New Steady-State Simulation*). Cliquez sur Annuler (*Cancel*) dans l’assistant Nouvelle simulation (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Pensez à utiliser* **Enregistrer <span class="sans-serif"></span>pour enregistrer votre simulation à la fin de chaque étape.**</span> |
    > |:---|:--:|

2.  Allez dans **Édition** \> **Paramètres de la simulation** \> **Constituants** (*Edit \> Simulation Settings \> Compounds*), et sélectionnez Méthane, Hydrogène, Eau, Monoxyde de carbone et Dioxyde de carbone (*Methane, Hydrogen, Water, Carbon Monoxide and Carbon Dioxide*) pour ajouter ces composés à la simulation. Ajoutez le méthane avant l’eau : les expressions des vitesses de réaction désignent les réactifs et les produits par leur position dans la liste des composés.

    


![Sélection des composés](images/screens58/tut1/tut1-1.png)

*Sélection des composés*



3.  Allez dans l’onglet **Thermodynamique** (*Thermodynamics*), sélectionnez **Peng-Robinson (PR)** dans la liste des paquets de propriétés ; DWSIM l’ajoute aussitôt à la simulation, et il apparaît sous **Paquets de propriétés ajoutés** (*Added Property Packages*).

    


![Sélection du paquet de propriétés](images/screens58/tut1/tut1-2.png)

*Sélection du paquet de propriétés*



4.  Allez dans l’onglet **Système d’unités** (*System of Units*) et créez un nouveau système d’unités, avec la configuration suivante :

    


![Nouveau système d’unités](images/screens58/tut1/tut1-6.png)

*Nouveau système d’unités*



5.  Après avoir créé ce jeu d’unités, sélectionnez-le dans la liste déroulante Système d’unités.

6.  Allez dans **Réactions** (*Reactions*) et créez trois réactions de type Catalytique hétérogène (*Heterogeneous Catalytic*), avec la configuration suivante (Base : pressions partielles, Phase : vapeur, Unités de quantité : atm, Unités de vitesse : kmol/\[kg.h\] ; les numérateurs figurent sur les figures). Chaque réaction a son propre dénominateur : les variables R1, R2 (réactifs) et P1, P2 (produits) sont numérotées dans l’ordre des composés de la liste, et un composé qui ne participe pas à une réaction n’a pas de variable, si bien que son terme d’adsorption est omis. Les figures coupent les dénominateurs ; saisissez-les comme suit. Overall Reaction : (1+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Steam Reforming : (1+8.23E-5\*exp(70650/8.314/T)\*P2+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Water Gas Shift : **(1+1.77E+5\*exp(-88680/8.314/T)\*R1/P1+6.12E-9\*exp(82900/8.314/T)\*P1+8.23E-5\*exp(70650/8.314/T)\*R2)^2**

    


![Configuration de la réaction globale](images/screens58/tut1/tut1-3.png)

*Configuration de la réaction globale*



    


![Configuration de la réaction de reformage à la vapeur](images/screens58/tut1/tut1-4.png)

*Configuration de la réaction de reformage à la vapeur*



    


![Configuration de la réaction de conversion du gaz à l’eau](images/screens58/tut1/tut1-5.png)

*Configuration de la réaction de conversion du gaz à l’eau*



7.  Fermez le panneau Paramètres, et faites glisser deux courants de matière, un courant d’énergie et un PFR vers le PFD du schéma de procédé. Connectez les courants au PFR comme le montre la figure suivante :

    


![Configuration du PFD](images/screens58/tut1/tut1-19.png)

*Configuration du PFD*



8.  Configurez le courant d’entrée (MSTR-000) comme suit : température 726.85 C (1000 K), pression 1.01325 bar (1 atm), et les quantités de composés dans l’onglet Quantités des constituants (*Compound Amounts*) avec la Base réglée sur Débits molaires (cliquez sur Accepter les modifications (*Accept Changes*)) :

    


![Configuration du courant d’entrée](images/screens58/tut1/tut1-9.png)

*Configuration du courant d’entrée*



9.  Configurez le PFR comme suit. Dans l’onglet Général, réglez le Mode de calcul (*Calculation Mode*) sur Isotherme. Gardez les valeurs par défaut de l’onglet Dimensions (Volume réactionnel 1 m3, Longueur des tubes 1 m). Dans l’onglet Informations sur le catalyseur (*Catalyst Info*), saisissez une Charge de catalyseur de 0.386 kg/m3, un Diamètre des particules de catalyseur de 2 mm et une Porosité du lit de catalyseur de 0.4. La masse de catalyseur est la Charge de catalyseur multipliée par le Volume réactionnel, soit 0.386 kg, proche des 382 g de l’énoncé du problème :

    


![Configuration du PFR](images/screens58/tut1/tut1-7.png)

*Configuration du PFR*



10. **Remarque :** lorsque vous créez de nouvelles réactions, elles sont automatiquement ajoutées au **Jeu de réactions par défaut** (*Default Reaction Set*). Lorsque vous ajoutez de nouveaux réacteurs au schéma de procédé, ils sont automatiquement configurés pour utiliser toutes les réactions prises en charge et actives du jeu de réactions par défaut. Vous pouvez créer, modifier et supprimer des ensembles de réactions à tout moment, et associer aussi chaque réacteur à des ensembles de réactions différents.

11. Lancez la simulation (appuyez sur F5 ou cliquez sur le bouton Résoudre de la barre d’outils). Attendez la fin du calcul.

12. Une fois le calcul terminé, vous devriez obtenir les résultats suivants (conversion du méthane ~ **76.1 %**) :

    


![Conversion finale du méthane](images/screens58/tut1/tut1-11.png)

*Conversion finale du méthane*



13. Créez un nouveau cas d’analyse de sensibilité pour étudier l’influence de la température sur la conversion du méthane de 700 à 1000 C. Allez dans **Analyse du schéma** \> **Analyse de sensibilité** (*Flowsheet Analysis \> Sensitivity Analysis*) et cliquez sur **Nouveau cas**.

14. Définissez la Variable indépendante (*Independent Variable*) (MSTR-000, Température, Limite inférieure 700, Limite supérieure 1000, 5 points) et la Variable dépendante (PFR-000, Méthane : Conversion) comme suit :

    


![Configuration du cas d’analyse de sensibilité](images/screens58/tut1/tut1-13.png)

*Configuration du cas d’analyse de sensibilité*



15. Allez dans l’onglet Résultats et cliquez sur Démarrer l’analyse de sensibilité. Attendez la fin des calculs.

16. Une fois terminé, cliquez sur **Envoyer les données vers une nouvelle feuille** (*Send Data to New Worksheet*).

    


![Résultats de l’analyse](images/screens58/tut1/tut1-15.png)

*Résultats de l’analyse*



17. Avec la plage de données sélectionnée dans le tableur, faites un clic droit dessus et sélectionnez **Créer un graphique XY 2D à partir de la sélection** (*Create 2D XY Chart from Selection*).

    


![Création d’un graphique à partir d’une plage du tableur](images/screens58/tut1/tut1-17.png)

*Création d’un graphique à partir d’une plage du tableur*



    


![Graphique créé](images/screens58/tut1/tut1-18.png)

*Graphique créé*



18. Vous pouvez aussi afficher le profil de concentration du PFR avec l’utilitaire Graphiques. Allez dans l’onglet Graphiques de la fenêtre du schéma de procédé et cliquez sur **Ajouter un nouveau graphique XY 2D** (*Add New 2D XY Chart*), dans les propriétés du graphique réglez Source de données sur FlowsheetObject et Objet source sur PFR-000, sélectionnez *Profil de concentration* comme **Type de graphique** et cliquez sur **Mettre à jour les données du graphique :**

    


![Profil de concentration du PFR](images/screens58/tut1/tut1-12.png)

*Profil de concentration du PFR*



