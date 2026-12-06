# Análisis de corrientes de pulpa

**Utilidades \> Análisis de corrientes de pulpa** (*Utilities \> Pulp Stream Analysis*) lista las corrientes del diagrama de flujo que usan el paquete Licores kraft (*Kraft Liquors*) y muestra, para cada una:

- la **humedad**, la **consistencia** (sólidos de madera y de pulpa) y los **sólidos de cal**;

- los **sólidos secos** del licor y su densidad;

- el **álcali** en g/L como $\ce{Na2O}$: TTA (NaOH + $\ce{Na2S}$ + $\ce{Na2CO3}$), AA (NaOH + $\ce{Na2S}$), EA (NaOH + $\ce{Na2S}$/2) y cada sal;

- la **sulfidez** sobre AA y sobre TTA, la **causticidad** NaOH/(NaOH + $\ce{Na2CO3}$) y la **reducción** $\ce{Na2S}$/($\ce{Na2S}$ + $\ce{Na2SO4}$);

- los compuestos orgánicos y el **poder calorífico superior** de los sólidos secos;

- el punto de ebullición y la elevación del punto de ebullición a la presión de la corriente;

- la composición de los sólidos de madera o de pulpa y el **número kappa** a partir de su lignina (0.15 % de lignina por unidad kappa).

La misma ventana escribe cinco tipos de corriente a partir de las magnitudes de la planta: astillas de madera, suspensión de pulpa, licor blanco, licor verde y licor negro. Los valores predefinidos provienen de datos publicados (astillas de eucalipto y de pino, pulpa sin blanquear, licor blanco y verde de Sanchez \[20\], licores negros débil y fuerte de Persson y Energiforsk \[22\]), y la ventana pide al usuario que los reemplace por los datos de la planta. El paquete también escribe estas magnitudes en la corriente como propiedades llamadas *Pulp: ...*, que los ajustes, las especificaciones y la hoja de cálculo pueden leer.

