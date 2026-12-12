# Propriétés dynamiques des opérations unitaires

En plus des blocs de simulation dynamique dédiés (indicateurs, régulateurs), de nombreuses opérations unitaires standard exposent des propriétés dynamiques avancées lorsque le schéma de procédé s’exécute en mode dynamique. Ces propriétés commandent des phénomènes physiques tels que la masse thermique des parois, l’échange thermique avec l’ambiance, l’inertie de rotation et l’encrassement. Cette section décrit les améliorations dynamiques disponibles pour chaque catégorie d’opération unitaire.

#### Réservoir

Le réservoir prend désormais en charge un bilan d’énergie rigoureux avec pertes thermiques vers l’ambiance et un mode de réservoir fermé avec suivi de la pression de l’espace vapeur. Les propriétés dynamiques suivantes sont disponibles :

- **Closed Tank** : lorsqu’il est activé, le réservoir est modélisé comme une cuve étanche. La pression est calculée à partir du flash volume-température du contenu accumulé au lieu d’être fixée à la pression atmosphérique.

- **Ambient Temperature** et **Ambient UA Product** : lorsque UA \> 0, l’échange thermique avec l’environnement est calculé comme $Q_{amb}=UA\,(T_{amb}-T_{fluid})$ et ajouté au bilan d’énergie à chaque pas de temps.

- **Pression de service** (*Operating Pressure*) : indique la pression interne courante (en lecture seule en mode réservoir ouvert ; calculée par flash en mode réservoir fermé).

#### Cuve (séparateur)

Le modèle dynamique de cuve a été corrigé pour utiliser le courant d’accumulation (plutôt que le courant mélangé) dans les calculs de fraction liquide et de débit massique, ce qui garantit un suivi cohérent des phases pendant les transitoires. L’EDO de la température de paroi inclut désormais correctement le pas de temps et la masse thermique de la paroi au dénominateur.

#### Réchauffeur et refroidisseur

Le réchauffeur et le refroidisseur partagent le même ensemble d’améliorations dynamiques :

- **Wall Thermal Mass** (J/K) : lorsqu’elle est réglée à une valeur supérieure à zéro, la source de chaleur ne transfère plus l’énergie directement au fluide. La source chauffe plutôt la paroi, et la paroi échange de la chaleur avec le fluide par un couplage UA interne, ce qui introduit un retard thermique réaliste.

- **Wall Temperature** (K) : la température courante de la paroi, mise à jour à chaque pas de temps par l’EDO $\frac{dT_{wall}}{dt}=\frac{Q_{source}+Q_{amb}-Q_{fluid}}{M_{wall}\,c_{p,wall}}$ .

- **Ambient Temperature** et **Ambient UA Product** : échange thermique avec l’ambiance, identique au modèle de réservoir.

#### Vanne {#sec:valve-dynamics}

La vanne modélise désormais la dynamique de l’actionneur et la détection de la cavitation :

- **Actuator Time Constant** (s) : remplace la file d’attente de retard discrète par un retard du premier ordre. L’ouverture réelle se déplace vers la cible selon $OP(t+\Delta t)=OP+\left(OP_{target}-OP\right)\left(1-e^{-\Delta t/\tau}\right)$ .

- **Opening Setpoint** (%) : l’ouverture cible de la vanne pour le retard de l’actionneur.

- **Liquid Pressure Recovery Factor** ( $F_{L}$ ) : utilisé pour la détection de la cavitation selon la norme IEC 60534.

- **Cavitation Alarm** : passe à True lorsque la perte de charge dépasse $F_{L}^{2}(P_{1}-P_{v})$ .

Lorsque le courant qui entre dans une vanne ou qui en sort maintient son débit en mode dynamique, la vanne calcule la pression de son autre côté. Si l’option **Mode dynamique : résoudre les débits spécifiés avec l’équation complète de la vanne** (*Dynamic mode: solve flow specs with the full valve equation*) est activée, la vanne trouve cette pression en inversant la même équation que celle qu’elle utilise lorsque les deux pressions sont connues, y compris les limites d’écoulement critique de la norme IEC 60534. Si le courant de sortie demande plus de débit que la vanne n’en laisse passer en écoulement critique, la simulation s’arrête avec un message qui donne le plus grand débit que la vanne peut laisser passer. Si l’option est désactivée, la vanne utilise les formes simplifiées des versions précédentes, qui ne tiennent pas compte de l’écoulement critique. Les nouvelles vannes et les vannes que l’Assistant de dynamique (*Dynamics Wizard*) dimensionne ont l’option activée. Lorsqu’un fichier enregistré par une version précédente est ouvert, ses vannes gardent l’option désactivée, afin que le fichier donne les mêmes résultats qu’auparavant. L’option se trouve dans l’éditeur de la vanne, et elle est disponible dans les modes de calcul Kv et Cv.

En régime permanent, lorsqu’une vanne en mode Kv ou Cv atteint la limite d’écoulement critique, la pression de sortie qu’elle calcule est la pression à laquelle l’écoulement devient critique, et DWSIM affiche un avertissement, parce qu’une pression plus basse en aval laisse passer le même débit.

#### Échangeur de chaleur (*Heat Exchanger*)

L’échangeur de chaleur dynamique ajoute la croissance de l’encrassement et la masse thermique de la paroi :

- **Fouling Rate** : vitesse de croissance linéaire de la résistance d’encrassement (m2.K/kW par seconde). La résistance d’encrassement courante augmente à chaque pas : $R_{f}(t)=R_{f}(t-\Delta t)+\dot{R}_{f}\,\Delta t$ . Le coefficient global effectif devient $U_{eff}=1/(1/U_{clean}+R_{f})$ .

- **Wall Thermal Mass** (J/K) et **Wall Temperature** (K) : lorsque la masse thermique de la paroi est \> 0, le transfert de chaleur est scindé en deux résistances (fluide chaud vers la paroi, paroi vers fluide froid), et la température de la paroi évolue dynamiquement entre les deux fluides.

#### Pompe, compresseur et détendeur

Ces trois opérations unitaires de machines tournantes, auparavant limitées à une délégation au régime permanent en mode dynamique, disposent désormais de modèles dynamiques complets avec accumulation de matière, suivi de la pression et inertie de rotation :

- **Volume** : volume interne du carter utilisé pour le courant d’accumulation et le flash pression-volume.

- **Rotational Inertia** ( $J$ , kg.m2) : moment d’inertie de l’ensemble tournant (moteur/générateur + roue/rotor). Lorsqu’il est \> 0, la vitesse évolue en rampe vers la cible selon $J\,d\omega/dt=\pm\tau_{motor}$ au lieu de changer instantanément.

- **Current Speed** et **Target Speed** (tr/min) : vitesse de rotation courante et vitesse de rotation de consigne.

- **Motor Torque** / **Generator Torque** (N.m) : couple moteur ou de freinage disponible.

- **Surge Flow Fraction** et **Surge Alarm** (compresseur uniquement) : lorsque le débit volumique tombe sous la fraction spécifiée du débit de conception, l’alarme de pompage est mise à True.

#### Colonne de distillation rigoureuse (*Distillation Column*)

Le modèle dynamique de colonne rigoureuse inclut les nouvelles capacités suivantes :

- **Souders-Brown Coefficient** ( $C_{SB}$ , m/s) : lorsqu’il est \> 0, active des vérifications d’engorgement et de pleurage sur chaque plateau à chaque pas de temps. L’engorgement est détecté lorsque la vitesse de la vapeur dépasse $v_{flood}=C_{SB}\sqrt{(\rho_{L}-\rho_{V})/\rho_{V}}$ ; le pleurage est détecté lorsqu’elle tombe sous 10 % de la vitesse d’engorgement.

- **Flooding Alarm** et **Weeping Alarm** : indicateurs booléens activés lorsqu’un étage dépasse la limite respective.

- **Apply Murphree Efficiency** : lorsque l’option est activée, l’efficacité d’étage de Murphree de chaque plateau est appliquée au débit de vapeur en mode dynamique, ce qui réduit proportionnellement le transfert de matière effectif.

- **Time Step Discretization** : nombre de sous-pas internes par pas d’intégration, qui permet une résolution plus fine pour la dynamique raide des colonnes.

#### Colonne de distillation shortcut

La colonne shortcut prend désormais en charge le mode dynamique avec des volumes d’accumulation séparés pour le condenseur et le rebouilleur. Le calcul en régime permanent de Fenske-Underwood-Gilliland sert à l’initialisation ; les pas de temps suivants suivent les inventaires du condenseur et du rebouilleur indépendamment, en échangeant de la vapeur (vers le haut) et du liquide de reflux (vers le bas) à chaque pas. Propriétés dynamiques disponibles :

- **Condenser Volume** et **Reboiler Volume** (m3) : volumes de rétention de liquide du ballon de reflux et du puisard du rebouilleur.

- **Condenser UA** et **Reboiler UA** (W/K) : capacité de transfert de chaleur de chaque échangeur de chaleur.

#### Filtre

Le filtre prend désormais en charge la croissance dynamique du gâteau et des cycles périodiques de lavage à contre-courant :

- **Cake Mass** (kg) : masse de gâteau accumulée, qui croît à chaque pas comme $\Delta m_{cake}=W_{solids}\,\eta\,\Delta t$ où $\eta$ est l’efficacité de séparation.

- **Backwash Interval** et **Backwash Duration** (s) : lorsque l’intervalle est \> 0, le filtre alterne entre filtration et lavage à contre-courant. Pendant le lavage à contre-courant, le gâteau est évacué et le débit de filtrat s’arrête.

Le débit de filtrat est calculé à partir de la loi de Darcy en utilisant la masse de gâteau courante, la résistance spécifique du gâteau et la résistance du média filtrant.

#### Séparateur de constituants (*Component Separator*)

Le séparateur de constituants (*Component Separator*) prend désormais en charge le mode dynamique avec une rétention interne. La matière s’accumule dans un volume spécifié par la propriété **Volume**, et les fractions de séparation des composants sont appliquées au contenu accumulé à chaque pas de temps.

#### Séparateur de solides (*Solids Separator*)

Le séparateur de solides (*Solids Separator*) prend désormais en charge le mode dynamique avec rétention de solides et vidange discontinue :

- **Solids Holdup** (kg) : masse de solides accumulée courante, qui croît selon l’efficacité de séparation configurée.

- **Maximum Solids Holdup** (kg) : lorsqu’elle est \> 0, les solides s’accumulent jusqu’à ce que le maximum soit atteint ; une vidange discontinue est alors déclenchée et la rétention revient à zéro. Lorsqu’elle est réglée à 0, la vidange est continue.

