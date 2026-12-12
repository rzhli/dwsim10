# Analisis Aliran Kedelai

Utilitas ini berada pada menu Utilitas. Utilitas bekerja pada komposisi keseluruhan suatu aliran dan melaporkan:

- **Komposisi** (*Composition*): kelembapan, minyak (trigliserida, asam lemak bebas, fosfatida, sterol, tokoferol, dan skualena), heksana dalam ppm, protein (N $\times$ 6.25), karbohidrat terlarut, serat, abu, minyak dalam miscella (minyak terhadap minyak dan heksana), sabun, dan bahan kimia pemurnian;

- **Bungkil basis kering:** protein, minyak, serat, dan abu tanpa air dan heksana;

- **Kualitas minyak:** asam lemak bebas sebagai asam oleat, bilangan asam, iodin, dan penyabunan, bahan tak tersabunkan, tokoferol, sterol, dan skualena dalam mg/kg minyak, fosfor dalam mg/kg minyak, fosfatida, sabun, dan profil asam lemak.

Bilangan iodin dan penyabunan berasal dari asam lemak minyak, dan skualena, sterol, dan fosfatida menambahkan ikatan rangkapnya ke bilangan iodin seperti pada titrasi Wijs. Nilai awal minyak mentah memberikan bilangan iodin 131.5 dan bilangan penyabunan 191.2 mg KOH/g, dalam rentang Codex.

Utilitas ini juga menulis aliran dari besaran pabrik. Utilitas memiliki lima jenis aliran: biji atau serpih kedelai, bungkil, miscella, minyak mentah, dan minyak murni. Setiap jenis mengambil profil asam lemak, asam lemak bebas, sterol, tokoferol dengan porsi alfanya, skualena, dan fosfor. Nilai awalnya adalah biji basis desain (13 % kelembapan, 35.5 % protein, 19.5 % minyak), bungkil hipro 48 % protein, miscella penuh 28 % minyak, minyak mentah dengan 0.5 % FFA dan 720 ppm fosfor, dan minyak RBD. Gantilah dengan data pabrik.

Setelah setiap perhitungan, paket menulis properti aliran *Soybean: ...* (kelembapan, minyak, protein, protein basis kering, heksana, minyak dalam miscella, asam lemak bebas, bilangan iodin, fosfor, dan sabun), sehingga adjust, spesifikasi, dan spreadsheet dapat membacanya.

