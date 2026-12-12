# Membangun Pabrik

Kasus *Corn-only dry-grind ethanol plant* dari Pustaka Kasus menggiling 143 t/jam jagung (1.2 Mt per tahun), ukuran pabrik hanya-jagung Brasil yang membakar serpih eukaliptus:

- jagung dibuat bubur dengan air masak dan backset sampai 32 % padatan, dilikuifikasi sampai DE 15, dan difermentasi dalam batch 60 jam;

- kolom beer men-strip beer dengan uap hidup, dan rectifier serta saringan molekuler menghasilkan etanol anhidrat;

- saringan paddle mengeluarkan serat dari whole stillage, dekanter memisahkan sisanya menjadi protein cake dan thin stillage \[9\], 30 % thin stillage kembali sebagai backset, dan sisanya diuapkan menjadi sirup, yang dari situ sentrifus mengambil minyak jagung;

- satu pengering menghasilkan DDG protein tinggi dari cake, dan pengering lainnya mengeringkan serat bersama sirup menjadi produk serat.







| Besaran | Kasus | Acuan |
|:---|:---|:---|
| Etanol anhidrat, L/t jagung |  | sampai 445 (pabrik Brasil 420 sampai 440) |
| Etanol beer, % v/v cairan |  | \[13\] |
| Minyak jagung, kg/t jagung |  | (formulir RenovaCalc \[20\]) |
| DDG protein tinggi, kg/t dan protein kasar sebagaimana diumpankan | , 42.9 % | \[20\], 42.9 % \[19\] |
| Produk serat, kg/t dan protein kasar sebagaimana diumpankan | , 12.4 % | \[20\], 13.9 % \[19\] |
| Koproduk basis kering, kg/t jagung |  | \[20\] |
| Energi termal, MJ/L etanol |  | untuk pabrik yang mengeringkan seluruh DG-nya \[18\] |
| Serpih eukaliptus pada kelembapan 35 %, kg/t jagung |  | sampai 464 di Brasil |



Tiga hal perlu diperhatikan ketika pabrik dibangun:

- Kolom DWSIM tidak membawa padatan. Ambil padatan tidak mudah menguap di sekitar kolom beer dengan pemisah komponen, panaskan sampai temperatur bottoms, dan gabungkan ke bottoms sebagai whole stillage.

- Rectifier paling baik konvergen dengan umpan berupa cairan, sehingga phlegm dan aliran regenerasi saringan molekuler dikondensasikan. Energi pabrik kemudian harus mengecualikan penguapan yang diulang oleh model: pada pabrik, uap rectifier langsung menuju saringan.

- Jika regenerasi saringan ditutup dengan recycle sementara rectifier memiliki spesifikasi laju alir bottoms, air yang dibawa kembali oleh regenerasi menuju distilat, dan loop menyimpang menjadi etanol terhidrasi basah. Kasus ini menahan regenerasi sebagai umpan pada nilai konvergennya.

