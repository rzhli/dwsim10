# Affinage et désinfection

Le **Filtre tertiaire** (*Tertiary Filter*) amène les MES à une valeur fixée (moins de 5 mg/L pour un filtre granulaire bien exploité) ainsi que la DCO et le P particulaires, et renvoie les solides capturés dans une part fixée du débit comme eau de lavage à contre-courant. Le **Contact au chlore** (*Chlorine Contact*) donne l’abattement des coliformes par le modèle de Collins-Selleck,


\[
\frac{N}{N_{0}}=\left(\frac{Ct}{b}\right)^{-n}\ \mathrm{for}\ Ct>b,
\]


avec $b=4$ mg min/L et $n=2.8$ par défaut, la dose au point de rupture pour l’ammoniac (7.59 mg $\ce{Cl2}$/mg N) et le bisulfite pour la déchloration. Pour le chlore libre, les mesures de Kesar et Bhatti (2022) donnent $b\approx0.5$ mg min/L, de sorte que $b$ doit être calibré sur la station. La **Désinfection UV** (*UV Disinfection*) tue les coliformes libres selon $e^{-kD}$ avec $k=0.48$ cm$^{2}$/mJ pour l’effluent de boues activées et laisse les coliformes à l’intérieur des particules comme une queue de $0.06\,\mathrm{TSS}^{2.42}$ pour 100 mL ; au-dessus de 30 mg/L de MES, il avertit que les UV basse pression perdent en efficacité.

