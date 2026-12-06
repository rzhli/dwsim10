# Descripción general

Las herramientas de fertilizantes modelan los tres grandes procesos del nitrógeno y del fosfato: la urea en el lazo de stripping con CO<sub>2</sub>, el ácido fosfórico por vía húmeda en el proceso dihidrato, y el nitrato de amonio desde el neutralizador hasta las perlas. Forman parte de la edición Patreon, para los miembros Premium, en las interfaces Clásica y Multiplataforma:

- cuatro paquetes de propiedades en la extensión de electrolitos de Plus: **Urea (Synthesis Loop)**, **Urea (Recirculation and Finishing)**, **Phosphoric Acid (H3PO4-H2O)** y **Ammonium Nitrate (NH4NO3-H2O)**;

- seis operaciones unitarias: el **Reactor de urea** (*Urea Reactor*), el **Stripper de urea** (*Urea Stripper*), la **Torre de perlado** (*Prill Tower*), el **Digestor de ácido fosfórico** (*Phosphoric Acid Digester*), el **Filtro de fosfoyeso** (*Phosphogypsum Filter*) y el **Neutralizador de AN** (*AN Neutralizer*);

- los casos *Urea CO2 stripping plant* y *Phosphoric acid dihydrate plant* de la Biblioteca de casos (*Case Library*), y el tutorial avanzado sobre una planta de nitrato de amonio.

Los bloques se encuentran en *Productos químicos y polímeros* (*Chemicals and Polymers*) en la paleta. El condensador de carbamato, los lavadores, los evaporadores, los recipientes flash y el concentrador usan los bloques Enfriador (*Cooler*), Calentador (*Heater*), Flash y Reactor de conversión (*Conversion Reactor*) de DWSIM con los nuevos paquetes, por lo que no necesitan bloques propios.

#### Compuestos

Ocho compuestos con la etiqueta *Fertilizers* vienen en la carpeta de compuestos adicionales. Todos sus valores provienen de NBS 1982 o del NIST WebBook.







| Compuesto | Fórmula | Tipo | Entalpía de formación (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatita | $\ce{Ca10(PO4)6F2}$ | sólido | -13744 (cristal) |
| Hidroxiapatita | $\ce{Ca10(PO4)6(OH)2}$ | sólido | -13477 (cristal) |
| Sulfato de calcio hemihidratado | $\ce{CaSO4.0.5H2O}$ | sólido | -1576.74 (alfa) |
| Ácido ortofosfórico | $\ce{H3PO4}$ | soluto | -1266.9 (líquido) |
| Ácido fluorosilícico | $\ce{H2SiF6}$ | soluto | -2389.1 (acuoso) |
| Biuret | $\ce{C2H5N3O2}$ | fundido | -437.0 (gas ideal) |
| Nitrato de amonio (AN) | $\ce{NH4NO3}$ | fundido | -181.17 (NH3 + HNO3 gaseosos) |
| Tetrafluoruro de silicio | $\ce{SiF4}$ | gas | -1614.94 (gas ideal) |



**Tipos:** Un sólido es siempre sólido y conserva la entalpía de formación del cristal. Un soluto permanece en el líquido, con una presión de vapor despreciable y una capacidad calorífica de gas ideal igual a la del líquido. Un fundido lo transporta el paquete de la urea o el del nitrato de amonio, que construye el líquido y el cristal a partir de los valores del cristal que figuran en los comentarios del archivo.

**Nitrato de amonio:** La base de datos de electrolitos ya tiene una sal Nitrato de amonio (*Ammonium Nitrate*) para los paquetes de electrolitos, y esa sal se mantiene como está. El nuevo compuesto es molecular, para que un solo paquete pueda transportarlo desde la solución hasta el fundido y las perlas. Su gas ideal es el gas disociado, porque el nitrato de amonio se vaporiza como NH<sub>3</sub> y HNO<sub>3</sub>; para pasar del cristal a ese gas se requieren 184.39 kJ/mol, el valor de NBS.

**Entalpías de formación de las bases de datos:** DWSIM contiene -245.62 kJ/mol para la urea (NIST: -237.61), -272.60 para el HF (NBS: -271.1) y -801.14 para el ácido sulfúrico (JANAF: -735.13). Cada paquete nuevo calcula la entalpía real de una fase a partir de sus propios datos de referencia y luego resta la entalpía de formación que DWSIM contiene para cada compuesto. Por lo tanto, si un bloque suma el calor de reacción a partir de las entalpías de formación de DWSIM, obtiene el calor de reacción real, cualquiera que sea el valor que contenga la base de datos.

