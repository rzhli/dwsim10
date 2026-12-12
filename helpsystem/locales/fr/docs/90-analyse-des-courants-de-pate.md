# Analyse des courants de pâte

**Utilitaires \> Analyse des courants de pâte** (*Utilities \> Pulp Stream Analysis*) liste les courants du schéma de procédé qui utilisent le paquet Kraft Liquors et affiche, pour chacun :

- l’**humidité**, la **consistance** (solides du bois et de la pâte) et les **solides de chaux** ;

- les **matières sèches** de la liqueur et sa masse volumique ;

- l’**alcali** en g/L exprimé en $\ce{Na2O}$ : TTA (NaOH + $\ce{Na2S}$ + $\ce{Na2CO3}$), AA (NaOH + $\ce{Na2S}$), EA (NaOH + $\ce{Na2S}$/2) et chaque sel ;

- la **sulfidité** sur AA et sur TTA, la **causticité** NaOH/(NaOH + $\ce{Na2CO3}$) et la **réduction** $\ce{Na2S}$/($\ce{Na2S}$ + $\ce{Na2SO4}$) ;

- les matières organiques et le **pouvoir calorifique supérieur** des matières sèches ;

- le point d’ébullition et l’élévation du point d’ébullition à la pression du courant ;

- la composition des solides du bois ou de la pâte et l’**indice kappa** à partir de leur lignine (0.15 % de lignine par unité kappa).

La même fenêtre écrit cinq types de courants à partir des grandeurs de l’usine : copeaux de bois, suspension de pâte, liqueur blanche, liqueur verte et liqueur noire. Les valeurs prédéfinies proviennent de données publiées (copeaux d’eucalyptus et de pin, pâte brune, liqueurs blanche et verte de Sanchez \[20\], liqueurs noires faible et forte de Persson et Energiforsk \[22\]), et la fenêtre demande à l’utilisateur de les remplacer par les données de l’usine. Le paquet écrit aussi ces grandeurs dans le courant sous forme de propriétés nommées *Pulp: ...*, que les ajustements, les spécifications et le tableur peuvent lire.

