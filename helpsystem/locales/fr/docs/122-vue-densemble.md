# Vue d’ensemble

Les outils soja modélisent une usine d’extraction par solvant du soja, des flocons conditionnés au tourteau et à l’huile brute, ainsi qu’une raffinerie chimique qui amène l’huile brute à une huile raffinée, blanchie et désodorisée (RBD). Ils font partie de l’édition Patreon, pour les membres Premium et Premium+, dans les interfaces Classique et Multiplateforme :

- **Huiles végétales (NRTL)** (*Vegetable Oils (NRTL)*), un paquet de propriétés pour l’huile, la miscella, le tourteau, les vapeurs d’hexane et d’eau et les courants de raffinage ;

- l’utilitaire **Analyse des courants de soja** (*Soybean Stream Analysis*), qui lit un courant dans les grandeurs d’une usine de trituration et d’une raffinerie et écrit un courant à partir de celles-ci ;

- sept opérations unitaires : **Extracteur à percolation** (*Percolation Extractor*), **Désolvantiseur-toasteur** (*Desolventizer-Toaster*), **Séchoir-refroidisseur de tourteau** (*Meal Dryer-Cooler*), **Oil Degummer**, **Neutraliseur caustique** (*Caustic Neutralizer*), **Décoloration de l’huile** (*Oil Bleacher*) et **Oil Deodorizer**, qui s’appuient sur la base des opérations unitaires pâtes et papiers et se trouvent sous *Pharmacie et agroalimentaire* (*Pharma and Food*) dans la palette ;

- le cas *Soybean crushing plant with an oil refinery* de la Bibliothèque de cas, qui les réunit.

Les évaporateurs, les condenseurs, le décanteur d’eau et d’hexane et les pompes d’ une usine de trituration sont les réchauffeurs, ballons, refroidisseurs et pompes de DWSIM, et le stripper d’huile est le Désodoriseur d’huile (*Oil Deodorizer*) exploité comme une colonne à contre-courant. Le concassage, le floconnage, les expanders, la granulométrie du tourteau et le dégommage enzymatique ne sont pas modélisés.

