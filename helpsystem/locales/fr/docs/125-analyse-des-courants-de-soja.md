# Analyse des courants de soja

L’utilitaire se trouve dans le menu Utilitaires. Il travaille sur la composition globale d’un courant et rapporte :

- **Composition :** l’humidité, l’huile (triglycérides, acides gras libres, phosphatides, stérols, tocophérols et squalène), l’hexane en ppm, la protéine (N $\times$ 6.25), les glucides solubles, la fibre, les cendres, l’huile dans une miscella (huile rapportée à huile et hexane), le savon et les produits chimiques de raffinage ;

- **Tourteau en base sèche :** la protéine, l’huile, la fibre et les cendres sans l’eau et l’hexane ;

- **Qualité de l’huile :** les acides gras libres en acide oléique, les indices d’acide, d’iode et de saponification, l’insaponifiable, les tocophérols, stérols et squalène en mg/kg d’huile, le phosphore en mg/kg d’huile, les phosphatides, le savon et le profil en acides gras.

Les indices d’iode et de saponification proviennent des acides gras de l’huile, et le squalène, les stérols et les phosphatides ajoutent leurs doubles liaisons à l’indice d’iode comme dans le titrage de Wijs. Le préréglage d’huile brute donne un indice d’iode de 131.5 et un indice de saponification de 191.2 mg KOH/g, dans les plages du Codex.

L’utilitaire écrit aussi un courant à partir des grandeurs de l’usine. Il propose cinq types de courants : graine ou flocons de soja, tourteau, miscella, huile brute et huile raffinée. Chaque type prend un profil en acides gras, les acides gras libres, les stérols, les tocophérols avec leur part alpha, le squalène et le phosphore. Les valeurs prédéfinies sont la graine de la base de conception (13 % d’humidité, 35.5 % de protéine, 19.5 % d’huile), un tourteau hipro à 48 % de protéine, une miscella complète à 28 % d’huile, une huile brute avec 0.5 % d’AGL et 720 ppm de phosphore, et une huile RBD. Remplacez-les par les données de l’usine.

Après chaque calcul, le paquet écrit les propriétés de courant *Soybean: ...* (humidité, huile, protéine, protéine en base sèche, hexane, huile dans la miscella, acides gras libres, indice d’iode, phosphore et savon), de sorte que les ajustements, les spécifications et le tableur peuvent les lire.

