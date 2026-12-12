# Prétraitement industriel

Le **Séparateur huile-eau API** (*API Oil-Water Separator*) dimensionne les canaux selon API 421 (ou évalue une géométrie donnée) : la vitesse ascensionnelle de la goutte de conception,


\[
V_{t}=\frac{g\left(\rho_{w}-\rho_{o}\right)d^{2}}{18\,\mu},
\]


une vitesse horizontale de 15 $V_{t}$ (au plus 15 mm/s), le facteur de turbulence et de court-circuit et la surface. L’huile sort selon une distribution de gouttes log-normale (médiane de 400 $\mu$m par défaut) au-dessus du diamètre de coupure et proportionnellement en dessous.

La **Flottation à air dissous** (*Dissolved Air Flotation*) détermine le débit de recyclage pour un rapport air/solides fixé,


\[
\frac{A}{S}=\frac{1.3\,s_{a}\left(fP-1\right)R}{S_{a}\,Q},
\]


avec la solubilité de l’air $s_{a}$ tirée de la loi de Henry, et élimine les MES, l’huile et la DCO particulaire avec ou sans coagulant. Le **Dosage de réactifs** (*Chemical Dosing*) ajoute du chlorure ferrique, du sulfate ferrique, de l’alun, du sulfate ferreux oxydé ou de la chaux par dose ou par rapport molaire au phosphate ; l’élimination du phosphate suit $1-e^{-k\,MR}$ avec $k=1.96$ pour le fer (98 % à un rapport de 2, US EPA 2010) et 1.30 pour l’aluminium, l’alcalinité diminue de 3 éq par mol de métal, et les précipités vont aux états phosphate métallique et hydroxyde d’ASM2d. La **Neutralisation du pH** (*pH Neutralization*) détermine la dose de NaOH, de chaux, de $\ce{H2SO4}$, de HCl ou de $\ce{CO2}$ pour un pH cible (ou le pH pour une dose) à partir du système des carbonates du courant. Le **Bassin d’égalisation** (*Equalization Tank*) mélange jusqu’à quatre entrées ; son niveau et ses concentrations comptent en mode dynamique.

