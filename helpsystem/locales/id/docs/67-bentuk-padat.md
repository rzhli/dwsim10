# Bentuk Padat

Senyawa yang mengkristal dalam lebih dari satu bentuk (polimorf) dapat membawa daftar bentuknya. Daftar tersebut dimasukkan pada editor senyawa, pada grup padatan, pada kolom **Bentuk padatan (polimorf)** (*Solid forms (polymorphs)*). Setiap bentuk ditulis sebagai namanya, titik leleh dalam K, entalpi peleburan dalam kJ/mol, dan, secara opsional, perubahan kapasitas panas pada peleburan dalam J/(mol.K) dan densitas dalam kg/m<sup>3</sup>, dipisahkan dengan titik koma, dengan garis vertikal di antara bentuk-bentuk:

    Form I; 441.75; 28.1 | Form II; 429.55; 27.6

Daftar itu sendiri tidak mengubah perhitungan apa pun. Kolom **Solid form in use**, tepat di bawahnya, mengambil nama salah satu bentuk dan menyalin datanya ke titik leleh, entalpi peleburan, dan perubahan kapasitas panas senyawa, yang kemudian digunakan oleh setiap perhitungan padat-cair dalam simulasi: flash dengan padatan, Crystallizer, dan alat ini.

Setiap bentuk memiliki ruas kanannya sendiri pada persamaan [1 (Cara Kelarutan Dihitung)](61-cara-kelarutan-dihitung.md#eq:solscreen_sle). Pada temperatur tertentu, bentuk dengan nilai terendah adalah bentuk yang stabil, dan juga yang paling sulit larut; bentuk metastabil melarut lebih banyak. Dua bentuk bersifat monotropik jika bentuk yang sama stabil sampai titik lelehnya, dan enantiotropik jika bentuk yang stabil berubah pada temperatur transisi di bawah kedua titik leleh.

Dengan nama pada **Bentuk padat zat terlarut** (*Solid form of the solute*), studi dihitung untuk bentuk tersebut, apa pun bentuk yang sedang digunakan senyawa. Jika zat terlarut memiliki beberapa bentuk, tab Messages menampilkan bentuk yang stabil pada temperatur dingin, berapa kali lebih larut bentuk lainnya di sana, dan untuk setiap pasangan apakah monotropik atau enantiotropik, beserta temperatur transisinya. Crystallizer memiliki pilihan yang sama pada kolom **Crystal Form**.

Perbandingan antarbentuk hanya bertumpu pada data peleburannya. Galat kecil pada entalpi peleburan menggeser temperatur transisi sampai puluhan kelvin, sehingga transisi yang dihitung di sini merupakan indikasi yang perlu dikonfirmasi melalui percobaan. Bentuk yang sedang digunakan tidak beralih dengan sendirinya ketika temperatur melewati suatu transisi.

