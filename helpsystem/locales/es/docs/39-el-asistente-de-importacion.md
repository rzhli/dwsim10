# El asistente de importación

El asistente tiene la misma disposición que el **Asistente de simulación** (*Simulation Wizard*): los pasos se listan a la izquierda, y Atrás (*Back*) y Siguiente (*Next*) permiten moverse entre ellos. No se construye nada hasta el último paso.

#### Archivo de la simulación

Elija el archivo con **Examinar** (*Browse*). El asistente muestra qué simulador y qué versión lo escribieron y si está listo para leerse. **Leer el archivo** (*Read the file*) lee el caso y prepara la conversión. La tabla que está debajo lista lo que el lector y el convertidor tienen que decir sobre el caso en su conjunto: secciones que se omitieron, compuestos sin correspondencia, unidades de medida que se supusieron.

La misma página muestra el modelo con el que responde el Asistente de IA y un enlace a su configuración. Con **Preguntar al Asistente de IA sobre lo que no se pudo convertir** (*Ask the AI Assistant about what could not be converted*) marcada, se le pregunta al Asistente por los elementos que el importador dejó pendientes: un compuesto que no pudo emparejar, un método de propiedades sin un paquete definido, la cinética de una reacción, una unidad sin equivalente. Sus respuestas entran en la conversión como sugerencias y se listan en la tabla. La opción viene marcada cuando el Asistente está configurado con un modelo que no se ejecuta en la computadora, porque un modelo local rara vez responde bien a estas preguntas.

#### Unidades

Una fila por cada operación unitaria del origen: su nombre, su tipo, aquello en lo que se convierte en DWSIM, el estado de la conversión y las observaciones. Lea las observaciones de las filas en color: indican lo que se supuso y lo que se debe verificar o definir manualmente después de la importación.

Desmarque la casilla de la columna **Construir** (*Build*) para excluir una unidad. Esto es útil cuando se sabe que una unidad es problemática, o para importar primero una parte de un diagrama de flujo grande.

#### Corrientes

Las corrientes de materia, de dónde viene y adónde va cada una, y su temperatura, su presión y su flujo molar. Una alimentación muestra lo que especifica el origen. Las demás corrientes muestran lo que calculó el origen, cuando el archivo tiene resultados.

#### Termodinámica

La tabla superior empareja los compuestos del origen con los compuestos de DWSIM. La mayoría se emparejan por su número CAS o por su nombre. Para un compuesto que no se emparejó, escriba en la fila el nombre que tiene en DWSIM o su número CAS.

La tabla inferior muestra el paquete de propiedades elegido para el método de propiedades del origen. Elija otro paquete en la lista para cambiarlo.

#### Construcción

Elija dónde se guarda la simulación de DWSIM y haga clic en **Construir y resolver** (*Build and solve*). La tabla muestra el resultado: cuántos objetos se construyeron, si el diagrama de flujo se resuelve, los errores del solver, y la temperatura y el caudal de las corrientes junto a los valores del origen.

Con **Intentar reparar lo que no se resuelva** (*Try to repair what does not solve*) marcada, el importador hace varios intentos antes de mostrar el resultado. Puede volver a dibujar el diagrama de flujo cuando el origen no tiene un dibujo utilizable, dar más tiempo al solver, dar más iteraciones a una columna, pedir una reparación al Asistente de IA y, como último recurso, excluir la unidad que falla. Cada intento se lista, y se conserva el mejor. Estas reparaciones nunca cambian los datos del proceso: las condiciones de una alimentación y las especificaciones de una unidad se mantienen tal como están en el origen. Cuando el Asistente considera que alguna de ellas es incorrecta, lo indica en una propuesta que se muestra y se deja para que usted la aplique.

**Finalizar** (*Finish*) cierra el asistente y abre la simulación guardada.

