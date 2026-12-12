# Integrasi TEA/LCA

#### Ikhtisar

Ekstensi **Integrasi TEA/LCA** (*TEA/LCA Integration*) menyediakan antarmuka pengaturan terpadu dan eksekusi otomatis setelah penyelesaian untuk ekstensi TEA dan LCA. Jika diaktifkan, analisis TEA dan/atau LCA dipanggil secara otomatis setelah setiap penyelesaian diagram alir, sehingga semua hasil tetap mutakhir tanpa intervensi manual.

Integrasi ini dapat diakses dari menu **Sunting** (*Edit*) pada jendela diagram alir di bawah **Integrasi TEA/LCA $\rightarrow$ Pengaturan Integrasi TEA/LCA**.

#### Pengaturan

Dialog pengaturan dibagi menjadi empat bagian:

- **Jalankan Otomatis Setelah Diagram Alir Dihitung**: kotak centang terpisah untuk mengaktifkan atau menonaktifkan eksekusi otomatis TEA dan LCA setelah setiap perhitungan diagram alir selesai.

- **Parameter Umum**: pengaturan yang dibagi antara TEA dan LCA: pemilihan aliran produk, jam operasi per tahun, dan tarif pajak karbon.

- **Parameter TEA**: laju diskonto, umur pabrik, tarif pajak, periode konstruksi, fraksi modal kerja, tahun depresiasi, nilai sisa, harga jual produk, dan produksi tahunan (kg/tahun).

- **Parameter LCA**: kuantitas unit fungsional, batas sistem, metode alokasi, wilayah bauran listrik jaringan, dan sakelar penyertaan emisi (hulu, langsung, utilitas).

Semua pengaturan disimpan bersama berkas diagram alir dan dipulihkan secara otomatis ketika diagram alir dibuka kembali.

#### ExtraProperties untuk Optimasi dan Sensitivitas {#sec:tealca_extraprops}

Ketika eksekusi otomatis diaktifkan, setiap penyelesaian diagram alir secara otomatis memperbarui semua indikator kinerja utama (KPI) TEA dan LCA pada `ExtraProperties` diagram alir. Hal ini membuatnya tersedia sebagai fungsi tujuan atau kendala pada alat optimasi dan analisis sensitivitas bawaan DWSIM.

###### KPI TEA yang ditulis ke ExtraProperties

Kunci berikut diperbarui setelah setiap penyelesaian ketika eksekusi otomatis TEA diaktifkan (lihat §[API Terprogram](18-analisis-tekno-ekonomi-tea.md#sec:tea_api) untuk daftar lengkap):







| **Kunci**                        | **Penggunaan Tipikal**             |
|:---------------------------------|:-----------------------------------|
| `TEA_NPV_USD`                    | Fungsi tujuan (maksimalkan)        |
| `TEA_IRR`                        | Fungsi tujuan (maksimalkan)        |
| `TEA_PaybackPeriod_Years`        | Kendala (minimalkan)               |
| `TEA_ROI`                        | Fungsi tujuan (maksimalkan)        |
| `TEA_ProductionCost_PerKg`       | Fungsi tujuan (minimalkan)         |
| `TEA_TotalCapitalInvestment_USD` | Kendala (batas anggaran)           |
| `TEA_AnnualOperatingCosts_USD`   | Kendala atau variabel sensitivitas |
| `TEA_AnnualRevenue_USD`          | Variabel sensitivitas              |



###### KPI LCA yang ditulis ke ExtraProperties

Kunci berikut diperbarui setelah setiap penyelesaian ketika eksekusi otomatis LCA diaktifkan (lihat §[API Terprogram](19-penilaian-siklus-hidup-lca.md#sec:lca_api) untuk daftar lengkap):







| **Kunci**        | **Penggunaan Tipikal**                  |
|:-----------------|:----------------------------------------|
| `LCA_GWP_PerFU`  | Fungsi tujuan (minimalkan) atau kendala |
| `LCA_GWP_Annual` | Kendala (batas emisi)                   |
| `LCA_AP_PerFU`   | Optimasi multi-tujuan                   |
| `LCA_EP_PerFU`   | Optimasi multi-tujuan                   |
| `LCA_ADP_PerFU`  | Metrik efisiensi energi                 |



###### Penggunaan pada optimasi DWSIM

Pada alat Analisis Sensitivitas (*Sensitivity Analysis*) atau Optimasi DWSIM, kunci `ExtraProperties` ini dapat dirujuk sebagai variabel tujuan. Misalnya, untuk meminimalkan biaya produksi sambil memvariasikan temperatur reaktor:

1.  Aktifkan eksekusi otomatis TEA pada Pengaturan Integrasi.

2.  Pada alat Optimasi DWSIM, atur tujuan untuk meminimalkan `TEA_ProductionCost_PerKg`.

3.  Tambahkan variabel keputusan (misalnya, temperatur reaktor, tekanan).

4.  Setiap iterasi optimasi menyelesaikan diagram alir, yang memicu eksekusi otomatis TEA, sehingga KPI diperbarui sebelum dibaca oleh optimizer.

Studi multi-tujuan dapat menggabungkan KPI TEA dan LCA: meminimalkan `TEA_ProductionCost_PerKg` dan `LCA_GWP_PerFU` sekaligus untuk menemukan desain optimal Pareto.

#### Interoperasi TEA–LCA {#sec:tea_lca_interop}

Jika kedua ekstensi aktif, keduanya berinteroperasi secara otomatis:

- Ekstensi TEA membaca nilai GWP dari hasil LCA untuk menghitung baris “Carbon Tax” pada rincian OPEX, dengan menggunakan harga karbon yang ditentukan pengguna (\$/ton CO$_2$-eq).

- Indeks eko-efisiensi pada ringkasan hasil TEA menggabungkan biaya produksi TEA dengan Potensi Pemanasan Global LCA (lihat §[Indeks Eko-Efisiensi](18-analisis-tekno-ekonomi-tea.md#sec:tea_ecoeff)).

Kedua ekstensi dapat bekerja sendiri-sendiri; fitur interoperasi hanya tersedia jika keduanya telah dijalankan.

