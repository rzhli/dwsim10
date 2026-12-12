# Construction d’une usine

Le cas *Soybean crushing plant with an oil refinery* de la Bibliothèque de cas (*Case Library*) traite 3000 t/j de graines en tourteau hipro et en huile brute, et raffine 330 t/j de l’huile :

- les graines sont séchées, décortiquées, conditionnées et extraites à l’hexane ;

- le lex passe dans le Désolvantiseur-toasteur et le Séchoir-refroidisseur de tourteau, et une partie des coques est remélangée au tourteau pour maintenir 48 % de protéine ;

- la miscella passe dans un pré-évaporateur chauffé par la vapeur du DT, un second évaporateur et le stripper d’huile, et l’hexane est condensé, décanté et recyclé avec un appoint ;

- l’huile brute est dégommée à l’eau, et une partie est neutralisée, décolorée et désodorisée.







| Grandeur | Cas | Référence |
|:---|:--:|:--:|
| Huile brute, t/t de graines | 0.191 | 0.198 (NOPA \[23\]) |
| Protéine, humidité, huile du tourteau | 48.0, 11.95, 0.53 % | au moins 48, 12 à 12.5, environ 0.5 % |
| Hexane dans l’huile brute | 1448 ppm | 1360 ppm (Paraíso et al. \[22\]) |
| AGL, phosphore de l’huile RBD | 0.034 %, 2 ppm | au plus 0.05 %, 5 ppm |
| Rendement RBD sur l’huile brute | 0.956 | 0.9645 (NOPA \[23\]) |
| Vapeur du DT, kg/t de graines | 122 | 90 à 190 (BREF de l’UE \[21\]) |
| Chaleur de trituration, MJ/t de graines | 772 | 691 (NOPA \[23\]) |
| Trituration et raffinage, MWh/t d’huile | 1.23 | 0.65 à 1.65 (BREF de l’UE \[21\]) |



Deux points demandent de l’attention lorsqu’une usine est construite :

- DWSIM transporte la pression d’un récipient sous vide vers l’aval. Pompez le solvant du décanteur avant qu’il soit chauffé, et pompez l’huile brute hors du stripper, faute de quoi les réchauffeurs et le neutraliseur travaillent sous vide et font bouillir l’hexane ou l’eau de lavage.

- Si la vapeur est alimentée exactement à sa température de saturation, le flash peut la transformer en eau liquide. Alimentez la vapeur de barbotage et de stripage légèrement surchauffée.

