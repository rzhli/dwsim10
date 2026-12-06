# Scripts en Python

El subsistema de scripts de DWSIM permite al usuario automatizar tareas, ampliar la lógica de cálculo e interactuar con la simulación mediante programación a través de scripts de Python. Los scripts tienen acceso completo a todos los objetos del diagrama de flujo, al solver y al entorno de simulación.

Los usos típicos incluyen manipular objetos del diagrama de flujo, realizar cálculos del paquete de propiedades fuera de la secuencia normal del solver, leer datos de fuentes externas, ejecutar estudios paramétricos variando propiedades entre llamadas al solver y posprocesar resultados.

Los bloques de script se pueden asociar con eventos del diagrama de flujo, es decir, se pueden ejecutar cuando se calcula un objeto específico o cuando ocurre un error en el cálculo. Un script también se puede ejecutar cuando la simulación se abre, se cierra y se guarda.




![Administrador de scripts de Python (<em>Python Script Manager</em>) (interfaz clásica)](images/screens67/pythonscripting.png)

*Administrador de scripts de Python (<em>Python Script Manager</em>) (interfaz clásica)*



#### Intérpretes de Python

DWSIM usa dos intérpretes de Python: **IronPython** y **Python.NET**.

IronPython es una implementación .NET del lenguaje Python integrada directamente en DWSIM. Incluye una biblioteca estándar correspondiente a Python 2.7, pero los scripts también pueden acceder directamente a toda la biblioteca de clases de .NET Framework (por ejemplo, System.IO para operaciones con archivos), lo que a menudo es preferible.

Python.NET conecta DWSIM con una instalación de Python en su computadora. Ejecuta sus scripts con ese entorno de Python externo.

A menos que se necesite un paquete de Python externo específico (por ejemplo, NumPy, SciPy, TensorFlow, Matplotlib)—que es la razón principal por la que existe el intérprete Python.NET—, IronPython es la opción recomendada, porque ofrece una ejecución significativamente más rápida y una integración más estrecha con el modelo de objetos interno de DWSIM.

#### Consola interactiva de IronPython (interfaz clásica)

La consola interactiva de IronPython proporciona un REPL (Read-Eval-Print Loop) para interactuar en tiempo real con el diagrama de flujo. Los usuarios pueden modificar parámetros de corrientes o de operaciones unitarias, iniciar cálculos del solver e inspeccionar los resultados de forma interactiva. Esta consola es particularmente útil durante las simulaciones dinámicas, porque permite cambiar variables mientras el integrador se ejecuta y observar de inmediato el efecto sobre otras variables del diagrama de flujo.

**[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)** está disponible en la consola interactiva de IronPython.




![Consola interactiva de IronPython (interfaz clásica)](images/screens67/interactiveconsole.png)

*Consola interactiva de IronPython (interfaz clásica)*



##### Funciones disponibles







solve()



Solicita el cálculo del diagrama de flujo.







save()



Guarda el diagrama de flujo actual en el archivo que tiene asociado.







apihelp()



Abre la página Ayuda de la API (*API Help*) en una nueva ventana del navegador.

##### Cambio de las propiedades de un objeto

Cuando acceda a objetos del diagrama de flujo desde la consola, elimine los espacios en blanco y los guiones bajos del nombre del objeto; por ejemplo, para cambiar el valor de la temperatura de una Corriente de materia (*Material Stream*) llamada *’MSTR-01*’, haga lo siguiente:

    MSTR01.SetTemperature(400)

Lo anterior establecerá la temperatura de MSTR-01 en 400 K.

También puede establecer una variable de la corriente con unidades específicas, por ejemplo:

    MSTR01.SetPressure('10 bar')

Lo anterior establecerá la presión de MSTR-01 en 10 bar o 1000000 Pa.

