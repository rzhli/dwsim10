# Asisten AI

#### Ikhtisar

Asisten AI DWSIM (*DWSIM AI Assistant*) adalah antarmuka kecerdasan buatan yang terintegrasi langsung ke dalam DWSIM dan memungkinkan pengguna berinteraksi dengan simulasi prosesnya menggunakan bahasa alami. Didukung oleh model bahasa besar (LLM), Asisten memahami keadaan diagram alir yang terbuka saat ini (aliran, operasi unit, komposisi, dan kondisi termodinamika) dan dapat menjawab pertanyaan, mengubah parameter, menjalankan solver, serta membuat laporan profesional, semuanya melalui antarmuka obrolan yang dapat diakses dari jendela utama DWSIM.




![Asisten AI DWSIM.](images/screens100/a11.png)

*Asisten AI DWSIM.*



#### Backend LLM

Asisten mendukung beberapa penyedia AI, yang dapat dialihkan saat runtime tanpa memulai ulang aplikasi. Backend diatur menjadi dua kelompok:

**Backend lokal** (semua inferensi berjalan pada mesin pengguna, sehingga tidak ada data yang dikirim ke server eksternal):

- **Ollama**: pengelola model sumber terbuka yang gratis. Asisten mendeteksi memori GPU secara otomatis dan merekomendasikan model, mulai dari model ringan di bawah 1B parameter (hanya CPU) hingga model 32B parameter yang memerlukan VRAM 14 GB+.

- **LM Studio**: mesin LLM lokal berbasis GUI yang populer (port default 1234). Asisten dapat mencantumkan, mengunduh, memuat, dan membongkar model melalui REST API LM Studio.

- **llama.cpp (llama-server)**: mesin inferensi berkinerja tinggi. Asisten menyertakan **llama-server bawaan (tertanam)** yang dapat diunduh dan dijalankan secara otomatis dari dalam panel pengaturan, tanpa memerlukan instalasi eksternal. Sebagai alternatif, pengguna dapat terhubung ke instance llama-server eksternal. Berkas model GGUF dapat diunduh langsung dari Hugging Face melalui katalog bawaan.

**Backend cloud** (memerlukan kunci API atau kredensial):

- **OpenAI**: seri GPT-4.1, GPT-4o, o3, dan o4-mini.

- **Anthropic Claude**: claude-sonnet-4-6, claude-opus-4-6, claude-haiku-4-5.

- **Google Gemini**: gemini-3-pro, gemini-3-flash, gemini-3-flash-lite.

- **AWS Bedrock**: menggunakan Converse API dan mendukung keluarga model Claude, Nova, Llama, dan Mistral.

- **Azure OpenAI**: memerlukan lisensi DWSIM Premium Supporter yang valid dan deployment Azure yang telah dikonfigurasi sebelumnya.

- **Custom Endpoint**: endpoint apa pun yang kompatibel dengan OpenAI seperti vLLM atau NVIDIA NIM.




![LLM Ollama (lokal).](images/screens100/06.png)

*LLM Ollama (lokal).*






![Pengaturan LLM berbasis cloud.](images/screens100/07.png)

*Pengaturan LLM berbasis cloud.*



##### Menyiapkan Ollama untuk AI Lokal (Mode Luring)

###### Apa itu Ollama?

Ollama adalah alat sumber terbuka yang gratis, yang memungkinkan Anda menjalankan model bahasa besar (LLM) sepenuhnya di komputer Anda sendiri, tanpa koneksi internet, tanpa kunci API, dan tanpa data yang dikirim ke server eksternal. Ketika dikonfigurasi sebagai backend aktif pada Asisten DWSIM (*DWSIM Assistant*), semua pemrosesan AI terjadi secara lokal: data diagram alir, prompt, dan respons Anda tidak pernah meninggalkan mesin Anda. Hal ini menjadikan Ollama pilihan yang direkomendasikan bagi pengguna yang bekerja di lingkungan air-gapped, dengan data proses yang rahasia, atau yang sekadar lebih memilih menghindari layanan cloud.

###### Langkah 1: Instal Ollama

1.  Buka peramban web dan kunjungi **https://ollama.com**.

2.  Klik **Unduh** (*Download*) lalu pilih penginstal untuk sistem operasi Anda (Windows, macOS, atau Linux).

3.  Jalankan penginstal dan ikuti petunjuk di layar. Tidak ada konfigurasi khusus yang diperlukan selama instalasi.

4.  Setelah terpasang, Ollama berjalan sebagai layanan latar belakang secara otomatis. Ollama mendengarkan pada **http://localhost:11434** secara default.

Untuk memverifikasi bahwa Ollama berjalan, buka terminal (Command Prompt atau PowerShell di Windows) lalu jalankan:

    ollama list

Jika Ollama berjalan dengan benar, perintah ini akan menampilkan model yang sudah Anda unduh (daftarnya mungkin kosong pada instalasi baru).

###### Langkah 2: Unduh Model

Ollama memerlukan setidaknya satu model yang diunduh sebelum dapat memproses permintaan. Asisten DWSIM bekerja dengan model apa pun yang mendukung pemanggilan alat (pemanggilan fungsi). Model yang direkomendasikan beserta kebutuhan perangkat kerasnya tercantum di bawah.

Untuk mengunduh model, buka terminal lalu jalankan:

    ollama pull <model-name>

Sebagai contoh:

    ollama pull qwen3.5:4b

Pengunduhan dapat memakan waktu beberapa menit, bergantung pada koneksi internet dan ukuran model.

###### Model yang Direkomendasikan

Model berikut didukung secara resmi dan diuji dengan Asisten DWSIM. Model yang mendukung akselerasi GPU akan berjalan jauh lebih cepat ketika GPU NVIDIA atau AMD yang kompatibel tersedia.



<a id="tab:ollama-models"></a>



| **Model** | **Ukuran** | **Min. RAM** | **Min. VRAM** | **Catatan** |
|:---|:--:|:--:|:--:|:---|
| `qwen3.5:0.8b` | $\sim$<!-- -->500 MB | 2 GB | 1 GB (opsional) | Sangat ringan; berjalan pada perangkat keras apa pun, termasuk laptop lama |
| `qwen3:1.7b` | $\sim$<!-- -->1.1 GB | 4 GB | 2 GB (opsional) | Qwen3 ringan dengan pemanggilan alat bawaan |
| `qwen3.5:2b` | $\sim$<!-- -->1.5 GB | 4 GB | 2 GB (opsional) | Ringan dan cepat pada CPU |
| `ministral-3:3b` | $\sim$<!-- -->2 GB | 4 GB | 2 GB (opsional) | Mistral ringkas, cepat |
| `qwen3.5:4b` | $\sim$<!-- -->2.3 GB | 8 GB | 4 GB (opsional) | **Bawaan**: berjalan baik hanya dengan CPU; keseimbangan yang baik untuk sebagian besar pengguna |
| `qwen3:4b` | $\sim$<!-- -->2.6 GB | 8 GB | 4 GB (opsional) | Pemanggilan alat bawaan, 4 miliar parameter |
| `mistral:7b` | $\sim$<!-- -->4 GB | 8 GB | 6 GB (opsional) | Model serbaguna yang solid |
| `qwen3:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opsional) | Qwen3 serbaguna, kualitas baik |
| `qwen3.5:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opsional) | Keseimbangan kecepatan/kualitas yang baik |
| `llama3.1:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opsional) | Llama 3.1 untuk penggunaan umum |
| `qwen3:14b` | $\sim$<!-- -->9 GB | 16 GB | 10 GB (wajib) | Kualitas tinggi; memerlukan GPU khusus |
| `qwen3:32b` | $\sim$<!-- -->20 GB | 32 GB | 20 GB (wajib) | Kualitas sangat baik; memerlukan GPU yang kuat |

Tabel 1: Model Ollama yang Direkomendasikan untuk Asisten DWSIM



**Catatan:** Model yang ditandai “GPU opsional” dapat berjalan hanya dengan CPU dan RAM sistem, tetapi akan merespons lebih lambat. Model yang ditandai “GPU wajib” akan sangat lambat dan tidak praktis tanpa GPU yang kompatibel.

Jika Anda tidak yakin model mana yang harus dipilih, `qwen3.5:4b` adalah titik awal yang baik untuk sebagian besar komputer. Pengguna dengan GPU NVIDIA khusus dan VRAM 8 GB atau lebih akan mendapatkan kinerja yang jauh lebih baik dengan `qwen3:8b` atau `qwen3.5:8b` .

###### Langkah 3: Konfigurasi Asisten DWSIM

Setelah Ollama terpasang dan model telah diunduh:

1.  Buka DWSIM dan jalankan Asisten AI (melalui menu **Alat** atau tombol bilah alat asisten).

2.  Buka panel **Pengaturan** di dalam jendela Asisten.

3.  Buka tab **Umum**.

4.  Pada **Backend Aktif**, pilih **Lokal (Ollama)**.

5.  Pemilih model akan terisi secara otomatis dengan semua model yang Anda pasang. Pilih model yang Anda unduh pada Langkah 2.

6.  Klik **Simpan Pengaturan**.

Asisten sekarang akan menggunakan instalasi Ollama lokal Anda untuk semua permintaan AI.

###### Mengubah Port Ollama {#mengubah-port-ollama-.unnumbered}

Jika Anda mengonfigurasi Ollama agar berjalan pada port selain default 11434 (misalnya untuk menghindari konflik dengan perangkat lunak lain), Anda dapat memperbarui port pada tab Ollama di panel Pengaturan. Masukkan nomor port kustom pada kolom **Port Ollama** lalu klik **Simpan Pengaturan**.

###### Pengelolaan Model dari Dalam DWSIM

Tab **Ollama** pada panel Pengaturan menyertakan pengelola model bawaan yang memungkinkan Anda mengunduh, memasang, dan menghapus model tanpa meninggalkan DWSIM. Pengelola menampilkan semua model yang didukung beserta ukuran unduhan, kebutuhan memori, dan apakah model tersebut sudah terpasang. Pengelola juga mendeteksi VRAM GPU Anda yang tersedia secara otomatis dan menyorot model mana yang kompatibel dengan perangkat keras Anda. Untuk memasang model, cukup klik tombol Pasang di samping namanya; untuk menghapus model dan membebaskan ruang disk, klik Hapus.

###### Pemecahan Masalah

###### Asisten menampilkan “Server tidak berjalan” atau tidak dapat terhubung. {#asisten-menampilkan-server-tidak-berjalan-atau-tidak-dapat-terhubung.-.unnumbered}

Verifikasi bahwa Ollama berjalan dengan membuka terminal lalu menjalankan `ollama list` . Jika perintah tidak dikenali, pasang ulang Ollama. Jika perintah berfungsi tetapi DWSIM masih tidak dapat terhubung, periksa apakah firewall atau perangkat lunak antivirus tidak memblokir port 11434.

###### Model merespons sangat lambat. {#model-merespons-sangat-lambat.-.unnumbered}

Hal ini normal ketika berjalan hanya dengan CPU. Pertimbangkan untuk mengunduh model yang lebih kecil seperti `qwen3.5:0.8b` atau `qwen3.5:2b` , atau tingkatkan ke komputer dengan GPU yang kompatibel.

###### Tidak ada model yang muncul di pemilih model. {#tidak-ada-model-yang-muncul-di-pemilih-model.-.unnumbered}

Setidaknya satu model harus diunduh melalui\
`ollama pull <model-name>`\
sebelum muncul di DWSIM. Pengelola model pada tab pengaturan Ollama juga dapat digunakan untuk memasang model secara langsung.

###### Saya mendapatkan galat bahwa pemanggilan alat tidak didukung. {#saya-mendapatkan-galat-bahwa-pemanggilan-alat-tidak-didukung.-.unnumbered}

Sebagian kecil model Ollama tidak mendukung fitur pemanggilan alat yang diperlukan oleh Asisten DWSIM. Gunakan salah satu model yang tercantum pada tabel di atas, yang semuanya telah diverifikasi mendukung kemampuan ini.

##### Menyiapkan LM Studio untuk AI Lokal

LM Studio adalah aplikasi desktop gratis untuk menjalankan LLM lokal dengan antarmuka grafis. Untuk menggunakannya dengan Asisten DWSIM:

1.  Unduh dan pasang LM Studio dari **https://lmstudio.ai**.

2.  Buka LM Studio, unduh model dari katalog bawaannya, lalu muat.

3.  Pastikan server lokal berjalan (LM Studio memulainya secara otomatis pada port 1234).

4.  Di Asisten DWSIM, buka **Pengaturan → LM Studio**, verifikasi port, pilih model yang dimuat, lalu klik **Simpan**.

5.  Atur backend aktif ke **LM Studio** pada tab Umum.

Tab LM Studio menyertakan pengelola model yang dapat mencantumkan model yang tersedia, mengunduh model baru, serta memuat/membongkar model langsung dari dalam DWSIM.

##### Menyiapkan llama.cpp (llama-server) untuk AI Lokal {#menyiapkan-llama.cpp-llama-server-untuk-ai-lokal}

llama.cpp adalah mesin inferensi C/C++ berkinerja tinggi yang menjalankan model berformat GGUF. Asisten DWSIM menawarkan dua cara untuk menggunakannya:

###### Opsi A: Server Tertanam (Direkomendasikan)

Asisten dapat mengunduh biner llama-server dan model yang direkomendasikan secara otomatis, lalu mengelola proses server secara internal:

1.  Buka **Pengaturan → llama.cpp**.

2.  Pada bagian **Server Tertanam**, klik **Unduh llama-server** jika biner belum ada. Versi yang tepat untuk sistem operasi Anda (Windows, Linux, atau macOS) dan arsitektur GPU dipilih secara otomatis.

3.  Klik **Unduh Model yang Direkomendasikan** untuk mengambil model GGUF ringkas dari Hugging Face.

4.  Pilih model yang diunduh lalu klik **Mulai Server**.

5.  Atur backend aktif ke **llama.cpp** pada tab Umum.

Pengaturan lanjutan (lapisan GPU, ukuran konteks, port) dapat disesuaikan pada bagian yang dapat diperluas sebelum memulai server.

###### Opsi B: Server Eksternal

Jika Anda sudah memiliki instance llama-server atau llamafile yang berjalan secara eksternal:

1.  Jalankan llama-server dengan flag`--jinja` (diperlukan untuk pemanggilan alat).

2.  Pada **Pengaturan → llama.cpp**, atur port (default 8080) dan direktori GGUF.

3.  Pilih model aktif lalu klik **Simpan**.

Tab llama.cpp juga menyertakan katalog model GGUF untuk mengunduh model dari Hugging Face langsung ke direktori model yang dikonfigurasi.

#### Interaksi dengan Diagram Alir

Asisten memiliki akses baca-tulis langsung ke simulasi yang aktif. Asisten dapat mengambil ringkasan lengkap semua objek pada diagram alir, menanyakan properti aliran dan operasi unit individual, mengubah suhu, tekanan, laju alir molar, dan komposisi, menambahkan senyawa kimia ke aliran material, serta menjalankan solver DWSIM, semuanya sebagai bagian dari percakapan bahasa alami. Hasil dan perubahan langsung tercermin pada diagram alir yang terbuka. Ketika pengguna mengajukan pertanyaan tentang kinerja proses (seperti konversi, perolehan, kemurnian, atau neraca energi), Asisten menanyakan data diagram alir secara langsung dan tidak mengandalkan pengetahuan umum, sehingga jawaban selalu didasarkan pada keadaan simulasi saat ini.

#### Pembuatan Laporan

Asisten dapat mengekspor laporan proses profesional dalam format teks biasa (TXT), PDF, dan Microsoft Word (DOCX). Laporan mencakup inventaris lengkap semua aliran material (suhu, tekanan, laju alir molar dan massa, komposisi, entalpi, entropi, dan fraksi uap), semua parameter operasi unit dan data ukuran, indikator kinerja proses, perkiraan konsumsi energi, saran optimasi, serta bagian estimasi biaya yang mencakup belanja modal (CAPEX), belanja operasi (OPEX), dan biaya tahunan total (TAC). Tangkapan layar PNG dari diagram alir proses (PFD) pada diagram alir juga dapat diekspor secara langsung.

#### Integrasi Data Pabrik

Asisten secara opsional terintegrasi dengan OSIsoft/AVEVA PI Data Archive dan server OPC UA, sehingga pengguna dapat menanyakan data pabrik waktu nyata dan historis sebagai bagian dari alur kerja simulasi. Integrasi PI mendukung pencarian tag, snapshot waktu nyata, data deret waktu terarsip dan terinterpolasi, serta ringkasan statistik (rata-rata, minimum, maksimum, deviasi standar). Integrasi OPC UA mendukung penelusuran node, pembacaan nilai waktu nyata, pengambilan data historis, dan pencarian node rekursif. Integrasi ini hanya diaktifkan ketika pengguna secara eksplisit menyebut PI atau OPC UA dalam permintaannya; integrasi ini tidak mengganggu kueri simulasi biasa.

#### Konfigurasi dan Pengaturan

Semua pengaturan dapat diakses melalui panel pengaturan bawaan, yang diatur dalam sepuluh tab:

- **Umum**: backend aktif, bahasa, dan pemilihan model.

- **Ollama**: port, model, dan pengelola model bawaan (unduh / pasang / hapus).

- **LM Studio**: port, model aktif, dan pengelola model (unduh, muat/bongkar).

- **llama.cpp**: server tertanam (pengunduhan otomatis biner dan model yang direkomendasikan), port, model aktif, direktori GGUF, dan katalog model untuk diunduh dari Hugging Face.

- **API Cloud**: kunci API untuk OpenAI, Anthropic Claude, Google Gemini, AWS Bedrock, dan endpoint kustom.

- **Lisensi**: kredensial DWSIM Premium Supporter untuk membuka Azure GPT dan Mode Desain Diagram Alir.

- **PI SDK**: nama host server PI Data Archive dan kredensial Windows.

- **OPC UA**: URL server OPC UA, kredensial, dan kebijakan keamanan.

- **Sertifikat**: bundel CA dan sertifikat klien untuk lingkungan korporat dengan CA internal.

- **Lanjutan**: estimasi token, pemformatan laporan, berbagi data, eksekusi skrip, pemadatan prompt, dan Mode Hanya-Lokal (firewall privasi).

Backend dan model aktif dapat diubah kapan saja. Antarmuka tersedia dalam dua belas bahasa: Inggris, Portugis (pt-BR), Spanyol, Tionghoa, Prancis, Jerman, Rusia, Arab, Hindi, Jepang, Korea, dan Italia.

#### Ekstensi Alat MCP

Pengguna tingkat lanjut dapat memperluas kemampuan Asisten dengan menghubungkan alat eksternal melalui Model Context Protocol (MCP), standar terbuka yang sama dengan yang digunakan Claude Desktop. Dengan mengedit berkas konfigurasi mcp_servers.json, pengguna dapat menghubungkan Asisten ke server mana pun yang kompatibel dengan MCP (seperti konektor basis data, alat pencarian web, akses sistem berkas, atau perkakas internal kustom), dan alat tersebut otomatis tersedia bagi LLM selama percakapan.

#### Backend AWS Bedrock

AWS Bedrock didukung sebagai backend streaming penuh melalui Converse API. Hal ini memungkinkan Asisten menggunakan model apa pun yang tersedia di Bedrock, termasuk Claude (Anthropic), Nova (Amazon), Llama (Meta), dan Mistral, tanpa menjalankan infrastruktur lokal. Autentikasi menggunakan kredensial AWS standar: Access Key ID dan Secret Access Key yang dimasukkan pada tab API Cloud, atau rantai kredensial default (peran IAM pada EC2, peran tugas ECS, atau variabel lingkungan). Wilayah AWS secara default adalah**us-east-1** tetapi dapat dikonfigurasi pada pengaturan. Bedrock merupakan pilihan yang baik bagi tim perusahaan yang sudah memiliki akun AWS dan ingin menghindari pengelolaan kunci API untuk masing-masing penyedia.

#### Backend Google Gemini

Asisten mendukung model Google Gemini melalui endpoint yang kompatibel dengan OpenAI. Tiga tingkat model tersedia:**gemini-3-pro** (paling cerdas, terbaik untuk penalaran kompleks),**gemini-3-flash** (cepat dan efisien, default), dan**gemini-3-flash-lite** (tercepat dan berbiaya terendah). Untuk menggunakan Gemini, masukkan kunci API Google AI pada tab API Cloud lalu pilih model yang diinginkan.

#### Basis Pengetahuan (RAG)

Asisten menyertakan sistem Retrieval-Augmented Generation (RAG) bawaan yang mencari basis pengetahuan lokal sebelum menjawab pertanyaan yang memerlukan data spesifik domain. Dokumen disimpan di direktori`knowledge/` di samping berkas eksekusi server (atau di pohon sumber ketika dijalankan dari sumber). Basis pengetahuan dikirim bersama materi referensi siap pakai yang mencakup properti fisika dan kimia senyawa, aturan penentuan ukuran peralatan, korelasi termodinamika, batas keselamatan, dan cuplikan skrip IronPython.

Ketika pengguna mengajukan pertanyaan faktual tentang data proses, Asisten secara otomatis memanggil alat`dwsim_search_knowledge`, yang melakukan pencarian berperingkat BM25 pada semua berkas`.md` dan`.txt` di direktori pengetahuan dan mengembalikan bagian yang paling relevan. Hal ini memastikan bahwa jawaban didasarkan pada data referensi terkurasi dan tidak hanya mengandalkan data pelatihan LLM. Pengguna dapat memperluas basis pengetahuan dengan menambahkan berkas Markdown atau teks biasa milik mereka ke folder`knowledge/`; Asisten mengindeksnya secara otomatis saat startup.

#### Lampiran Berkas

Antarmuka obrolan mendukung lampiran berkas. Pengguna dapat melampirkan gambar, dokumen, atau berkas lain pada pesan mereka dengan mengeklik tombol lampiran di area masukan pesan. Berkas terlampir ditampilkan sebagai chip yang menunjukkan nama dan ukuran berkas, dan isinya disertakan dalam permintaan LLM sehingga Asisten dapat merujuknya dalam responsnya. Fitur estimasi token (lihat Pengaturan Lanjutan (*Advanced Settings*)) memperhitungkan ukuran lampiran saat menghitung total biaya permintaan.

#### Pengelolaan Sertifikat SSL / TLS {#pengelolaan-sertifikat-ssl-tls}

Untuk organisasi yang menggunakan proxy korporat, otoritas sertifikat internal, atau autentikasi TLS timbal balik (mTLS), Asisten menyediakan tab**Sertifikat** khusus pada panel pengaturan. Tiga kolom tersedia:

- **Bundel CA** (`.pem` /`.crt`): jalur ke berkas PEM yang berisi sertifikat CA tepercaya. Diperlukan ketika jaringan menggunakan proxy korporat atau CA internal.

- **Sertifikat Klien** (`.pem` /`.crt`): jalur ke berkas PEM dengan sertifikat klien. Diperlukan oleh server yang menerapkan TLS timbal balik.

- **Kunci Privat Klien** (`.pem` /`.key`): jalur ke kunci privat untuk sertifikat klien. Dapat dihilangkan jika kunci tertanam dalam berkas sertifikat klien.

Setiap kolom memiliki tombol**Telusuri** (*Browse*) yang membuka dialog pemilih berkas bawaan. Setelah disimpan, semua koneksi server MCP (transport SSE dan HTTP) dan panggilan API keluar dikonfigurasi ulang secara otomatis dengan sertifikat baru. Variabel lingkungan`SSL_CERT_FILE`,`REQUESTS_CA_BUNDLE`, dan`NODE_EXTRA_CA_CERTS` juga diatur, sehingga setiap proses anak mewarisi konfigurasi sertifikat. Tombol**Uji Sertifikat** memvalidasi bahwa berkas yang dikonfigurasi dapat dimuat dengan benar.

#### Mode Desain Diagram Alir

Mode Desain Diagram Alir adalah mode operasi khusus tempat Asisten dapat membuat, mengubah, dan mengoptimalkan diagram alir proses lengkap dari awal melalui instruksi bahasa alami. Mode ini diaktifkan secara otomatis ketika pengguna meminta Asisten untuk merancang, membuat, membangun, atau mengoptimalkan diagram alir baru, asalkan lisensi DWSIM Premium Supporter yang valid aktif. Dalam mode ini, Asisten memiliki akses ke alat tambahan:`dwsim_build_flowsheet` (untuk menambahkan dan menghubungkan operasi unit),`dwsim_clear_flowsheet` (untuk mengatur ulang simulasi),`dwsim_add_section` (untuk mengatur PFD menjadi bagian-bagian pabrik yang logis), dan`dwsim_solve_and_score` (untuk menyelesaikan diagram alir dan mengevaluasi kinerja ekonominya dengan estimasi CAPEX dan OPEX menggunakan korelasi biaya CEPCI). Asisten bekerja secara iteratif, membangun dan menyetel diagram alir secara bertahap, menyelesaikannya setelah setiap perubahan, dan menyesuaikan parameter untuk memenuhi target desain yang ditentukan.

#### Pengaturan Lanjutan

Tab**Lanjutan** (*Advanced*) pada panel pengaturan memberikan kendali yang terperinci atas perilaku Asisten melalui enam sakelar:

- **Konfirmasi sebelum mengirim**: jika diaktifkan, dialog yang menampilkan perkiraan jumlah token dan rincian biaya muncul sebelum setiap pesan dikirim ke LLM, sehingga pengguna dapat meninjau atau membatalkan permintaan.

- **Normalkan pemformatan respons AI**: menghapus tag`<think>` (yang dihasilkan oleh penalaran chain-of-thought pada beberapa model) dan menstandarkan butir dan judul pada laporan yang diekspor. Aktif secara default.

- **Bagikan data percakapan anonim**: sakelar opt-in yang mengirim log percakapan anonim ke instance Supabase tim pengembang untuk membantu meningkatkan Asisten. Nonaktif secara default.

- **Aktifkan eksekusi skrip IronPython**: memungkinkan Asisten menjalankan skrip IronPython sembarang di dalam DWSIM melalui alat`generic_script`. Nonaktif secara default demi keamanan. Sebaiknya hanya diaktifkan ketika pengguna memercayai prompt yang dikirimkan.

- **Prompt ringkas**: memperkecil deskripsi alat, memotong hasil alat yang terlalu besar, dan merangkum giliran percakapan yang lebih lama sehingga permintaan tetap berada dalam batas token per panggilan. Aktif secara default. Menonaktifkan sakelar ini mengirim seluruh konteks tanpa kompresi, yang dapat melebihi jendela konteks model pada percakapan yang panjang.

- **Mode Hanya-Lokal (firewall privasi)**: jika diaktifkan, memblokir semua komunikasi internet keluar pada lapisan aplikasi. Hanya backend lokal (Ollama, LM Studio, llama.cpp) yang diizinkan. Telemetri Supabase ditekan, verifikasi lisensi dilewati, dan panggilan API cloud ditolak. Lencana perisai muncul di bilah sesi untuk menunjukkan bahwa mode ini aktif. Ini adalah jaminan privasi terkuat yang ditawarkan Asisten: tidak ada data yang pernah meninggalkan mesin pengguna. Ideal untuk lingkungan air-gapped, proses sensitif, atau pengguna yang menginginkan kendali penuh atas aliran data. Nonaktif secara default.

#### Riwayat Obrolan dan Pencatatan Log

Asisten mencatat semua percakapan secara lokal dalam format JSONL di bawah direktori`logs/`. Dua berkas dipelihara:`conversations.jsonl` (merekam setiap pesan pengguna, respons asisten, dan pasangan panggilan/hasil alat) dan`feedback.jsonl` (merekam peringkat umpan balik apa pun yang dikirim pengguna pada respons individual). Pencatatan lokal selalu aktif dan berfungsi sepenuhnya secara luring. Ketika sakelar berbagi data pada tab Lanjutan diaktifkan, log juga disinkronkan ke basis data cloud Supabase; ini bersifat opt-in dan nonaktif secara default.

