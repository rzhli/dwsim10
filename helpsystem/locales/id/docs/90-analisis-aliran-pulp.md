# Analisis Aliran Pulp

**Utilitas \> Analisis Aliran Pulp** (*Utilities \> Pulp Stream Analysis*) mencantumkan aliran flowsheet yang menggunakan paket Kraft Liquors dan menampilkan, untuk masing-masing:

- **kelembapan**, **konsistensi** (padatan kayu dan pulp), dan **padatan kapur**;

- **padatan kering** lindi dan densitasnya;

- **alkali** dalam g/L sebagai $\ce{Na2O}$: TTA (NaOH + $\ce{Na2S}$ + $\ce{Na2CO3}$), AA (NaOH + $\ce{Na2S}$), EA (NaOH + $\ce{Na2S}$/2), dan setiap garam;

- **sulfiditas** pada AA dan pada TTA, **kaustisitas** NaOH/(NaOH + $\ce{Na2CO3}$), dan **reduksi** $\ce{Na2S}$/($\ce{Na2S}$ + $\ce{Na2SO4}$);

- senyawa organik dan **nilai kalor atas** padatan kering;

- titik didih dan kenaikan titik didih pada tekanan aliran;

- komposisi padatan kayu atau pulp dan **bilangan kappa** dari ligninnya (0.15 % lignin per satuan kappa).

Jendela yang sama menulis lima jenis aliran dari besaran pabrik: serpih kayu, suspensi pulp, lindi putih, lindi hijau, dan lindi hitam. Nilai awal berasal dari data yang dipublikasikan (serpih eukaliptus dan pinus, brown stock, lindi putih dan hijau dari Sanchez \[20\], lindi hitam lemah dan kuat dari Persson dan Energiforsk \[22\]), dan jendela meminta pengguna untuk menggantinya dengan data pabrik. Paket juga menulis besaran ini ke aliran sebagai properti bernama *Pulp: ...*, yang dapat dibaca oleh adjust, spesifikasi, dan spreadsheet.

