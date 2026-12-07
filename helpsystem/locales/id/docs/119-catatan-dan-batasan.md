# Catatan dan Batasan

- Uap selalu berupa gas ideal, apa pun pengaturan uap pada paket.

- Jika umpan tanpa $\ce{SO3}$ lebih kuat daripada azeotrop dan mendidih di atas sekitar 250 °C, uapnya lebih kaya $\ce{SO3}$ daripada $\ce{H2SO4}$ itu sendiri. Flash tidak dapat menulis uap tersebut dengan air dan $\ce{H2SO4}$ saja, sehingga satuan $\ce{SO3}$ uap keluar kurang.

- Gas terlarut ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) mengikuti hukum Henry dalam air, tanpa sesuatu yang khusus untuk asam kuat.

- Unggun konverter memodelkan kesetimbangan dengan pendekatan; unggun tidak mengintegrasikan hukum laju sepanjang katalis.

- Basis data DWSIM tidak memiliki data yang dapat digunakan untuk belerang unsur. Kasus ini memberikan belerang yang disematkannya data $\ce{S8}$, sehingga pembakar melepaskan kalor yang diberikan JANAF.

- Catatan basis data Sulfuric acid membawa entalpi pembentukan gas ideal $-$<!-- -->801.14 kJ/mol, sedangkan JANAF memberikan $-$<!-- -->735.13 untuk gas $\ce{H2SO4}$. Paket mengacu entalpinya ke JANAF, sehingga reaktor DWSIM yang membentuk $\ce{H2SO4}$ dengan paket ini mendapatkan kalor reaksi yang meleset 66 kJ/mol; gunakan Menara Asam Kuat untuk absorpsi sebagai gantinya.

