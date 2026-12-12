# Distillation à modulation de pression

#### Introduction

Cette simulation est un exemple de distillation azéotropique à modulation de pression (*Pressure Swing*). Cas d’essai tiré de COCO Simulator ([link](http://www.cocosimulator.org/down.php?dl=CScasebook_MA.fsd)) (auteur original : Harry Kooijman - [www.chemsep.org](http://www.chemsep.org)). Adapté du schéma de procédé à modulation de pression de W. L. Luyben, Comparison of Extractive Distillation and Pressure-Swing Distillation for Acetone-Methanol Separation, Ind. Eng. Chem. Res. (2008) 47 pp. 2696-2707, doi:10.1021/ie701695u.

#### Contexte

Le méthanol et l’acétone forment un azéotrope à température minimale, mais la composition de cet azéotrope est sensible à la pression. Nous pouvons en tirer parti pour séparer les deux composants en produits purs en faisant fonctionner deux colonnes à des pressions différentes.




![Schéma de procédé.](images/screens58/tut2/Pressure_Swing_MA_iecr47p2696.png)

*Schéma de procédé.*



#### Modèle DWSIM (interface classique)

1.  Créez une nouvelle simulation en régime permanent (*New Steady-State Simulation*). Cliquez sur Annuler (*Cancel*) dans l’assistant Nouvelle simulation (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Pensez à utiliser* **Enregistrer <span class="sans-serif"></span>pour enregistrer votre simulation à la fin de chaque étape.**</span> |
    > |:---|:--:|

2.  Allez dans **Édition** \> **Paramètres de la simulation** \> **Constituants** (*Edit \> Simulation Settings \> Compounds*), et sélectionnez Méthanol et Acétone pour ajouter ces composés à la simulation.

    


![Sélection des composés](images/screens58/tut2/tut2-1.png)

*Sélection des composés*



3.  Allez dans l’onglet **Thermodynamique** (*Thermodynamics*), sélectionnez **NRTL** dans la liste en haut de l’onglet (Sélectionnez un paquet de propriétés dans la liste pour l’ajouter à la simulation). DWSIM l’ajoute aussitôt à la grille Paquets de propriétés ajoutés (*Added Property Packages*), sous le nom **NRTL (1)**. Cliquez sur Copier sur sa ligne pour ajouter une seconde copie, puis cliquez sur le nom de la copie et renommez-la **NRTL (Inside-Out)** dans la grille Paquets de propriétés ajoutés, puis cliquez sur **Configurer** (*Configure*) à son niveau et, dans l’onglet **Paramètres du calcul d’équilibre** (*Equilibrium Calculation Settings*), réglez **Méthode numérique** (*Numerical Method*) sur **Inside-Out**. L’algorithme de flash est un réglage du paquet de propriétés, si bien qu’une seconde copie permet à une partie du schéma de procédé d’en utiliser un autre.

    


![Sélection du paquet de propriétés](images/screens58/tut2/tut2-30.png)

*Sélection du paquet de propriétés*



4.  Vérifiez que les paramètres d’interaction NRTL sont tous définis (cliquez sur **Configurer** (*Configure*) dans la section Paquets de propriétés ajoutés).

    


![Paramètres d’interaction NRTL pour méthanol/acétone](images/screens58/tut2/tut2-3.png)

*Paramètres d’interaction NRTL pour méthanol/acétone*



5.  Allez dans l’onglet **Système d’unités** (*System of Units*) et créez un nouveau système d’unités, avec la configuration suivante (cliquez sur Créer, saisissez un nom, choisissez les unités et cliquez sur Créer et ajouter). Les unités qui comptent ici sont C pour la température, bar pour la pression, kmol/h pour le débit molaire et MW pour le flux d’énergie, si bien que les puissances sortent dans les unités du problème d’origine :

    


![Nouveau système d’unités](images/screens58/tut2/tut2-4.png)

*Nouveau système d’unités*



6.  Après avoir créé ce jeu d’unités, sélectionnez-le dans la liste déroulante Système d’unités.

7.  Ajoutez les objets au schéma de procédé (courants, pompe, vanne, recyclage et colonnes de distillation) comme le montre la figure suivante, en les renommant selon les besoins. Vous configurerez les connexions entre eux plus loin dans ce tutoriel.

    


![Diagramme du schéma de procédé](images/screens58/tut2/tut2-24.png)

*Diagramme du schéma de procédé*



8.  Désactivez le calcul automatique du schéma de procédé.

    


![Activer/désactiver le calculateur/solveur du schéma de procédé](images/screens58/tut2/tut2-23.png)

*Activer/désactiver le calculateur/solveur du schéma de procédé*



9.  Configurez les colonnes et leurs connexions comme suit :

    1.  Colonne de méthanol : dans l’onglet Général, 52 étages, Solveur de colonne en régime permanent (*Steady-State Column Solver*) Wang-Henke (point de bulle), Nombre maximal d’itérations (*Maximum Number of Iterations*) 1000, Pression du condenseur/de tête 1.01325 bar et Perte de charge de la colonne (*Column Pressure Drop*) 0 ; dans l’onglet Spécifications, un condenseur Total avec Taux de reflux (*Reflux Ratio*) 2.36 et un rebouilleur avec un Débit molaire de produit de 269 kmol/h ; dans l’onglet Connexions, Methanol Column Inlet alimenté à l’étage 37, Methanol Recycle alimenté à l’étage 41, MSTR-001 comme distillat, Methanol Product comme résidu, C. Duty 1 et R. Duty 1 comme puissances du condenseur et du rebouilleur. Cette colonne demande environ 140 itérations une fois que le recyclage approche de sa composition finale, c’est pourquoi la limite doit rester bien au-dessus de la valeur par défaut de 100.

        


![Configuration de la colonne de méthanol](images/screens58/tut2/tut2-25.png)

*Configuration de la colonne de méthanol*



    2.  Colonne d’acétone : 61 étages, Wang-Henke (point de bulle), Nombre maximal d’itérations 1000, Pression du condenseur/de tête 10 bar et Perte de charge de la colonne 0 ; un condenseur Total avec Taux de reflux 3.11 et un rebouilleur avec un Débit molaire de produit de 271 kmol/h ; Acetone Column Inlet alimenté à l’étage 41, Recycle (3) comme distillat, Acetone Product comme résidu, C. Duty 2 et R. Duty 2 comme puissances du condenseur et du rebouilleur.

        


![Configuration de la colonne d’acétone](images/screens58/tut2/tut2-33.png)

*Configuration de la colonne d’acétone*



10. Dans l’onglet Estimations de l’éditeur de la colonne d’acétone, saisissez des estimations initiales du profil de température et cochez la case **Températures** (*Temperatures*) afin que DWSIM puisse les utiliser. Saisissez seulement les valeurs aux limites (133 C pour le condenseur et 142 C pour le rebouilleur, proches de la solution à 10 bar) et cliquez sur le bouton **Interpoler la température (cellules vides)** (*Interpolate Temperature (empty cells)*) pour calculer les valeurs des étages intérieurs.

    


![Estimations initiales de la colonne d’acétone pour le profil de température](images/screens58/tut2/tut2-31.png)

*Estimations initiales de la colonne d’acétone pour le profil de température*



11. Une fois les colonnes correctement configurées et connectées à leurs courants associés, configurez les connexions de la pompe, de la vanne et du recyclage à l’aide de leurs panneaux d’édition.

12. Configurez les propriétés de la pompe et de la vanne comme suit : PUMP-003 avec Type de calcul (*Calculation Type*) Pression de sortie (*Outlet Pressure*), 10 bar, Rendement 75 % et ESTR-011 comme Courant d’énergie ; VALV-018 avec Type de calcul Pression de sortie, 1.0325 bar.

    


![Propriétés de la pompe et de la vanne](images/screens58/tut2/tut2-21.png)

*Propriétés de la pompe et de la vanne*



13. Configurez le courant Methanol Column Inlet comme suit : 43 C, 1.01325 bar, 540 kmol/h, fractions molaires 0.5 de méthanol et 0.5 d’acétone.

    


![Configuration du courant d’entrée du méthanol](images/screens58/tut2/tut2-35.png)

*Configuration du courant d’entrée du méthanol*



14. Configurez le courant Methanol Recycle (estimations initiales du recyclage) comme suit : 54 C, 1.01325 bar, 187 kmol/h, fractions molaires 0.61 de méthanol et 0.39 d’acétone. Partez d’une composition proche de la composition finale : avec du méthanol pur, comme dans les anciennes versions de ce tutoriel, la première passe envoie à la colonne d’acétone une alimentation qu’elle met des heures à résoudre.

    


![Configuration du courant de recyclage du méthanol](images/screens58/tut2/tut2-17.png)

*Configuration du courant de recyclage du méthanol*



15. Affectez le paquet de propriétés **NRTL (Inside-Out)** aux courants suivants, dans la section **Paramètres du paquet de propriétés** (*Property Package Settings*) de l’éditeur de chacun : **MSTR-001**, **Methanol Product**, **Acetone Product** et **Recycle (3)**. Les anciennes versions exigeaient cette étape pour éviter les erreurs de flash PH ; DWSIM 10.2.10 résout aussi le cas avec NRTL sur chaque courant et donne les mêmes résultats, de sorte que cette étape montre désormais seulement qu’un courant peut utiliser son propre paquet de propriétés.

    


![Affectation du paquet de propriétés Inside-Out aux courants](images/screens58/tut2/tut2-34.png)

*Affectation du paquet de propriétés Inside-Out aux courants*



16. Réactivez le solveur (appuyez sur F6) et calculez le schéma de procédé (appuyez sur F5). Attendez que le recyclage converge. Il faut deux passes de recyclage et quelques secondes.

17. Une fois le schéma de procédé résolu, insérez un nouveau tableau de propriétés (*Property Table*) :

    


![Insertion d’un tableau de propriétés](images/screens58/tut2/tut2-28.png)

*Insertion d’un tableau de propriétés*



18. Double-cliquez sur le tableau inséré, recherchez les courants d’énergie des colonnes et sélectionnez Flux d’énergie (*Energy Flow*) pour chacun d’eux, afin que ces valeurs puissent être affichées dans le tableau de propriétés.

    


![Configuration d’un tableau de propriétés](images/screens58/tut2/tut2-36.png)

*Configuration d’un tableau de propriétés*



19. Comparez les résultats obtenus avec les puissances spécifiées dans le problème d’origine.

    


![Résultats finaux](images/screens58/tut2/tut2-29.png)

*Résultats finaux*



