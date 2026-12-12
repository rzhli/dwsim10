# L’assistant d’importation

L’assistant est organisé comme l’assistant Nouvelle simulation (*New Simulation*): les étapes sont listées à gauche, et Précédent et Suivant permettent de passer de l’une à l’autre. Rien n’est construit avant la dernière étape.

#### Fichier de simulation

Choisissez le fichier avec **Parcourir**. L’assistant indique quel simulateur et quelle version l’ont écrit et s’il est prêt à être lu. **Lire le fichier** lit le cas et prépare la conversion. Le tableau situé en dessous liste ce que le lecteur et le convertisseur ont à dire sur le cas dans son ensemble: sections ignorées, constituants sans correspondance, unités de mesure supposées.

La même page indique le modèle avec lequel l’Assistant IA répond, ainsi qu’un lien vers ses paramètres. Lorsque **Demander à l’Assistant IA ce qui n’a pas pu être converti** (*Ask the AI Assistant about what could not be converted*) est cochée, l’Assistant est sollicité pour les éléments que l’importateur a laissés ouverts : un composé qu’il n’a pas pu associer, une méthode de propriétés sans paquet défini, la cinétique d’une réaction, une unité sans équivalent. Ses réponses entrent dans la conversion sous forme de suggestions et sont listées dans le tableau. L’option est cochée par défaut lorsque l’Assistant est réglé sur un modèle qui ne s’exécute pas sur l’ordinateur, car un modèle local répond rarement bien à ces questions.

#### Unités

Une ligne pour chaque opération unitaire de la source : son nom, son type, ce qu’elle devient dans DWSIM, l’état de la conversion et les remarques. Lisez les remarques des lignes en couleur : elles indiquent ce qui a été supposé et ce qui doit être vérifié ou défini à la main après l’importation.

Décochez la case de la colonne **Construire** (*Build*) pour exclure une unité. C’est utile lorsqu’une unité est connue pour poser problème, ou pour importer d’abord une partie d’un grand schéma de procédé.

#### Courants

Les courants de matière, l’origine et la destination de chacun, ainsi que sa température, sa pression et son débit molaire. Une alimentation affiche ce que la source spécifie. Les autres courants affichent ce que la source a calculé, lorsque le fichier contient des résultats.

#### Thermodynamique

Le tableau supérieur associe les composés de la source aux composés de DWSIM. La plupart sont associés par leur numéro CAS ou par leur nom. Pour un composé qui n’a pas été associé, saisissez dans la ligne le nom qu’il porte dans DWSIM ou son numéro CAS.

Le tableau inférieur affiche le paquet de propriétés choisi pour la méthode de propriétés de la source. Sélectionnez un autre paquet dans la liste pour le modifier.

#### Construction

Choisissez l’emplacement où la simulation DWSIM est enregistrée, puis cliquez sur **Construire et résoudre**. Le tableau affiche le résultat : le nombre d’objets construits, si le schéma de procédé converge, les erreurs du solveur, ainsi que la température et le débit des courants à côté des valeurs de la source.

Lorsque **Essayer de réparer ce qui ne se résout pas** (*Try to repair what does not solve*) est cochée, l’importateur effectue plusieurs tentatives avant d’afficher le résultat. Il peut redessiner le schéma de procédé lorsque la source n’a pas de dessin exploitable, donner plus de temps au solveur, donner à une colonne plus d’itérations, demander une réparation à l’Assistant IA et, en dernier recours, exclure l’unité qui échoue. Chaque tentative est listée et la meilleure est conservée. Ces réparations ne modifient jamais les données du procédé : les conditions d’une alimentation et les spécifications d’une unité restent telles qu’elles sont dans la source. Lorsque l’Assistant estime que l’une d’elles est erronée, il le signale dans une proposition qui est affichée et que vous décidez d’appliquer ou non.

**Terminer** (*Finish*) ferme l’assistant et ouvre la simulation enregistrée.

