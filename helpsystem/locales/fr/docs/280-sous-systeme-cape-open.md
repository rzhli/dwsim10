# Sous-système CAPE-OPEN

#### Introduction

CAPE-OPEN (Computer-Aided Process Engineering – Open) est un ensemble international de normes d’interface pour l’interopérabilité entre les composants logiciels de modélisation de procédés. Fondé sur l’intergiciel COM (et historiquement CORBA), CAPE-OPEN permet de combiner dans une même simulation des paquets de propriétés thermodynamiques, des modèles d’opérations unitaires et des objets de surveillance de schéma de procédé provenant de fournisseurs différents. Les normes sont ouvertes, indépendantes de la plateforme et disponibles gratuitement.

DWSIM prend en charge plusieurs fonctionnalités CAPE-OPEN, notamment :

###### Paquets de propriétés (Thermo Specs 1.0 et 1.1) {#paquets-de-propriétés-thermo-specs-1.0-et-1.1}

Vous pouvez utiliser des calculateurs externes CAPE-OPEN d’équilibre thermodynamique et de propriétés comme paquets de propriétés dans DWSIM. L’intégration est transparente. Vous devrez seulement faire correspondre les constituants et les phases du paquet de propriétés externe à ceux des bases de données internes de DWSIM.




![](images/screens64/Snap0038.png)



###### Opérations unitaires (*Unit Operations*)

Des opérations unitaires CAPE-OPEN peuvent être ajoutées aux schémas de procédé de DWSIM et connectées aux courants d’énergie et de matière, ou depuis ceux-ci, comme les opérations unitaires normales de DWSIM. DWSIM implémente aussi les interfaces de réaction CAPE-OPEN, de sorte que vous pouvez utiliser votre modèle de réacteur CAPE-OPEN avec DWSIM et gérer vos réactions avec le Gestionnaire de réactions (*Reactions Manager*) comme d’habitude.




![](images/screens64/Snap0042.png)



###### Objets de surveillance de schéma de procédé

DWSIM prend en charge les objets de surveillance de schéma de procédé (FMO) CAPE-OPEN, comme le complément WAR créé par William Barrett, USEPA :




![](images/screens64/Snap0043.png)



Les paquets de propriétés CAPE-OPEN, les opérations unitaires CAPE-OPEN, les paquets de propriétés DWSIM et les opérations unitaires DWSIM peuvent fonctionner ensemble dans toutes les combinaisons possibles. Par exemple, vous pouvez utiliser un paquet de propriétés DWSIM comme fournisseur de thermodynamique d’une opération unitaire CAPE-OPEN, de la même façon que vous pouvez utiliser un paquet de propriétés CAPE-OPEN comme fournisseur de thermodynamique d’une opération unitaire DWSIM.

#### Utilisation de composants externes

##### Paquets de propriétés

Pour utiliser des paquets de propriétés CAPE-OPEN externes dans DWSIM, ajoutez au schéma de procédé un paquet de propriétés de type « CAPE-OPEN » :




![](images/screens64/Snap0051.png)



Ensuite, cliquez sur « Configurer » (*Configure*) pour paramétrer votre paquet de propriétés. Dans la fenêtre qui apparaît, sélectionnez un Thermo Server ou un Property Package Manager, selon la version de CAPE que vous avez choisie. Après avoir sélectionné le serveur, une liste des paquets de propriétés disponibles pour ce serveur ou fournisseur devrait être disponible dans la liste déroulante PP :




![](images/screens64/Snap0052.png)



Après avoir sélectionné votre paquet de propriétés, vous pouvez le modifier en cliquant sur le bouton « Modifier » (*Edit*). Si le paquet vient d’être sélectionné ou si vous avez modifié ses composés ou ses phases, vous DEVEZ faire correspondre les composés et les phases à leurs équivalents DWSIM dans les onglets « Correspondance des composés/constituants » (*Compound/Component Mapping*) et « Correspondance des phases » (*Phase Mapping*) :




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**Attention :** Si votre PP liste « Overall » ou « Mixture » comme phase, vous ne devez pas l’associer à une phase de DWSIM. Si une phase de DWSIM n’existe pas dans le PP, sélectionnez « Disable » comme étiquette : NE la laissez PAS vide ! DWSIM et le PP CAPE-OPEN doivent avoir exactement le même nombre de composés, même si certains d’entre eux ne sont pas utilisés par DWSIM ou par le paquet de propriétés. Après les étapes de correspondance des composés et des phases, cliquez sur « OK » et vous êtes prêt.

##### Opérations unitaires

Pour ajouter des opérations unitaires CAPE-OPEN aux schémas de procédé de DWSIM, faites glisser l’icône « CAPEOPEN Unit Operation » vers le schéma de procédé. Une fenêtre de sélection apparaîtra, dans laquelle vous devez choisir l’opération à ajouter :




![](images/screens64/Snap0048.png)



Une fois l’unité ajoutée, elle fonctionne de la même façon qu’une opération unitaire de DWSIM. Vous pouvez modifier ses connexions aux courants de matière et d’énergie, ses paramètres, et accéder à sa fenêtre « Modifier » par l’éditeur de propriétés.

**Attention :** Le paramètre « Paquet de propriétés » de l’opération unitaire CAPE-OPEN n’a aucun effet. Elle accède aux paquets de propriétés liés aux courants de matière pour effectuer les calculs. Il est recommandé que tous les courants connectés à une OU CAPE-OPEN aient le même paquet de propriétés associé, afin de garantir la cohérence des résultats obtenus après le calcul du schéma de procédé.

##### Objets de surveillance de schéma de procédé

Les compléments CAPE-OPEN sont accessibles par l’élément de menu « Plugins » :




![](images/screens64/Snap0050.png)



#### Autres fonctionnalités

##### Utilisation de DWSIM comme gestionnaire de paquets de propriétés CAPE-OPEN (Thermo 1.1) {#utilisation-de-dwsim-comme-gestionnaire-de-paquets-de-propriétés-cape-open-thermo-1.1}

Si vous avez enregistré les types DWSIM pendant l’installation, DWSIM exposera ses paquets de propriétés aux simulateurs compatibles CAPE-OPEN par les interfaces Thermo 1.1 (si votre simulateur n’est compatible qu’avec Thermo 1.0, le serveur Thermo DWSIM ne pourra pas être sélectionné). La fenêtre de configuration permet d’ajouter ou de retirer des composés, de configurer les paramètres de flash, de définir la langue de l’interface graphique et de modifier les paramètres des modèles et les paramètres d’interaction binaire (BIP). Vous pouvez télécharger sur SourceForge un exemple de paquets de propriétés DWSIM utilisés comme calculateurs de propriétés et d’équilibres dans COCO/COFE.




![](images/screens64/Snap0045.png)



##### Utilisation de l’opération unitaire Script dans les simulateurs compatibles CAPE-OPEN

Si vous avez enregistré les types DWSIM pendant l’installation, l’opération unitaire personnalisée sera exposée aux simulateurs compatibles CAPE-OPEN sous le nom « IronPython Script Unit Operation ». Vous pouvez télécharger sur SourceForge un exemple de l’OU Script utilisée pour modéliser un procédé simple de séparation membranaire dans COCO/COFE.




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



