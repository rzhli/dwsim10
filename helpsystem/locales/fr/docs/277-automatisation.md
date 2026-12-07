# Automatisation

L’automatisation permet à des programmes externes de piloter DWSIM par programmation—création de schémas de procédé, définition des conditions opératoires, exécution du solveur et extraction des résultats sans interaction manuelle. Grâce à l’interface d’automatisation de DWSIM, vous pouvez :

- Créer des applications et des outils de programmation qui exposent des objets.

- Créer et manipuler dans une application des objets exposés par une autre application.

- Créer des outils qui accèdent à des objets et les manipulent.

Sous Windows, la couche d’automatisation de DWSIM est exposée par des interfaces COM (Component Object Model). Tout client compatible COM—comme Excel VBA, C#, VB.NET, Python (via win32com ou pythonnet) ou MATLAB—peut instancier des objets DWSIM, appeler leurs méthodes et lire leurs propriétés. Dans les environnements .NET, les DLL peuvent être référencées directement, sans enregistrement COM.

#### Prise en charge de l’automatisation dans DWSIM

Depuis la version 4.2, DWSIM expose ses principales classes et interfaces pour l’automatisation via COM et .NET. Cela permet aux utilisateurs de construire, de modifier et de résoudre des schémas de procédé par programmation—par exemple pour piloter des balayages paramétriques ou des études d’optimisation depuis Microsoft Excel sans ouvrir l’interface graphique de DWSIM. Le couplage de DWSIM avec Excel au moyen de macros VBA offre un flux de travail puissant pour la conception de procédés, l’optimisation et l’évaluation technico-économique.

Les résultats de simulation peuvent être exportés vers des feuilles de calcul Excel pour élaborer des tableaux de bilans thermiques et matières (H&MB), ce qui permet un post-traitement et un rapport simples avec les flux de travail d’ingénierie habituels.

#### Enregistrement des DLL pour l’automatisation COM

Vous pouvez enregistrer les DLL de DWSIM pour l’automatisation pendant l’installation. Vous pouvez aussi exécuter le fichier de commandes **automation_reg.bat** (situé dans le répertoire d’installation actuel de DWSIM) avec des privilèges d’administrateur pour effectuer l’enregistrement. Pour annuler l’enregistrement, exécutez **automation_unreg.bat**, également en tant qu’administrateur. Lorsque vous désinstallez DWSIM, l’enregistrement des DLL est annulé automatiquement.

Si votre projet d’automatisation est basé sur un langage .NET, il n’est pas nécessaire d’enregistrer les DLL. Vous n’aurez qu’à y ajouter une référence.

L’automatisation de DWSIM via COM est limitée à Windows, bien que .NET soit recommandé comme mécanisme par défaut. Sous Linux et macOS, les mêmes assemblages .NET sont utilisés et s’exécutent sur le runtime .NET multiplateforme.

Introduction aux interfaces Avant de continuer, lisez ce texte pour vous familiariser avec les interfaces et leur implémentation dans des classes concrètes : [Interfaces in Object-Oriented Programming](http://www.cs.utah.edu/~germain/PPS/Topics/interfaces.html)

#### Documentation de référence de l’API

Classe d’automatisation : <https://dwsim.org/help/api/>

Définitions des interfaces : <https://dwsim.org/help/api/>

Opérations unitaires : <https://dwsim.org/help/api/>

Thermodynamique : <https://dwsim.org/help/api/>

Bibliothèque partagée des classes de base : <https://dwsim.org/help/api/>

Interface graphique du schéma de procédé et exécutable principal de DWSIM : <https://dwsim.org/help/api/>

Référence CAPE-OPEN : <http://www.colan.org/specifications/>

#### Structure de la classe Flowsheet de DWSIM




![](images/screens64/Flowsheet_class_structure.png)



La classe Flowsheet de DWSIM donne accès à tous les objets de la simulation :

- **Sous-système de thermodynamique :** il comprend les collections de composés, de paquets de propriétés et de réactions/ensembles de réactions.

- **Sous-système des objets de simulation :** il comprend les courants de matière et d’énergie et les blocs d’opérations unitaires.

- **Interface utilisateur graphique :** elle donne accès aux objets affichés dans le schéma de procédé et aux connexions entre eux.

- **Accessoires :** ils comprennent les utilitaires ajoutés, les études de sensibilité et d’optimisation, les définitions de systèmes d’unités et d’autres définitions de la simulation.

L’objet Flowsheet de DWSIM implémente plusieurs interfaces, dont **IFlowsheet** et **IFlowsheetOptions**.

- **IFlowsheet :** c’est l’interface principale implémentée par la classe Flowsheet. Elle donne un accès direct aux différents composants du schéma de procédé et fournit des fonctions auxiliaires pour manipuler les objets. <https://dwsim.org/help/api/>

- **IFlowsheetOptions :** cette interface définit les paramètres du schéma de procédé et d’autres propriétés. <https://dwsim.org/help/api/>

Lorsque vous utilisez la classe Automation pour charger une simulation, un objet IFlowsheet est renvoyé, qui est en réalité une instance de la classe Flowsheet. Vous pouvez convertir l’objet renvoyé vers n’importe quelle interface implémentée par la classe Flowsheet pour accéder à toutes les fonctions, propriétés et procédures disponibles.

#### Exemple d’automatisation

Ce code d’automatisation d’exemple exécutera le problème de Cavett (fichier de simulation situé dans le dossier des exemples) avec quatre valeurs différentes de débit massique d’alimentation, vérifiera les débits massiques de sortie et calculera le bilan matière du schéma de procédé, puis affichera les résultats à l’utilisateur.

##### À propos du problème de Cavett

Un problème de simulation proposé par Cavett (1963) a été utilisé pour tester divers programmes de simulation de génie chimique. Il offre une référence utile pour comparer différents emplacements des courants de coupure et différents algorithmes de convergence. Le procédé équivaut à quatre ballons de flash de distillation quasi isothermes à un étage théorique chacun.




![](images/screens64/Cavett.jpg)



- Courant d’alimentation : 2

- Courant de sortie vapeur : 8

- Courant de sortie liquide : 18

##### Excel VBA

Pour exécuter cet exemple, créez un nouveau projet Excel VBA et ajoutez une référence à **CAPE-OPEN 1.1 Type Library** (<http://www.colan.org/software-tools/cape-open-type-libraries-and-primary-interop-assemblies/>), **DWSIM Simulator Automation Interface** et **DWSIM Simulator Interface Definitions Library**.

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

Pour exécuter cet exemple, créez un nouveau projet d’application console VB.NET et ajoutez une référence à DWSIM.Automation.dll, DWSIM.Interfaces.dll et CapeOpen.dll.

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

Pour exécuter cet exemple, créez un nouveau projet d’application console C# et ajoutez une référence à **DWSIM.Automation.dll**, **DWSIM.Interfaces.dll** et **CapeOpen.dll**.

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

