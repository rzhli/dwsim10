# Ajuste de NRTL a los puntos medidos

Un modelo predictivo rara vez da la solubilidad de una molécula nueva con la precisión que necesita el diseño de una cristalización. Cuando se midieron unas pocas solubilidades, el modelo NRTL se puede ajustar a ellas y luego usar en el diagrama de flujo.

Con un paquete de propiedades NRTL seleccionado y las solubilidades medidas escritas, **Ajustar NRTL a los puntos medidos** (*Fit NRTL to measured points*) ajusta las dos energías de interacción del soluto con cada solvente que tiene puntos medidos. La pestaña Mensajes (*Messages*) muestra, para cada par, las energías ajustadas, las que tenía el paquete, la desviación antes y después, y la solubilidad del modelo a cada temperatura medida junto al valor medido. Un solvente con un solo punto recibe un único valor para ambas energías. El factor de no aleatoriedad conserva el valor que ya tiene el par, o 0.3.

El ajuste se hace sobre una copia privada del paquete, por lo que en este punto el diagrama de flujo no cambia. **Guardar en el paquete** (*Store in package*) escribe los pares ajustados en el paquete de propiedades del diagrama de flujo, y reemplaza los parámetros que esos pares tenían. Después, presione **Ejecutar** (*Run*) para ver las curvas nuevas, y guarde el diagrama de flujo para conservar los parámetros.

Algunas reglas prácticas:

- Si se ajustan dos energías a dos o tres puntos, se reproducen esos puntos, pero se dice poco sobre lo que hay entre ellos y más allá. Cinco puntos o más en el intervalo de temperatura del proceso dan una curva confiable dentro de ese intervalo.

- El ajuste sigue las temperaturas medidas. Por encima de la más alta, la curva ajustada puede subir más rápido que la real; revísela antes de usar el modelo para dimensionar una etapa de disolución.

- El ajuste toma como dados los datos de fusión del soluto, o de la forma sólida seleccionada. Las energías de interacción absorben un error en la entalpía de fusión dentro del intervalo ajustado, y el error aparece fuera de él.

- Solo se ajusta el par del soluto con cada solvente. Los pares entre solventes conservan los parámetros del paquete.

