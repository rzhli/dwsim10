# Pembuatan Skrip Python

Subsistem skrip DWSIM memungkinkan pengguna mengotomatiskan tugas, memperluas logika perhitungan, dan berinteraksi dengan simulasi secara terprogram melalui skrip Python. Skrip memiliki akses penuh ke semua objek diagram alir, solver, dan lingkungan simulasi.

Penggunaan yang umum mencakup memanipulasi objek diagram alir, melakukan perhitungan paket properti di luar urutan solver yang normal, membaca data dari sumber eksternal, menjalankan studi parametrik dengan mengubah properti di antara pemanggilan solver, dan mengolah hasil lebih lanjut.

Blok skrip dapat dikaitkan dengan peristiwa pada diagram alir, yaitu skrip dapat dijalankan ketika suatu objek tertentu dihitung atau ketika terjadi galat dalam perhitungan. Skrip juga dapat dijalankan ketika simulasi dibuka, ditutup, dan disimpan.




![Manajer Skrip Python (<em>Python Script Manager</em>) (Antarmuka Klasik (<em>Classic UI</em>))](images/screens67/pythonscripting.png)

*Manajer Skrip Python (<em>Python Script Manager</em>) (Antarmuka Klasik (<em>Classic UI</em>))*



#### Interpreter Python

DWSIM menggunakan dua interpreter Python: **IronPython** dan **Python.NET**.

IronPython adalah implementasi .NET dari bahasa Python yang tertanam langsung di DWSIM. IronPython disertai pustaka standar yang sesuai dengan Python 2.7, tetapi skrip juga dapat mengakses pustaka kelas .NET Framework secara penuh (misalnya, System.IO untuk operasi berkas) secara langsung, yang sering kali lebih disukai.

Python.NET menghubungkan DWSIM dengan instalasi Python di komputer Anda. Python.NET menjalankan skrip Anda dengan menggunakan lingkungan Python eksternal tersebut.

Kecuali jika diperlukan paket Python eksternal tertentu (misalnya, NumPy, SciPy, TensorFlow, Matplotlib), yang merupakan alasan utama interpreter Python.NET ada, IronPython adalah pilihan yang direkomendasikan karena eksekusinya jauh lebih cepat dan integrasinya lebih erat dengan model objek internal DWSIM.

#### Konsol Interaktif IronPython (Antarmuka Klasik (*Classic UI*))

Konsol Interaktif IronPython menyediakan REPL (Read-Eval-Print Loop) untuk berinteraksi secara waktu nyata dengan diagram alir. Pengguna dapat mengubah parameter aliran atau operasi unit, memicu perhitungan solver, dan memeriksa hasil secara interaktif. Konsol ini sangat berguna selama simulasi dinamis, karena memungkinkan variabel diubah saat integrator sedang berjalan dan pengaruhnya terhadap variabel diagram alir lainnya dapat langsung diamati.

**[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)** tersedia di Konsol Interaktif IronPython.




![Konsol Interaktif IronPython (Antarmuka Klasik (<em>Classic UI</em>))](images/screens67/interactiveconsole.png)

*Konsol Interaktif IronPython (Antarmuka Klasik (<em>Classic UI</em>))*



##### Fungsi yang Tersedia







solve()



Meminta perhitungan Diagram Alir.







save()



Menyimpan diagram alir saat ini ke berkas yang sedang terkait dengannya.







apihelp()



Membuka halaman Bantuan API (*API Help*) di jendela peramban baru.

##### Mengubah properti objek

Ketika mengakses objek diagram alir dari konsol, hapus spasi dan garis bawah dari nama objek. Misalnya, untuk mengubah nilai temperatur sebuah Aliran Material (*Material Stream*) bernama *’MSTR-01*’, lakukan hal berikut:

    MSTR01.SetTemperature(400)

Perintah di atas akan mengatur temperatur MSTR-01 menjadi 400 K.

Anda juga dapat mengatur variabel aliran dengan satuan tertentu, misalnya

    MSTR01.SetPressure('10 bar')

Perintah di atas akan mengatur tekanan MSTR-01 menjadi 10 bar atau 1000000 Pa.

