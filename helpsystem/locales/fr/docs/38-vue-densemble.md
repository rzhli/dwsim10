# Vue d’ensemble

L’importateur de simulations lit un cas réalisé dans un autre simulateur de procédés et construit le même schéma de procédé dans DWSIM: les constituants, le paquet de propriétés, les courants avec leurs conditions, les opérations unitaires avec leurs spécifications et les connexions entre elles. Il résout ensuite le schéma de procédé et, quand le fichier source contient des résultats, compare les deux solutions courant par courant.

L’importateur fait partie de la Patreon Edition et est ouvert à tous les niveaux d’adhésion. Il s’agit de l’élément **Importer des fichiers d’autres simulateurs de procédés** du menu **Fichier**, dans les interfaces classique et multiplateforme. Dans l’interface multiplateforme, le menu appartient à la fenêtre de simulation, de sorte que l’élément apparaît dès qu’un schéma de procédé est ouvert.

L’importateur lit les fichiers eux-mêmes. Il a été conçu sans l’interface de programmation (API) d’aucun des autres programmes, et il n’a besoin d’aucun d’eux installé sur l’ordinateur. Les noms des simulateurs sont des marques déposées de leurs propriétaires.

#### Fichiers pouvant être importés







| **Simulateur** | **Fichier** | **Comment l’obtenir** |
|:---|:---|:---|
| Aspen Plus | `.bkp` | Dans Aspen Plus, enregistrez le cas comme fichier de sauvegarde. Le format de document (`.apw`) est binaire et doit d’abord être exporté comme sauvegarde. |
| Aspen HYSYS | `.xml` | Dans HYSYS, enregistrez le cas au format XML. Le format de cas (`.hsc`) est binaire et doit d’abord être enregistré au format XML. |
| AVEVA Process Simulation | `.simx` | Le fichier de simulation tel quel. |
| CHEMCAD | `.cc7`, `.xlsx` | Le fichier de simulation de CHEMCAD 7 tel quel. Pour CHEMCAD 8 et NXT, dont le fichier de simulation (`.ccsim`) ne peut pas être lu, envoyez le rapport de la simulation vers Excel avec la topologie, la thermodynamique, les récapitulatifs des équipements et les compositions des courants, puis importez le classeur. |
| COCO (COFE) | `.fsd` | Le document du schéma de procédé tel quel. |
| PRO/II | `.prz`, `.inp` | L’archive du cas, qui contient son fichier de mots-clés, ou le fichier de mots-clés exporté depuis PRO/II. |



L’importateur reconnaît le format d’après le contenu du fichier, de sorte qu’un fichier renommé est quand même reconnu. Si un fichier appartient à un programme connu mais ne peut pas être lu tel quel, la première page de l’assistant indique comment l’exporter.

#### Ce que donne une conversion

Un cas converti est une simulation DWSIM ordinaire, enregistrée dans un fichier `.dwxmz`. Le fichier source n’est pas modifié. Chaque décision de la conversion est affichée avant que quoi que ce soit soit construit, avec l’un des quatre états suivants:

Converti:  
l’unité a un équivalent direct dans DWSIM et reprend telle quelle la spécification de la source.

Approximatif:  
l’unité a été convertie avec une différence que les remarques expliquent, par exemple une équation d’état modifiée remplacée par l’équation standard, ou une spécification tirée des courants résolus de la source.

Suggéré:  
le choix vient de l’Assistant IA et doit être revu.

Non converti:  
DWSIM n’a pas d’équivalent pour l’unité, ou sa spécification n’a pas pu être traduite. Un substitut prend sa place.

Une unité laissée sous forme de substitut n’est pas calculée. Les courants qui en sortent conservent les valeurs que le fichier source leur attribue, de sorte que le reste du schéma de procédé peut quand même être construit et résolu.

