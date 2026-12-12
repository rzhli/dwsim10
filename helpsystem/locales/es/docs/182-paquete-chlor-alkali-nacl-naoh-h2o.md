# Paquete Chlor-Alkali (NaCl-NaOH-H2O)

#### Líquido

El agua, el hidróxido de sodio y el cloruro de sodio forman el líquido. La actividad del agua y la solubilidad de la halita provienen del modelo de Pitzer de Lach et al. (2015), que incluye el par iónico $\ce{NaOH^0}$ y es válido de 0 a 250 °C para el NaOH y hasta 150 °C para las mezclas de NaOH-NaCl. Los coeficientes de actividad y la actividad del agua son derivadas de una sola energía de Gibbs de exceso, por lo que concuerdan entre sí. Si el cloruro de sodio supera la saturación, el exceso pasa a la fase sólida como halita: el flash mueve la cantidad de halita que deja el líquido saturado.

Las demás sales y solutos (clorato, sulfato, carbonato, sulfito, hipoclorito, ácido hipocloroso, HCl, los cloruros de calcio y de magnesio) permanecen disueltos y no se vaporizan. La calcita, la barita, la witherita, el yeso, la anhidrita, la fluorita y el hidróxido de magnesio permanecen sólidos. El cloro se disuelve según la ley de Henry con la constante de NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) a 25 °C y -23.4 kJ/mol), y los demás gases siguen las constantes de Henry de DWSIM o su presión de vapor.

Primero se probó el paquete UNIQUAC extendido (*Extended UNIQUAC*) existente. Reproduce la salmuera de NaCl, pero no la soda cáustica concentrada: el NaOH al 50 % hierve 5.6 K por debajo, su calor de dilución resulta un 60 % más bajo, y el coeficiente de actividad medio a 20 mol/kg resulta un 46 % más bajo. Por esa razón el nuevo paquete usa el modelo de Lach.

#### Entalpía

Lach et al. ajustaron solo actividades del agua, y las capacidades caloríficas de su modelo entre 40 y 50 % de NaOH son erráticas. Por lo tanto, el paquete construye la entalpía del líquido a partir de datos: la entalpía de formación del NaOH y del NaCl disueltos en $n$ mol de agua a 25 °C (NBS 1982), más el calor sensible a composición constante, a partir de los calores específicos de un manual de soda cáustica (0 a 50 % de NaOH, 16 a 149 °C) y de las entalpías específicas de las soluciones de NaCl de Pitzer, Peiper y Busey (1984, 0 a 6 mol/kg, 0 a 170 °C). Resta la entalpía de formación que DWSIM contiene para cada compuesto, como lo hacen los paquetes de ácido sulfúrico y fosfórico, de modo que los calores de solución, dilución y vaporización resultan correctos, y si un reactor o el electrolizador suma el calor de reacción a partir de esas entalpías de formación, obtiene el calor real. La halita toma su entalpía de cristal de NBS 1982.

#### Comprobaciones







| Magnitud | Paquete | Referencia |
|:---|:---|:---|
| NaCl, 1 a 6.1 mol/kg, 25 °C: $\gamma_\pm$ | dentro de 0.2 % | Hamer y Wu (1972) |
| NaOH, 0.1 a 29 mol/kg, 25 °C: $\gamma_\pm$ | dentro de 2.5 % | Hamer y Wu (1972) |
| NaCl, 3 a 6 mol/kg, 25 a 100 °C: $\phi$ | dentro de 0.006 | PPB (1984) |
| NaOH al 10, 20, 30 %, ebullición a 1 atm | -1.2, -0.4, +0.7 K | manual de soda cáustica |
| NaOH al 40, 50 %, ebullición a 1 atm | +3.4, +3.2 K | manual de soda cáustica |
| salmuera de 210 g/L en ebullición a 49 y 60 kPa | 84.9 y 90.1 °C | 85 y 90 °C |
| solubilidad del NaCl a 25, 60, 90 °C | dentro de 0.11 % en peso | Potter et al. (1977) |
| NaOH al 50 % a 120 °F diluido al 20 % con agua a 80 °F | 143.1 °F | 143 °F (gráfico del manual) |
| NaOH al 32 % y salmuera de 300 g/L calentados de 25 a 90 °C | dentro de 0.06 % | manual, PPB |
| calor de solución del NaCl en 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| agua en el cloro enfriado a 15 y 20 °C a 1 atm | 1.68, 2.31 % vol | 1.7 a 2.3 (BREF) |



