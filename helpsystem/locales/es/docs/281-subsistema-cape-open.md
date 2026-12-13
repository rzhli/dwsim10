# Subsistema CAPE-OPEN

#### Introducción

CAPE-OPEN (Computer-Aided Process Engineering – Open) es un conjunto internacional de estándares de interfaces para la interoperabilidad entre componentes de software de modelado de procesos. Como se basa en el middleware COM (e históricamente CORBA), CAPE-OPEN permite combinar en una sola simulación paquetes de propiedades termodinámicas, modelos de operaciones unitarias y objetos de monitoreo del diagrama de flujo de distintos proveedores. Los estándares son abiertos, independientes de la plataforma y gratuitos.

DWSIM admite varias funciones de CAPE-OPEN, entre ellas:

###### Paquetes de propiedades (Thermo Specs 1.0 y 1.1) {#paquetes-de-propiedades-thermo-specs-1.0-y-1.1}

Puede usar calculadoras externas de equilibrio termodinámico y de propiedades CAPE-OPEN como paquetes de propiedades en DWSIM. La integración se realiza de forma transparente. Solo tendrá que asignar los componentes y las fases del paquete de propiedades externo a los de las bases de datos internas de DWSIM.




![](images/screens64/Snap0038.png)



###### Operaciones unitarias

Las Operaciones unitarias CAPE-OPEN (*CAPE-OPEN Unit Operations*) se pueden agregar a los diagramas de flujo de DWSIM y conectar con corrientes de energía y de materia igual que las operaciones unitarias normales de DWSIM. DWSIM también implementa las interfaces de reacción de CAPE-OPEN, de modo que puede usar su modelo de reactor CAPE-OPEN junto con DWSIM y administrar sus reacciones con el Administrador de reacciones (*Reactions Manager*) como de costumbre.




![](images/screens64/Snap0042.png)



###### Objetos de monitoreo del diagrama de flujo

DWSIM admite los objetos de monitoreo del diagrama de flujo (FMO, Flowsheet Monitoring Objects) de CAPE-OPEN, como el complemento WAR creado por William Barrett, USEPA:




![](images/screens64/Snap0043.png)



Los paquetes de propiedades CAPE-OPEN, las operaciones unitarias CAPE-OPEN, los paquetes de propiedades de DWSIM y las operaciones unitarias de DWSIM pueden trabajar juntos en cualquier combinación posible. Por ejemplo, puede usar un paquete de propiedades de DWSIM como proveedor termodinámico de una operación unitaria CAPE-OPEN, del mismo modo que puede usar un paquete de propiedades CAPE-OPEN como proveedor termodinámico de una operación unitaria de DWSIM.

#### Uso de componentes externos

##### Paquetes de propiedades

Para usar paquetes de propiedades CAPE-OPEN externos en DWSIM, agregue al diagrama de flujo un paquete de propiedades del tipo “CAPE-OPEN”:




![](images/screens64/Snap0051.png)



Después, haga clic en “Configurar” (*Configure*) para configurar su paquete de propiedades. En la ventana que aparece, seleccione un Thermo Server o un Property Package Manager, según la versión de CAPE que haya elegido. Después de seleccionar el servidor, debería estar disponible para la selección, en el cuadro combinado PP, una lista de los paquetes de propiedades disponibles para ese servidor/proveedor:




![](images/screens64/Snap0052.png)



Después de seleccionar su paquete de propiedades, puede editarlo haciendo clic en el botón “Editar” (*Edit*). Si el paquete se acaba de seleccionar o usted ha hecho cambios en sus compuestos o fases, DEBE asignar los compuestos y las fases a sus equivalentes de DWSIM en las pestañas “Asignación de compuestos/componentes” (*Compound/Component Mapping*) y “Asignación de fases” (*Phase Mapping*):




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**Atención:** Si su PP muestra “Overall” o “Mixture” como una fase, no debe asociarla con ninguna de las fases de DWSIM. Si una fase de DWSIM no existe en el PP, seleccione “Disable” como su etiqueta; ¡NO la deje en blanco! DWSIM y el PP CAPE-OPEN deben tener exactamente el mismo número de compuestos, aunque DWSIM o el paquete de propiedades no usen algunos de ellos. Después de los pasos de asignación de compuestos y fases, haga clic en “OK” y estará listo para empezar.

##### Operaciones unitarias

Para agregar Operaciones unitarias CAPE-OPEN (*CAPE-OPEN Unit Operations*) a los diagramas de flujo de DWSIM, arrastre y suelte el ícono “CAPEOPEN Unit Operation en el diagrama de flujo. Aparecerá una ventana de selección donde debe elegir qué operación se agregará:




![](images/screens64/Snap0048.png)



Después de agregar la unidad, esta funciona de la misma manera que una operación unitaria de DWSIM. Puede editar sus conexiones con corrientes de materia y de energía y sus parámetros, y acceder a su ventana ‘Editar’ (*Edit*) a través del editor de propiedades.

**Atención:** La configuración “Paquete de propiedades” (*Property Package*) de la operación unitaria CAPE-OPEN no tiene efecto. La operación accede a los paquetes de propiedades vinculados a las corrientes de materia para hacer los cálculos. Se recomienda que todas las corrientes conectadas a una OU CAPE-OPEN tengan asociado el mismo paquete de propiedades, para garantizar la consistencia de los resultados obtenidos después del cálculo del diagrama de flujo.

##### Objetos de monitoreo del diagrama de flujo

Se puede acceder a los complementos CAPE-OPEN a través del elemento de menú “Plugins”:




![](images/screens64/Snap0050.png)



#### Otras funciones

##### Uso de DWSIM como Property Package Manager de CAPE-OPEN (Thermo 1.1) {#uso-de-dwsim-como-property-package-manager-de-cape-open-thermo-1.1}

Si registró los tipos de DWSIM durante el proceso de instalación, DWSIM expondrá sus paquetes de propiedades a los simuladores compatibles con CAPE-OPEN a través de las interfaces Thermo 1.1 (si su simulador solo es compatible con Thermo 1.0, no se podrá seleccionar el Thermo Server de DWSIM). La ventana de configuración le permite agregar/quitar compuestos, configurar el flash, establecer el idioma de la interfaz gráfica y editar los parámetros de los modelos y los parámetros de interacción binaria (BIP). Puede descargar de SourceForge un ejemplo de paquetes de propiedades de DWSIM usados como calculadoras de propiedades y de equilibrio en COCO/COFE.




![](images/screens64/Snap0045.png)



##### Uso de la operación unitaria Script en simuladores compatibles con CAPE-OPEN

Si registró los tipos de DWSIM durante el proceso de instalación, la Operación unitaria personalizada (*Custom Unit Operation*) se expondrá a los simuladores compatibles con CAPE-OPEN como “IronPython Script Unit Operation”. Puede descargar de SourceForge un ejemplo de la OU Script usada para modelar un proceso simple de separación por membranas en COCO/COFE.




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



