# Integración TEA/LCA

#### Descripción general

La extensión **Integración TEA/LCA** (*TEA/LCA Integration*) proporciona una interfaz de configuración unificada y la ejecución automática después de cada resolución para las extensiones TEA y LCA. Cuando está habilitada, los análisis TEA y/o LCA se invocan automáticamente después de cada resolución del diagrama de flujo, lo que mantiene todos los resultados actualizados sin intervención manual.

Se accede a la integración desde el menú **Editar** (*Edit*) de la ventana del diagrama de flujo, en **Integración TEA/LCA $\rightarrow$ Configuración de la integración TEA/LCA** (*TEA/LCA Integration*, *TEA/LCA Integration Settings*).

#### Configuración

El cuadro de diálogo de configuración se divide en cuatro secciones:

- **Ejecución automática tras resolver el diagrama de flujo** (*Auto-Run After Flowsheet Solve*): casillas individuales para habilitar o deshabilitar la ejecución automática del TEA y del LCA después de cada cálculo del diagrama de flujo.

- **Parámetros comunes** (*Common Parameters*): configuración compartida entre el TEA y el LCA: selección de la corriente de producto, horas de operación por año y tasa del impuesto al carbono.

- **Parámetros de TEA** (*TEA Parameters*): tasa de descuento, vida útil de la planta, tasa impositiva, período de construcción, fracción de capital de trabajo, años de depreciación, valor residual, precio de venta del producto y producción anual (kg/año).

- **Parámetros de LCA** (*LCA Parameters*): cantidad de la unidad funcional, frontera del sistema, método de asignación, región de la matriz eléctrica y opciones de inclusión de emisiones (aguas arriba, directas, de servicios auxiliares).

Toda la configuración se guarda con el archivo del diagrama de flujo y se restaura automáticamente cuando se vuelve a abrir el diagrama de flujo.

#### ExtraProperties para optimización y sensibilidad {#sec:tealca_extraprops}

Cuando la ejecución automática está habilitada, cada resolución del diagrama de flujo actualiza automáticamente todos los indicadores clave de desempeño (KPI) del TEA y del LCA en las `ExtraProperties` del diagrama de flujo. Así, estos indicadores están disponibles como funciones objetivo o restricciones en las herramientas integradas de optimización y de análisis de sensibilidad de DWSIM.

###### KPI del TEA escritos en ExtraProperties

Las siguientes claves se actualizan después de cada resolución cuando la ejecución automática del TEA está habilitada (véase §[API de programación](18-analisis-tecnoeconomico-tea.md#sec:tea_api) para la lista completa):







| **Clave**                        | **Uso típico**                         |
|:---------------------------------|:---------------------------------------|
| `TEA_NPV_USD`                    | Función objetivo (maximizar)           |
| `TEA_IRR`                        | Función objetivo (maximizar)           |
| `TEA_PaybackPeriod_Years`        | Restricción (minimizar)                |
| `TEA_ROI`                        | Función objetivo (maximizar)           |
| `TEA_ProductionCost_PerKg`       | Función objetivo (minimizar)           |
| `TEA_TotalCapitalInvestment_USD` | Restricción (límite de presupuesto)    |
| `TEA_AnnualOperatingCosts_USD`   | Restricción o variable de sensibilidad |
| `TEA_AnnualRevenue_USD`          | Variable de sensibilidad               |



###### KPI del LCA escritos en ExtraProperties

Las siguientes claves se actualizan después de cada resolución cuando la ejecución automática del LCA está habilitada (véase §[API de programación](19-evaluacion-del-ciclo-de-vida-lca.md#sec:lca_api) para la lista completa):







| **Clave**        | **Uso típico**                             |
|:-----------------|:-------------------------------------------|
| `LCA_GWP_PerFU`  | Función objetivo (minimizar) o restricción |
| `LCA_GWP_Annual` | Restricción (límite de emisiones)          |
| `LCA_AP_PerFU`   | Optimización multiobjetivo                 |
| `LCA_EP_PerFU`   | Optimización multiobjetivo                 |
| `LCA_ADP_PerFU`  | Métrica de eficiencia energética           |



###### Uso en la optimización de DWSIM

En las herramientas Análisis de sensibilidad (*Sensitivity Analysis*) u Optimización de DWSIM, estas claves de `ExtraProperties` se pueden referenciar como variables objetivo. Por ejemplo, para minimizar el costo de producción mientras se varía la temperatura de un reactor:

1.  Habilite la ejecución automática del TEA en la configuración de la integración.

2.  En la herramienta de optimización de DWSIM, defina como objetivo minimizar `TEA_ProductionCost_PerKg`.

3.  Agregue variables de decisión (por ejemplo, la temperatura y la presión del reactor).

4.  Cada iteración de la optimización resuelve el diagrama de flujo, lo que activa la ejecución automática del TEA, que actualiza los KPI antes de que el optimizador los lea.

Los estudios multiobjetivo pueden combinar los KPI del TEA y del LCA: si se minimizan tanto `TEA_ProductionCost_PerKg` como `LCA_GWP_PerFU`, se encuentran diseños óptimos de Pareto.

#### Interoperación TEA–LCA {#sec:tea_lca_interop}

Cuando ambas extensiones están activas, interoperan automáticamente:

- La extensión TEA lee los valores de GWP de los resultados del LCA para calcular una línea de “impuesto al carbono” en el desglose del OPEX, con el precio del carbono especificado por el usuario (\$/tonelada CO$_2$-eq).

- El índice de ecoeficiencia del resumen de resultados del TEA combina el costo de producción del TEA con el potencial de calentamiento global del LCA (véase §[Índice de ecoeficiencia](18-analisis-tecnoeconomico-tea.md#sec:tea_ecoeff)).

Ambas extensiones funcionan de forma independiente; las funciones de interoperación solo están disponibles cuando se han ejecutado las dos.

