# Pengendalian Diagram Alir dengan Skrip Python

#### Pendahuluan

Mari kita pelajari pengaruh tekanan terhadap profil temperatur Kolom Aseton yang dibuat pada tutorial sebelumnya. Kita akan menggunakan fitur **Skrip IronPython** (*IronPython Scripting*), **Lembar Kerja** (*Spreadsheet*) dan **Grafik** (*Charts*) yang tersedia di DWSIM untuk menghasilkan, mengatur, dan menganalisis hasilnya.

#### Model DWSIM (Antarmuka Klasik)

1.  Simpan simulasi sebelumnya dengan nama berkas yang berbeda, lalu hapus semua yang ada di diagram alir kecuali objek-objek yang ditampilkan pada gambar berikut:

    


![Diagram Alir Proses](images/screens58/tut3/tut3-3.png)

*Diagram Alir Proses*



2.  Buka **Manajer Skrip** (*Script Manager*), klik Baru pada bilah alatnya untuk membuat skrip (biarkan interpreternya tetap IronPython), lalu masukkan skrip berikut:

        # Get Acetone Column object reference from the Flowsheet
        column = Flowsheet.GetFlowsheetSimulationObject("Acetone Column")

        # define the list of column pressures in bar
        Plevels = [8, 9, 10, 11, 12]

        # setup spreadsheet table headers
        Spreadsheet.Worksheets[0].Cells["A1"].Data = "Stage"
        Spreadsheet.Worksheets[0].Cells["B1"].Data = "P = 8 bar"
        Spreadsheet.Worksheets[0].Cells["C1"].Data = "P = 9 bar"
        Spreadsheet.Worksheets[0].Cells["D1"].Data = "P = 10 bar"
        Spreadsheet.Worksheets[0].Cells["E1"].Data = "P = 11 bar"
        Spreadsheet.Worksheets[0].Cells["F1"].Data = "P = 12 bar"

        # add column of stage numbers
        j = 1
        for stage in column.Stages:
            Spreadsheet.Worksheets[0].Cells[j, 0].Data = j
            j += 1

        # loop through the pressure values, set them and run the simulation, collecting the results
        i = 1
        for Pnew in Plevels:
            for stage in column.Stages:
                stage.P = Pnew * 100000 # set new stage pressures in Pa
            Flowsheet.SolveFlowsheet2() # request a flowsheet calculation
            j = 1
            for t in column.Tf: # column.Tf is the vector of final stage temperatures in K
                Spreadsheet.Worksheets[0].Cells[j, i].Data = t # write the temperature values in the corresponding column
                j += 1
            i += 1

3.  Jalankan skrip secara asinkron dengan tombol Jalankan Skrip (Async) (*Run Script (Async)*), atau F5 (cara ini menjaga DWSIM tetap responsif selama kolom diselesaikan pada lima tekanan, yang memakan waktu beberapa menit; skrip menuliskan setiap kolom temperatur ke Lembar Kerja segera setelah penyelesaian tersebut selesai):

    


![Menjalankan Skrip Python (Async) (<em>Run Python Script (Async)</em>)](images/screens58/tut3/tut3-4.png)

*Menjalankan Skrip Python (Async) (<em>Run Python Script (Async)</em>)*



4.  Buka **Lembar Kerja** (*Spreadsheet*), pilih rentang data A1:F62 (nomor tahap dan lima kolom temperatur, beserta judul kolomnya), klik kanan dengan mouse, lalu pilih **Buat Grafik XY 2D dari Pilihan** (*Create 2D XY Chart from Selection*).

    


![Membuat grafik baru dari rentang data lembar kerja yang dipilih](images/screens58/tut3/tut3-2.png)

*Membuat grafik baru dari rentang data lembar kerja yang dipilih*



5.  Buka grafik baru pada tab Grafik (*Charts*) dan, pada kisi propertinya, atur Title (3. Plot) menjadi Acetone Column Pressure Sensitivity dan Y Axis Title (6. Y Axis) menjadi Temperature (K). Judul sumbu X (Stage) dan nama seri berasal dari judul kolom lembar kerja. Grafik tersebut seharusnya terlihat seperti gambar berikut:

    


![Ketergantungan tekanan-temperatur pada Kolom Aseton](images/screens58/tut3/tut3-6.png)

*Ketergantungan tekanan-temperatur pada Kolom Aseton*



6.  Analisis hasil yang diperoleh dan diskusikan bersama rekan Anda.

Temperatur dinyatakan dalam K. Pada 8 bar profil berjalan dari sekitar 397 K di bagian atas (Stage 1, kondensor) hingga 404 K di reboiler (Stage 61), dan setiap kenaikan 1 bar menaikkan seluruh profil sebesar 4 sampai 6 K, hingga 414 K dan 425 K pada 12 bar. Di atas tahap umpan, profil hampir datar karena bagian atas berisi azeotrop bertekanan tinggi. Di bawah tahap umpan, temperatur naik dengan cepat menuju titik didih aseton murni pada tekanan kolom.

