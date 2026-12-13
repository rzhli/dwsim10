# Automatización

La automatización permite que programas externos controlen DWSIM mediante programación—creando diagramas de flujo, estableciendo condiciones de operación, ejecutando el solver y extrayendo resultados sin interacción manual. Mediante la interfaz de automatización de DWSIM, usted puede:

- Crear aplicaciones y herramientas de programación que expongan objetos.

- Crear y manipular, desde una aplicación, objetos expuestos en otra aplicación.

- Crear herramientas que accedan a objetos y los manipulen.

En Windows, la capa de automatización de DWSIM se expone mediante interfaces COM (Component Object Model). Cualquier cliente compatible con COM—como Excel VBA, C#, VB.NET, Python (mediante win32com o pythonnet) o MATLAB—puede crear instancias de objetos de DWSIM, llamar a sus métodos y leer sus propiedades. En entornos .NET, las DLL se pueden referenciar directamente sin registro COM.

#### Soporte de automatización en DWSIM

Desde la versión 4.2, DWSIM expone sus clases e interfaces principales para automatización mediante COM y .NET. Esto permite a los usuarios construir, modificar y resolver diagramas de flujo mediante programación—por ejemplo, ejecutar barridos paramétricos o estudios de optimización desde Microsoft Excel sin abrir la interfaz gráfica de DWSIM. Acoplar DWSIM con Excel mediante macros VBA ofrece un flujo de trabajo potente para el diseño de procesos, la optimización y la evaluación tecnoeconómica.

Los resultados de la simulación se pueden exportar a hojas de cálculo de Excel para elaborar tablas de balance de materia y energía (H&MB), lo que facilita el posprocesamiento y la elaboración de informes con los flujos de trabajo habituales de ingeniería.

#### Registro de las DLL para automatización COM

Puede registrar las DLL de DWSIM para automatización durante el proceso de instalación. También puede ejecutar el archivo por lotes **automation_reg.bat** (ubicado en el directorio de instalación actual de DWSIM) con privilegios de administrador para registrarlas. Para anular el registro, ejecute **automation_unreg.bat**, también como administrador. Cuando desinstala DWSIM, el registro de las DLL se anula automáticamente.

Si su proyecto de automatización se basa en un lenguaje .NET, no es necesario registrar las DLL. Solo tendrá que agregar una referencia a ellas.

La automatización de DWSIM mediante COM está limitada a Windows, aunque se recomienda .NET como mecanismo predeterminado. En Linux y macOS se usan los mismos ensamblados .NET, que se ejecutan en el runtime multiplataforma de .NET.

Introducción a las interfaces Antes de continuar, lea este texto para familiarizarse con las interfaces y su implementación en clases reales: [Interfaces in Object-Oriented Programming](http://www.cs.utah.edu/~germain/PPS/Topics/interfaces.html)

#### Documentación de referencia de la API

Clase de automatización: <https://dwsim.org/help/api/>

Definiciones de interfaces: <https://dwsim.org/help/api/>

Operaciones unitarias: <https://dwsim.org/help/api/>

Termodinámica: <https://dwsim.org/help/api/>

Biblioteca compartida de clases base: <https://dwsim.org/help/api/>

Interfaz gráfica del diagrama de flujo y ejecutable principal de DWSIM: <https://dwsim.org/help/api/>

Referencia de CAPE-OPEN: <http://www.colan.org/specifications/>

#### Estructura de la clase Flowsheet de DWSIM




![](images/screens64/Flowsheet_class_structure.png)



La clase Flowsheet de DWSIM proporciona acceso a todos los objetos de la simulación:

- **Subsistema termodinámico:** incluye las colecciones de compuestos, paquetes de propiedades y reacciones/conjuntos de reacciones.

- **Subsistema de objetos de simulación:** incluye las corrientes de materia y de energía y los bloques de operaciones unitarias.

- **Interfaz gráfica de usuario:** proporciona acceso a los objetos mostrados en el diagrama de flujo y a las conexiones entre ellos.

- **Accesorios:** incluye las utilidades agregadas, los estudios de sensibilidad y de optimización, las definiciones de sistemas de unidades y otras definiciones de la simulación.

El objeto Flowsheet de DWSIM implementa varias interfaces, entre ellas **IFlowsheet** e **IFlowsheetOptions**.

- **IFlowsheet:** esta es la interfaz principal implementada por la clase Flowsheet. Proporciona acceso directo a los diversos componentes del diagrama de flujo y funciones auxiliares para manipular objetos. <https://dwsim.org/help/api/>

- **IFlowsheetOptions:** esta interfaz define la configuración del diagrama de flujo y otras propiedades. <https://dwsim.org/help/api/>

Cuando usa la clase Automation para cargar una simulación, se devuelve un objeto IFlowsheet, que en realidad es una instancia de la clase Flowsheet. Puede convertir el objeto devuelto a cualquiera de las interfaces implementadas por la clase Flowsheet para acceder a todas las funciones, propiedades y procedimientos disponibles.

#### Ejemplo de automatización

Este código de automatización de ejemplo ejecuta el problema de Cavett (archivo de simulación ubicado en la carpeta de ejemplos) con cuatro valores diferentes del flujo másico de alimentación, verifica los flujos másicos de salida y calcula el balance de materia del diagrama de flujo, y luego muestra los resultados al usuario.

##### Acerca del problema de Cavett

Un problema de simulación propuesto por Cavett (1963) se ha usado para probar diversos programas de simulación de ingeniería química. Ofrece una referencia útil para comparar y contrastar diversas ubicaciones de corrientes de corte y algoritmos de convergencia. El proceso equivale a tanques flash de destilación casi isotérmicos con cuatro etapas teóricas.




![](images/screens64/Cavett.jpg)



- Corriente de alimentación: 2

- Corriente de salida de vapor: 8

- Corriente de salida de líquido: 18

##### Excel VBA

Para ejecutar este ejemplo, cree un nuevo proyecto de Excel VBA y agregue una referencia a **CAPE-OPEN 1.1 Type Library** (<http://www.colan.org/software-tools/cape-open-type-libraries-and-primary-interop-assemblies/>), **DWSIM Simulator Automation Interface** y **DWSIM Simulator Interface Definitions Library**.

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

Para ejecutar este ejemplo, cree un nuevo proyecto de aplicación de consola de VB.NET y agregue una referencia a DWSIM.Automation.dll, DWSIM.Interfaces.dll y CapeOpen.dll.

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

Para ejecutar este ejemplo, cree un nuevo proyecto de aplicación de consola de C# y agregue una referencia a **DWSIM.Automation.dll**, **DWSIM.Interfaces.dll** y **CapeOpen.dll**.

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

