# Scripts Python

Le sous-système de scripts de DWSIM permet à l’utilisateur d’automatiser des tâches, d’étendre la logique de calcul et d’interagir par programmation avec la simulation au moyen de scripts Python. Les scripts ont un accès complet à tous les objets du schéma de procédé, au solveur et à l’environnement de simulation.

Les usages typiques comprennent la manipulation des objets du schéma de procédé, la réalisation de calculs de paquets de propriétés en dehors de la séquence normale du solveur, la lecture de données depuis des sources externes, l’exécution d’études paramétriques en faisant varier des propriétés entre les appels au solveur, et le post-traitement des résultats.

Les blocs de script peuvent être associés à des événements du schéma de procédé, c’est-à-dire qu’ils peuvent s’exécuter lorsqu’un objet précis est calculé ou lorsqu’une erreur survient dans le calcul. Un script peut aussi s’exécuter lorsque la simulation est ouverte, fermée et enregistrée.




![Gestionnaire de scripts Python (interface classique) (<em>Python Script Manager (Classic UI)</em>)](images/screens67/pythonscripting.png)

*Gestionnaire de scripts Python (interface classique) (<em>Python Script Manager (Classic UI)</em>)*



#### Interpréteurs Python

DWSIM utilise deux interpréteurs Python : **IronPython** et **Python.NET**.

IronPython est une implémentation .NET du langage Python intégrée directement dans DWSIM. Il est livré avec une bibliothèque standard correspondant à Python 2.7, mais les scripts peuvent aussi accéder directement à toute la bibliothèque de classes du .NET Framework (par exemple System.IO pour les opérations sur les fichiers), ce qui est souvent préférable.

Python.NET relie DWSIM à une installation de Python sur votre machine. Il exécute vos scripts avec cet environnement Python externe.

Sauf si un paquet Python externe précis (par exemple NumPy, SciPy, TensorFlow, Matplotlib) est nécessaire—ce qui est la principale raison d’être de l’interpréteur Python.NET—IronPython est le choix recommandé, parce qu’il offre une exécution nettement plus rapide et une intégration plus étroite avec le modèle d’objets interne de DWSIM.

#### Console interactive IronPython (interface classique) (*IronPython Interactive Console (Classic UI)*)

La console interactive IronPython fournit une boucle REPL (Read-Eval-Print Loop) pour interagir en temps réel avec le schéma de procédé. Les utilisateurs peuvent modifier les paramètres des courants ou des opérations unitaires, déclencher les calculs du solveur et inspecter les résultats de façon interactive. Cette console est particulièrement utile pendant les simulations dynamiques, car elle permet de modifier des variables pendant que l’intégrateur s’exécute et d’observer immédiatement l’effet sur les autres variables du schéma de procédé.

**[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)** est disponible dans la console interactive IronPython.




![Console interactive IronPython (interface classique) (<em>IronPython Interactive Console (Classic UI)</em>)](images/screens67/interactiveconsole.png)

*Console interactive IronPython (interface classique) (<em>IronPython Interactive Console (Classic UI)</em>)*



##### Fonctions disponibles







solve()



Demande un calcul du schéma de procédé.







save()



Enregistre le schéma de procédé actuel dans le fichier qui lui est actuellement associé.







apihelp()



Ouvre la page Aide de l’API (*API Help*) dans une nouvelle fenêtre du navigateur.

##### Modification des propriétés d’un objet

Lorsque vous accédez aux objets du schéma de procédé depuis la console, supprimez les espaces et les tirets bas du nom de l’objet. Par exemple, pour modifier la valeur de la température d’un courant de matière nommé *’MSTR-01*’, procédez ainsi :

    MSTR01.SetTemperature(400)

Ce qui précède règle la température de MSTR-01 sur 400 K.

Vous pouvez aussi définir une variable d’un courant avec des unités précises, par exemple :

    MSTR01.SetPressure('10 bar')

Ce qui précède règle la pression de MSTR-01 sur 10 bar ou 1000000 Pa.

