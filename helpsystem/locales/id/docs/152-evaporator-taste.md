# Evaporator TASTE

Blok ini adalah evaporator waktu singkat berakselerasi termal dari pabrik jus: 2 sampai 7 efek falling film secara seri dengan umpan maju. Jus dan panas uap (aliran energi) masuk; konsentrat, kondensat efek pertama (essence strip), dan kondensat efek lainnya keluar.

- **Efek** (*Effects*): setiap efek bekerja pada tekanan saturasi temperatur uapnya (secara bawaan 190, 175, 150, 130, dan 110 °F dari neraca DOE \[12\]). Jus mendidih di atasnya sebesar kenaikan titik didih paket, karena setiap efek adalah flash jus pada tekanan itu dengan entalpinya.

- **Pemanas awal:** dari efek terakhir ke kedua, pemanas awal setiap efek mengambil uap yang memanaskan efek tersebut dan membawa jus ke temperatur uap itu dikurangi pendekatan (10 °F).

- **Pasteurisasi:** uap hidup memanaskan jus sampai temperatur pasteurisasi (96 °C secara bawaan; 95 sampai 98 °C selama 10 sampai 30 detik \[11\]) sebelum efek pertama, tempat jus mengalami flash.

- **Panas setiap efek:** efek pertama mengambil uap hidup; setiap efek berikutnya mengambil uap dari efek sebelumnya, dikurangi yang diambil pemanas awalnya dan kehilangan panas (2 % secara bawaan).

- **Flash kondensat:** kondensat setiap steam chest mengalir ke chest berikutnya dan mengalami flash pada tekanannya yang lebih rendah, sehingga panas sensibelnya menambah uap pemanas, seperti pada neraca DOE.

- **Uap:** blok menyelesaikan uap efek pertama untuk Brix konsentrat.

- **Area** (*Areas*): area setiap efek adalah panasnya dibagi $U \Delta T$, dengan $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K) yang dicocokkan dengan evaporator falling film pilot Prost dkk. \[13\] hingga 36 Brix, dikali faktor U.

#### Hasil {#hasil-26-.unnumbered}

Blok melaporkan uap, ekonomi uap, beban kondensor, kehilangan panas, panas flash kondensat, beban pemanas awal, porsi etanol umpan dalam essence strip, dan, untuk setiap efek, temperatur jus, Brix, penguapan, panas, dan area. Blok memberi peringatan jika efek pertama mendidih di atas batas 330 K konstanta Henry, jika pasteurisasi berada di luar 95 sampai 98 °C atau 10 sampai 30 detik, dan jika U mengekstrapolasi pencocokan di atas 36 Brix.

Pada neraca lima efek dari laporan DOE \[12\] (48,872 lb/jam jus pada 11.74 Brix sampai 65 Brix, uap pada 212 °F), tanpa kehilangan panas atau pasteurisasi seperti pada neraca tersebut:







| Besaran | Blok | DOE \[12\] |
|:---|:---|:---|
| Air yang diuapkan, lb/jam | ,975 | ,047 |
| Uap, lb/jam |  |  |
| Ekonomi uap |  |  |
| Penguapan efek 1 sampai 5, lb/jam | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Kenaikan titik didih efek terakhir | K | K pada 60+ Brix |



Dengan 6 dan 7 efek, ekonomi adalah 5.20 dan 6.01, dibandingkan 5.3 dan 5.7 sampai 6 pada pabrik.

