# Sustitución de propiedades calculadas

Introducción A partir de la versión 5.1 de DWSIM, puede sustituir las propiedades de fase calculadas mediante scripts de Python. Esto puede ser útil si la propiedad calculada está lejos del valor esperado, o si necesita incluir reglas de mezcla avanzadas al calcular las propiedades de fases mixtas.

#### Acceso a la función

###### Interfaz clásica

Haga clic en el elemento de menú ’Editar’ \> ’Configuración de la simulación’ \> ’Base’ (*Edit \> Simulation Settings \> Basis*) y, en la sección Paquetes de propiedades agregados (*Added Property Packages*), seleccione un paquete de propiedades agregado, haga clic en ’Configuración’ (*Settings*) y vaya a ’Sustituciones de propiedades’ (*Property Overrides*).

###### Interfaz multiplataforma

Haga clic en el elemento de menú ’Editar’ \> ’Configuración de la simulación’, vaya a la pestaña ’Termodinámica’ (*Thermodynamics*), haga clic en ’Configurar’ (*Configure*) en un paquete de propiedades agregado y vaya a ’Configuración avanzada’ \> ’Reemplazar propiedades de fase’ (*Advanced Settings \> Override Phase Properties*).




![](images/screens64/Propovrr.jpg)



#### Ejemplos de scripts de sustitución

##### Densidad del sólido

Si tiene una fase sólida en la simulación, pruebe lo siguiente:




![](images/screens64/Propovrr2.jpg)



Haga clic en ’Guardar’ (*Save*) para almacenar el script de sustitución en el paquete de propiedades. Resuelva la simulación y verifique el valor calculado. Esta sustitución funcionará en todas las corrientes de materia que estén asociadas con el paquete de propiedades modificado.




![](images/screens64/Propovrr3.jpg)



#### Viscosidad de emulsiones agua/hidrocarburo

En este ejemplo usaremos un script para actualizar el método de cálculo de la viscosidad de la fase líquida global cuando hay dos fases líquidas en la mezcla, para tener en cuenta los efectos de la emulsión en una simulación de flujo en tuberías.

Reemplazaremos el método actual para la viscosidad de la mezcla líquida (un promedio simple ponderado por fracción másica) por esta ecuación de emulsión:

$μ=(μ_{w}/δ_{w})[1+1.5μ_{h}δ_{h}(μ_{w}+μ_{h})]$

donde $μ$ es la viscosidad y $δ$ es la fracción volumétrica. Los subíndices $w$ y $h$ se refieren a la fase acuosa y a la fase de hidrocarburo, respectivamente.

Abra el editor de sustitución de propiedades e ingrese el siguiente script para la propiedad "OverallLiquid/viscosity":

    # properties are nullable values, so we need to check if they have a value first.
     
    viscobj = matstr.GetPhase('OverallLiquid').Properties.viscosity
     
    if (viscobj <> None):
     
        currval = viscobj
         
        # write current value to the flowsheet (Pa.s)
        flowsheet.WriteMessage('current liquid mixture viscosity value (Pa.s): ' + str(currval))
         
        # get viscosity of the liquid hydrocarbon phase
        mu_h = matstr.GetPhase('Liquid1').Properties.viscosity
         
        # get viscosity of the liquid water phase
        mu_w = matstr.GetPhase('Liquid2').Properties.viscosity
     
        # get volumetric flow of the liquid hydrocarbon phase
        vflow_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow
     
        # get volumetric flow of the liquid water phase
        vflow_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow
     
        # calculate volumetric fraction of the liquid hydrocarbon phase
        vf_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # calculate volumetric fraction of the liquid water phase
        vf_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # update liquid mixture viscosity with the result from emulsion equation (Pa.s)
        propval = (mu_w/vf_w)*(1.0+1.5*mu_h*vf_h/(mu_w+mu_h))
     
        flowsheet.WriteMessage('updated liquid mixture (emulsion) viscosity value (Pa.s): ' + str(propval))
     
    else:
     
        propval = 0.0




![](images/screens64/Propovrr4.jpg)



Ejecute la simulación de nuevo y almacene los resultados. Puede ver el efecto de la viscosidad actualizada en el perfil de presión de la tubería:




![](images/screens64/Propovrr5.jpg)



