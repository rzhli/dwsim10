# Kelarutan Terukur

Kelarutan terukur diketik satu per baris, sebagai pelarut, temperatur dalam satuan flowsheet, dan fraksi mol zat terlarut dalam larutan jenuh, dipisahkan dengan titik koma:

    Ethanol; 25; 0.024
    Ethanol; 40; 0.050
    Toluene; 25; 0.29

Pemisah desimal adalah pemisah desimal sistem operasi. Pelarut harus berupa senyawa dalam simulasi, dengan nama seperti yang ditampilkan flowsheet. Titik-titik tersebut muncul sebagai penanda pada grafik kurva kelarutan, dengan warna kurva pelarutnya, dan pada tab Measured.

Koefisien aktivitas suatu titik terukur adalah koefisien yang disiratkan oleh data peleburan untuknya, yaitu ruas kanan persamaan [1 (Cara Kelarutan Dihitung)](61-cara-kelarutan-dihitung.md#eq:solscreen_sle) dibagi dengan fraksi mol terukur. Membandingkannya dengan koefisien model menunjukkan apakah suatu deviasi berasal dari parameter interaksi. Jika keduanya sesuai dan kelarutan masih berbeda dari sumber lain, data peleburan adalah tempat untuk memeriksa.

