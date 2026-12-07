# Récupération des arômes

Le bloc prend le condensat du premier effet de l’évaporateur et produit l’essence de phase aqueuse et l’huile d’essence. Le strip et la chaleur du rebouilleur (un courant d’énergie) entrent ; l’essence de phase aqueuse, l’huile d’essence et l’eau strippée sortent.

- **Colonne** (*Column*) **:** une colonne de distillation avec un rebouilleur et un condenseur total, 10 étages de rectification et 6 étages d’épuisement par défaut. Le bloc résout les bilans par composant des étages à débits molaires constants, un composé à la fois, et met à jour les valeurs de K de chaque étage à partir de son liquide.

- **Valeurs de K :** le bloc prend des points de bulle du paquet à 14 teneurs en éthanol du liquide, de l’eau pure à 55 % d’éthanol, et chaque étage prend les valeurs de K à sa propre teneur en éthanol.

- **Composés de l’huile :** les terpènes, le linalol et les aldéhydes sont distillés à la vapeur. L’huile libre au-dessus de sa solubilité bout avec l’eau, de sorte qu’ils sortent avec le distillat.

- **Spécification :** l’éthanol de l’essence de phase aqueuse (13 % par défaut ; 12 à 15 % dans les usines \[11\]) ou le facteur de concentration par rapport à l’alimentation. Le débit de vapeur du rebouilleur fixe l’épuisement et le reflux.

- **Refroidisseur et décanteur :** le distillat est refroidi à 4 °C \[14\], et un décanteur sépare l’essence de phase aqueuse de l’huile d’essence par l’équilibre liquide-liquide du paquet. La phase huile prend une partie de l’éthanol, de sorte que le bloc corrige la colonne jusqu’à ce que l’essence de phase aqueuse respecte la spécification.

#### Résultats {#résultats-27-.unnumbered}

Le bloc rapporte les puissances du rebouilleur, du condenseur et du refroidisseur, le débit de vapeur et le taux de reflux, les températures de tête et de fond, les débits et le facteur de concentration, l’éthanol de l’essence et de l’eau strippée, la récupération de chaque composé d’arôme, les rapports acétaldéhyde/éthanol et butyrate d’éthyle/éthanol de l’essence, le d-limonène de l’huile d’essence, et la taille de la colonne.







| Essence de phase aqueuse à 13 % d’éthanol             | Bloc | Référence      |
|:------------------------------------------------------|:-----|:---------------|
| Facteur de concentration en volume par rapport au jus |      | à 150 \[15\]   |
| Acétaldéhyde/éthanol                                  |      | à 0.05 \[16\]  |
| Butyrate d’éthyle/éthanol                             |      | à 0.005 \[16\] |
| Méthanol/éthanol                                      |      | \[11\]         |
| d-Limonène de l’huile d’essence                       | %    | % \[11\]       |



Le facteur de concentration est plus élevé que les 150 typiques parce que le strip de l’évaporateur DOE porte 76 % de l’éthanol du jus ; si le strip en prenait la totalité, la même essence serait concentrée environ 145 fois.

