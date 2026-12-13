# Destilación por oscilación de presión

#### Introducción

Esta simulación es un ejemplo de destilación azeotrópica por oscilación de presión. Caso de prueba tomado de COCO Simulator ([link](http://www.cocosimulator.org/down.php?dl=CScasebook_MA.fsd)) (autor original: Harry Kooijman - [www.chemsep.org](http://www.chemsep.org)). Adaptado del diagrama de flujo de oscilación de presión de W. L. Luyben, Comparison of Extractive Distillation and Pressure-Swing Distillation for Acetone-Methanol Separation, Ind. Eng. Chem. Res. (2008) 47 pp. 2696-2707, doi:10.1021/ie701695u.

#### Antecedentes

El metanol y la acetona forman un azeótropo de temperatura mínima, pero la composición de este azeótropo es sensible a la presión. Se puede aprovechar esto para separar los dos componentes en productos puros, operando dos columnas a presiones distintas.




![Diagrama de flujo del proceso.](images/screens58/tut2/Pressure_Swing_MA_iecr47p2696.png)

*Diagrama de flujo del proceso.*



#### Modelo de DWSIM (interfaz clásica)

1.  Cree una Nueva simulación en estado estacionario (*New Steady-State Simulation*). Haga clic en Cancelar (*Cancel*) en el asistente Nueva simulación (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Recuerde* **Guardar <span class="sans-serif"></span>(Save**) la simulación al final de cada paso.</span> |
    > |:---|:--:|

2.  Vaya a **Editar** \> **Configuración de la simulación** \> **Compuestos** (*Edit \> Simulation Settings \> Compounds*) y seleccione metanol y acetona (*Methanol, Acetone*) para agregar estos compuestos a la simulación.

    


![Selección de compuestos](images/screens58/tut2/tut2-1.png)

*Selección de compuestos*



3.  Vaya a la pestaña **Termodinámica** (*Thermodynamics*) y seleccione **NRTL** en la lista de la parte superior de la pestaña (Seleccione un paquete de propiedades de la lista para agregarlo a la simulación). DWSIM lo agrega de inmediato a la tabla Paquetes de propiedades agregados (*Added Property Packages*), como **NRTL (1)**. Haga clic en Copiar (*Copy*) en su fila para agregar una segunda copia, luego haga clic en el nombre de la copia y cámbielo a **NRTL (Inside-Out)** en la tabla Paquetes de propiedades agregados; después haga clic en **Configurar** (*Configure*) en ella y, en la pestaña **Configuración del cálculo de equilibrio** (*Equilibrium Calculation Settings*), ajuste **Método numérico** (*Numerical Method*) en **Inside-Out**. El algoritmo de flash es una configuración del paquete de propiedades, de modo que una segunda copia es lo que permite que una parte del diagrama de flujo use un algoritmo distinto.

    


![Selección del paquete de propiedades](images/screens58/tut2/tut2-30.png)

*Selección del paquete de propiedades*



4.  Verifique que todos los Parámetros de interacción (*Interaction Parameters*) de NRTL estén configurados (haga clic en **Configurar** en la sección Paquetes de propiedades agregados).

    


![Parámetros de interacción NRTL para metanol/acetona](images/screens58/tut2/tut2-3.png)

*Parámetros de interacción NRTL para metanol/acetona*



5.  Vaya a la pestaña **Sistema de unidades** (*System of Units*) y cree un nuevo sistema de unidades con la siguiente configuración (haga clic en Crear nuevo... (*Create New...*), introduzca un nombre, elija las unidades y haga clic en Crear y agregar (*Create and Add*)). Las unidades que importan aquí son C para la temperatura, bar para la presión, kmol/h para el Flujo molar (*Molar Flow Rate*) y MW para el Flujo de energía (*Energy Flow*), para que las cargas térmicas salgan en las unidades del problema original:

    


![Nuevo sistema de unidades](images/screens58/tut2/tut2-4.png)

*Nuevo sistema de unidades*



6.  Después de crear este sistema de unidades, selecciónelo en el cuadro combinado Sistema de unidades.

7.  Agregue los objetos al diagrama de flujo (corrientes, bomba, válvula, reciclo y columnas de destilación) como se muestra en la siguiente figura, y cámbieles el nombre según sea necesario. Configurará las conexiones entre ellos más adelante en este tutorial.

    


![Diagrama de flujo del proceso](images/screens58/tut2/tut2-24.png)

*Diagrama de flujo del proceso*



8.  Desactive el cálculo automático del diagrama de flujo.

    


![Habilitar/deshabilitar el solver del diagrama de flujo](images/screens58/tut2/tut2-23.png)

*Habilitar/deshabilitar el solver del diagrama de flujo*



9.  Configure las columnas y sus conexiones de la siguiente manera:

    1.  Columna de metanol (Methanol Column): en la pestaña General, 52 etapas, Solver de la columna en estado estacionario (*Steady-State Column Solver*) Wang-Henke (Bubble Point), Número máximo de iteraciones (*Maximum Number of Iterations*) 1000, Presión del condensador/cabeza (*Condenser/Top Pressure*) 1.01325 bar y Caída de presión de la columna (*Column Pressure Drop*) 0; en la pestaña Especificaciones (*Specifications*), un condensador Total con Relación de reflujo (*Reflux Ratio*) 2.36 y un rehervidor con Flujo molar del producto (*Product Molar Flow*) 269 kmol/h; en la pestaña Conexiones (*Connections*), Methanol Column Inlet alimentada en Stage37, Methanol Recycle alimentada en Stage41, MSTR-001 como destilado, Methanol Product como producto de fondo, y C. Duty 1 y R. Duty 1 como cargas térmicas del condensador y del rehervidor. Esta columna necesita unas 140 iteraciones una vez que el reciclo se acerca a su composición final, así que mantenga el límite muy por encima del valor predeterminado de 100.

        


![Configuración de la columna de metanol](images/screens58/tut2/tut2-25.png)

*Configuración de la columna de metanol*



    2.  Columna de acetona (Acetone Column): 61 etapas, Wang-Henke (Bubble Point), Número máximo de iteraciones (*Maximum Number of Iterations*) 1000, Presión del condensador/cabeza 10 bar y Caída de presión de la columna (*Column Pressure Drop*) 0; un condensador Total con Relación de reflujo (*Reflux Ratio*) 3.11 y un rehervidor con Flujo molar del producto 271 kmol/h; Acetone Column Inlet alimentada en Stage41, Recycle (3) como destilado, Acetone Product como producto de fondo, y C. Duty 2 y R. Duty 2 como cargas térmicas del condensador y del rehervidor.

        


![Configuración de la columna de acetona](images/screens58/tut2/tut2-33.png)

*Configuración de la columna de acetona*



10. En la pestaña Estimaciones (*Estimates*) del editor de Acetone Column, introduzca estimaciones iniciales del perfil de temperatura y marque la casilla **Temperaturas** (*Temperatures*) para que DWSIM pueda usarlas. Introduzca solo los valores de los extremos (133 C para el condensador y 142 C para el rehervidor, cerca de la solución a 10 bar) y haga clic en el botón **Interpolar temperatura (celdas vacías)** (*Interpolate Temperature (empty cells)*) para calcular los valores de las etapas internas.

    


![Estimaciones iniciales del perfil de temperatura de la columna de acetona](images/screens58/tut2/tut2-31.png)

*Estimaciones iniciales del perfil de temperatura de la columna de acetona*



11. Una vez que las columnas estén correctamente configuradas y conectadas a sus corrientes, configure las conexiones de la bomba, la válvula y el reciclo con sus paneles de edición.

12. Configure las propiedades de la bomba y de la válvula de la siguiente manera: PUMP-003 con Tipo de cálculo (*Calculation Type*) Presión de salida (*Outlet Pressure*), 10 bar, Eficiencia (*Efficiency*) 75 % y ESTR-011 como Corriente de energía (*Energy Stream*); VALV-018 con Tipo de cálculo Presión de salida, 1.0325 bar.

    


![Propiedades de la bomba y de la válvula](images/screens58/tut2/tut2-21.png)

*Propiedades de la bomba y de la válvula*



13. Configure la corriente Methanol Column Inlet de la siguiente manera: 43 C, 1.01325 bar, 540 kmol/h, fracciones molares de 0.5 de metanol y 0.5 de acetona.

    


![Configuración de la corriente de entrada de metanol](images/screens58/tut2/tut2-35.png)

*Configuración de la corriente de entrada de metanol*



14. Configure la corriente Methanol Recycle (estimaciones iniciales del reciclo) de la siguiente manera: 54 C, 1.01325 bar, 187 kmol/h, fracciones molares de 0.61 de metanol y 0.39 de acetona. Parta de una composición cercana a la final, porque con metanol puro, como en las versiones anteriores de este tutorial, la primera pasada envía a Acetone Column una alimentación que tarda horas en resolverse.

    


![Configuración de la corriente Methanol Recycle](images/screens58/tut2/tut2-17.png)

*Configuración de la corriente Methanol Recycle*



15. Asigne el paquete de propiedades **NRTL (Inside-Out)** a las siguientes corrientes, en la sección **Configuración del paquete de propiedades** (*Property Package Settings*) del editor de cada una: **MSTR-001**, **Methanol Product**, **Acetone Product** y **Recycle (3)**. Las versiones anteriores necesitaban esto para evitar errores en el flash PH; DWSIM 10.2.10 también resuelve el caso con NRTL en todas las corrientes y da los mismos resultados, de modo que ahora este paso solo muestra cómo una corriente puede usar su propio paquete de propiedades.

    


![Asignación del paquete de propiedades Inside-Out a las corrientes](images/screens58/tut2/tut2-34.png)

*Asignación del paquete de propiedades Inside-Out a las corrientes*



16. Vuelva a habilitar el solver (pulse F6) y calcule el diagrama de flujo (pulse F5). Espere a que el reciclo converja. Se necesitan dos pasadas del reciclo y unos segundos.

17. Después de que se resuelva el diagrama de flujo, inserte una nueva Tabla de propiedades (*Property Table*):

    


![Inserción de una tabla de propiedades](images/screens58/tut2/tut2-28.png)

*Inserción de una tabla de propiedades*



18. Haga doble clic en la tabla insertada, busque las corrientes de energía de las columnas y seleccione Flujo de energía (*Energy Flow*) para todas ellas, para que estos valores se puedan mostrar en la Tabla de propiedades (*Property Table*).

    


![Configuración de una tabla de propiedades](images/screens58/tut2/tut2-36.png)

*Configuración de una tabla de propiedades*



19. Compare los resultados obtenidos con las cargas térmicas especificadas en el problema original.

    


![Resultados finales](images/screens58/tut2/tut2-29.png)

*Resultados finales*



