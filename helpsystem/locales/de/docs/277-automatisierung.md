# Automatisierung

Die Automatisierung ermöglicht es externen Programmen, DWSIM programmgesteuert zu bedienen. Sie können Fließbilder erstellen, Betriebsbedingungen setzen, den Löser ausführen und Ergebnisse auslesen, ohne manuell einzugreifen. Über die Automatisierungsschnittstelle von DWSIM können Sie:

- Anwendungen und Programmierwerkzeuge erstellen, die Objekte bereitstellen.

- Objekte, die in einer Anwendung bereitgestellt werden, aus einer anderen Anwendung heraus erstellen und bearbeiten.

- Werkzeuge erstellen, die auf Objekte zugreifen und sie bearbeiten.

Unter Windows wird die Automatisierungsschicht von DWSIM über COM-Schnittstellen (Component Object Model) bereitgestellt. Jeder COM-fähige Client, zum Beispiel Excel VBA, C#, VB.NET, Python (über win32com oder pythonnet) oder MATLAB, kann DWSIM-Objekte instanziieren, deren Methoden aufrufen und deren Eigenschaften lesen. In .NET-Umgebungen können die DLLs ohne COM-Registrierung direkt referenziert werden.

#### Unterstützung der Automatisierung in DWSIM

Seit Version 4.2 stellt DWSIM seine wichtigsten Klassen und Schnittstellen für die Automatisierung über COM und .NET bereit. Damit können Benutzer Fließbilder programmgesteuert aufbauen, ändern und lösen, zum Beispiel um parametrische Studien oder Optimierungen aus Microsoft Excel heraus zu steuern, ohne die grafische Oberfläche von DWSIM zu öffnen. Die Kopplung von DWSIM mit Excel über VBA-Makros bietet einen leistungsfähigen Arbeitsablauf für die Prozessauslegung, die Optimierung und die techno-ökonomische Bewertung.

Simulationsergebnisse können in Excel-Tabellenblätter exportiert werden, um Wärme- und Stoffbilanztabellen (H&MB) zu erstellen. So lassen sich die Ergebnisse mit gängigen Arbeitsabläufen der Verfahrenstechnik einfach nachbearbeiten und in Berichten darstellen.

#### Registrieren von DLLs für die COM-Automatisierung

Sie können die DLLs von DWSIM während der Installation für die Automatisierung registrieren. Sie können auch die Batchdatei **automation_reg.bat** (im aktuellen Installationsverzeichnis von DWSIM) mit Administratorrechten ausführen, um sie zu registrieren. Um die Registrierung aufzuheben, führen Sie **automation_unreg.bat** ebenfalls als Administrator aus. Wenn Sie DWSIM deinstallieren, wird die Registrierung der DLLs automatisch aufgehoben.

Wenn Ihr Automatisierungsprojekt auf einer .NET-Sprache basiert, müssen Sie die DLLs nicht registrieren. Sie müssen nur eine Referenz auf sie hinzufügen.

Die Automatisierung von DWSIM über COM ist auf Windows beschränkt, auch wenn .NET als Standardmechanismus empfohlen wird. Unter Linux und macOS werden dieselben .NET-Assemblies verwendet, die auf der plattformübergreifenden .NET-Laufzeitumgebung laufen.

Einführung in Schnittstellen: Lesen Sie diesen Text, bevor Sie fortfahren, um sich mit Schnittstellen und deren Implementierung in tatsächlichen Klassen vertraut zu machen: [Interfaces in Object-Oriented Programming](http://www.cs.utah.edu/~germain/PPS/Topics/interfaces.html)

#### Dokumentation der API-Referenz

Klasse Automation: <https://dwsim.org/help/api/>

Schnittstellendefinitionen: <https://dwsim.org/help/api/>

Grundoperationen: <https://dwsim.org/help/api/>

Thermodynamik: <https://dwsim.org/help/api/>

Gemeinsame Bibliothek der Basisklassen: <https://dwsim.org/help/api/>

Grafische Oberfläche des Fließbilds und Hauptprogramm von DWSIM: <https://dwsim.org/help/api/>

CAPE-OPEN-Referenz: <http://www.colan.org/specifications/>

#### Klassenstruktur des Fließbilds in DWSIM




![](images/screens64/Flowsheet_class_structure.png)



Die Klasse Flowsheet in DWSIM bietet Zugriff auf alle Objekte der Simulation:

- **Thermodynamik-Subsystem:** enthält die Sammlungen der Komponenten, der Stoffdatenpakete und der Reaktionen bzw. Reaktionssätze.

- **Subsystem der Simulationsobjekte:** enthält Stoff- und Energieströme sowie die Blöcke der Grundoperationen.

- **Grafische Benutzeroberfläche:** bietet Zugriff auf die im Fließbild angezeigten Objekte und auf die Verbindungen zwischen ihnen.

- **Zubehör:** enthält hinzugefügte Hilfsprogramme, Sensitivitäts- und Optimierungsstudien, Definitionen von Einheitensystemen und weitere Simulationsdefinitionen.

Das Objekt Flowsheet in DWSIM implementiert verschiedene Schnittstellen, darunter **IFlowsheet** und **IFlowsheetOptions**.

- **IFlowsheet:** Dies ist die wichtigste Schnittstelle, die von der Klasse Flowsheet implementiert wird. Sie bietet direkten Zugriff auf die verschiedenen Komponenten des Fließbilds und Hilfsfunktionen zum Bearbeiten von Objekten. <https://dwsim.org/help/api/>

- **IFlowsheetOptions:** Diese Schnittstelle definiert die Einstellungen des Fließbilds und weitere Eigenschaften. <https://dwsim.org/help/api/>

Wenn Sie die Klasse Automation verwenden, um eine Simulation zu laden, wird ein Objekt IFlowsheet zurückgegeben, das tatsächlich eine Instanz der Klasse Flowsheet ist. Sie können das zurückgegebene Objekt in jede der Schnittstellen umwandeln, die von der Klasse Flowsheet implementiert werden, um auf alle verfügbaren Funktionen, Eigenschaften und Prozeduren zuzugreifen.

#### Beispiel für eine Automatisierung

Dieser Beispielcode zur Automatisierung führt das Cavett-Problem (Simulationsdatei im Ordner der Beispiele) mit vier verschiedenen Massenströmen des Zulaufs aus, prüft die Massenströme der Austritte, berechnet die Massenbilanz des Fließbilds und zeigt dem Benutzer die Ergebnisse an.

##### Zum Cavett-Problem

Ein von Cavett (1963) vorgeschlagenes Simulationsproblem wurde verwendet, um verschiedene Simulationsprogramme der Verfahrenstechnik zu testen. Es bietet einen nützlichen Vergleichsmaßstab, um verschiedene Positionen von Trennstellen der Rückführungsströme und verschiedene Konvergenzalgorithmen zu vergleichen und gegenüberzustellen. Der Prozess entspricht vier theoretischen Stufen aus nahezu isothermen Flash-Behältern einer Destillation.




![](images/screens64/Cavett.jpg)



- Zulaufstrom: 2

- Dampfaustrittsstrom: 8

- Flüssigkeitsaustrittsstrom: 18

##### Excel VBA

Um dieses Beispiel auszuführen, erstellen Sie ein neues Excel-VBA-Projekt und fügen Sie Referenzen auf die **CAPE-OPEN 1.1 Type Library** (<http://www.colan.org/software-tools/cape-open-type-libraries-and-primary-interop-assemblies/>), das **DWSIM Simulator Automation Interface** und die **DWSIM Simulator Interface Definitions Library** hinzu.

    Public Sub Sub1()
          
        'create automation manager
        Dim interf As DWSIM_Automation.Automation
        Set interf = New DWSIM_Automation.Automation
                 
        'declare the flowsheet variable
        Dim sim As DWSIM_Interfaces.IFlowsheet
      
        'load Cavett's Problem simulation file
        Set sim = interf.LoadFlowsheet(Application.ActiveWorkbook.Path & "\Cavett's Problem.dwxml")
                         
        'use CAPE-OPEN interfaces to manipulate objects
        Dim feed As CAPEOPEN110.ICapeThermoMaterialObject
        Dim vap_out As CAPEOPEN110.ICapeThermoMaterialObject
        Dim liq_out As CAPEOPEN110.ICapeThermoMaterialObject
          
        Set feed = sim.GetFlowsheetSimulationObject("2")
        Set vap_out = sim.GetFlowsheetSimulationObject("8")
        Set liq_out = sim.GetFlowsheetSimulationObject("18")
          
        'mass flow rate values in kg/s
        Dim flows(4) As Variant
          
        flows(0) = 170#
        flows(1) = 180#
        flows(2) = 190#
        flows(3) = 200#
          
        'vapor and liquid flows
        Dim vflow, lflow As Double
          
        For i = 0 To 3
            'set feed mass flow
            Call feed.SetProp("totalflow", "overall", Nothing, "", "mass", Array(flows(i)))
            'calculate the flowsheet (run the simulation)
            MsgBox "Running simulation with F = " & flows(i) & " kg/s, please wait..."
            Call interf.CalculateFlowsheet(sim, Nothing)
            'check for errors during the last run
            If sim.Solved = False Then
                MsgBox "Error solving flowsheet: " & sim.ErrorMessage
            End If
            'get vapor outlet mass flow value
            vflow = vap_out.GetProp("totalflow", "overall", Nothing, "", "mass")(0)
            'get liquid outlet mass flow value
            lflow = liq_out.GetProp("totalflow", "overall", Nothing, "", "mass")(0)
            'display results
            MsgBox "Simulation run #" & (i + 1) & " results:" & vbCrLf & "Feed: " & flows(i) & ", Vapor: " & vflow & ", Liquid: " & lflow & " kg/s" & vbCrLf & "Mass balance error: " & (flows(i) - vflow - lflow) & " kg/s"
        Next
          
        MsgBox "Finished OK!"
                  
    End Sub

##### VB

Um dieses Beispiel auszuführen, erstellen Sie ein neues VB.NET-Konsolenanwendungsprojekt und fügen Sie Referenzen auf DWSIM.Automation.dll, DWSIM.Interfaces.dll und CapeOpen.dll hinzu.

    Module Module1
      
        Sub Main()
      
            System.IO.Directory.SetCurrentDirectory("C:/Program Files/DWSIM6") ' replace with DWSIM's installation directory on your computer
     
            'create automation manager
            Dim interf As New DWSIM.Automation.Automation
      
            Dim sim As Interfaces.IFlowsheet
      
            'load Cavett's Problem simulation file
            sim = interf.LoadFlowsheet("samples" & IO.Path.DirectorySeparatorChar & "Cavett's Problem.dwxml")
      
            '(optional) set a listener to catch solver messages
            sim.SetMessageListener(Sub(msg As String)
                                       Console.WriteLine(msg)
                                   End Sub)
      
            'use CAPE-OPEN interfaces to manipulate objects
            Dim feed, vap_out, liq_out As CapeOpen.ICapeThermoMaterialObject
      
            feed = sim.GetFlowsheetSimulationObject1("2")
            vap_out = sim.GetFlowsheetSimulationObject1("8")
            liq_out = sim.GetFlowsheetSimulationObject1("18")
      
            'mass flow rate values in kg/s
            Dim flows(3) As Double
      
            flows(0) = 170.0#
            flows(1) = 180.0#
            flows(2) = 190.0#
            flows(3) = 200.0#
      
            'vapor and liquid flows
            Dim vflow, lflow As Double
      
            For i = 0 To flows.Length - 1
                'set feed mass flow
                feed.SetProp("totalflow", "overall", Nothing, "", "mass", New Double() {flows(i)})
                'calculate the flowsheet (run the simulation)
                Console.WriteLine("Running simulation with F = " & flows(i) & " kg/s, please wait...")
                interf.CalculateFlowsheet(sim, Nothing)
                'check for errors during the last run
                If sim.Solved = False Then
                    Console.WriteLine("Error solving flowsheet: " & sim.ErrorMessage)
                End If
                'get vapor outlet mass flow value
                vflow = vap_out.GetProp("totalflow", "overall", Nothing, "", "mass")(0)
                'get liquid outlet mass flow value
                lflow = liq_out.GetProp("totalflow", "overall", Nothing, "", "mass")(0)
                'display results
                Console.WriteLine("Simulation run #" & (i + 1) & " results:" & vbCrLf & "Feed: " & flows(i) & ", Vapor: " & vflow & ", Liquid: " & lflow & " kg/s" & vbCrLf & "Mass balance error: " & (flows(i) - vflow - lflow) & " kg/s")
            Next
      
            Console.WriteLine("Finished OK! Press any key to close.")
            Console.ReadKey()
      
        End Sub
      
    End Module

##### C#

Um dieses Beispiel auszuführen, erstellen Sie ein neues C#-Konsolenanwendungsprojekt und fügen Sie Referenzen auf **DWSIM.Automation.dll**, **DWSIM.Interfaces.dll** und **CapeOpen.dll** hinzu.

    using System;
     
    static class Module1
    {
     
        public static void Main()
        {
     
            System.IO.Directory.SetCurrentDirectory("C:/Program Files/DWSIM6"); // replace with DWSIM's installation directory on your computer
     
            //create automation manager
            DWSIM.Automation.Automation interf = new DWSIM.Automation.Automation();
     
            DWSIM.Interfaces.IFlowsheet sim;
     
            //load Cavett's Problem simulation file
            sim = interf.LoadFlowsheet("samples" + System.IO.Path.DirectorySeparatorChar + "Cavett's Problem.dwxml");
     
            //use CAPE-OPEN interfaces to manipulate objects
            CapeOpen.ICapeThermoMaterialObject feed, vap_out, liq_out;
     
            feed = (CapeOpen.ICapeThermoMaterialObject)sim.GetFlowsheetSimulationObject("2");
            vap_out = (CapeOpen.ICapeThermoMaterialObject)sim.GetFlowsheetSimulationObject("8");
            liq_out = (CapeOpen.ICapeThermoMaterialObject)sim.GetFlowsheetSimulationObject("18");
     
            //mass flow rate values in kg/s
            double[] flows = new double[4];
     
            flows[0] = 170.0;
            flows[1] = 180.0;
            flows[2] = 190.0;
            flows[3] = 200.0;
     
            //vapor and liquid flows
            double vflow = 0;
            double lflow = 0;
     
            for (var i = 0; i <= flows.Length - 1; i++)
            {
                //set feed mass flow
                feed.SetProp("totalflow", "overall", null, "", "mass", new double[] { flows[i] });
                //calculate the flowsheet (run the simulation)
                Console.WriteLine("Running simulation with F = " + flows[i] + " kg/s, please wait...");
                interf.CalculateFlowsheet(sim, null);
                //check for errors during the last run
                if (sim.Solved == false)
                {
                    Console.WriteLine("Error solving flowsheet: " + sim.ErrorMessage);
                }
                //get vapor outlet mass flow value
                vflow = ((double[])vap_out.GetProp("totalflow", "overall", null, "", "mass"))[0];
                //get liquid outlet mass flow value
                lflow = ((double[])liq_out.GetProp("totalflow", "overall", null, "", "mass"))[0];
                //display results
                Console.WriteLine("Simulation run #" + (i + 1) + " results:\nFeed: " + flows[i] + ", Vapor: " + vflow + ", Liquid: " + lflow + " kg/s\nMass balance error: " + (flows[i] - vflow - lflow) + " kg/s");
            }
     
            Console.WriteLine("Finished OK! Press any key to close.");
            Console.ReadKey();
     
        }
     
    }

##### Python

    import pythoncom
    pythoncom.CoInitialize()

    import clr

    from System.IO import Directory, Path, File
    from System import String, Environment

    dwsimpath = "C:\\Program Files\\DWSIM6\\"

    clr.AddReference(dwsimpath + "CapeOpen.dll")
    clr.AddReference(dwsimpath + "DWSIM.Automation.dll")
    clr.AddReference(dwsimpath + "DWSIM.Interfaces.dll")
    clr.AddReference(dwsimpath + "DWSIM.GlobalSettings.dll")
    clr.AddReference(dwsimpath + "DWSIM.SharedClasses.dll")
    clr.AddReference(dwsimpath + "DWSIM.Thermodynamics.dll")
    clr.AddReference(dwsimpath + "DWSIM.UnitOperations.dll")

    clr.AddReference(dwsimpath + "DWSIM.Inspector.dll")
    clr.AddReference(dwsimpath + "DWSIM.MathOps.dll")
    clr.AddReference(dwsimpath + "TcpComm.dll")
    clr.AddReference(dwsimpath + "Microsoft.ServiceBus.dll")

    from DWSIM.Interfaces.Enums.GraphicObjects import ObjectType
    from DWSIM.Thermodynamics import Streams, PropertyPackages
    from DWSIM.UnitOperations import UnitOperations
    from DWSIM.Automation import Automation2
    from DWSIM.GlobalSettings import Settings

    Directory.SetCurrentDirectory(dwsimpath)

    # create automation manager

    interf = Automation2()

    sim = interf.CreateFlowsheet()

    # add water

    water = sim.AvailableCompounds["Water"]

    sim.SelectedCompounds.Add(water.Name, water)

    # create and connect objects

    m1 = sim.AddObject(ObjectType.MaterialStream, 50, 50, "inlet")
    m2 = sim.AddObject(ObjectType.MaterialStream, 150, 50, "outlet")
    e1 = sim.AddObject(ObjectType.EnergyStream, 100, 50, "power")
    h1 = sim.AddObject(ObjectType.Heater, 100, 50, "heater")

    sim.ConnectObjects(m1.GraphicObject, h1.GraphicObject, -1, -1)
    sim.ConnectObjects(h1.GraphicObject, m2.GraphicObject, -1, -1)
    sim.ConnectObjects(e1.GraphicObject, h1.GraphicObject, -1, -1)

    sim.AutoLayout()

    # steam tables property package

    stables = PropertyPackages.SteamTablesPropertyPackage()

    sim.AddPropertyPackage(stables)

    # set inlet stream temperature
    # default properties: T = 298.15 K, P = 101325 Pa, Mass Flow = 1 kg/s

    m1.SetTemperature(300) # K
    m1.SetMassFlow(100) # kg/s

    # set heater outlet temperature

    h1.CalcMode = UnitOperations.Heater.CalculationMode.OutletTemperature
    h1.OutletTemperature = 400 # K

    # request a calculation

    Settings.SolverMode = 0

    errors = interf.CalculateFlowsheet2(sim)

    print(String.Format("Heater Heat Load: {0} kW", h1.DeltaQ))

    # save file

    fileNameToSave = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "heatersample.dwxmz")

    interf.SaveFlowsheet(sim, fileNameToSave, True)

    # save the pfd to an image and display it

    clr.AddReference(dwsimpath + "SkiaSharp.dll")
    clr.AddReference("System.Drawing")

    from SkiaSharp import SKBitmap, SKImage, SKCanvas, SKEncodedImageFormat
    from System.IO import MemoryStream
    from System.Drawing import Image
    from System.Drawing.Imaging import ImageFormat

    PFDSurface = sim.GetSurface()

    bmp = SKBitmap(1024, 768)
    canvas = SKCanvas(bmp)
    canvas.Scale(1.0)
    PFDSurface.UpdateCanvas(canvas)
    d = SKImage.FromBitmap(bmp).Encode(SKEncodedImageFormat.Png, 100)
    str = MemoryStream()
    d.SaveTo(str)
    image = Image.FromStream(str)
    imgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "pfd.png")
    image.Save(imgPath, ImageFormat.Png)
    str.Dispose()
    canvas.Dispose()
    bmp.Dispose()

    from PIL import Image

    im = Image.open(imgPath)
    im.show()

