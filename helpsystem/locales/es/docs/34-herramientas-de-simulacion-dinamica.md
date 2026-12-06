# Herramientas de simulación dinámica

#### Modo panel de control

El modo Panel de control (*Control Panel*) hace que el diagrama de flujo sea de solo lectura y se debe usar cuando un programa se ejecuta en modo de tiempo real. En ese caso, los valores de las variables se pueden cambiar mediante cuadros de entrada. También puede cambiar algunos parámetros de los Controladores PID (*PID Controller*) si hace clic en sus íconos en el diagrama de flujo.




![Un diagrama de flujo que se ejecuta en el modo dinámico Panel de control (<em>Control Panel</em>) en tiempo real.](images/screens60/cpmode.png)

*Un diagrama de flujo que se ejecuta en el modo dinámico Panel de control (<em>Control Panel</em>) en tiempo real.*



#### Sintonización de controladores PID

La herramienta Sintonización de controladores PID (*PID Controller Tuning*) se puede usar para sintonizar los parámetros (Kp, Ki y Kd) de uno o más Controladores PID (*PID Controllers*). Usa un optimizador numérico (Simplex) para obtener los parámetros del PID que minimizan la suma de los cuadrados de los errores (PV - SP) durante la ejecución completa de un programa.




![Herramienta de sintonización de controladores PID (<em>PID Controller Tuning Tool</em>)](images/screens60/pidtuning.png)

*Herramienta de sintonización de controladores PID (<em>PID Controller Tuning Tool</em>)*



