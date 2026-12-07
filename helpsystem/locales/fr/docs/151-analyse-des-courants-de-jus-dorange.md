# Analyse des courants de jus d’orange

L’utilitaire se trouve dans le menu Utilitaires. Il travaille sur la composition globale d’un courant, de sorte qu’il n’a pas besoin que le courant soit calculé, et il rapporte :

- **Le sérum (eau et solides solubles) :** le Brix, qui compte tous les solides solubles, de sorte que c’est le Brix corrigé de l’acide du laboratoire de l’usine ; les sucres totaux, le saccharose, le glucose et le fructose ; l’acidité en acide citrique ; les non-sucres ; et le rapport Brix/acide. La pulpe n’est pas un soluté.

- **La masse volumique du sérum à 20 °C :** celle de la solution de saccharose du même Brix.

- **Le courant :** eau, solides solubles, solides insolubles, huile (les terpènes, le linalol et les aldéhydes) et éthanol, en %.

- **Huile récupérable :** le volume de l’huile à 845 kg/m$^3$ rapporté au volume du courant à 20 °C, et la part de d-limonène dans l’huile.

- **Arôme :** éthanol, méthanol, acétaldéhyde, les esters, les aldéhydes et le linalol, en mg/kg.

- **Débits** (*Flows*) **:** les solides solubles et le concentré à 66 Brix qu’ils produisent.

L’utilitaire écrit aussi un courant à partir des grandeurs du laboratoire de l’usine : le Brix ou l’humidité, l’acidité, les non-sucres, la répartition des sucres, les solides insolubles, l’huile et son profil (huile d’écorce pressée à froid ou huile d’essence, Orange Book Tableau 8.1 \[11\]), l’éthanol et quatre composés d’arôme. Neuf valeurs prédéfinies couvrent une usine : le fruit (composition USDA), le jus à simple concentration à 11.5 Brix, le FCOJ à 66 Brix, l’essence de phase aqueuse, l’huile d’essence, l’huile d’écorce pressée à froid, l’émulsion de l’extracteur, le résidu d’écorce et les granulés. Remplacez-les par les données de l’usine.

Comme les autres outils d’analyse de courants, l’utilitaire copie le tableau du courant sélectionné, l’exporte vers un fichier CSV ou texte, et exporte un tableau avec une colonne pour chaque courant de matière.

