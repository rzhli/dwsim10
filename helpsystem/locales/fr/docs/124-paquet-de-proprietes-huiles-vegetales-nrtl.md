# Paquet de propriétés Huiles végétales (NRTL)

#### Modèle {#modèle-4-.unnumbered}

Le paquet est NRTL avec une vapeur idéale. Il comporte trois couples ajustés :







| Couple | Données | Forme | Ajustement |
|:---|:---|:---|:---|
| n-hexane et triglycérides | 24 points de bulle d’hexane et d’huile de coton \[8\] | athermique, $\alpha$ = 0.10 | moyenne 3.7 K |
| n-hexane et eau | solubilités mutuelles de IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | à 16 % près |
| eau et lipides | eau dans l’huile de soja à 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | à 5 % près |



Les triglycérides, les acides gras libres et les composants mineurs se mélangent idéalement entre eux, de sorte que les composés volatils du désodoriseur suivent la loi de Raoult. Les couples que le paquet ne définit pas prennent la base de données NRTL de DWSIM ou son estimation UNIFAC. Le couple hexane et huile est athermique, parce que les données de point de bulle varient avec la température et la composition ensemble et ne permettent pas de séparer leurs effets. Son $\alpha$ de 0.10 est la plus petite valeur pour laquelle l’eau dissoute dans une miscella passe de la valeur de l’huile à celle de l’hexane lorsque de l’hexane est ajouté. Un $\alpha$ plus petit ajuste mieux les points de bulle, mais il laisse l’huile absorber de l’eau sans limite à quelques pour cent d’hexane.

#### Propriétés de l’huile {#propriétés-de-lhuile-.unnumbered}

- **Masse volumique, capacité calorifique et viscosité :** les données de l’huile de soja de Garcia Rojas et al. \[11\], de 293 à 433 K. La viscosité prend un ajustement de Vogel de leurs points.

- **Chaleur de vaporisation des triglycérides :** la pente de la courbe de pression de vapeur de ChemSep, parce que ChemSep n’en donne pas et que l’estimation de DWSIM donne la moitié de la valeur mesurée pour la tristéarine à 25 °C.

- **Viscosité de la miscella :** la moyenne massique de $\ln\mu$ plus un terme de Grunberg-Nissan ajusté sur la table de miscella d’Othmer et Agarwal \[12\].

#### Flash {#flash-.unnumbered}

Les mélanges d’hexane, d’eau et d’huile forment une vapeur, une phase huile et une phase eau dans la majeure partie d’une usine de trituration, et les solides du tourteau se trouvent à côté. Le paquet a son propre flash pour eux :

1.  Les solides du tourteau et les produits chimiques de raffinage sortent comme une phase solide pure.

2.  Le fluide passe par une substitution successive triphasique à partir de plusieurs points de départ, y compris les réponses des flashs triphasique et d’eau immiscible de DWSIM.

3.  Parmi les réponses qui bouclent les bilans, le flash conserve celles dans lesquelles chaque composé a la même fugacité dans toutes les phases et qui passent un test de stabilité pour les phases qu’elles n’ont pas. La réponse d’énergie de Gibbs la plus basse l’emporte.

Les flashs PH et PS exécutent les boucles imbriquées de DWSIM autour de ce flash PT.

#### À quoi s’attendre {#à-quoi-sattendre-5-.unnumbered}







| Vérification | Paquet | Référence |
|:---|:--:|:--:|
| Points de bulle hexane et huile à 310 mm Hg | moyenne 3.7 K, maximum 10.2 K | Câmara et al. \[8\] |
| Hétéroazéotrope hexane et eau à 1 atm | 61.5 °C, 5.3 % en masse d’eau | 61.6 °C, environ 5 % \[6\] |
| Eau dans l’hexane à 25, 60 et 100 °C | à 2 % près | SDS-81 \[9\] |
| Masse volumique, capacité calorifique, viscosité de l’huile de soja | à 0.2, 1.6 et 2.6 % près | Garcia Rojas et al. \[11\] |
| Masse volumique et viscosité de la miscella | à 2.1 et 14 % près | Othmer et Agarwal \[12\] |
| Chaleur de vaporisation de la tristéarine, 298 et 539 K | à 3.4 % près | Verevkin et Nagrimanov \[13\] |



