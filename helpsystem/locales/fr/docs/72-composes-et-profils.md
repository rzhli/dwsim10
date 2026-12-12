# Composés et profils

Un composé trouve son profil dans la base de données par son numéro CAS ou par son nom. Chaque composé de la simulation a besoin d’un profil. Lorsqu’un composé n’en a pas, le calcul s’arrête avec un message qui nomme le composé ; retirez-le de la simulation ou utilisez un autre paquet de propriétés.

Un composé peut aussi porter son propre profil, qui a priorité sur la base de données. Un profil est construit à partir d’un fichier de sortie GAMESS produit comme le LVPP produit les siens (les instructions se trouvent dans le dépôt de la base de données) et enregistré dans le composé au moyen d’un script :

    DWSIM.Extensions.PropertyPackages.CosmoSac.SigmaProfileDatabase
        .ImportGamessOutput(compound, path)

