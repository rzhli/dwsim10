# Alat CAD dari Skrip

Kelas `CadExport` dari assembly `DWSIM.Extensions.SolidCraft` menjalankan ekspor yang sama dari skrip, tanpa dialog. Kelas ini memakai opsi dari pengaturan, yang dibaca dan ditulis oleh properti `Options`-nya, dan menemukan SolidCraft dan CADCraft seperti yang dilakukan dialog; folder atau file yang dikecualikan adalah yang akan dipakai menu. Dari Manajer Skrip (*Script Manager*), dengan flowsheet tersedia sebagai `Flowsheet`:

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

Dari Python dengan Automation API (pythonnet), berikan flowsheet `Inner` milik FluentAPI. Metodenya:

|  |  |
|:---|:---|
| **Metode** | **Fungsi** |
| **`ExportPlantModel(flowsheet, folder)`** | Membangun model 3D pabrik. |
| **`UpdatePlantModel(flowsheet, folder)`** | Mengirim data operasi ke model 3D. |
| **`ReadMovesFromPlantModel(flowsheet, folder)`** | Membawa posisi item yang dipindahkan di SolidCraft ke dalam simulasi. |
| **`ExportPFD`, `ExportPID`, `ExportPlotPlan` (flowsheet, dxf)** | Gambar satu lembar. |
| **`ExportEquipmentDrawings`, `ExportPipingIsometrics`, `ExportDataSheets` (flowsheet, folder, tags)** | Gambar satu lembar per item, jalur, atau loop; semuanya jika tidak ada tag yang diberikan. |
| **`ExportAllDrawings(flowsheet, folder)`** | Semuanya, dan mengembalikan file set gambar. |

Alat DEXPI dibuat skripnya dengan cara yang sama: `CadExport.ExportDexpi` dan `CadExport.ExportDexpiPid` menulis model proses dan model P&ID, `ImportFromDrawing` menerima file DEXPI, dan `UpdateFromDrawing` memperbarui flowsheet dari revisi baru gambar atau modelnya. Bagian Model DEXPI mencantumkannya.

