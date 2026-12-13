# Automação

A automação permite que programas externos controlem o DWSIM programaticamente—criando fluxogramas, definindo condições de operação, executando o solver e extraindo resultados sem interação manual. Por meio da interface de automação do DWSIM, você pode:

- Criar aplicações e ferramentas de programação que expõem objetos.

- Criar e manipular objetos expostos por uma aplicação a partir de outra aplicação.

- Criar ferramentas que acessam e manipulam objetos.

No Windows, a camada de automação do DWSIM é exposta por meio de interfaces COM (Component Object Model). Qualquer cliente compatível com COM—como Excel VBA, C#, VB.NET, Python (via win32com ou pythonnet) ou MATLAB—pode instanciar objetos do DWSIM, chamar os seus métodos e ler as suas propriedades. Em ambientes .NET, as DLLs podem ser referenciadas diretamente, sem registro COM.

#### Suporte à automação no DWSIM

Desde a versão 4.2, o DWSIM expõe as suas principais classes e interfaces para automação via COM e .NET. Isso permite que os usuários construam, modifiquem e resolvam fluxogramas programaticamente—por exemplo, conduzindo varreduras paramétricas ou estudos de otimização a partir do Microsoft Excel sem abrir a interface gráfica do DWSIM. O acoplamento do DWSIM com o Excel por meio de macros VBA oferece um fluxo de trabalho poderoso para projeto de processos, otimização e avaliação técnico-econômica.

Os resultados da simulação podem ser exportados para planilhas do Excel para montar tabelas de balanço de massa e energia (H&MB), o que facilita o pós-processamento e a elaboração de relatórios com os fluxos de trabalho usuais de engenharia.

#### Registro das DLLs para automação COM

Você pode registrar as DLLs do DWSIM para automação durante o processo de instalação. Também pode executar o arquivo em lote **automation_reg.bat** (localizado no diretório de instalação atual do DWSIM) com privilégios de administrador para fazer o registro. Para cancelar o registro, execute **automation_unreg.bat**, também como administrador. Quando você desinstala o DWSIM, o registro das DLLs é cancelado automaticamente.

Se o seu projeto de automação for baseado em uma linguagem .NET, não é preciso registrar as DLLs. Basta adicionar uma referência a elas.

A automação do DWSIM por COM é limitada ao Windows, embora o .NET seja recomendado como o mecanismo padrão. No Linux e no macOS, são usados os mesmos assemblies .NET, executados no runtime .NET multiplataforma.

Introdução às interfaces Antes de prosseguir, leia este texto para se familiarizar com as interfaces e a sua implementação em classes reais: [Interfaces in Object-Oriented Programming](http://www.cs.utah.edu/~germain/PPS/Topics/interfaces.html)

#### Documentação de referência da API

Classe de automação: <https://dwsim.org/help/api/>

Definições de interfaces: <https://dwsim.org/help/api/>

Operações unitárias: <https://dwsim.org/help/api/>

Termodinâmica: <https://dwsim.org/help/api/>

Biblioteca compartilhada de classes base: <https://dwsim.org/help/api/>

Interface gráfica do fluxograma e executável principal do DWSIM: <https://dwsim.org/help/api/>

Referência CAPE-OPEN: <http://www.colan.org/specifications/>

#### Estrutura da classe Flowsheet do DWSIM




![](images/screens64/Flowsheet_class_structure.png)



A classe Flowsheet do DWSIM dá acesso a todos os objetos da simulação:

- **Subsistema de termodinâmica:** inclui as coleções de componentes, pacotes de propriedades e reações/conjuntos de reações.

- **Subsistema de objetos da simulação:** inclui as correntes de matéria & energia e os blocos de operações unitárias.

- **Interface gráfica do usuário:** dá acesso aos objetos mostrados no fluxograma e às conexões entre eles.

- **Acessórios:** inclui os utilitários adicionados, os estudos de sensibilidade & otimização, as definições de sistemas de unidades e outras definições da simulação.

O objeto Flowsheet do DWSIM implementa várias interfaces, incluindo **IFlowsheet** e **IFlowsheetOptions**.

- **IFlowsheet:** esta é a principal interface implementada pela classe Flowsheet. Ela dá acesso direto aos vários componentes do fluxograma e a funções auxiliares para manipular objetos. <https://dwsim.org/help/api/>

- **IFlowsheetOptions:** esta interface define as configurações do fluxograma e outras propriedades. <https://dwsim.org/help/api/>

Quando você usa a classe Automation para carregar uma simulação, é retornado um objeto IFlowsheet, que na verdade é uma instância da classe Flowsheet. Você pode converter (cast) o objeto retornado para qualquer uma das interfaces implementadas pela classe Flowsheet para acessar todas as funções, propriedades e procedimentos disponíveis.

#### Exemplo de automação

Este código de exemplo de automação executa o Problema de Cavett (arquivo de simulação localizado na pasta de exemplos) com quatro valores diferentes de vazão mássica de alimentação, verifica as vazões mássicas de saída e calcula o balanço de massa do fluxograma, mostrando os resultados ao usuário.

##### Sobre o Problema de Cavett

Um problema de simulação proposto por Cavett (1963) tem sido usado para testar vários programas de simulação de engenharia química. Ele fornece uma referência útil para comparar diferentes localizações de correntes de corte e algoritmos de convergência. O processo equivale a uma destilação de quatro estágios teóricos feita em tanques de flash quase isotérmicos.




![](images/screens64/Cavett.jpg)



- Corrente de alimentação: 2

- Corrente de saída de vapor: 8

- Corrente de saída de líquido: 18

##### Excel VBA

Para executar este exemplo, crie um novo projeto Excel VBA e adicione uma referência a **CAPE-OPEN 1.1 Type Library** (<http://www.colan.org/software-tools/cape-open-type-libraries-and-primary-interop-assemblies/>), **DWSIM Simulator Automation Interface** e **DWSIM Simulator Interface Definitions Library**.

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

Para executar este exemplo, crie um novo projeto VB.NET do tipo Console Application e adicione uma referência a DWSIM.Automation.dll, DWSIM.Interfaces.dll e CapeOpen.dll.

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

Para executar este exemplo, crie um novo projeto C# do tipo Console Application e adicione uma referência a **DWSIM.Automation.dll**, **DWSIM.Interfaces.dll** e **CapeOpen.dll**.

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

