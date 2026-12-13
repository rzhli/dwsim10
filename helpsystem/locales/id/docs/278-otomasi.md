# Otomasi

Otomasi memungkinkan program eksternal mengendalikan DWSIM secara terprogram—membuat diagram alir, mengatur kondisi operasi, menjalankan solver, dan mengambil hasil tanpa interaksi manual. Melalui antarmuka otomasi DWSIM, Anda dapat:

- Membuat aplikasi dan alat pemrograman yang mengekspos objek.

- Membuat dan memanipulasi objek yang diekspos di satu aplikasi dari aplikasi lain.

- Membuat alat yang mengakses dan memanipulasi objek.

Di Windows, lapisan otomasi DWSIM diekspos melalui antarmuka COM (Component Object Model). Setiap klien yang kompatibel dengan COM—seperti Excel VBA, C#, VB.NET, Python (melalui win32com atau pythonnet), atau MATLAB—dapat membuat instans objek DWSIM, memanggil metodenya, dan membaca propertinya. Pada lingkungan .NET, DLL dapat direferensikan secara langsung tanpa registrasi COM.

#### Dukungan otomasi di DWSIM

Sejak versi 4.2, DWSIM mengekspos kelas dan antarmuka utamanya untuk otomasi melalui COM dan .NET. Hal ini memungkinkan pengguna membangun, memodifikasi, dan menyelesaikan diagram alir secara terprogram—misalnya, menjalankan sapuan parametrik atau studi optimasi dari Microsoft Excel tanpa membuka GUI DWSIM. Menghubungkan DWSIM dengan Excel melalui makro VBA menyediakan alur kerja yang andal untuk perancangan proses, optimasi, dan evaluasi tekno-ekonomi.

Hasil simulasi dapat diekspor ke lembar kerja Excel untuk menyusun tabel Neraca Panas dan Material (H&MB), sehingga pengolahan lanjutan dan pelaporan dapat dilakukan dengan mudah menggunakan alur kerja rekayasa standar.

#### Meregistrasi DLL untuk Otomasi COM

Anda dapat meregistrasi DLL DWSIM untuk otomasi selama proses instalasi. Anda juga dapat menjalankan berkas batch **automation_reg.bat** (yang terletak di direktori instalasi DWSIM saat ini) dengan hak admin untuk meregistrasi. Untuk membatalkan registrasi, jalankan **automation_unreg.bat** juga sebagai admin. Ketika Anda menghapus instalasi DWSIM, registrasi DLL dibatalkan secara otomatis.

Jika proyek otomasi Anda berbasis bahasa .NET, Anda tidak perlu meregistrasi DLL. Anda hanya perlu menambahkan referensi ke DLL tersebut.

Mengotomasi DWSIM melalui COM hanya dapat dilakukan di Windows, meskipun .NET direkomendasikan sebagai mekanisme bawaan. Di Linux dan macOS, assembly .NET yang sama digunakan dan dijalankan pada runtime .NET lintas platform.

Pengantar Antarmuka Sebelum melanjutkan, bacalah teks ini agar terbiasa dengan Antarmuka dan implementasinya dalam Kelas yang sebenarnya: [Interfaces in Object-Oriented Programming](http://www.cs.utah.edu/~germain/PPS/Topics/interfaces.html)

#### Dokumentasi Referensi API

Kelas Automation: <https://dwsim.org/help/api/>

Definisi Antarmuka: <https://dwsim.org/help/api/>

Operasi Unit (*Unit Operations*): <https://dwsim.org/help/api/>

Termodinamika: <https://dwsim.org/help/api/>

Pustaka Bersama Kelas Dasar: <https://dwsim.org/help/api/>

GUI Diagram Alir dan berkas eksekusi utama DWSIM: <https://dwsim.org/help/api/>

Referensi CAPE-OPEN: <http://www.colan.org/specifications/>

#### Struktur Kelas Flowsheet DWSIM




![](images/screens64/Flowsheet_class_structure.png)



Kelas Flowsheet di DWSIM menyediakan akses ke semua objek dalam simulasi:

- **Subsistem Termodinamika:** mencakup koleksi Senyawa, Paket Properti dan Reaksi/Set Reaksi.

- **Subsistem Objek Simulasi:** mencakup Aliran Material & Energi serta blok Operasi Unit.

- **Antarmuka Pengguna Grafis:** menyediakan akses ke objek yang ditampilkan pada diagram alir dan koneksi di antaranya.

- **Aksesori:** mencakup utilitas yang ditambahkan, studi sensitivitas & optimasi, definisi sistem satuan, dan definisi simulasi lainnya.

Objek Flowsheet di DWSIM mengimplementasikan berbagai antarmuka, termasuk **IFlowsheet** dan **IFlowsheetOptions**.

- **IFlowsheet:** ini adalah antarmuka utama yang diimplementasikan oleh kelas Flowsheet. Antarmuka ini menyediakan akses langsung ke berbagai komponen diagram alir dan fungsi bantu untuk memanipulasi objek. <https://dwsim.org/help/api/>

- **IFlowsheetOptions:** antarmuka ini mendefinisikan pengaturan diagram alir dan properti lainnya. <https://dwsim.org/help/api/>

Ketika Anda menggunakan kelas Automation untuk memuat simulasi, sebuah objek IFlowsheet dikembalikan, yang sebenarnya adalah instans dari kelas Flowsheet. Anda dapat melakukan cast pada objek yang dikembalikan ke antarmuka mana pun yang diimplementasikan oleh kelas Flowsheet untuk mengakses semua fungsi, properti, dan prosedur yang tersedia.

#### Contoh Otomasi

Kode otomasi contoh ini akan menjalankan Soal Cavett (berkas simulasi terdapat di folder samples) dengan empat nilai laju alir massa umpan yang berbeda, memeriksa laju alir massa keluaran, menghitung neraca massa diagram alir, dan menampilkan hasilnya kepada pengguna.

##### Tentang Soal Cavett

Soal simulasi yang diusulkan oleh Cavett (1963) telah digunakan untuk menguji berbagai program simulasi teknik kimia. Soal ini menyediakan tolok ukur yang berguna untuk membandingkan berbagai lokasi aliran robek (*tear stream*) dan algoritma konvergensi. Prosesnya setara dengan empat tahap teoretis berupa tangki flash distilasi yang hampir isotermal.




![](images/screens64/Cavett.jpg)



- Aliran Umpan (*Feed Stream*): 2

- Aliran Uap Keluar: 8

- Aliran Cairan Keluar: 18

##### Excel VBA

Untuk menjalankan contoh ini, buat proyek Excel VBA baru dan tambahkan referensi ke **CAPE-OPEN 1.1 Type Library** (<http://www.colan.org/software-tools/cape-open-type-libraries-and-primary-interop-assemblies/>), **DWSIM Simulator Automation Interface** dan **DWSIM Simulator Interface Definitions Library**.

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

Untuk menjalankan contoh ini, buat proyek VB.NET Console Application baru dan tambahkan referensi ke DWSIM.Automation.dll, DWSIM.Interfaces.dll dan CapeOpen.dll.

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

Untuk menjalankan contoh ini, buat proyek C# Console Application baru dan tambahkan referensi ke **DWSIM.Automation.dll**, **DWSIM.Interfaces.dll** dan **CapeOpen.dll**.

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

