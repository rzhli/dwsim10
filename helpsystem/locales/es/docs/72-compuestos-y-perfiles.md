# Compuestos y perfiles

Un compuesto encuentra su perfil en la base de datos por su número CAS o por su nombre. Todos los compuestos de la simulación necesitan un perfil. Si a uno le falta, el cálculo se detiene con un mensaje que nombra el compuesto; quítelo de la simulación o use otro paquete de propiedades.

Un compuesto también puede tener su propio perfil, que tiene prioridad sobre la base de datos. Un perfil se construye a partir de un archivo de salida de GAMESS hecho como el LVPP hace los suyos (las instrucciones están en el repositorio de la base de datos) y se almacena en el compuesto mediante un script:

    DWSIM.Extensions.PropertyPackages.CosmoSac.SigmaProfileDatabase
        .ImportGamessOutput(compound, path)

