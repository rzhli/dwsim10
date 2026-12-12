# Pendahuluan

Dokumen ini menyajikan panduan lengkap untuk mengonfigurasi, menjalankan, dan menganalisis simulasi proses keadaan tunak dan dinamis di DWSIM. Materinya disusun mengikuti alur kerja simulasi yang umum: memilih model termodinamika, menentukan topologi diagram alir, menetapkan kondisi operasi, menyelesaikan sistem persamaan, dan menafsirkan hasilnya. Setiap langkah diilustrasikan dengan tangkapan layar beranotasi dan deskripsi rinci tentang elemen antarmuka yang relevan.

DWSIM memiliki dua antarmuka pengguna grafis: Antarmuka Klasik (*Classic UI*) dan Antarmuka Lintas Platform (*Cross-Platform UI*).

- Antarmuka Klasik dibangun di atas pustaka kelas grafis **Windows Forms** ([link](https://en.wikipedia.org/wiki/Windows_Forms)), yaitu antarmuka asli yang digunakan sejak rilis paling awal DWSIM. Karena Windows Forms adalah toolkit Windows asli, antarmuka ini hanya tersedia di Microsoft Windows.




![Antarmuka Klasik di Windows 10 + .NET Framework 4.8.](images/screens100/15.png)

*Antarmuka Klasik di Windows 10 + .NET Framework 4.8.*



- Antarmuka Lintas Platform dibangun di atas **Avalonia** ([link](https://avaloniaui.net/)), yaitu kerangka kerja antarmuka lintas platform untuk .NET yang berjalan di Windows, Linux, dan macOS, baik pada prosesor x64 maupun ARM64. Berbeda dengan pembungkus toolkit, Avalonia tidak menyerahkan penggambaran kepada widget bawaan sistem operasi: setiap kontrol digambar oleh Avalonia sendiri pada kanvas *Skia* ([link](https://skia.org/)), yaitu pustaka grafis yang sama yang sudah digunakan DWSIM untuk menggambar diagram alir. Karena itu, antarmuka ini terlihat dan berperilaku sama di ketiga sistem operasi, sehingga panduan ini hanya menjelaskannya satu kali.

Hingga DWSIM 9, Antarmuka Lintas Platform didasarkan pada Eto.Forms dan dirender melalui WPF di Windows, GTK di Linux, dan Cocoa di macOS. DWSIM 10 mengganti lapisan tersebut dengan Avalonia. Peralihan ini mengubah cara jendela ditata, karena simulasi sekarang menjadi dokumen bertab di dalam satu shell yang dapat di-dock, bukan jendela tingkat atas yang terpisah, dan peralihan ini menutup kekurangan fitur yang tersisa dibandingkan dengan Antarmuka Klasik.

Di Windows, kedua antarmuka terpasang dan salah satunya dapat digunakan, dengan Antarmuka Klasik terbuka secara default. Di Linux dan macOS, Antarmuka Lintas Platform adalah satu-satunya antarmuka yang tersedia. Antarmuka ini didistribusikan sebagai aplikasi mandiri: runtime .NET disertakan di dalamnya, sehingga Mono maupun instalasi runtime terpisah tidak diperlukan.

