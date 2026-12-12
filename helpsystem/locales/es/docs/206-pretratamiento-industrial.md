# Pretratamiento industrial

El **Separador agua-aceite API** (*API Oil-Water Separator*) diseña los canales según API 421 (o evalúa una geometría dada): la velocidad de ascenso de la gota de diseño,


\[
V_{t}=\frac{g\left(\rho_{w}-\rho_{o}\right)d^{2}}{18\,\mu},
\]


una velocidad horizontal de 15 $V_{t}$ (como máximo 15 mm/s), el factor de turbulencia y de cortocircuito y el área. El aceite sale según una distribución lognormal de gotas (mediana de 400 $\mu$m de forma predeterminada) por encima del diámetro de corte y en proporción por debajo de él.

La **Flotación por aire disuelto** (*Dissolved Air Flotation*) calcula el flujo de recirculación para una relación aire/sólidos fijada,


\[
\frac{A}{S}=\frac{1.3\,s_{a}\left(fP-1\right)R}{S_{a}\,Q},
\]


con la solubilidad del aire $s_{a}$ según la ley de Henry, y elimina TSS, aceite y COD particulada con o sin coagulante. La **Dosificación química** (*Chemical Dosing*) agrega cloruro férrico, sulfato férrico, alumbre, sulfato ferroso oxidado o cal por dosis o por relación molar con el fosfato; la eliminación de fosfato sigue $1-e^{-k\,MR}$ con $k=1.96$ para el hierro (98 % a una relación de 2, US EPA 2010) y 1.30 para el aluminio, la alcalinidad baja 3 eq por mol de metal, y los precipitados van a los estados de fosfato metálico e hidróxido metálico de ASM2d. La **Neutralización de pH** (*pH Neutralization*) calcula la dosis de NaOH, cal, $\ce{H2SO4}$, HCl o $\ce{CO2}$ para un pH objetivo (o el pH para una dosis) a partir del sistema carbonato de la corriente. El **Tanque de ecualización** (*Equalization Tank*) mezcla hasta cuatro entradas; su nivel y sus concentraciones importan en modo dinámico.

