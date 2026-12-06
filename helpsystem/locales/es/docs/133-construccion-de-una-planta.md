# Construcción de una planta

El caso *Soybean crushing plant with an oil refinery* de la Biblioteca de casos (*Case Library*) procesa 3000 t/d de granos para obtener harina hipro y aceite crudo, y refina 330 t/d del aceite:

- los granos se secan, se descascaran, se acondicionan y se extraen con hexano;

- el lex pasa por el Desolventizador-tostador (*Desolventizer-Toaster*) y el Secador-enfriador de harina (*Meal Dryer-Cooler*), y una parte de las cáscaras se mezcla de nuevo con la harina para mantener 48 % de proteína;

- la miscela pasa por un preevaporador calentado por los vapores del DT, un segundo evaporador y el despojador de aceite, y el hexano se condensa, se decanta y se recicla con una reposición;

- el aceite crudo se desgoma con agua, y una parte de él se neutraliza, se blanquea y se desodoriza.







| Cantidad | Caso | Referencia |
|:---|:--:|:--:|
| Aceite crudo, t/t de granos | 0.191 | 0.198 (NOPA \[23\]) |
| Proteína, humedad y aceite de la harina | 48.0, 11.95, 0.53 % | al menos 48, 12 a 12.5, aproximadamente 0.5 % |
| Hexano en el aceite crudo | 1448 ppm | 1360 ppm (Paraíso et al. \[22\]) |
| FFA y fósforo del aceite RBD | 0.034 %, 2 ppm | como máximo 0.05 %, 5 ppm |
| Rendimiento de RBD sobre el aceite crudo | 0.956 | 0.9645 (NOPA \[23\]) |
| Vapor del DT, kg/t de granos | 122 | 90 a 190 (BREF de la UE \[21\]) |
| Calor de molienda, MJ/t de granos | 772 | 691 (NOPA \[23\]) |
| Molienda y refinación, MWh/t de aceite | 1.23 | 0.65 a 1.65 (BREF de la UE \[21\]) |



Cuando se construye una planta, hay que tener cuidado con dos puntos:

- DWSIM lleva la presión de un recipiente al vacío aguas abajo. Bombee el solvente desde el decantador antes de calentarlo, y bombee el aceite crudo a la salida del despojador; de lo contrario, los calentadores y el neutralizador trabajan al vacío y hierven el hexano o el agua de lavado.

- Si el vapor se alimenta exactamente a su temperatura de saturación, el flash puede convertirlo en agua líquida. Alimente el vapor directo y el vapor de despojamiento ligeramente sobrecalentados.

