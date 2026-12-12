# CAD-Werkzeuge aus Skripten

Die Klasse `CadExport` der Assembly `DWSIM.Extensions.SolidCraft` führt dieselben Exporte aus einem Skript aus, ohne die Dialoge. Sie verwendet die Optionen der Einstellungen, die ihre Eigenschaft `Options` liest und schreibt, und findet SolidCraft und CADCraft so, wie es die Dialoge tun. Ein Ordner oder eine Datei, die weggelassen wird, ist der oder die, den oder die das Menü verwenden würde. Aus der Skript-Verwaltung (*Script Manager*), mit dem Fließbild als `Flowsheet` zur Hand:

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

Übergeben Sie aus Python mit der Automation-API (pythonnet) das Fließbild `Inner` der FluentAPI. Die Methoden:

|  |  |
|:---|:---|
| **Methode** | **Aufgabe** |
| **`ExportPlantModel(flowsheet, folder)`** | Erstellt das 3D-Anlagenmodell. |
| **`UpdatePlantModel(flowsheet, folder)`** | Sendet die Betriebsdaten an das 3D-Modell. |
| **`ReadMovesFromPlantModel(flowsheet, folder)`** | Übernimmt die Orte der in SolidCraft verschobenen Apparate in die Simulation. |
| **`ExportPFD`, `ExportPID`, `ExportPlotPlan` (flowsheet, dxf)** | Die Zeichnungen eines Blatts. |
| **`ExportEquipmentDrawings`, `ExportPipingIsometrics`, `ExportDataSheets` (flowsheet, folder, tags)** | Die Zeichnungen mit einem Blatt pro Apparat, Leitung oder Kreis. Alle, wenn kein Kennzeichen angegeben ist. |
| **`ExportAllDrawings(flowsheet, folder)`** | Alles, und liefert die Datei des Zeichnungssatzes zurück. |

Die DEXPI-Werkzeuge werden auf dieselbe Weise per Skript gesteuert: `CadExport.ExportDexpi` und `CadExport.ExportDexpiPid` schreiben das Prozessmodell und das P&ID-Modell, `ImportFromDrawing` nimmt DEXPI-Dateien, und `UpdateFromDrawing` bringt ein Fließbild mit einer neuen Revision seiner Zeichnung oder seines Modells auf den neuesten Stand. Der Abschnitt „DEXPI-Modelle“ listet sie auf.

