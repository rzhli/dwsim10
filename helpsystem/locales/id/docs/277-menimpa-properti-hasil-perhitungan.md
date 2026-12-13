# Menimpa Properti Hasil Perhitungan

Pendahuluan Mulai dari DWSIM Versi 5.1, Anda dapat menimpa properti fasa hasil perhitungan melalui skrip Python. Fitur ini dapat berguna jika properti hasil perhitungan jauh dari nilai yang diharapkan, atau jika Anda perlu menyertakan aturan pencampuran lanjutan saat menghitung properti fasa campuran.

#### Mengakses fitur

###### Antarmuka Klasik (*Classic UI*)

Klik item menu ’Sunting’ (*Edit*) \> ’Pengaturan Simulasi’ (*Simulation Settings*) \> ’Basis’ dan, pada bagian Paket Properti yang Ditambahkan (*Added Property Packages*), pilih sebuah Paket Properti yang telah ditambahkan, klik ’Pengaturan’ (*Settings*) dan buka ’Penimpaan Properti’ (*Property Overrides*).

###### Antarmuka Lintas Platform (*Cross-Platform UI*)

Klik item menu ’Sunting’ (*Edit*) \> ’Pengaturan Simulasi’ (*Simulation Settings*), buka tab ’Termodinamika’ (*Thermodynamics*), klik ’Konfigurasi’ (*Configure*) pada sebuah Paket Properti yang ditambahkan, lalu buka ’Pengaturan Lanjutan’ (*Advanced Settings*) \> ’Timpa Properti Fasa’ (*Override Phase Properties*).




![](images/screens64/Propovrr.jpg)



#### Contoh Skrip Penimpaan

##### Densitas Padatan (*Solid Density*)

Jika simulasi Anda memiliki fasa padat, coba lakukan hal berikut:




![](images/screens64/Propovrr2.jpg)



Klik ’Simpan’ untuk menyimpan skrip penimpaan pada Paket Properti. Selesaikan simulasi dan periksa nilai hasil perhitungan. Penimpaan ini akan bekerja pada semua Aliran Material yang terkait dengan Paket Properti yang dimodifikasi.




![](images/screens64/Propovrr3.jpg)



#### Viskositas Emulsi Air/Hidrokarbon

Pada contoh ini, kita akan menggunakan skrip untuk memperbarui metode perhitungan viskositas fasa cair keseluruhan ketika ada dua fasa cair pada campuran, agar efek emulsi diperhitungkan dalam simulasi aliran pipa.

Kita akan mengganti metode saat ini untuk viskositas campuran cair (rata-rata sederhana yang dibobot dengan fraksi massa) dengan persamaan emulsi berikut:

$μ=(μ_{w}/δ_{w})[1+1.5μ_{h}δ_{h}(μ_{w}+μ_{h})]$

dengan $μ$ adalah viskositas dan $δ$ adalah fraksi volumetrik. Subskrip $w$ dan $h$ masing-masing merujuk pada fasa air dan fasa hidrokarbon.

Buka editor Property Override dan masukkan skrip berikut untuk properti “OverallLiquid/viscosity”:

    # properties are nullable values, so we need to check if they have a value first.
     
    viscobj = matstr.GetPhase('OverallLiquid').Properties.viscosity
     
    if (viscobj <> None):
     
        currval = viscobj
         
        # write current value to the flowsheet (Pa.s)
        flowsheet.WriteMessage('current liquid mixture viscosity value (Pa.s): ' + str(currval))
         
        # get viscosity of the liquid hydrocarbon phase
        mu_h = matstr.GetPhase('Liquid1').Properties.viscosity
         
        # get viscosity of the liquid water phase
        mu_w = matstr.GetPhase('Liquid2').Properties.viscosity
     
        # get volumetric flow of the liquid hydrocarbon phase
        vflow_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow
     
        # get volumetric flow of the liquid water phase
        vflow_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow
     
        # calculate volumetric fraction of the liquid hydrocarbon phase
        vf_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # calculate volumetric fraction of the liquid water phase
        vf_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # update liquid mixture viscosity with the result from emulsion equation (Pa.s)
        propval = (mu_w/vf_w)*(1.0+1.5*mu_h*vf_h/(mu_w+mu_h))
     
        flowsheet.WriteMessage('updated liquid mixture (emulsion) viscosity value (Pa.s): ' + str(propval))
     
    else:
     
        propval = 0.0




![](images/screens64/Propovrr4.jpg)



Jalankan simulasi lagi dan simpan hasilnya. Anda dapat melihat pengaruh viskositas yang diperbarui terhadap profil tekanan pipa:




![](images/screens64/Propovrr5.jpg)



