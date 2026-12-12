# Cara Kelarutan Dihitung

Fasa padat dianggap sebagai zat terlarut murni. Pada saturasi, aktivitas zat terlarut dalam cairan sama dengan rasio antara fugasitas padatan murni dan cairan murni terdinginkan lanjut (subcooled), yang berasal dari data peleburan:



<a id="eq:solscreen_sle"></a>

\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)\tag{1}
\]


dengan $x_{1}$ adalah fraksi mol zat terlarut dalam larutan jenuh, $\gamma_{1}$ koefisien aktivitasnya, $T_{f}$ titik leleh, $\Delta H_{fus}$ entalpi peleburan pada titik leleh, dan $\Delta C_{p}$ selisih antara kapasitas panas cairan dan padatan pada titik leleh. Suku terakhir dikecualikan jika senyawa tidak memiliki $\Delta C_{p}$.

Dengan paket koefisien aktivitas, alat ini mengambil $\gamma_{1}$ dari model. Dengan persamaan keadaan, alat ini mengambil rasio antara koefisien fugasitas zat terlarut dalam campuran dan koefisien fugasitas zat terlarut cair murni. Karena $\gamma_{1}$ bergantung pada komposisi, persamaan diselesaikan untuk $x_{1}$: alat ini memindai komposisi dari pengenceran tak hingga ke atas dan mempertahankan akar terendah, yaitu larutan jenuh di sisi pelarut, bahkan ketika model memprediksi dua fasa cair.

Dengan $\gamma_{1}=1$, persamaan memberikan kelarutan ideal, yang sama pada setiap pelarut. Alat ini menampilkannya di samping kurva, pada basis fraksi mol, sebagai acuan.

