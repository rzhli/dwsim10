# Décoloration de l’huile

L’huile et la terre de blanchiment entrent dans un décolorateur sous vide, et un filtre sépare l’huile décolorée de la terre usée.

- **Couleur, chlorophylle et indice de peroxyde :** les courants ne les portent pas, de sorte que ce sont des données d’entrée du bloc, et le bloc donne leurs valeurs à la sortie avec l’isotherme de Freundlich relative $(1-r)/m = \alpha\,r^{b}$, où $r$ est la fraction restante et $m$ la dose d’argile en % de l’huile \[19\]. Avec $b = 1$, les valeurs par défaut de $\alpha$ reproduisent le blanchiment de Medina-Juárez et Gómez-Meza \[19\]. Ajustez $\alpha$ et $b$ sur les données de l’argile.

- **Ce que la terre retient :** tout le savon, les phosphatides jusqu’au phosphore indiqué (2 ppm), et une part des tocophérols (8.26 %).

- **Augmentation des acides gras libres :** la terre activée à l’acide augmente les acides gras libres (0.106 point par défaut) par hydrolyse des triglycérides, de sorte que le schéma de procédé a besoin de glycérol.

- **Terre usée et eau :** la terre usée retient 30 % d’huile, l’huile décolorée conserve 0.05 % d’humidité, et le reste de l’eau part au vide.

Le bloc rapporte la dose d’argile, la couleur, la chlorophylle et l’indice de peroxyde de l’huile décolorée, le débit et la dose d’argile pour une couleur rouge cible, le phosphore, le savon, les acides gras libres et les tocophérols, la terre usée et l’huile perdue avec elle, le rendement, la puissance thermique et le volume.

