# Tutorial básico de simulación dinámica

#### Introducción

En este tutorial aprenderemos a realizar una simulación dinámica de un tanque de almacenamiento de agua, y agregaremos un Controlador PID (*PID Controller*) para mantener el nivel de líquido dentro del tanque alrededor de un valor deseado.

#### Modelo de DWSIM (interfaz clásica)

Cree y configure una nueva simulación. Agregue agua como único compuesto y use el paquete de propiedades Tablas de vapor (*Steam Tables*).

##### Construcción del modelo

1.  Construya su modelo como en la siguiente imagen:

    


![Modelo del tanque de agua](images/screens60/dynmodel1.png)

*Modelo del tanque de agua*



2.  Habilite/active el **Modo dinámico** (*Dynamic Mode*).

3.  Establezca la Presión (*Pressure*) de la corriente de entrada en 130000 Pa y el Flujo másico (*Mass Flow*) en 10 kg/s. En su pestaña Condiciones de la corriente (*Stream Conditions*), establezca Espec. P/F dinámica (*Dynamic P/F Spec*) en Flujo (*Flow*).

    


![Propiedades de la corriente de entrada.](images/screens60/dynmodel2.png)

*Propiedades de la corriente de entrada.*



4.  Establezca el Tipo de cálculo (*Calculation Type*) de V-01 en Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](máx) (IEC 60534) (*Kv\[Cv\](max) (IEC 60534)*) en 100, con Kv seleccionado, deje sin marcar la casilla Usar la relación apertura (%) frente a Kv\[Cv\]/Kv\[Cv\]max (%) (*Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship*) y establezca Apertura de la válvula (%) (*Valve Opening (%)*) en 50. Como el flujo de entrada está fijo, V-01 solo establece la presión de ms02; si la casilla está marcada, la válvula deja pasar la mitad de su Kv y el estado estacionario coloca ms02 por debajo de la presión atmosférica (0.78 bar).

5.  Establezca el Volumen (*Volume*) de T-01 en 2 m3 y, en su panel Propiedades del modo dinámico (*Dynamic Mode Properties*), la Altura (*Height*) en 2 m. Deje sin marcar Reset Content: cada ejecución de este tutorial comienza desde el estado almacenado NewState1, que se tomó mientras el tanque estaba vacío, por lo que el tanque comienza vacío cada vez.

6.  Establezca el Tipo de cálculo de V-02 en Liquid Service Kv/Cv (Deprecated) y Kv\[Cv\](máx) (IEC 60534) en 400, con Kv seleccionado, marque Usar la relación apertura (%) frente a Kv\[Cv\]/Kv\[Cv\]max (%) con Tipo de rel. apertura/Kv\[Cv\] (*Opening/Kv\[Cv\] rel. type*) Lineal (*Linear*) y establezca Apertura de la válvula (%) en 50.

7.  Establezca la presión de la corriente de salida en 101325 Pa. Establezca su Espec. P/F dinámica en Presión.

Con la configuración anterior, el caudal de agua que entra al tanque quedará fijo en 10 kg/s. El modelo dinámico del tanque considera la contribución de la altura de líquido (presión estática) en la presión de la corriente de salida del tanque. Como la presión de la corriente de salida de V-02 está fija, la válvula calculará el flujo de salida real con la apertura actual y las presiones de las corrientes conectadas. Como resultado, el nivel de líquido dentro del tanque variará según la diferencia entre los caudales de entrada y de salida.

##### Simulación dinámica

1.  Agregue un Indicador de nivel (*Level Gauge*) y asócielo con la propiedad Nivel de líquido (*Liquid Level*) del tanque. Establezca su valor máximo en 3 m.

2.  Haga clic en Almacenar actual (*Store Current*) (grupo Estados del diagrama de flujo (*Flowsheet States*) de la barra de herramientas del diagrama de flujo) y guarde el estado actual del diagrama de flujo como **NewState1**.

3.  Vaya al **Administrador de dinámica** (*Dynamics Manager*) y cree un nuevo Integrador (*Integrator*) (Int1) con Paso de integración (ms) (*Integration Step (ms)*) igual a 5000 y Duración (*Duration*) igual a 10 minutos. Agregue primero el nivel de líquido del tanque y luego las aperturas de las dos válvulas como Variables monitoreadas (*Monitored Variables*) de este integrador.

4.  Cree un nuevo Cronograma (*Schedule*) (Sch1), seleccione Int1 como su Integrador asociado (*Associated Integrator*), deje sin marcar Usar el estado actual (*Use Current State*) y seleccione NewState1 como su Estado inicial del diagrama de flujo (*Initial Flowsheet State*).

5.  Abra el panel Controles del integrador (*Integrator Controls*), seleccione Sch1 en el cuadro Cronograma y haga clic en Ejecutar programación (*Run Schedule*). El nivel de líquido en el tanque sube rápidamente al principio (0.23 m después de 1 minuto) y se estabiliza en 0.33 metros después de unos 7 minutos, cuando la columna de líquido impulsa exactamente 10 kg/s a través de V-02.

6.  En el panel Controles del integrador (*Integrator Controls*), haga clic en el botón **Ver resultados** (*View Results*). En la Hoja de cálculo (*Spreadsheet*) creada, seleccione las columnas A y B (tiempo y nivel de líquido), haga clic derecho y seleccione Crear gráfico XY 2D a partir de la selección (*Create 2D XY Chart from Selection*). Observe el gráfico generado.

    


![Nivel de líquido en función del tiempo.](images/screens60/dynmodel3.png)

*Nivel de líquido en función del tiempo.*



##### Adición de un controlador PID

1.  Agregue un Controlador PID (*PID Controller*) al diagrama de flujo y defina la apertura de V-02 como la variable manipulada y el nivel de líquido del tanque como la variable controlada. El punto de consigna debe ser igual a 1 (m). Establezca Kp en 100 y Ki y Kd en 0 (un controlador nuevo comienza con Kp 10, Ki 2 y Kd 2) y marque Acción inversa (*Reverse Acting*). Deje el Rango de la variable manipulada (*Manipulated Variable Span*) de la pestaña Avanzado (*Advanced*) en 0: en ese caso, el controlador escala su salida con el punto de consigna, de modo que, con un punto de consigna de 1 m, la apertura de la válvula es 1 % más Kp % por metro de error de nivel (con Kp 100, V-02 se abre un 100 % por metro).

2.  Agregue un nuevo Gráfico (*Chart*) al diagrama de flujo y asócielo con el elemento Historial (*History*) del PID.

3.  Abra el panel Controles del integrador (*Integrator Controls*) y ejecute Sch1 de nuevo. V-02 permanece cerrada mientras el tanque se llena, y el nivel de líquido se estabiliza alrededor de 1.25 metros después de 3 minutos, con V-02 abierta un 26 % aproximadamente. Si solo hay acción proporcional, el controlador necesita un error permanente para mantener la válvula abierta: este es el offset del control proporcional.

4.  Ahora establezca el Ki del controlador en 10 y ejecute Sch1 de nuevo. La acción integral elimina el offset: el nivel de líquido sube hasta unos 1.6 metros, oscila alrededor del punto de consigna mientras V-02 se mueve entre cerrada y totalmente abierta, y se estabiliza en 1.0 metro después de unos 8 minutos, con V-02 abierta un 29 % aproximadamente.

    


![Nivel de líquido en función del tiempo con el controlador activado.](images/screens60/dynmodel4.png)

*Nivel de líquido en función del tiempo con el controlador activado.*



##### Sintonización de controladores PID

1.  Abra la Herramienta de sintonización de controladores PID (*PID Controller Tuning Tool*) (Sintonización de controladores PID (*PID Controller Tuning*) en el menú Dinámica (*Dynamics*)), seleccione Sch1 en Cronograma (*Schedule*), marque el controlador agregado a la simulación en Controladores (*Controllers*), deje Máx. de iteraciones (*Max Iterations*) en 30 y haga clic en Iniciar sintonización (*Start Tuning*). La herramienta restaura el estado inicial del cronograma y ejecuta el cronograma una vez por iteración, buscando los valores de Kp, Ki y Kd que dan el menor error total, y luego escribe las mejores ganancias en el controlador. Si parte de Kp 100, Ki 10 y Kd 0, termina cerca de Kp 159, Ki 5.6 y Kd 15.8, y el error total baja de 21.4 a 15.5. La búsqueda no tiene ninguna parte aleatoria: las mismas ganancias iniciales dan el mismo resultado, y otras ganancias iniciales dan un resultado diferente, pero similar.

    


![Herramienta de sintonización de controladores PID.](images/screens60/dynmodel5.png)

*Herramienta de sintonización de controladores PID.*



2.  Abra el panel Controles del integrador (*Integrator Controls*) y ejecute la simulación dinámica. El nivel de líquido alcanza un pico cerca de 1.5 metros unos 2.5 minutos después del inicio y se estabiliza en 1 metro después de 4 a 5 minutos. Observe que todavía hay un sobrepico muy alto en el nivel de líquido, incluso después de la sintonización del PID. La causa es el término integral: con los límites de salida predeterminados (-1000 y 1000), el controlador nunca ve que V-02 se satura, por lo que, mientras el tanque se llena, la integral desciende hasta su límite de Protección contra wind-up (*Wind-Up Guard*) y mantiene V-02 cerrada hasta que el nivel está muy por encima del punto de consigna. Puede intentar sintonizarlo de nuevo con otros valores iniciales de Kp, Ki y Kd y/o aumentar el número de ejecuciones del optimizador. Si establece Salida mín. (absoluta) (*Min. Ouput (Absolute)*) y Salida máx. (absoluta) (*Max Output (Absolute)*) en 0 y 100, que es el rango de apertura de la válvula, se evita el wind-up: con las mismas ganancias sintonizadas, el nivel alcanza entonces un pico de unos 1.14 metros y se estabiliza después de 3 minutos.

    


![Nivel de líquido en función del tiempo con el controlador activado.](images/screens60/dynmodel6.png)

*Nivel de líquido en función del tiempo con el controlador activado.*



#### Modo en tiempo real

1.  Cambie el diagrama de flujo al **Modo panel de control** (*Control Panel Mode*). El diagrama debería volverse oscuro y de solo lectura, es decir, no se pueden arrastrar ni agregar objetos nuevos.

2.  Ejecute la simulación dinámica en modo de tiempo real haciendo clic en el botón Tiempo real (*Real-Time*) (reloj) del panel Controles del integrador (*Integrator Controls*). Una ejecución en tiempo real comienza desde el estado inicial del cronograma, por lo que el tanque se llena de nuevo desde vacío, y avanza un segundo de tiempo de proceso por cada segundo real.

3.  Después de un tiempo, haga clic en el Controlador PID (*PID Controller*) y establezca el valor de SP en 1.7 (m). Observe cómo reacciona el sistema a este cambio: V-02 se cierra, el nivel sobrepasa hasta unos 2.1 metros, por encima de los 2 m de altura del tanque (el tanque escribe una advertencia en el registro, porque este modelo no considera el rebose), y se estabiliza en 1.7 metros unos 3 minutos después del cambio, con V-02 abierta un 22 % aproximadamente.

    


![Modo panel de control con cambios en los parámetros del PID.](images/screens60/dynmodel7.png)

*Modo panel de control con cambios en los parámetros del PID.*



4.  Recuerde que, después de cada ejecución del integrador, puede hacer clic en **Ver resultados** (*View Results*) e inspeccionar los valores de las variables monitoreadas en esa ejecución.

