# Kalsiner

Kalsiner adalah prakalsiner beserta siklonnya. Meal dari prapemanas terkalsinasi dalam gas kiln dan udara tersier, tempat bahan bakar kalsiner terbakar.

**Spesifikasi (*Specification*):** pengguna menetapkan derajat kalsinasi meal panas, yaitu bagian kalsiumnya yang bukan karbonat lagi (94 % secara bawaan). Blok mengalsinasi apa yang masih dibawa oleh meal dan debu hingga derajat tersebut. Sebagian karbonat yang masuk akan melampauinya, karena debu yang naik dari siklon kalsiner membawa kapur kembali ke dalam meal. Karbonat lain dan kaolinit terdekomposisi, dan bagian silika bebas yang ditetapkan dapat membentuk belit.

**Neraca panas:** pada mode bawaan, blok menuliskan laju bahan bakar yang menjaga temperatur keluaran (neraca panas linear terhadap laju bahan bakar pada reaksi tetap); pada mode lain, blok mengambil laju bahan bakar dan mencari temperaturnya. Jika udara yang meninggalkan bahan bakar kekurangan oksigen kurang dari setengah kebutuhannya, blok tetap menuliskan keluarannya, memberi peringatan pada diagram alir, dan melaporkan kekurangannya, sehingga recycle dapat melewati keadaan kekurangan; kekurangan yang lebih besar menghentikannya.

