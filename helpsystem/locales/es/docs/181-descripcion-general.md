# Descripción general

Las herramientas de cloro-álcali modelan una planta de cloro-álcali de membrana: la salmuera, las celdas de electrólisis, los trenes de cloro, hidrógeno y soda cáustica, y el lazo de salmuera que devuelve la salmuera agotada a las celdas. Forman parte de la edición Patreon, para los miembros Premium, en las interfaces Clásica y Multiplataforma:

- el paquete de propiedades **Chlor-Alkali (NaCl-NaOH-H2O)** en la extensión de electrolitos de Plus;

- la operación unitaria **Electrolizador de membrana** (*Membrane Electrolyzer*);

- cuatro compuestos adicionales, y una corrección de la presión crítica y del factor acéntrico del cloro en la base de datos de compuestos;

- una nueva opción del **Tren de evaporadores** (*Evaporator Train*), que toma el punto de ebullición del paquete de propiedades en lugar de la correlación del licor negro;

- el caso *Membrane chlor-alkali plant* de la Biblioteca de casos (*Case Library*) y el tutorial avanzado sobre una sala de celdas de cloro-álcali.

El Electrolizador de membrana se encuentra en *Productos químicos y polímeros* (*Chemicals and Polymers*) en la paleta. El saturador, la purificación de la salmuera, el desclorador, el acabado con sulfito, los enfriadores de cloro, los compresores y el licuador usan los bloques Mezclador (*Mixer*), Calentador (*Heater*), Enfriador (*Cooler*), Reactor de conversión (*Conversion Reactor*), Separador de sólidos (*Solids Separator*), Válvula (*Valve*), Separador (*Separator*) y Compresor (*Compressor*) de DWSIM. La torre de secado es la Torre de ácido fuerte (*Strong Acid Tower*) de las herramientas de ácido sulfúrico, y el evaporador de soda cáustica es el Tren de evaporadores.

#### Compuestos

Cuatro compuestos con la etiqueta *Chlor-Alkali* vienen en la carpeta de compuestos adicionales. Sus entalpías de formación provienen de NBS 1982, leídas en las imágenes de las páginas de las tablas.







| Compuesto | Fórmula | Tipo | Entalpía de formación (kJ/mol) |
|:---|:---|:---|:---|
| Ácido hipocloroso | $\ce{HClO}$ | soluto | -120.9 (disuelto, sin disociar) |
| Hipoclorito de sodio | $\ce{NaClO}$ | soluto | -347.3 (disuelto, ionizado) |
| Bisulfito de sodio | $\ce{NaHSO3}$ | soluto | -866.34 (disuelto, ionizado) |
| Hidróxido de magnesio (brucita) | $\ce{Mg(OH)2}$ | sólido | -924.54 (cristal) |



Un soluto permanece en el líquido y no se vaporiza; un sólido siempre permanece sólido. Las capacidades caloríficas de los tres solutos no están en las tablas abiertas, por lo que sus archivos contienen valores aproximados, señalados en sus comentarios.

La base de datos de compuestos contenía una presión crítica de 77.0 bar y un factor acéntrico de 0.073 para el cloro. Las tablas de la IUPAC (Angus et al. 1984) dan 79.914 bar, y el factor acéntrico que corresponde a esa presión y a la presión de vapor de Stull es 0.090. Con ambos valores corregidos, Peng-Robinson da la presión de vapor del cloro dentro de 0.9 % entre 240 y 380 K, mientras que antes se desviaba de -2.4 a +5.2 %. Un diagrama de flujo guardado antes del cambio conserva su propia copia de los datos del cloro.

