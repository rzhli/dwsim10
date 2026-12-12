# Introducción

Este documento ofrece una guía completa para configurar, ejecutar y analizar simulaciones de procesos en estado estacionario y dinámicas en DWSIM. El material se organiza según el flujo de trabajo típico de una simulación: selección de los modelos termodinámicos, definición de la topología del diagrama de flujo, especificación de las condiciones de operación, resolución del sistema de ecuaciones e interpretación de los resultados. Cada paso se ilustra con capturas de pantalla comentadas y con descripciones detalladas de los elementos de la interfaz correspondientes.

DWSIM tiene dos interfaces gráficas de usuario: la Interfaz clásica (*Classic UI*) y la Interfaz multiplataforma (*Cross-Platform UI*).

- La Interfaz clásica se basa en la biblioteca de clases gráficas **Windows Forms** ([link](https://en.wikipedia.org/wiki/Windows_Forms)), y es la interfaz original que se usa desde las primeras versiones de DWSIM. Como Windows Forms es un kit de herramientas nativo de Windows, esta interfaz está disponible solo en Microsoft Windows.




![Interfaz clásica (<em>Classic UI</em>) en Windows 10 + .NET Framework 4.8.](images/screens100/15.png)

*Interfaz clásica (<em>Classic UI</em>) en Windows 10 + .NET Framework 4.8.*



- La Interfaz multiplataforma se basa en **Avalonia** ([link](https://avaloniaui.net/)), un framework de interfaz de usuario multiplataforma para .NET que se ejecuta en Windows, Linux y macOS, tanto en procesadores x64 como ARM64. A diferencia de un envoltorio de otro kit de herramientas, Avalonia no delega en los controles propios del sistema operativo: Avalonia dibuja cada control por sí misma sobre un lienzo *Skia* ([link](https://skia.org/)), que es la misma biblioteca gráfica que DWSIM ya usa para dibujar el diagrama de flujo. Por lo tanto, la interfaz tiene el mismo aspecto y se comporta de la misma manera en los tres sistemas operativos, y este manual la describe una sola vez.

Hasta DWSIM 9, la Interfaz multiplataforma se basaba en Eto.Forms y se representaba mediante WPF en Windows, GTK en Linux y Cocoa en macOS. DWSIM 10 reemplaza esa capa por Avalonia. El cambio modificó la disposición de las ventanas - las simulaciones ahora son documentos con pestañas dentro de un único entorno acoplable, en lugar de ventanas de nivel superior separadas - y cerró las diferencias de funciones que quedaban con respecto a la Interfaz clásica.

En Windows se instalan ambas interfaces y se puede usar cualquiera de ellas; la Interfaz clásica se abre de forma predeterminada. En Linux y macOS, la Interfaz multiplataforma es la única interfaz disponible. Se distribuye como una aplicación autónoma: el runtime de .NET viaja con ella, por lo que no se necesita Mono ni una instalación aparte del runtime.

