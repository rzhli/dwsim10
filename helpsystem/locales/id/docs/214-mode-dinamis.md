# Mode Dinamis

Setiap blok air limbah berjalan pada mode dinamis DWSIM. Penyelesaian keadaan tunak menghapus keadaan dinamis, sehingga proses dinamis dimulai dari solusi tunak terakhir. Setiap langkah menahan masukan dan mengambil satu langkah TR-BDF2 sepanjang $h$: tahap trapesium hingga $t_{n}+\gamma h$ dan tahap BDF2 melalui $t_{n}$, $t_{n}+\gamma h$, dan $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


dengan $\gamma=2-\sqrt{2}$, sehingga kedua tahap memiliki faktor $\gamma h/2$ yang sama dan berbagi matriks Newton. Metode ini berorde dua dan L-stabil, dan tidak memakai keadaan sebelum langkah, sehingga masukan yang berubah pada setiap langkah, seperti influen terukur, tidak menurunkan ordenya. Jika Newton gagal pada seluruh langkah, blok menutupinya dengan sublangkah yang dimulai kecil dan berlipat dua. Bioreaktor Lumpur Aktif dan Klarifier Sekunder mengintegrasikan tangki dan lapisan klarifier; pada klarifier, sepuluh lapisan juga membawa setiap fraksi terlarut bersama aliran bulk, seperti pada BSM1, sehingga zat terlarut pada efluen dan lumpur kembali tertunda dan tercampur. Digester Lumpur dan UASB kinetik mengintegrasikan ADM1. Bak Ekualisasi (*Equalization Tank*) menahan volume cairan dan massa setiap senyawa: dengan keluaran limpahan, bak tetap penuh, dan dengan keluaran terpompa, levelnya mengikuti aliran masuk dikurangi aliran keluar. Klarifier Primer (*Primary Clarifier*), Kolam Stabilisasi (*Stabilization Pond*), separator API, Kontak Klorin (*Chlorine Contact*), dan UASB empiris menunda keluarannya dengan waktu tinggal volumenya,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


dan blok lainnya mengikuti masukannya pada setiap langkah.

