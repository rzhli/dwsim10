# Assistant AI

#### Vue d’ensemble

L’assistant AI de DWSIM (*DWSIM AI Assistant*) est une interface d’intelligence artificielle intégrée directement à DWSIM, qui permet aux utilisateurs d’interagir avec leurs simulations de procédés en langage naturel. Reposant sur de grands modèles de langage (LLM), l’assistant comprend l’état actuel du schéma de procédé ouvert (courants, opérations unitaires, compositions et conditions thermodynamiques) et peut répondre à des questions, modifier des paramètres, lancer le solveur et générer des rapports professionnels, le tout par une interface de discussion accessible depuis la fenêtre principale de DWSIM.




![L’assistant AI de DWSIM.](images/screens100/a11.png)

*L’assistant AI de DWSIM.*



#### Backends de LLM

L’assistant prend en charge plusieurs fournisseurs d’IA, entre lesquels on peut basculer pendant l’exécution sans redémarrer l’application. Les backends sont organisés en deux groupes:

**Backends locaux** (toute l’inférence s’exécute sur la machine de l’utilisateur, si bien qu’aucune donnée n’est envoyée à des serveurs externes):

- **Ollama**: exécuteur de modèles gratuit et open source. L’assistant détecte automatiquement la mémoire du GPU et recommande des modèles allant des modèles légers de moins de 1 milliard de paramètres (CPU seul) aux modèles de 32 milliards de paramètres qui exigent 14 GB ou plus de VRAM.

- **LM Studio**: moteur de LLM local populaire à interface graphique (port par défaut 1234). L’assistant peut lister, télécharger, charger et décharger des modèles avec l’API REST de LM Studio.

- **llama.cpp (llama-server)**: moteur d’inférence haute performance. L’assistant inclut un **llama-server intégré (embarqué)** qui peut être téléchargé et démarré automatiquement depuis le panneau de paramètres, sans installation externe. Les utilisateurs peuvent aussi se connecter à une instance externe de llama-server. Les fichiers de modèles GGUF peuvent être téléchargés directement depuis Hugging Face avec le catalogue intégré.

**Backends cloud** (nécessitent une clé d’API ou des identifiants):

- **OpenAI**: séries GPT-4.1, GPT-4o, o3 et o4-mini.

- **Anthropic Claude**: claude-sonnet-4-6, claude-opus-4-6, claude-haiku-4-5.

- **Google Gemini**: gemini-3-pro, gemini-3-flash, gemini-3-flash-lite.

- **AWS Bedrock**: utilise l’API Converse et prend en charge les familles de modèles Claude, Nova, Llama et Mistral.

- **Azure OpenAI**: nécessite une licence DWSIM Premium Supporter valide et un déploiement Azure préconfiguré.

- **Point de terminaison personnalisé**: tout point de terminaison compatible OpenAI, comme vLLM ou NVIDIA NIM.




![LLM Ollama (locaux).](images/screens100/06.png)

*LLM Ollama (locaux).*






![Paramètres des LLM dans le cloud.](images/screens100/07.png)

*Paramètres des LLM dans le cloud.*



##### Configuration d’Ollama pour l’IA locale (mode hors ligne)

###### Qu’est-ce qu’Ollama?

Ollama est un outil gratuit et open source qui permet d’exécuter de grands modèles de langage (LLM) entièrement sur votre propre ordinateur, sans connexion Internet, sans clé d’API et sans qu’aucune donnée soit envoyée à des serveurs externes. Lorsqu’il est configuré comme backend actif dans l’assistant DWSIM (*DWSIM Assistant*), tout le traitement d’IA se fait localement: les données de votre schéma de procédé, vos requêtes et les réponses ne quittent jamais votre machine. Ollama est donc le choix recommandé pour les utilisateurs qui travaillent dans des environnements isolés du réseau, avec des données de procédé confidentielles, ou qui préfèrent simplement éviter les services cloud.

###### Étape 1: installer Ollama

1.  Ouvrez un navigateur web et allez à **https://ollama.com**.

2.  Cliquez sur **Télécharger** (*Download*) et sélectionnez le programme d’installation de votre système d’exploitation (Windows, macOS ou Linux).

3.  Exécutez le programme d’installation et suivez les instructions à l’écran. Aucune configuration particulière n’est nécessaire pendant l’installation.

4.  Une fois installé, Ollama s’exécute automatiquement comme service d’arrière-plan. Il écoute par défaut sur **http://localhost:11434**.

Pour vérifier qu’Ollama fonctionne, ouvrez un terminal (Invite de commandes ou PowerShell sous Windows) et exécutez:

    ollama list

Si Ollama fonctionne correctement, cette commande affiche les modèles que vous avez déjà téléchargés (la liste peut être vide sur une installation neuve).

###### Étape 2: télécharger un modèle

Ollama a besoin qu’au moins un modèle soit téléchargé avant de pouvoir traiter des requêtes. L’assistant DWSIM (*DWSIM Assistant*) fonctionne avec tout modèle qui prend en charge l’appel d’outils (appel de fonctions). Les modèles recommandés et leurs exigences matérielles sont listés ci-dessous.

Pour télécharger un modèle, ouvrez un terminal et exécutez:

    ollama pull <model-name>

Par exemple:

    ollama pull qwen3.5:4b

Le téléchargement peut prendre plusieurs minutes selon votre connexion Internet et la taille du modèle.

###### Modèles recommandés

Les modèles suivants sont officiellement pris en charge et testés avec l’assistant DWSIM. Les modèles qui prennent en charge l’accélération GPU s’exécutent nettement plus vite lorsqu’un GPU NVIDIA ou AMD compatible est disponible.



<a id="tab:ollama-models"></a>



| **Modèle** | **Taille** | **RAM min.** | **VRAM min.** | **Remarques** |
|:---|:--:|:--:|:--:|:---|
| `qwen3.5:0.8b` | $\sim$<!-- -->500 MB | 2 GB | 1 GB (facultatif) | Ultra-léger; fonctionne sur n’importe quel matériel, y compris les vieux portables |
| `qwen3:1.7b` | $\sim$<!-- -->1.1 GB | 4 GB | 2 GB (facultatif) | Qwen3 léger avec appel d’outils natif |
| `qwen3.5:2b` | $\sim$<!-- -->1.5 GB | 4 GB | 2 GB (facultatif) | Léger et rapide sur CPU |
| `ministral-3:3b` | $\sim$<!-- -->2 GB | 4 GB | 2 GB (facultatif) | Mistral compact, rapide |
| `qwen3.5:4b` | $\sim$<!-- -->2.3 GB | 8 GB | 4 GB (facultatif) | **Par défaut**: fonctionne bien avec le CPU seul; bon équilibre pour la plupart des utilisateurs |
| `qwen3:4b` | $\sim$<!-- -->2.6 GB | 8 GB | 4 GB (facultatif) | Appel d’outils natif, 4 milliards de paramètres |
| `mistral:7b` | $\sim$<!-- -->4 GB | 8 GB | 6 GB (facultatif) | Modèle généraliste solide |
| `qwen3:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (facultatif) | Qwen3 polyvalent, bonne qualité |
| `qwen3.5:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (facultatif) | Bon équilibre vitesse/qualité |
| `llama3.1:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (facultatif) | Llama 3.1 d’usage général |
| `qwen3:14b` | $\sim$<!-- -->9 GB | 16 GB | 10 GB (requis) | Haute qualité; nécessite un GPU dédié |
| `qwen3:32b` | $\sim$<!-- -->20 GB | 32 GB | 20 GB (requis) | Excellente qualité; nécessite un GPU puissant |

Tableau 1: Modèles Ollama recommandés pour DWSIM Assistant



**Remarque:** les modèles marqués « GPU facultatif » peuvent s’exécuter avec le seul CPU et la RAM du système, mais répondent plus lentement. Les modèles marqués « GPU requis » seront d’une lenteur impraticable sans GPU compatible.

Si vous ne savez pas quel modèle choisir, `qwen3.5:4b` est un bon point de départ pour la plupart des ordinateurs. Les utilisateurs qui disposent d’un GPU NVIDIA dédié et de 8 GB ou plus de VRAM obtiendront de bien meilleures performances avec `qwen3:8b` ou `qwen3.5:8b` .

###### Étape 3: configurer l’assistant DWSIM (*DWSIM Assistant*)

Une fois Ollama installé et un modèle téléchargé:

1.  Ouvrez DWSIM et lancez l’assistant AI (avec le menu **Outils** (*Tools*) ou le bouton de la barre d’outils de l’assistant).

2.  Ouvrez le panneau **Paramètres** (*Settings*) dans la fenêtre de l’assistant.

3.  Allez à l’onglet **Général** (*General*).

4.  Sous **Backend actif**, sélectionnez **Local (Ollama)**.

5.  Le sélecteur de modèle se remplit automatiquement avec tous les modèles que vous avez installés. Sélectionnez le modèle que vous avez téléchargé à l’étape 2.

6.  Cliquez sur **Enregistrer les paramètres**.

L’assistant utilisera désormais votre installation locale d’Ollama pour toutes les requêtes d’IA.

###### Changement du port d’Ollama {#changement-du-port-dollama-.unnumbered}

Si vous avez configuré Ollama pour qu’il s’exécute sur un port autre que le port par défaut 11434 (par exemple, pour éviter des conflits avec d’autres logiciels), vous pouvez modifier le port dans l’onglet Ollama du panneau Paramètres. Saisissez le numéro de port personnalisé dans le champ **Port d’Ollama** et cliquez sur **Enregistrer les paramètres**.

###### Gestion des modèles depuis DWSIM

L’onglet **Ollama** du panneau Paramètres comprend un gestionnaire de modèles intégré qui vous permet de télécharger, d’installer et de supprimer des modèles sans quitter DWSIM. Le gestionnaire affiche tous les modèles pris en charge avec leur taille de téléchargement, leurs exigences de mémoire et leur état d’installation. Il détecte aussi automatiquement la VRAM disponible de votre GPU et met en évidence les modèles compatibles avec votre matériel. Pour installer un modèle, cliquez simplement sur le bouton Installer à côté de son nom; pour supprimer un modèle et libérer de l’espace disque, cliquez sur Supprimer.

###### Dépannage

###### L’assistant affiche « Server not running » ou ne parvient pas à se connecter. {#lassistant-affiche-server-not-running-ou-ne-parvient-pas-à-se-connecter.-.unnumbered}

Vérifiez qu’Ollama fonctionne en ouvrant un terminal et en exécutant `ollama list` . Si la commande n’est pas reconnue, réinstallez Ollama. Si la commande fonctionne mais que DWSIM ne parvient toujours pas à se connecter, vérifiez qu’aucun pare-feu ni logiciel antivirus ne bloque le port 11434.

###### Le modèle répond très lentement. {#le-modèle-répond-très-lentement.-.unnumbered}

C’est normal lorsque l’exécution se fait uniquement sur le CPU. Envisagez de télécharger un modèle plus petit, comme `qwen3.5:0.8b` ou `qwen3.5:2b` , ou de passer à un ordinateur doté d’un GPU compatible.

###### Aucun modèle n’apparaît dans le sélecteur de modèle. {#aucun-modèle-napparaît-dans-le-sélecteur-de-modèle.-.unnumbered}

Au moins un modèle doit être téléchargé avec\
`ollama pull <model-name>`\
avant d’apparaître dans DWSIM. Le gestionnaire de modèles de l’onglet de paramètres d’Ollama peut aussi servir à installer des modèles directement.

###### J’obtiens une erreur indiquant que l’appel d’outils n’est pas pris en charge. {#jobtiens-une-erreur-indiquant-que-lappel-doutils-nest-pas-pris-en-charge.-.unnumbered}

Un petit nombre de modèles Ollama ne prennent pas en charge la fonction d’appel d’outils exigée par l’assistant DWSIM. Utilisez l’un des modèles listés dans le tableau ci-dessus, dont la prise en charge de cette capacité est vérifiée.

##### Configuration de LM Studio pour l’IA locale

LM Studio est une application de bureau gratuite pour exécuter des LLM locaux avec une interface graphique. Pour l’utiliser avec l’assistant DWSIM (*DWSIM Assistant*):

1.  Téléchargez et installez LM Studio depuis **https://lmstudio.ai**.

2.  Ouvrez LM Studio, téléchargez un modèle depuis son catalogue intégré et chargez-le.

3.  Assurez-vous que le serveur local est en cours d’exécution (LM Studio le démarre automatiquement sur le port 1234).

4.  Dans l’assistant DWSIM, ouvrez **Paramètres → LM Studio** (*Settings → LM Studio*), vérifiez le port, sélectionnez le modèle chargé et cliquez sur **Enregistrer** (*Save*).

5.  Définissez le backend actif sur **LM Studio** dans l’onglet Général.

L’onglet LM Studio comprend un gestionnaire de modèles qui peut lister les modèles disponibles, en télécharger de nouveaux, et charger/décharger des modèles directement depuis DWSIM.

##### Configuration de llama.cpp (llama-server) pour l’IA locale {#configuration-de-llama.cpp-llama-server-pour-lia-locale}

llama.cpp est un moteur d’inférence C/C++ haute performance qui exécute des modèles au format GGUF. L’assistant DWSIM (*DWSIM Assistant*) propose deux façons de l’utiliser:

###### Option A: serveur intégré (recommandé)

L’assistant peut télécharger automatiquement le binaire llama-server et un modèle recommandé, puis gérer le processus du serveur en interne:

1.  Ouvrez **Paramètres → llama.cpp** (*Settings → llama.cpp*).

2.  Dans la section **Serveur intégré**, cliquez sur **Télécharger llama-server** si le binaire n’est pas encore présent. La version adaptée à votre système d’exploitation (Windows, Linux ou macOS) et à l’architecture de votre GPU est sélectionnée automatiquement.

3.  Cliquez sur **Télécharger le modèle recommandé** pour récupérer un modèle GGUF compact depuis Hugging Face.

4.  Sélectionnez le modèle téléchargé et cliquez sur **Démarrer le serveur**.

5.  Définissez le backend actif sur **llama.cpp** dans l’onglet Général.

Les paramètres avancés (couches GPU, taille du contexte, port) peuvent être ajustés dans la section dépliable avant de démarrer le serveur.

###### Option B: serveur externe

Si une instance de llama-server ou de llamafile s’exécute déjà en externe:

1.  Démarrez llama-server avec l’option`--jinja` (nécessaire pour l’appel d’outils).

2.  Dans **Paramètres → llama.cpp** (*Settings → llama.cpp*), définissez le port (8080 par défaut) et le répertoire GGUF.

3.  Sélectionnez le modèle actif et cliquez sur **Enregistrer** (*Save*).

L’onglet llama.cpp comprend aussi un catalogue de modèles GGUF pour télécharger des modèles depuis Hugging Face directement dans le répertoire de modèles configuré.

#### Interaction avec le schéma de procédé

L’assistant dispose d’un accès direct en lecture et en écriture à la simulation active. Il peut récupérer un résumé complet de tous les objets du schéma de procédé, interroger les propriétés de chaque courant et de chaque opération unitaire, modifier les températures, les pressions, les débits molaires et les compositions, ajouter des composés chimiques aux courants de matière et déclencher le solveur de DWSIM, le tout dans le cadre d’une conversation en langage naturel. Les résultats et les modifications sont reflétés immédiatement dans le schéma de procédé ouvert. Lorsque l’utilisateur pose une question sur la performance du procédé (comme les conversions, les rendements, les puretés ou les bilans d’énergie), l’assistant interroge directement les données du schéma de procédé au lieu de s’appuyer sur des connaissances générales, ce qui garantit que les réponses reposent toujours sur l’état actuel de la simulation.

#### Génération de rapports

L’assistant peut exporter des rapports de procédé professionnels aux formats texte brut (TXT), PDF et Microsoft Word (DOCX). Les rapports comprennent un inventaire complet de tous les courants de matière (température, pression, débits molaires et massiques, compositions, enthalpie, entropie et fraction de vapeur), tous les paramètres et données de dimensionnement des opérations unitaires, des indicateurs de performance du procédé, des estimations de consommation d’énergie, des suggestions d’optimisation, et une section d’estimation des coûts couvrant les dépenses d’investissement (CAPEX), les dépenses d’exploitation (OPEX) et le coût annuel total (TAC). Une capture d’écran PNG du schéma de procédé (PFD) peut aussi être exportée directement.

#### Intégration des données de l’usine (*Plant Data*)

L’assistant s’intègre facultativement aux serveurs OSIsoft/AVEVA PI Data Archive et OPC UA, ce qui permet aux utilisateurs d’interroger des données d’usine en temps réel et historiques dans leur flux de travail de simulation. L’intégration PI prend en charge la recherche de tags, les instantanés en temps réel, les données de séries temporelles archivées et interpolées, et les résumés statistiques (moyenne, minimum, maximum, écart type). L’intégration OPC UA prend en charge la navigation dans les nœuds, la lecture de valeurs en temps réel, la récupération de données historiques et la recherche récursive de nœuds. Ces intégrations ne sont activées que lorsque l’utilisateur mentionne explicitement PI ou OPC UA dans sa requête; elles n’interfèrent pas avec les requêtes de simulation normales.

#### Configuration et paramètres

Tous les paramètres sont accessibles par le panneau de paramètres intégré, organisé en dix onglets:

- **Général** (*General*): backend actif, langue et choix du modèle.

- **Ollama**: port, modèle et gestionnaire de modèles intégré (téléchargement / installation / suppression).

- **LM Studio**: port, modèle actif et gestionnaire de modèles (téléchargement, chargement/déchargement).

- **llama.cpp**: serveur intégré (téléchargement automatique du binaire et du modèle recommandé), port, modèle actif, répertoire GGUF et catalogue de modèles à télécharger depuis Hugging Face.

- **API cloud**: clés d’API pour OpenAI, Anthropic Claude, Google Gemini, AWS Bedrock et les points de terminaison personnalisés.

- **Licence**: identifiants DWSIM Premium Supporter pour débloquer Azure GPT et le mode de conception du schéma de procédé.

- **PI SDK**: nom d’hôte du serveur PI Data Archive et identifiants Windows.

- **OPC UA**: URL du serveur OPC UA, identifiants et politique de sécurité.

- **Certificats**: bundle d’AC et certificats clients pour les environnements d’entreprise dotés d’AC internes.

- **Avancé** (*Advanced*): estimation des jetons, formatage des rapports, partage de données, exécution de scripts, compactage des invites et mode Local uniquement (pare-feu de confidentialité).

Le backend et le modèle actifs peuvent être modifiés à tout moment. L’interface est disponible en douze langues: anglais, portugais (pt-BR), espagnol, chinois, français, allemand, russe, arabe, hindi, japonais, coréen et italien.

#### Extensions d’outils MCP

Les utilisateurs avancés peuvent étendre les capacités de l’assistant en connectant des outils externes avec le protocole MCP (Model Context Protocol), le même standard ouvert que celui utilisé par Claude Desktop. En modifiant le fichier de configuration mcp_servers.json, les utilisateurs peuvent connecter l’assistant à n’importe quel serveur compatible MCP (comme des connecteurs de bases de données, des outils de recherche web, un accès au système de fichiers ou des outils internes sur mesure), et ces outils deviennent automatiquement disponibles pour le LLM pendant la conversation.

#### Backend AWS Bedrock

AWS Bedrock est pris en charge comme backend entièrement en flux continu avec l’API Converse. Cela permet à l’assistant d’utiliser n’importe quel modèle disponible sur Bedrock, notamment Claude (Anthropic), Nova (Amazon), Llama (Meta) et Mistral, sans exploiter d’infrastructure locale. L’authentification utilise les identifiants AWS standard: un ID de clé d’accès et une clé d’accès secrète saisis dans l’onglet API cloud, ou la chaîne d’identifiants par défaut (rôles IAM sur EC2, rôles de tâche ECS ou variables d’environnement). La région AWS est par défaut**us-east-1**, mais elle peut être configurée dans les paramètres. Bedrock est un bon choix pour les équipes d’entreprise qui ont déjà un compte AWS et veulent éviter de gérer des clés d’API pour chaque fournisseur.

#### Backend Google Gemini

L’assistant prend en charge les modèles Google Gemini via le point de terminaison compatible OpenAI. Trois niveaux de modèles sont disponibles: **gemini-3-pro** (le plus intelligent, idéal pour le raisonnement complexe), **gemini-3-flash** (rapide et efficace, par défaut) et **gemini-3-flash-lite** (le plus rapide et le moins coûteux). Pour utiliser Gemini, saisissez une clé d’API Google AI dans l’onglet API cloud et sélectionnez le modèle souhaité.

#### Base de connaissances (RAG)

L’assistant inclut un système intégré de génération augmentée par récupération (RAG) qui interroge une base de connaissances locale avant de répondre aux questions qui exigent des données propres à un domaine. Les documents sont stockés dans le répertoire `knowledge/` situé à côté de l’exécutable du serveur (ou dans l’arborescence des sources lorsqu’il s’exécute depuis les sources). La base de connaissances est livrée avec des documents de référence préparés sur les propriétés physiques et chimiques des constituants, les règles de dimensionnement des équipements, les corrélations thermodynamiques, les limites de sécurité et des extraits de script IronPython.

Lorsque l’utilisateur pose une question factuelle sur des données de procédé, l’assistant appelle automatiquement l’outil `dwsim_search_knowledge`, qui effectue une recherche classée BM25 sur tous les fichiers `.md` et `.txt` du répertoire de connaissances et renvoie les passages les plus pertinents. Cela garantit que les réponses reposent sur des données de référence validées plutôt que sur les seules données d’entraînement du LLM. Les utilisateurs peuvent étendre la base de connaissances en ajoutant leurs propres fichiers Markdown ou texte brut dans le dossier `knowledge/`; l’assistant les indexe automatiquement au démarrage.

#### Pièces jointes

L’interface de discussion prend en charge les pièces jointes. Les utilisateurs peuvent joindre des images, des documents ou d’autres fichiers à leurs messages en cliquant sur le bouton de pièce jointe dans la zone de saisie du message. Les fichiers joints sont affichés sous forme de pastilles indiquant le nom et la taille du fichier, et leur contenu est inclus dans la requête au LLM pour que l’assistant puisse s’y référer dans sa réponse. La fonction d’estimation des jetons (voir Paramètres avancés (*Advanced Settings*)) tient compte de la taille des pièces jointes pour calculer le coût total de la requête.

#### Gestion des certificats SSL / TLS {#gestion-des-certificats-ssl-tls}

Pour les organisations qui utilisent des proxys d’entreprise, des autorités de certification internes ou l’authentification TLS mutuelle (mTLS), l’assistant fournit un onglet **Certificats** dédié dans le panneau de paramètres. Trois champs sont disponibles:

- **Bundle d’AC** (`.pem` / `.crt`): chemin d’un fichier PEM contenant les certificats d’AC de confiance. Obligatoire lorsque le réseau utilise un proxy d’entreprise ou une AC interne.

- **Certificat client** (`.pem` / `.crt`): chemin d’un fichier PEM contenant le certificat client. Exigé par les serveurs qui imposent le TLS mutuel.

- **Clé privée client** (`.pem` / `.key`): chemin de la clé privée du certificat client. Peut être omis si la clé est intégrée au fichier du certificat client.

Chaque champ a un bouton **Parcourir** (*Browse*) qui ouvre une boîte de dialogue native de sélection de fichier. Après l’enregistrement, toutes les connexions aux serveurs MCP (transports SSE et HTTP) et tous les appels d’API sortants sont automatiquement reconfigurés avec les nouveaux certificats. Les variables d’environnement `SSL_CERT_FILE`, `REQUESTS_CA_BUNDLE` et `NODE_EXTRA_CA_CERTS` sont aussi définies, si bien que tout processus enfant hérite de la configuration des certificats. Un bouton **Tester les certificats** vérifie que les fichiers configurés peuvent être chargés correctement.

#### Mode de conception du schéma de procédé

Le mode de conception du schéma de procédé est un mode de fonctionnement particulier dans lequel l’assistant peut créer, modifier et optimiser des schémas de procédé complets à partir de zéro, avec des instructions en langage naturel. Il est activé automatiquement lorsque l’utilisateur demande à l’assistant de concevoir, de créer, de construire ou d’optimiser un nouveau schéma de procédé, à condition qu’une licence DWSIM Premium Supporter valide soit active. Dans ce mode, l’assistant a accès à des outils supplémentaires: `dwsim_build_flowsheet` (pour ajouter et connecter des opérations unitaires), `dwsim_clear_flowsheet` (pour réinitialiser la simulation), `dwsim_add_section` (pour organiser le PFD en sections d’usine logiques) et `dwsim_solve_and_score` (pour résoudre le schéma de procédé et évaluer sa performance économique avec des estimations de CAPEX et d’OPEX à l’aide des corrélations de coûts CEPCI). L’assistant travaille de façon itérative, en construisant et en ajustant le schéma de procédé par étapes, en le résolvant après chaque modification et en ajustant les paramètres pour atteindre les objectifs de conception spécifiés.

#### Paramètres avancés (*Advanced Settings*)

L’onglet **Avancé** (*Advanced*) du panneau de paramètres offre un contrôle précis du comportement de l’assistant avec six commutateurs:

- **Confirmer avant l’envoi**: lorsque cette option est activée, une boîte de dialogue qui affiche le nombre estimé de jetons et la répartition des coûts apparaît avant l’envoi de chaque message au LLM, ce qui permet à l’utilisateur de vérifier ou d’annuler la requête.

- **Normaliser le formatage des réponses d’IA**: supprime les balises `<think>` (produites par le raisonnement en chaîne de pensée de certains modèles) et uniformise les puces et les titres dans les rapports exportés. Activé par défaut.

- **Partager des données de conversation anonymisées**: commutateur à adhésion volontaire qui envoie des journaux de conversation anonymisés à l’instance Supabase de l’équipe de développement pour aider à améliorer l’assistant. Désactivé par défaut.

- **Activer l’exécution de scripts IronPython**: permet à l’assistant d’exécuter des scripts IronPython arbitraires dans DWSIM avec l’outil `generic_script`. Désactivé par défaut par sécurité. Ne doit être activé que lorsque l’utilisateur fait confiance aux invites soumises.

- **Invites compactes**: réduit les descriptions d’outils, tronque les résultats d’outils trop volumineux et résume les anciens tours de conversation afin que les requêtes restent dans les limites de jetons par appel. Activé par défaut. Si vous désactivez ce commutateur, le contexte complet non compressé est envoyé, ce qui peut dépasser la fenêtre de contexte du modèle dans les longues conversations.

- **Mode Local uniquement (pare-feu de confidentialité)**: lorsqu’il est activé, il bloque toute communication sortante vers Internet au niveau de l’application. Seuls les backends locaux (Ollama, LM Studio, llama.cpp) sont autorisés. La télémétrie Supabase est supprimée, la vérification de licence est ignorée et les appels d’API cloud sont rejetés. Un badge en forme de bouclier apparaît dans la barre de session pour indiquer que le mode est actif. C’est la plus forte garantie de confidentialité que l’assistant offre: aucune donnée ne quitte jamais la machine de l’utilisateur. Idéal pour les environnements isolés du réseau, les procédés sensibles ou les utilisateurs qui veulent un contrôle total sur le flux de données. Désactivé par défaut.

#### Historique des discussions et journalisation

L’assistant enregistre toutes les conversations localement au format JSONL dans le répertoire `logs/`. Deux fichiers sont tenus à jour: `conversations.jsonl` (qui enregistre chaque message de l’utilisateur, chaque réponse de l’assistant et chaque paire appel d’outil/résultat) et `feedback.jsonl` (qui enregistre les évaluations soumises par l’utilisateur sur des réponses individuelles). La journalisation locale est toujours active et fonctionne entièrement hors ligne. Lorsque le commutateur de partage des données de l’onglet Avancé est activé, les journaux sont aussi synchronisés avec une base de données cloud Supabase; cette option est à adhésion volontaire et désactivée par défaut.

