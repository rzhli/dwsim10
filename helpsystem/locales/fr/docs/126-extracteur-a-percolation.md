# Extracteur à percolation

Les flocons entrent du côté de la miscella et le solvant à l’autre extrémité, et ils se rencontrent à contre-courant dans une cascade d’étages idéaux (Earle \[14\]). À chaque étage, la solution retenue par les solides a la teneur en huile de la miscella qui s’en égoutte, et les solides retiennent la même masse de solution par kg de solides sans huile et sans solvant à chaque étage. Les étages de lavage suivent ensuite l’équation de Kremser, et le nombre d’étages peut être fractionnaire.

#### Données d’entrée {#données-dentrée-2-.unnumbered}

- **Spécification :** le nombre d’étages idéaux, la récupération d’huile ou l’huile résiduelle dans le tourteau (huile rapportée à huile et solides une fois le solvant parti). Pour les deux dernières, le bloc trouve le nombre d’étages.

- **Solution retenue par les solides :** 0.5 kg/kg par défaut ; 0.45 à 0.65 dans les usines.

- **Temps de séjour, masse volumique apparente du lit et profondeur du lit**, pour le volume du lit et le diamètre d’un extracteur rotatif.

#### Résultats {#résultats-21-.unnumbered}

Le bloc rapporte l’huile dans la miscella complète, la récupération d’huile, l’huile et le solvant dans la lex, l’huile résiduelle dans le tourteau, le rapport solvant/flocons, les étages idéaux, le facteur de stripage, la température de sortie, le volume du lit et le diamètre. Les notes listent l’huile dans la miscella de chaque étage. Le bloc avertit lorsque le rapport solvant/flocons est en dehors de 0.6 à 1.5, car les extracteurs industriels fonctionnent à 0.8 à 1.0.

Pour l’extracteur d’une usine de 125 t/h décrit par Potrich \[15\], le bloc donne une miscella de 75.68 t/h avec 32.96 % d’huile (75.76 t/h et 32.93 % dans la thèse) et une lex avec 31.98 % d’hexane et 0.540 % d’huile (31.90 % et 0.54 %). L’usine fonctionne comme 4.15 étages idéaux.

