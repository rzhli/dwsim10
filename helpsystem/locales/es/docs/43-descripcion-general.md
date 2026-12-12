# Descripción general

La herramienta Acoplamiento con yacimiento (*Reservoir Coupling*) ejecuta una simulación de yacimiento junto con la red de recolección y la planta de proceso de un diagrama de flujo de DWSIM. El yacimiento se resuelve con OPM Flow, el simulador black-oil de código abierto de la iniciativa Open Porous Media, a partir de un archivo de modelo de yacimiento corriente, que los ingenieros de yacimientos llaman deck (archivo `.DATA`). La superficie es el diagrama de flujo abierto: una Red de tuberías (*Pipe Network*) que recolecta los pozos, seguida de los equipos que tenga la simulación.

Los dos modelos intercambian información una vez por cada paso de informe del modelo de yacimiento:

1.  El yacimiento ejecuta un paso de informe con un límite de presión en cabeza de pozo (THP) en cada productor y devuelve los caudales de petróleo, gas y agua de cada pozo.

2.  Los caudales se convierten en una corriente composicional en cada cabeza de pozo, el diagrama de flujo se resuelve y la Red de tuberías devuelve la presión que cada cabeza de pozo necesita para entregar su producción.

3.  Esa presión, con subrelajación, es el límite de THP del pozo en el siguiente paso de informe.

4.  Los valores leídos del diagrama de flujo resuelto también se pueden enviar al yacimiento para el siguiente paso: un caudal de inyección, un límite de producción de un grupo o el gas de levantamiento disponible para los pozos.

El intercambio es explícito: cada lado ve al otro con un retraso de un paso de informe. Los pasos de informe cortos y el factor de relajación mantienen la coherencia entre ambos.

La herramienta forma parte de la edición Patreon, para los miembros Premium+. Es el elemento **Acoplamiento con yacimiento (OPM Flow)** (*Reservoir Coupling (OPM Flow)*) del menú **Herramientas** (*Tools*) del diagrama de flujo, en la interfaz clásica y en la multiplataforma.

#### Lo que se necesita

Un entorno Linux para OPM Flow:  
en Windows, el simulador de yacimientos se ejecuta dentro del Subsistema de Windows para Linux (WSL), que debe instalarse con una distribución como Ubuntu. En Linux se ejecuta directamente. OPM Flow no tiene un paquete para macOS.

Python 3 en ese entorno:  
con el módulo `venv` (`sudo apt install python3 python3-venv` en Ubuntu).

OPM Flow:  
lo instala la propia herramienta, desde el Python Package Index, en un entorno de Python propio (unos 300 MB). OPM Flow es software libre bajo la GPL y no se distribuye con DWSIM.

Un modelo de yacimiento:  
en el que cada productor que se va a acoplar tiene un límite de THP y una tabla de levantamiento (`VFPPROD`) asignados en `WCONPROD`.

Un diagrama de flujo:  
con una Red de tuberías (*Pipe Network*) que tiene un bloque Fuente (*Source*) por productor, cada uno conectado a una corriente de materia, y dos corrientes de materia que dan la composición del petróleo en tanque y del gas del separador.

