# Senyawa dan Profil

Senyawa menemukan profilnya dalam basis data melalui nomor CAS atau namanya. Setiap senyawa dalam simulasi memerlukan profil. Jika ada yang tidak memilikinya, perhitungan berhenti dengan pesan yang menyebutkan nama senyawa tersebut; hapus senyawa itu dari simulasi atau gunakan paket properti lain.

Senyawa juga dapat membawa profilnya sendiri, yang diutamakan daripada basis data. Profil dibuat dari file keluaran GAMESS yang dibuat seperti yang dibuat LVPP (petunjuknya ada di repositori basis data) dan disimpan pada senyawa melalui skrip:

    DWSIM.Extensions.PropertyPackages.CosmoSac.SigmaProfileDatabase
        .ImportGamessOutput(compound, path)

