# Ketidakpastian dan Kalibrasi

*Utilitas \> Alat Air Limbah \> Ketidakpastian dan Kalibrasi* (*Utilities \> Wastewater Tools \> Uncertainty and Calibration*) bekerja pada setiap diagram alir, karena membaca dan menulis properti objek menurut namanya:

- **analisis ketidakpastian** menarik masukan yang dipilih dari distribusi seragam, segitiga, normal, atau lognormal dengan Latin hypercube sampling, menyelesaikan diagram alir untuk setiap sampel, dan memberikan statistik keluaran, histogram, serta koefisien regresi terstandar dengan $R^{2}$ model linear (Sin et al. 2011);

- **estimasi parameter** menyesuaikan properti yang dapat ditulis pada kasus keadaan tunak atau pada deret waktu proses dinamis dengan kuadrat terkecil terbobot (Levenberg-Marquardt), dan memberikan galat standar, interval 95 %, korelasi, dan indeks kolinearitas dari Brun et al. (2001).

Pengaturan dan data disimpan dalam berkas `.dwcal`, yang terbuka dengan sendirinya ketika berada di samping diagram alir dengan nama yang sama. Jika dua parameter berkorelasi kuat (seperti laju pertumbuhan dan peluruhan autotrofik dari data efluen), interval parameter tunggalnya menyatakan ketidakpastian terlalu rendah, dan indeks kolinearitas menunjukkannya.

