# Ferramentas de CAD a partir de scripts

A classe `CadExport` do assembly `DWSIM.Extensions.SolidCraft` executa as mesmas exportações a partir de um script, sem os diálogos. Ela usa as opções das configurações, que a sua propriedade `Options` lê e grava, e encontra o SolidCraft e o CADCraft da mesma forma que os diálogos; se uma pasta ou um arquivo for omitido, ela usa aquele que o menu usaria. No Gerenciador de Scripts (*Script Manager*), com o fluxograma disponível como `Flowsheet`:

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

A partir do Python com a Automation API (pythonnet), passe o fluxograma `Inner` da FluentAPI. Os métodos:

|  |  |
|:---|:---|
| **Método** | **O que faz** |
| **`ExportPlantModel(flowsheet, folder)`** | Constrói o modelo 3D da planta. |
| **`UpdatePlantModel(flowsheet, folder)`** | Envia os dados de operação para o modelo 3D. |
| **`ReadMovesFromPlantModel(flowsheet, folder)`** | Traz para a simulação as posições dos itens movidos no SolidCraft. |
| **`ExportPFD`, `ExportPID`, `ExportPlotPlan` (flowsheet, dxf)** | Os desenhos de uma folha. |
| **`ExportEquipmentDrawings`, `ExportPipingIsometrics`, `ExportDataSheets` (flowsheet, folder, tags)** | Os desenhos de uma folha por item, linha ou malha; todos eles quando nenhuma tag é informada. |
| **`ExportAllDrawings(flowsheet, folder)`** | Tudo, e retorna o arquivo do conjunto de desenhos. |

As ferramentas DEXPI são usadas em scripts da mesma forma: `CadExport.ExportDexpi` e `CadExport.ExportDexpiPid` gravam o modelo de processo e o modelo P&ID, `ImportFromDrawing` aceita arquivos DEXPI, e `UpdateFromDrawing` atualiza um fluxograma a partir de uma nova revisão do seu desenho ou modelo. A seção Modelos DEXPI lista esses métodos.

