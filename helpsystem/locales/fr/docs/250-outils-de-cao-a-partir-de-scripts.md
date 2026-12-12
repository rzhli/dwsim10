# Outils de CAO à partir de scripts

La classe `CadExport` de l’assembly `DWSIM.Extensions.SolidCraft` exécute les mêmes exports à partir d’un script, sans les boîtes de dialogue. Elle utilise les options des paramètres, que sa propriété `Options` lit et écrit, et trouve SolidCraft et CADCraft comme le font les boîtes de dialogue ; un dossier ou un fichier omis est celui que le menu utiliserait. À partir du Gestionnaire de scripts (*Script Manager*), avec le schéma de procédé disponible sous le nom `Flowsheet` :

    import clr
    clr.AddReference("DWSIM.Extensions.SolidCraft")
    from DWSIM.Extensions.SolidCraft import CadExport

    o = CadExport.Options
    o.DrawingStandard = "ASME"
    o.SavePng = False
    o.ProjectNumber = "P-1234"
    CadExport.Options = o

    # two equipment drawings, then everything with the drawing set
    CadExport.ExportEquipmentDrawings(Flowsheet, r"C:\Projects\Plant\drawings", "V-101", "P-101")
    print(CadExport.ExportAllDrawings(Flowsheet, r"C:\Projects\Plant\drawings"))

À partir de Python avec l’API d’automatisation (pythonnet), passez le schéma de procédé `Inner` de la FluentAPI. Les méthodes :

|  |  |
|:---|:---|
| **Méthode** | **Fonction** |
| **`ExportPlantModel(flowsheet, folder)`** | Construit le modèle 3D de l’installation. |
| **`UpdatePlantModel(flowsheet, folder)`** | Envoie les données de fonctionnement au modèle 3D. |
| **`ReadMovesFromPlantModel(flowsheet, folder)`** | Reprend dans la simulation les positions des éléments déplacés dans SolidCraft. |
| **`ExportPFD`, `ExportPID`, `ExportPlotPlan` (flowsheet, dxf)** | Les plans d’une seule feuille. |
| **`ExportEquipmentDrawings`, `ExportPipingIsometrics`, `ExportDataSheets` (flowsheet, folder, tags)** | Les plans à raison d’une feuille par élément, ligne ou boucle ; tous lorsqu’aucun repère n’est donné. |
| **`ExportAllDrawings(flowsheet, folder)`** | Tout, et renvoie le fichier du jeu de plans. |

Les outils DEXPI se pilotent de la même façon : `CadExport.ExportDexpi` et `CadExport.ExportDexpiPid` écrivent le modèle de procédé et le modèle P&ID, `ImportFromDrawing` accepte des fichiers DEXPI, et `UpdateFromDrawing` met à jour un schéma de procédé à partir d’une nouvelle révision de son plan ou de son modèle. La section Modèles DEXPI les liste.

