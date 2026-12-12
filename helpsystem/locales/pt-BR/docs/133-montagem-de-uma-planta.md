# Montagem de uma planta

O caso *Soybean crushing plant with an oil refinery* da Biblioteca de Casos (*Case Library*) processa 3000 t/d de grãos em farelo hipro e óleo bruto, e refina 330 t/d do óleo:

- os grãos são secos, descascados, condicionados e extraídos com hexano;

- o lex passa pelo Dessolventizador-Tostador (*Desolventizer-Toaster*) e pelo Secador-Resfriador de Farelo (*Meal Dryer-Cooler*), e parte das cascas é misturada de volta ao farelo para manter 48 % de proteína;

- a micela passa por um pré-evaporador aquecido pelo vapor do DT, por um segundo evaporador e pelo stripper de óleo, e o hexano é condensado, decantado e reciclado com uma reposição;

- o óleo bruto é degomado com água, e parte dele é neutralizada, branqueada e desodorizada.







| Grandeza | Caso | Referência |
|:---|:--:|:--:|
| Óleo bruto, t/t de grãos | 0.191 | 0.198 (NOPA \[23\]) |
| Proteína, umidade e óleo do farelo | 48.0, 11.95, 0.53 % | no mínimo 48, 12 a 12.5, cerca de 0.5 % |
| Hexano no óleo bruto | 1448 ppm | 1360 ppm (Paraíso et al. \[22\]) |
| FFA e fósforo do óleo RBD | 0.034 %, 2 ppm | no máximo 0.05 %, 5 ppm |
| Rendimento de óleo RBD sobre o óleo bruto | 0.956 | 0.9645 (NOPA \[23\]) |
| Vapor do DT, kg/t de grãos | 122 | 90 a 190 (EU BREF \[21\]) |
| Calor do esmagamento, MJ/t de grãos | 772 | 691 (NOPA \[23\]) |
| Esmagamento e refino, MWh/t de óleo | 1.23 | 0.65 a 1.65 (EU BREF \[21\]) |



Dois pontos exigem cuidado quando uma planta é montada:

- O DWSIM transporta a pressão de um vaso a vácuo para jusante. Bombeie o solvente do decantador antes de aquecê-lo e bombeie o óleo bruto para fora do stripper; caso contrário, os aquecedores e o neutralizador operam sob vácuo e fervem o hexano ou a água de lavagem.

- Se o vapor for alimentado exatamente na sua temperatura de saturação, o flash pode transformá-lo em água líquida. Alimente o vapor de borbulhamento e o de esgotamento ligeiramente superaquecidos.

