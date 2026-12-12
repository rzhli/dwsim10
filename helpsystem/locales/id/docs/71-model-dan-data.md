# Model dan Data

Modelnya adalah COSMO-SAC \[1\] dengan parametrisasi GMHB1808 dari Virtual Laboratory for Properties Prediction milik UFRGS (LVPP) \[2\]. Permukaan setiap molekul dibagi menjadi segmen-segmen. Dua segmen yang bersentuhan memiliki energi yang tumbuh dengan ketidakcocokan densitas muatannya $\sigma_{m}$ dan $\sigma_{n}$,



\[
\Delta W_{mn}=\frac{f_{pol}\,\alpha}{2}\left(\sigma_{m}+\sigma_{n}\right)^{2}+c_{HB}\,\max\left(0,\sigma_{acc}-\sigma_{HB}\right)\min\left(0,\sigma_{don}+\sigma_{HB}\right)
\]


dengan suku kedua ditambahkan jika satu segmen termasuk donor ikatan hidrogen dan yang lain akseptor. Donor adalah atom hidrogen yang terikat pada oksigen, dengan satu kelas untuk air dan kelas lain untuk senyawa lainnya. Akseptor adalah atom oksigen, nitrogen, dan fluor, dalam empat kelas: air, atom yang terikat pada hidrogen, atom yang terikat pada satu atom (seperti pada keton dan nitril), dan atom yang terikat pada dua atom atau lebih (seperti pada eter, ester, dan amina tersier). Setiap pasangan kelas memiliki konstanta $c_{HB}$ sendiri. Koefisien aktivitas suatu senyawa adalah jumlah, atas segmen-segmennya, dari selisih antara koefisien aktivitas segmen dalam campuran dan dalam senyawa murni, ditambah suku Flory-Huggins yang dibangun dari volume molekul.

Profil sigma adalah profil dari basis data profil sigma LVPP, rilis 20.06, yang dihitung dengan GAMESS pada tingkat HF/TZVP \[2\]. Basis data ini didistribusikan di bawah Lisensi MIT dan memuat 1,755 molekul, di antaranya pelarut umum, air, gas ringan, ibuprofen, dan parasetamol.

Fasa uap, entalpi, dan properti lainnya dihitung seperti pada paket koefisien aktivitas lainnya. Entalpi ekses berasal dari turunan koefisien aktivitas terhadap temperatur.

