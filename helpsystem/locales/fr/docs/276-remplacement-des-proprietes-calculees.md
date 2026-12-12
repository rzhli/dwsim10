# Remplacement des propriétés calculées

Introduction Depuis la version 5.1 de DWSIM, vous pouvez remplacer les propriétés de phase calculées au moyen de scripts Python. Cela peut être utile si la propriété calculée est très éloignée de la valeur attendue, ou si vous devez inclure des règles de mélange avancées pour calculer les propriétés d’une phase mélangée.

#### Accès à la fonctionnalité

###### Interface classique (*Classic UI*)

Cliquez sur le menu « Édition » \> « Paramètres de la simulation » (*Simulation Settings*) \> « Base » et, dans la section Paquets de propriétés ajoutés (*Added Property Packages*), sélectionnez un paquet de propriétés ajouté, cliquez sur « Paramètres » et allez dans « Remplacements de propriétés » (*Property Overrides*).

###### Interface multiplateforme (*Cross-Platform UI*)

Cliquez sur le menu « Édition » \> « Paramètres de la simulation » (*Simulation Settings*), allez dans l’onglet « Thermodynamique », cliquez sur « Configurer » pour un paquet de propriétés ajouté et allez dans « Paramètres avancés » (*Advanced Settings*) \> « Remplacer les propriétés de phase » (*Override Phase Properties*).




![](images/screens64/Propovrr.jpg)



#### Exemples de scripts de remplacement

##### Masse volumique du solide (*Solid Density*)

Si votre simulation comporte une phase solide, essayez ce qui suit :




![](images/screens64/Propovrr2.jpg)



Cliquez sur « Enregistrer » pour stocker le script de remplacement dans le paquet de propriétés. Résolvez la simulation et vérifiez la valeur calculée. Ce remplacement fonctionnera sur tous les courants de matière associés au paquet de propriétés modifié.




![](images/screens64/Propovrr3.jpg)



#### Viscosité d’une émulsion eau/hydrocarbure

Dans cet exemple, nous utiliserons un script pour mettre à jour la méthode de calcul de la viscosité de la phase liquide globale lorsque le mélange comporte deux phases liquides, afin de tenir compte des effets d’émulsion dans une simulation d’écoulement en conduite.

Nous remplacerons la méthode actuelle de viscosité du mélange liquide (une simple moyenne pondérée par la fraction massique) par cette équation d’émulsion :

$μ=(μ_{w}/δ_{w})[1+1.5μ_{h}δ_{h}(μ_{w}+μ_{h})]$

où $μ$ est la viscosité et $δ$ est la fraction volumique. Les indices $w$ et $h$ désignent respectivement la phase aqueuse et la phase hydrocarbure.

Ouvrez l’éditeur Property Override et saisissez le script suivant pour la propriété « OverallLiquid/viscosity » :

    # properties are nullable values, so we need to check if they have a value first.
     
    viscobj = matstr.GetPhase('OverallLiquid').Properties.viscosity
     
    if (viscobj <> None):
     
        currval = viscobj
         
        # write current value to the flowsheet (Pa.s)
        flowsheet.WriteMessage('current liquid mixture viscosity value (Pa.s): ' + str(currval))
         
        # get viscosity of the liquid hydrocarbon phase
        mu_h = matstr.GetPhase('Liquid1').Properties.viscosity
         
        # get viscosity of the liquid water phase
        mu_w = matstr.GetPhase('Liquid2').Properties.viscosity
     
        # get volumetric flow of the liquid hydrocarbon phase
        vflow_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow
     
        # get volumetric flow of the liquid water phase
        vflow_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow
     
        # calculate volumetric fraction of the liquid hydrocarbon phase
        vf_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # calculate volumetric fraction of the liquid water phase
        vf_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # update liquid mixture viscosity with the result from emulsion equation (Pa.s)
        propval = (mu_w/vf_w)*(1.0+1.5*mu_h*vf_h/(mu_w+mu_h))
     
        flowsheet.WriteMessage('updated liquid mixture (emulsion) viscosity value (Pa.s): ' + str(propval))
     
    else:
     
        propval = 0.0




![](images/screens64/Propovrr4.jpg)



Exécutez de nouveau la simulation et enregistrez les résultats. Vous pouvez voir l’effet de la viscosité mise à jour sur le profil de pression de la conduite :




![](images/screens64/Propovrr5.jpg)



