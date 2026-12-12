# Pendahuluan

Model proses dinamis berbeda dari model keadaan tunak dalam kemampuannya menangkap perilaku yang bergantung pada waktu. Perbedaannya lebih dari sekadar menambahkan dimensi waktu: model dinamis menyertakan suku akumulasi material dan energi, dinamika lingkar kendali, dan holdup peralatan, sehingga memberikan representasi yang lebih realistis atas operasi pabrik yang sebenarnya.

Analisis keadaan tunak terutama digunakan untuk desain flowsheet proses, biasanya untuk menentukan neraca massa dan energi serta ukuran peralatan perkiraan, atau mungkin properti aliran, sedangkan kemampuan model dinamis untuk memodelkan perilaku transien membuka dunia aplikasi yang sepenuhnya baru. Aplikasi tipikal model dinamis adalah sebagai berikut:

- analisis perilaku transien, termasuk kinerja selama start-up, shutdown, dan perubahan beban;

- analisis dan desain skema kendali regulatori (yaitu PID);

- desain prosedur operasi optimal, misalnya untuk mengoptimalkan transisi antar-grade produk;

- desain proses batch;

- desain proses kontinu yang secara inheren dinamis;

- pencocokan data dari operasi tidak tunak, misalnya eksperimen dinamis, yang mengandung jauh lebih banyak informasi daripada eksperimen keadaan tunak, atau estimasi parameter proses dari data pabrik transien;

- analisis keselamatan;

- akuntansi inventori dan rekonsiliasi data pabrik;

- estimasi ulang parameter daring atau luring untuk menentukan parameter operasi utama;

- soft-sensing daring;

- pelatihan operator.

Simulasi dinamis lebih menuntut secara komputasi dan lebih kompleks secara matematis daripada analisis keadaan tunak. Secara konseptual, simulasi dinamis dapat dipandang sebagai rangkaian evaluasi kuasi-tunak pada langkah waktu diskret, dengan variabel keadaan diperbarui pada setiap langkah sesuai perubahan material dan energi yang terakumulasi.

Model dinamis menggunakan paket properti fisik yang sama dengan model keadaan tunak, sehingga mensimulasikan perilaku sistem kimia dengan cara yang serupa. Di sisi lain, model dinamis menggunakan himpunan persamaan kekekalan yang berbeda yang memperhitungkan perubahan yang terjadi seiring waktu.

Persamaan neraca material, energi, dan komposisi menyertakan suku akumulasi (volume) tambahan yang diturunkan terhadap waktu. Integrasi numerik digunakan untuk menentukan perilaku proses pada langkah waktu berurutan. Semakin kecil langkahnya, semakin dekat solusi yang dihitung dengan solusi analitik. Namun, peningkatan ketelitian ini diimbangi oleh waktu perhitungan tambahan yang diperlukan untuk mensimulasikan waktu nyata yang sama. Kompromi yang wajar dicapai dengan menggunakan ukuran langkah terbesar yang mungkin, sambil mempertahankan tingkat akurasi yang dapat diterima tanpa menjadi tidak stabil.

Di DWSIM, pemodelan dinamis ditangani oleh **Manajer Dinamika** (*Dynamics Manager*). Komponen pemodelan dinamis mencakup **Kejadian** (*Events*) dan **Set Peristiwa** (*Event Sets*), **Matriks Sebab-Akibat** (*Cause-and-Effect Matrices*), **Integrator** (*Integrators*), **Variabel yang Dipantau** (*Monitored Variables*), dan **Jadwal** (*Schedules*).

