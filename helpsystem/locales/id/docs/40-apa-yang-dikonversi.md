# Apa yang Dikonversi

#### Operasi unit

Tabel mencantumkan unit dari setiap simulator yang memiliki padanan. Semua unit lainnya menjadi placeholder.

###### Aspen Plus







| **Blok Aspen Plus** | **Objek DWSIM** |
|:---|:---|
| Mixer, FSplit | Mixer, Splitter |
| Heater | Heater atau Cooler. Dua heater yang dihubungkan oleh aliran panas menjadi satu Penukar Panas. |
| Flash2, Flash3 | Bejana Pemisah |
| Valve, Pump, Compr | Valve, Pump, Compressor atau Expander |
| HeatX | Penukar Panas |
| RadFrac | Kolom Distilasi atau Kolom Absorpsi |
| RStoic | Reaktor Konversi |
| RYield | Reaktor Konversi, dengan reaksi yang harus ditulis secara manual: blok ini memberikan yield dan tidak memberikan stoikiometri |
| REquil | Reaktor Kesetimbangan |
| RGibbs | Reaktor Gibbs |
| RPlug, RCSTR | PFR, CSTR, dengan kinetika hukum pangkat |
| Sep | Pemisah Senyawa |



###### Aspen HYSYS







| **Operasi HYSYS** | **Objek DWSIM** |
|:---|:---|
| Mixer, Tee | Mixer, Splitter |
| Valve, Pump, Compressor, Expander | objek yang sama |
| Cooler, Heater, Heat Exchanger | Cooler, Heater, Penukar Panas |
| Separator, 3-Phase Separator, Tank | Bejana Pemisah |
| Conversion, Equilibrium dan Gibbs Reactor | reaktor yang sama, dengan reaksi dari set-nya |
| Plug Flow Reactor, CSTR | PFR, CSTR, dengan ukurannya |
| Component Splitter | Pemisah Senyawa |
| Distillation, Absorber, Reboiled dan Refluxed Absorber | Kolom Distilasi atau Kolom Absorpsi |
| Recycle | blok Recycle DWSIM, pada aliran yang sama |
| Sub-flowsheet (template) | unit-unitnya, dinaikkan ke flowsheet utama |



###### AVEVA Process Simulation







| **Model AVEVA** | **Objek DWSIM** |
|:---|:---|
| Source, Sink | aliran umpan dan aliran produk itu sendiri |
| Mix, Split, Header | Mixer, Splitter |
| Valve, Pump, Compressor, Expander, Turbine, Pipe | Valve, Pump, Compressor, Expander |
| HX, HXU, HXTR | Heater, Cooler atau Penukar Panas |
| Drum, Separator | Bejana Pemisah |
| CompSplit | Pemisah Senyawa |
| Column | Kolom Distilasi atau Kolom Absorpsi |
| CNVR, EQR, GMR | Reaktor Konversi, Kesetimbangan dan Gibbs |
| PFR, CSTR | PFR, CSTR, dengan ukurannya |



###### COCO







| **Unit COCO** | **Objek DWSIM** |
|:---|:---|
| Mixer, Splitter, Heater/Cooler, Flash, Valve, Pump, Compressor, Expander, Heat Exchanger, Compound Splitter | objek yang sama |
| Fixed Conversion Reactor, Gibbs Reactor, PFR, CSTR | reaktor yang sama |
| Kolom ChemSep | Kolom Distilasi atau Kolom Absorpsi |
| Flowsheet unit operation | unit-unitnya, dinaikkan ke flowsheet utama |



###### CHEMCAD







| **Unit CHEMCAD** | **Objek DWSIM** |
|:---|:---|
| Mixer (MIXE), Divider (DIVI) | Mixer, Splitter |
| Flash (FLAS) | Bejana Pemisah |
| Valve (VALV), Pump (PUMP) | objek yang sama |
| Compressor (COMP), Expander (EXPN) | Compressor atau Expander |
| Heat Exchanger (HTXR) | Heater, Cooler atau Penukar Panas |
| Fired Heater (FIRE) | Heater |
| Kolom SCDS dan Tower (TOWR) | Kolom Distilasi atau Kolom Absorpsi |
| Equilibrium Reactor (EREA) | Reaktor Konversi atau Reaktor Kesetimbangan |
| Gibbs Reactor (GIBS) | Reaktor Gibbs |



Simulasi CHEMCAD disimpan bersama hasilnya, sehingga aliran pada flowsheet yang diimpor dibandingkan dengan hasil tersebut. Pengendali dan referensi aliran dicantumkan sebagai tidak dikonversi.

###### PRO/II







| **Unit PRO/II**                   | **Objek DWSIM**                     |
|:----------------------------------|:------------------------------------|
| Mixer, Splitter                   | Mixer, Splitter                     |
| Flash                             | Bejana Pemisah                      |
| Valve, Pump, Compressor, Expander | objek yang sama                     |
| HX                                | Heater, Cooler atau Penukar Panas   |
| Column                            | Kolom Distilasi atau Kolom Absorpsi |



#### Paket properti

Metode properti dari sumber diterjemahkan ke paket DWSIM yang mewakilinya. Peng-Robinson, Soave-Redlich-Kwong, NRTL, UNIQUAC, Wilson, UNIFAC, Chao-Seader, Grayson-Streed, dan tabel uap diarahkan ke paket dengan nama yang sama. Varian suatu metode (fungsi alfa yang dimodifikasi, aturan pencampuran tersendiri, atau model fasa uap yang berbeda) diarahkan ke paket standar dan ditandai sebagai perkiraan. Paket amina dan gas asam diarahkan ke paket CO2 Capture, metode air asam ke Sour Water, paket glikol ke Glycol (NRTL), dan metode elektrolit ke **NRTL Elektrolit** (*Electrolyte NRTL*). Paket-paket ini memerlukan tingkat keanggotaan yang mencakupnya.

Parameter interaksi dikecualikan: DWSIM menggunakan nilai dari basis datanya sendiri, dan halaman Build menyebutkan berapa banyak parameter yang dimiliki file sumber. Setelah impor, periksa parameter biner dari pasangan yang penting bagi proses.

#### Operasi logika

Design specification, calculator, spreadsheet, operasi set dan adjust, serta pengendali dicantumkan pada halaman Units sebagai tidak dikonversi, beserta fungsi masing-masing di sumber. Nilai yang ditemukan oleh operasi semacam itu biasanya sudah ada di dalam file, sebagai spesifikasi unit yang dikenainya, sehingga flowsheet yang diimpor terselesaikan pada titik yang sama. Agar DWSIM mengikuti suatu perubahan seperti yang dilakukan sumber, tambahkan blok Adjust, blok Specification, atau skrip setelah impor.

