# Vérification

Chaque phase du travail a un script de validation dans les sources Patreon (`plus/DWSIM.Extensions.Wastewater/validation`). Les principaux résultats :







| Vérification | Résultat |
|:---|:---|
| BSM1 en boucle ouverte (Alex et al. 2008, annexe 4) | chaque état des cinq réservoirs et des dix couches à $2\times10^{-4}$ près |
| ASM1 à 10 et 20 C, jeux BSM et Henze | 225 vérifications par rapport à un modèle Python indépendant |
| BSM2 de l’ensemble de l’usine, affluent constant | effluent à 0.3 % près du modèle Matlab de Lund après 200 jours |
| Digesteur ADM1 de BSM2 | 21 états aux chiffres imprimés près, pH 7.264 (7.263) |
| Matrice et station ASM2d | matrice à $4\times10^{-4}$ près de STR 9 ; station à 0.05 % près d’une solution indépendante |
| UASB sur eaux usées brésiliennes | dans les plages de Saliba (2016), Souza (2010), Lobato et UFMG |
| API, DAF, coagulation, neutralisation | exemple API 421, plages du BREF, exemple 9-2 de l’US EPA |
| Chlore et UV | données de Kesar et Bhatti (2022) à 4 % près, WSA 2008 |
| BSM1 dynamique, affluent diurne | ammoniac de l’effluent à 0.001 mg N/L près d’une solution précise avec des pas de 15 min |
| BSM1 par temps sec et pluvieux (Alex et al. 2008, boucle ouverte) | moyennes, EQ, production de boues et percentiles à 95 % à 0.5 % près |
| BSM1 en boucle fermée, annexe 5 et fichiers météo | régime permanent à 0.002 % près ; moyennes et indices à 0.2 % près d’un modèle Python |
| Générateur d’affluent BSM | la référence Python à $1.3\times10^{-7}$ près ; charges sur 609 jours à 0.2 % près du fichier de Lund |
| ASM3, test circulaire BSM1 (Saagi 2014) | effluent à 0.0015 % près |
| Modèle NDHA $\ce{N2O}$ | vitesses et matrice par rapport à une référence Python ; bilan de N avec $\ce{N2}$ et les gaz |
| Benchmark de biofilm BM1 de l’IWA | substrat global et flux à 3 % près |
| MBR, chenal d’oxydation, SBR | modèles Python à $4\times10^{-12}$ et 0.03 % près ; dimensionnement de membrane de manuel exact |
| Spéciation, minéraux, chimie du digesteur | minteq.v4 par rapport à des références de type PHREEQC ; digesteur de Flores-Alsina (2016) |
| Utilisation du biogaz | cogénération bsm2-python (248.9 kW$_{el}$), rendements Probiogas |
| Dimensionnement des boues activées (*Activated Sludge Designer*) | les exemples traités de A 131, Metcalf et Eddy et NBR 12209 aux arrondis près |
| Incertitude et estimation | statistiques par rapport à numpy et scipy ; paramètres BSM1 synthétiques retrouvés |



À travers le fichier météo de tempête de BSM1, DWSIM et un modèle Python indépendant concordent entre eux à 0.4 % près, mais les deux donnent un ammoniac d’effluent environ 6 % en dessous du rapport BSM1 (5.36 contre 5.68 mg N/L) et un indice de qualité de l’effluent inférieur de 2 %, tandis que les solides, la DCO et le nitrate concordent à 1.6 % près. Le fichier donne l’indice de qualité de l’affluent publié, et la cause n’est pas identifiée.

Le schéma de procédé de régression ASM2d de WaterTAP diffère du modèle publié sur cinq états (substrat soluble, phosphate, PHA et alcalinité), et la solution indépendante concorde avec DWSIM sur ceux-ci ; le code de WaterTAP écrit les coefficients d’alcalinité en masse et omet un facteur 1.5 dans deux lignes.

