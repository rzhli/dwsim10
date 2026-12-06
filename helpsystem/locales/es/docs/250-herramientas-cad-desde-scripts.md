# Herramientas CAD desde scripts

La clase `CadExport` del ensamblado `DWSIM.Extensions.SolidCraft` ejecuta las mismas exportaciones desde un script, sin los diálogos. Usa las opciones de la configuración, que su propiedad `Options` lee y escribe, y encuentra SolidCraft y CADCraft como lo hacen los diálogos; si se omite una carpeta o un archivo, se usa el que usaría el menú. Desde el Administrador de scripts (*Script Manager*), con el diagrama de flujo disponible como `Flowsheet`:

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

Desde Python con la Automation API (pythonnet), pase el diagrama de flujo `Inner` de la FluentAPI. Los métodos:

|  |  |
|:---|:---|
| **Método** | **Qué hace** |
| **`ExportPlantModel(flowsheet, folder)`** | Construye el modelo 3D de la planta. |
| **`UpdatePlantModel(flowsheet, folder)`** | Envía los datos de operación al modelo 3D. |
| **`ReadMovesFromPlantModel(flowsheet, folder)`** | Lleva a la simulación las posiciones de los elementos movidos en SolidCraft. |
| **`ExportPFD`, `ExportPID`, `ExportPlotPlan` (flowsheet, dxf)** | Los planos de una sola hoja. |
| **`ExportEquipmentDrawings`, `ExportPipingIsometrics`, `ExportDataSheets` (flowsheet, folder, tags)** | Los planos de una hoja por elemento, línea o lazo; todos ellos cuando no se da ningún tag. |
| **`ExportAllDrawings(flowsheet, folder)`** | Todo, y devuelve el archivo del conjunto de planos. |

Las herramientas DEXPI se usan en scripts de la misma manera: `CadExport.ExportDexpi` y `CadExport.ExportDexpiPid` escriben el modelo de proceso y el modelo de P&ID, `ImportFromDrawing` acepta archivos DEXPI, y `UpdateFromDrawing` actualiza un diagrama de flujo a partir de una nueva revisión de su plano o de su modelo. La sección Modelos DEXPI los lista.

