# Blocs de schéma de procédé pour la simulation dynamique

#### Indicateur analogique

Affiche un indicateur analogique sur le schéma de procédé. L’indicateur est associé à une propriété d’un objet du schéma de procédé.

#### Indicateur numérique

Affiche un indicateur numérique sur le schéma de procédé. L’indicateur est associé à une propriété d’un objet du schéma de procédé.

#### Indicateur de niveau

Affiche un indicateur de niveau sur le schéma de procédé. L’indicateur est associé à une propriété d’un objet du schéma de procédé.

#### Régulateur PID

Texte d’introduction tiré de Wikipédia : <https://en.wikipedia.org/wiki/PID_controller>

##### Introduction

Un régulateur proportionnel-intégral-dérivé (régulateur PID ou régulateur à trois termes) est un mécanisme de boucle de régulation à rétroaction très répandu dans les systèmes de commande industriels et dans diverses autres applications nécessitant une commande modulée en continu. Un régulateur PID calcule en continu une valeur d’erreur ${\displaystyle e(t)}$ comme la différence entre une consigne souhaitée (SP) et une variable de procédé mesurée (PV), et applique une correction fondée sur des termes proportionnel, intégral et dérivé (notés respectivement P, I et D), d’où son nom.

Concrètement, il applique automatiquement une correction précise et réactive à une fonction de commande. Un exemple quotidien est le régulateur de vitesse d’une voiture, où la montée d’une côte ferait baisser la vitesse si seule une puissance moteur constante était appliquée. L’algorithme PID du régulateur ramène la vitesse mesurée à la vitesse souhaitée avec un minimum de retard et de dépassement, en augmentant la puissance délivrée par le moteur.

##### Fonctionnement fondamental

La caractéristique distinctive du régulateur PID est la capacité d’utiliser les trois termes de commande, proportionnel, intégral et dérivé, pour influencer la sortie du régulateur et appliquer une commande précise et optimale. Le schéma fonctionnel de la ([1](#fig:dyn1-1)) montre les principes selon lesquels ces termes sont générés et appliqués. Il représente un régulateur PID, qui calcule en continu une valeur d’erreur $e(t)$ comme la différence entre une consigne souhaitée $\textrm{SP}=r(t)$ et une variable de procédé mesurée $\textrm{PV}=y(t)$ , et applique une correction fondée sur des termes proportionnel, intégral et dérivé. Le régulateur tente de minimiser l’erreur au cours du temps en ajustant une variable de commande $u(t)$ , comme l’ouverture d’une vanne de régulation, à une nouvelle valeur déterminée par une somme pondérée des termes de commande.



<a id="fig:dyn1-1"></a>
![<span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Schéma fonctionnel d’un régulateur PID dans une boucle à rétroaction. r(t) est la valeur de procédé souhaitée ou consigne (SP), et y(t) est la valeur de procédé mesurée (PV). (source : Wikipédia)](images/screens60/PID_en.png)

*Figure 1: <span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Schéma fonctionnel d’un régulateur PID dans une boucle à rétroaction. r(t) est la valeur de procédé souhaitée ou consigne (SP), et y(t) est la valeur de procédé mesurée (PV). (source : Wikipédia)*



Dans ce modèle :

- Le terme **P** est proportionnel à la valeur courante de l’erreur PV − SP $e(t)$ . Par exemple, si l’erreur est grande et positive, la sortie de commande sera proportionnellement grande et positive, compte tenu du facteur de gain « K ». Une commande proportionnelle seule entraînera un écart entre la consigne et la valeur réelle du procédé, car elle a besoin d’une erreur pour générer la réponse proportionnelle. S’il n’y a pas d’erreur, il n’y a pas de réponse corrective.

- Le terme **I** tient compte des valeurs passées de l’erreur PV − SP et les intègre dans le temps pour produire le terme I. Par exemple, s’il reste une erreur PV − SP résiduelle après l’application de la commande proportionnelle, le terme intégral cherche à éliminer l’erreur résiduelle en ajoutant un effet de commande dû à la valeur cumulée historique de l’erreur. Lorsque l’erreur est éliminée, le terme intégral cesse de croître. Il en résulte que l’effet proportionnel diminue à mesure que l’erreur décroît, mais cela est compensé par l’effet intégral croissant.

- Le terme **D** est la meilleure estimation de la tendance future de l’erreur PV − SP, fondée sur sa vitesse de variation actuelle. On l’appelle parfois « commande anticipative », car il cherche en pratique à réduire l’effet de l’erreur SP − PV en exerçant une influence de commande générée par la vitesse de variation de l’erreur. Plus la variation est rapide, plus l’effet de commande ou d’amortissement est grand.







Réglage L’équilibre de ces effets est obtenu par le réglage de la boucle afin de produire la fonction de commande optimale. Les constantes de réglage sont notées « K » et doivent être déterminées pour chaque application de régulation, car elles dépendent des caractéristiques de réponse de la boucle complète extérieure au régulateur. Celles-ci dépendent du comportement du capteur de mesure, de l’élément de commande final (comme une vanne de régulation), des éventuels retards du signal de commande et du procédé lui-même. On peut généralement saisir au départ des valeurs approchées des constantes, connaissant le type d’application, mais elles sont normalement affinées, ou réglées, en « secouant » le procédé dans la pratique, par l’introduction d’un changement de consigne et l’observation de la réponse du système.

Action de commande Le modèle mathématique et la boucle pratique ci-dessus utilisent tous deux une action de commande « directe » pour tous les termes, ce qui signifie qu’une erreur positive croissante produit une sortie de commande positive croissante pour que la somme des termes applique la correction. Cependant, la sortie est dite à action « inverse » s’il est nécessaire d’appliquer une action corrective négative. Par exemple, si la vanne de la boucle de débit était ouverte de 100 à 0 % pour une sortie de commande de 0 à 100 %, cela signifierait que l’action du régulateur doit être inversée. Certains schémas de régulation et certains éléments de commande finaux exigent cette action inverse. Un exemple serait une vanne d’eau de refroidissement, dont le mode de sécurité positive, en cas de perte de signal, serait l’ouverture à 100 % de la vanne ; une sortie de régulateur de 0 % doit donc provoquer une ouverture de la vanne de 100 %.

Emballement de l’intégrale L’emballement de l’intégrale, également appelé emballement de l’intégrateur ou emballement de la remise à zéro, désigne la situation d’un régulateur PID à rétroaction où un grand changement de consigne se produit (par exemple un changement positif) et où le terme intégral accumule une erreur importante pendant la montée (emballement), de sorte qu’il dépasse la consigne et continue d’augmenter tandis que cette erreur accumulée est résorbée (compensée par des erreurs en sens inverse). Le problème spécifique est le dépassement excessif. Ce problème peut être traité en empêchant le terme intégral de s’accumuler au-dessus ou au-dessous de bornes prédéterminées (protection anti-emballement).



##### Forme mathématique

La fonction de commande globale


\[
{\displaystyle u(t)=K_{\text{p}}e(t)+K_{\text{i}}\int_{0}^{t}e(t')\,dt'+K_{\text{d}}{\frac{de(t)}{dt}},}
\]


où ${\displaystyle K_{\text{p}}}$ , ${\displaystyle K_{\text{i}}}$ et ${\displaystyle K_{\text{d}}}$ , tous non négatifs, désignent respectivement les coefficients des termes proportionnel, intégral et dérivé (parfois notés P, I et D).

##### Utilisation sélective des termes de commande

Bien qu’un régulateur PID comporte trois termes de commande, certaines applications n’en nécessitent qu’un ou deux pour assurer une commande appropriée. Cela s’obtient en mettant à zéro les paramètres inutilisés, et le régulateur est alors appelé régulateur PI, PD, P ou I en l’absence des autres actions de commande. Les régulateurs PI sont assez courants dans les applications où l’action dérivée serait sensible au bruit de mesure, mais où le terme intégral est souvent nécessaire pour que le système atteigne sa valeur cible.

##### Aperçu des méthodes de réglage

Il existe plusieurs méthodes pour régler une boucle PID. Les méthodes les plus efficaces impliquent généralement l’élaboration d’une forme de modèle de procédé, puis le choix de P, I et D à partir des paramètres du modèle dynamique. Les méthodes de réglage manuel peuvent être relativement longues, en particulier pour les systèmes dont les temps de boucle sont longs.

Le choix de la méthode dépendra en grande partie de la possibilité ou non de mettre la boucle hors ligne pour le réglage, ainsi que du temps de réponse du système. Si le système peut être mis hors ligne, la meilleure méthode de réglage consiste souvent à soumettre le système à un échelon d’entrée, à mesurer la sortie en fonction du temps et à utiliser cette réponse pour déterminer les paramètres de commande.

###### Réglage manuel

Si le système doit rester en ligne, une méthode de réglage consiste d’abord à mettre à zéro les valeurs de $K_{i}$ et de $K_{d}$ . Augmentez $K_{p}$ jusqu’à ce que la sortie de la boucle oscille, puis réglez $K_{p}$ à environ la moitié de cette valeur pour obtenir une réponse de type « décroissance au quart d’amplitude ». Augmentez ensuite $K_{i}$ jusqu’à ce que tout écart soit corrigé en un temps suffisant pour le procédé. Toutefois, un $K_{i}$ trop élevé provoquera de l’instabilité. Enfin, augmentez $K_{d}$ , si nécessaire, jusqu’à ce que la boucle atteigne sa référence assez rapidement après une perturbation de charge. Toutefois, un $K_{d}$ trop élevé provoquera une réponse excessive et un dépassement. Un réglage rapide d’une boucle PID dépasse généralement un peu la consigne pour l’atteindre plus vite ; cependant, certains systèmes ne peuvent pas accepter de dépassement, auquel cas un système en boucle fermée suramorti est nécessaire, ce qui exige un réglage de $K_{p}$ nettement inférieur à la moitié de celui de $K_{p}$ qui provoquait l’oscillation.




![Récapitulatif du réglage manuel d’un PID.](images/screens60/table2_pid.png)

*Récapitulatif du réglage manuel d’un PID.*



###### Méthode de Ziegler–Nichols

Une autre méthode de réglage heuristique est connue formellement sous le nom de méthode de Ziegler–Nichols, introduite par John G. Ziegler et Nathaniel B. Nichols dans les années 1940. Comme dans la méthode précédente, les gains $K_{i}$ et $K_{d}$ sont d’abord mis à zéro. Le gain proportionnel est augmenté jusqu’à atteindre le gain limite $K_{u}$ , auquel la sortie de la boucle se met à osciller en permanence. $K_{u}$ et la période d’oscillation $T_{u}$ servent à fixer les gains comme suit :




![Réglage de Ziegler-Nichols.](images/screens60/table1_pid.png)

*Réglage de Ziegler-Nichols.*



Ces gains s’appliquent à la forme parallèle idéale du régulateur PID. Lorsqu’ils sont appliqués à la forme PID standard, seuls les paramètres de temps intégral et dérivé ${\displaystyle T_{i}}$ et $T_{d}$ dépendent de la période d’oscillation $T_{u}$ .

##### Implémentation dans DWSIM

Le modèle de régulateur PID (*PID Controller*) de DWSIM permet de configurer $K_{p}$ , $K_{i}$ et $K_{d}$ , de définir le type d’action (directe ou inverse), de définir la valeur de la protection anti-emballement de l’intégrale (*Wind-Up Guard*) et d’activer ou de désactiver le régulateur. En mode Panneau de commande (temps réel) (*Control Panel*), un clic sur l’icône du régulateur PID affiche un petit panneau où vous pouvez l’activer ou le désactiver, le régler en mode de fonctionnement AUTO ou MANUAL et modifier les valeurs de SP et/ou de MV.

###### Formes de PID

DWSIM prend en charge deux formes de régulateur PID. La forme **parallèle** (par défaut) calcule les trois termes de façon indépendante :



\[
u=K_{p}\,e+K_{i}\int e\,dt+K_{d}\,\frac{de}{dt}+\mathrm{offset}
\]


La forme **ISA/standard** exprime le régulateur en fonction du gain proportionnel $K_{p}$ , du temps intégral $T_{i}=K_{p}/K_{i}$ et du temps dérivé $T_{d}=K_{d}/K_{p}$ :



\[
u=K_{p}\left(\beta\,e+\frac{1}{T_{i}}\int e\,dt+T_{d}\,\frac{de}{dt}\right)+\mathrm{offset}
\]


où $\beta$ est le poids de la consigne pour le terme proportionnel (voir ci-dessous).

###### Améliorations de la dérivée

Deux options réduisent la sensibilité au bruit et le coup de dérivée dans le terme dérivé :

- **Derivative Filter Coefficient** ( $\alpha$ , plage de 0 à 1) : applique un filtre exponentiel du premier ordre à la dérivée brute. $D_{\mathrm{filt}}=\alpha\,D_{\mathrm{filt}}+(1-\alpha)\,D_{\mathrm{raw}}$ . Une valeur de 0 désactive le filtre (par défaut).

- **Derivative on PV** : lorsque l’option est activée, le terme dérivé est calculé à partir de la variation de la variable de procédé plutôt que de la variation du signal d’erreur. Cela supprime le coup de dérivée lorsque la consigne change brusquement.

###### Pondération de la consigne

Deux facteurs de pondération permettent au régulateur de répondre différemment aux changements de consigne et aux perturbations de charge :

- **Setpoint Weight P** ( $\beta$ , 1.0 par défaut) : met à l’échelle la contribution de la consigne dans le terme proportionnel. Réduire $\beta$ sous 1.0 adoucit la réponse initiale aux changements de consigne, ce qui réduit le dépassement tout en conservant un rejet complet des perturbations.

- **Setpoint Weight D** ( $\gamma$ , 1.0 par défaut) : met à l’échelle la contribution de la consigne dans le terme dérivé, ce qui offre un contrôle supplémentaire de la réponse transitoire.

###### Transfert sans à-coup

Lorsque le régulateur passe du mode manuel au mode automatique, le terme intégral est recalculé automatiquement de sorte que la sortie du régulateur corresponde à la valeur de sortie manuelle courante au moment de la commutation. Cela évite des sauts brusques de la sortie lors des changements de mode.

###### Limites de sortie

La sortie du régulateur peut être bornée entre des valeurs minimale et maximale configurables. En outre, la protection anti-emballement de l’intégrale limite le terme intégral accumulé afin d’éviter un dépassement excessif après de grands changements de consigne ou des erreurs durables.

###### Commande en cascade

DWSIM prend en charge la commande en cascade par liaison de deux régulateurs PID. Réglez la propriété **Cascade Master ID** du régulateur interne (esclave) sur le nom du régulateur externe (maître). La sortie du régulateur maître devient alors la consigne du régulateur esclave à chaque pas de temps. Utilisez la propriété **Ordre d’exécution** (*Execution Order*) pour vous assurer que le régulateur maître s’exécute avant l’esclave.

###### Commande par anticipation

Un chemin de compensation par anticipation peut être ajouté à n’importe quel régulateur PID pour améliorer le rejet des perturbations. Configurez les propriétés suivantes :

- **Variable de perturbation** (*Disturbance Variable*) : la perturbation mesurée (objet de simulation et propriété).

- **Gain d’anticipation** (*Feedforward Gain*) : le gain statique qui relie la variation de la perturbation à la correction de sortie requise.

- **Feedforward Lag Time** : applique un filtre à retard du premier ordre à la mesure de la perturbation pour lisser l’action d’anticipation.

La sortie d’anticipation est ajoutée à la sortie du PID avant l’application de la limitation de sortie.




![Paramètres du régulateur PID.](images/screens60/pid_props.png)

*Paramètres du régulateur PID.*






![Éditeur PID en mode Panneau de commande (temps réel).](images/screens60/pid_cp.png)

*Éditeur PID en mode Panneau de commande (temps réel).*



#### Régulateur MPC

##### Introduction

La commande prédictive par modèle (MPC) est une stratégie de commande avancée des procédés qui utilise un modèle dynamique du procédé pour prédire le comportement futur et optimiser les actions de commande sur un horizon de temps fini. Contrairement aux régulateurs PID à boucle unique, la MPC peut traiter des systèmes à entrées multiples et sorties multiples (MIMO) avec des contraintes à la fois sur les entrées et sur les sorties.

DWSIM implémente l’algorithme de commande par matrice dynamique (DMC), l’une des formulations de MPC les plus répandues dans les industries de procédé. Le régulateur utilise des modèles de réponse indicielle pour relier les variations des variables manipulées (MV) à leurs effets sur les variables contrôlées (CV). Les perturbations mesurées (DV), dotées de leurs propres modèles, ajoutent une anticipation.

##### Paramètres de configuration

Le régulateur MPC comporte les principaux paramètres de réglage suivants :

- **Horizon de prédiction** (*Prediction Horizon*) ( $P$ ) : le nombre de pas de temps futurs sur lesquels le régulateur prédit la sortie du procédé. Un horizon plus long saisit mieux la dynamique du procédé mais augmente le calcul. Par défaut : 30.

- **Horizon de commande** (*Control Horizon*) ( $M$ ) : le nombre de mouvements de commande futurs que calcule l’optimiseur. Après $M$ pas, le mouvement de commande est maintenu constant pour le reste de l’horizon de prédiction. Par défaut : 5.

- **Période d’échantillonnage** (*Sample Time*) : l’intervalle de temps en secondes entre deux actions de commande consécutives. Dans une exécution dynamique, le régulateur agit à des multiples entiers de l’intervalle de commande de l’intégrateur (le pas d’intégration multiplié par la fréquence de calcul de la commande) : la période d’échantillonnage est arrondie au multiple le plus proche, et une période plus courte qu’un intervalle fait agir le régulateur à chaque intervalle. Les coefficients de réponse indicielle sont générés à l’intervalle réellement utilisé. Par défaut : 1.0 s.

- **Pondération de suppression des mouvements** (*Move Suppression Weight*) ( $\lambda$ ) : pénalise les grands mouvements de commande pour produire des trajectoires de MV plus lisses. Des valeurs plus élevées donnent une commande plus prudente et plus lente. La pondération est relative à la diagonale moyenne de $A^{T}QA$ pour chaque MV, de sorte qu’elle n’a pas d’unité et conserve sa signification quelle que soit la taille du gain du procédé. Des valeurs comprises entre 0.1 et 1 conviennent à la plupart des boucles ; $\lambda=0$ donne la réponse la plus rapide et est trop agressif pour les procédés intégrateurs. Par défaut : 0.1.

- **Utiliser les perturbations mesurées** (*Use Measured Disturbances*) : active ou désactive l’anticipation issue des modèles de perturbation. Si elle est désactivée, le régulateur continue de lire et d’enregistrer les perturbations. Par défaut : activée.

L’horizon de prédiction multiplié par la période d’échantillonnage doit couvrir la majeure partie de la réponse du procédé (temps mort plus trois à quatre constantes de temps). Un horizon de commande de 1 donne une réponse lisse et plus lente ; 3 à 5 mouvements en donnent une plus rapide.

##### Variables contrôlées et variables manipulées

Chaque variable contrôlée (CV) est liée à une propriété d’un objet de simulation et peut être configurée avec :

- **Valeur min/max** : la plage de fonctionnement souhaitée pour la CV. Le régulateur dirige la CV vers le milieu de cette plage.

- **Pondération** : l’importance relative de cette CV dans l’objectif de commande. Les CV de pondération plus élevée sont prioritaires lorsque le régulateur doit faire des compromis.

Chaque variable manipulée (MV) est également liée à une propriété d’un objet de simulation et peut être configurée avec des contraintes minimale et maximale qui limitent la plage physique de la MV.

##### Modèles de réponse indicielle

Le régulateur MPC exige un modèle de réponse indicielle pour chaque paire CV-MV, qui décrit comment un échelon unitaire de la MV affecte la CV au cours du temps. Chaque modèle est défini par une fonction de transfert du premier ordre avec temps mort (FOPDT) :



\[
G(s)=\frac{K}{\tau\,s+1}\,e^{-\theta\,s}
\]


où $K$ est le gain du procédé, $\tau$ est la constante de temps et $\theta$ est le temps mort. Les coefficients de réponse indicielle sont générés automatiquement à partir de ces paramètres au moyen de :



\[
y(t)=K\left(1-e^{-(t-\theta)/\tau}\right),\quad t\geq\theta
\]


Pour identifier les paramètres FOPDT d’une paire CV-MV donnée, effectuez un essai d’échelon : faites un petit échelon sur la MV et enregistrez la réponse de la CV au cours du temps. À partir de la courbe de réponse, déterminez le gain (rapport de la variation de la CV en régime permanent à la variation de la MV), la constante de temps (temps nécessaire pour atteindre 63.2 % de la valeur finale après le début de la réponse) et le temps mort (délai initial avant que la CV ne commence à répondre).

Un niveau modifié par une vanne de sortie continue de monter ou de descendre après un échelon de la MV. Pour une telle CV, marquez le modèle comme **Intégrateur** (*Integrating*) : le gain est alors la pente de la réponse, en unités de CV par unité de MV et par seconde (pour un niveau, moins la variation du débit de sortie par unité d’ouverture divisée par la masse volumique du liquide et par la section du réservoir), la constante de temps est un retard facultatif avant la rampe, et la réponse indicielle devient



\[
y(t)=K\left[(t-\theta)-\tau\left(1-e^{-(t-\theta)/\tau}\right)\right],\quad t\geq\theta
\]


Le régulateur traite aussi l’erreur de modèle d’une CV intégratrice comme une rampe, de sorte que le niveau revient à sa consigne après un changement du débit d’entrée.

##### Loi de commande

À chaque pas de commande $k$ , le régulateur conserve $\hat{y}(k+i)$ , les valeurs de CV prédites à partir de tous les mouvements passés des MV. La prédiction est décalée d’un échantillon, mise à jour avec les mouvements de MV mesurés depuis le dernier pas, puis ramenée sur la mesure par l’erreur de modèle $d(k)=y(k)-\hat{y}(k)$ . La réponse libre sur l’horizon de prédiction est



\[
\hat{y}^{0}(k+i)=\hat{y}(k+i)+d(k)\quad\left(+\,i\,d(k)\ \text{for an integrating CV}\right),\quad i=1\ldots P
\]


Les $M$ mouvements futurs $\Delta u$ minimisent $\left\Vert r-\hat{y}^{0}-A\Delta u\right\Vert _{Q}^{2}+\Delta u^{T}R\,\Delta u$ , où $r$ est la consigne (le milieu de la plage de la CV), $A$ est la matrice dynamique construite à partir des coefficients de réponse indicielle ( $A_{ij}=s_{i-j+1}$ pour $i\geq j$ , zéro sinon), $Q$ contient les pondérations des CV et $R$ vaut $\lambda$ fois la diagonale moyenne de $A^{T}QA$ :



\[
\Delta u=\left(A^{T}QA+R\right)^{-1}A^{T}Q\left(r-\hat{y}^{0}\right)
\]


Seul le premier mouvement de chaque MV est appliqué, borné aux limites de la MV, et le calcul est répété au pas suivant. Les mouvements effectués par l’opérateur ou limités par la borne entrent dans la prédiction tels que mesurés.

##### Perturbations mesurées

Une perturbation mesurée (DV) est une propriété du schéma de procédé que le régulateur lit sans la déplacer, comme le débit d’alimentation d’un réservoir. Liée à une CV par un modèle de perturbation, elle agit comme une anticipation : le régulateur déplace les MV dès que la perturbation change, avant que la CV ne se soit écartée de sa cible.

Un modèle de perturbation a la même forme qu’un modèle de réponse indicielle, du premier ordre avec temps mort ou intégrateur, avec le gain en unités de CV par unité de DV (par unité de DV et par seconde pour un modèle intégrateur). À chaque pas de commande, la variation de chaque DV depuis le dernier pas, $\Delta v(k)=v(k)-v(k-1)$ , entre dans la prédiction comme un mouvement de MV :



\[
\hat{y}(k+i)\leftarrow\hat{y}(k+i)+s_{i+1}^{d}\,\Delta v(k),\quad i=0,1,\ldots
\]


où $s^{d}$ sont les coefficients de réponse indicielle du modèle de perturbation. La perturbation est maintenue constante sur l’horizon, de sorte que la réponse libre porte tout l’effet prédit de ses variations passées et que l’erreur de modèle $d(k)$ ne conserve que ce que les modèles n’expliquent pas. La matrice dynamique et la loi de commande restent inchangées, car une perturbation n’est pas une variable de décision. Un modèle de perturbation intégrateur fait de sa CV une CV intégratrice, avec l’extrapolation en rampe de l’erreur de modèle. La variation est placée un échantillon dans le passé, comme un mouvement de MV, ce qui est exact lorsque la période d’échantillonnage est égale au pas d’intégration : les événements d’une planification dynamique sont appliqués juste après les régulateurs.

L’anticipation est rentable lorsque la perturbation atteint la CV par un retard ou un temps mort. Sur un niveau alimenté directement par le débit perturbateur, l’extrapolation en rampe de l’erreur de modèle voit déjà la nouvelle pente un échantillon après un échelon, et le régulateur déplace la vanne de la même façon avec ou sans le modèle de perturbation. Avec un second réservoir devant celui qui est régulé, un retard d’environ 115 s, le modèle de perturbation a fait passer le plus grand écart de niveau après un échelon d’alimentation de 10 à 15 kg/s de 0.027 m à 0.009 m.

Une perturbation sans modèle, ou avec l’option Utiliser les perturbations mesurées (*Use Measured Disturbances*) désactivée, laisse les mouvements exactement tels qu’ils sont sans perturbations. Une perturbation qui ne peut pas être lue (son objet a été supprimé) n’entraîne aucun mouvement. Le graphique DV Trends montre les valeurs de perturbation enregistrées à chaque pas de commande.

##### Implémentation dans DWSIM

Le régulateur MPC (*MPC Controller*) est disponible dans la palette des blocs de schéma de procédé pour la simulation dynamique. Pour configurer un régulateur MPC :

1.  Ajoutez des variables contrôlées (CV) en sélectionnant des objets de simulation et leurs propriétés. Définissez la plage de fonctionnement souhaitée (min/max) et la pondération relative de chaque CV.

2.  Ajoutez des variables manipulées (MV) en sélectionnant les objets de simulation et les propriétés que le régulateur ajustera. Définissez les contraintes physiques (min/max) de chaque MV.

3.  Ajoutez un modèle de réponse indicielle pour chaque paire CV-MV. Saisissez les paramètres FOPDT (gain, constante de temps, temps mort) obtenus par des essais d’échelon ou par la connaissance du procédé, et marquez le modèle comme intégrateur pour un niveau ou une autre CV qui intègre la MV. Le régulateur génère automatiquement les coefficients discrets de réponse indicielle.

4.  Si nécessaire, ajoutez des perturbations mesurées (DV) et un modèle de perturbation pour chaque CV qu’une perturbation affecte, avec son gain, sa constante de temps, son temps mort et l’option intégrateur, comme pour les modèles de réponse indicielle.

5.  Configurez l’horizon de prédiction, l’horizon de commande, la période d’échantillonnage et la pondération de suppression des mouvements.

Le régulateur MPC est appelé à chaque calcul de commande de l’intégrateur dynamique et agit à la période d’échantillonnage. Il lit les valeurs courantes des CV, calcule les mouvements de MV optimaux à partir des modèles de réponse indicielle et des pondérations et contraintes configurées, et applique le premier mouvement de commande à la simulation. La propriété Ordre d’exécution (*Execution Order*) détermine l’ordre dans lequel plusieurs régulateurs sont évalués lorsqu’il y en a plus d’un dans le schéma de procédé. Les variables, les modèles de réponse indicielle et de perturbation et le réglage sont enregistrés avec le fichier de simulation.

#### Régulateur Python

Le **régulateur Python** (*Python Controller*) est un régulateur personnalisé en mode dynamique, dans lequel la relation entre la variable de procédé, la consigne et la variable manipulée est définie par un script IronPython.

Pour plus d’informations, consultez l’exemple *Dynamic Water Tank Level Control with Custom Controller*.




![Exemple de code de régulateur Python.](images/screens83/v83-5.png)

*Exemple de code de régulateur Python.*



#### Zone de saisie

La zone de saisie (*Input Box*) peut être associée à une propriété d’un objet du schéma de procédé. Un clic sur la zone affiche un champ de saisie dans lequel l’utilisateur peut modifier directement la valeur de la propriété.

#### Interrupteur

L’interrupteur peut être associé à une propriété d’un objet du schéma de procédé. Changer la valeur de l’interrupteur fait passer la propriété associée entre deux valeurs prédéfinies.

