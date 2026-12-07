# Intégration TEA/ACV

#### Aperçu

L’extension **Intégration TEA/LCA** (*TEA/LCA Integration*) fournit une interface de paramètres unifiée et une exécution automatique après la résolution pour les extensions TEA et ACV. Lorsqu’elle est activée, les analyses TEA et/ou ACV sont appelées automatiquement après chaque résolution du schéma de procédé, ce qui maintient tous les résultats à jour sans intervention manuelle.

L’intégration est accessible depuis le menu **Édition** de la fenêtre du schéma de procédé, sous **Intégration TEA/LCA $\rightarrow$ Paramètres de l’intégration TEA/LCA**.

#### Paramètres

La boîte de dialogue des paramètres est divisée en quatre sections :

- **Exécution automatique après le calcul du schéma** (*Auto-Run After Flowsheet Solve*) : cases à cocher individuelles pour activer ou désactiver l’exécution automatique de la TEA et de l’ACV après chaque calcul du schéma de procédé.

- **Paramètres communs** : réglages partagés entre la TEA et l’ACV : sélection du courant de produit, heures de fonctionnement par an et taux de taxe carbone.

- **Paramètres TEA** : taux d’actualisation, durée de vie de l’usine, taux d’imposition, période de construction, fraction du fonds de roulement, années d’amortissement, valeur de récupération, prix de vente du produit et production annuelle (kg/an).

- **Paramètres ACV** : quantité de l’unité fonctionnelle, frontière du système, méthode d’allocation, région du mix électrique du réseau et cases d’inclusion des émissions (amont, directes, des utilités).

Tous les paramètres sont enregistrés avec le fichier du schéma de procédé et restaurés automatiquement lorsque le schéma de procédé est rouvert.

#### ExtraProperties pour l’optimisation et la sensibilité {#sec:tealca_extraprops}

Lorsque l’exécution automatique est activée, chaque résolution du schéma de procédé met automatiquement à jour tous les indicateurs clés de performance (KPI) de la TEA et de l’ACV dans les `ExtraProperties` du schéma de procédé. Ils peuvent ainsi servir de fonctions objectif ou de contraintes dans les outils intégrés d’optimisation et d’analyse de sensibilité de DWSIM.

###### KPI de la TEA écrits dans ExtraProperties

Les clés suivantes sont mises à jour après chaque résolution lorsque l’exécution automatique de la TEA est activée (voir §[API programmatique](18-analyse-technico-economique-tea.md#sec:tea_api) pour la liste complète) :







| **Clé**                          | **Utilisation typique**               |
|:---------------------------------|:--------------------------------------|
| `TEA_NPV_USD`                    | Fonction objectif (maximiser)         |
| `TEA_IRR`                        | Fonction objectif (maximiser)         |
| `TEA_PaybackPeriod_Years`        | Contrainte (minimiser)                |
| `TEA_ROI`                        | Fonction objectif (maximiser)         |
| `TEA_ProductionCost_PerKg`       | Fonction objectif (minimiser)         |
| `TEA_TotalCapitalInvestment_USD` | Contrainte (limite budgétaire)        |
| `TEA_AnnualOperatingCosts_USD`   | Contrainte ou variable de sensibilité |
| `TEA_AnnualRevenue_USD`          | Variable de sensibilité               |



###### KPI de l’ACV écrits dans ExtraProperties

Les clés suivantes sont mises à jour après chaque résolution lorsque l’exécution automatique de l’ACV est activée (voir §[API programmatique](19-analyse-du-cycle-de-vie-acv.md#sec:lca_api) pour la liste complète) :







| **Clé**          | **Utilisation typique**                     |
|:-----------------|:--------------------------------------------|
| `LCA_GWP_PerFU`  | Fonction objectif (minimiser) ou contrainte |
| `LCA_GWP_Annual` | Contrainte (plafond d’émissions)            |
| `LCA_AP_PerFU`   | Optimisation multi-objectif                 |
| `LCA_EP_PerFU`   | Optimisation multi-objectif                 |
| `LCA_ADP_PerFU`  | Indicateur d’efficacité énergétique         |



###### Utilisation dans l’optimisation de DWSIM

Dans les outils d’analyse de sensibilité (*Sensitivity Analysis*) ou d’optimisation de DWSIM, ces clés `ExtraProperties` peuvent être référencées comme variables objectif. Par exemple, pour minimiser le coût de production en faisant varier la température d’un réacteur :

1.  Activez l’exécution automatique de la TEA dans les paramètres d’intégration.

2.  Dans l’outil d’optimisation de DWSIM, définissez comme objectif la minimisation de `TEA_ProductionCost_PerKg`.

3.  Ajoutez les variables de décision (par exemple la température et la pression du réacteur).

4.  Chaque itération d’optimisation résout le schéma de procédé, ce qui déclenche l’exécution automatique de la TEA et met à jour les KPI avant que l’optimiseur ne les lise.

Les études multi-objectifs peuvent combiner des KPI de la TEA et de l’ACV : minimiser à la fois `TEA_ProductionCost_PerKg` et `LCA_GWP_PerFU` pour trouver des conceptions optimales au sens de Pareto.

#### Interopérabilité TEA–ACV {#sec:tea_lca_interop}

Lorsque les deux extensions sont actives, elles interagissent automatiquement :

- L’extension TEA lit les valeurs de GWP dans les résultats de l’ACV pour calculer une ligne « Taxe carbone » dans le détail de l’OPEX, avec le prix du carbone indiqué par l’utilisateur (\$/tonne CO$_2$-eq).

- L’indice d’éco-efficacité du résumé des résultats de la TEA combine le coût de production de la TEA et le potentiel de réchauffement climatique de l’ACV (voir §[Indice d’éco-efficacité](18-analyse-technico-economique-tea.md#sec:tea_ecoeff)).

Les deux extensions fonctionnent seules ; les fonctions d’interopérabilité ne sont disponibles que lorsque les deux ont été exécutées.

