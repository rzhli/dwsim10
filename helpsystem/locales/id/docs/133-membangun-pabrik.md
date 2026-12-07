# Membangun Pabrik

Kasus *Soybean crushing plant with an oil refinery* dari **Pustaka Kasus** (*Case Library*) memproses 3000 t/hari biji menjadi bungkil hipro dan minyak mentah, dan memurnikan 330 t/hari minyak tersebut:

- biji dikeringkan, dikupas, dikondisikan, dan diekstraksi dengan heksana;

- lex melewati Desolventizer-Toaster dan Pengering-Pendingin Bungkil (*Meal Dryer-Cooler*), dan sebagian kulit dicampurkan kembali ke bungkil untuk mempertahankan protein 48 %;

- miscella melewati pra-evaporator yang dipanaskan oleh uap DT, evaporator kedua, dan stripper minyak, dan heksana dikondensasi, didekantasi, dan didaur ulang dengan make-up;

- minyak mentah di-degum dengan air, dan sebagian dinetralkan, diputihkan, dan didesodorisasi.







| Besaran | Kasus | Acuan |
|:---|:--:|:--:|
| Minyak mentah, t/t biji | 0.191 | 0.198 (NOPA \[23\]) |
| Protein, kelembapan, minyak bungkil | 48.0, 11.95, 0.53 % | paling sedikit 48, 12 sampai 12.5, sekitar 0.5 % |
| Heksana dalam minyak mentah | 1448 ppm | 1360 ppm (Paraíso dkk. \[22\]) |
| FFA, fosfor minyak RBD | 0.034 %, 2 ppm | paling banyak 0.05 %, 5 ppm |
| Rendemen RBD terhadap minyak mentah | 0.956 | 0.9645 (NOPA \[23\]) |
| Uap DT, kg/t biji | 122 | 90 sampai 190 (EU BREF \[21\]) |
| Panas penggilingan, MJ/t biji | 772 | 691 (NOPA \[23\]) |
| Penggilingan dan pemurnian, MWh/t minyak | 1.23 | 0.65 sampai 1.65 (EU BREF \[21\]) |



Dua hal perlu diperhatikan ketika pabrik dibangun:

- DWSIM membawa tekanan bejana vakum ke hilir. Pompa pelarut dari dekanter sebelum dipanaskan, dan pompa minyak mentah keluar dari stripper, jika tidak heater dan penetral bekerja di bawah vakum dan mendidihkan heksana atau air pencuci.

- Jika uap diumpankan tepat pada temperatur saturasinya, flash dapat membuatnya menjadi air cair. Umpankan uap sparge dan stripping dalam keadaan sedikit superheat.

