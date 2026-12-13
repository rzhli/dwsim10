# Paket Persamaan Keadaan Lanjutan

Paket persamaan keadaan lanjutan (Patel-Teja, Schmidt-Wenzel, PC-SAFT, PC-SAFT Sederhana, SAFT-VR Mie, SAFT-VRQ Mie, dan varian Cubic-Plus-Association PR-CPA dan SRK-CPA) mengekspos turunan analitik logaritma koefisien fugasitas terhadap temperatur dan bilangan mol secara langsung dari formulasi energi Helmholtz residualnya, yang didiferensialkan pada tekanan tetap dan, untuk turunan terhadap komposisi, pada temperatur dan tekanan tetap. Turunan ini dihubungkan ke antarmuka turunan nilai K yang sama dengan paket asli, sehingga solver flash dan kolom menggunakannya secara otomatis. Persamaan acuan multiparameter adalah model komponen murni, sehingga turunan terhadap komposisi tidak berlaku untuknya.

