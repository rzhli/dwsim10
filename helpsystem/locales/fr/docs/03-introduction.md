Ce document est un guide complet pour configurer, exécuter et analyser des simulations de procédés en régime permanent et dynamiques dans DWSIM. Son contenu suit le déroulement habituel d’une simulation: choisir les modèles thermodynamiques, définir la topologie du schéma de procédé, spécifier les conditions opératoires, résoudre le système d’équations et interpréter les résultats. Chaque étape est illustrée par des captures d’écran annotées et par une description détaillée des éléments d’interface concernés.

DWSIM dispose de deux interfaces utilisateur graphiques: l’interface classique (*Classic UI*) et l’interface multiplateforme (*Cross-Platform UI*).

- L’interface classique est construite sur la bibliothèque de classes graphiques **Windows Forms** ([link](https://en.wikipedia.org/wiki/Windows_Forms)), l’interface d’origine utilisée depuis les toutes premières versions de DWSIM. Comme Windows Forms est une boîte à outils native de Windows, cette interface n’est disponible que sous Microsoft Windows.




![Interface classique sous Windows 10 + .NET Framework 4.8.](images/screens100/15.png)

*Interface classique sous Windows 10 + .NET Framework 4.8.*



- L’interface multiplateforme est construite sur **Avalonia** ([link](https://avaloniaui.net/)), un framework d’interface utilisateur multiplateforme pour .NET qui fonctionne sous Windows, Linux et macOS, sur les processeurs x64 comme ARM64. Contrairement à une surcouche de boîte à outils native, Avalonia ne délègue pas le dessin aux widgets du système d’exploitation: chaque contrôle est dessiné par Avalonia lui-même sur un canevas *Skia* ([link](https://skia.org/)), la même bibliothèque graphique que DWSIM utilise déjà pour dessiner le schéma de procédé. L’interface a donc le même aspect et le même comportement sur les trois systèmes d’exploitation, et ce manuel ne la décrit qu’une seule fois.

Jusqu’à DWSIM 9, l’interface multiplateforme reposait sur Eto.Forms et s’affichait avec WPF sous Windows, GTK sous Linux et Cocoa sous macOS. DWSIM 10 remplace cette couche par Avalonia. Ce changement a modifié la disposition des fenêtres - les simulations sont désormais des documents à onglets dans une seule fenêtre principale ancrable, et non plus des fenêtres de premier niveau distinctes - et il a comblé les dernières lacunes fonctionnelles par rapport à l’interface classique.

Sous Windows, les deux interfaces sont installées et vous pouvez utiliser l’une ou l’autre; l’interface classique s’ouvre par défaut. Sous Linux et macOS, l’interface multiplateforme est la seule interface disponible. Elle est distribuée sous la forme d’une application autonome: l’environnement d’exécution .NET est livré avec elle, si bien que ni Mono ni l’installation séparée d’un environnement d’exécution ne sont nécessaires.

